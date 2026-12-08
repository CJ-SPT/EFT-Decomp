"""Recover inventory template/component contracts and bounded managed behavior.

Only original metadata/native bytes are inspected. The reconstructed managed
libraries and verifier are built; the game, Unity editor and original methods
are never executed by this tool.
"""
from __future__ import annotations

import hashlib
import json
from pathlib import Path
import re
import shutil
import struct
import subprocess

from inspect_assembly_graph import assembly_identity, generic_parameters, describe_type
from inspect_registration import fingerprint
from inspect_runtime_startup import StartupPE, decode
from inspect_type_contracts import Contracts


NAMES = ("ItemTemplate.Types", "ItemComponent.Types")
REVIEWED_BINARY = "7a3d51b010301b32a6b92879d86ef1e79b799d41ddaad92eace72a11db7015a3"

CECIL = r'''
param([string]$CecilPath,[string]$DummyDirectory,[string]$ManagedDirectory,[string]$OutputPath)
$ErrorActionPreference = 'Stop'
Add-Type -LiteralPath $CecilPath
$result = foreach($name in @('ItemTemplate.Types','ItemComponent.Types')) {
    foreach($source in @('original-dummy','reconstructed-managed')) {
        $directory = if($source -eq 'original-dummy'){$DummyDirectory}else{$ManagedDirectory}
        $a = [Mono.Cecil.AssemblyDefinition]::ReadAssembly((Join-Path $directory ($name+'.dll')))
        try {
            [pscustomobject]@{
                name=$name; source=$source; identity=$a.Name.FullName
                references=@($a.MainModule.AssemblyReferences | ForEach-Object FullName)
                types=@($a.MainModule.GetTypes() | ForEach-Object {
                    $t=$_
                    [pscustomobject]@{
                        name=$t.FullName; flags=[int]$t.Attributes
                        parent=$t.BaseType.FullName
                        interfaces=@($t.Interfaces | ForEach-Object {$_.InterfaceType.FullName})
                        genericParameters=@($t.GenericParameters | ForEach-Object {
                            [pscustomobject]@{name=$_.Name;flags=[int]$_.Attributes;constraints=@($_.Constraints | ForEach-Object {$_.ConstraintType.FullName})}
                        })
                        fields=@($t.Fields | ForEach-Object {[pscustomobject]@{name=$_.Name;type=$_.FieldType.FullName;flags=[int]$_.Attributes}})
                        properties=@($t.Properties | ForEach-Object {[pscustomobject]@{name=$_.Name;type=$_.PropertyType.FullName;get=$_.GetMethod.FullName;set=$_.SetMethod.FullName}})
                        methods=@($t.Methods | ForEach-Object {
                            [pscustomobject]@{signature=$_.FullName;flags=[int]$_.Attributes;implementationFlags=[int]$_.ImplAttributes;body=@($_.Body.Instructions | ForEach-Object ToString)}
                        })
                    }
                })
            }
        }finally{$a.Dispose()}
    }
}
$result | ConvertTo-Json -Depth 18 | Set-Content -LiteralPath $OutputPath -Encoding utf8
'''


def bounded_contracts(inspected, registration, names):
    """Decode these images without assuming every generic mapping has a body.

    Abstract generic interface methods can have pointer index -1 or a null
    pointer. Those are declarations, not file-backed native function entries.
    """
    pe, tables, fields = inspected.pe, inspected.tables, inspected.reg_fields
    images = [next(i for i in inspected.meta["images"] if i["name"] == name + ".dll") for name in names]
    wanted = {i for image in images for t in tables["typeDefinitions"][image["typeStart"]:image["typeStart"]+image["typeCount"]]
              for i in range(max(0,t["methodStart"]),t["methodStart"]+t["method_count"])}
    specs = {}
    for i in range(fields["methodSpecs"]["count"]):
        method, class_inst, method_inst = struct.unpack_from("<iii",pe.data,fields["methodSpecs"]["offset"]+i*12)
        if method in wanted:specs[i]=(method,class_inst,method_inst)
    code = registration["codeRegistrationCandidates"][0]["fields"]["genericMethodPointers"]
    mappings = {}
    for i in range(fields["genericMethodTable"]["count"]):
        spec,pointer_index,invoker,adjustor = struct.unpack_from("<iiii",pe.data,fields["genericMethodTable"]["offset"]+i*16)
        if spec not in specs:continue
        method,class_inst,method_inst=specs[spec]
        if not -1 <= pointer_index < code["count"]:raise ValueError("generic pointer index outside reviewed table")
        pointer=pe.q(code["fileOffset"]+8*pointer_index) if pointer_index >= 0 else 0
        def arguments(index):
            if index < 0:return []
            if index >= fields["genericInsts"]["count"]:raise ValueError("generic instance index outside table")
            instance=inspected.instances[pe.q(fields["genericInsts"]["offset"]+index*8)]
            return [describe_type(inspected,t) for t in instance["typeIndices"]]
        mappings.setdefault(method,[]).append({"methodSpecIndex":spec,"genericMethodTableIndex":i,
            "genericMethodPointerIndex":pointer_index,"invokerIndex":invoker,"adjustorThunkIndex":adjustor,
            "classArguments":arguments(class_inst),"methodArguments":arguments(method_inst),
            "nativeVA":f"0x{pointer:X}" if pointer else None,"nativeRVA":f"0x{pointer-pe.base:X}" if pointer else None,
            "state":"file-backed-native-body" if pointer else "no-native-body",
            "fileOffset":pe.offset(pointer) if pointer else None})
    result=[]
    for image in images:
        module=inspected.modules[image["name"]]
        array=pe.offset(int(module["methodPointers"],16),module["methodPointerCount"]*8)
        declarations=[]
        for index in range(image["typeStart"],image["typeStart"]+image["typeCount"]):
            row=tables["typeDefinitions"][index]
            methods=[]
            for i in range(max(0,row["methodStart"]),row["methodStart"]+row["method_count"]):
                m=tables["methods"][i]
                params=tables["parameters"][m["parameterStart"]:m["parameterStart"]+m["parameterCount"]] if m["parameterCount"] else []
                slot=(m["token"]&0xFFFFFF)-1
                if not 0 <= slot < module["methodPointerCount"]:raise ValueError("original method token outside module")
                pointer=pe.q(array+slot*8)
                methods.append({"methodIndex":i,**m,"return":describe_type(inspected,m["returnType"]),
                    "parameters":[{**p,"type":describe_type(inspected,p["typeIndex"])} for p in params],
                    "genericParameters":generic_parameters(inspected,m["genericContainerIndex"]),
                    "moduleNativeRVA":f"0x{pointer-pe.base:X}" if pointer else None,
                    "genericNativeMappings":mappings.get(i,[])})
            interfaces=[]
            section=inspected.meta["sections"]["interfaces"];width=inspected.meta["serializedIndexWidths"]["typeIndex"]
            for i in range(max(0,row["interfacesStart"]),row["interfacesStart"]+row["interfaces_count"]):
                native=int.from_bytes(inspected.metadata[section["offset"]+i*width:section["offset"]+(i+1)*width],"little")
                interfaces.append(describe_type(inspected,native))
            fstart=max(0,row["fieldStart"]);pstart=max(0,row["propertyStart"])
            declarations.append({"typeDefinitionIndex":index,**row,"interfaces":interfaces,
                "genericParameters":generic_parameters(inspected,row["genericContainerIndex"]),
                "fields":[{**f,"type":describe_type(inspected,f["typeIndex"])} for f in tables["fields"][fstart:fstart+row["field_count"]]],
                "properties":tables["properties"][pstart:pstart+row["property_count"]],"methods":methods})
        result.append({"assemblyImage":image,"assemblyIdentity":assembly_identity(inspected,image),"types":declarations,
                       "customAttributes":inspected.selected_attributes(image)})
    return result


def main():
    root = Path(__file__).resolve().parent.parent
    game = Path(r"E:\SPT 5.0.x")
    out = root / "out/item-types/final"
    out.mkdir(parents=True, exist_ok=True)
    binary = game / "GameAssembly.dll"
    metadata = game / "EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat"
    registration_path = root / "evidence/registration-feasibility.json"
    registration = json.loads(registration_path.read_text(encoding="utf-8-sig"))
    pe = StartupPE(binary)
    if hashlib.sha256(pe.data).hexdigest() != REVIEWED_BINARY or fingerprint(metadata)["sha256"] != registration["metadata"]["sha256"]:
        raise ValueError("input identity differs from the reviewed native/metadata target")
    kind_header = Path(r"F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h")
    kinds = {int(v,16): n for n,v in re.findall(r"IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9a-fA-F]+)",kind_header.read_text(encoding="utf-8-sig"))}
    inspected = Contracts(pe, metadata.read_bytes(), registration, kinds)
    selected = bounded_contracts(inspected,registration,NAMES)
    component = next(record for record in selected if record["assemblyIdentity"]["name"] == "ItemComponent.Types")
    readonly = next(row for row in component["types"] if row["name"] == "ReadonlyItemComponent`1")
    getter = next(method for method in readonly["methods"] if method["name"] == "get_Serialized")
    constructor = next(method for method in readonly["methods"] if method["name"] == ".ctor")
    getter_addresses = {int(row["nativeVA"],16) for row in getter["genericNativeMappings"] if row["nativeVA"]}
    constructor_addresses = {int(row["nativeVA"],16) for row in constructor["genericNativeMappings"] if row["nativeVA"]}
    if getter_addresses != {0x180746A10} or constructor_addresses != {0x180700780,0x1838B3FB0}:
        raise ValueError("generic registrations differ from the reviewed native methods")
    if pe.data[pe.offset(0x180746A10):pe.offset(0x180746A10)+3] != bytes.fromhex("B001C3"):
        raise ValueError("Serialized getter no longer has the reviewed true-return body")
    ranges = [(0x180746A10,0x180746A13,0),(0x180700780,0x1807007D2,0),pe.function(0x1838B3FB0)]
    iced = game / "BepInEx/core/Iced.dll"
    decoded, details, helper = decode(pe,ranges,out/"native",iced)
    bodies=[]
    for begin,end,_ in ranges:
        offset=pe.offset(begin,end-begin)
        data=pe.data[offset:offset+end-begin]
        bodies.append({"va":f"0x{begin:X}","rva":f"0x{begin-pe.base:X}","endExclusive":f"0x{end:X}",
                       "fileOffset":offset,"bytes":len(data),"bytesHex":data.hex(),"sha256":hashlib.sha256(data).hexdigest()})

    verification = subprocess.run(["dotnet","run","--project",str(root/"tools/verify-item-types/VerifyItemTypes.csproj"),"--configuration","Release"],
                                  capture_output=True,text=True,timeout=60)
    log=out/"managed-verification.log"
    log.write_text(verification.stdout+verification.stderr,encoding="utf-8")
    marker=re.search(r"^ITEM_TYPES_MANAGED_OK checks=(\d+)$",verification.stdout,re.M)
    if verification.returncode or not marker:
        raise ValueError("inventory managed checks failed")
    snapshots=out/"managed"
    snapshots.mkdir(exist_ok=True)
    for name in NAMES:
        shutil.copy2(root/f"out/managed/{name}/Release/netstandard2.1/{name}.dll",snapshots/f"{name}.dll")
    cecil_helper=out/"read-contracts.ps1"
    cecil_helper.write_text(CECIL,encoding="utf-8")
    cecil=game/"SPT_Runtime/Mono.Cecil.dll"
    contract_path=out/"managed-contracts.json"
    read=subprocess.run([shutil.which("pwsh"),"-NoProfile","-File",str(cecil_helper),"-CecilPath",str(cecil),
                         "-DummyDirectory",str(game/"IL2CPP Dump/DummyDll"),"-ManagedDirectory",str(snapshots),
                         "-OutputPath",str(contract_path)],capture_output=True,text=True,timeout=30)
    if read.returncode:raise ValueError(read.stderr)
    records=json.loads(contract_path.read_text(encoding="utf-8-sig"))
    comparison=[]
    for name in NAMES:
        original=next(r for r in records if r["name"]==name and r["source"]=="original-dummy")
        recovered=next(r for r in records if r["name"]==name and r["source"]=="reconstructed-managed")
        def structural(record):
            result=json.loads(json.dumps(record["types"]))
            for row in result:
                for method in row["methods"]:method.pop("body")
            return result
        if structural(original)!=structural(recovered):
            raise ValueError(f"compiled declaration contract differs from reference for {name}; inspect {contract_path}")
        comparison.append({"assembly":name,"typeDefinitions":len(original["types"]),
            "methodDefinitions":sum(len(t["methods"]) for t in original["types"]),
            "typeFlagsParentsInterfacesGenericConstraintsFieldsPropertiesAndMethodSignatures":"matched"})

    source_files=[]
    for name in NAMES:
        source_root=root/"src"/name
        if not (source_root/f"{name}.csproj").exists():source_root=root/"managed"/name
        source_files.extend(sorted(source_root.rglob("*.cs")))
        source_files.append(source_root/f"{name}.csproj")
    source_files.extend([root/"Directory.Build.props",root/"tools/verify-item-types/VerifyItemTypes.csproj",root/"tools/verify-item-types/Program.cs"])
    report={"schemaVersion":1,"recordedClientDate":"2026-12-08","timeZone":"America/New_York",
        "scope":"Managed inventory component/template code recovery for human readers and mod authors; no game build or runtime qualification.",
        "evidenceKind":"Ordinary offline metadata/native/Cecil inspection and reconstructed managed execution; not REA Evidence.",
        "nativeBinary":fingerprint(binary),"metadata":fingerprint(metadata),"registration":fingerprint(registration_path),
        "readerInputs":[fingerprint(Path(__file__)),fingerprint(Path(__file__).with_name("inspect_assembly_graph.py")),
            fingerprint(Path(__file__).with_name("inspect_type_contracts.py")),fingerprint(Path(__file__).with_name("inspect_metadata107.py")),
            fingerprint(Path(__file__).with_name("inspect_registration.py")),fingerprint(Path(__file__).with_name("inspect_runtime_startup.py")),
            fingerprint(kind_header),fingerprint(iced),fingerprint(cecil)],
        "originalAssemblies":selected,"nativeBodies":bodies,
        "behaviorRecovery":[
            {"member":"EFT.InventoryLogic.ReadonlyItemComponent<TItemTemplate>.Serialized.get","originalMethodIndex":getter["methodIndex"],
             "originalToken":f"0x{getter['token']:08X}","source":"return true;","nativeBytes":"B001C3",
             "basis":"MOV AL,1; RET. The reference and fully shared generic registrations select this same body.","status":"managed-verified"},
            {"member":"EFT.InventoryLogic.ReadonlyItemComponent<TItemTemplate>..ctor(TItemTemplate template)",
             "originalMethodIndex":constructor["methodIndex"],"originalToken":f"0x{constructor['token']:08X}","source":"Template = template;",
             "basis":"Reference specialization stores RDX at object+0x10 and performs an optional GC write barrier. Fully shared specialization obtains the generic argument size, copies its representation and assigns the declared field through the generic field helper.",
             "consequences":["Null reference templates are retained without validation.","Reference templates preserve object identity.",
                 "Interface-only generic constraint admits struct templates; they are copied by value.","The getter returns true independently of template value."],"status":"managed-verified"}],
        "managedVerification":{"status":"passed","command":"dotnet run --project tools/verify-item-types/VerifyItemTypes.csproj --configuration Release",
            "exitCode":verification.returncode,"checks":int(marker.group(1)),"log":fingerprint(log),"compiledDeclarationComparison":comparison,
            "snapshots":[fingerprint(snapshots/f"{name}.dll") for name in NAMES],
            "checksCovered":["reference identity and mutation visibility","null reference template accepted","struct/default struct copying with embedded reference", "true getter via both item interfaces", "unsealed class/non-overridable original getter", "public readonly field", "exact invariant interface-only generic constraints", "invalid generic argument rejected", "empty template marker and interface inheritance/property signatures", "typed/nongeneric container downstream implementation"],
            "fixtureBoundary":"Toggle/relative/container implementations exist only inside the verifier as interface-usage fixtures; they are not recovered game bodies.",
            "frameworkSubstitution":"Original core references are mscorlib. Managed projects use netstandard2.1, with ItemComponent.Types referencing the reconstructed ItemTemplate.Types project. Core framework implementations remain dependencies."},
        "coverage":[{"assembly":"ItemTemplate.Types","originalTypes":4,"originalMethods":2,"authoredInterfaces":1,"authoredConcreteMethods":0,
                     "compilerTypes":2,"compilerConstructors":2,"generatedModule":True,"unrecoveredConcreteBodies":0},
                    {"assembly":"ItemComponent.Types","originalTypes":10,"originalMethods":11,"authoredInterfaces":6,"authoredClasses":1,
                     "abstractInterfaceMethods":7,"authoredConcreteMethods":2,"compilerTypes":2,"compilerConstructors":2,
                     "generatedModule":True,"unrecoveredConcreteBodies":0}],
        "sourceInputs":[fingerprint(p) for p in source_files],
        "retainedDetails":{"nativeInstructions":fingerprint(details),"decoderHelper":fingerprint(helper),
                           "originalAndManagedContracts":fingerprint(contract_path),"contractReader":fingerprint(cecil_helper)},
        "executionBoundary":{"originalGameExecuted":False,"originalNativeMethodsCalled":False,"unityEditorLaunched":False,
                             "nativeGameBuildRun":False,"reconstructedManagedSourceExecuted":True,"originalInputsModified":False},
        "limitations":["Native control flow is inspected, not executed. Managed tests validate reconstructed source behavior against the stated native interpretation.",
                       "Compiler-owned module/embedded/ref-safety patterns are emitted by C# 11; their original physical source files remain unknown.",
                       "Generic definition native-size placeholders are not closed-instance layout promises.",
                       "The scope is these two original assemblies; implementations of their interfaces elsewhere in the client remain separate recovery work."]}
    destination=root/"evidence/item-types-recovery.json"
    destination.write_text(json.dumps(report,indent=2)+"\n",encoding="utf-8")
    print(json.dumps({"output":str(destination),"managedChecks":int(marker.group(1)),"declarationComparisons":comparison},indent=2))


if __name__=="__main__":main()

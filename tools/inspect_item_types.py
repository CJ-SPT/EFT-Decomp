"""Collect original declarations and native disassembly for inventory item types."""
from __future__ import annotations

import hashlib
import json
from pathlib import Path
import re
import struct

from inspect_assembly_graph import assembly_identity, generic_parameters, describe_type
from inspect_registration import fingerprint
from inspect_runtime_startup import StartupPE, decode
from inspect_type_contracts import Contracts


NAMES = ("ItemTemplate.Types", "ItemComponent.Types")
REVIEWED_BINARY = "7a3d51b010301b32a6b92879d86ef1e79b799d41ddaad92eace72a11db7015a3"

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

    report = {
        "declarations": selected,
        "bodies": bodies,
        "disassembly": decoded,
    }
    destination = out / "native-selection.json"
    destination.write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
    print(destination)


if __name__ == "__main__":
    main()

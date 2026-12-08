"""Retain declaration/native provenance and managed checks for bsg.system.buffers.

This reconstructs managed source only. The original binary is read as bytes;
no original native function, game, Unity editor, or plugin is executed.
"""
from __future__ import annotations

import argparse
import hashlib
import json
from pathlib import Path
import re
import shutil
import subprocess

from inspect_registration import PE
from inspect_runtime_startup import StartupPE, decode
from inspect_type_contracts import Contracts


def identity(path: Path) -> dict:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    return {"path": str(path.resolve()), "bytes": path.stat().st_size, "sha256": digest.hexdigest()}


CECIL_SCRIPT = r'''
param([string]$CecilPath, [string]$DummyPath, [string]$ManagedPath, [string]$OutputPath)
$ErrorActionPreference = 'Stop'
Add-Type -LiteralPath $CecilPath
$records = foreach ($path in @($DummyPath,$ManagedPath)) {
    $a = [Mono.Cecil.AssemblyDefinition]::ReadAssembly($path)
    try {
        [pscustomobject]@{
            path = $path
            identity = $a.Name.FullName
            references = @($a.MainModule.AssemblyReferences | ForEach-Object FullName)
            types = @($a.MainModule.GetTypes() | ForEach-Object {
                $t = $_
                [pscustomobject]@{
                    name = $t.FullName
                    token = ('0x{0:X8}' -f $t.MetadataToken.ToUInt32())
                    fields = @($t.Fields | ForEach-Object FullName)
                    methods = @($t.Methods | ForEach-Object {
                        [pscustomobject]@{ signature = $_.FullName; token = ('0x{0:X8}' -f $_.MetadataToken.ToUInt32()); body = @($_.Body.Instructions | ForEach-Object ToString) }
                    })
                }
            })
        }
    }
    finally { $a.Dispose() }
}
$records | ConvertTo-Json -Depth 15 | Set-Content -LiteralPath $OutputPath -Encoding utf8
'''


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--game-root", type=Path, default=Path(r"E:\SPT 5.0.x"))
    parser.add_argument("--project-root", type=Path, default=Path(__file__).resolve().parent.parent)
    parser.add_argument("--runtime-root", type=Path, default=Path(r"F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp"))
    args = parser.parse_args()
    root, game = args.project_root.resolve(), args.game_root.resolve()
    out = root / "out/buffers-recovery/final"
    out.mkdir(parents=True, exist_ok=True)
    binary = game / "GameAssembly.dll"
    metadata = game / "EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat"
    registration = root / "evidence/registration-feasibility.json"
    reg = json.loads(registration.read_text(encoding="utf-8-sig"))
    if identity(binary)["sha256"] != reg["binary"]["sha256"] or identity(metadata)["sha256"] != reg["metadata"]["sha256"]:
        raise ValueError("native/metadata input identity differs from the reviewed registration")
    kind_header = args.runtime_root / "il2cpp-blob.h"
    kind_names = {int(value, 16): name for name, value in re.findall(r"IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9a-fA-F]+)", kind_header.read_text(encoding="utf-8-sig"))}
    contracts = Contracts(PE(binary), metadata.read_bytes(), reg, kind_names)
    image = next(row for row in contracts.meta["images"] if row["name"] == "bsg.system.buffers.dll")
    declarations = []
    for type_index in range(image["typeStart"], image["typeStart"] + image["typeCount"]):
        row = contracts.tables["typeDefinitions"][type_index]
        methods = []
        for method_index in range(max(0, row["methodStart"]), row["methodStart"] + row["method_count"]):
            method = contracts.tables["methods"][method_index]
            params = contracts.tables["parameters"][method["parameterStart"]:method["parameterStart"] + method["parameterCount"]]
            item = {"methodIndex": method_index, **method, "tokenHex": f"0x{method['token']:08X}",
                    "returnTypeContract": contracts.describe_type(method["returnType"]),
                    "parameters": [{**param, "typeContract": contracts.describe_type(param["typeIndex"])} for param in params]}
            if method["genericContainerIndex"] >= 0:
                generic = contracts.tables["genericContainers"][method["genericContainerIndex"]]
                item["genericContainer"] = generic
                item["genericParameters"] = contracts.tables["genericParameters"][generic["genericParameterStart"]:generic["genericParameterStart"] + generic["type_argc"]]
            methods.append(item)
        declarations.append({"typeDefinitionIndex": type_index, **row, "methods": methods,
                             "parentTypeContract": contracts.describe_type(row["parentIndex"]) if row["parentIndex"] >= 0 else None})
    if image["typeCount"] != 4 or sum(len(row["methods"]) for row in declarations) != 4:
        raise ValueError("reviewed image declaration count changed")

    pe = StartupPE(binary)
    ranges = [(0x1829D4690, 0x1829D474B, 0), (0x1829D4750, 0x1829D49EA, 0),
              (0x1829D49F0, 0x1829D4C22, 0)]
    iced = game / "BepInEx/core/Iced.dll"
    decoded, decoded_path, helper = decode(pe, ranges, out / "native", iced)
    bodies = []
    for begin, end, _ in ranges:
        offset = pe.offset(begin, end - begin)
        raw = pe.data[offset:offset + end - begin]
        bodies.append({"va": f"0x{begin:X}", "rva": f"0x{begin-pe.base:X}", "fileOffset": offset,
                       "endExclusive": f"0x{end:X}", "bytes": len(raw), "bytesHex": raw.hex(),
                       "sha256": hashlib.sha256(raw).hexdigest(),
                       "instructionCount": len(next(job for job in decoded if job["address"] == begin)["instructions"])})
    # Only bounded declaration/address records are retained from script.json.
    script = game / "IL2CPP Dump/script.json"
    addresses = {begin-pe.base for begin, _, _ in ranges} | {0x3338D10, 0x2DEB860}
    selected_script_records = []
    with script.open("r", encoding="utf-8-sig") as stream:
        lines = iter(enumerate(stream, 1))
        for line_number, line in lines:
            match = re.search(r'"Address": (\d+)', line)
            if match and int(match.group(1)) in addresses:
                following = [next(lines)[1].strip() for _ in range(3)]
                if any("ArrayPoolExtensions" in value for value in following) or len(selected_script_records) < 5:
                    selected_script_records.append({"line": line_number, "address": int(match.group(1)), "recordLines": following})

    verification = subprocess.run(["dotnet", "run", "--project", str(root / "tools/verify-buffers/VerifyBuffers.csproj"),
                                   "--configuration", "Release"], capture_output=True, text=True, timeout=60)
    verification_log = out / "managed-verification.log"
    verification_log.write_text(verification.stdout + verification.stderr, encoding="utf-8")
    marker = re.search(r"^BUFFERS_MANAGED_OK checks=(\d+)$", verification.stdout, re.M)
    if verification.returncode or not marker:
        raise ValueError("managed recording-pool verification did not pass")
    assembly = root / "out/managed/bsg.system.buffers/Release/netstandard2.1/bsg.system.buffers.dll"
    assembly_snapshot = out / "bsg.system.buffers.dll"
    shutil.copy2(assembly, assembly_snapshot)
    cecil_helper = out / "read-declarations.ps1"
    cecil_helper.write_text(CECIL_SCRIPT, encoding="utf-8")
    declaration_path = out / "managed-declarations.json"
    cecil = game / "SPT_Runtime/Mono.Cecil.dll"
    read = subprocess.run([shutil.which("pwsh"), "-NoProfile", "-File", str(cecil_helper),
        "-CecilPath", str(cecil), "-DummyPath", str(game / "IL2CPP Dump/DummyDll/bsg.system.buffers.dll"),
        "-ManagedPath", str(assembly_snapshot), "-OutputPath", str(declaration_path)], capture_output=True, text=True, timeout=30)
    if read.returncode:
        raise ValueError(read.stderr)
    managed_records = json.loads(declaration_path.read_text(encoding="utf-8-sig"))
    original, recovered = managed_records
    def signatures(record):
        return {row["name"]: sorted(method["signature"] for method in row["methods"]) for row in record["types"]}
    if signatures(original) != signatures(recovered):
        raise ValueError("reconstructed type/method signatures differ from reference declarations")

    source_root = root / "src/bsg.system.buffers"
    if not (source_root / "bsg.system.buffers.csproj").exists():
        source_root = root / "managed/bsg.system.buffers"
    sources = [root / "Directory.Build.props", source_root / "bsg.system.buffers.csproj",
        source_root / "Runtime/System/Buffers/ArrayPoolExtensions.cs", source_root / "Runtime/AssemblyContracts.cs",
        root / "tools/verify-buffers/VerifyBuffers.csproj", root / "tools/verify-buffers/Program.cs"]
    report = {"schemaVersion": 1, "recordedClientDate": "2026-12-08", "timeZone": "America/New_York",
        "scope": "Managed code reimplementation of bsg.system.buffers; no replacement-game build or runtime qualification.",
        "evidenceKind": "Ordinary read-only metadata/native-byte/Cecil inspection and reconstructed managed tests; not REA Evidence.",
        "nativeBinary": identity(binary), "metadata": identity(metadata), "registration": identity(registration),
        "declarationReferences": [identity(game / "IL2CPP Dump/dump.cs"), identity(script), identity(game / "IL2CPP Dump/DummyDll/bsg.system.buffers.dll")],
        "readerInputs": [identity(Path(__file__)), identity(Path(__file__).with_name("inspect_type_contracts.py")),
                         identity(Path(__file__).with_name("inspect_metadata107.py")), identity(Path(__file__).with_name("inspect_registration.py")),
                         identity(Path(__file__).with_name("inspect_runtime_startup.py")), identity(kind_header), identity(iced), identity(cecil)],
        "assemblyImage": image, "assemblyIdentity": contracts.assembly_identity(image), "typeDeclarations": declarations,
        "customAttributes": contracts.selected_attributes(image), "scriptAddressRecords": selected_script_records,
        "nativeBodies": bodies,
        "behavior": {"pairsOverload": "Visit the KeyValuePair<int,int>[] in array order. For each copied pair call Preallocate(pool,pair.Key,pair.Value). There is no eager pool/array/element-value validation.",
            "sizeCountOverload": "Allocate List<T[]>(count), clear it, rent count arrays using the supplied size, then enumerate the list and return arrays in rent order with clearArray=false; clear the list after successful enumeration.",
            "nativeAnchors": [
                {"address": "0x1829D4708", "meaning": "Load the eight-byte KeyValuePair; low32 bits supply size, high32 bits supply count before the generic overload call at 0x1829D4719."},
                {"address": "0x1829D47BC", "meaning": "Shared List constructor called with original count in EDX; script records identify the capacity constructor. Object allocation precedes this call."},
                {"address": "0x1829D47F0", "meaning": "Signed count test before pool dereference; nonpositive loop count skips all Rent calls."},
                {"address": "0x1829D4822", "meaning": "Virtual ArrayPool.Rent call uses pool as RCX and original size as EDX; result appended to the list."},
                {"address": "0x1829D4888", "meaning": "Enumerator construction begins after the rent loop has completed."},
                {"address": "0x1829D4974", "meaning": "R8D is zero before virtual Return at 0x1829D497F, corresponding to clearArray=false."},
                {"address": "0x1829D499B", "meaning": "List.Clear operations occur only after the return enumeration. The fully shared generic body has corresponding dispatch operations."}],
            "exceptionBehavior": ["Negative count is rejected by List capacity construction before the first pool access.",
                "A null pool is untouched for count=0 or an empty pair array, and dereferenced for a positive count.",
                "A null pair array fails when its array length is read, even if the pool is null.",
                "Negative size is forwarded to Rent when count is positive; validation belongs to the supplied pool.",
                "A Rent failure leaves prior rents unreturned; no recovery finally surrounds the rent loop.",
                "A Return failure stops further returns. The enumeration finally is outside rent acquisition and does not return remaining arrays.",
                "Pairs complete sequentially; a later pair failure does not undo earlier completed returns."],
            "proofBoundary": "Observed native instructions and source-address declarations support the reconstruction. Original methods were not executed; the recording-pool tests execute reconstructed source only."},
        "sourceInputs": [identity(path) for path in sources],
        "managedVerification": {"status": "passed", "exitCode": verification.returncode, "checks": int(marker.group(1)),
            "command": "dotnet run --project tools/verify-buffers/VerifyBuffers.csproj --configuration Release",
            "log": identity(verification_log), "artifactSnapshot": identity(assembly_snapshot),
            "signatureCheck": "All four reference type names and four method signatures match the compiled source assembly, including compiler-generated attributes.",
            "referenceFramework": "Original metadata references only mscorlib. Source verification targets netstandard2.1 and the compiled assembly references netstandard 2.1.0.0; both are core-framework-only dependency shapes, not byte-identical framework references.",
            "recordingPoolCases": ["byte/int/string generic paths", "rent-all-before-return ordering", "pair batch ordering", "zero count and empty pairs", "null inputs", "negative count/size and exception precedence", "mid-rent failure", "mid-return failure", "later-pair failure", "null rented-array forwarding", "clearArray=false"],
            "originalDummyMethodBodies": "Reference dummy methods contain declaration stubs; they were not used as recovered behavior."},
        "coverage": {"originalTypeDefinitions": 4, "originalMethodDefinitions": 4, "handwrittenTypeDefinitions": 1,
            "handwrittenMethodDefinitions": 2, "compilerPatternTypes": 2, "compilerPatternConstructors": 2,
            "moduleTypeGenerated": True, "unsupportedPlaceholderBodies": 0,
            "status": "managed-verified", "frameworkDependenciesReimplemented": False},
        "retainedDetails": {"nativeInstructions": identity(decoded_path), "decoderHelper": identity(helper),
                            "managedDeclarationsAndIl": identity(declaration_path), "declarationHelper": identity(cecil_helper)},
        "executionBoundary": {"originalGameExecuted": False, "originalNativeMethodsCalled": False,
                              "unityEditorLaunched": False, "gameNativeBuildRun": False,
                              "reconstructedManagedSourceExecuted": True, "originalInputsModified": False},
        "limitations": ["Shared generic function addresses are corroborated with the existing dump/script records; complete dump producer provenance is still unavailable.",
                        "Compiler-generated attribute implementations use the C# 11 compiler pattern already documented in the source workspace; their native reference bodies are not original source files.",
                        "The supplied ArrayPool and framework List implementations are dependencies, not newly recovered source.",
                        "No claims are made about game runtime, UnityPlayer, metadata replacement, loader hooks, or original assets."]}
    destination = root / "evidence/buffers-recovery.json"
    destination.write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
    print(json.dumps({"output": str(destination), "status": "managed-verified", "checks": int(marker.group(1)),
                      "types": image["typeCount"], "methods": sum(len(row["methods"]) for row in declarations)}, indent=2))


if __name__ == "__main__":
    main()

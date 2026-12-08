"""Verify the recovered game type-keyed store and publish its compact evidence."""
import json
from pathlib import Path
import re
import shutil
import subprocess

from inspect_item_types import CECIL
from inspect_registration import fingerprint


def main():
    root = Path(__file__).resolve().parents[1]
    game = root.parent.parent
    output = root / "out/types-dictionary/validation"
    output.mkdir(parents=True, exist_ok=True)
    project = root / "tools/verify-types-dictionary/VerifyTypesDictionary.csproj"
    test = subprocess.run(["dotnet", "run", "--project", str(project), "--configuration", "Release", "--verbosity", "quiet"], capture_output=True, text=True, timeout=60)
    log = output / "managed.log"
    log.write_text(test.stdout + test.stderr)
    marker = re.search(r"TYPES_DICTIONARY_OK methods=10 checks=(\d+)", test.stdout)
    if test.returncode or not marker:
        raise ValueError("type dictionary managed verification failed; inspect " + str(log))
    built = root / "out/managed/VerifyTypesDictionary/Release/net9.0/GameAssembly.TypesDictionary.Verification.dll"
    snapshots = output / "managed"
    snapshots.mkdir(exist_ok=True)
    shutil.copyfile(built, snapshots / "NewAssembly.dll")
    script = output / "read-contracts.ps1"
    script.write_text(CECIL.replace("@('ItemTemplate.Types','ItemComponent.Types')", "@('NewAssembly')"))
    contracts_path = output / "contracts.json"
    cecil = game / "SPT_Runtime/Mono.Cecil.dll"
    read = subprocess.run(["pwsh", "-NoProfile", "-File", str(script), "-CecilPath", str(cecil),
                           "-DummyDirectory", str(game / "IL2CPP Dump/DummyDll"), "-ManagedDirectory", str(snapshots),
                           "-OutputPath", str(contracts_path)], capture_output=True, text=True, timeout=30)
    if read.returncode:
        raise ValueError("type dictionary contract inspection failed")
    records = json.loads(contracts_path.read_text(encoding="utf-8-sig"))
    def selected(source):
        record = next(item for item in records if item["source"] == source)
        declaration = next(item for item in record["types"] if item["name"] == "TypesDictionary`1")
        for method in declaration["methods"]:
            method.pop("body")
        return declaration
    if selected("original-dummy") != selected("reconstructed-managed"):
        raise ValueError("compiled type contract differs from original; inspect " + str(contracts_path))
    native_path = root / "out/types-dictionary/native-evidence.json"
    native = json.loads(native_path.read_text())
    original = next(item for item in native["assembly"]["types"] if item["name"] == "TypesDictionary`1")
    descriptions = {
        3: ("Return the underlying dictionary's live ValueCollection.", ["0x183AAF9E0"]),
        4: ("Dictionary.ContainsKey: FindEntry >= 0.", ["0x183AAFA1E", "0x183AAFA23", "0x183AAFA26"]),
        5: ("Insert explicit key and converted GT value with duplicate-key throwing behavior.", ["0x182D76794", "0x182D767B0"]),
        6: ("Insert under typeof(GT), obtained from the generic method's type handle; not the object's runtime type.", ["0x182D76B51", "0x182D76B56", "0x182D76B5F", "0x182D76C3C"]),
        7: ("TryGetValue(typeof(GT)); cast a found value, return default(GT) when missing.", ["0x182D7685D", "0x182D76866", "0x182D76893", "0x182D7689C", "0x182D76F9D"]),
        8: ("TryGetValue(explicit key); cast a found value, return default(GT) when missing.", ["0x182D769A7", "0x182D769B0", "0x182D771A5"]),
        9: ("Remove the supplied Type key and return Dictionary.Remove's Boolean result.", ["0x183AAFA60"]),
        10: ("Call element.GetType, remove that runtime Type key; value identity/equality is not consulted.", ["0x183AAFA81", "0x183AAFA86", "0x183AAFA8D", "0x183AAFAB6"]),
        11: ("Clear the existing dictionary instance.", ["0x183AAFAF0"]),
        12: ("Allocate a default Dictionary<Type,T> and store it in the readonly field.", ["0x183AAFB24", "0x183AAFB3E", "0x183AAFB4A"]),
    }
    instructions = {f"0x{instruction['address']:X}": instruction for body in native["bodies"] for fragment in body["fragments"] for instruction in fragment["instructions"]}
    bodies = {body["nativeVA"]: body for body in native["bodies"]}
    methods = []
    for method in original["methods"]:
        slot = method["token"] & 0xFFFFFF
        text, anchors = descriptions[slot]
        if any(anchor not in instructions for anchor in anchors):
            raise ValueError("reviewed native anchor is absent")
        entry_points = sorted({row["nativeVA"] for row in method["genericNativeMappings"] if row["nativeVA"]})
        if not entry_points or any(not bodies[entry]["fragments"] for entry in entry_points):
            raise ValueError("a selected generic native body is not decoded")
        methods.append({"originalToken": f"0x{method['token']:08X}", "dummyToken": f"0x{method['token']:08X}",
                        "methodIndex": method["methodIndex"], "method": method["name"], "sourceFile": "TypesDictionary.cs",
                        "status": "managed-verified", "behavior": text, "nativeEntryPoints": entry_points,
                        "keyInstructions": [instructions[anchor] for anchor in anchors]})
    source = root / "src/NewAssembly/TypesDictionary.cs"
    report = {"schemaVersion": 1, "assembly": "NewAssembly", "scope": "TypesDictionary<T> independent source/type verification; DataProvider coverage is recorded separately in evidence/data-provider-recovery.json.",
              "evidenceKind": "Offline original native/metadata inspection and reconstructed managed execution; no original methods executed.",
              "binary": native["binary"], "metadata": native["metadata"], "registration": native["registration"],
              "typeDefinitionIndex": original["typeDefinitionIndex"], "originalTypeToken": f"0x{original['token']:08X}",
              "originalCounts": {"types": 1, "methods": 10, "fields": 1}, "reviewedMethods": methods,
              "runtimeTypeHandleConversion": native["runtimeTypeHandleConversion"], "nativeEvidence": fingerprint(native_path),
              "source": fingerprint(source), "compiledTypeContract": "flags, parent, interfaces, class generic constraints, field, property, method signatures and flags matched",
              "contractEvidence": fingerprint(contracts_path), "managedVerification": {"checks": int(marker[1]), "log": fingerprint(log), "assembly": fingerprint(built)},
              "sourceInputs": [fingerprint(path) for path in [source, project, project.with_name("Program.cs"), Path(__file__), root / "tools/inspect_types_dictionary.py", root / "Directory.Build.props"]],
              "limitations": ["Native instructions are statically reviewed; the installed game's runtime behavior is not executed.",
                              "Generic reference and fully shared native bodies are paired by registration. SDK dictionary and cast behavior implement the corresponding managed operations.",
                              "The verifier compiles the actual selected source type in isolation; full NewAssembly/DataProvider verification is recorded separately.",
                              "The annotation helper is a derived metadata-only DLL reference; its framework scope normalization is independently verified by the reference preparer audit."]}
    destination = root / "evidence/types-dictionary-recovery.json"
    destination.write_text(json.dumps(report, indent=2)+"\n")
    print("TYPES_DICTIONARY_RECOVERY_OK methods=10 fields=1 checks=" + marker[1])


if __name__ == "__main__":
    main()

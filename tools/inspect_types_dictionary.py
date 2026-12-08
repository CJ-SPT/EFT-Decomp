"""Collect artifact-bound native evidence for the game's type-keyed data store.

The original game assembly is read as bytes. It is never loaded or executed.
Decoded instructions are observations, not automatically recovered C# bodies.
"""
import hashlib
import json
from pathlib import Path
import re
import struct

from inspect_item_types import bounded_contracts
from inspect_pool_tools_behavior import decode_fragments, REVIEWED_SHA256
from inspect_registration import fingerprint
from inspect_runtime_startup import StartupPE
from inspect_type_contracts import Contracts


def main():
    root = Path(__file__).resolve().parents[1]
    game = root.parent.parent
    binary = game / "GameAssembly.dll"
    metadata = game / "EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat"
    registration_path = root / "evidence/registration-feasibility.json"
    registration = json.loads(registration_path.read_text())
    pe = StartupPE(binary)
    if hashlib.sha256(pe.data).hexdigest() != REVIEWED_SHA256 or fingerprint(metadata)["sha256"] != registration["metadata"]["sha256"]:
        raise ValueError("native/metadata inputs differ from reviewed registration evidence")
    header = Path(r"F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h")
    kinds = {int(value, 16): name for name, value in re.findall(r"IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9A-Fa-f]+)", header.read_text())}
    contracts = Contracts(pe, metadata.read_bytes(), registration, kinds)
    selected = bounded_contracts(contracts, registration, ["NewAssembly"])[0]
    methods = [method for owner in selected["types"] for method in owner["methods"]]
    seeds = {int(mapping["nativeVA"], 16) for method in methods for mapping in method["genericNativeMappings"] if mapping["nativeVA"]}
    seeds.update(pe.base + int(method["moduleNativeRVA"], 16) for method in methods if method["moduleNativeRVA"])
    handle_methods = []
    for index, method in enumerate(contracts.tables["methods"]):
        owner = contracts.tables["typeDefinitions"][method["declaringType"]]
        if owner["namespace"] != "System" or owner["name"] != "Type" or method["name"] != "GetTypeFromHandle":
            continue
        module = contracts.modules["mscorlib.dll"]
        slot = (method["token"] & 0xFFFFFF) - 1
        address = pe.q(pe.offset(int(module["methodPointers"], 16), module["methodPointerCount"] * 8) + slot * 8)
        if not address:
            raise ValueError("System.Type.GetTypeFromHandle has no module-bound native entry")
        handle_methods.append({"methodIndex": index, "token": f"0x{method['token']:08X}", "nativeVA": f"0x{address:X}"})
        seeds.add(address)
    if len(handle_methods) != 1:
        raise ValueError("runtime type-handle conversion is not uniquely identified")
    regular = {seed for seed in seeds if pe.function(seed)}
    output = root / "out/types-dictionary/native"
    decoded, owners, details, helper = decode_fragments(pe, regular, output, game / "BepInEx/core/Iced.dll")
    calls = {instruction["nearTarget"] for job in decoded for instruction in job["instructions"]
             if instruction["flow"] in ("Call", "UnconditionalBranch") and "nearTarget" in instruction}
    bindings = {}
    table = contracts.tables["methods"]
    types = contracts.tables["typeDefinitions"]
    for index, method in enumerate(table):
        owner = types[method["declaringType"]]
        image = contracts.meta["images"][owner["imageIndex"]]
        module = contracts.modules.get(image["name"])
        slot = (method["token"] & 0xFFFFFF) - 1
        if not module or not 0 <= slot < module["methodPointerCount"]:
            continue
        pointer = pe.q(pe.offset(int(module["methodPointers"], 16), module["methodPointerCount"] * 8) + slot * 8)
        if pointer in calls:
            bindings.setdefault(pointer, []).append({"methodIndex": index, "image": image["name"], "namespace": owner["namespace"], "type": owner["name"], "method": method["name"]})
    fields = contracts.reg_fields
    specs = fields["methodSpecs"]
    pointers = registration["codeRegistrationCandidates"][0]["fields"]["genericMethodPointers"]
    mappings = fields["genericMethodTable"]
    for index in range(mappings["count"]):
        spec, pointer_index, _, _ = struct.unpack_from("<iiii", pe.data, mappings["offset"] + index * 16)
        if pointer_index < 0:
            continue
        if not 0 <= pointer_index < pointers["count"] or not 0 <= spec < specs["count"]:
            raise ValueError("generic registration index outside bounds")
        pointer = pe.q(pointers["fileOffset"] + pointer_index * 8)
        if pointer not in calls:
            continue
        method_index, class_inst, method_inst = struct.unpack_from("<iii", pe.data, specs["offset"] + spec * 12)
        method = table[method_index]
        owner = types[method["declaringType"]]
        record = {"methodIndex": method_index, "image": contracts.meta["images"][owner["imageIndex"]]["name"],
                  "namespace": owner["namespace"], "type": owner["name"], "method": method["name"],
                  "methodSpecIndex": spec, "classInstIndex": class_inst, "methodInstIndex": method_inst}
        bindings.setdefault(pointer, []).append(record)
    destination = root / "out/types-dictionary/native-evidence.json"
    destination.parent.mkdir(parents=True, exist_ok=True)
    body_records = []
    for seed in sorted(seeds):
        fragments = [job for job in decoded if owners[int(job["address"])] == seed]
        body_records.append({"nativeVA": f"0x{seed:X}", "nativeRVA": f"0x{seed-pe.base:X}",
                             "fragments": fragments,
                             "prefixHex": pe.data[pe.offset(seed):pe.offset(seed)+32].hex() if not fragments else None})
    report = {"schemaVersion": 1, "status": "native-observations-awaiting-source-review", "binary": fingerprint(binary),
              "metadata": fingerprint(metadata), "registration": fingerprint(registration_path), "assembly": selected,
              "bodies": body_records, "runtimeTypeHandleConversion": handle_methods,
              "callBindings": {f"0x{key:X}": value for key, value in bindings.items()},
              "decoderOutput": fingerprint(details), "decoderHelper": fingerprint(helper), "inspector": fingerprint(Path(__file__))}
    destination.write_text(json.dumps(report, indent=2)+"\n")
    for owner in selected["types"]:
        print(owner["namespace"], owner["name"])
        for method in owner["methods"]:
            addresses = sorted({m["nativeVA"] for m in method["genericNativeMappings"] if m["nativeVA"]})
            print(f"  {method['methodIndex']} 0x{method['token']:08X} {method['name']} {method['moduleNativeRVA']} {','.join(addresses)}")
    print(f"TYPES_DICTIONARY_NATIVE_COLLECTED bodies={len(body_records)} fragments={len(decoded)} report={destination}")


if __name__ == "__main__":
    main()

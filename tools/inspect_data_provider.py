"""Bind NewAssembly DataProvider recovery to original offline metadata/native bytes.

Ordinary Python/PE evidence; no target or Unity code is loaded or executed.
Detailed Iced decoding is reused from the hash-bound types-dictionary collection.
"""
import hashlib
import json
from pathlib import Path
import re
import struct

from inspect_registration import fingerprint
from inspect_runtime_startup import StartupPE
from inspect_type_contracts import Contracts, constant_value
from inspect_item_types import bounded_contracts
from inspect_assembly_graph import describe_type
from inspect_pool_tools_behavior import decode_fragments


def main():
    root = Path(__file__).resolve().parents[1]
    game = root.parent.parent
    cached = root / "out/types-dictionary/native-evidence.json"
    old = json.loads(cached.read_text())
    binary = game / "GameAssembly.dll"
    metadata_path = game / "EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat"
    registration_path = root / "evidence/registration-feasibility.json"
    registration = json.loads(registration_path.read_text())
    pe = StartupPE(binary)
    metadata = metadata_path.read_bytes()
    if hashlib.sha256(pe.data).hexdigest() != old["binary"]["sha256"] or hashlib.sha256(metadata).hexdigest() != old["metadata"]["sha256"]:
        raise ValueError("native collection differs from current original artifacts")
    header = Path("F:/Unity/Editor/6000.5.7f1/Editor/Data/il2cpp/libil2cpp/il2cpp-blob.h")
    kinds = {int(v, 16): n for n, v in re.findall(r"IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9A-Fa-f]+)", header.read_text())}
    c = Contracts(pe, metadata, registration, kinds)
    assembly = bounded_contracts(c, registration, ["NewAssembly"])[0]
    for t in assembly["types"]:
        index = t["typeDefinitionIndex"]
        count = t["field_count"]
        offset_pointer = pe.q(c.reg_fields["fieldOffsets"]["offset"] + index*8)
        offset_array = pe.extent(count, offset_pointer, 4)
        offsets = list(struct.unpack_from(f"<{count}i", pe.data, offset_array)) if count else []
        size_pointer = pe.q(c.reg_fields["typeDefinitionsSizes"]["offset"] + index*8)
        t["nativeDefinitionSizes"] = dict(zip(("instanceSize","nativeSize","staticFieldsSize","threadStaticFieldsSize"), struct.unpack_from("<IiII",pe.data,pe.offset(size_pointer,16))))
        for f, offset in zip(t["fields"], offsets): f["nativeOffset"] = offset
    methods = c.tables["methods"]
    types = c.tables["typeDefinitions"]
    def method_identity(index):
        m = methods[index]
        owner = types[m["declaringType"]]
        start, count = m["parameterStart"], m["parameterCount"]
        return {"methodIndex": index, "image": c.meta["images"][owner["imageIndex"]]["name"],
            "declaringType": (owner["namespace"] + "." if owner["namespace"] else "") + owner["name"],
            "method": m["name"], "originalToken": f"0x{m['token']:08X}", "flags": m["flags"],
            "return": describe_type(c, m["returnType"]),
            "parameters": [] if count == 0 else
                [{**p, "type": describe_type(c, p["typeIndex"])} for p in c.tables["parameters"][start:start+count]]}
    def generic_arguments(index):
        if index < 0: return []
        address = pe.q(c.reg_fields["genericInsts"]["offset"] + index * 8)
        return [describe_type(c, i) for i in c.instances[address]["typeIndices"]]
    def usage(address):
        try:
            value = pe.q(pe.offset(address, 8))
        except ValueError:
            return None  # Runtime-filled globals in zero-initialized, non-file-backed PE data.
        if value >= 1 << 32 or not value & 1: return None
        kind, index = (value >> 29) & 7, (value & 0x1fffffff) >> 1
        row = {"address": f"0x{address:X}", "rawEncodedValue": f"0x{value:X}", "usageKind": kind, "decodedIndex": index}
        if kind in (1, 2):
            if index >= len(c.types): return None
            row["type"] = describe_type(c, index)
        elif kind == 3:
            if index >= len(methods): return None
            row["method"] = method_identity(index)
        elif kind == 6:
            field = c.reg_fields["methodSpecs"]
            if index >= field["count"]: return None
            method, class_inst, method_inst = struct.unpack_from("<iii", pe.data, field["offset"] + index * 12)
            row.update(method=method_identity(method), classArguments=generic_arguments(class_inst), methodArguments=generic_arguments(method_inst))
        elif kind == 5:
            literals, data = c.meta["sections"]["stringLiterals"], c.meta["sections"]["stringLiteralData"]
            if (index+2)*4 > literals["size"]: return None
            start, end = struct.unpack_from("<II", metadata, literals["offset"] + index*4)
            if not 0 <= start <= end <= data["size"]: raise ValueError("invalid string literal range")
            row.update(string=metadata[data["offset"]+start:data["offset"]+end].decode("utf-8"), metadataFileOffset=data["offset"]+start)
        else: return None
        return row
    wanted = [m for t in assembly["types"] if t["name"] != "TypesDictionary`1" for m in t["methods"] if not m["flags"] & 0x400]
    addresses = set()
    for m in wanted:
        if m["moduleNativeRVA"]: addresses.add(pe.base + int(m["moduleNativeRVA"], 16))
        addresses.update(int(r["nativeVA"], 16) for r in m["genericNativeMappings"])
    regular = {address for address in addresses if pe.function(address)}
    fresh, fresh_owners, decoder_output, decoder_helper = decode_fragments(pe, regular, root/"out/data-provider/native", game/"BepInEx/core/Iced.dll")
    bodies, globals_seen = [], set()
    cache_bodies = {int(b["nativeVA"], 16): b for b in old["bodies"]}
    for m in wanted:
        addresses = ({pe.base + int(m["moduleNativeRVA"], 16)} if m["moduleNativeRVA"] else set())
        addresses.update(int(r["nativeVA"], 16) for r in m["genericNativeMappings"])
        if not addresses: raise ValueError("concrete method has no registered native variant")
        for va in sorted(addresses):
            cached_body = cache_bodies[va]
            fragments = cached_body["fragments"]
            reproduced = [f for f in fresh if fresh_owners[int(f["address"])] == va]
            if sorted(fragments, key=lambda f:f["address"]) != sorted(reproduced, key=lambda f:f["address"]):
                raise ValueError("fresh Iced decode differs from original native collection")
            ranges = []
            for fragment in fragments:
                begin = int(fragment["address"])
                instructions = fragment["instructions"]
                end = instructions[-1]["address"] + instructions[-1]["length"]
                if begin != instructions[0]["address"]: raise ValueError("fragment entry mismatch")
                raw = pe.data[pe.offset(begin, end-begin):pe.offset(begin, end-begin)+end-begin]
                ranges.append({"nativeVA": f"0x{begin:X}", "lengthBytes": len(raw), "sha256": hashlib.sha256(raw).hexdigest(), "bytesHex": raw.hex()})
                globals_seen.update(i["memoryAddress"] for i in instructions if "memoryAddress" in i)
            if not fragments:
                length = 3 if m["token"] == 0x6000001 else 4
                raw = pe.data[pe.offset(va, length):pe.offset(va, length)+length]
                expected = "c20000" if m["token"] == 0x6000001 else "895110c3"
                if raw.hex() != expected: raise ValueError("compiler constructor bytes differ")
                ranges.append({"nativeVA": f"0x{va:X}", "lengthBytes": length, "sha256": hashlib.sha256(raw).hexdigest(), "bytesHex": raw.hex()})
            bodies.append({"originalToken": f"0x{m['token']:08X}", "method": m["name"], "nativeRVA": f"0x{va-pe.base:X}",
                "nativeVA": f"0x{va:X}", "ranges": ranges, "decodedFragmentCount": len(fragments)})
    bindings = [r for address in sorted(globals_seen) if (r := usage(address))]
    calls = {i["nearTarget"] for f in fresh for i in f["instructions"] if i["flow"] in ("Call", "UnconditionalBranch") and "nearTarget" in i}
    direct_bindings = []
    for address in sorted(calls):
        for binding in old["callBindings"].get(f"0x{address:X}", []):
            if "methodSpecIndex" in binding: continue
            identity = method_identity(binding["methodIndex"])
            module = c.modules[identity["image"]]
            slot = (int(identity["originalToken"], 16) & 0xffffff)-1
            actual = pe.q(pe.offset(int(module["methodPointers"],16)) + 8*slot)
            if actual != address: raise ValueError("direct method pointer differs from cached binding")
            direct_bindings.append({"nativeVA":f"0x{address:X}","method":identity})
    slots = []
    vtable = c.meta["sections"]["vtableMethods"]
    for ns, name, selected_slots in [("System", "RuntimeType", [13, 69, 160]), ("System", "String", [2]),
        ("System.Reflection", "Assembly", [20])]:
        t = next(t for t in types if t["namespace"] == ns and t["name"] == name)
        for slot in selected_slots:
            raw = struct.unpack_from("<I", metadata, vtable["offset"] + 4*(t["vtableStart"]+slot))[0]
            if raw >> 29 != 3: raise ValueError("selected vtable slot is not a MethodDef")
            slots.append({"type": ns+"."+name, "slot": slot, "nativeClassVtableOffset": f"0x{0x138+16*slot:X}",
                "rawEncodedValue": f"0x{raw:X}", "method": method_identity((raw & 0x1fffffff) >> 1)})
    stream_slots = []
    for name in ["IBitWriterStream", "IBitReaderStream", "ISyncDataContainer"]:
        t = next(t for t in types if t["name"] == name)
        stream_slots.extend({"interface": name, "slot": methods[i]["slot"], "method": method_identity(i)}
            for i in range(t["methodStart"], t["methodStart"]+t["method_count"]) if methods[i]["slot"] in [0,1,2,3,13,23])
    enum = next(t for t in assembly["types"] if t["name"] == "EDataLifeTime")
    defaults = {r["fieldIndex"]:r for r in c.tables["fieldDefaultValues"]}
    pool = c.meta["sections"]["fieldAndParameterDefaultValueData"]
    literals = []
    for local, f in enumerate(enum["fields"]):
        field_index = enum["fieldStart"] + local
        if field_index not in defaults: continue
        d=defaults[field_index]
        value,end=constant_value(metadata[pool["offset"]:pool["offset"]+pool["size"]],d["dataIndex"],c.types[d["typeIndex"]]["kind"])
        literals.append({"field":f["name"],"value":value,"metadataFileOffset":pool["offset"]+d["dataIndex"],
            "bytesHex":metadata[pool["offset"]+d["dataIndex"]:pool["offset"]+end].hex()})
    inputs = [cached, binary, metadata_path, registration_path, header, Path(__file__), root/"tools/inspect_types_dictionary.py",
        root/"tools/inspect_item_types.py", root/"tools/inspect_assembly_graph.py", root/"tools/inspect_type_contracts.py",
        root/"tools/inspect_runtime_startup.py", root/"tools/inspect_registration.py", root/"tools/inspect_pool_tools_behavior.py",
        game/"BepInEx/core/Iced.dll", decoder_output, decoder_helper,
        header.parent/"il2cpp-class-internals.h", header.parent/"vm/GlobalMetadata.cpp"]
    report = {"schemaVersion":1,"evidenceKind":"ordinary offline PE/metadata reads + hash-bound cached Iced observations; no target execution",
        "sourceInputs":[fingerprint(p) for p in inputs],"assembly":assembly,"nativeBodies":bodies,"metadataUsageBindings":bindings,
        "virtualSlots":slots,"interfaceSlots":stream_slots,"enumLiterals":literals,"directMethodBindings":direct_bindings,
        "reproducedDecoderValidation":{"status":"passed", "nonLeafVariants":len(regular), "fragments":len(fresh),
            "comparison":"fresh installed-Iced decode equals every cached selected fragment; compiler leaves match exact bytes"},
        "limitations":["Decoded instructions remain in the hash-bound out/types-dictionary/native-evidence.json input.",
            "SDK BCL/BitPacking/Unity implementations remain DLL dependencies; no original network-runtime parity is implied."]}
    output=root/"evidence/data-provider-native.json"
    output.write_text(json.dumps(report,indent=2)+"\n")
    print("DATA_PROVIDER_NATIVE_OK methods="+str(len(wanted))+" variants="+str(len(bodies)))


if __name__ == "__main__":
    main()

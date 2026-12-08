"""Offline original AnimationSystem.Types contracts and bounded native evidence.

Uses ordinary Python/PE reads and the installed Iced decoder. Target code is
never loaded or executed; source reconstruction is reviewed against these bytes.
"""
from __future__ import annotations

import argparse
import hashlib
import json
from pathlib import Path
import re
import struct

from inspect_registration import fingerprint
from inspect_runtime_startup import StartupPE, decode
from inspect_type_contracts import Contracts, RUNTIME_SOURCES
from inspect_assembly_graph import assembly_identity, generic_parameters, describe_type, member_rows
from inspect_metadata107 import validate_outputs

REVIEWED_BINARY = "7a3d51b010301b32a6b92879d86ef1e79b799d41ddaad92eace72a11db7015a3"
EXPECTED = {1: (0x6C2000, 3), 2: (0x6C2010, 4), 3: (0x6C2020, 7),
            4: (0x6C2030, 48), 5: (0x6C2060, 51)}
EXPECTED_BYTES = {
    1: "c20000", 2: "895110c3", 3: "891144894104c3",
    4: "8b442428f30f10442438f30f104c244089410c8b442430894110f30f115104f30f114114f30f114918891144884908c3",
    5: "40534883ec20488bc2488bd9488bc833d2e84a35db043b0374113b430c740c3b43100f94c04883c4205bc3b0014883c4205bc3",
}


def assembly_contract(c, registration, image):
    """This assembly's generic methods are abstract: no code pointer is implied."""
    result = []
    module = c.modules[image["name"]]
    array = c.pe.offset(int(module["methodPointers"], 16), module["methodPointerCount"] * 8)
    for index in range(image["typeStart"], image["typeStart"] + image["typeCount"]):
        t = c.tables["typeDefinitions"][index]
        count = t["field_count"]
        offsets = c.pe.q(c.reg_fields["fieldOffsets"]["offset"] + index * 8)
        fields = []
        for i, f in enumerate(member_rows(c.tables["fields"], t["fieldStart"], count)):
            fields.append({**f, "type": describe_type(c, f["typeIndex"]),
                "nativeOffset": struct.unpack_from("<i", c.pe.data, c.pe.extent(count, offsets, 4) + i * 4)[0]})
        size_pointer = c.pe.q(c.reg_fields["typeDefinitionsSizes"]["offset"] + index * 8)
        sizes = dict(zip(("instance_size", "native_size", "static_fields_size", "thread_static_fields_size"),
            struct.unpack_from("<IiII", c.pe.data, c.pe.offset(size_pointer, 16))))
        methods = []
        for m in member_rows(c.tables["methods"], t["methodStart"], t["method_count"]):
            pointer = c.pe.q(array + 8 * ((m["token"] & 0xFFFFFF) - 1))
            if bool(m["flags"] & 0x400) != (pointer == 0):
                raise ValueError("abstract/native pointer classification differs")
            methods.append({**m, "return": describe_type(c, m["returnType"]),
                "parameters": [{**p, "type": describe_type(c, p["typeIndex"])}
                    for p in member_rows(c.tables["parameters"], m["parameterStart"], m["parameterCount"])],
                "genericParameters": generic_parameters(c, m["genericContainerIndex"]),
                "moduleNativeRVA": f"0x{pointer-c.pe.base:X}" if pointer else None})
        section = c.meta["sections"]["interfaces"]
        width = c.meta["serializedIndexWidths"]["typeIndex"]
        interfaces = [describe_type(c, int.from_bytes(c.metadata[section["offset"] + j * width:section["offset"] + (j+1) * width], "little"))
            for j in range(max(0, t["interfacesStart"]), t["interfacesStart"] + t["interfaces_count"])]
        result.append({"typeDefinitionIndex": index, **t, "fields": fields, "methods": methods,
            "parentType": describe_type(c, t["parentIndex"]) if t["parentIndex"] >= 0 else None,
            "interfaces": interfaces, "genericParameters": generic_parameters(c, t["genericContainerIndex"]),
            "nativeDefinitionSizes": sizes,
            "properties": member_rows(c.tables["properties"], t["propertyStart"], t["property_count"]),
            "events": [{**e, "type": describe_type(c, e["typeIndex"])}
                for e in member_rows(c.tables["events"], t["eventStart"], t["event_count"])]})
    return {"assemblyImage": image, "assemblyIdentity": assembly_identity(c, image),
        "types": result, "customAttributes": c.selected_attributes(image)}


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--binary", type=Path, required=True)
    p.add_argument("--metadata", type=Path, required=True)
    p.add_argument("--registration", type=Path, required=True)
    p.add_argument("--runtime-root", type=Path, required=True)
    p.add_argument("--iced", type=Path, required=True)
    p.add_argument("--output", type=Path, required=True)
    p.add_argument("--out", type=Path, required=True)
    a = p.parse_args()
    inputs = [a.binary, a.metadata, a.registration, a.iced] + [a.runtime_root / n for n in RUNTIME_SOURCES]
    inputs += [Path(__file__).with_name(n) for n in ["inspect_animation_types.py", "inspect_registration.py",
        "inspect_runtime_startup.py", "inspect_metadata107.py", "inspect_type_contracts.py", "inspect_assembly_graph.py"]]
    validate_outputs([a.output, a.out / "decode-input.json"], inputs)
    pe = StartupPE(a.binary)
    metadata = a.metadata.read_bytes()
    registration = json.loads(a.registration.read_text())
    if hashlib.sha256(pe.data).hexdigest() != REVIEWED_BINARY:
        raise ValueError("native reconstruction is reviewed for a different binary")
    if registration["binary"]["sha256"] != REVIEWED_BINARY or registration["metadata"]["sha256"] != hashlib.sha256(metadata).hexdigest():
        raise ValueError("registration evidence hash mismatch")
    kinds = {int(v, 16): n for n, v in re.findall(r"IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9a-fA-F]+)",
        (a.runtime_root / "il2cpp-blob.h").read_text(encoding="utf-8-sig"))}
    c = Contracts(pe, metadata, registration, kinds)
    image = next(i for i in c.meta["images"] if i["name"] == "AnimationSystem.Types.dll")
    contract = assembly_contract(c, registration, image)
    methods = [m for t in contract["types"] for m in t["methods"]]
    concrete = [m for m in methods if not m["flags"] & 0x400]
    if len(methods) != 72 or len(concrete) != 5 or {m["token"] & 0xFFFFFF for m in concrete} != set(EXPECTED):
        raise ValueError("unexpected assembly method contract")
    ranges, bodies = [], []
    for m in concrete:
        rid = m["token"] & 0xFFFFFF
        rva, length = EXPECTED[rid]
        if int(m["moduleNativeRVA"], 16) != rva:
            raise ValueError("module token/native pointer mismatch")
        va = pe.base + rva
        offset = pe.offset(va, length)
        raw = pe.data[offset:offset + length]
        if raw.hex() != EXPECTED_BYTES[rid]:
            raise ValueError("reviewed body bytes differ")
        unwind = pe.function(va)
        if rid == 5 and (not unwind or unwind[:2] != (va, va + length)):
            raise ValueError("IsName unwind bounds mismatch")
        ranges.append((va, va + length, unwind[2] if unwind else 0))
        bodies.append({"originalToken": f"0x{m['token']:08X}", "nativeRVA": f"0x{rva:X}",
            "fileOffset": offset, "lengthBytes": length, "bytesHex": raw.hex(),
            "sha256": hashlib.sha256(raw).hexdigest(),
            "boundaryEvidence": "exact PE unwind range" if unwind else "leaf instruction sequence through RET; next bytes are INT3 padding"})
    decoded, decoded_path, helper = decode(pe, ranges, a.out, a.iced)
    for body, instructions in zip(bodies, decoded):
        body["instructions"] = [{**i, "address": f"0x{i['address']:X}"} for i in instructions["instructions"]]
    unity = next(i for i in c.meta["images"] if i["name"] == "UnityEngine.AnimationModule.dll")
    animator = next(t for t in c.tables["typeDefinitions"][unity["typeStart"]:unity["typeStart"] + unity["typeCount"]]
                    if t["namespace"] == "UnityEngine" and t["name"] == "Animator")
    hash_method = next(m for m in c.tables["methods"][animator["methodStart"]:animator["methodStart"] + animator["method_count"]]
                       if m["name"] == "StringToHash" and m["parameterCount"] == 1)
    module = c.modules[unity["name"]]
    pointer = pe.q(pe.offset(int(module["methodPointers"], 16)) + 8 * ((hash_method["token"] & 0xFFFFFF) - 1))
    call = next(i for i in decoded[-1]["instructions"] if i["flow"] == "Call")
    if pointer != call["nearTarget"] or pointer - pe.base != 0x54755C0:
        raise ValueError("IsName callee differs from Animator.StringToHash module pointer")
    runtime = sum(bool(m["iflags"] & 0x1000) or (m["iflags"] & 3 == 3) for m in methods)
    pinvoke = sum(bool(m["flags"] & 0x2000) for m in methods)
    if runtime or pinvoke:
        raise ValueError("unexpected runtime/PInvoke member")
    summary = {"types": image["typeCount"], "methods": len(methods), "fields": sum(t["field_count"] for t in contract["types"]),
        "properties": sum(t["property_count"] for t in contract["types"]), "events": sum(t["event_count"] for t in contract["types"]),
        "abstractMethods": len(methods) - len(concrete), "runtimeMethods": runtime, "pinvokeMethods": pinvoke, "concreteMethods": len(concrete),
        "businessConcreteMethods": 3, "compilerAttributeConstructors": 2, "genericMethods": 2}
    report = {"schemaVersion": 1, "evidenceKind": "ordinary offline shell/Python PE + metadata reads; installed Iced decode",
        "sourceInputs": [fingerprint(i) for i in inputs], "assembly": "AnimationSystem.Types", "summary": summary,
        "contract": contract, "nativeBodies": bodies,
        "hashDependency": {"assembly": unity["name"], "type": "UnityEngine.Animator", "method": "StringToHash",
            "originalToken": f"0x{hash_method['token']:08X}", "nativeRVA": f"0x{pointer - pe.base:X}",
            "pairing": "IsName direct call target equals original module methodPointers[token RID-1]"},
        "reconstruction": {"constructors": "direct assignment of each argument; no validation or arithmetic",
            "IsName": "hash = Animator.StringToHash(name); fullPathHash == hash || shortNameHash == hash || nameHash == hash",
            "compilerConstructors": "EmbeddedAttribute has no field effects; RefSafetyRulesAttribute stores Version"},
        "limitations": ["Interface declarations contain no original behavior to recover.",
            "UnityEngine.Animator.StringToHash remains an external DLL dependency; no engine hash implementation is inferred or executed.",
            "Managed tests can prove dispatch and comparison against a test-only hash substitute, not Unity runtime behavior."]}
    a.output.parent.mkdir(parents=True, exist_ok=True)
    a.output.write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
    print(json.dumps({"output": str(a.output), **summary, "nativeBodiesValidated": len(bodies)}))


if __name__ == "__main__":
    main()

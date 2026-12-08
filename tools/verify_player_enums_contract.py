"""Compare a rebuilt PlayerEnums native/metadata pair with saved game contracts.

Canonical names and signatures are compared without requiring stable metadata
indices, token ordering, or native addresses. Missing/extra attributes are errors.
"""
from __future__ import annotations

import argparse
from collections import Counter
from datetime import datetime, timezone
import hashlib
import json
from pathlib import Path
import re
import struct
import sys

import inspect_metadata107 as metadata107
import inspect_type_contracts as type_contracts
from inspect_registration import PE


def type_name(row):
    if row.get("declaringType"):
        return type_name(row["declaringType"]) + "+" + row.get("name", "?")
    return (row.get("namespace", "") + "." if row.get("namespace") else "") + row.get("name", "?")


def type_identity(row):
    if row is None:
        return None
    kind = row.get("kind")
    if "name" in row:
        identity = row.get("image", "") + "::" + type_name(row)
    elif "definition" in row:
        identity = type_identity(row["definition"]) + "[" + ",".join(type_identity(a) for a in row.get("arguments", [])) + "]"
    elif "element" in row:
        identity = type_identity(row["element"]) + ("[]" if kind == "SZARRAY" else "*")
    elif "genericParameterIndex" in row:
        # No selected PlayerEnums declarations are generic. Be explicit if that
        # boundary changes; global generic parameter indices are not identities.
        identity = "<unresolved-generic-parameter>"
    else:
        identity = "<unresolved:" + str(kind) + ">"
    return identity + ("&" if row.get("byref") else "")


def declaration_identity(row):
    return (row["namespace"] + "." if row["namespace"] else "") + row["name"]


def method_identity(row):
    return row["name"] + "(" + ",".join(type_identity(p["type"]) for p in row["parameters"]) + ")"


def default_identity(field):
    default = field.get("default")
    if default is None:
        return None
    kind = default["type"]["kind"]
    value = {"type": type_identity(default["type"]), "kind": kind}
    if kind in ("R4", "R8"):
        # Preserve IEEE sign bits/payloads instead of relying on decimal output.
        value["ieeeBytes"] = default["rawBytes"].lower()
    else:
        value["value"] = default["value"]
    return value


def owner_tokens(report):
    assembly = report["assemblyIdentity"]
    result = {assembly["token"]: "assembly:" + assembly["name"],
              assembly["moduleToken"]: "module:" + report["assemblyImage"]["name"]}
    for c in report["selectedContracts"]:
        name = declaration_identity(c)
        result[f"0x{c['token']:08X}"] = "type:" + name
        for f in c["fields"]:
            result[f"0x{f['token']:08X}"] = "field:" + name + "." + f["name"]
        for m in c["methods"]:
            method = name + "." + method_identity(m)
            result[f"0x{m['token']:08X}"] = "method:" + method
            for i, p in enumerate(m["parameters"]):
                result[f"0x{p['token']:08X}"] = "parameter:" + method + f"[{i}]"
    return result


def attribute_identity(row):
    def value(v):
        result = {"kind": v["kind"], "value": v["value"]}
        if "enumType" in v:
            result["enumType"] = type_identity(v["enumType"])
        return result
    return {"attribute": (row["attributeNamespace"] + "." if row["attributeNamespace"] else "") + row["attributeName"],
        "constructorArguments": [value(v) for v in row["constructorArguments"]],
        "fields": sorted([{"name": v["memberName"], **value(v)} for v in row["fields"]], key=lambda v: v["name"]),
        "properties": sorted([{"name": v["memberName"], **value(v)} for v in row["properties"]], key=lambda v: v["name"])}


def canonical_attributes(report):
    tokens = owner_tokens(report)
    result = {}
    unresolved = []
    for group in report["customAttributes"]:
        token = group["ownerToken"]
        owner = tokens.get(token)
        if owner is None:
            unresolved.append(token)
            continue
        for attribute in group["attributes"]:
            encoded = json.dumps(attribute_identity(attribute), sort_keys=True, separators=(",", ":"))
            result.setdefault(owner, Counter())[encoded] += 1
    return result, unresolved


def compare(reference, candidate):
    counts = Counter()
    mismatches = []
    def equal(path, expected, observed, category):
        counts[category] += 1
        if expected != observed:
            mismatches.append({"contract": path, "expected": expected, "observed": observed})
    assembly_fields = ("name", "culture", "publicKey", "hashAlgorithm", "hashLength", "flags", "version", "publicKeyTokenRaw")
    for key in assembly_fields:
        equal("assembly." + key, reference["assemblyIdentity"][key], candidate["assemblyIdentity"][key], "assemblyIdentity")
    equal("assembly.references", sorted(r["name"] for r in reference["assemblyIdentity"]["references"]),
          sorted(r["name"] for r in candidate["assemblyIdentity"]["references"]), "assemblyReferences")
    expected_types = {declaration_identity(c): c for c in reference["selectedContracts"]}
    actual_types = {declaration_identity(c): c for c in candidate["selectedContracts"]}
    missing_types = sorted(expected_types.keys() - actual_types.keys())
    extra_types = sorted(actual_types.keys() - expected_types.keys())
    for name in missing_types:
        mismatches.append({"contract": "type:" + name, "expected": "present", "observed": "missing"})
    for name in extra_types:
        mismatches.append({"contract": "type:" + name, "expected": "absent", "observed": "extra"})
    for name in sorted(expected_types.keys() & actual_types.keys()):
        expected, actual = expected_types[name], actual_types[name]
        path = "type:" + name
        counts["matchedTypeIdentities"] += 1
        for key in ("flags", "bitfield", "metadataTypeKind", "method_count", "field_count", "property_count", "event_count",
                    "nested_type_count", "interfaces_count", "interface_offsets_count", "vtable_count"):
            equal(path + "." + key, expected[key], actual[key], "typeDeclarationProperties")
        equal(path + ".metadataParentType", type_identity(expected["metadataParentType"]),
              type_identity(actual["metadataParentType"]), "typeParentContracts")
        for key in ("instance_size", "native_size", "static_fields_size", "thread_static_fields_size"):
            equal(path + ".sizes." + key, expected["sizes"][key], actual["sizes"][key], "nativeTypeSizes")
        if "vtableContracts" in reference:
            expected_slots = reference["vtableContracts"].get(name)
            actual_slots = candidate.get("vtableContracts", {}).get(name)
            if expected_slots is None or actual_slots is None:
                equal(path + ".vtableMethods", expected_slots, actual_slots, "inheritedVtablePresence")
            else:
                for slot in range(max(len(expected_slots), len(actual_slots))):
                    equal(path + f".vtable[{slot}]",
                          expected_slots[slot] if slot < len(expected_slots) else None,
                          actual_slots[slot] if slot < len(actual_slots) else None,
                          "inheritedVtableMethodIdentities")
        expected_fields = {f["name"]: f for f in expected["fields"]}
        actual_fields = {f["name"]: f for f in actual["fields"]}
        equal(path + ".fieldNames", sorted(expected_fields), sorted(actual_fields), "fieldSets")
        for field in sorted(expected_fields.keys() & actual_fields.keys()):
            e, a = expected_fields[field], actual_fields[field]
            field_path = path + ".field:" + field
            counts["matchedFieldIdentities"] += 1
            equal(field_path + ".type", type_identity(e["type"]), type_identity(a["type"]), "fieldTypes")
            equal(field_path + ".flags", e["type"]["attrs"], a["type"]["attrs"], "fieldFlags")
            equal(field_path + ".nativeOffset", e["nativeOffset"], a["nativeOffset"], "nativeFieldOffsets")
            equal(field_path + ".default", default_identity(e), default_identity(a), "fieldConstants")
        expected_methods = {method_identity(m): m for m in expected["methods"]}
        actual_methods = {method_identity(m): m for m in actual["methods"]}
        equal(path + ".methodSignatures", sorted(expected_methods), sorted(actual_methods), "methodSets")
        for method in sorted(expected_methods.keys() & actual_methods.keys()):
            e, a = expected_methods[method], actual_methods[method]
            method_path = path + ".method:" + method
            counts["matchedMethodIdentities"] += 1
            for key in ("flags", "iflags", "parameterCount"):
                equal(method_path + "." + key, e[key], a[key], "methodFlagsAndCounts")
            equal(method_path + ".return", type_identity(e["return"]), type_identity(a["return"]), "methodReturnTypes")
            equal(method_path + ".parameterNames", [p["name"] for p in e["parameters"]],
                  [p["name"] for p in a["parameters"]], "methodParameterNames")
            equal(method_path + ".parameterFlags", [p["type"]["attrs"] for p in e["parameters"]],
                  [p["type"]["attrs"] for p in a["parameters"]], "methodParameterFlags")
    expected_attrs, expected_unresolved = canonical_attributes(reference)
    actual_attrs, actual_unresolved = canonical_attributes(candidate)
    for token in expected_unresolved:
        mismatches.append({"contract": "referenceAttributeOwner:" + token, "expected": "resolved owner", "observed": "unresolved"})
    for token in actual_unresolved:
        mismatches.append({"contract": "candidateAttributeOwner:" + token, "expected": "resolved owner", "observed": "unresolved"})
    for owner in sorted(expected_attrs.keys() | actual_attrs.keys()):
        e, a = expected_attrs.get(owner, Counter()), actual_attrs.get(owner, Counter())
        counts["attributeOwners"] += 1
        for encoded, count in (e - a).items():
            mismatches.append({"contract": owner + ".customAttribute", "expected": json.loads(encoded), "observed": "missing", "count": count})
        for encoded, count in (a - e).items():
            mismatches.append({"contract": owner + ".customAttribute", "expected": "absent", "observed": json.loads(encoded), "count": count})
    return {"status": "passed" if not mismatches else "failed", "checkCounts": dict(counts),
        "missingTypes": missing_types, "extraTypes": extra_types, "mismatchCount": len(mismatches), "mismatches": mismatches,
        "ignoredRemapping": ["metadata indices", "native addresses", "token row ordering", "attribute ordering"],
        "unassessedContracts": ["Original method instruction/behavior equivalence (separate execution evidence required).",
            "Runtime engine revision ABI, asset serialization, startup registration execution, and SPT integration.",
            "AOT generic closure beyond selected declaration contracts."]}


def vtable_contracts(inspected, image, metadata):
    section = inspected.meta["sections"]["vtableMethods"]
    result = {}
    for index in range(image["typeStart"], image["typeStart"] + image["typeCount"]):
        declaration = inspected.tables["typeDefinitions"][index]
        slots = []
        for slot in range(declaration["vtable_count"]):
            encoded = struct.unpack_from("<I", metadata, section["offset"] + 4 * (declaration["vtableStart"] + slot))[0]
            method_index = (encoded & 0x1FFFFFFE) >> 1
            if encoded >> 29 != 3 or not 0 <= method_index < len(inspected.tables["methods"]):
                raise ValueError("selected vtable slot is not a valid MethodDef; other encoded forms are unimplemented")
            method = inspected.tables["methods"][method_index]
            owner = inspected.tables["typeDefinitions"][method["declaringType"]]
            parameters = inspected.tables["parameters"][method["parameterStart"]:method["parameterStart"] + method["parameterCount"]]
            identity = {"declaringType": type_identity(inspected.describe_type(owner["byvalTypeIndex"])),
                "method": method["name"], "parameterTypes": [type_identity(inspected.describe_type(p["typeIndex"])) for p in parameters],
                "returnType": type_identity(inspected.describe_type(method["returnType"])),
                "flags": method["flags"], "iflags": method["iflags"]}
            if "<unresolved" in json.dumps(identity):
                raise ValueError("selected vtable signature contains an unresolved type identity")
            slots.append(identity)
        result[declaration_identity(declaration)] = slots
    return result


def decode_candidate(binary, metadata, registration, runtime_root):
    reg = json.loads(registration.read_text(encoding="utf-8-sig"))
    pe = PE(binary)
    data = metadata.read_bytes()
    if reg["binary"]["sha256"] != hashlib.sha256(pe.data).hexdigest() or reg["metadata"]["sha256"] != hashlib.sha256(data).hexdigest():
        raise ValueError("candidate registration evidence binary/metadata hashes do not match")
    names = (runtime_root / "il2cpp-blob.h").read_text(encoding="utf-8-sig")
    kind_names = {int(v, 16): n for n, v in re.findall(r"IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9a-fA-F]+)", names)}
    inspected = type_contracts.Contracts(pe, data, reg, kind_names)
    graph = inspected.validate()
    images = [i for i in inspected.meta["images"] if i["name"] == "PlayerEnums.dll"]
    if len(images) != 1:
        raise ValueError("candidate must contain exactly one PlayerEnums.dll image")
    image = images[0]
    selected = [inspected.selected_contract(inspected.tables["typeDefinitions"][i]["name"])
        for i in range(image["typeStart"], image["typeStart"] + image["typeCount"])]
    attributes = inspected.selected_attributes(image)
    assembly = inspected.assembly_identity(image)
    return {"binary": type_contracts.identity_data(binary, pe.data), "metadata": type_contracts.identity_data(metadata, data),
        "registration": metadata107.identity(registration), "assemblyImage": image, "assemblyIdentity": assembly,
        "selectedContracts": selected, "customAttributes": attributes,
        "vtableContracts": vtable_contracts(inspected, image, data),
        "structuralValidation": {"status": "passed" if not inspected.error_count else "failed",
            "errorCount": inspected.error_count, "firstErrors": inspected.errors, "checks": dict(inspected.checks)},
        "nativeGraphSummary": {k: graph[k] for k in ("registeredTypeEntries", "uniqueTypePointers", "genericInstances", "genericClasses")}}


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--binary", type=Path, required=True)
    parser.add_argument("--metadata", type=Path, required=True)
    parser.add_argument("--registration", type=Path, required=True)
    parser.add_argument("--reference", type=Path, default=Path(__file__).resolve().parent.parent / "evidence/type-contracts.json")
    parser.add_argument("--runtime-root", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    args = parser.parse_args(argv)
    try:
        readers = [Path(__file__), Path(type_contracts.__file__), Path(metadata107.__file__), Path(__file__).with_name("inspect_registration.py")]
        runtime = [args.runtime_root / s for s in type_contracts.RUNTIME_SOURCES]
        inputs = [args.binary, args.metadata, args.registration, args.reference] + readers + runtime
        metadata107.validate_outputs([args.output], inputs)
        reference = json.loads(args.reference.read_text(encoding="utf-8-sig"))
        if reference["validation"]["status"] != "passed":
            raise ValueError("reference type contract validation did not pass")
        # The saved declaration report intentionally leaves vtable contents
        # outside its scope. Bind its original artifacts before recovering this
        # additional ordered contract, without changing that frozen report.
        original_binary = Path(reference["binary"]["path"])
        original_metadata = Path(reference["metadata"]["path"])
        original_registration = Path(reference["registrationEvidence"]["path"])
        metadata107.validate_outputs([args.output], inputs + [original_binary, original_metadata, original_registration])
        for path, recorded in ((original_binary, reference["binary"]),
                               (original_metadata, reference["metadata"]),
                               (original_registration, reference["registrationEvidence"])):
            if metadata107.identity(path)["sha256"] != recorded["sha256"]:
                raise ValueError("original vtable source artifact differs from frozen reference identity")
        original = decode_candidate(original_binary, original_metadata, original_registration, args.runtime_root)
        if original["structuralValidation"]["status"] != "passed":
            raise ValueError("original vtable source structural validation failed")
        reference["vtableContracts"] = original["vtableContracts"]
        candidate = decode_candidate(args.binary, args.metadata, args.registration, args.runtime_root)
        comparison = compare(reference, candidate)
        if candidate["structuralValidation"]["status"] != "passed":
            comparison["status"] = "failed"
        report = {"schemaVersion": 1, "generatedAtUtc": datetime.now(timezone.utc).isoformat(),
            "scope": "Offline native/metadata PlayerEnums contract comparison; no target execution",
            "reference": metadata107.identity(args.reference), "readerInputs": [metadata107.identity(p) for p in readers],
            "runtimeSourceInputs": [metadata107.identity(p) for p in runtime],
            "originalVtableSourceInputs": [metadata107.identity(p) for p in (original_binary, original_metadata, original_registration)],
            "candidate": {k: v for k, v in candidate.items() if k not in ("selectedContracts", "customAttributes")},
            "comparison": comparison}
        args.output.parent.mkdir(parents=True, exist_ok=True)
        args.output.write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
        print(json.dumps({"output": str(args.output), "status": comparison["status"],
            "mismatchCount": comparison["mismatchCount"], "missingTypes": comparison["missingTypes"],
            "extraTypes": comparison["extraTypes"], "checkCounts": comparison["checkCounts"]}, indent=2))
        return 0 if comparison["status"] == "passed" else 1
    except (ValueError, OSError, KeyError, struct.error) as error:
        print(f"player-enums-contract: {error}", file=sys.stderr)
        return 2


if __name__ == "__main__":
    raise SystemExit(main())

"""Read original assembly identities, dependency closures and source contracts.

Assembly references are metadata declarations, not proof that every dependency
is used at runtime or that its implementation source is available.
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

COMPILER_TYPES = {("Microsoft.CodeAnalysis", "EmbeddedAttribute"),
                  ("System.Runtime.CompilerServices", "RefSafetyRulesAttribute")}
KNOWN_PACKAGES = ("Newtonsoft.", "DOTween", "Sirenix.", "Cinemachine", "Vuplex.",
    "Dissonance", "Microsoft.Extensions.", "Microsoft.Bcl.", "Coffee.", "PerfectCulling.",
    "Meta.XR.", "uLipSync.", "JBooth.", "com.rlabrecque.", "com.nvidia.", "ZLogger",
    "Utf8StringInterpolation", "websocket-sharp", "kcp")


def classification(name):
    if name in ("mscorlib", "System", "Mono.Security", "Microsoft.CSharp") or name.startswith("System."):
        family, basis = "framework", "standard framework-family assembly name"
    elif name.startswith(("UnityEngine", "Unity.")):
        family, basis = "unity-family", "Unity assembly/package name; exact package ownership not established"
    elif name.startswith(KNOWN_PACKAGES):
        family, basis = "third-party-family", "recognized package/vendor family name; shipped source provenance not established"
    elif name == "__Generated":
        family, basis = "generated", "generated assembly name"
    elif name.startswith(("Assembly-CSharp", "BSG.", "EFT", "Diz.", "bsg.", "Item", "AnimationSystem.")) or name in (
        "PoolTools", "LoopedQueue", "PlayerEnums", "NetworkPackets", "NetworkPackets.Serialization",
        "CoreServices", "CommonExtensions", "GlobalEvents", "Utils", "Comfort", "Comfort.Unity",
        "DependencyManager", "FilesChecker", "UnityProfilerWrapper", "UnityAsyncOperationsExtensions"):
        family, basis = "project-candidate", "name and client dependency context; original ownership/source provenance not proved"
    else:
        family, basis = "unidentified", "no reliable ownership classification from available artifact identities"
    return {"family": family, "basis": basis, "evidence": "name-based inference",
            "implementationSourceAvailability": "unknown"}


def transitive_closure(graph, start):
    found, pending = set(), list(graph[start])
    while pending:
        node = pending.pop()
        if node not in found:
            found.add(node)
            pending.extend(graph[node])
    found.discard(start)
    return found


def member_rows(table, start, count):
    if count == 0 and start == -1:
        return []
    if start < 0 or count < 0 or start > len(table) or count > len(table) - start:
        raise ValueError("member range outside table")
    return table[start:start + count]


def strongly_connected_components(graph):
    index, stack, on_stack, indices, low, result = 0, [], set(), {}, {}, []
    def visit(node):
        nonlocal index
        indices[node] = low[node] = index
        index += 1
        stack.append(node)
        on_stack.add(node)
        for dependency in sorted(graph[node]):
            if dependency not in indices:
                visit(dependency)
                low[node] = min(low[node], low[dependency])
            elif dependency in on_stack:
                low[node] = min(low[node], indices[dependency])
        if low[node] == indices[node]:
            component = []
            while True:
                item = stack.pop()
                on_stack.remove(item)
                component.append(item)
                if item == node:
                    break
            result.append(sorted(component))
    for node in sorted(graph):
        if node not in indices:
            visit(node)
    return sorted(result, key=lambda values: values[0])


def component_dependency_order(graph, components):
    component_for = {node: i for i, component in enumerate(components) for node in component}
    edges = {i: {component_for[d] for n in component for d in graph[n] if component_for[d] != i}
             for i, component in enumerate(components)}
    visited, result = set(), []
    def visit(component):
        if component in visited:
            return
        visited.add(component)
        for dependency in sorted(edges[component]):
            visit(dependency)
        result.append(component)
    for component in sorted(edges):
        visit(component)
    return result, edges


def assembly_identity(inspected, image):
    """Decode all fixed assembly fields; retain public-key data as opaque bytes.

    publicKeyIndex points into the string pool but the runtime casts its result
    to uint8_t*. It is binary data, not necessarily a UTF-8 string.
    """
    section = inspected.meta["sections"]["assemblies"]
    offset = section["offset"] + 68 * image["assemblyIndex"]
    values = struct.unpack_from("<iIIiiiiiIiIiiii8s", inspected.metadata, offset)
    (image_index, token, module_token, reference_start, reference_count, name_index,
     culture_index, public_key_index, hash_alg, hash_len, flags,
     major, minor, build, revision, public_key_token) = values
    strings = inspected.meta["sections"]["strings"]
    pool = inspected.metadata[strings["offset"]:strings["offset"] + strings["size"]]
    def text(index):
        if not 0 <= index < len(pool):
            raise ValueError("assembly string index outside pool")
        end = pool.find(b"\0", index)
        if end < 0:
            raise ValueError("unterminated assembly string")
        return pool[index:end].decode("utf-8")
    if not 0 <= public_key_index < len(pool):
        raise ValueError("assembly public key index outside pool")
    referenced = inspected.meta["sections"]["referencedAssemblies"]
    if reference_count < 0 or not ((reference_count == 0 and reference_start == -1) or
        (0 <= reference_start <= referenced["count"] and reference_count <= referenced["count"] - reference_start)):
        raise ValueError("assembly reference range outside table")
    refs = []
    for row in range(max(0, reference_start), reference_start + reference_count):
        if row >= referenced["count"]:
            raise ValueError("assembly reference range outside table")
        assembly_index = struct.unpack_from("<i", inspected.metadata, referenced["offset"] + row * 4)[0]
        if not 0 <= assembly_index < section["count"]:
            raise ValueError("assembly reference index outside table")
        ref_name_index = struct.unpack_from("<i", inspected.metadata, section["offset"] + 68 * assembly_index + 20)[0]
        refs.append({"assemblyIndex": assembly_index, "name": text(ref_name_index)})
    inspected.check(0 <= image_index < len(inspected.meta["images"]) and
        inspected.meta["images"][image_index]["assemblyIndex"] == image["assemblyIndex"],
        "graphAssemblyImageIdentity", "assembly/image mapping disagrees")
    return {"assemblyIndex": image["assemblyIndex"], "imageIndex": image_index,
        "name": text(name_index), "culture": text(culture_index), "version": f"{major}.{minor}.{build}.{revision}",
        "token": f"0x{token:08X}", "moduleToken": f"0x{module_token:08X}",
        "flags": f"0x{flags:08X}", "hashAlgorithm": hash_alg, "hashLength": hash_len,
        "publicKeyTokenRaw": public_key_token.hex(),
        "publicKeyData": {"stringPoolIndex": public_key_index,
            "boundedPrefix32Bytes": pool[public_key_index:public_key_index + 32].hex(),
            "scope": "opaque prefix; binary public-key blob length/meaning not decoded"},
        "referenceStart": reference_start, "referenceCount": reference_count, "references": refs,
        "metadataFileOffset": offset, "raw68Bytes": inspected.metadata[offset:offset + 68].hex()}


def generic_parameters(inspected, container_index):
    if container_index < 0:
        return []
    container = inspected.tables["genericContainers"][container_index]
    section = inspected.meta["sections"]["genericParameterConstraints"]
    width = inspected.meta["serializedIndexWidths"]["typeIndex"]
    result = []
    for i in range(container["genericParameterStart"], container["genericParameterStart"] + container["type_argc"]):
        parameter = inspected.tables["genericParameters"][i]
        constraints = []
        for j in range(parameter["constraintsStart"], parameter["constraintsStart"] + parameter["constraintsCount"]):
            value = int.from_bytes(inspected.metadata[section["offset"] + j * width:section["offset"] + (j + 1) * width], "little")
            constraints.append(describe_type(inspected, value))
        result.append({"genericParameterIndex": i, **parameter, "constraints": constraints})
    return result


def describe_type(inspected, index):
    result = inspected.describe_type(index)
    def enrich(row):
        if "genericParameterIndex" in row:
            parameter = inspected.tables["genericParameters"][row["genericParameterIndex"]]
            row["genericParameter"] = {"name": parameter["name"], "ordinal": parameter["num"],
                "flags": parameter["flags"], "ownerContainerIndex": parameter["ownerIndex"]}
        for key in ("definition", "element", "declaringType"):
            if key in row:
                enrich(row[key])
        for argument in row.get("arguments", []):
            enrich(argument)
    enrich(result)
    return result


def native_mappings(inspected, registration, method_indices):
    pe = inspected.pe
    fields = inspected.reg_fields
    code = registration["codeRegistrationCandidates"][0]["fields"]
    selected_specs = {}
    for i in range(fields["methodSpecs"]["count"]):
        definition, class_index, method_index = struct.unpack_from("<iii", pe.data, fields["methodSpecs"]["offset"] + 12 * i)
        if definition in method_indices:
            selected_specs[i] = (definition, class_index, method_index)
    mapped = {}
    for i in range(fields["genericMethodTable"]["count"]):
        spec, method, invoker, adjustor = struct.unpack_from("<iiii", pe.data, fields["genericMethodTable"]["offset"] + i * 16)
        if spec not in selected_specs:
            continue
        definition, class_index, method_index = selected_specs[spec]
        pointer = pe.q(code["genericMethodPointers"]["fileOffset"] + 8 * method)
        offset = pe.offset(pointer, 64)
        def arguments(instance_index):
            if instance_index < 0:
                return []
            instance_va = pe.q(fields["genericInsts"]["offset"] + instance_index * 8)
            return [describe_type(inspected, t) for t in inspected.instances[instance_va]["typeIndices"]]
        mapped.setdefault(definition, []).append({"methodSpecIndex": spec, "genericMethodTableIndex": i,
            "genericMethodPointerIndex": method, "invokerIndex": invoker, "adjustorThunkIndex": adjustor,
            "classArguments": arguments(class_index), "methodArguments": arguments(method_index),
            "nativeVA": f"0x{pointer:X}", "nativeRVA": f"0x{pointer - pe.base:X}",
            "nativeFileOffset": offset, "boundedPrefix64Bytes": pe.data[offset:offset + 64].hex()})
    return mapped


def assembly_contract(inspected, registration, image):
    pe, tables = inspected.pe, inspected.tables
    types = tables["typeDefinitions"][image["typeStart"]:image["typeStart"] + image["typeCount"]]
    selected_methods = {i for t in types for i in range(max(t["methodStart"], 0), t["methodStart"] + t["method_count"])}
    mappings = native_mappings(inspected, registration, selected_methods)
    module = inspected.modules[image["name"]]
    module_array = pe.offset(int(module["methodPointers"], 16), module["methodPointerCount"] * 8)
    defaults = {r["parameterIndex"]: r for r in tables["parameterDefaultValues"]}
    data_section = inspected.meta["sections"]["fieldAndParameterDefaultValueData"]
    pool = inspected.metadata[data_section["offset"]:data_section["offset"] + data_section["size"]]
    declarations = []
    for local, declaration in enumerate(types):
        index = image["typeStart"] + local
        size_pointer = pe.q(inspected.reg_fields["typeDefinitionsSizes"]["offset"] + index * 8)
        sizes = dict(zip(("instance_size", "native_size", "static_fields_size", "thread_static_fields_size"),
            struct.unpack_from("<IiII", pe.data, pe.offset(size_pointer, 16))))
        fields = [{**f, "fieldIndex": declaration["fieldStart"] + i, "type": describe_type(inspected, f["typeIndex"])}
            for i, f in enumerate(member_rows(tables["fields"], declaration["fieldStart"], declaration["field_count"]))]
        methods = []
        for i in range(max(0, declaration["methodStart"]), declaration["methodStart"] + declaration["method_count"]):
            method = tables["methods"][i]
            parameters = []
            for p in range(max(0, method["parameterStart"]), method["parameterStart"] + method["parameterCount"]):
                parameter = tables["parameters"][p]
                item = {"parameterIndex": p, **parameter, "type": describe_type(inspected, parameter["typeIndex"])}
                if p in defaults:
                    default = defaults[p]
                    if default["dataIndex"] == -1:
                        item["default"] = {**default, "value": None, "encoding": "kDefaultValueIndexNull"}
                    else:
                        value, end = type_contracts.constant_value(pool, default["dataIndex"], inspected.types[default["typeIndex"]]["kind"])
                        item["default"] = {**default, "value": value, "rawBytes": pool[default["dataIndex"]:end].hex(),
                            "metadataFileOffset": data_section["offset"] + default["dataIndex"]}
                parameters.append(item)
            pointer = pe.q(module_array + ((method["token"] & 0xFFFFFF) - 1) * 8)
            methods.append({"methodIndex": i, **method, "return": describe_type(inspected, method["returnType"]),
                "parameters": parameters, "genericParameters": generic_parameters(inspected, method["genericContainerIndex"]),
                "moduleNativeRVA": f"0x{pointer - pe.base:X}" if pointer else None,
                "genericNativeMappings": mappings.get(i, []),
                "behaviorStatus": "not reconstructed by this inventory"})
        interfaces = []
        section = inspected.meta["sections"]["interfaces"]
        width = inspected.meta["serializedIndexWidths"]["typeIndex"]
        for j in range(max(0, declaration["interfacesStart"]), declaration["interfacesStart"] + declaration["interfaces_count"]):
            native_index = int.from_bytes(inspected.metadata[section["offset"] + j * width:section["offset"] + (j + 1) * width], "little")
            interfaces.append(describe_type(inspected, native_index))
        declarations.append({"typeDefinitionIndex": index, **declaration,
            "byvalType": describe_type(inspected, declaration["byvalTypeIndex"]),
            "parentType": describe_type(inspected, declaration["parentIndex"]) if declaration["parentIndex"] >= 0 else None,
            "genericParameters": generic_parameters(inspected, declaration["genericContainerIndex"]),
            "interfaces": interfaces, "nativeDefinitionSizes": sizes, "fields": fields, "methods": methods})
    return {"assemblyImage": image, "assemblyIdentity": assembly_identity(inspected, image),
        "types": declarations, "customAttributes": inspected.selected_attributes(image),
        "limitations": ["Declarations/defaults/generic constraints are metadata observations. They do not recover method behavior.",
            "Null module pointers on generic methods are resolved through methodSpecs/genericMethodTable; all retained variants share no implied semantics.",
            "Native prefixes are bounded byte samples and may extend beyond a function.",
            "Generic definition native size placeholders are not closed-instance managed layout guarantees."]}


def build_graph(inspected):
    assemblies = []
    for image in inspected.meta["images"]:
        identity = assembly_identity(inspected, image)
        types = inspected.tables["typeDefinitions"][image["typeStart"]:image["typeStart"] + image["typeCount"]]
        methods, compiler_methods, abstract, extern, runtime = [], 0, 0, 0, 0
        for t in types:
            rows = member_rows(inspected.tables["methods"], t["methodStart"], t["method_count"])
            if (t["namespace"], t["name"]) in COMPILER_TYPES:
                compiler_methods += len(rows)
                continue
            methods.extend(rows)
            abstract += sum(bool(m["flags"] & 0x400) for m in rows)
            extern += sum(bool(m["flags"] & 0x2000) for m in rows)
            runtime += sum(bool(m["iflags"] & 0x1000) or (m["iflags"] & 3 == 3) for m in rows)
        body_candidates = sum(not m["flags"] & (0x400 | 0x2000) and not m["iflags"] & 0x1000 and (m["iflags"] & 3 != 3) for m in methods)
        assemblies.append({"image": image["name"], **identity, "classification": classification(identity["name"]),
            "counts": {"types": image["typeCount"], "methods": sum(t["method_count"] for t in types),
                "fields": sum(t["field_count"] for t in types), "compilerAttributeMethods": compiler_methods,
                "bodyCandidateMethods": body_candidates, "abstractMethods": abstract, "pinvokeMethods": extern,
                "runtimeMethods": runtime, "genericTypeDefinitions": sum(t["genericContainerIndex"] >= 0 for t in types),
                "genericMethodDefinitions": sum(m["genericContainerIndex"] >= 0 for m in methods)}})
    names = [a["name"] for a in assemblies]
    if len(set(names)) != len(names):
        raise ValueError("assembly names are not unique; simple-name graph would be ambiguous")
    graph = {a["name"]: {r["name"] for r in a["references"]} for a in assemblies}
    if any(d not in graph for refs in graph.values() for d in refs):
        raise ValueError("assembly reference points outside parsed assembly inventory")
    by_name = {a["name"]: a for a in assemblies}
    reverse = {n: {u for u in graph if n in graph[u]} for n in graph}
    for a in assemblies:
        name = a["name"]
        closure = transitive_closure(graph, name)
        a["directDependents"] = sorted(reverse[name])
        a["transitiveDependencies"] = sorted(closure)
        a["transitiveDependents"] = sorted(n for n in graph if name in transitive_closure(graph, n))
        a["unresolvedOriginalProjectClosure"] = sorted(n for n in closure | {name}
            if by_name[n]["classification"]["family"] in ("project-candidate", "unidentified") and n != "PlayerEnums")
        a["externalFamilyBoundary"] = sorted(n for n in closure
            if by_name[n]["classification"]["family"] in ("framework", "unity-family", "third-party-family"))
    components = strongly_connected_components(graph)
    order, edges = component_dependency_order(graph, components)
    ranked = []
    for a in assemblies:
        if a["classification"]["family"] not in ("project-candidate", "unidentified") or a["name"] == "PlayerEnums":
            continue
        if not a["counts"]["bodyCandidateMethods"] or a["counts"]["methods"] > 300 or "Assembly-CSharp" not in a["transitiveDependents"]:
            continue
        closure = a["unresolvedOriginalProjectClosure"]
        body_count = sum(by_name[n]["counts"]["bodyCandidateMethods"] for n in closure)
        generic_count = sum(by_name[n]["counts"]["genericTypeDefinitions"] + by_name[n]["counts"]["genericMethodDefinitions"] for n in closure)
        benefit = 1 + len(a["directDependents"])
        cost_score = (body_count + generic_count * 2) / benefit
        ranked.append({"assembly": a["name"], "counts": a["counts"], "directDependents": a["directDependents"],
            "requiredOriginalProjectClosure": closure, "closureBodyCandidateMethods": body_count,
            "closureGenericDefinitions": generic_count, "externalFamilyBoundary": a["externalFamilyBoundary"],
            "heuristicCostPerDirectUser": round(cost_score, 3),
            "limitations": "Assembly reference closure is conservative; body candidates may include trivial methods or require native/shared generic recovery."})
    ranked.sort(key=lambda a: (a["heuristicCostPerDirectUser"], a["closureBodyCandidateMethods"], a["assembly"]))
    return {"assemblies": assemblies, "summary": {"assemblies": len(assemblies),
        "referenceEdges": sum(len(v) for v in graph.values()), "types": sum(a["counts"]["types"] for a in assemblies),
        "methods": sum(a["counts"]["methods"] for a in assemblies), "fields": sum(a["counts"]["fields"] for a in assemblies)},
        "stronglyConnectedComponents": [{"id": i, "members": members, "dependencyComponents": sorted(edges[i]),
            "cyclic": len(members) > 1 or any(n in graph[n] for n in members)} for i, members in enumerate(components)],
        "dependencyFirstComponentOrder": order, "rankedBoundedCandidates": ranked[:15],
        "rankingPolicy": "Smaller original-project behavior/generic closure per direct user ranks earlier; this is an inventory heuristic, not semantic recovery effort or source availability.",
        "activeReconstructionTarget": {"assembly": "PoolTools",
            "reason": "Parent selected its two pooling classes as a bounded behavior slice used by Assembly-CSharp, GlobalEvents, and ProfilingTools.",
            "requiredOriginalProjectClosure": by_name["PoolTools"]["unresolvedOriginalProjectClosure"]}}


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--binary", type=Path, required=True)
    parser.add_argument("--metadata", type=Path, required=True)
    parser.add_argument("--registration", type=Path, required=True)
    parser.add_argument("--runtime-root", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--contract-image", default="PoolTools.dll")
    parser.add_argument("--contract-output", type=Path, required=True)
    args = parser.parse_args(argv)
    try:
        source_inputs = [Path(__file__), Path(metadata107.__file__), Path(type_contracts.__file__), Path(__file__).with_name("inspect_registration.py")]
        runtime = [args.runtime_root / s for s in type_contracts.RUNTIME_SOURCES]
        metadata107.validate_outputs([args.output, args.contract_output],
            [args.binary, args.metadata, args.registration] + source_inputs + runtime)
        pe = PE(args.binary)
        data = args.metadata.read_bytes()
        reg = json.loads(args.registration.read_text())
        binary_identity = type_contracts.identity_data(args.binary, pe.data)
        metadata_identity = type_contracts.identity_data(args.metadata, data)
        if reg["binary"]["sha256"] != binary_identity["sha256"] or reg["metadata"]["sha256"] != metadata_identity["sha256"]:
            raise ValueError("registration evidence does not match binary/metadata input hashes")
        kind_source = (args.runtime_root / "il2cpp-blob.h").read_text(encoding="utf-8-sig")
        kinds = {int(v, 16): n for n, v in re.findall(r"IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9a-fA-F]+)", kind_source)}
        inspected = type_contracts.Contracts(pe, data, reg, kinds)
        graph = build_graph(inspected)
        images = [i for i in inspected.meta["images"] if i["name"] == args.contract_image]
        if len(images) != 1:
            raise ValueError("selected contract image is missing/ambiguous")
        contract = assembly_contract(inspected, reg, images[0])
        common = {"schemaVersion": 1, "generatedAtUtc": datetime.now(timezone.utc).isoformat(),
            "evidenceKind": "Ordinary Python static metadata/native inspection; no target execution; not REA Evidence",
            "binary": binary_identity, "metadata": metadata_identity, "registrationEvidence": metadata107.identity(args.registration),
            "readerInputs": [metadata107.identity(p) for p in source_inputs],
            "runtimeSourceInputs": [metadata107.identity(p) for p in runtime]}
        graph_report = {**common, **graph, "validation": {"status": "passed" if not inspected.error_count else "failed",
            "readerErrors": inspected.errors, "assemblyIdentityChecks": inspected.checks["graphAssemblyImageIdentity"]},
            "limitations": ["References describe declared assembly edges, not observed execution or dynamic/reflection dependencies.",
                "Family classification is explicitly name-based. No external implementation source availability is established.",
                "SCC condensation gives dependency order; assemblies inside a cyclic component cannot be ordered individually.",
                "No DummyDll bodies are treated as recovered source; the version-107 metadata is the primary declaration source."]}
        contract_report = {**common, **contract}
        for output, report in ((args.output, graph_report), (args.contract_output, contract_report)):
            output.parent.mkdir(parents=True, exist_ok=True)
            output.write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
        print(json.dumps({"output": str(args.output), "summary": graph["summary"],
            "contractOutput": str(args.contract_output), "contractTypes": len(contract["types"]),
            "topCandidates": [r["assembly"] for r in graph["rankedBoundedCandidates"][:8]],
            "status": graph_report["validation"]["status"]}, indent=2))
        return 0 if not inspected.error_count else 1
    except (ValueError, OSError, KeyError, struct.error) as error:
        print(f"assembly-graph: {error}", file=sys.stderr)
        return 2


if __name__ == "__main__":
    raise SystemExit(main())

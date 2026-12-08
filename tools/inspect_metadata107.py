"""Read IL2CPP metadata 107 using the installed runtime's serialized layouts.

No target code executes. TypeIndex width can be inferred from independent table
strides, but its bounds require --types-count from native registration evidence.
The report deliberately retains unparsed tables as hashed byte ranges.
"""
from __future__ import annotations

import argparse
import hashlib
import json
import re
import struct
import sys
from datetime import datetime, timezone
from pathlib import Path

MAGIC = 0xFAB11BAF
VERSION = 107
SECTIONS = (
    "stringLiterals stringLiteralData strings events properties methods "
    "parameterDefaultValues fieldDefaultValues fieldAndParameterDefaultValueData "
    "fieldMarshaledSizes parameters fields genericParameters genericParameterConstraints "
    "genericContainers nestedTypes interfaces vtableMethods interfaceOffsets "
    "typeDefinitions typeInlineArrays images assemblies fieldRefs referencedAssemblies "
    "attributeData attributeDataRanges unresolvedIndirectCallParameterTypes "
    "unresolvedIndirectCallParameterRanges windowsRuntimeTypeNames windowsRuntimeStrings "
    "exportedTypeDefinitions"
).split()
HEADER_SIZE = 8 + len(SECTIONS) * 12
RUNTIME_INPUTS = (
    "vm/GlobalMetadataFileInternals.h", "vm/MetadataDeserialization.h",
    "vm/MetadataDeserialization.cpp", "vm/GlobalMetadata.cpp", "il2cpp-metadata.h",
    "utils/MemoryRead.h",
)
INDEX_SECTIONS = {
    "genericParameterIndex": "genericParameters", "genericContainerIndex": "genericContainers",
    "typeDefinitionIndex": "typeDefinitions", "parameterIndex": "parameters",
    "interfacesIndex": "interfaceOffsets", "eventIndex": "events",
    "propertyIndex": "properties", "nestedTypeIndex": "nestedTypes",
    "fieldIndex": "fields", "defaultValueDataIndex": "fieldAndParameterDefaultValueData",
    "methodIndex": "methods",
}


class MetadataError(ValueError):
    pass


def identity(path: Path) -> dict:
    data = path.read_bytes()
    return {"path": str(path.resolve()), "size": len(data), "sha256": hashlib.sha256(data).hexdigest()}


def index_size(count: int) -> int:
    if count < 0:
        raise MetadataError("negative index count")
    return 1 if count <= 255 else 2 if count <= 65535 else 4


def schemas(widths: dict) -> dict:
    # @ fields use ReadIndex (all-ones -> -1). Other fields use Read<T>.
    return {
        "images": "nameIndex:i assemblyIndex:i typeStart:@typeDefinitionIndex typeCount:I "
                  "exportedTypeStart:@typeDefinitionIndex exportedTypeCount:I entryPointIndex:@methodIndex "
                  "token:I customAttributeStart:i customAttributeCount:I",
        "typeDefinitions": "nameIndex:i namespaceIndex:i byvalTypeIndex:@typeIndex "
                  "declaringTypeIndex:@typeIndex parentIndex:@typeIndex genericContainerIndex:@genericContainerIndex "
                  "flags:I fieldStart:@fieldIndex methodStart:@methodIndex eventStart:@eventIndex "
                  "propertyStart:@propertyIndex nestedTypesStart:@nestedTypeIndex interfacesStart:@interfacesIndex "
                  "vtableStart:i interfaceOffsetsStart:@interfacesIndex method_count:H property_count:H "
                  "field_count:H event_count:H nested_type_count:H vtable_count:H interfaces_count:H "
                  "interface_offsets_count:H bitfield:I token:I",
        "methods": "nameIndex:i declaringType:@typeDefinitionIndex returnType:@typeIndex returnParameterToken:I "
                  "parameterStart:@parameterIndex genericContainerIndex:@genericContainerIndex token:I "
                  "flags:H iflags:H slot:H parameterCount:H",
        "parameters": "nameIndex:i token:I typeIndex:@typeIndex",
        "fields": "nameIndex:i typeIndex:@typeIndex token:I",
        "events": "nameIndex:i typeIndex:@typeIndex add:@methodIndex remove:@methodIndex raise:@methodIndex token:I",
        "properties": "nameIndex:i get:@methodIndex set:@methodIndex attrs:I token:I",
        "genericParameters": "ownerIndex:@genericContainerIndex nameIndex:i constraintsStart:h constraintsCount:h num:H flags:H",
        "genericContainers": "ownerIndex:i type_argc:H is_method:B genericParameterStart:@genericParameterIndex",
        "parameterDefaultValues": "parameterIndex:@parameterIndex typeIndex:@typeIndex dataIndex:@defaultValueDataIndex",
        "fieldDefaultValues": "fieldIndex:@fieldIndex typeIndex:@typeIndex dataIndex:@defaultValueDataIndex",
        "fieldMarshaledSizes": "fieldIndex:@fieldIndex typeIndex:@typeIndex size:i",
        "interfaceOffsets": "interfaceTypeIndex:@typeIndex offset:i",
        "typeInlineArrays": "typeIndex:@typeIndex length:i",
        "fieldRefs": "typeIndex:@typeIndex fieldIndex:@fieldIndex",
        "windowsRuntimeTypeNames": "nameIndex:i typeIndex:@typeIndex",
    }


def make_struct(schema: str, widths: dict) -> tuple[struct.Struct, list]:
    fields = [part.split(":") for part in schema.split()]
    fmt = "<" + "".join({1: "B", 2: "H", 4: "I"}[widths[t[1:]]] if t.startswith("@") else t for _, t in fields)
    return struct.Struct(fmt), fields


def read_header(data: bytes) -> dict:
    if len(data) < HEADER_SIZE:
        raise MetadataError(f"truncated header: need {HEADER_SIZE}, got {len(data)} bytes")
    magic, version = struct.unpack_from("<Ii", data)
    if magic != MAGIC:
        raise MetadataError(f"unsupported magic: 0x{magic:08X}")
    if version != VERSION:
        raise MetadataError(f"unsupported version: {version}; this reader supports only 107")
    result = {}
    for n, name in enumerate(SECTIONS):
        offset, size, count = struct.unpack_from("<iii", data, 8 + 12 * n)
        if min(offset, size, count) < 0 or offset > len(data) or size > len(data) - offset:
            raise MetadataError(f"{name}: invalid section extent/count ({offset}, {size}, {count})")
        if size and offset < HEADER_SIZE:
            raise MetadataError(f"{name}: section overlaps header")
        if count == 0 and size != 0:
            raise MetadataError(f"{name}: data with zero declared elements")
        if count and size == 0:
            raise MetadataError(f"{name}: elements with empty data")
        result[name] = {"offset": offset, "size": size, "count": count}
    nonempty = sorted((s["offset"], s["offset"] + s["size"], n) for n, s in result.items() if s["size"])
    for left, right in zip(nonempty, nonempty[1:]):
        if left[1] > right[0]:
            raise MetadataError(f"overlapping sections: {left[2]} and {right[2]}")
    return result


def determine_widths(sections: dict, types_count: int | None) -> tuple[dict, dict]:
    widths = {name: index_size(sections[section]["count"]) for name, section in INDEX_SECTIONS.items()}
    candidates = []
    tested_tables = []
    for width in (1, 2, 4):
        widths["typeIndex"] = width
        compatible = True
        for name, schema in schemas(widths).items():
            if "@typeIndex" not in schema or not sections[name]["count"]:
                continue
            tested_tables.append(name)
            expected = make_struct(schema, widths)[0].size * sections[name]["count"]
            if expected != sections[name]["size"]:
                compatible = False
                break
        if compatible:
            candidates.append(width)
    if types_count is not None:
        chosen = index_size(types_count)
        if chosen not in candidates:
            raise MetadataError(f"native types count implies width {chosen}, inconsistent with table strides {candidates}")
        basis = "supplied native registration typesCount, cross-checked against table strides"
    else:
        if len(candidates) != 1:
            raise MetadataError(f"TypeIndex width ambiguous/inconsistent: {candidates}; provide --types-count from registration")
        chosen = candidates[0]
        basis = "inferred: unique width consistent with serialized table strides; native typesCount not supplied"
    widths["typeIndex"] = chosen
    return widths, {"width": chosen, "basis": basis, "nativeTypesCount": types_count,
                    "compatibleWidths": candidates, "strideTables": sorted(set(tested_tables))}


def inspect(data: bytes, types_count: int | None = None, full: bool = False) -> dict:
    sections = read_header(data)
    widths, type_width = determine_widths(sections, types_count)
    tables = {}
    for name, schema in schemas(widths).items():
        decoder, fields = make_struct(schema, widths)
        s = sections[name]
        if s["size"] != decoder.size * s["count"]:
            raise MetadataError(f"{name}: size {s['size']} != count {s['count']} * serialized stride {decoder.size}")
        s["serializedStride"] = decoder.size
        rows = []
        for i in range(s["count"]):
            values = decoder.unpack_from(data, s["offset"] + i * decoder.size)
            row = {}
            for (field, kind), value in zip(fields, values):
                if kind.startswith("@") and value == (1 << (8 * widths[kind[1:]])) - 1:
                    value = -1
                row[field] = value
            rows.append(row)
        tables[name] = rows
        s["semanticStatus"] = "decoded; validation scope listed separately"
    fixed_strides = {"stringLiterals": 4, "genericParameterConstraints": widths["typeIndex"],
        "nestedTypes": 4, "interfaces": widths["typeIndex"], "vtableMethods": 4,
        "assemblies": 68, "referencedAssemblies": 4, "attributeDataRanges": 8,
        "unresolvedIndirectCallParameterTypes": widths["typeIndex"],
        "unresolvedIndirectCallParameterRanges": 8, "exportedTypeDefinitions": 4}
    for name, stride in fixed_strides.items():
        s = sections[name]
        if s["size"] != stride * s["count"]:
            raise MetadataError(f"{name}: unexpected fixed serialized stride")
        s["serializedStride"] = stride
    errors = []
    checks = {}
    def check(condition, message, category):
        checks[category] = checks.get(category, 0) + 1
        if not condition:
            if len(errors) < 100:
                errors.append(message)
            else:
                raise MetadataError("more than 100 relationship errors; refusing incompatible layout")
    def index(value, count, context, category, nullable=False):
        check(0 <= value < count or (nullable and value == -1), f"{context}: invalid index {value} for count {count}", category)
    def extent(start, count, total, context, category):
        check((count == 0 and start == -1) or (start >= 0 and start <= total and count <= total - start),
              f"{context}: invalid range {start}+{count} for count {total}", category)
    string_section = sections["strings"]
    strings = data[string_section["offset"]:string_section["offset"] + string_section["size"]]
    string_cache = {}
    def string_at(offset, context):
        if offset in string_cache:
            return string_cache[offset]
        index(offset, len(strings), context, "stringOffsets")
        if not 0 <= offset < len(strings):
            return "<invalid>"
        end = strings.find(b"\0", offset)
        check(end >= 0, f"{context}: missing string terminator", "stringTerminators")
        if end < 0:
            return "<invalid>"
        try:
            result = strings[offset:end].decode("utf-8")
        except UnicodeDecodeError:
            check(False, f"{context}: invalid UTF-8", "stringEncoding")
            result = "<invalid>"
        string_cache[offset] = result
        return result
    for name, rows in tables.items():
        for i, row in enumerate(rows):
            for field, value in list(row.items()):
                if field in ("nameIndex", "namespaceIndex"):
                    row["name" if field == "nameIndex" else "namespace"] = string_at(value, f"{name}[{i}].{field}")
    types, methods, images = tables["typeDefinitions"], tables["methods"], tables["images"]
    type_owners = [-1] * len(types)
    for i, image in enumerate(images):
        index(image["assemblyIndex"], sections["assemblies"]["count"], f"images[{i}].assemblyIndex", "imageAssembly")
        extent(image["typeStart"], image["typeCount"], len(types), f"images[{i}].types", "imageTypeRanges")
        extent(image["exportedTypeStart"], image["exportedTypeCount"], sections["exportedTypeDefinitions"]["count"],
               f"images[{i}].exportedTypes", "imageExportedRanges")
        index(image["entryPointIndex"], len(methods), f"images[{i}].entryPoint", "imageEntryPoints", True)
        for t in range(max(0, image["typeStart"]), min(len(types), image["typeStart"] + image["typeCount"])):
            check(type_owners[t] == -1, f"type[{t}] belongs to overlapping images", "imageTypeOwnership")
            type_owners[t] = i
    check(all(owner != -1 for owner in type_owners), "one or more types lack image ownership", "imageTypeCoverage")
    method_owners = [-1] * len(methods)
    member_ranges = (("methodStart", "method_count", "methods"), ("fieldStart", "field_count", "fields"),
        ("eventStart", "event_count", "events"), ("propertyStart", "property_count", "properties"),
        ("nestedTypesStart", "nested_type_count", "nestedTypes"), ("interfacesStart", "interfaces_count", "interfaces"),
        ("vtableStart", "vtable_count", "vtableMethods"), ("interfaceOffsetsStart", "interface_offsets_count", "interfaceOffsets"))
    for t, row in enumerate(types):
        row["imageIndex"] = type_owners[t]
        for start, count, table in member_ranges:
            extent(row[start], row[count], sections[table]["count"], f"types[{t}].{start}", "typeMemberRanges")
        index(row["genericContainerIndex"], len(tables["genericContainers"]), f"types[{t}].genericContainer", "genericContainerReferences", True)
        for m in range(max(0, row["methodStart"]), min(len(methods), row["methodStart"] + row["method_count"])):
            check(method_owners[m] == -1, f"method[{m}] belongs to overlapping types", "typeMethodOwnership")
            check(methods[m]["declaringType"] == t, f"method[{m}] declaringType disagrees with type[{t}] range", "methodDeclaringTypeAgreement")
            method_owners[m] = t
    check(all(owner != -1 for owner in method_owners), "one or more methods lack type ownership", "typeMethodCoverage")
    for m, row in enumerate(methods):
        index(row["declaringType"], len(types), f"methods[{m}].declaringType", "methodDeclaringTypes")
        extent(row["parameterStart"], row["parameterCount"], len(tables["parameters"]), f"methods[{m}].parameters", "methodParameterRanges")
        index(row["genericContainerIndex"], len(tables["genericContainers"]), f"methods[{m}].genericContainer", "genericContainerReferences", True)
    if types_count is not None:
        for name, schema in schemas(widths).items():
            type_fields = [f for f, k in [p.split(":") for p in schema.split()] if k == "@typeIndex"]
            for i, row in enumerate(tables[name]):
                for field in type_fields:
                    index(row[field], types_count, f"{name}[{i}].{field}", "nativeTypeIndexBounds", True)
    # The source uses a direct imageIndex at the start of each fixed-width assembly.
    a = sections["assemblies"]
    for i in range(a["count"]):
        image_index = struct.unpack_from("<i", data, a["offset"] + 68 * i)[0]
        index(image_index, len(images), f"assemblies[{i}].imageIndex", "assemblyImage")
        if 0 <= image_index < len(images):
            check(images[image_index]["assemblyIndex"] == i, f"assembly[{i}]/image[{image_index}] mapping disagrees", "assemblyImageAgreement")
    for name, section in sections.items():
        section["sha256"] = hashlib.sha256(data[section["offset"]:section["offset"] + section["size"]]).hexdigest()
        section.setdefault("semanticStatus", "opaque preserved range; full semantic validation not implemented")
    warnings = []
    if sections["stringLiterals"]["offset"] != HEADER_SIZE:
        warnings.append("stringLiterals.offset differs from sizeof(header), although installed GlobalMetadata.cpp asserts equality; section extents still validate. Target runtime handling requires investigation.")
    occupied = sorted((s["offset"], s["offset"] + s["size"]) for s in sections.values() if s["size"])
    cursor = HEADER_SIZE
    unassigned = []
    for start, end in occupied:
        if cursor < start:
            unassigned.append({"offset": cursor, "size": start - cursor, "sha256": hashlib.sha256(data[cursor:start]).hexdigest()})
        cursor = end
    if cursor < len(data):
        unassigned.append({"offset": cursor, "size": len(data) - cursor, "sha256": hashlib.sha256(data[cursor:]).hexdigest()})
    for image in images:
        start, count = image["typeStart"], image["typeCount"]
        image["methodCount"] = sum(t["method_count"] for t in types[max(start, 0):start + count])
    result = {"header": {"sanity": "FAB11BAF", "version": VERSION, "size": HEADER_SIZE},
        "sections": sections, "counts": {n: s["count"] for n, s in sections.items()},
        "serializedIndexWidths": widths, "typeIndexEvidence": type_width,
        "validation": {"status": "passed" if not errors else "failed", "checks": checks,
                       "relationshipErrors": errors, "warnings": warnings},
        "unassignedRanges": unassigned, "images": images,
        "limitations": ["Static ordinary Python inspection; not REA Evidence and no runtime execution.",
            "No binary registration recovery, metadata/binary pairing proof, native address resolution, or replacement compatibility proof.",
            "TypeIndex bounds require an externally established native typesCount; inferred width alone does not establish count.",
            "Opaque ranges retain extent/count/hash only. Default-value encodings, custom attribute payloads, string literal payloads, generics, and runtime type semantics are not fully validated.",
            "Layouts are transcribed from the installed editor revision, which differs from the game's runtime revision."]}
    result["selectedMethods"] = []
    for i, method in enumerate(methods):
        if method["name"] == "IsHeadCollider" and 0 <= method["declaringType"] < len(types):
            declaring = types[method["declaringType"]]
            result["selectedMethods"].append({"methodIndex": i, **method,
                "declaringTypeName": declaring["name"], "namespace": declaring["namespace"],
                "image": images[declaring["imageIndex"]]["name"] if declaring["imageIndex"] >= 0 else None})
    if full:
        result["decodedTables"] = tables
    return result


def verify_runtime(runtime_root: Path) -> list:
    inputs = [identity(runtime_root / name) for name in RUNTIME_INPUTS]
    source = (runtime_root / RUNTIME_INPUTS[0]).read_text(encoding="utf-8-sig")
    header = re.search(r"typedef struct Il2CppGlobalMetadataHeader\s*\{(.*?)\}\s*Il2CppGlobalMetadataHeader", source, re.S)
    if not header or re.findall(r"Il2CppSectionMetadata\s+(\w+)\s*;", header.group(1)) != SECTIONS:
        raise MetadataError("runtime header section list differs from supported schema")
    runtime = (runtime_root / "vm/GlobalMetadata.cpp").read_text(encoding="utf-8-sig")
    if not re.search(r"s_GlobalMetadataHeader->version\s*==\s*107", runtime):
        raise MetadataError("runtime source does not assert metadata version 107")
    return inputs


def validate_outputs(outputs: list[Path], inputs: list[Path]) -> None:
    project = Path(__file__).resolve().parent.parent
    # Keep these roots anchored to the resolved project. If evidence/ or out/
    # itself becomes a link outside the project, resolving it must not expand
    # the permitted destination boundary.
    allowed = [project / name for name in ("evidence", "out")]
    protected = {p.resolve() for p in inputs}
    resolved = [p.resolve() for p in outputs]
    if len(set(resolved)) != len(resolved):
        raise MetadataError("output paths must be distinct")
    for destination in resolved:
        if not any(destination.is_relative_to(root) and destination != root for root in allowed):
            raise MetadataError("output must resolve inside this project's evidence/ or out/ directory")
        if destination in protected:
            raise MetadataError("output would overwrite a source input")
        if destination.is_dir():
            raise MetadataError("output path names a directory")


def main(argv=None) -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("metadata", type=Path)
    parser.add_argument("--runtime-root", type=Path, required=True)
    parser.add_argument("--types-count", type=int, help="Native Il2CppMetadataRegistration.typesCount, from independent evidence")
    parser.add_argument("--types-count-source", type=Path, help="Optional saved native registration evidence; retained by path/hash")
    parser.add_argument("--output", type=Path, required=True, help="Compact evidence JSON path")
    parser.add_argument("--full-output", type=Path, help="Optional report including all decoded rows (large)")
    args = parser.parse_args(argv)
    try:
        if args.types_count_source and args.types_count is None:
            raise MetadataError("--types-count-source requires --types-count")
        validate_outputs([args.output] + ([args.full_output] if args.full_output else []),
            [args.metadata, Path(__file__)] + [args.runtime_root / name for name in RUNTIME_INPUTS]
            + ([args.types_count_source] if args.types_count_source else []))
        runtime_inputs = verify_runtime(args.runtime_root)
        data = args.metadata.read_bytes()
        report = inspect(data, args.types_count, args.full_output is not None)
        report.update({"schemaVersion": 1, "generatedAtUtc": datetime.now(timezone.utc).isoformat(),
            "evidenceKind": "Ordinary shell/Python static inspection; not REA Evidence", "artifact": identity(args.metadata),
            "reader": identity(Path(__file__)), "runtimeSourceInputs": runtime_inputs})
        if args.types_count_source:
            report["typeIndexEvidence"]["sourceEvidence"] = identity(args.types_count_source)
        if args.full_output:
            args.full_output.parent.mkdir(parents=True, exist_ok=True)
            args.full_output.write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
            report.pop("decodedTables", None)
            report["fullReport"] = identity(args.full_output)
        args.output.parent.mkdir(parents=True, exist_ok=True)
        args.output.write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
        print(json.dumps({"output": str(args.output), "validation": report["validation"],
            "images": report["counts"]["images"], "types": report["counts"]["typeDefinitions"],
            "methods": report["counts"]["methods"], "typeIndexEvidence": report["typeIndexEvidence"]}, indent=2))
        return 0 if report["validation"]["status"] == "passed" else 1
    except (MetadataError, OSError) as error:
        print(f"metadata107: {error}", file=sys.stderr)
        return 2


if __name__ == "__main__":
    raise SystemExit(main())

"""Inspect native IL2CPP startup type graphs and a bounded PlayerEnums contract.

Uses frozen metadata/registration readers. This is offline inspection: union
members contain startup indices, before GlobalMetadata converts them to handles.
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
from inspect_registration import METADATA_FIELDS, PE

RUNTIME_SOURCES = (
    "il2cpp-runtime-metadata.h", "il2cpp-class-internals.h", "il2cpp-blob.h",
    "vm/GlobalMetadata.cpp", "vm/Field.cpp", "vm-utils/BlobReader.cpp",
    "utils/MemoryRead.cpp", "vm/MetadataDeserialization.cpp",
    "vm/GlobalMetadataFileInternals.h", "il2cpp-metadata.h", "metadata/CustomAttributeDataReader.cpp",
)
# ProcessIl2CppTypeDefinitions updates these startup __klassIndex values.
DEFINITION_KINDS = set(range(1, 15)) | {0x11, 0x12, 0x16, 0x18, 0x19, 0x1C}
PRIMITIVE_SIZES = {0x2: 1, 0x3: 2, 0x4: 1, 0x5: 1, 0x6: 2, 0x7: 2,
                   0x8: 4, 0x9: 4, 0xA: 8, 0xB: 8, 0xC: 4, 0xD: 8}


def compressed_uint(data: bytes, offset: int) -> tuple[int, int]:
    """Unity MemoryRead.cpp format; not unsigned LEB128."""
    if not 0 <= offset < len(data):
        raise ValueError("compressed integer starts outside data")
    start = offset
    first = data[offset]
    offset += 1
    if first < 0x80:
        return first, offset
    if first & 0xC0 == 0x80:
        needed, value = 1, first & 0x7F
    elif first & 0xE0 == 0xC0:
        needed, value = 3, first & 0x3F
    elif first == 0xF0:
        if len(data) - offset < 4:
            raise ValueError("truncated five-byte compressed integer")
        return struct.unpack_from("<I", data, offset)[0], offset + 4
    elif first == 0xFE:
        return 0xFFFFFFFE, offset
    elif first == 0xFF:
        return 0xFFFFFFFF, offset
    else:
        raise ValueError(f"invalid compressed integer prefix 0x{first:02X} at {start}")
    if len(data) - offset < needed:
        raise ValueError("truncated compressed integer")
    for byte in data[offset:offset + needed]:
        value = (value << 8) | byte
    return value, offset + needed


def compressed_int(data: bytes, offset: int) -> tuple[int, int]:
    value, end = compressed_uint(data, offset)
    if value == 0xFFFFFFFF:
        return -0x80000000, end
    return -(value // 2 + 1) if value & 1 else value // 2, end


def constant_value(data: bytes, offset: int, kind: int) -> tuple[int | float, int]:
    if kind == 0x8:
        return compressed_int(data, offset)
    if kind == 0x9:
        return compressed_uint(data, offset)
    formats = {2: "B", 3: "H", 4: "b", 5: "B", 6: "h", 7: "H", 10: "q", 11: "Q", 12: "f", 13: "d"}
    if kind not in formats:
        raise ValueError(f"constant kind 0x{kind:X} not supported in bounded scalar decoder")
    decoder = struct.Struct("<" + formats[kind])
    if not 0 <= offset <= len(data) - decoder.size:
        raise ValueError("constant exceeds default-value data")
    return decoder.unpack_from(data, offset)[0], offset + decoder.size


def identity_data(path: Path, data: bytes) -> dict:
    return {"path": str(path.resolve()), "size": len(data), "sha256": hashlib.sha256(data).hexdigest()}


class Contracts:
    def __init__(self, pe: PE, metadata: bytes, registration: dict, type_names: dict):
        self.pe = pe
        self.kind_names = type_names
        candidates = registration.get("metadataRegistrationCandidates", [])
        if len(candidates) != 1:
            raise ValueError("requires exactly one metadata registration candidate")
        candidate = candidates[0]
        p = pe.offset(int(candidate["va"], 16), 128)
        self.reg_fields = {}
        for i, (name, stride) in enumerate(METADATA_FIELDS):
            count, pointer = pe.q(p + i * 16), pe.q(p + i * 16 + 8)
            if count != candidate["fields"][name]["count"] or pointer != int(candidate["fields"][name]["pointer"], 16):
                raise ValueError("registration evidence disagrees with current binary")
            self.reg_fields[name] = {"count": count, "pointer": pointer, "offset": pe.extent(count, pointer, stride)}
        self.meta = metadata107.inspect(metadata, self.reg_fields["types"]["count"], full=True)
        if self.meta["validation"]["status"] != "passed":
            raise ValueError("metadata relationship checks failed")
        self.tables = self.meta["decodedTables"]
        code_candidates = registration.get("codeRegistrationCandidates", [])
        if len(code_candidates) != 1:
            raise ValueError("requires exactly one code registration candidate")
        self.modules = {module["name"]: module for module in code_candidates[0]["modules"]}
        self.types = []
        self.type_by_pointer = {}
        self.checks = Counter()
        self.errors = []
        self.error_count = 0
        field = self.reg_fields["types"]
        for i in range(field["count"]):
            pointer = pe.q(field["offset"] + 8 * i)
            self.type_by_pointer.setdefault(pointer, i)
            offset = pe.offset(pointer, 16)
            union, flags = struct.unpack_from("<QI", pe.data, offset)
            self.types.append({"index": i, "va": f"0x{pointer:X}", "fileOffset": offset,
                "raw16Bytes": pe.data[offset:offset + 16].hex(), "unionValue": union,
                "attrs": flags & 0xFFFF, "kind": flags >> 16 & 0xFF,
                "num_mods": flags >> 24 & 31, "byref": bool(flags & 1 << 29),
                "pinned": bool(flags & 1 << 30), "valuetype": bool(flags & 1 << 31)})
        self.instances = self.read_instances()
        self.generic_classes = self.read_generic_classes()
        self.metadata = metadata

    def check(self, condition, category, detail):
        self.checks[category] += 1
        if not condition:
            self.error_count += 1
            if len(self.errors) < 100:
                self.errors.append(detail)

    def read_instances(self):
        field = self.reg_fields["genericInsts"]
        result = {}
        for i in range(field["count"]):
            pointer = self.pe.q(field["offset"] + i * 8)
            if pointer in result:
                continue
            p = self.pe.offset(pointer, 16)
            count = struct.unpack_from("<I", self.pe.data, p)[0]
            argv = self.pe.q(p + 8)
            a = self.pe.extent(count, argv, 8)
            args = []
            for j in range(count):
                arg = self.pe.q(a + j * 8)
                self.check(arg in self.type_by_pointer, "genericInstanceArgumentPointers", f"instance {i} arg {j} not a registered type")
                args.append(self.type_by_pointer.get(arg))
            result[pointer] = {"registrationIndex": i, "va": f"0x{pointer:X}", "typeArgc": count,
                               "typeArgvVA": f"0x{argv:X}", "typeIndices": args}
        return result

    def read_generic_classes(self):
        field = self.reg_fields["genericClasses"]
        result = {}
        for i in range(field["count"]):
            pointer = self.pe.q(field["offset"] + i * 8)
            if pointer in result:
                continue
            p = self.pe.offset(pointer, 32)
            definition, class_inst, method_inst, cached = struct.unpack_from("<4Q", self.pe.data, p)
            self.check(definition in self.type_by_pointer, "genericClassDefinitionPointers", f"generic class {i} definition not registered")
            self.check(class_inst in self.instances, "genericClassInstancePointers", f"generic class {i} class instance not registered")
            self.check(method_inst == 0, "genericClassMethodContextNull", f"generic class {i} has method instance")
            self.check(cached == 0, "genericClassCacheInitiallyNull", f"generic class {i} cache is nonnull in disk image")
            result[pointer] = {"registrationIndex": i, "va": f"0x{pointer:X}",
                "definitionTypeIndex": self.type_by_pointer.get(definition),
                "classInstanceVA": f"0x{class_inst:X}", "methodInstanceVA": f"0x{method_inst:X}",
                "cachedClassVA": f"0x{cached:X}", "instance": self.instances.get(class_inst)}
        return result

    @staticmethod
    def signed_index(union):
        return struct.unpack("<i", struct.pack("<I", union & 0xFFFFFFFF))[0]

    def definition_index(self, index):
        native = self.types[index]
        if native["kind"] in DEFINITION_KINDS:
            return self.signed_index(native["unionValue"])
        return None

    def validate(self):
        typedefs = self.tables["typeDefinitions"]
        generic_params = self.tables["genericParameters"]
        generic_containers = self.tables["genericContainers"]
        kind_counts = Counter()
        for row in self.types:
            i, kind, value = row["index"], row["kind"], row["unionValue"]
            kind_counts[self.kind_names.get(kind, f"UNKNOWN_0x{kind:X}")] += 1
            self.check(kind in DEFINITION_KINDS | {0xF, 0x13, 0x14, 0x15, 0x1D, 0x1E}, "knownTypeKinds", f"type {i} unsupported kind 0x{kind:X}")
            self.check(row["num_mods"] == 0, "typeModifierCountZero", f"type {i} has modifier payload not decoded")
            if kind in DEFINITION_KINDS:
                index = self.signed_index(value)
                self.check(0 <= index < len(typedefs), "startupDefinitionIndices", f"type {i} invalid definition {index}")
            elif kind in (0x13, 0x1E):
                index = self.signed_index(value)
                valid = 0 <= index < len(generic_params)
                self.check(valid, "startupGenericParameterIndices", f"type {i} invalid generic parameter {index}")
                if valid:
                    owner = generic_params[index]["ownerIndex"]
                    self.check(0 <= owner < len(generic_containers), "genericParameterOwnerIndices", f"parameter {index} invalid owner")
                    if 0 <= owner < len(generic_containers):
                        self.check(bool(generic_containers[owner]["is_method"]) == (kind == 0x1E),
                                   "genericParameterTypeVsMethod", f"type {i} VAR/MVAR disagrees with container")
            elif kind in (0xF, 0x1D):
                self.check(value in self.type_by_pointer, "elementTypePointers", f"type {i} element pointer unregistered")
            elif kind == 0x14:
                p = self.pe.offset(value, 32)
                element, rank, sizes_count, lower_count = struct.unpack_from("<QBBB", self.pe.data, p)
                self.check(element in self.type_by_pointer, "arrayElementPointers", f"array type {i} element not registered")
                self.check(rank > 0 and sizes_count <= rank and lower_count <= rank, "arrayDimensions", f"array type {i} invalid dimensions")
                self.pe.extent(sizes_count, self.pe.q(p + 16), 4)
                self.pe.extent(lower_count, self.pe.q(p + 24), 4)
            elif kind == 0x15:
                self.check(value in self.generic_classes, "genericInstanceClassPointers", f"type {i} generic class not registered")
        for cls in self.generic_classes.values():
            if cls["definitionTypeIndex"] is None or cls["instance"] is None:
                continue
            index = self.definition_index(cls["definitionTypeIndex"])
            self.check(index is not None and 0 <= index < len(typedefs), "genericClassDefinitionKinds", f"generic class {cls['registrationIndex']} has nondefinition type")
            if index is not None and 0 <= index < len(typedefs):
                container = typedefs[index]["genericContainerIndex"]
                self.check(0 <= container < len(generic_containers), "genericClassContainerIndices", f"generic class {cls['registrationIndex']} lacks container")
                if 0 <= container < len(generic_containers):
                    self.check(generic_containers[container]["type_argc"] == cls["instance"]["typeArgc"],
                               "genericClassArity", f"generic class {cls['registrationIndex']} arity disagrees")
        section = self.meta["sections"]["genericParameterConstraints"]
        width = self.meta["serializedIndexWidths"]["typeIndex"]
        constraints = []
        for i in range(section["count"]):
            value = int.from_bytes(self.metadata[section["offset"] + i * width:section["offset"] + (i + 1) * width], "little")
            constraints.append(value)
            self.check(0 <= value < len(self.types), "genericConstraintTypeIndices", f"constraint {i} invalid native type")
        param_owners = [-1] * len(generic_params)
        for i, row in enumerate(generic_containers):
            owner, start, count = row["ownerIndex"], row["genericParameterStart"], row["type_argc"]
            methods = bool(row["is_method"])
            owner_table = self.tables["methods"] if methods else typedefs
            self.check(row["is_method"] in (0, 1), "genericContainerKind", f"container {i} invalid method flag")
            self.check(0 <= owner < len(owner_table), "genericContainerOwners", f"container {i} invalid owner")
            if 0 <= owner < len(owner_table):
                self.check(owner_table[owner]["genericContainerIndex"] == i, "genericContainerOwnerAgreement", f"container {i} owner backlink disagrees")
            valid = 0 <= start <= len(generic_params) and 0 <= count <= len(generic_params) - start
            self.check(valid, "genericContainerParameterRanges", f"container {i} invalid parameter range")
            if valid:
                for ordinal, p in enumerate(range(start, start + count)):
                    self.check(param_owners[p] == -1 and generic_params[p]["ownerIndex"] == i,
                               "genericParameterOwnership", f"parameter {p} owner disagrees/overlaps")
                    self.check(generic_params[p]["num"] == ordinal, "genericParameterOrdinals", f"parameter {p} ordinal disagrees")
                    param_owners[p] = i
        self.check(all(p != -1 for p in param_owners), "genericParameterCoverage", "unowned generic parameter")
        examples = []
        for i, row in enumerate(generic_params):
            start, count = row["constraintsStart"], row["constraintsCount"]
            valid = count >= 0 and ((start == -1 and count == 0) or (0 <= start <= len(constraints) and count <= len(constraints) - start))
            self.check(valid, "genericConstraintRanges", f"parameter {i} invalid constraint range")
            if valid and count and len(examples) < 8:
                examples.append({"genericParameterIndex": i, **row,
                    "constraints": [self.describe_type(j) for j in constraints[start:start + count]]})
        return {"registeredTypeEntries": len(self.types), "uniqueTypePointers": len(self.type_by_pointer),
            "kindCounts": dict(sorted(kind_counts.items())), "genericInstances": {
                "registeredEntries": self.reg_fields["genericInsts"]["count"], "uniquePointers": len(self.instances),
                "argumentCountAcrossUniqueInstances": sum(x["typeArgc"] for x in self.instances.values())},
            "genericClasses": {"registeredEntries": self.reg_fields["genericClasses"]["count"],
                "uniquePointers": len(self.generic_classes)}, "genericParameters": len(generic_params),
            "genericConstraints": len(constraints), "constraintExamples": examples,
            "genericInstanceExamples": [{"registrationIndex": c["registrationIndex"],
                "definition": self.describe_type(c["definitionTypeIndex"]),
                "arguments": [self.describe_type(i) for i in c["instance"]["typeIndices"]]}
                for c in list(self.generic_classes.values())[:8] if c["instance"]]}

    def describe_type(self, index, depth=0):
        if index is None or not 0 <= index < len(self.types):
            return {"index": index, "error": "invalid native type index"}
        row = self.types[index]
        result = {"index": index, "kind": self.kind_names.get(row["kind"], hex(row["kind"])),
                  "attrs": f"0x{row['attrs']:04X}", "byref": row["byref"], "valuetype": row["valuetype"]}
        if row["kind"] in DEFINITION_KINDS:
            definition = self.definition_index(index)
            result["typeDefinitionIndex"] = definition
            if definition is not None and 0 <= definition < len(self.tables["typeDefinitions"]):
                t = self.tables["typeDefinitions"][definition]
                result.update({"name": t["name"], "namespace": t["namespace"],
                    "image": self.meta["images"][t["imageIndex"]]["name"]})
                if depth < 4 and t["declaringTypeIndex"] >= 0:
                    result["declaringType"] = self.describe_type(t["declaringTypeIndex"], depth + 1)
        elif depth < 4 and row["kind"] in (0xF, 0x1D):
            result["element"] = self.describe_type(self.type_by_pointer.get(row["unionValue"]), depth + 1)
        elif depth < 4 and row["kind"] == 0x15 and row["unionValue"] in self.generic_classes:
            c = self.generic_classes[row["unionValue"]]
            result["definition"] = self.describe_type(c["definitionTypeIndex"], depth + 1)
            if c["instance"]:
                result["arguments"] = [self.describe_type(i, depth + 1) for i in c["instance"]["typeIndices"]]
        elif row["kind"] in (0x13, 0x1E):
            result["genericParameterIndex"] = self.signed_index(row["unionValue"])
        return result

    def selected_contract(self, name):
        found = [(i, row) for i, row in enumerate(self.tables["typeDefinitions"])
            if row["name"] == name and self.meta["images"][row["imageIndex"]]["name"] == "PlayerEnums.dll"]
        if len(found) != 1:
            raise ValueError(f"expected one PlayerEnums.dll type named {name}")
        index, row = found[0]
        sizes_field = self.reg_fields["typeDefinitionsSizes"]
        sizes_pointer = self.pe.q(sizes_field["offset"] + 8 * index)
        sizes_offset = self.pe.offset(sizes_pointer, 16)
        sizes = dict(zip(("instance_size", "native_size", "static_fields_size", "thread_static_fields_size"),
                        struct.unpack_from("<IiII", self.pe.data, sizes_offset)))
        offsets_pointer = self.pe.q(self.reg_fields["fieldOffsets"]["offset"] + 8 * index)
        count = row["field_count"]
        offset_array = self.pe.extent(count, offsets_pointer, 4)
        offsets = list(struct.unpack_from(f"<{count}i", self.pe.data, offset_array)) if count else []
        self.check(count == 0 or offsets_pointer != 0, "selectedFieldOffsetArrays", f"{name} lacks field offset array")
        defaults = {d["fieldIndex"]: d for d in self.tables["fieldDefaultValues"]}
        data_section = self.meta["sections"]["fieldAndParameterDefaultValueData"]
        data = self.metadata[data_section["offset"]:data_section["offset"] + data_section["size"]]
        fields = []
        for local in range(count):
            f = row["fieldStart"] + local
            field = self.tables["fields"][f]
            native = self.types[field["typeIndex"]]
            item = {"fieldIndex": f, **field, "type": self.describe_type(field["typeIndex"]), "nativeOffset": offsets[local]}
            if f in defaults:
                default = defaults[f]
                kind = self.types[default["typeIndex"]]["kind"]
                value, end = constant_value(data, default["dataIndex"], kind)
                item["default"] = {**default, "type": self.describe_type(default["typeIndex"]), "value": value,
                    "metadataFileOffset": data_section["offset"] + default["dataIndex"],
                    "rawBytes": data[default["dataIndex"]:end].hex(), "encoding": "Unity BlobReader scalar encoding"}
            if row["bitfield"] & 2:
                if native["attrs"] & 0x40:
                    self.check(f in defaults, "enumLiteralDefaults", f"{name}.{field['name']} lacks constant")
                    self.check(bool(native["attrs"] & 0x10), "enumLiteralStaticFlags", f"enum literal {field['name']} is not static")
                else:
                    self.check(field["name"] == "value__", "enumUnderlyingFieldName", f"unexpected enum instance field {field['name']}")
                    self.check(offsets[local] + PRIMITIVE_SIZES.get(native["kind"], 0) <= sizes["instance_size"],
                               "enumUnderlyingFieldFitsSize", f"enum underlying value exceeds instance size")
            fields.append(item)
        methods = []
        for i in range(max(0, row["methodStart"]), row["methodStart"] + row["method_count"]):
            method = self.tables["methods"][i]
            params = self.tables["parameters"][method["parameterStart"]:method["parameterStart"] + method["parameterCount"]]
            module = self.modules["PlayerEnums.dll"]
            slot = (method["token"] & 0xFFFFFF) - 1
            self.check(0 <= slot < module["methodPointerCount"], "selectedMethodTokenSlots", f"method {i} token is outside module")
            pointer = self.pe.q(self.pe.offset(int(module["methodPointers"], 16), module["methodPointerCount"] * 8) + slot * 8)
            native_offset = self.pe.offset(pointer, 64)
            methods.append({"methodIndex": i, **method, "return": self.describe_type(method["returnType"]),
                "parameters": [{**p, "type": self.describe_type(p["typeIndex"])} for p in params],
                "nativeReference": {"tokenSlot": slot, "va": f"0x{pointer:X}", "rva": f"0x{pointer - self.pe.base:X}",
                    "fileOffset": native_offset, "first64Bytes": self.pe.data[native_offset:native_offset + 64].hex(),
                    "scope": "bounded prefix; bytes may include following functions/padding; not a function-length claim"}})
        enum = bool(row["bitfield"] & 2)
        underlying_fields = [f for f in fields if not self.types[f["typeIndex"]]["attrs"] & 0x40]
        if enum:
            self.check(len(underlying_fields) == 1, "enumUnderlyingFieldCount", f"{name} does not have one underlying field")
            if len(underlying_fields) == 1:
                underlying_kind = self.types[underlying_fields[0]["typeIndex"]]["kind"]
                self.check(sizes["native_size"] == PRIMITIVE_SIZES.get(underlying_kind),
                    "enumNativeSizeAgreement", f"{name} native size differs from underlying scalar")
                self.check(underlying_kind == self.types[row["parentIndex"]]["kind"],
                    "enumMetadataUnderlyingAgreement", f"{name} underlying field differs from metadata parent scalar")
        return {"typeDefinitionIndex": index, **row, "metadataTypeKind": "enum" if enum else "class",
            "byvalType": self.describe_type(row["byvalTypeIndex"]),
            "metadataParentType": self.describe_type(row["parentIndex"]) if row["parentIndex"] >= 0 else None,
            "runtimeParentRule": "GlobalMetadata.cpp uses metadata parent as enum underlying type and overrides runtime parent to System.Enum" if enum else "metadata parent resolves directly",
            "sizes": {**sizes, "va": f"0x{sizes_pointer:X}", "fileOffset": sizes_offset,
                      "raw16Bytes": self.pe.data[sizes_offset:sizes_offset + 16].hex()},
            "fieldOffsetsVA": f"0x{offsets_pointer:X}", "fields": fields, "methods": methods,
            "enumLiterals": {f["name"]: f["default"]["value"] for f in fields if "default" in f} if enum else None}

    def selected_attributes(self, image):
        ranges = self.meta["sections"]["attributeDataRanges"]
        data_section = self.meta["sections"]["attributeData"]
        result = []
        for i in range(image["customAttributeStart"], image["customAttributeStart"] + image["customAttributeCount"]):
            token, start = struct.unpack_from("<II", self.metadata, ranges["offset"] + i * 8)
            end = struct.unpack_from("<II", self.metadata, ranges["offset"] + (i + 1) * 8)[1]
            self.check(0 <= start <= end <= data_section["size"], "selectedAttributeBlobRanges", f"attribute range {i} is invalid")
            blob = self.metadata[data_section["offset"] + start:data_section["offset"] + end]
            count, cursor = compressed_uint(blob, 0)
            if count > (len(blob) - cursor) // 4:
                raise ValueError("truncated custom attribute constructor index list")
            constructors = list(struct.unpack_from(f"<{count}I", blob, cursor))
            cursor += count * 4
            attrs = []
            def argument():
                nonlocal cursor
                if cursor >= len(blob):
                    raise ValueError("truncated custom attribute argument")
                kind = blob[cursor]
                cursor += 1
                typed = {"kind": self.kind_names.get(kind, hex(kind))}
                if kind == 0x55:
                    native_index, cursor = compressed_int(blob, cursor)
                    typed["enumType"] = self.describe_type(native_index)
                    enum_definition = self.definition_index(native_index)
                    underlying = self.tables["typeDefinitions"][enum_definition]["parentIndex"]
                    kind = self.types[underlying]["kind"]
                if kind == 0xE:
                    length, cursor = compressed_int(blob, cursor)
                    if length == -1:
                        value = None
                    elif 0 <= length <= len(blob) - cursor:
                        value = blob[cursor:cursor + length].decode("utf-8")
                        cursor += length
                    else:
                        raise ValueError("invalid custom attribute string extent")
                else:
                    value, cursor = constant_value(blob, cursor, kind)
                typed["value"] = value
                return typed
            for encoded in constructors:
                method_index = (encoded & 0x1FFFFFFE) >> 1
                self.check(encoded >> 29 == 3 and 0 <= method_index < len(self.tables["methods"]),
                           "selectedAttributeConstructorIndices", f"attribute range {i} unsupported/invalid constructor")
                if encoded >> 29 != 3 or not 0 <= method_index < len(self.tables["methods"]):
                    raise ValueError("selected custom attribute constructor is not a valid method definition")
                ctor = self.tables["methods"][method_index]
                attr_definition = self.tables["typeDefinitions"][ctor["declaringType"]]
                arg_count, cursor = compressed_uint(blob, cursor)
                field_count, cursor = compressed_uint(blob, cursor)
                property_count, cursor = compressed_uint(blob, cursor)
                args = [argument() for _ in range(arg_count)]
                named = {}
                for group, member_count, table, start_name, count_name in (
                    ("fields", field_count, "fields", "fieldStart", "field_count"),
                    ("properties", property_count, "properties", "propertyStart", "property_count")):
                    members = []
                    for _ in range(member_count):
                        value = argument()
                        member_index, cursor = compressed_int(blob, cursor)
                        declaring = attr_definition
                        if member_index < 0:
                            member_index = -(member_index + 1)
                            declaring_native_type, cursor = compressed_uint(blob, cursor)
                            declaring_definition = self.definition_index(declaring_native_type)
                            declaring = self.tables["typeDefinitions"][declaring_definition]
                        if not 0 <= member_index < declaring[count_name]:
                            raise ValueError("custom attribute named member index invalid")
                        member = self.tables[table][declaring[start_name] + member_index]
                        members.append({"memberIndex": member_index, "memberName": member["name"], **value})
                    named[group] = members
                attrs.append({"encodedConstructorIndex": f"0x{encoded:08X}", "methodIndex": method_index,
                    "attributeNamespace": attr_definition["namespace"], "attributeName": attr_definition["name"],
                    "constructorArguments": args, **named})
            self.check(cursor == len(blob), "selectedAttributeBlobConsumption", f"attribute range {i} has trailing undecoded bytes")
            result.append({"rangeIndex": i, "ownerToken": f"0x{token:08X}",
                "metadataFileOffset": data_section["offset"] + start, "rawBytes": blob.hex(), "attributes": attrs})
        return result

    def assembly_identity(self, image):
        section = self.meta["sections"]["assemblies"]
        offset = section["offset"] + 68 * image["assemblyIndex"]
        values = struct.unpack_from("<" + "iIIii" + "iiiIiIiiii" + "8s", self.metadata, offset)
        # Il2CppAssemblyDefinition: five words, then ten AssemblyName words and
        # an eight-byte public-key token (GlobalMetadataFileInternals.h).
        (image_index, token, module_token, reference_start, reference_count,
         name, culture, public_key, hash_alg, hash_len, flags,
         major, minor, build, revision, public_key_token) = values
        strings = self.meta["sections"]["strings"]
        def string_at(index):
            start = strings["offset"] + index
            end = self.metadata.find(b"\0", start, strings["offset"] + strings["size"])
            if index < 0 or end < 0:
                raise ValueError("assembly identity has invalid string index")
            return self.metadata[start:end].decode("utf-8")
        referenced = self.meta["sections"]["referencedAssemblies"]
        refs = []
        for i in range(reference_start, reference_start + reference_count):
            if not 0 <= i < referenced["count"]:
                raise ValueError("assembly reference range invalid")
            assembly_index = struct.unpack_from("<i", self.metadata, referenced["offset"] + i * 4)[0]
            if not 0 <= assembly_index < section["count"]:
                raise ValueError("assembly reference index invalid")
            name_index = struct.unpack_from("<i", self.metadata, section["offset"] + assembly_index * 68 + 20)[0]
            refs.append({"assemblyIndex": assembly_index, "name": string_at(name_index)})
        self.check(0 <= image_index < len(self.meta["images"]) and
            self.meta["images"][image_index]["assemblyIndex"] == image["assemblyIndex"],
            "selectedAssemblyImageIdentity", "assembly/image index mismatch")
        return {"assemblyIndex": image["assemblyIndex"], "imageIndex": image_index,
            "token": f"0x{token:08X}", "moduleToken": f"0x{module_token:08X}",
            "name": string_at(name), "culture": string_at(culture), "publicKey": string_at(public_key),
            "hashAlgorithm": hash_alg, "hashLength": hash_len, "flags": f"0x{flags:08X}",
            "version": f"{major}.{minor}.{build}.{revision}", "publicKeyTokenRaw": public_key_token.hex(),
            "references": refs, "metadataFileOffset": offset, "raw68Bytes": self.metadata[offset:offset + 68].hex()}


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("binary", type=Path)
    parser.add_argument("--metadata", type=Path, required=True)
    parser.add_argument("--registration", type=Path, required=True)
    parser.add_argument("--runtime-root", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--full-output", type=Path, help="Optional decoded native type graph report")
    args = parser.parse_args(argv)
    try:
        inputs = [args.binary, args.metadata, args.registration, Path(__file__), Path(metadata107.__file__),
            Path(__file__).parent / "inspect_registration.py"] + [args.runtime_root / s for s in RUNTIME_SOURCES]
        metadata107.validate_outputs([args.output] + ([args.full_output] if args.full_output else []), inputs)
        runtime_inputs = [metadata107.identity(args.runtime_root / s) for s in RUNTIME_SOURCES]
        type_names_source = (args.runtime_root / "il2cpp-blob.h").read_text(encoding="utf-8-sig")
        kind_names = {int(value, 16): name for name, value in re.findall(r"IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9a-fA-F]+)", type_names_source)}
        pe = PE(args.binary)
        data = args.metadata.read_bytes()
        reg = json.loads(args.registration.read_text(encoding="utf-8-sig"))
        binary_hash = hashlib.sha256(pe.data).hexdigest()
        metadata_hash = hashlib.sha256(data).hexdigest()
        if reg["binary"]["sha256"] != binary_hash or reg["metadata"]["sha256"] != metadata_hash:
            raise ValueError("registration evidence binary/metadata hashes do not match inputs")
        inspected = Contracts(pe, data, reg, kind_names)
        graph = inspected.validate()
        image = next(image for image in inspected.meta["images"] if image["name"] == "PlayerEnums.dll")
        selected = [inspected.selected_contract(inspected.tables["typeDefinitions"][i]["name"])
            for i in range(image["typeStart"], image["typeStart"] + image["typeCount"])]
        attributes = inspected.selected_attributes(image)
        assembly = inspected.assembly_identity(image)
        dependencies = {}
        for contract in selected:
            for ref in [contract["metadataParentType"]] + [f["type"] for f in contract["fields"]]:
                if ref and "typeDefinitionIndex" in ref:
                    dependencies[ref["typeDefinitionIndex"]] = ref
            for method in contract["methods"]:
                for ref in [method["return"]] + [p["type"] for p in method["parameters"]]:
                    if "typeDefinitionIndex" in ref:
                        dependencies[ref["typeDefinitionIndex"]] = ref
        for i, row in enumerate(inspected.tables["typeDefinitions"]):
            if row["namespace"] == "System" and row["name"] == "Enum":
                dependencies[i] = inspected.describe_type(row["byvalTypeIndex"])
        result = {"schemaVersion": 1, "generatedAtUtc": datetime.now(timezone.utc).isoformat(),
            "evidenceKind": "Ordinary Python static inspection; not REA Evidence; no target execution",
            "binary": identity_data(args.binary, pe.data), "metadata": identity_data(args.metadata, data),
            "registrationEvidence": metadata107.identity(args.registration),
            "readerInputs": [metadata107.identity(p) for p in inputs[3:6]], "runtimeSourceInputs": runtime_inputs,
            "graph": graph, "assemblyImage": image, "assemblyIdentity": assembly,
            "selectedContracts": selected, "customAttributes": attributes,
            "directDependencyReferences": list(dependencies.values()),
            "validation": {"status": "passed" if not inspected.error_count else "failed",
                "checks": dict(inspected.checks), "errorCount": inspected.error_count, "firstErrors": inspected.errors},
            "limitations": ["Disk-image startup indices/pointers are decoded; runtime handle mutation and execution are not observed.",
                "Generic argument pointer contents, arities, owner ranges, and constraint references are checked. Satisfaction of generic constraints for every closed instantiation is not established.",
                "Field offsets, size contents, declaration signatures, scalar defaults, and the image's custom attribute blobs are inspected for all 14 PlayerEnums metadata types. <Module> is a generated type declaration.",
                "Direct dependency references identify System types; their full member closure and behavior are not reconstructed.",
                "Selected custom attributes cover scalar/string/enum arguments. Other custom attribute payload forms, vtable dispatch, custom modifiers, native marshaling, asset serialization, and SPT hooks remain separate contracts.",
                "Installed runtime revision differs from the game's; matching structure decoding does not prove runtime compatibility."]}
        if args.full_output:
            full = {**result, "nativeTypes": inspected.types, "genericInstances": list(inspected.instances.values()),
                    "genericClasses": list(inspected.generic_classes.values())}
            args.full_output.parent.mkdir(parents=True, exist_ok=True)
            args.full_output.write_text(json.dumps(full, indent=2) + "\n", encoding="utf-8")
            result["fullReport"] = metadata107.identity(args.full_output)
        args.output.parent.mkdir(parents=True, exist_ok=True)
        args.output.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
        print(json.dumps({"output": str(args.output), "validation": result["validation"],
            "kindCounts": graph["kindCounts"], "selectedTypes": len(selected),
            "selectedFields": sum(c["field_count"] for c in selected),
            "selectedMethods": sum(c["method_count"] for c in selected), "customAttributeRanges": len(attributes)}, indent=2))
        return 0 if not inspected.error_count else 1
    except (ValueError, OSError, struct.error, KeyError) as error:
        print(f"type-contracts: {error}", file=sys.stderr)
        return 2


if __name__ == "__main__":
    raise SystemExit(main())

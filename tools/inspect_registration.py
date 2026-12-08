"""Read-only PE64 IL2CPP registration inspection using installed runtime layouts.

No executable is loaded. Structure matches are static candidates validated by
file-backed pointer extents; they are not observations of registration execution.
"""

from __future__ import annotations

import argparse
import hashlib
import json
from pathlib import Path
import struct


class PE:
    def __init__(self, path):
        self.path = Path(path).resolve()
        self.data = self.path.read_bytes()
        d = self.data
        if d[:2] != b"MZ":
            raise ValueError("missing MZ header")
        pe = struct.unpack_from("<I", d, 0x3c)[0]
        if d[pe:pe+4] != b"PE\0\0":
            raise ValueError("missing PE signature")
        machine, n = struct.unpack_from("<HH", d, pe+4)
        opt_size = struct.unpack_from("<H", d, pe+20)[0]
        if machine != 0x8664 or struct.unpack_from("<H", d, pe+24)[0] != 0x20b:
            raise ValueError("only AMD64 PE32+ is supported")
        self.base = struct.unpack_from("<Q", d, pe+48)[0]
        self.sections = []
        for i in range(n):
            o = pe+24+opt_size+i*40
            name, vsize, va, rawsize, raw, _, _, _, _, flags = struct.unpack_from("<8sIIIIIIHHI", d, o)
            if raw+rawsize > len(d):
                raise ValueError("section exceeds file")
            self.sections.append(dict(name=name.rstrip(b"\0").decode("ascii"), rva=va,
                                      virtualSize=vsize, rawOffset=raw, rawSize=rawsize, flags=flags))

    def offset(self, va, size=1):
        rva = va-self.base
        for s in self.sections:
            delta = rva-s["rva"]
            if 0 <= delta and delta+size <= s["rawSize"]:
                return s["rawOffset"]+delta
        raise ValueError(f"VA 0x{va:X} ({size} bytes) is not file backed")

    def va(self, offset):
        for s in self.sections:
            if s["rawOffset"] <= offset < s["rawOffset"]+s["rawSize"]:
                return self.base+s["rva"]+offset-s["rawOffset"]
        raise ValueError("offset outside sections")

    def q(self, offset):
        return struct.unpack_from("<Q", self.data, offset)[0]

    def string(self, va):
        o = self.offset(va)
        end = self.data.find(b"\0", o, min(o+512, len(self.data)))
        if end < 0:
            raise ValueError("unterminated module name")
        return self.data[o:end].decode("ascii")

    def extent(self, count, pointer, itemsize):
        if not 0 <= count <= 20_000_000:
            raise ValueError("count outside inspection limit")
        if count:
            return self.offset(pointer, count*itemsize)
        return None

    def executable(self, va):
        return any(s["rva"] <= va-self.base < s["rva"]+s["rawSize"]
                   and s["flags"] & 0x20000000 for s in self.sections)


def occurrences(data, needle):
    p = -1
    while True:
        p = data.find(needle, p+1)
        if p < 0:
            break
        yield p


METADATA_FIELDS = [
    ("genericClasses", 8), ("genericInsts", 8), ("genericMethodTable", 16),
    ("types", 8), ("methodSpecs", 12), ("fieldOffsets", 8),
    ("typeDefinitionsSizes", 8), ("metadataUsages", 8),
]


def inspect_metadata(pe, type_count):
    candidates = []
    for hit in occurrences(pe.data, struct.pack("<Q", type_count)):
        p = hit-80
        if p < 0 or p % 8 or p+128 > len(pe.data) or pe.q(p+96) != type_count:
            continue
        try:
            fields = {}
            for i, (name, size) in enumerate(METADATA_FIELDS):
                count, ptr = pe.q(p+i*16), pe.q(p+i*16+8)
                off = pe.extent(count, ptr, size)
                fields[name] = dict(count=count, pointer=f"0x{ptr:X}", fileOffset=off,
                                    extentBytes=count*size)
            types = fields["types"]
            types_off = types["fileOffset"]
            valid_types = 0
            for i in range(types["count"]):
                pe.offset(pe.q(types_off+i*8), 16)
                valid_types += 1
            candidates.append(dict(va=f"0x{pe.va(p):X}", rva=f"0x{pe.va(p)-pe.base:X}",
                                   fileOffset=p, fields=fields, fileBackedTypePointers=valid_types))
        except (ValueError, struct.error):
            continue
    return candidates


def inspect_modules(pe):
    modules = {}
    for marker in (b"Assembly-CSharp.dll\0", b"mscorlib.dll\0", b"PlayerEnums.dll\0"):
        for name_off in occurrences(pe.data, marker):
            try:
                name_va = pe.va(name_off)
            except ValueError:
                continue
            for p in occurrences(pe.data, struct.pack("<Q", name_va)):
                if p % 8 or p+136 > len(pe.data):
                    continue
                try:
                    module = read_module(pe, pe.va(p))
                    modules[module["va"]] = module
                except (ValueError, struct.error, UnicodeError):
                    continue
    return list(modules.values())


def read_module(pe, va):
    p = pe.offset(va, 136)
    name = pe.string(pe.q(p))
    if not name.endswith(".dll") and name != "__Generated":
        raise ValueError("not a codegen module name")
    count = pe.q(p+8)
    method_ptr = pe.q(p+16)
    off = pe.extent(count, method_ptr, 8)
    pe.extent(count, pe.q(p+40), 4)  # invokerIndices
    method_nonnull = 0
    if count:
        for i in range(count):
            ptr = pe.q(off+i*8)
            if ptr:
                pe.offset(ptr)
                if not pe.executable(ptr):
                    raise ValueError("method pointer is outside executable sections")
                method_nonnull += 1
    return dict(name=name, va=f"0x{va:X}", rva=f"0x{va-pe.base:X}", fileOffset=p,
                methodPointerCount=count, methodPointers=f"0x{method_ptr:X}",
                nonnullFileBackedMethodPointers=method_nonnull,
                invokerIndices=f"0x{pe.q(p+40):X}")


def inspect_code(pe, anchors, expected_modules):
    candidates = []
    # Find the count/pointer pair at offset 120, validate the complete module
    # array, and require the independently located anchor module addresses.
    arrays = set()
    anchor_vas = {int(a["va"], 16) for a in anchors}
    for hit in occurrences(pe.data, struct.pack("<Q", expected_modules)):
        if hit < 120 or hit % 8 or hit+16 > len(pe.data):
            continue
        try:
            array = pe.offset(pe.q(hit+8), expected_modules*8)
            pointers = set(struct.unpack_from(f"<{expected_modules}Q", pe.data, array))
            if anchor_vas and anchor_vas.issubset(pointers):
                arrays.add((hit-120, array))
        except (ValueError, struct.error):
            continue
    for p, array in sorted(arrays):
        if p < 0 or p % 8 or p+136 > len(pe.data):
            continue
        try:
            modules = [read_module(pe, pe.q(array+i*8)) for i in range(expected_modules)]
            if len({m["name"] for m in modules}) != expected_modules:
                continue
            fields = {}
            for name, count_off, ptr_off, size in [
                ("reversePInvokeWrappers", 0, 8, 8),
                ("genericMethodPointers", 16, 24, 8),
                ("invokerPointers", 40, 48, 8),
                ("unresolvedVirtualCallPointers", 56, 64, 8),
                ("interopData", 88, 96, 56),
                ("windowsRuntimeFactoryTable", 104, 112, 16),
                ("codeGenModules", 120, 128, 8),
            ]:
                count, ptr = pe.q(p+count_off), pe.q(p+ptr_off)
                fields[name] = dict(count=count, pointer=f"0x{ptr:X}",
                                    fileOffset=pe.extent(count, ptr, size), extentBytes=count*size)
            candidates.append(dict(va=f"0x{pe.va(p):X}", rva=f"0x{pe.va(p)-pe.base:X}",
                                   fileOffset=p, fields=fields, modules=modules))
        except (ValueError, struct.error, UnicodeError):
            continue
    return candidates


def references(pe, metadata, code):
    targets = {int(x["va"], 16): "metadataRegistration" for x in metadata}
    targets.update({int(x["va"], 16): "codeRegistration" for x in code})
    result = []
    for section in pe.sections:
        if not section["flags"] & 0x20000000:
            continue
        start = section["rawOffset"]
        data = pe.data[start:start+section["rawSize"]]
        # AMD64 LEA reg,[RIP+disp32], restricted to 64-bit REX encodings.
        for prefix in (b"\x48\x8d", b"\x4c\x8d"):
            for rel in occurrences(data, prefix):
                o = start+rel
                if o+7 > len(pe.data) or pe.data[o+2] & 0xc7 != 0x05:
                    continue
                va = pe.va(o)
                target = va+7+struct.unpack_from("<i", pe.data, o+3)[0]
                if target in targets:
                    reg = ((pe.data[o+2] >> 3) & 7)+(8 if prefix[0] == 0x4c else 0)
                    names = ("RAX", "RCX", "RDX", "RBX", "RSP", "RBP", "RSI", "RDI",
                             "R8", "R9", "R10", "R11", "R12", "R13", "R14", "R15")
                    record = dict(va=f"0x{va:X}", fileOffset=o,
                                       instructionBytes=pe.data[o:o+7].hex(),
                                       interpretation=f"LEA {names[reg]}, [RIP+disp32]",
                                       targetKind=targets[target], targetVA=f"0x{target:X}",
                                       following48Bytes=pe.data[o+7:o+55].hex())
                    nxt = o+7
                    if pe.data[nxt:nxt+2] == bytes((prefix[0], 0x89)) and pe.data[nxt+2] == pe.data[o+2]:
                        dest = va+14+struct.unpack_from("<i", pe.data, nxt+3)[0]
                        section_name = next((s["name"] for s in pe.sections if s["rva"] <= dest-pe.base < s["rva"]+max(s["virtualSize"], s["rawSize"])), None)
                        try:
                            dest_offset = pe.offset(dest, 8)
                        except ValueError:
                            dest_offset = None  # Zero-initialized virtual section tail.
                        record["immediateStore"] = dict(va=f"0x{va+7:X}", fileOffset=nxt,
                            instructionBytes=pe.data[nxt:nxt+7].hex(),
                            interpretation=f"MOV [RIP+disp32], {names[reg]}", destinationVA=f"0x{dest:X}",
                            destinationFileOffset=dest_offset, destinationSection=section_name)
                    result.append(record)
    return result


def validate_indices(pe, metadata, code, method_count):
    if len(metadata) != 1 or len(code) != 1:
        return dict(status="not-run", reason="requires unique registration candidates")
    m, c = metadata[0]["fields"], code[0]["fields"]
    errors = []
    specs = m["methodSpecs"]
    for i in range(specs["count"]):
        method, cls, inst = struct.unpack_from("<iii", pe.data, specs["fileOffset"]+i*12)
        if (method_count is not None and not 0 <= method < method_count) or not -1 <= cls < m["genericInsts"]["count"] or not -1 <= inst < m["genericInsts"]["count"]:
            errors.append(f"methodSpec[{i}] index out of range")
    generic = m["genericMethodTable"]
    for i in range(generic["count"]):
        spec, method, invoker, adjustor = struct.unpack_from("<iiii", pe.data, generic["fileOffset"]+i*16)
        if not 0 <= spec < specs["count"] or not -1 <= method < c["genericMethodPointers"]["count"] or not -1 <= invoker < c["invokerPointers"]["count"]:
            errors.append(f"genericMethod[{i}] index out of range")
    invokers = 0
    for module in code[0]["modules"]:
        off = pe.offset(int(module["invokerIndices"], 16), module["methodPointerCount"]*4) if module["methodPointerCount"] else 0
        for i in range(module["methodPointerCount"]):
            index = struct.unpack_from("<i", pe.data, off+i*4)[0]
            if not -1 <= index < c["invokerPointers"]["count"]:
                errors.append(f"{module['name']} invoker[{i}] index out of range")
            invokers += 1
    return dict(status="passed" if not errors else "failed", methodSpecsChecked=specs["count"],
                methodDefinitionBoundsChecked=method_count is not None,
                genericMethodsChecked=generic["count"], moduleInvokerIndicesChecked=invokers,
                errors=errors[:100], errorCount=len(errors),
                limitations=["Generic adjustor-thunk bounds and generic type-argument contents are not decoded."])


def fingerprint(path):
    path = Path(path).resolve()
    data = path.read_bytes()
    return dict(path=str(path), sha256=hashlib.sha256(data).hexdigest(), sizeBytes=len(data))


def token_pairings(pe, metadata_path, metadata, code):
    if len(metadata) != 1 or len(code) != 1:
        return []
    from inspect_metadata107 import inspect
    parsed = inspect(metadata_path.read_bytes(), metadata[0]["fields"]["types"]["count"])
    if parsed["validation"]["status"] != "passed":
        raise ValueError("paired metadata reader validation failed")
    modules = {m["name"]: m for m in code[0]["modules"]}
    result = []
    for method in parsed["selectedMethods"]:
        module = modules.get(method["image"])
        token = method["token"]
        rid = token & 0xffffff
        if module and token >> 24 == 6 and 0 < rid <= module["methodPointerCount"]:
            off = pe.offset(int(module["methodPointers"], 16), module["methodPointerCount"]*8)+(rid-1)*8
            va = pe.q(off)
            result.append(dict(image=method["image"], namespace=method["namespace"],
                type=method["declaringTypeName"], method=method["name"],
                methodIndex=method["methodIndex"], token=f"0x{token:08X}",
                slot=rid-1, pointerFileOffset=off, nativeVA=f"0x{va:X}", nativeRVA=f"0x{va-pe.base:X}",
                nativeFileOffset=pe.offset(va) if va else None,
                evidence="Metadata method token RID selects the codegen module method pointer slot; static pairing only."))
    return result


def validate_output(path, inputs):
    project = Path(__file__).resolve().parent.parent
    destination = path.resolve()
    # Resolve the destination without allowing a linked artifact directory to
    # expand the boundary outside the resolved project.
    roots = [project / name for name in ("evidence", "out")]
    if not any(destination.is_relative_to(root) and destination != root for root in roots):
        raise ValueError("output must resolve inside this project's evidence/ or out/ directory")
    if destination in {Path(p).resolve() for p in inputs}:
        raise ValueError("output would overwrite a source input")
    if destination.is_dir():
        raise ValueError("output path names a directory")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("binary", type=Path)
    parser.add_argument("--type-definitions", type=int)
    parser.add_argument("--images", type=int)
    parser.add_argument("--metadata", type=Path, help="Paired version-107 metadata; supplies section counts")
    parser.add_argument("--runtime-root", type=Path, default=Path(r"F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp"))
    parser.add_argument("--output", type=Path, required=True)
    args = parser.parse_args()
    try:
        validate_output(args.output, [args.binary, __file__]+([args.metadata] if args.metadata else []))
    except ValueError as exc:
        parser.error(str(exc))
    method_count = None
    if args.metadata:
        header = args.metadata.read_bytes()[:392]
        if len(header) != 392 or struct.unpack_from("<II", header) != (0xFAB11BAF, 107):
            parser.error("metadata must have the supported version-107 header")
        method_count = struct.unpack_from("<i", header, 8+5*12+8)[0]
        type_defs = struct.unpack_from("<i", header, 8+19*12+8)[0]
        images = struct.unpack_from("<i", header, 8+21*12+8)[0]
        if args.type_definitions not in (None, type_defs) or args.images not in (None, images):
            parser.error("supplied counts disagree with metadata header")
        args.type_definitions, args.images = type_defs, images
    if not args.type_definitions or not args.images:
        parser.error("supply --metadata or positive --type-definitions and --images")
    if not 0 < args.images <= 10000 or not 0 < args.type_definitions <= 20_000_000:
        parser.error("metadata counts are outside inspection limits")
    pe = PE(args.binary)
    metadata = inspect_metadata(pe, args.type_definitions)
    anchors = inspect_modules(pe)
    code = inspect_code(pe, anchors, args.images)
    result = dict(schemaVersion=1, evidenceKind="Ordinary shell static PE inspection; not REA Evidence",
                  binary=dict(path=str(pe.path), sha256=hashlib.sha256(pe.data).hexdigest(),
                              sizeBytes=len(pe.data), imageBase=f"0x{pe.base:X}"),
                  inputs=dict(typeDefinitionsCount=args.type_definitions, imagesCount=args.images),
                  metadataRegistrationCandidates=metadata, anchorModules=anchors,
                  codeRegistrationCandidates=code, ripRelativeReferences=references(pe, metadata, code),
                  indexValidation=validate_indices(pe, metadata, code, method_count),
                  sourceInputs=[fingerprint(args.runtime_root / p) for p in (
                      "il2cpp-class-internals.h", "il2cpp-metadata.h", "il2cpp-runtime-metadata.h",
                      "il2cpp-pinvoke-support.h", "vm/GlobalMetadata.cpp")]+[fingerprint(__file__)],
                  limitations=["Installed runtime AMD64 layouts are a hypothesis for the game revision.",
                               "Static file-backed pointer validation does not observe runtime registration.",
                               "Candidate linkage to the actual startup registration call remains unverified."])
    if args.metadata:
        result["metadata"] = fingerprint(args.metadata)
        result["methodTokenPairings"] = token_pairings(pe, args.metadata, metadata, code)
        result["sourceInputs"].append(fingerprint(Path(__file__).with_name("inspect_metadata107.py")))
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(result, indent=2)+"\n", encoding="utf-8")
    print(json.dumps(dict(output=str(args.output), metadataCandidates=len(metadata),
                          typesCounts=[x["fields"]["types"]["count"] for x in metadata],
                          anchorModules=len(anchors), codeCandidates=len(code))))


if __name__ == "__main__":
    main()

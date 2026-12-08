"""Read PE tables and selected metadata tokens for SPT contract inspection.

No target library is loaded or executed. This uses the local metadata-107
reader for declarations only; it does not establish callable API behavior.
"""
from __future__ import annotations

import argparse
import hashlib
import json
import re
import struct
from pathlib import Path

import inspect_metadata107


def identity(path: Path) -> dict:
    data = path.read_bytes()
    return {"path": str(path.resolve()), "bytes": len(data), "sha256": hashlib.sha256(data).hexdigest()}


def inspect_pe(path: Path) -> dict:
    data = path.read_bytes()
    def unpack(fmt, offset):
        if offset < 0 or offset + struct.calcsize(fmt) > len(data):
            raise ValueError(f"out-of-range PE read in {path}")
        return struct.unpack_from(fmt, data, offset)

    if data[:2] != b"MZ":
        raise ValueError("expected PE MZ header")
    pe, = unpack("<I", 0x3C)
    if data[pe:pe + 4] != b"PE\0\0":
        raise ValueError("expected PE signature")
    machine, section_count = unpack("<HH", pe + 4)
    optional_size, = unpack("<H", pe + 20)
    optional = pe + 24
    magic, = unpack("<H", optional)
    if magic != 0x20B:
        raise ValueError("expected PE32+")
    image_base, = unpack("<Q", optional + 24)
    sections = []
    for i in range(section_count):
        start = optional + optional_size + 40 * i
        virtual_size, virtual_address, raw_size, raw_pointer = unpack("<IIII", start + 8)
        sections.append((virtual_address, raw_size, raw_pointer))

    def offset(rva):
        for va, size, raw in sections:
            if va <= rva < va + size:
                result = raw + rva - va
                if result >= len(data):
                    raise ValueError("PE RVA maps beyond file")
                return result
        raise ValueError(f"PE RVA 0x{rva:X} not file-backed")

    def string(rva):
        start = offset(rva)
        end = data.find(b"\0", start, min(start + 4096, len(data)))
        if end < 0:
            raise ValueError("unterminated PE string")
        return data[start:end].decode("ascii", errors="strict")

    export_rva, export_size, import_rva, import_size = unpack("<IIII", optional + 112)
    exports = []
    if export_rva:
        directory = offset(export_rva)
        base, function_count, name_count, functions_rva, names_rva, ordinals_rva = unpack("<IIIIII", directory + 16)
        for i in range(name_count):
            name_rva, = unpack("<I", offset(names_rva) + i * 4)
            ordinal_index, = unpack("<H", offset(ordinals_rva) + i * 2)
            if ordinal_index >= function_count:
                raise ValueError("export ordinal exceeds function count")
            function_rva, = unpack("<I", offset(functions_rva) + ordinal_index * 4)
            exports.append({"name": string(name_rva), "ordinal": base + ordinal_index,
                            "rva": f"0x{function_rva:X}",
                            "forwarder": string(function_rva) if export_rva <= function_rva < export_rva + export_size else None})

    imports = []
    if import_rva:
        for index in range(4096):
            descriptor = offset(import_rva) + 20 * index
            original, timestamp, forward_chain, name_rva, first_thunk = unpack("<IIIII", descriptor)
            if not any((original, timestamp, forward_chain, name_rva, first_thunk)):
                break
            module = string(name_rva)
            symbols = []
            table = offset(original or first_thunk)
            for i in range(8192):
                thunk, = unpack("<Q", table + i * 8)
                if not thunk:
                    break
                symbols.append({"ordinal": thunk & 0xFFFF} if thunk & (1 << 63)
                               else {"name": string(thunk + 2)})
            else:
                raise ValueError("import thunk scan bound exceeded")
            imports.append({"module": module, "symbols": symbols})
        else:
            raise ValueError("import descriptor scan bound exceeded")

    selected_strings = []
    if path.name.lower() == "version.dll":
        needles = ("unityplayer:", "doorstop:", "metadata: stock", "guard thunks", "coreclr:",
                   "icall: engine names", "GameAssembly.dll", "il2cpp_domain_get")
        for match in re.finditer(rb"[\x20-\x7e]{5,}", data):
            text = match.group().decode("ascii")
            if any(needle in text for needle in needles):
                selected_strings.append({"fileOffset": f"0x{match.start():X}", "text": text})
    return {**identity(path), "machine": f"0x{machine:X}", "imageBase": f"0x{image_base:X}",
            "namedExports": exports, "imports": imports, "selectedAsciiStrings": selected_strings}


def metadata_tokens(path: Path, native_types_count: int | None) -> dict:
    report = inspect_metadata107.inspect(path.read_bytes(), native_types_count, full=True)
    types = report["decodedTables"]["typeDefinitions"]
    methods = report["decodedTables"]["methods"]
    selected = []
    for index, method in enumerate(methods):
        owner = types[method["declaringType"]]
        if owner["name"] != "Type" or owner["namespace"] != "System":
            continue
        if method["name"] not in ("GetHashCode", "op_Equality") and method["token"] not in (100666354, 100666369):
            continue
        selected.append({"methodIndex": index, **method, "tokenHex": f"0x{method['token']:08X}",
                         "declaringTypeName": owner["name"], "namespace": owner["namespace"],
                         "image": report["images"][owner["imageIndex"]]["name"]})
    return {**identity(path), "selectedSystemTypeMethods": selected,
            "prepatchRequiredTokenPresentOnSystemType": any(row["token"] == 100666354 for row in selected),
            "installedProxyEqualityTokenPresentOnSystemType": any(row["token"] == 100666369 for row in selected)}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("game_root", type=Path)
    parser.add_argument("--probe-metadata", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    args = parser.parse_args()
    project = Path(__file__).resolve().parent.parent
    output = args.output.resolve()
    if not output.is_relative_to(project / "out"):
        raise ValueError("output must remain under this project's out/")
    paths = [args.game_root / name for name in ("GameAssembly.dll", "UnityPlayer.dll", "version.dll", "winhttp.dll")]
    paths.append(args.game_root / "EscapeFromTarkov_Data/Plugins/x86_64/lib_burst_generated.dll")
    paths.append(args.probe_metadata.resolve().parents[3] / "GameAssembly.dll")
    result = {"evidenceKind": "Ordinary Python static PE and metadata inspection; not REA Evidence.",
              "reader": identity(Path(__file__)), "metadataReader": identity(Path(inspect_metadata107.__file__)),
              "nativeArtifacts": [inspect_pe(path) for path in paths],
              "gameMetadata": metadata_tokens(args.game_root / "EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat", 105156),
              "probeMetadata": metadata_tokens(args.probe_metadata, None),
              "limitations": ["PE tables and strings are static observations; no library was loaded or called.",
                              "Delay-load tables, ordinal-only exports, and native code control flow are outside this helper's coverage.",
                              "The game typesCount is pinned to the independently recovered target value 105156; type semantics are not decoded here."]}
    output.parent.mkdir(parents=True, exist_ok=True)
    output.write_text(json.dumps(result, indent=2) + "\n", encoding="utf-8")
    print(json.dumps({"output": str(output), "artifacts": len(result["nativeArtifacts"]),
                      "gameSystemTypeMethods": result["gameMetadata"]["selectedSystemTypeMethods"],
                      "probeSystemTypeMethods": result["probeMetadata"]["selectedSystemTypeMethods"]}, indent=2))


if __name__ == "__main__":
    main()

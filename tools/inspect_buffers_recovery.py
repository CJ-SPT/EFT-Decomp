"""Collect original declarations and native disassembly for bsg.system.buffers."""
from __future__ import annotations

import argparse
import hashlib
import json
from pathlib import Path
import re

from inspect_registration import PE
from inspect_runtime_startup import StartupPE, decode
from inspect_type_contracts import Contracts


def identity(path: Path) -> dict:
    digest = hashlib.sha256()
    with path.open("rb") as stream:
        for block in iter(lambda: stream.read(1024 * 1024), b""):
            digest.update(block)
    return {"path": str(path.resolve()), "bytes": path.stat().st_size, "sha256": digest.hexdigest()}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--game-root", type=Path, default=Path(r"E:\SPT 5.0.x"))
    parser.add_argument("--project-root", type=Path, default=Path(__file__).resolve().parent.parent)
    parser.add_argument("--runtime-root", type=Path, default=Path(r"F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp"))
    args = parser.parse_args()
    root, game = args.project_root.resolve(), args.game_root.resolve()
    out = root / "out/buffers-recovery/final"
    out.mkdir(parents=True, exist_ok=True)
    binary = game / "GameAssembly.dll"
    metadata = game / "EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat"
    registration = root / "evidence/registration-feasibility.json"
    reg = json.loads(registration.read_text(encoding="utf-8-sig"))
    if identity(binary)["sha256"] != reg["binary"]["sha256"] or identity(metadata)["sha256"] != reg["metadata"]["sha256"]:
        raise ValueError("native/metadata input identity differs from the reviewed registration")
    kind_header = args.runtime_root / "il2cpp-blob.h"
    kind_names = {int(value, 16): name for name, value in re.findall(r"IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9a-fA-F]+)", kind_header.read_text(encoding="utf-8-sig"))}
    contracts = Contracts(PE(binary), metadata.read_bytes(), reg, kind_names)
    image = next(row for row in contracts.meta["images"] if row["name"] == "bsg.system.buffers.dll")
    declarations = []
    for type_index in range(image["typeStart"], image["typeStart"] + image["typeCount"]):
        row = contracts.tables["typeDefinitions"][type_index]
        methods = []
        for method_index in range(max(0, row["methodStart"]), row["methodStart"] + row["method_count"]):
            method = contracts.tables["methods"][method_index]
            params = contracts.tables["parameters"][method["parameterStart"]:method["parameterStart"] + method["parameterCount"]]
            item = {"methodIndex": method_index, **method, "tokenHex": f"0x{method['token']:08X}",
                    "returnTypeContract": contracts.describe_type(method["returnType"]),
                    "parameters": [{**param, "typeContract": contracts.describe_type(param["typeIndex"])} for param in params]}
            if method["genericContainerIndex"] >= 0:
                generic = contracts.tables["genericContainers"][method["genericContainerIndex"]]
                item["genericContainer"] = generic
                item["genericParameters"] = contracts.tables["genericParameters"][generic["genericParameterStart"]:generic["genericParameterStart"] + generic["type_argc"]]
            methods.append(item)
        declarations.append({"typeDefinitionIndex": type_index, **row, "methods": methods,
                             "parentTypeContract": contracts.describe_type(row["parentIndex"]) if row["parentIndex"] >= 0 else None})
    if image["typeCount"] != 4 or sum(len(row["methods"]) for row in declarations) != 4:
        raise ValueError("reviewed image declaration count changed")

    pe = StartupPE(binary)
    ranges = [(0x1829D4690, 0x1829D474B, 0), (0x1829D4750, 0x1829D49EA, 0),
              (0x1829D49F0, 0x1829D4C22, 0)]
    iced = game / "BepInEx/core/Iced.dll"
    decoded, decoded_path, helper = decode(pe, ranges, out / "native", iced)
    bodies = []
    for begin, end, _ in ranges:
        offset = pe.offset(begin, end - begin)
        raw = pe.data[offset:offset + end - begin]
        bodies.append({"va": f"0x{begin:X}", "rva": f"0x{begin-pe.base:X}", "fileOffset": offset,
                       "endExclusive": f"0x{end:X}", "bytes": len(raw), "bytesHex": raw.hex(),
                       "sha256": hashlib.sha256(raw).hexdigest(),
                       "instructionCount": len(next(job for job in decoded if job["address"] == begin)["instructions"])})
    # Only bounded declaration/address records are retained from script.json.
    script = game / "IL2CPP Dump/script.json"
    addresses = {begin-pe.base for begin, _, _ in ranges} | {0x3338D10, 0x2DEB860}
    selected_script_records = []
    with script.open("r", encoding="utf-8-sig") as stream:
        lines = iter(enumerate(stream, 1))
        for line_number, line in lines:
            match = re.search(r'"Address": (\d+)', line)
            if match and int(match.group(1)) in addresses:
                following = [next(lines)[1].strip() for _ in range(3)]
                if any("ArrayPoolExtensions" in value for value in following) or len(selected_script_records) < 5:
                    selected_script_records.append({"line": line_number, "address": int(match.group(1)), "recordLines": following})

    report = {
        "declarations": declarations,
        "bodies": bodies,
        "disassembly": decoded,
        "scriptRecords": selected_script_records,
    }
    destination = out / "native-selection.json"
    destination.write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
    print(destination)


if __name__ == "__main__":
    main()

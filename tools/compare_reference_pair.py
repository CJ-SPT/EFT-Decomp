"""Compare current/backup reference bytes offline; backup provenance stays unknown."""
import argparse
import hashlib
import json
from pathlib import Path

from inspect_registration import PE, validate_output


def fingerprint(path, data):
    return {"path": str(path.resolve()), "bytes": len(data), "sha256": hashlib.sha256(data).hexdigest()}


def compare(game_root):
    current = game_root / "GameAssembly.dll"
    backup = game_root / "GameAssembly.dll.spt-bak"
    pe = PE(current)
    a, b = pe.data, backup.read_bytes()
    if len(a) != len(b):
        raise ValueError("native sizes differ; section-based comparison needs review")
    section_table_end = min(s["rawOffset"] for s in pe.sections)
    sections = []
    for section in pe.sections:
        start, size = section["rawOffset"], section["rawSize"]
        x, y = a[start:start+size], b[start:start+size]
        changed = sum(u != v for u, v in zip(x, y)) if x != y else 0
        virtual_size = min(section["virtualSize"], size)
        sections.append({**section, "differentByteCount": changed,
            "virtualPayloadByteCount": virtual_size,
            "everyVirtualPayloadByteDiffers": bool(virtual_size and changed == virtual_size and
                x[virtual_size:] == y[virtual_size:] and all(u != v for u, v in zip(x[:virtual_size], y[:virtual_size]))),
            "currentSha256": hashlib.sha256(x).hexdigest(), "backupSha256": hashlib.sha256(y).hexdigest()})
    native = {"current": fingerprint(current, a), "backup": fingerprint(backup, b),
        "headersIdentical": a[:section_table_end] == b[:section_table_end], "sections": sections,
        "differentByteCount": sum(s["differentByteCount"] for s in sections),
        "overlayIdentical": a[max(s["rawOffset"]+s["rawSize"] for s in pe.sections):] == b[max(s["rawOffset"]+s["rawSize"] for s in pe.sections):]}
    metadata = game_root / "EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat"
    metadata_backup = metadata.with_name(metadata.name + ".spt-bak")
    x, y = metadata.read_bytes(), metadata_backup.read_bytes()
    return {"schemaVersion": 1, "evidenceKind": "Ordinary Python static byte comparison; not REA Evidence.",
        "native": native, "metadata": {"current": fingerprint(metadata, x), "backup": fingerprint(metadata_backup, y),
            "lengthDifference": len(x)-len(y), "differentByteCountCommonLength": sum(u != v for u, v in zip(x, y)),
            "currentFirst16Hex": x[:16].hex(), "backupFirst16Hex": y[:16].hex()},
        "limitations": ["Backup names do not establish original/vanilla provenance or identify the producer of transformations.",
            "Different executable bytes and nonstandard backup metadata are observations, not an identified encryption algorithm.",
            "Identical table bytes do not establish executable/runtime compatibility; neither reference binary was loaded."]}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--game-root", type=Path, default=Path(__file__).resolve().parents[3])
    parser.add_argument("--output", type=Path, default=Path(__file__).resolve().parents[1]/"evidence/reference-differences.json")
    args = parser.parse_args()
    root = args.game_root.resolve()
    inputs = [root/"GameAssembly.dll", root/"GameAssembly.dll.spt-bak",
        root/"EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat",
        root/"EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat.spt-bak", Path(__file__)]
    validate_output(args.output, inputs)
    result = compare(root)
    result["reader"] = fingerprint(Path(__file__), Path(__file__).read_bytes())
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(result, indent=2)+"\n", encoding="utf-8")
    print(json.dumps({"output": str(args.output), "differentNativeBytes": result["native"]["differentByteCount"],
        "metadataLengthDifference": result["metadata"]["lengthDifference"]}))


if __name__ == "__main__":
    main()

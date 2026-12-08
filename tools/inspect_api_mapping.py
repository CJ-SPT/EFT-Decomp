"""Retain the observed version.dll canonical-name table for source recovery.

This is an offline table/export-address join. Packed flag semantics and runtime
resolver behavior remain unverified; no integration or API bridge is produced.
"""
import argparse
import hashlib
import json
from pathlib import Path
import re

from inspect_registration import fingerprint, validate_output
from inspect_runtime_startup import StartupPE


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--loader", type=Path, default=Path(r"E:\SPT 5.0.x\version.dll"))
    parser.add_argument("--binary", type=Path, default=Path(r"E:\SPT 5.0.x\GameAssembly.dll"))
    parser.add_argument("--header", type=Path, default=Path(r"F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-api-functions.h"))
    parser.add_argument("--output", type=Path, default=Path(__file__).resolve().parent.parent/"evidence/api-mapping.json")
    args = parser.parse_args()
    validate_output(args.output, [args.loader, args.binary, args.header, __file__])
    loader, game = StartupPE(args.loader), StartupPE(args.binary)
    # Artifact-specific table start/count observed in loader instructions at
    # VA0x180004444 and0x18000442E. Do not infer table identity from ordering.
    table_va, count = 0x1800E3570, 235
    offset = loader.offset(table_va, count*16)
    header_text = args.header.read_text(encoding="utf-8-sig")
    prototypes = {}
    for line in header_text.splitlines():
        match = re.match(r"\s*(DO_API(?:_NO_RETURN)?)\(([^,]+),\s*(il2cpp_\w+),\s*(.*)\);", line)
        if match:
            prototypes[match[3]] = dict(returnType=match[2].strip(), parameters=match[4].strip(), sourceLine=line.strip())
    exports = {}
    for export in game.exports:
        exports.setdefault(export["va"]-game.base, []).append(export)
    records = []
    for i in range(count):
        off = offset+i*16
        name_pointer, packed = loader.q(off), loader.q(off+8)
        name = loader.string(name_pointer)
        if not re.fullmatch(r"il2cpp_\w+", name):
            raise ValueError(f"unexpected table name at index{i}")
        low, high = packed & 0xffffffff, packed >> 32
        matches = exports.get(low, [])
        records.append(dict(name=name, tableIndex=i, recordFileOffset=off,
            namePointerVA=f"0x{name_pointer:X}", storedQword=f"0x{packed:016X}",
            storedLow32=f"0x{low:X}", storedHigh32=high,
            exactGameExportAddressMatches=matches, installedHeaderPrototype=prototypes.get(name),
            status="observed-table-row-and-export-address-join" if matches else "observed-table-row-only"))
    result = dict(schemaVersion=1, scope="Static native API name recovery for code understanding; compatibility investigation stopped at user request.",
        evidenceKind="Ordinary offline PE reads; not REA Evidence; no target execution", loader=fingerprint(args.loader),
        binary=fingerprint(args.binary), sourceInputs=[fingerprint(__file__),fingerprint(args.header)],
        table=dict(va=f"0x{table_va:X}", fileOffset=offset, count=count, stride=16,
            sha256=hashlib.sha256(loader.data[offset:offset+count*16]).hexdigest()), records=records,
        summary=dict(canonicalNames=len(records), rowsJoiningOriginalExports=sum(bool(r["exactGameExportAddressMatches"]) for r in records)),
        limitations=["Name pointers and packed values are directly observed table data; low32-to-export equality is an address join.",
            "Packed high32 semantics and complete resolver control/data flow are unverified. This is not a fully verified API resolver map.",
            "Stored low values without export matches are preserved without interpreting them as loader-local shims.",
            "Installed-header signatures belong to a different editor revision and do not prove the game's calling ABI.",
            "No ordinal-order matching, runtime lookup, bridge generation, deployment, or engine integration was performed."])
    args.output.write_text(json.dumps(result,indent=2)+"\n",encoding="utf-8")
    print(json.dumps(result["summary"]))


if __name__ == "__main__":
    main()

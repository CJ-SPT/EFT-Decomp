"""Bounded, offline AMD64 startup-path evidence using PE unwind data and Iced.

The target is never loaded. Native names are hypotheses unless they originate in
the PE export directory. Detailed decoded instructions are retained under out/.
"""
from __future__ import annotations

import argparse
import bisect
import hashlib
import json
import re
from pathlib import Path
import shutil
import struct
import subprocess
from collections import deque

from inspect_registration import PE, fingerprint, occurrences, validate_output


DECODER_SCRIPT = r'''
param([string]$InputPath, [string]$OutputPath, [string]$IcedPath)
$ErrorActionPreference = 'Stop'
Add-Type -Path $IcedPath
$jobs = ConvertFrom-Json -AsHashtable -InputObject ([IO.File]::ReadAllText($InputPath))
$result = foreach ($job in $jobs) {
    [byte[]]$bytes = [Convert]::FromHexString($job.bytesHex)
    $reader = [Iced.Intel.ByteArrayCodeReader]::new($bytes)
    $decoder = [Iced.Intel.Decoder]::Create(64, $reader)
    $decoder.IP = [uint64]$job.address
    $rows = [Collections.Generic.List[object]]::new()
    while ($reader.CanReadByte) {
        $instruction = $decoder.Decode()
        if ($instruction.IsInvalid) { throw "Invalid instruction at $($instruction.IP)" }
        $flow = $instruction.FlowControl.ToString()
        $row = [ordered]@{
            address = $instruction.IP
            length = $instruction.Length
            text = $instruction.ToString()
            flow = $flow
            mnemonic = $instruction.Mnemonic.ToString()
            op0Kind = $instruction.Op0Kind.ToString()
            op0Register = $instruction.Op0Register.ToString()
            op1Kind = $instruction.Op1Kind.ToString()
            op1Register = $instruction.Op1Register.ToString()
        }
        if ($flow -in @('Call','UnconditionalBranch','ConditionalBranch')) {
            $row.nearTarget = $instruction.NearBranchTarget
        }
        if ($instruction.IsIPRelativeMemoryOperand) {
            $row.memoryAddress = $instruction.IPRelativeMemoryAddress
        }
        $rows.Add($row)
    }
    @{ address = $job.address; instructions = @($rows.ToArray()) }
}
[IO.File]::WriteAllText($OutputPath, (ConvertTo-Json -Depth 12 -Compress -InputObject @($result)))
'''


class StartupPE(PE):
    def __init__(self, path):
        super().__init__(path)
        self.optional = struct.unpack_from("<I", self.data, 0x3c)[0]+24
        self.ranges = []
        rva, size = self.directory(3)
        if size % 12:
            raise ValueError("exception directory is not a RUNTIME_FUNCTION array")
        off = self.offset(self.base+rva, size)
        for i in range(size//12):
            begin, end, unwind = struct.unpack_from("<III", self.data, off+i*12)
            if begin >= end:
                raise ValueError("invalid unwind range")
            self.ranges.append((self.base+begin, self.base+end, self.base+unwind))
        self.ranges.sort()
        self.starts = [r[0] for r in self.ranges]
        self.exports = self.read_exports()
        self.imports = self.read_imports()

    def directory(self, index):
        return struct.unpack_from("<II", self.data, self.optional+112+index*8)

    def function(self, va):
        i = bisect.bisect_right(self.starts, va)-1
        if i >= 0 and self.ranges[i][0] <= va < self.ranges[i][1]:
            return self.ranges[i]
        return None

    def read_exports(self):
        rva, size = self.directory(0)
        off = self.offset(self.base+rva, 40)
        fields = struct.unpack_from("<IIHHIIIIIII", self.data, off)
        ordinal_base, functions, names, funcs_rva, names_rva, ords_rva = fields[5:]
        funcs = self.offset(self.base+funcs_rva, functions*4)
        name_table = self.offset(self.base+names_rva, names*4)
        ords = self.offset(self.base+ords_rva, names*2)
        result = []
        for i in range(names):
            name = self.string(self.base+struct.unpack_from("<I", self.data, name_table+i*4)[0])
            ordinal = struct.unpack_from("<H", self.data, ords+i*2)[0]
            target = struct.unpack_from("<I", self.data, funcs+ordinal*4)[0]
            result.append(dict(name=name, ordinal=ordinal_base+ordinal, va=self.base+target,
                               forwarded=rva <= target < rva+size))
        return result

    def read_imports(self):
        rva, size = self.directory(1)
        if not rva:
            return {}
        off = self.offset(self.base+rva, size)
        result = {}
        for i in range(size//20):
            original, timestamp, forwarder, name, iat = struct.unpack_from("<IIIII", self.data, off+i*20)
            if not any((original, timestamp, forwarder, name, iat)):
                break
            dll = self.string(self.base+name)
            thunk = self.offset(self.base+(original or iat))
            j = 0
            while True:
                value = self.q(thunk+j*8)
                if not value:
                    break
                imported = f"ordinal:{value & 0xffff}" if value >> 63 else self.string(self.base+value+2)
                result[self.base+iat+j*8] = f"{dll}!{imported}"
                j += 1
                if j > 10000:
                    raise ValueError("import thunk limit exceeded")
        return result


def raw_direct_references(pe, targets):
    result = []
    for s in pe.sections:
        if not s["flags"] & 0x20000000:
            continue
        off, size = s["rawOffset"], s["rawSize"]
        data = pe.data[off:off+size]
        for opcode in (0xe8, 0xe9):
            for o in occurrences(data, bytes([opcode])):
                if o+5 <= len(data):
                    va = pe.base+s["rva"]+o
                    target = va+5+struct.unpack_from("<i", data, o+1)[0]
                    if target in targets:
                        result.append(dict(address=va, opcode=opcode, target=target))
    return result


def raw_string_references(pe, target):
    result = []
    for s in pe.sections:
        if not s["flags"] & 0x20000000:
            continue
        off, size = s["rawOffset"], s["rawSize"]
        data = pe.data[off:off+size]
        for prefix in (b"\x48\x8d", b"\x4c\x8d"):
            for o in occurrences(data, prefix):
                if o+7 <= len(data) and data[o+2] & 0xc7 == 5:
                    va = pe.base+s["rva"]+o
                    address = va+7+struct.unpack_from("<i", data, o+3)[0]
                    if address == target:
                        result.append(dict(address=va, target=target))
    return result


def decode(pe, ranges, output_root, iced_path):
    helper = output_root / "decode_iced.ps1"
    jobs_path, decoded_path = output_root/"decode-input.json", output_root/"decoded-instructions.json"
    for file in (helper, jobs_path, decoded_path):
        validate_output(file, [pe.path, iced_path, __file__])
    output_root.mkdir(parents=True, exist_ok=True)
    helper.write_text(DECODER_SCRIPT, encoding="utf-8")
    jobs = []
    for begin, end, unwind in ranges:
        off = pe.offset(begin, end-begin)
        jobs.append(dict(address=begin, bytesHex=pe.data[off:off+end-begin].hex()))
    jobs_path.write_text(json.dumps(jobs), encoding="utf-8")
    pwsh = shutil.which("pwsh")
    if not pwsh:
        raise ValueError("PowerShell 7 is required for the installed Iced decoder")
    completed = subprocess.run([pwsh, "-NoProfile", "-File", str(helper), "-InputPath", str(jobs_path),
                               "-OutputPath", str(decoded_path), "-IcedPath", str(iced_path)],
                              capture_output=True, text=True, timeout=60)
    if completed.returncode:
        raise ValueError(completed.stderr.strip() or completed.stdout.strip())
    return json.loads(decoded_path.read_text(encoding="utf-8")), decoded_path, helper


def path_witness(instructions, destination):
    """Over-approximated intraprocedural CFG: do not evaluate branch predicates."""
    table = {i["address"]: i for i in instructions}
    entry = instructions[0]["address"]
    previous, queue = {entry: None}, deque([entry])
    while queue:
        address = queue.popleft()
        if address == destination:
            path = []
            while address is not None:
                path.append(address)
                address = previous[address]
            path.reverse()
            decisions = [{"address": f"0x{a:X}", "text": table[a]["text"],
                          "nextAddress": f"0x{b:X}"} for a,b in zip(path, path[1:])
                         if table[a]["flow"] in ("ConditionalBranch", "UnconditionalBranch")]
            return dict(status="reachable-in-overapproximated-CFG", instructionEdges=len(path)-1,
                        branchWitness=decisions,
                        limitation="Branch predicates and effects of calls are not evaluated; this is not a feasible runtime path proof.")
        instruction = table[address]
        flow = instruction["flow"]
        successors = []
        if flow in ("ConditionalBranch", "UnconditionalBranch"):
            successors.append(instruction["nearTarget"])
        if flow in ("Next", "Call", "IndirectCall", "ConditionalBranch"):
            successors.append(address+instruction["length"])
        for successor in successors:
            if successor in table and successor not in previous:
                previous[successor] = address
                queue.append(successor)
    return dict(status="no-path-in-bounded-CFG", limitation="Indirect branches and exception edges are not resolved.")


def find_function(decoded, begin):
    return next(j for j in decoded if int(j["address"]) == begin)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("binary", type=Path)
    parser.add_argument("--registration", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--details", type=Path, default=Path(__file__).resolve().parent.parent/"out/runtime-startup")
    parser.add_argument("--iced", type=Path, default=Path(r"E:\SPT 5.0.x\BepInEx\core\Iced.dll"))
    parser.add_argument("--runtime-root", type=Path, default=Path(r"F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp"))
    parser.add_argument("--extra-va", type=lambda x: int(x, 0), action="append", default=[])
    args = parser.parse_args()
    validate_output(args.output, [args.binary, args.registration, args.iced, __file__])
    pe = StartupPE(args.binary)
    reg = json.loads(args.registration.read_text())
    if reg["binary"]["sha256"] != hashlib.sha256(pe.data).hexdigest():
        raise ValueError("registration report does not identify this binary")
    seeds = [int(x["va"], 16) for x in reg["ripRelativeReferences"]]
    ranges = {pe.function(va) for va in seeds}
    ranges.discard(None)
    if len(ranges) != 1:
        raise ValueError("registration references do not share one unwind-bounded function")
    bootstrap = next(iter(ranges))[0]
    direct_refs = raw_direct_references(pe, {bootstrap})
    for ref in direct_refs:
        function = pe.function(ref["address"])
        if function:
            ranges.add(function)
    string_occurrences = [pe.va(o) for o in occurrences(pe.data, b"global-metadata.dat\0")]
    string_refs = [r for address in string_occurrences for r in raw_string_references(pe, address)]
    for ref in string_refs:
        function = pe.function(ref["address"])
        if function:
            ranges.add(function)
    for va in args.extra_va:
        function = pe.function(va)
        if not function:
            raise ValueError(f"extra address 0x{va:X} has no unwind function")
        ranges.add(function)
    if len(ranges) > 24 or any(e-b > 65536 for b,e,u in ranges):
        raise ValueError("requested decode exceeds bounded function budget")
    decoded, details, helper = decode(pe, sorted(ranges), args.details, args.iced.resolve())
    # Follow a narrowly specified source-comparison hypothesis: the first
    # direct call after registration in Runtime::Init is MetadataCache::Initialize;
    # its first direct call is GlobalMetadata::Initialize. Preserve inferred names.
    bootstrap_job = find_function(decoded, bootstrap)
    last_registration = max(seeds)
    cache_call = next((i for i in bootstrap_job["instructions"] if i["address"] > last_registration
                       and i["address"] < last_registration+512 and i["flow"] == "Call"), None)
    inferred = {"runtimeInit": bootstrap}
    if cache_call:
        cache_range = pe.function(cache_call["nearTarget"])
        if cache_range and cache_range[1]-cache_range[0] <= 65536:
            ranges.add(cache_range)
            decoded, details, helper = decode(pe, sorted(ranges), args.details, args.iced.resolve())
            cache_job = find_function(decoded, cache_range[0])
            global_call = next((i for i in cache_job["instructions"] if i["flow"] == "Call"), None)
            inferred["metadataCacheInitialize"] = cache_range[0]
            if global_call:
                global_range = pe.function(global_call["nearTarget"])
                if global_range and global_range[1]-global_range[0] <= 65536:
                    ranges.add(global_range)
                    inferred["globalMetadataInitialize"] = global_range[0]
                    decoded, details, helper = decode(pe, sorted(ranges), args.details, args.iced.resolve())
    functions = []
    known_globals = {int(x["immediateStore"]["destinationVA"], 16) for x in reg["ripRelativeReferences"] if "immediateStore" in x}
    for job in decoded:
        begin = int(job["address"])
        start, end, unwind = pe.function(begin)
        instructions = job["instructions"]
        for instruction in instructions:
            off = pe.offset(instruction["address"], instruction["length"])
            instruction["bytesHex"] = pe.data[off:off+instruction["length"]].hex()
            instruction["fileOffset"] = off
            if instruction.get("memoryAddress") in pe.imports:
                instruction["importName"] = pe.imports[instruction["memoryAddress"]]
        selected = [x for x in instructions if x["flow"] != "Next" or x.get("memoryAddress") in set(string_occurrences)|known_globals]
        functions.append(dict(beginVA=f"0x{start:X}", endVAExclusive=f"0x{end:X}", fileOffset=pe.offset(start),
            unwindInfoVA=f"0x{unwind:X}", bytes=end-start, instructionCount=len(instructions),
            sha256=hashlib.sha256(pe.data[pe.offset(start):pe.offset(start)+end-start]).hexdigest(),
            exportNames=[x for x in pe.exports if start <= x["va"] < end], selectedInstructions=selected))
    decoded_addresses = {i["address"]:i for j in decoded for i in j["instructions"]}
    for ref in direct_refs:
        instruction = decoded_addresses.get(ref["address"])
        ref["instructionBoundaryVerified"] = bool(instruction and instruction.get("nearTarget") == ref["target"])
    for ref in string_refs:
        instruction = decoded_addresses.get(ref["address"])
        ref["instructionBoundaryVerified"] = bool(instruction and instruction.get("memoryAddress") == ref["target"])
    graph = []
    decoded_begins = {int(j["address"]) for j in decoded}
    for job in decoded:
        for instruction in job["instructions"]:
            if instruction["flow"] == "Call" and instruction["nearTarget"] in decoded_begins:
                graph.append(dict(fromFunctionVA=f"0x{int(job['address']):X}", callVA=f"0x{instruction['address']:X}",
                                  toFunctionVA=f"0x{instruction['nearTarget']:X}",
                                  instruction=instruction, entryPath=path_witness(job["instructions"], instruction["address"])))
    registration_paths = [dict(referenceVA=f"0x{va:X}", path=path_witness(bootstrap_job["instructions"],va)) for va in seeds]
    # Full records include bytes as well as decoder output. Keep this file bound
    # to the report with a digest after all annotations are applied.
    details.write_text(json.dumps(decoded, indent=2)+"\n", encoding="utf-8")
    global_job = find_function(decoded, inferred["globalMetadataInitialize"]) if "globalMetadataInitialize" in inferred else None
    comparison_search = dict(scope="globalMetadataInitialize candidate only", instructionCount=0, matches=[])
    header_count_reads = []
    if global_job:
        comparison_search["instructionCount"] = len(global_job["instructions"])
        patterns = {"magic0xFAB11BAF": r"(?<![a-z0-9])0?FAB11BAFh\b", "version107": r"(?<![a-z0-9])6Bh\b", "headerSize392": r"(?<![a-z0-9])188h\b"}
        for instruction in global_job["instructions"]:
            if instruction["mnemonic"] == "Cmp":
                for name, pattern in patterns.items():
                    if re.search(pattern, instruction["text"], re.I):
                        comparison_search["matches"].append(dict(constant=name, instruction=instruction))
            for field, pattern in (("images.count", r"\[rcx\+110h\]"), ("assemblies.count", r"\[rcx\+11Ch\]")):
                if re.search(pattern, instruction["text"], re.I):
                    header_count_reads.append(dict(fieldHypothesis=field, instruction=instruction,
                        basis="Byte offset in the installed version107 header; RCX buffer identity is inferred from preceding load/store sequence."))
    wrapper_exports = []
    for edge in graph:
        if edge["toFunctionVA"] == f"0x{bootstrap:X}":
            function = next(f for f in functions if f["beginVA"] == edge["fromFunctionVA"])
            wrapper_exports.extend(x for x in function["exportNames"] if not x["name"].startswith("Dll"))
    findings = [
        dict(kind="observed", claim="All named game exports except standard platform entries use opaque strings; literal il2cpp_init is absent.",
             literalIl2cppInitPresent=any(x["name"] == "il2cpp_init" for x in pe.exports)),
        dict(kind="inference", claim="Two export wrappers that call the registration-containing initializer are consistent with il2cpp_init and il2cpp_init_utf16.",
             basis="One forwards its saved RCX to the common initializer and zero-extends AL; the other scans a UTF16 string then converts it before the same call.",
             candidateExports=wrapper_exports,
             scope="API identity is inferred from native behavior and differing-revision source, not an authoritative export-name mapping."),
        dict(kind="observed", claim="Both recovered registration structures are referenced and stored inside the initializer's decoded function region.",
             paths=registration_paths),
        dict(kind="observed", claim="The initializer directly calls a second function, whose first direct call reaches a third function that calls both filename-bearing loader wrappers.",
             roleCandidates={name:f"0x{va:X}" for name,va in inferred.items()},
             scope="Role names are source-comparison hypotheses; call instructions and addresses are observed."),
        dict(kind="unknown", claim="Metadata transformation, indirect callback behavior, and which load branch succeeds are not established.",
             consequence="The loaded buffer cannot be assumed to equal raw on-disk metadata solely from the filename reference."),
        dict(kind="bounded-negative" if not comparison_search["matches"] else "observed", claim="A bounded instruction-text search checked explicit CMP immediates for metadata magic, version107, and header-size392.",
             search=comparison_search,
             scope="Decoded function only; no whole-program or runtime absence claim.",
             sourceExplanation="Installed il2cpp-config.h defaults IL2CPP_DEBUG to0 and defines IL2CPP_ASSERT(expr) as void(0) when debug is disabled; release builds can omit all three assertions.",
             consequence="Their absence does not resolve or refute the on-disk stringLiterals-offset compatibility question."),
        dict(kind="inference", claim="The initializer's final path reads counts at byte offsets matching version107 images.count and assemblies.count.",
             observations=header_count_reads,
             limitation="This does not prove the full raw on-disk header is used unchanged or that all runtime layouts match."),
    ]
    result = dict(schemaVersion=1, evidenceKind="Ordinary shell PE/unwind inspection and bounded Iced decoding; not REA Evidence",
        binary=fingerprint(args.binary), decoder=fingerprint(args.iced), registrationEvidence=fingerprint(args.registration),
        sourceInputs=[fingerprint(__file__), fingerprint(Path(__file__).with_name("inspect_registration.py")), fingerprint(helper)]+
            [fingerprint(args.runtime_root/p) for p in ("il2cpp-api.cpp", "il2cpp-config.h", "vm/Runtime.cpp", "vm/GlobalMetadata.cpp", "vm/MetadataCache.cpp", "vm/MetadataLoader.cpp")],
        bootstrapCandidateVA=f"0x{bootstrap:X}", rawDirectReferences=direct_refs,
        metadataFilenameOccurrences=[f"0x{x:X}" for x in string_occurrences], metadataFilenameReferences=string_refs,
        functions=functions, callGraph=graph, findings=findings, completeDecodedInstructions=fingerprint(details),
        limitations=["No target code was executed; static paths do not establish runtime reachability or behavior.",
            "PE unwind ranges establish compiler function regions; inline names are not provided.",
            "Raw reference candidates are marked verified only when they coincide with decoded instruction boundaries.",
            "Indirect calls, exception paths, and branches outside selected functions are not completely resolved.",
            "The game exports have opaque names; source-level API identity requires additional corroboration.",
            "Installed runtime source revision differs from the game; source similarities are hypotheses."])
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(result, indent=2)+"\n", encoding="utf-8")
    print(json.dumps(dict(output=str(args.output), functions=len(functions), bootstrap=result["bootstrapCandidateVA"],
        directReferences=len(direct_refs), filenameReferences=len(string_refs))))


if __name__ == "__main__":
    main()

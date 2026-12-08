"""Bounded static explanation of the installed engine's startup service gate.

Decodes selected AMD64 ranges and constant strings without loading UnityPlayer
or GameAssembly. A historical probe exit and a later read-only service query
corroborate the gate; they do not constitute an instruction-level runtime trace.
"""
from __future__ import annotations

import argparse
import hashlib
import json
from pathlib import Path
import shutil
import subprocess

from inspect_registration import fingerprint, validate_output
from inspect_runtime_startup import StartupPE, decode, path_witness


EXPECTED_PLAYER_SHA256 = "97a6594681f5684a8daee3916cf69fd337e47c5cbf9646eca23389fb338d6107"


def xor_literal(pe: StartupPE, address: int, length: int) -> dict:
    off = pe.offset(address, length * 2 + 1)
    raw = pe.data[off:off + length * 2 + 1]
    decoded = bytes(raw[i] ^ raw[i + length + 1] for i in range(length))
    return {"address": f"0x{address:X}", "length": length, "rawBytesHex": raw.hex(),
            "rawBytesSha256": hashlib.sha256(raw).hexdigest(),
            "decode": "byte[i] XOR byte[i + length + 1] for i in 0..length-1",
            "text": decoded.decode("utf-8")}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--binary", type=Path, default=Path(r"E:\SPT 5.0.x\UnityPlayer.dll"))
    parser.add_argument("--iced", type=Path, default=Path(r"E:\SPT 5.0.x\BepInEx\core\Iced.dll"))
    parser.add_argument("--probe-result", type=Path, default=Path("out/installed-player-probe/20261208-001441-9cb72759/result.json"))
    parser.add_argument("--output", type=Path, default=Path("evidence/engine-startup.json"))
    parser.add_argument("--detail-directory", type=Path, default=Path("out/engine-startup/final"))
    args = parser.parse_args()
    validate_output(args.output, [args.binary, args.iced, args.probe_result, __file__])
    pe = StartupPE(args.binary)
    if hashlib.sha256(pe.data).hexdigest() != EXPECTED_PLAYER_SHA256:
        raise ValueError("This decoder is pinned to the reviewed installed UnityPlayer revision.")

    named_ranges = {
        "UnityMain": (0x18104F1B0, 0x18104F1D6),
        "mainBody": (0x18104CED0, 0x18104E1E2),
        "queryService": (0x18104E200, 0x18104E373),
        "emitServiceDiagnostic": (0x181046EB0, 0x18104700B),
        "translateServiceStatusToQuit": (0x18104C8E0, 0x18104C9AC),
        "encodedIntegerDecoder": (0x18104E5A0, 0x18104E630),
        "gameAssemblyLoadWrapper": (0x180E6ECA0, 0x180E6ED1E),
        "gameAssemblyPrevalidation": (0x18104A320, 0x18104A5C7),
    }
    # Several logical functions span adjacent .pdata entries. Supply exact
    # contiguous ranges from the reviewed control flow, not each fragment as
    # an independent function. Record this boundary explicitly in the report.
    ranges = [(begin, end, 0) for begin, end in named_ranges.values()]
    decoded, detail_path, decoder_helper = decode(pe, ranges, args.detail_directory, args.iced)
    instructions = {int(job["address"]): job["instructions"] for job in decoded}
    all_instructions = {row["address"]: row for job in decoded for row in job["instructions"]}

    expected_calls = {
        0x18104D677: 0x18104E200,
        0x18104D67F: 0x181046EB0,
        0x18104D687: 0x18104C8E0,
        0x18104D6DE: 0x18104A320,
    }
    for address, target in expected_calls.items():
        row = all_instructions[address]
        if row["flow"] != "Call" or row["nearTarget"] != target:
            raise ValueError(f"reviewed startup call changed at 0x{address:X}")

    selected_imports = {f"0x{address:X}": pe.imports[address] for address in
                        (0x181A8D010, 0x181A8D018, 0x181A8D028, 0x181A8D0A8,
                         0x181A8D760, 0x181A8D770)}
    literals = [xor_literal(pe, address, length) for address, length in
                ((0x181CDCA60, 9), (0x181CDC920, 60), (0x181CDC9A0, 45),
                 (0x181CDCA00, 45), (0x181CDD5F0, 16))]
    if literals[0]["text"] != "BEService" or literals[3]["text"] != "The required BattlEye service is not running.":
        raise ValueError("reviewed service literals changed")

    # The observed decoder processes argument indices [0,2,1] with load,
    # subtract and XOR operations, all in 32-bit registers.
    statuses = []
    for state, ecx in ((1, 0x41C61E13), (2, 0x41C61E16), (3, 0x41C61E15)):
        edx, r8d = 0x41C64E6D, 0xFFFFCFC7
        code = ((ecx - r8d) & 0xFFFFFFFF) ^ edx
        statuses.append({"state": state, "ecxHex": f"0x{ecx:X}", "edxHex": f"0x{edx:X}",
                         "r8dHex": f"0x{r8d:X}", "decodedExitCode": code,
                         "expression": "((ecx - r8d) modulo 2^32) XOR edx"})
    if [row["decodedExitCode"] for row in statuses] != [33, 34, 35]:
        raise ValueError("encoded status arithmetic changed")

    pwsh = shutil.which("pwsh")
    query = subprocess.run([pwsh, "-NoProfile", "-Command",
        "Get-Service -Name BEService -ErrorAction SilentlyContinue | Select-Object Name,@{n='Status';e={$_.Status.ToString()}} | ConvertTo-Json -Compress"],
        capture_output=True, text=True, timeout=10)
    service_observation = json.loads(query.stdout) if query.returncode == 0 and query.stdout.strip() else None
    service_path = args.detail_directory / "service-observation.json"
    validate_output(service_path, [args.binary, args.iced, args.probe_result, __file__])
    service_path.write_text(json.dumps({"command": "Get-Service -Name BEService (read-only)",
        "observation": service_observation, "exitCode": query.returncode,
        "timing": "Queried after the failed probe; not a retained state snapshot from that launch."}, indent=2) + "\n", encoding="utf-8")

    probe = json.loads(args.probe_result.read_text(encoding="utf-8-sig"))
    failed = next(case for case in probe["cases"] if case["name"] == "installed-player")
    control = next(case for case in probe["cases"] if case["name"] == "editor-player-control")
    if failed["exitCode"] != 35 or failed["log"]["bytes"] != 0:
        raise ValueError("probe result changed; reconsider the bounded diagnosis")
    header = Path(r"C:\Program Files (x86)\Windows Kits\10\Include\10.0.22621.0\um\winsvc.h")
    header_matches = []
    if header.exists():
        header_matches = [{"line": i + 1, "text": line} for i, line in enumerate(header.read_text(encoding="utf-8-sig").splitlines())
                          if "#define SERVICE_RUNNING" in line]

    report = {
        "schemaVersion": 1, "recordedClientDate": "2026-12-08", "timeZone": "America/New_York",
        "evidenceKind": "Ordinary offline PE/Iced inspection, arithmetic/string interpretation, historical isolated-probe output, and a later read-only service query; not REA Evidence.",
        "target": fingerprint(args.binary), "reader": fingerprint(Path(__file__)),
        "supportingReaders": [fingerprint(Path(__file__).with_name("inspect_runtime_startup.py")),
                              fingerprint(Path(__file__).with_name("inspect_registration.py")), fingerprint(args.iced)],
        "probeResult": fingerprint(args.probe_result),
        "runtimeObservation": {"installedPlayerExitCode": failed["exitCode"], "installedPlayerLogBytes": failed["log"]["bytes"],
                               "installedPlayerPipelineMarker": failed["pipelineMarker"],
                               "controlExitCode": control["exitCode"], "controlBehavioralMarker": control["behavioralSliceMarker"],
                               "stdoutMatchesControl": failed["stdout"]["sha256"] == control["stdout"]["sha256"],
                               "serviceObservation": service_observation, "serviceObservationRecord": fingerprint(service_path)},
        "staticObservation": {
            "serviceName": "BEService", "imports": selected_imports, "decodedLiterals": literals,
            "querySequence": "OpenSCManagerA(NULL,NULL,SC_MANAGER_CONNECT), OpenServiceA(...,BEService,SERVICE_QUERY_STATUS), QueryServiceStatusEx(...,SC_STATUS_PROCESS_INFO,...).",
            "serviceStateBranch": {"instructionAddress": "0x18104E338", "condition": "SERVICE_STATUS_PROCESS.dwCurrentState != 4", "writeAddress": "0x18104E33F", "write": "dword[serviceGateObject+0x10] = 3", "sdkHeader": fingerprint(header) if header.exists() else None, "sdkConstantDeclarations": header_matches},
            "modeExitCodes": statuses,
            "quitBehavior": "Mode 3 computes code 35. If helper 0x18125BC50 returns NULL, 0x18104C9A6 calls CRT exit with ECX=35. Otherwise it sets quit flags at object+0x174 and exit code at object+0x178.",
            "earlyMainCallOrder": [{"address": f"0x{a:X}", "target": f"0x{t:X}"} for a,t in expected_calls.items()],
            "earlyMainCondition": "The service gate runs when global qword[0x181FDF9C8] is nonzero. Static analysis does not observe its value during the failed process.",
            "mainWrapper": "UnityMain calls 0x18104CED0, saves EAX, then calls GetCurrentProcess/TerminateProcess with that saved code.",
            "gameAssemblyLoadChecks": {"loadWrapper": "0x180E6ECA0", "checkCallRvas": ["0xE6ECD0", "0xE6ECF0"], "scope": "Separate post-load checks inside the custom engine. They have not been established as the source of exit 35."},
        },
        "assessment": {"status": "strongly-supported-service-gate-diagnosis-without-runtime-trace",
            "conclusion": "The installed engine contains an early BattlEye service-status gate whose stopped-service branch computes the observed exit code 35. BEService was stopped at the later read-only query. This provides a concrete explanation consistent with the failed engine-only probe, before GameAssembly loading in the guarded main path.",
            "compatibilityConsequence": "The failed run does not establish whether the generated DLL/metadata pair can satisfy the engine's later scripting API and data contracts. Export mismatches must remain separate static evidence.",
            "causalityLimit": "No branch/instruction trace or in-process service-state capture was recorded for the failed launch; this inspection does not prove that this was the executed exit site or exclude another route producing 35."},
        "decodedScope": [{"name": name, "begin": f"0x{begin:X}", "endExclusive": f"0x{end:X}",
                          "bytes": end-begin, "instructionCount": len(instructions[begin])}
                         for name, (begin,end) in named_ranges.items()],
        "retainedDetails": {"instructions": fingerprint(detail_path), "decoderHelper": fingerprint(decoder_helper)},
        "executionBoundary": {"originalEngineExecutedByThisTool": False, "originalGameExecuted": False,
                              "serviceModified": False, "binaryModified": False,
                              "targetCodeExecutedByThisTool": False, "localServiceStateRead": True},
        "limitations": ["Selected .pdata fragments were combined using reviewed contiguous ranges; no whole-engine decompilation was performed.",
                        "Names assigned to unexported functions describe observed operations, not recovered symbols.",
                        "Service status was read after the probe, not atomically with its failure.",
                        "No loader, service, configuration, or staged binaries were changed; no new runtime probe was launched."]
    }
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(report, indent=2) + "\n", encoding="utf-8")
    print(json.dumps({"output": str(args.output), "status": report["assessment"]["status"],
                      "decodedExitCodes": [r["decodedExitCode"] for r in statuses],
                      "serviceObservation": service_observation}, indent=2))


if __name__ == "__main__":
    main()

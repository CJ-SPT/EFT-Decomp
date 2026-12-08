"""Rebind existing leaf recoveries when later recovery expands their source files.

The initial recovery/reversal fingerprints remain historical evidence. A source
revision is accepted only after every published native/member/body binding is
rechecked and the actual-source managed leaf verifier passes in both configs.
On verification failure the original proof bytes are restored.
"""
from __future__ import annotations

import hashlib
import json
from pathlib import Path
import re
import subprocess

ROOT = Path(__file__).resolve().parents[1]
PROOF = ROOT / "evidence/renderstack-leaf-accessors-recovery.json"
PROJECT = "tools/verify-renderstack-leaf-accessors/VerifyRenderStackLeaves.csproj"


def identity(path):
    data = path.read_bytes()
    return {"path": str(path), "bytes": len(data), "sha256": hashlib.sha256(data).hexdigest()}


def run(command, log):
    result = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=240)
    log.write_text(result.stdout + result.stderr, encoding="utf-8")
    if result.returncode:
        raise ValueError(f"verification failed: {log}")
    return result.stdout


def main():
    before = PROOF.read_bytes()
    proof = json.loads(before)
    source_root = (ROOT / "src/RenderStack").resolve()
    changes = []
    for row in proof["sourceFiles"]:
        path = (source_root / row["sourceFile"]).resolve()
        if not path.is_relative_to(source_root):
            raise ValueError("published source path escapes RenderStack")
        current = identity(path)
        if current["sha256"] != row["afterSha256"]:
            changes.append({"sourceFile": row["sourceFile"], "beforeSha256": row["afterSha256"],
                            "afterSha256": current["sha256"]})
    if not changes:
        print("RENDERSTACK_LEAF_SOURCE_REVISION_NONE")
        return
    previous_sha = hashlib.sha256(before).hexdigest()
    output = ROOT / "out/renderstack-leaf-accessors/source-revisions" / previous_sha
    output.mkdir(parents=True, exist_ok=True)
    archived = output / "recovery-before.json"
    if archived.exists() and archived.read_bytes() != before:
        raise ValueError("historical recovery snapshot differs")
    archived.write_bytes(before)
    native_inputs = [identity(Path(row["path"])) for row in
                     proof["sourceInputs"] + [proof["binary"], proof["metadata"], proof["registration"]]]
    managed_inputs = [identity(ROOT / relative) for relative in
                      [PROJECT, "tools/verify-renderstack-leaf-accessors/Program.cs",
                       "tools/verify-renderstack-leaf-accessors/Prepare.py", "Directory.Build.props"]]
    tool_input = identity(Path(__file__))
    native_log = output / "native-source-rebind.log"
    native = run(["python", "tools/inspect_renderstack_leaf_accessors.py", "--verify", str(PROOF)], native_log)
    expected = f"PUBLISHED_LEAF_NATIVE_SOURCE_BINDINGS_OK methods={len(proof['methods'])}"
    if expected not in native:
        raise ValueError("complete native/source rebind marker missing")
    changed = {row["sourceFile"]: row for row in changes}
    for row in proof["sourceFiles"]:
        if row["sourceFile"] in changed:
            # The old exact reversal applies to the original promotion snapshot.
            # Do not extend that claim to newly recovered methods in this file.
            row.setdefault("originalRecoveryAfterSha256", row["afterSha256"])
            row["afterSha256"] = changed[row["sourceFile"]]["afterSha256"]
            row["reversalScope"] = "Exact reversal describes the original promotion snapshot before formatting and later source recovery."
            row["currentSourceIncludesLaterRecoveries"] = True
    revision = {"previousProofSha256": previous_sha, "previousProofSnapshot": identity(archived),
                "sourceFiles": changes, "nativeSourceRebind": identity(native_log),
                "nativeBindingsRechecked": len(proof["methods"]), "tool": identity(Path(__file__)),
                "previousManagedVerification": proof["managedVerification"],
                "nativeVerificationInputs": native_inputs, "managedVerificationInputs": managed_inputs,
                "scope": "Later source additions retain every original reviewed leaf statement, field layout and native/member association."}
    proof.setdefault("sourceRevisions", []).append(revision)
    try:
        PROOF.write_text(json.dumps(proof, indent=2) + "\n", encoding="utf-8")
        runs = []
        for configuration in ["Release", "Debug"]:
            log = output / (configuration + ".log")
            text = run(["dotnet", "run", "--project", PROJECT, "--configuration", configuration, "--verbosity", "quiet"], log)
            match = re.search(r"LEAF_ACCESSORS_OK methods=(\d+) cases=(\d+) checks=(\d+)", text)
            if not match or int(match[1]) != len(proof["methods"]):
                raise ValueError("complete actual-source leaf verification marker missing")
            runs.append({"configuration": configuration, "methods": int(match[1]), "cases": int(match[2]),
                         "checks": int(match[3]), "status": "passed", "log": identity(log)})
        revision["managedVerification"] = runs
        proof.setdefault("originalSourceInputs", proof["sourceInputs"])
        proof["sourceInputs"] = native_inputs[:len(proof["sourceInputs"])]
        proof["managedVerification"] = {**proof["managedVerification"], "runs": runs,
                                        "log": runs[0]["log"], "sourceInputs": managed_inputs,
                                        "configurations": {row["configuration"]: row for row in runs},
                                        "currentSourceRevisionTool": tool_input}
        # Reject edits racing the rebind/verifier instead of blessing their hash.
        for row in proof["sourceFiles"]:
            if identity(source_root / row["sourceFile"])["sha256"] != row["afterSha256"]:
                raise ValueError("source changed during revision verification")
        for row in native_inputs + managed_inputs + [tool_input]:
            if identity(Path(row["path"]))["sha256"] != row["sha256"]:
                raise ValueError("verification input changed during revision verification")
        PROOF.write_text(json.dumps(proof, indent=2) + "\n", encoding="utf-8")
    except BaseException:
        PROOF.write_bytes(before)
        raise
    print(json.dumps({"status": "passed", "reboundMethods": len(proof["methods"]),
                      "expandedSourceFiles": len(changes), "configurations": [r["configuration"] for r in runs]}))


if __name__ == "__main__":
    main()

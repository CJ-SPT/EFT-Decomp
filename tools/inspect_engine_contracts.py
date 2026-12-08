"""Compare retained REA exports and a bounded isolated engine experiment."""
import argparse
import hashlib
import json
from pathlib import Path

from inspect_registration import validate_output


def identity(path):
    path = path.resolve()
    data = path.read_bytes()
    return {"path": str(path), "bytes": len(data), "sha256": hashlib.sha256(data).hexdigest()}


def exports(path):
    bundle = json.loads(path.read_text(encoding="utf-8-sig"))
    matches = [r for r in bundle["records"] if "exports" in r.get("normalized_result", {})]
    if len(matches) != 1:
        raise ValueError(f"Expected one export evidence record in {path}")
    record = matches[0]
    result = record["normalized_result"]
    if identity(Path(result["artifact"]["path"]))["sha256"] != result["artifact"]["sha256"]:
        raise ValueError(f"Export evidence target changed: {path}")
    if result["coverage"]["status"] != "complete":
        raise ValueError(f"Incomplete export inventory: {path}")
    return record["evidence_id"], result


def audit_experiment(path):
    experiment = json.loads(path.read_text(encoding="utf-8-sig"))
    for case in experiment["cases"]:
        if not case["processTerminated"]:
            raise ValueError("Experiment retains an unresolved owned process")
        for item in case["inputs"] + [case.get("log"), case.get("stdout"), case.get("stderr")]:
            if item and identity(Path(item["path"]))["sha256"] != item["sha256"]:
                raise ValueError(f"Experiment artifact changed: {item['path']}")
    return experiment


def inspect(project, experiment_path):
    bundles = {name: project/"evidence"/file for name, file in {
        "gameAssembly": "rea-native-exports.json", "probeAssembly": "rea-probe-exports.json",
        "gamePlayer": "rea-game-player-exports.json", "editorPlayer": "rea-editor-player-exports.json"}.items()}
    records = {name: exports(path) for name, path in bundles.items()}
    original = records["gameAssembly"][1]
    probe = records["probeAssembly"][1]
    old = {e["name"] for e in original["exports"] if e["name"]}
    new = {e["name"] for e in probe["exports"] if e["name"]}
    player_path = Path(records["gamePlayer"][1]["artifact"]["path"])
    player = player_path.read_bytes()
    string_matches = []
    for name in sorted(old):
        needle = name.encode("ascii") + b"\0"
        offset = player.find(needle)
        if offset >= 0:
            string_matches.append({"name": name, "firstFileOffset": offset})
    experiment = audit_experiment(experiment_path)
    startup_path = project / "evidence/engine-startup.json"
    startup = json.loads(startup_path.read_text(encoding="utf-8-sig"))
    return {"schemaVersion": 1,
        "evidenceKind": "Derived comparison of retained REA exports plus ordinary shell byte search and isolated probe execution.",
        "reader": identity(Path(__file__)),
        "sources": [{"role": key, **identity(path), "evidenceId": records[key][0]} for key, path in bundles.items()],
        "targets": {name: record[1]["artifact"] for name, record in records.items()},
        "exportComparison": {"gameCount": len(old), "probeCount": len(new), "commonNames": sorted(old & new),
            "missingOriginalExportNames": sorted(old-new), "newProbeExportNames": sorted(new-old),
            "gameLiteralIl2cppApiNames": sorted(n for n in old if n.startswith("il2cpp_")),
            "gameExportNamesFoundAsTerminatedAsciiInInstalledPlayer": string_matches,
            "stringSearchBoundary": "Whole installed UnityPlayer.dll; exact NUL-terminated ASCII substrings only.",
            "interpretation": "The unadapted generated DLL does not reproduce the original named-export surface. Name occurrences alone do not prove an executed lookup, signature or mapping."},
        "playerEntryExports": {name: record[1]["exports"] for name, record in records.items() if name.endswith("Player")},
        "engineExperiment": {"source": identity(experiment_path), "result": experiment},
        "startupDiagnosis": {"source": identity(startup_path), "assessment": startup["assessment"]},
        "assessment": {"unadaptedProbeWithInstalledPlayerPassed": all(c["status"] == "passed" for c in experiment["cases"]) and len(experiment["cases"]) == 2,
            "scriptingInitializationReached": "unproven; an early service gate is strongly supported",
            "failureCause": startup["assessment"]["conclusion"],
            "causalityLimit": startup["assessment"]["causalityLimit"],
            "requiredNextWork": ["Resolve the installed player's export/API mapping with calling signatures and relevant runtime layouts.",
                "Account for the pre-scripting startup gate in the intended staged SPT environment; this early exit cannot assess the generated DLL/metadata pair.",
                "Account for the installed loader's build-specific interception and metadata/native transformations.",
                "Retarget and regenerate SPT/BepInEx consumers against a coherent candidate build, then verify staged startup."]},
        "limitations": ["No original game assets or game executable were run. Only a reconstructed probe was executed in new out/ directories.",
            "No version.dll/SPT/BepInEx loader was included in the engine-only experiment.",
            "A passing control and failed cross-engine probe do not rule out an adapted rebuilt client.",
            "Export-name comparison and raw string occurrences do not establish callable ABI equivalence."]}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--experiment", type=Path, required=True)
    parser.add_argument("--output", type=Path, default=Path(__file__).resolve().parents[1]/"evidence/engine-compatibility.json")
    args = parser.parse_args()
    project = Path(__file__).resolve().parents[1]
    validate_output(args.output, [args.experiment, Path(__file__)])
    result = inspect(project, args.experiment)
    args.output.parent.mkdir(parents=True, exist_ok=True)
    args.output.write_text(json.dumps(result, indent=2)+"\n", encoding="utf-8")
    print(json.dumps({"output": str(args.output), "gameExports": result["exportComparison"]["gameCount"],
        "probeExports": result["exportComparison"]["probeCount"], "commonExports": len(result["exportComparison"]["commonNames"]),
        "installedPlayerPassed": result["assessment"]["unadaptedProbeWithInstalledPlayerPassed"]}))


if __name__ == "__main__":
    main()

"""Consolidate generated declarations into the single original-assembly src tree.

All directory move targets are resolved and workspace-bounded before mutation.
Reviewed source is never overwritten. Duplicate declaration baselines go to out.
"""
import argparse
from datetime import datetime
import json
from pathlib import Path
import shutil
import uuid

import generate_reference_sources as generator


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--reviewed", action="append", required=True)
    parser.add_argument("--apply", action="store_true")
    args = parser.parse_args()
    project = Path(__file__).resolve().parent.parent
    legacy = project / "reference"
    source = project / "src"
    manifest = json.loads((legacy / "manifest.json").read_text())
    generator.read_ledger(legacy)  # Verify every generated input before any move.
    reviewed = set(args.reviewed)
    run = datetime.now().strftime("%Y%m%d-%H%M%S") + "-" + uuid.uuid4().hex[:8]
    archive = generator.inside(project / "out/source-baseline-archive" / run, project / "out")
    plans = []
    for record in manifest["projects"]:
        name = record["assembly"]
        original = generator.inside(legacy / name, legacy)
        is_reviewed = name in reviewed
        target = generator.inside((archive if is_reviewed else source) / name,
                                  project / "out" if is_reviewed else source)
        if not original.is_dir() or target.exists():
            raise ValueError(f"move source missing or destination already exists: {original} -> {target}")
        if not original.resolve().is_relative_to(project) or not target.resolve().is_relative_to(project):
            raise ValueError("directory move escapes workspace")
        plans.append((record, original, target, is_reviewed))
    print(json.dumps({"generatedMoves": sum(not r[3] for r in plans),
        "reviewedBaselineArchives": sum(r[3] for r in plans), "archive": str(archive),
        "source": str(source), "apply": args.apply}, indent=2), flush=True)
    if not args.apply:
        return
    archive.mkdir(parents=True)
    source.mkdir(exist_ok=True)
    ledger = {"generator": generator.GENERATOR, "files": {}}
    for record, original, target, is_reviewed in plans:
        # Recheck both resolved absolute paths immediately before this move.
        generator.inside(original, legacy)
        generator.inside(target, project / "out" if is_reviewed else source)
        if target.exists():
            raise ValueError(f"destination appeared during migration: {target}")
        shutil.move(str(original), str(target))
        if is_reviewed:
            continue
        old_project = target / (record["assembly"] + ".Reference.csproj")
        new_project = target / (record["assembly"] + ".csproj")
        if not old_project.is_file() or new_project.exists():
            raise ValueError("unexpected generated project layout")
        old_project.rename(new_project)
        new_project.write_text(new_project.read_text().replace("DECLARATION REFERENCE ONLY", "UNRECOVERED SOURCE"), encoding="utf-8")
        old_status = target / ".declaration-reference.json"
        old_status.unlink()
        record.update({"generator": generator.GENERATOR, "role": "declaration", "status": "unrecovered-source",
            "projectPath": f"src/{record['assembly']}/{record['assembly']}.csproj"})
        record["originalCounts"] = {k: record["counts"][k] for k in ("types", "methods", "fields")}
        generator.write_json(target / ".source-status.json", record)
        for path in target.rglob("*"):
            if not path.is_file():
                continue
            if path.suffix in (".cs", ".il"):
                content = path.read_text(encoding="utf-8-sig")
                if content.startswith(generator.LEGACY_HEADER):
                    path.write_text(generator.HEADER + content[len(generator.LEGACY_HEADER):], encoding="utf-8")
            if path.suffix == ".csproj":
                xml = path.read_text().replace(".declaration-reference.json", ".source-status.json")
                path.write_text(xml, encoding="utf-8")
            ledger["files"][path.relative_to(source).as_posix()] = generator.sha(path)
    for filename in ("manifest.json", ".generation-ledger.json"):
        item = legacy / filename
        if item.is_file():
            destination = generator.inside(archive / filename, project / "out")
            item.rename(destination)
    if not any(legacy.iterdir()):
        legacy.rmdir()  # Empty directory only; no recursive deletion.
    pending = sorted(name for name in reviewed if not (source / name / ".source-status.json").is_file())
    result = generator.assemble_manifest(project, project / "evidence/assembly-graph.json", ledger,
        run_root=archive, pending=pending)
    generator.write_json(archive / "migration-result.json", {"sourceProjects": result["publishedProjectCount"],
        "reviewed": result["reviewedProjectCount"], "declaration": result["declarationProjectCount"],
        "pendingReviewedAssemblies": pending})
    print(json.dumps({"sourceProjects": result["publishedProjectCount"], "reviewed": result["reviewedProjectCount"],
        "declaration": result["declarationProjectCount"], "pendingReviewedAssemblies": pending}, indent=2), flush=True)


if __name__ == "__main__":
    main()

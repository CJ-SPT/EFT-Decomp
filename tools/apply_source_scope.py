"""Archive external generated projects, retaining game source and DLL metadata."""
import argparse
from datetime import datetime
import json
from pathlib import Path
import shutil
import uuid
import xml.etree.ElementTree as ET

import generate_reference_sources as generator


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--apply", action="store_true")
    args = parser.parse_args()
    project = Path(__file__).resolve().parent.parent
    root = project / "src"
    graph_path = project / "evidence/assembly-graph.json"
    graph = json.loads(graph_path.read_text())
    scope, source_names, dll_names = generator.source_scope(project, graph)
    ledger = generator.read_ledger(root)
    # Verify every fallback dependency exists before archiving any source tree.
    references = generator.dll_records(project, graph, dll_names)
    run = datetime.now().strftime("%Y%m%d-%H%M%S") + "-" + uuid.uuid4().hex[:8]
    archive = generator.inside(project / "out/external-source-archive" / run, project / "out")
    plans = []
    for name in sorted(dll_names):
        original = generator.inside(root / name, root)
        if not original.is_dir():
            continue
        status = json.loads((original / ".source-status.json").read_text())
        if status.get("role") != "declaration" or status.get("reviewedMembers") or status.get("protectedFiles"):
            raise ValueError(f"external source has reviewed/protected content; refusing move: {name}")
        target = generator.inside(archive / name, project / "out")
        if target.exists() or not original.resolve().is_relative_to(project) or not target.resolve().is_relative_to(project):
            raise ValueError("directory move target is occupied or escapes the workspace")
        plans.append((name, original, target))
    print(json.dumps({"sourceAssemblies": len(source_names), "dllReferences": len(references),
        "externalDirectoriesToArchive": len(plans), "archive": str(archive), "apply": args.apply}, indent=2), flush=True)
    if not args.apply:
        return
    archive.mkdir(parents=True)
    if (root / "manifest.json").is_file():
        shutil.copyfile(root / "manifest.json", archive / "previous-manifest.json")
    shutil.copyfile(root / ".generation-ledger.json", archive / "previous-generation-ledger.json")
    for name, original, target in plans:
        generator.inside(original, root)
        generator.inside(target, project / "out")
        if target.exists():
            raise ValueError("archive destination appeared during migration")
        shutil.move(str(original), str(target))
        ledger["files"] = {p: h for p, h in ledger["files"].items() if not p.startswith(name + "/")}
    # Only generator-owned project metadata is normalized. Reviewed projects,
    # mixed protected C# files and reviewed member records are untouched.
    for name in sorted(source_names):
        status_path = root / name / ".source-status.json"
        if not status_path.is_file():
            raise ValueError(f"configured game source project is missing: {name}")
        status = json.loads(status_path.read_text())
        if status["role"] == "reviewed":
            continue
        relative = f"{name}/{name}.csproj"
        path = root / relative
        if relative not in ledger["files"] or generator.sha(path) != ledger["files"][relative]:
            raise ValueError(f"project metadata is not unchanged generator-owned input: {relative}")
        tree = ET.fromstring(path.read_text().split("?>", 1)[-1])
        description = tree.find("PropertyGroup/Description")
        if description is None:
            description = ET.SubElement(tree.find("PropertyGroup"), "Description")
        description.text = "Managed game source; unresolved bodies are explicitly marked. Excluded from default build until reviewed."
        ET.indent(tree, space="  ")
        path.write_text("<!-- GAME SOURCE: unresolved bodies are marked; default build includes reviewed projects. -->\n"
            + ET.tostring(tree, encoding="unicode") + "\n", encoding="utf-8")
        ledger["files"][relative] = generator.sha(path)
    result = generator.assemble_manifest(project, graph_path, ledger, run_root=archive)
    generator.write_json(archive / "migration-result.json", {"sourceProjects": result["publishedProjectCount"],
        "dllReferences": result["dllReferenceCount"], "archivedExternalDirectories": len(plans),
        "sourceScope": generator.identity(project / "config/source-scope.json")})
    print(json.dumps({"sourceProjects": result["publishedProjectCount"], "dllReferences": result["dllReferenceCount"],
        "reviewed": result["reviewedProjectCount"], "mixed": result["mixedProjectCount"],
        "missing": result["missingAssemblies"], "archive": str(archive)}, indent=2), flush=True)


if __name__ == "__main__":
    main()

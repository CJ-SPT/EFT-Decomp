"""Publish navigable declaration references after replacing dummy IL bodies."""
from __future__ import annotations
import argparse
from concurrent.futures import ThreadPoolExecutor, as_completed
from datetime import datetime, timezone
import hashlib
import json
import os
from pathlib import Path
import re
import shutil
import subprocess
import sys
import uuid
import xml.etree.ElementTree as ET

GENERATOR = "GameAssembly.SourceDeclarations"
LEGACY_HEADER = ("// DECLARATION REFERENCE ONLY. Generated from IL2CPP DummyDll metadata.\n"
          "// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.\n"
          "// Original Token/Address/FieldOffset attributes are retained for navigation.\n\n")
HEADER = ("// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.\n"
          "// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.\n"
          "// Original Token/Address/FieldOffset attributes are retained for navigation.\n\n")
SETTINGS = ["AnonymousMethods=false", "AnonymousTypes=false", "AutomaticProperties=false",
            "GetterOnlyAutomaticProperties=false", "LocalFunctions=false",
            "RecordClasses=false", "RecordStructs=false", "UsePrimaryConstructorSyntax=false",
            "UsePrimaryConstructorSyntaxForNonRecordTypes=false",
            "AutomaticEvents=false", "AsyncAwait=false", "YieldReturn=false"]
SDK_REFERENCE_NAMES = {"mscorlib", "netstandard", "System", "System.Core", "System.Xml",
    "System.Xml.Linq", "System.Data", "System.Drawing", "System.Numerics",
    "System.Runtime.Serialization", "System.Configuration", "System.Globalization"}
MARKER = re.compile(r"UNRECOVERED IL2CPP BODY dummyToken=(0x[0-9a-fA-F]+)")
TOKEN = re.compile(r'\[\s*(?:Il2CppDummyDll\.)?Token(?:Attribute)?\s*\(\s*Token\s*=\s*"(0x[0-9a-fA-F]+)"')
CSHARPIER_VERSION = "1.4.2"
FORMAT_EXTENSIONS = {".cs", ".csx", ".csproj", ".props", ".targets", ".xml", ".config", ".slnx", ".xaml", ".axaml"}
CONTEXT_ONLY_COMPILER_VIEWS = {"Assembly-CSharp": {"_ExplicitMembers/06019644.cs"}}


def sha(path):
    with path.open("rb") as source:
        return hashlib.file_digest(source, "sha256").hexdigest()


def identity(path):
    return {"path": str(path.resolve()), "size": path.stat().st_size, "sha256": sha(path)}


def inside(path, root):
    resolved = path.resolve()
    root = root.absolute()
    if resolved == root or not resolved.is_relative_to(root):
        raise ValueError(f"generated path escapes permitted directory: {path}")
    return resolved


def token(value):
    return f"0x{int(value, 16):08X}"


def write_json(path, value):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(value, indent=2) + "\n", encoding="utf-8")


def run(args, cwd, log, stdout=None):
    log.parent.mkdir(parents=True, exist_ok=True)
    with log.open("ab") as errors:
        if stdout is None:
            result = subprocess.run(args, cwd=cwd, stdout=errors, stderr=errors, timeout=900)
        else:
            stdout.parent.mkdir(parents=True, exist_ok=True)
            with stdout.open("wb") as output:
                result = subprocess.run(args, cwd=cwd, stdout=output, stderr=errors, timeout=900)
    if result.returncode:
        raise RuntimeError(f"command exited {result.returncode}; see {log}")


def index_file(path, directory, markers, tokens):
    content = path.read_text(encoding="utf-8-sig")
    relative = path.relative_to(directory).as_posix()
    for found in MARKER.findall(content):
        markers.setdefault(token(found), []).append(relative)
    tokens.update(token(found) for found in TOKEN.findall(content))


def source_index(directory):
    markers, tokens = {}, set()
    for path in sorted(directory.rglob("*.cs")):
        index_file(path, directory, markers, tokens)
    return markers, tokens


def format_staged_sources(stage, project, run_root, assembly):
    """Format only an owned out stage, before publishing or taking file hashes.

    A supplied ignore file bypasses the repository's out/ ignore. The identified
    context-only compiler fragment is a None item and stays intact. Valid
    compiler views are formatted too, matching the repository check scope.
    No analyzer/style-fix operation or validation-skipping option is invoked.
    """
    stage = inside(stage, project / "out")
    run_root = inside(run_root, project / "out")
    config = project / ".editorconfig"
    manifest = project / "dotnet-tools.json"
    pin = json.loads(manifest.read_text())["tools"].get("csharpier", {})
    if pin.get("version") != CSHARPIER_VERSION or pin.get("commands") != ["csharpier"] or pin.get("rollForward") is not False:
        raise ValueError(f"source generation requires pinned local CSharpier {CSHARPIER_VERSION}")
    if not config.is_file():
        raise ValueError("source generation requires the root .editorconfig")
    version = subprocess.check_output(["dotnet", "csharpier", "--version"], cwd=project, text=True, timeout=30).strip()
    if version != CSHARPIER_VERSION:
        raise ValueError(f"resolved CSharpier {version!r} differs from pinned {CSHARPIER_VERSION}")
    entries = sorted(stage.rglob("*"))
    for entry in entries:
        inside(entry, stage)  # Reject file or directory links that escape staging.
    files = [p for p in entries if p.is_file() and p.suffix.lower() in FORMAT_EXTENSIONS]
    excluded = [p for p in files if p.relative_to(stage).as_posix() in CONTEXT_ONLY_COMPILER_VIEWS.get(assembly, set())]
    selected = [p for p in files if p not in excluded]
    before_index = source_index(stage)
    paths = {p.relative_to(stage).as_posix() for p in entries if p.is_file()}
    def digest():
        rows = [(p.relative_to(stage).as_posix(), sha(p)) for p in selected]
        return hashlib.sha256(json.dumps(rows, separators=(",", ":")).encode()).hexdigest()
    before = digest()
    before_excluded = {p: sha(p) for p in excluded}
    ignore = inside(run_root / "formatter-inputs" / (assembly + ".ignore"), project / "out")
    ignore.parent.mkdir(parents=True, exist_ok=True)
    content = "".join("**/" + p.relative_to(stage).as_posix() + "\n" for p in excluded)
    ignore.write_text(content, encoding="utf-8", newline="\n")
    log = inside(run_root / "logs" / (assembly + ".csharpier.log"), project / "out")
    options = [str(stage), "--config-path", str(config.resolve()), "--ignore-path", str(ignore.resolve()), "--include-generated"]
    run(["dotnet", "csharpier", "format", *options, "--no-cache"], project, log)
    run(["dotnet", "csharpier", "check", *options], project, log)
    if before_index != source_index(stage):
        raise ValueError(f"{assembly}: formatter changed original token/body-marker inventory")
    if paths != {p.relative_to(stage).as_posix() for p in stage.rglob("*") if p.is_file()}:
        raise ValueError(f"{assembly}: formatter added or removed staged files")
    if any(sha(p) != expected for p, expected in before_excluded.items()):
        raise ValueError(f"{assembly}: formatter changed an auxiliary compiler fragment")
    return {"tool": "CSharpier", "version": version, "configuration": identity(config), "toolManifest": identity(manifest),
        "phase": "owned out staging before publication and ownership hashes", "log": str(log),
        "formattedCsharpFiles": sum(p.suffix.lower() in {".cs", ".csx"} for p in selected),
        "formattedXmlFiles": sum(p.suffix.lower() not in {".cs", ".csx"} for p in selected),
        "excludedAuxiliaryCompilerViews": [p.relative_to(stage).as_posix() for p in excluded],
        "exclusionReason": "Identified context-only compiler member view is excluded from Compile and is not a complete C# unit.",
        "validation": "CSharpier default syntax-tree validation plus check mode and unchanged token/body-marker inventory; no style-fix renaming",
        "beforeTreeSha256": before, "afterTreeSha256": digest()}


def safe_type_path(name):
    parts = name.replace("/", ".").replace("+", ".").split(".")
    return Path(*[re.sub(r"[^A-Za-z0-9_\x60-]", "_", p) or "_" for p in parts]).with_suffix(".cs")


def project_xml(name, graph_assembly, dummy_root, destination):
    root = ET.Element("Project", Sdk="Microsoft.NET.Sdk")
    group = ET.SubElement(root, "PropertyGroup")
    properties = {
        "TargetFramework": "netstandard2.1", "AssemblyName": name, "RootNamespace": "",
        "GenerateAssemblyInfo": "false", "GenerateTargetFrameworkAttribute": "false",
        "EnableDefaultCompileItems": "false", "LangVersion": "11", "AllowUnsafeBlocks": "true",
        "EnableDefaultNoneItems": "false",
        "ImplicitUsings": "disable", "Nullable": "disable", "IsPackable": "false",
        "Description": "Managed game source; unresolved bodies are explicitly marked. Excluded from default build until reviewed.",
    }
    for key, value in properties.items():
        ET.SubElement(group, key).text = value
    items = ET.SubElement(root, "ItemGroup")
    ET.SubElement(items, "Compile", Include="**/*.cs", Exclude="bin/**;obj/**;_ExplicitMembers/**")
    ET.SubElement(items, "None", Include="**/*.il;_ExplicitMembers/**/*.cs;.source-status.json;.unrecovered-methods.json;.type-reference-map.json")
    refs = ET.SubElement(root, "ItemGroup")
    names = {r["name"] for r in graph_assembly["references"]} - SDK_REFERENCE_NAMES
    names.add("Il2CppDummyDll")
    for dependency in sorted(names):
        binary = dummy_root / (dependency + ".dll" if dependency != "__Generated" else dependency)
        if not binary.is_file():
            raise ValueError(f"declared dependency has no reference artifact: {binary}")
        item = ET.SubElement(refs, "Reference", Include=dependency)
        ET.SubElement(item, "HintPath").text = Path(os.path.relpath(binary, destination)).as_posix()
        ET.SubElement(item, "Private").text = "false"
    ET.indent(root, space="  ")
    return '<!-- GAME SOURCE: unresolved bodies are marked; default build includes reviewed projects. -->\n' + ET.tostring(root, encoding="unicode") + "\n"


def compiler_data_type(row):
    return row["name"].startswith("<") or "<PrivateImplementationDetails>" in row["fullName"] or "e__FixedBuffer" in row["name"]


def compiler_member(method, types):
    row = types.get(method["declaringType"])
    return (row is not None and compiler_data_type(row)) or "::<" in method["method"] or method["declaringType"].startswith(
        ("Microsoft.CodeAnalysis.", "System.Runtime.CompilerServices."))


def export_one(record, assembly_graph, project, dummy_root, run_root, tool_dll, resume_root=None):
    name = record["name"]
    stage = inside(run_root / "exports" / name, project / "out")
    old_stage = resume_root / "exports" / name if resume_root else None
    if old_stage and old_stage.is_dir():
        # Old forced member files were requested using pre-write tokens. Start
        # from the whole-project export and explicit type exports only.
        shutil.copytree(old_stage, stage, ignore=shutil.ignore_patterns("_ExplicitMembers"))
    else:
        stage.mkdir(parents=True)
    log = run_root / "logs" / (name + ".ilspy.log")
    base = ["dotnet", "ilspycmd", "--disable-updatecheck", "-lv", "CSharp11_0", "-r", str(dummy_root)]
    for setting in SETTINGS:
        base += ["-ds", setting]
    if not old_stage or not old_stage.is_dir():
        run(base + ["-p", "--nested-directories", "-o", str(stage), record["rewritten"]["path"]], project, log)
    for path in stage.rglob("*.cs"):
        if not path.read_text(encoding="utf-8-sig").strip():
            path.unlink()  # Empty generated staging files only; never published sources.
    markers, tokens = source_index(stage)
    expected_types = [t for t in record["types"] if t["name"] != "<Module>"]
    forced_types, il_types, type_requests = [], [], []
    for row in expected_types:
        if token(row["originalToken"]) in tokens:
            continue
        if compiler_data_type(row):
            output = stage / "_MetadataOnlyIL" / safe_type_path(row["fullName"]).with_suffix(".il")
            il_types.append({"name": row["fullName"], "output": str(output),
                "originalToken": row["originalToken"], "reason": "Compiler/data-only type hidden by C# decompiler"})
        else:
            output = stage / "_ExplicitTypes" / safe_type_path(row["fullName"])
            type_requests.append({"name": row["ilspyTypeName"], "output": str(output)})
            forced_types.append(row["fullName"])
    rewritten = [m for m in record["methods"] if m["status"] == "unrecovered-explicit-throw"]
    type_by_name = {t["fullName"]: t for t in record["types"]}
    forced_members = []
    member_requests = []
    for method in rewritten:
        key = token(method["originalDummyToken"])
        if key in markers:
            continue
        if method["declaringType"] in forced_types:
            continue
        if not compiler_member(method, type_by_name):
            raise ValueError(f"{name}: ordinary API body is missing from its primary C# declaration; refusing auxiliary fallback: {method['method']}")
        output = stage / "_ExplicitMembers" / (key[2:] + ".cs")
        member_requests.append({"originalDummyToken": key, "output": str(output)})
        forced_members.append(key)
    if type_requests or member_requests or il_types:
        request = run_root / "batch-requests" / (name + ".json")
        write_json(request, {"inputAssembly": record["rewritten"]["path"], "referenceDirectory": str(dummy_root),
            "outputDirectory": str(stage), "types": type_requests, "members": member_requests,
            "ilTypes": [{"name": r["name"], "output": r["output"]} for r in il_types]})
        run(["dotnet", str(tool_dll), "--batch-export-request", str(request)], project, log)
    markers, tokens = source_index(stage)
    expected_markers = {token(m["originalDummyToken"]) for m in rewritten}
    missing = sorted(expected_markers - markers.keys())
    extra = sorted(markers.keys() - expected_markers)
    il_only = []
    for row in il_types:
        output = Path(row["output"])
        content = output.read_text(encoding="utf-8-sig") if output.is_file() else ""
        if ".class" not in content:
            raise ValueError(f"{name}: IL sidecar lacks a type declaration: {row['name']}")
        output.write_text(HEADER + f"// ORIGINAL TYPE {row['name']} token={row['originalToken']}\n\n" + content, encoding="utf-8")
        if token(row["originalToken"]) not in tokens:
            il_only.append(row)
    represented_il = {r["name"] for r in il_only}
    missing_types = [t["fullName"] for t in expected_types if token(t["originalToken"]) not in tokens and t["fullName"] not in represented_il]
    if missing or extra or missing_types:
        raise ValueError(f"{name}: incomplete export: methods missing={missing[:8]} extra={extra[:8]} types={missing_types[:8]}")
    for path in stage.rglob("*.cs"):
        content = path.read_text(encoding="utf-8-sig")
        if content.startswith(LEGACY_HEADER):
            content = content[len(LEGACY_HEADER):]
        extra = ""
        if path.parent.name == "_ExplicitMembers":
            key = token("0x" + path.stem)
            method = next(m for m in rewritten if token(m["originalDummyToken"]) == key)
            extra = ("// AUXILIARY COMPILER MEMBER VIEW. Excluded from Compile; not a standalone original type.\n"
                f"// Original assembly: {name}\n// Declaring type: {method['declaringType']}\n"
                f"// Original signature: {method['method']}\n"
                f"// Dummy token: {method['originalDummyToken']}; original token: {method['originalToken']}; native RVA: {method.get('originalRva')}\n"
                "// Source map: .unrecovered-methods.json\n\n")
        path.write_text(content if content.startswith(HEADER) else HEADER + extra + content, encoding="utf-8")
    raw_projects = [p for p in stage.glob("*.csproj") if not p.name.endswith(".Reference.csproj")]
    if len(raw_projects) != 1:
        raise ValueError(f"{name}: expected exactly one raw ILSpy project")
    retained_raw = run_root / "raw-projects" / name / raw_projects[0].name
    retained_raw.parent.mkdir(parents=True, exist_ok=True)
    shutil.copyfile(raw_projects[0], retained_raw)
    final = project / "src" / name
    normalized_name = name + ".csproj"
    (stage / normalized_name).write_text(project_xml(name, assembly_graph, dummy_root, final), encoding="utf-8")
    formatting = format_staged_sources(stage, project, run_root, name)
    markers, tokens = source_index(stage)
    def primary_path(paths):
        return min(paths, key=lambda p: (p.startswith("_ExplicitMembers/"), p.startswith("_ExplicitTypes/"), p)) if paths else None
    method_map = [{"dummyToken": m["originalDummyToken"], "originalToken": m["originalToken"],
        "nativeRva": m.get("originalRva"), "status": m["status"], "declaringType": m["declaringType"],
        "sourceFiles": markers.get(token(m["originalDummyToken"]), []),
        "primarySourcePath": primary_path(markers.get(token(m["originalDummyToken"]), [])),
        "auxiliarySourcePaths": [p for p in markers.get(token(m["originalDummyToken"]), []) if p.startswith("_ExplicitMembers/")]}
        for m in record["methods"]]
    write_json(stage / ".unrecovered-methods.json", {"generator": GENERATOR, "assembly": name, "methods": method_map})
    type_paths = {}
    for path in sorted(stage.rglob("*.cs")):
        for value in TOKEN.findall(path.read_text(encoding="utf-8-sig")):
            if int(value, 16) >> 24 == 2:
                type_paths.setdefault(token(value), []).append(path.relative_to(stage).as_posix())
    write_json(stage / ".type-reference-map.json", {"generator": GENERATOR, "assembly": name,
        "types": [{"name": t["fullName"], "originalToken": t["originalToken"],
            "representation": "compiler-data IL sidecar" if t["fullName"] in represented_il else "C# declaration",
            "primarySourcePath": primary_path(type_paths.get(token(t["originalToken"]), [])) if t["fullName"] not in represented_il
                else next(Path(r["output"]).relative_to(stage).as_posix() for r in il_only if r["name"] == t["fullName"]),
            "auxiliarySourcePaths": [p for p in type_paths.get(token(t["originalToken"]), []) if p.startswith("_ExplicitMembers/")],
            "ilFile": next((Path(r["output"]).relative_to(stage).as_posix() for r in il_only if r["name"] == t["fullName"]), None)}
            for t in expected_types]})
    descriptor = {"generator": GENERATOR, "assembly": name, "role": "declaration", "status": "unrecovered-source",
        "projectPath": f"src/{name}/{normalized_name}", "defaultSolutionBuild": False,
        "input": record["input"], "rewritten": record["rewritten"], "counts": record["counts"],
        "nativeInventoryCounts": assembly_graph["counts"],
        "coverage": {"sourceTypeDeclarations": len(expected_types),
            "csharpTypeDeclarations": len(expected_types) - len(il_only), "ilOnlyTypeDeclarations": len(il_only),
            "ilOnlyTypes": [{"name": r["name"], "originalToken": r["originalToken"],
                "file": Path(r["output"]).relative_to(stage).as_posix(), "reason": r["reason"]} for r in il_only],
            "metadataModuleTypeOmitted": len(record["types"]) - len(expected_types),
            "verifiedUnrecoveredMethodMarkers": len(expected_markers), "forcedTypeExports": forced_types,
            "forcedMemberExports": forced_members, "duplicateMarkerOccurrences": sum(len(v) - 1 for v in markers.values())},
        "preservedReasons": record["preservedReasons"], "decompilerLog": str(log), "rawProject": str(retained_raw), "formatting": formatting,
        "limitations": ["Dummy declarations and address annotations are reference material; behavior remains unrecovered.",
            "ILSpy can rename identifiers that are illegal in C# and reconstruct syntax from metadata.",
            "Forced exports may repeat wrappers. Projects are navigation material, not certified compilable.",
            "netstandard2.1 is an IDE reference choice, not the original compiler target."]}
    write_json(stage / ".source-status.json", descriptor)
    files = [p for p in stage.rglob("*") if p.is_file() and
             (p.suffix in (".cs", ".il") or p.name == normalized_name or
              (p.suffix == ".json" and p.name != ".declaration-reference.json"))]
    return descriptor, stage, files


def read_ledger(reference):
    path = reference / ".generation-ledger.json"
    if not path.exists():
        return {"generator": GENERATOR, "files": {}}
    ledger = json.loads(path.read_text())
    if ledger.get("generator") not in (GENERATOR, "GameAssembly.DeclarationReference"):
        raise ValueError("existing reference ledger has a different owner")
    protected = protected_assemblies(reference)
    protected_files = protected_source_files(reference)
    ledger["files"] = {r: h for r, h in ledger["files"].items()
        if r.split("/", 1)[0] not in protected and r not in protected_files}
    ledger["generator"] = GENERATOR
    for relative, expected in ledger["files"].items():
        actual = inside(reference / relative, reference)
        if not actual.is_file() or sha(actual) != expected:
            raise ValueError(f"generated reference changed or removed; refusing overwrite: {actual}")
    return ledger


def publish(descriptor, stage, files, project, ledger):
    reference = project / "src"
    if descriptor["assembly"] in protected_assemblies(reference):
        raise ValueError(f"refusing to publish over reviewed source: {descriptor['assembly']}")
    status_path = reference / descriptor["assembly"] / ".source-status.json"
    existing_status = json.loads(status_path.read_text()) if status_path.is_file() else {}
    mixed = existing_status.get("role") == "mixed"
    status_hash = sha(status_path) if mixed else None
    protected_files = protected_source_files(reference)
    files = [p for p in files if (Path(descriptor["assembly"]) / p.relative_to(stage)).as_posix() not in protected_files]
    desired = {(Path(descriptor["assembly"]) / source.relative_to(stage)).as_posix() for source in files} | protected_files
    stale = [relative for relative in ledger["files"]
             if relative.startswith(descriptor["assembly"] + "/") and relative not in desired]
    for relative in stale:
        destination = inside(reference / relative, reference)
        if not destination.is_file() or sha(destination) != ledger["files"][relative]:
            raise ValueError(f"stale generated reference changed; refusing removal: {destination}")
    for source in files:
        relative = Path(descriptor["assembly"]) / source.relative_to(stage)
        destination = inside(reference / relative, reference)
        if relative.as_posix() in ledger["files"] and (not destination.is_file() or sha(destination) != ledger["files"][relative.as_posix()]):
            raise ValueError(f"generated reference changed during this run; refusing overwrite: {destination}")
        if destination.exists() and relative.as_posix() not in ledger["files"] and sha(destination) != sha(source):
            raise ValueError(f"refusing to overwrite an untracked file: {destination}")
    for source in files:
        relative = Path(descriptor["assembly"]) / source.relative_to(stage)
        destination = inside(reference / relative, reference)
        destination.parent.mkdir(parents=True, exist_ok=True)
        if not destination.exists() or sha(destination) != sha(source):
            shutil.copyfile(source, destination)
        ledger["files"][relative.as_posix()] = sha(destination)
    # Each path is individually resolved, workspace-bounded and hash-checked.
    # No recursive removal is performed; human edits always stop publication.
    for relative in stale:
        inside(reference / relative, reference).unlink()
        del ledger["files"][relative]
    if mixed:
        if sha(status_path) != status_hash:
            raise ValueError("mixed ownership status changed during publication; refusing to replace it")
        merged = {**existing_status, **descriptor, "role": "mixed", "status": existing_status.get("status", "partially-reviewed"),
                  "reviewedMembers": existing_status["reviewedMembers"], "protectedFiles": existing_status["protectedFiles"]}
        write_json(status_path, merged)
        merge_mixed_metadata(reference, merged, ledger)
    write_json(reference / ".generation-ledger.json", ledger)


def protected_assemblies(source_root):
    protected = set()
    for status in source_root.glob("*/.source-status.json"):
        record = json.loads(status.read_text())
        if record.get("role") == "reviewed":
            protected.add(record["assembly"])
    manifest = source_root / "manifest.json"
    if manifest.is_file():
        protected.update(json.loads(manifest.read_text()).get("pendingReviewedAssemblies", []))
    return protected


def assembly_relative_path(assembly, value):
    text = str(value).replace("\\", "/")
    prefix = "src/" + assembly + "/"
    if text.startswith(prefix):
        text = text[len(prefix):]
    return Path(text)


def protected_source_files(source_root):
    result = set()
    for status_path in source_root.glob("*/.source-status.json"):
        record = json.loads(status_path.read_text())
        assembly = record["assembly"]
        if record.get("role") == "mixed":
            result.add(f"{assembly}/.source-status.json")
        for value in record.get("protectedFiles", []):
            relative = assembly_relative_path(assembly, value)
            resolved = inside(source_root / assembly / relative, source_root / assembly)
            result.add(resolved.relative_to(source_root.resolve()).as_posix())
    return result


def merge_mixed_metadata(source_root, record, ledger):
    """Preserve reviewed members and recompute unknown coverage without a build."""
    if record.get("role") != "mixed":
        return
    assembly = record["assembly"]
    directory = source_root / assembly
    path = directory / ".unrecovered-methods.json"
    mapping = json.loads(path.read_text())
    reviewed = {token(k): v for k, v in record.get("reviewedMembers", {}).items()}
    expected = set()
    reviewed_dummy = set()
    for row in mapping["methods"]:
        original = token(row["originalToken"])
        dummy = token(row["dummyToken"])
        if row["status"] == "unrecovered-explicit-throw" or row.get("reviewed") or original in reviewed:
            expected.add(dummy)
        if original not in reviewed:
            continue
        details = reviewed[original]
        if token(details["dummyToken"]) != dummy:
            raise ValueError(f"{assembly}: reviewed original/dummy token mapping disagrees")
        source = assembly_relative_path(assembly, details["sourceFile"]).as_posix()
        inside(directory / source, directory)
        row.update({"status": "reviewed", "reviewed": True, "reviewStatus": details.get("status"),
            "sourceFiles": [source], "primarySourcePath": source, "auxiliarySourcePaths": [],
            "evidence": details.get("evidence", [])})
        reviewed_dummy.add(dummy)
    if len(reviewed_dummy) != len(reviewed):
        raise ValueError(f"{assembly}: one or more reviewed tokens are absent from the original member map")
    markers, _ = source_index(directory)
    required = expected - reviewed_dummy
    if required != markers.keys():
        raise ValueError(f"{assembly}: mixed unknown-body markers disagree: missing={sorted(required - markers.keys())[:5]}, extra={sorted(markers.keys() - required)[:5]}")
    coverage = record["coverage"]
    coverage["verifiedUnrecoveredMethodMarkers"] = len(required)
    coverage["reviewedMemberCount"] = len(reviewed_dummy)
    coverage["duplicateMarkerOccurrences"] = sum(len(v) - 1 for v in markers.values())
    record["role"] = "mixed"
    record["recoveryStatus"] = "partially-reviewed"
    write_json(path, mapping)
    write_json(directory / ".source-status.json", record)
    ledger["files"][path.relative_to(source_root).as_posix()] = sha(path)
    ledger["files"].pop(f"{assembly}/.source-status.json", None)
    for protected in protected_source_files(source_root):
        ledger["files"].pop(protected, None)


def source_scope(project, graph):
    path = project / "config/source-scope.json"
    scope = json.loads(path.read_text())
    source = set(scope["sourceAssemblies"])
    dll = set(scope["dllAssemblies"])
    all_names = {a["name"] for a in graph["assemblies"]}
    if source & dll or source | dll != all_names:
        raise ValueError("source scope must partition every original assembly exactly once")
    if len(source) != len(scope["sourceAssemblies"]) or len(dll) != len(scope["dllAssemblies"]):
        raise ValueError("source scope contains duplicate assembly names")
    return scope, source, dll


def dll_records(project, graph, dll_names):
    rows = []
    dummy = Path(graph["binary"]["path"]).resolve().parent / "IL2CPP Dump/DummyDll"
    for original in sorted(graph["assemblies"], key=lambda a: a["name"]):
        if original["name"] not in dll_names:
            continue
        path = dummy / original["image"]
        if not path.is_file():
            raise ValueError(f"external metadata DLL is missing: {path}")
        rows.append({"assembly": original["name"], **identity(path),
            "referenceKind": "metadata-only/API compile input", "implementationVerified": False,
            "identity": {k: original[k] for k in ("name", "version", "culture", "publicKeyTokenRaw", "flags")},
            "originalCounts": {k: original["counts"][k] for k in ("types", "methods", "fields")},
            "notes": "Original dummy assembly supplies API metadata only. Its placeholder bodies are not an implementation or runtime dependency."})
    return rows


def assemble_manifest(project, graph_path, ledger, run_root=None, rewrite_manifest=None, version=None, failures=None, pending=None):
    source_root = project / "src"
    graph = json.loads(graph_path.read_text())
    scope, source_names, dll_names = source_scope(project, graph)
    projects = [json.loads(p.read_text()) for p in sorted(source_root.glob("*/.source-status.json"))]
    if any(p["assembly"] not in source_names for p in projects):
        raise ValueError("external assembly source folders must be archived before refreshing the game-only manifest")
    for record in projects:
        merge_mixed_metadata(source_root, record, ledger)
    present = {p["assembly"] for p in projects}
    expected = source_names
    references = dll_records(project, graph, dll_names)
    def original_counts(p):
        return p.get("originalCounts", p.get("counts", {}))
    declarations = [p for p in projects if p["role"] in ("declaration", "mixed")]
    mixed = [p for p in projects if p["role"] == "mixed"]
    reviewed = [p for p in projects if p["role"] == "reviewed"]
    def totals(names):
        return {k: sum(a["counts"][k] for a in graph["assemblies"] if a["name"] in names)
            for k in ("types", "methods", "fields")}
    manifest = {"generator": GENERATOR, "schemaVersion": 3, "generatedAtUtc": datetime.now(timezone.utc).isoformat(),
        "scope": "Game assemblies are source projects. External original identities are DLL references.",
        "originalImageCount": len(source_names | dll_names), "sourceImageCount": len(source_names),
        "dllImageCount": len(dll_names), "publishedProjectCount": len(projects), "dllReferenceCount": len(references),
        "reviewedProjectCount": len(reviewed), "declarationProjectCount": len(declarations) - len(mixed),
        "unrecoveredProjectCount": len(declarations),
        "mixedProjectCount": len(mixed),
        "projects": projects, "projectPaths": [p["projectPath"] for p in projects],
        "dllReferences": references, "sourceScope": identity(project / "config/source-scope.json"),
        "missingSourceAssemblies": sorted(expected - present),
        "missingDllAssemblies": sorted(dll_names - {r["assembly"] for r in references}),
        "missingAssemblies": sorted((source_names | dll_names) - present - {r["assembly"] for r in references}),
        "extraAssemblies": sorted(present - expected),
        "sourceMetadataTotals": totals(source_names), "dllMetadataTotals": totals(dll_names),
        "allMetadataTotals": totals(source_names | dll_names),
        "pendingReviewedAssemblies": sorted(set(pending or []) - present),
        "assemblyGraph": identity(graph_path), "generatorScript": identity(Path(__file__)),
        "lastRun": str(run_root) if run_root else None, "ilspyVersion": version,
        "failures": failures or [], "defaultBuildPolicy": "reviewed projects only",
        "counts": {
            "nativeTypesRepresented": sum(original_counts(p).get("types", 0) for p in projects),
            "nativeMethodsRepresented": sum(original_counts(p).get("methods", 0) for p in projects),
            "nativeFieldsRepresented": sum(original_counts(p).get("fields", 0) for p in projects),
            "reviewedAssemblyMethods": sum(original_counts(p).get("methods", 0) for p in reviewed),
            "reviewedMemberMethods": sum(len(p.get("reviewedMembers", {})) for p in mixed),
            "explicitUnrecoveredMethods": sum(p["coverage"]["verifiedUnrecoveredMethodMarkers"] for p in declarations),
            "preservedDeclarationMethods": sum(p["counts"]["preservedDeclarations"] for p in declarations),
            "generatedCsharpTypeDeclarations": sum(p["coverage"]["csharpTypeDeclarations"] for p in declarations),
            "generatedIlOnlyTypeDeclarations": sum(p["coverage"]["ilOnlyTypeDeclarations"] for p in declarations)},
        "metadataHelper": "Il2CppDummyDll.dll is a metadata attribute dependency, not an original assembly project."}
    if rewrite_manifest:
        manifest["rewriteManifest"] = identity(rewrite_manifest)
    write_json(source_root / "manifest.json", manifest)
    ledger["files"]["manifest.json"] = sha(source_root / "manifest.json")
    write_json(source_root / ".generation-ledger.json", ledger)
    return manifest


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--project-root", type=Path, required=True)
    parser.add_argument("--game-root", type=Path, required=True)
    parser.add_argument("--assembly", action="append", default=[])
    parser.add_argument("--max-parallel", type=int, choices=range(1, 5), default=2)
    parser.add_argument("--resume-run", type=Path, help="Reuse verified rewritten assemblies and whole-project staging from a previous run")
    parser.add_argument("--refresh", action="store_true", help="Refresh all selected projects using fresh whole-project exports, retaining only verified rewritten input assemblies")
    parser.add_argument("--manifest-only", action="store_true", help="Refresh the combined source manifest without generating or building any source")
    args = parser.parse_args(argv)
    try:
        project, game = args.project_root.resolve(), args.game_root.resolve()
        if project != Path(__file__).resolve().parent.parent:
            raise ValueError("project root must name this generator's workspace")
        reference = project / "src"
        if reference.resolve() != reference:
            raise ValueError("reference directory must not redirect outside its workspace")
        reference.mkdir(exist_ok=True)
        ledger = read_ledger(reference)
        graph_path = project / "evidence/assembly-graph.json"
        graph = json.loads(graph_path.read_text())
        pending = json.loads((reference / "manifest.json").read_text()).get("pendingReviewedAssemblies", []) if (reference / "manifest.json").is_file() else []
        if args.manifest_only:
            result = assemble_manifest(project, graph_path, ledger, pending=pending)
            print(json.dumps({"manifest": str(reference / "manifest.json"), "projects": result["publishedProjectCount"],
                "reviewed": result["reviewedProjectCount"], "missing": result["missingAssemblies"]}, indent=2))
            return 0
        by_name = {a["name"]: a for a in graph["assemblies"]}
        scope, source_names, dll_names = source_scope(project, graph)
        requested = set(args.assembly)
        selected = [a for a in graph["assemblies"] if not requested or a["name"] in requested or a["image"] in requested]
        if requested - {n for a in selected for n in (a["name"], a["image"])}:
            raise ValueError("requested assembly is not an original image")
        if not selected:
            raise ValueError("no original images selected")
        if requested and any(a["name"] in dll_names for a in selected):
            raise ValueError("requested assembly is configured as a DLL dependency, not game source")
        selected = [a for a in selected if a["name"] in source_names]
        protected = protected_assemblies(reference)
        skipped = [a["name"] for a in selected if a["name"] in protected]
        selected = [a for a in selected if a["name"] not in protected]
        if skipped:
            print("Preserving reviewed source: " + ", ".join(sorted(skipped)), flush=True)
        resume_root = inside(args.resume_run, project / "out") if args.resume_run else None
        if resume_root and not requested and not args.refresh:
            selected = [a for a in selected if not (reference / a["name"] / ".source-status.json").is_file()]
        if not selected:
            print("Every original image already has a published declaration project.")
            return 0
        dummy_root = game / "IL2CPP Dump/DummyDll"
        for a in selected:
            if not (dummy_root / a["image"]).is_file():
                raise ValueError(f"original dummy artifact missing: {a['image']}")
        run_id = datetime.now().strftime("%Y%m%d-%H%M%S") + "-" + uuid.uuid4().hex[:8]
        run_root = inside(project / "out/reference-sources" / run_id, project / "out")
        run_root.mkdir(parents=True)
        print(f"Reference run: {run_root}", flush=True)
        run(["dotnet", "tool", "restore", "--tool-manifest", str(project / "dotnet-tools.json")], project, run_root / "tool-restore.log")
        version = subprocess.check_output(["dotnet", "ilspycmd", "--version"], cwd=project, text=True)
        if "11.2.0.10050" not in version:
            raise ValueError("pinned ILSpy 11.2.0.10050 was not resolved")
        tool_project = project / "tools/reference-source/ReferenceSourceRewriter.csproj"
        tool_output = run_root / "tool"
        run(["dotnet", "build", str(tool_project), "--nologo", "-o", str(tool_output)], project, run_root / "rewriter-build.log")
        tool_dll = tool_output / "GameAssembly.ReferenceSourceRewriter.dll"
        rewrite_manifest = resume_root / "rewrite-manifest.json" if resume_root else run_root / "rewrite-manifest.json"
        if not resume_root:
            rewrite_args = ["dotnet", str(tool_dll), "--project-root", str(project), "--input-dir", str(dummy_root),
                "--output-dir", str(run_root / "rewritten"), "--manifest", str(rewrite_manifest)]
            for a in selected:
                rewrite_args += ["--assembly", a["image"]]
            run(rewrite_args, project, run_root / "rewriter.log")
        rewritten_report = json.loads(rewrite_manifest.read_text())
        originals = [r for r in rewritten_report["assemblies"] if r["role"] == "original-image" and r["name"] in {a["name"] for a in selected}]
        if {r["name"] for r in originals} != {a["name"] for a in selected}:
            raise ValueError("rewriter selected a different assembly set than native inventory")
        for record in originals:
            if sha(Path(record["rewritten"]["path"])) != record["rewritten"]["sha256"] or sha(Path(record["input"]["path"])) != record["input"]["sha256"]:
                raise ValueError("a retained rewritten/input artifact changed")
            expected = by_name[record["name"]]["counts"]
            for count in ("types", "methods", "fields"):
                if record["counts"][count] != expected[count]:
                    raise ValueError(f"{record['name']}: DummyDll {count} disagrees with native metadata")
            if record["counts"]["verifiedMarkerBodies"] != record["counts"]["rewrittenBodies"]:
                raise ValueError("Cecil read-back did not cover every rewritten body")
        originals.sort(key=lambda r: (r["name"] != "Assembly-CSharp", r["name"]))
        failures = []
        with ThreadPoolExecutor(max_workers=args.max_parallel) as executor:
            futures = {executor.submit(export_one, r, by_name[r["name"]], project, dummy_root, run_root, tool_dll,
                resume_root if not args.refresh else None): r["name"] for r in originals}
            for future in as_completed(futures):
                name = futures[future]
                try:
                    descriptor, stage, files = future.result()
                    publish(descriptor, stage, files, project, ledger)
                    print(f"Published {name}: {descriptor['coverage']['sourceTypeDeclarations']} types, "
                          f"{descriptor['coverage']['verifiedUnrecoveredMethodMarkers']} explicit unrecovered bodies", flush=True)
                except Exception as error:
                    failures.append({"assembly": name, "error": str(error)})
                    print(f"FAILED {name}: {error}", flush=True)
        manifest_path = reference / "manifest.json"
        if manifest_path.exists() and "manifest.json" not in ledger["files"]:
            raise ValueError("refusing to replace untracked reference manifest")
        if manifest_path.exists() and sha(manifest_path) != ledger["files"]["manifest.json"]:
            raise ValueError("reference manifest changed during this run; refusing overwrite")
        manifest = assemble_manifest(project, graph_path, ledger, run_root, rewrite_manifest, version.strip(), failures, pending)
        write_json(run_root / "result.json", manifest)
        print(json.dumps({"manifest": str(manifest_path), "publishedProjects": manifest["publishedProjectCount"], "failures": failures}, indent=2), flush=True)
        return 1 if failures else 0
    except (ValueError, OSError, RuntimeError, subprocess.SubprocessError, KeyError) as error:
        print(f"reference-sources: {error}", file=sys.stderr)
        return 2


if __name__ == "__main__":
    raise SystemExit(main())

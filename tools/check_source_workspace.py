"""Audit game source projects, external DLL references, and recovery states.

The default build may include reviewed source closures and their verifiers.
Declaration-only and mixed assemblies remain navigable without being scheduled
for a whole-project build. No declarations or original game code are executed.
"""
from __future__ import annotations

import argparse
from collections import Counter
import hashlib
import json
from pathlib import Path
import re
import subprocess
import xml.etree.ElementTree as ET

from inspect_registration import validate_output

PROJECT = re.compile(r'^Project\("\{[^}]+\}"\) = "([^"]+)", "([^"]+\.csproj)", "(\{[^}]+\})"', re.M)
MARKER = re.compile(r'UNRECOVERED IL2CPP BODY dummyToken=(0x[0-9A-Fa-f]+)')
REVIEWED_STATES = {"native-reviewed", "implemented", "managed-verified", "IL2cpp-verified", "il2cpp-verified"}
AUXILIARY = {"_ExplicitMembers", "_ExplicitTypes", "_MetadataOnlyIL"}
DERIVED_IDENTITIES = {"UnityEngine.AnimationModule", "UnityEngine.CoreModule", "Il2CppDummyDll"}
BCL_SCOPES = {"mscorlib", "System.Private.CoreLib", "System", "System.Core", "System.Runtime"}


def load(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def digest(path):
    with path.open("rb") as stream:
        return hashlib.file_digest(stream, "sha256").hexdigest()


def identity(path):
    return {"path": str(path.resolve()), "sha256": digest(path), "bytes": path.stat().st_size}


def normalized_token(value):
    return f"0x{int(value, 16):08X}"


def bounded_file(directory, relative):
    path = (directory / relative).resolve()
    if not path.is_relative_to(directory.resolve()) or not path.is_file():
        raise ValueError(f"missing/outside source file: {relative}")
    return path


def is_auxiliary(relative):
    return bool(set(Path(relative).parts) & AUXILIARY)


def checked_partition(originals, scope):
    source_names=scope["sourceAssemblies"]
    dll_names=scope["dllAssemblies"]
    if len(source_names)!=len(set(source_names)) or len(dll_names)!=len(set(dll_names)):
        raise ValueError("duplicate source/DLL scope identity")
    source_set,dll_set=set(source_names),set(dll_names)
    if source_set & dll_set or source_set | dll_set != set(originals):
        raise ValueError("source/DLL scopes are not a disjoint complete original image partition")
    return source_set,dll_set


def checked_bcl_scopes(scopes):
    if not scopes or any(scope.split(",",1)[0] not in BCL_SCOPES for scope in scopes):
        raise ValueError("derived reference changes a non-permitted BCL scope")


def checked_file_record(record, expected):
    path=Path(record["path"]).resolve()
    if path!=expected.resolve() or not path.is_file():
        raise ValueError(f"derived reference provenance path differs: {path}")
    if record.get("sha256")!=digest(path) or record.get("sizeBytes")!=path.stat().st_size:
        raise ValueError(f"derived reference provenance hash/size differs: {path}")
    return path


def checked_derivation(root, proof_path, catalog):
    """Only the explicitly bounded Animation BCL-scope rewrite is permitted.

    The independent Cecil helper reproduces the entire expected PE in memory;
    byte equality rejects additional API/IL/identity changes, beyond a claim
    that a few signatures happened to match.
    """
    directory=root/"out/animation-reference-inputs"
    if proof_path.resolve()!=(directory/"reference-provenance.json").resolve() or not proof_path.resolve().is_relative_to(root):
        raise ValueError("unsupported derived reference provenance location")
    manifest=load(proof_path)
    checked_file_record(manifest["preparer"],root/"tools/Prepare-AnimationReferences.ps1")
    checked_file_record(manifest["cecil"],root.parent.parent/"SPT_Runtime/Mono.Cecil.dll")
    rows={Path(row["source"]["path"]).stem:row for row in manifest["references"]}
    if set(rows)!=DERIVED_IDENTITIES or len(rows)!=len(manifest["references"]):
        raise ValueError("unsupported/duplicate derived reference identity")
    source_directory=Path(catalog["UnityEngine.CoreModule"]["path"]).parent
    for name,row in rows.items():
        original=Path(catalog[name]["path"]) if name in catalog else source_directory/(name+".dll")
        checked_file_record(row["source"],original)
        checked_file_record(row["derived"],directory/(name+".dll"))
        if name in catalog and row["source"]["sha256"]!=catalog[name]["sha256"]:
            raise ValueError(f"derived reference origin differs from raw DLL catalog: {name}")
        checked_bcl_scopes(row["retargetedBclScopes"])
        if row["referenceKind"]!="derived metadata-only API compile input; DummyDll bodies are not implementations":
            raise ValueError("derived DLL lost its explicit metadata-only status")
    helper=root/"tools/verify_reference_derivation.ps1"
    process=subprocess.run(["pwsh","-NoProfile","-File",str(helper),"-ManifestPath",str(proof_path)],
        capture_output=True,text=True,timeout=45)
    if process.returncode:
        raise ValueError("derived DLL scope-only proof failed: "+process.stderr.strip())
    verified=json.loads(process.stdout)
    if {row["assembly"] for row in verified}!=DERIVED_IDENTITIES:
        raise ValueError("derived reference verifier returned incomplete identities")
    return {"provenance":identity(proof_path),"verifier":identity(helper),"references":rows,"verification":verified,
        "originalIdentityCountAdded":0,"implementationVerified":False}


def checked_math_implementation(root, proof_path, project_path, catalog):
    """Replay the selected API/layout comparison for the isolated geometry verifier.

    These are existing managed math implementations. Their selected contracts
    are checked against original client API DLLs; external implementation
    equivalence and permission for game source projects are not inferred.
    """
    project = root / "tools/verify-renderstack-zone-geometry/VerifyRenderStackZoneGeometry.csproj"
    if project_path.resolve() != project.resolve() or proof_path.resolve() != (root / "evidence/renderstack-math-reference-contracts.json").resolve():
        raise ValueError("unsupported managed math implementation reference scope")
    proof = load(proof_path)
    if proof.get("status") != "passed" or proof.get("requiredApiFromVerifierIL") is not True:
        raise ValueError("managed math reference proof lacks a passed required-API comparison")
    helper = root / "tools/verify_renderstack_math_references.ps1"
    checked_file_record(proof["tool"], helper)
    checked_file_record(proof["cecil"], root.parent.parent / "SPT_Runtime/Mono.Cecil.dll")
    checked_file_record(proof["verifierProject"], project)
    checked_file_record(proof["verifierAssembly"], root / "out/managed/VerifyRenderStackZoneGeometry/Release/net9.0/GameAssembly.RenderStackZoneGeometry.Verification.dll")
    rows = {row["assembly"]: row for row in proof["references"]}
    if set(rows) != {"UnityEngine.CoreModule", "UnityEngine.MathematicsModule"} or len(rows) != len(proof["references"]):
        raise ValueError("unsupported/duplicate managed math implementation identities")
    for name, row in rows.items():
        original = Path(catalog[name]["path"])
        if not original.is_absolute():
            original = root / original
        checked_file_record(row["original"], original)
        if row["original"]["sha256"] != catalog[name]["sha256"]:
            raise ValueError("math API origin differs from raw DLL catalog")
        checked_file_record(row["implementation"], Path(row["implementation"]["path"]))
    process = subprocess.run(["pwsh", "-NoProfile", "-File", str(helper), "-VerifyExisting"],
                             cwd=root, capture_output=True, text=True, timeout=60)
    if process.returncode:
        raise ValueError("managed math API/layout replay failed: " + process.stderr.strip())
    verified = json.loads(process.stdout)
    if verified.get("status") != "passed":
        raise ValueError("managed math API/layout replay did not pass")
    return {"provenance": identity(proof_path), "verifier": identity(helper), "references": rows,
            "verification": verified, "originalIdentityCountAdded": 0, "implementationBehaviorEquivalent": False}


def checked_implementation_boundary(projects, references, implementation_projects):
    """A verifier-only implementation cannot enter any game project's closure."""
    for project, relative in projects.items():
        if not relative.startswith("src/"):
            continue
        pending = list(references.get(project, []))
        seen = set()
        while pending:
            target = pending.pop()
            if target in seen:
                continue
            seen.add(target)
            if target in implementation_projects:
                raise ValueError("verifier-only implementation enters a game project's dependency closure")
            pending.extend(references.get(target, []))


def marker_views(directory):
    primary, auxiliary = Counter(), Counter()
    files = 0
    for path in directory.rglob("*.cs"):
        relative = path.relative_to(directory)
        if set(relative.parts) & {"obj", "bin"}:
            continue
        target = auxiliary if is_auxiliary(relative) else primary
        target.update(normalized_token(token) for token in MARKER.findall(path.read_text(encoding="utf-8-sig")))
        files += 1
    return primary, auxiliary, files


def checked_mixed_members(project, directory):
    reviewed = project.get("reviewedMembers", {})
    if not isinstance(reviewed, dict):
        raise ValueError("reviewedMembers must be keyed by original method token")
    protected = project.get("protectedFiles", [])
    if not isinstance(protected, list) or any(not isinstance(p, str) for p in protected):
        raise ValueError("protectedFiles must contain assembly-relative source paths")
    result = {}
    for original, member in reviewed.items():
        token = normalized_token(original)
        if token in result or member.get("status") not in REVIEWED_STATES:
            raise ValueError(f"duplicate/unrecognized reviewed member: {original}")
        if member.get("sourceFile") not in protected:
            raise ValueError(f"reviewed member source is not protected: {original}")
        bounded_file(directory, member["sourceFile"])
        if "dummyToken" not in member:
            raise ValueError(f"reviewed member lacks its declaration dummy token: {original}")
        result[token] = {**member, "dummyToken": normalized_token(member["dummyToken"])}
    if len({member["dummyToken"] for member in result.values()}) != len(result):
        raise ValueError("multiple reviewed original tokens identify the same dummy method")
    return result


def inspect_method_states(project, mapping, primary, auxiliary):
    """Classify declaration rows once; repeated source views never add members."""
    name = project["assembly"]
    reviewed = {normalized_token(k): v for k, v in project.get("reviewedMembers", {}).items()}
    expected, preserved, promoted = set(), set(), set()
    original_tokens, dummy_tokens = set(), set()
    for row in mapping["methods"]:
        dummy = normalized_token(row["dummyToken"])
        original = normalized_token(row["originalToken"])
        if dummy in dummy_tokens or original in original_tokens:
            raise ValueError(f"duplicate method map token: {name}/{original}")
        dummy_tokens.add(dummy)
        original_tokens.add(original)
        state = row["status"]
        if state == "unrecovered-explicit-throw":
            if original in reviewed:
                raise ValueError(f"reviewed method still classified unrecovered: {name}/{original}")
            expected.add(dummy)
        elif original in reviewed:
            entry = reviewed[original]
            if normalized_token(entry["dummyToken"]) != dummy:
                raise ValueError(f"reviewed original/dummy token mapping differs: {name}/{original}")
            if state not in {"reviewed", "recovered", *REVIEWED_STATES}:
                raise ValueError(f"reviewed method has an invalid map state: {name}/{original}")
            promoted.add(original)
        elif state == "declaration-preserved":
            preserved.add(dummy)
        else:
            raise ValueError(f"unclassified method state: {name}/{original}/{state}")
    if promoted != set(reviewed):
        raise ValueError(f"reviewed member list/map differ: {name}")
    observed = set(primary) | set(auxiliary)
    if observed != expected:
        raise ValueError(f"unknown-body markers differ from current member states: {name}; missing={len(expected-observed)} extra={len(observed-expected)}")
    if len(mapping["methods"]) != len(expected) + len(preserved) + len(promoted):
        raise ValueError(f"incomplete original method classification: {name}")
    original_counts = project.get("originalCounts", project.get("counts", {}))
    if len(mapping["methods"]) != original_counts["methods"]:
        raise ValueError(f"method map/native count differs: {name}")
    verified = project.get("coverage", {}).get("verifiedUnrecoveredMethodMarkers")
    if verified is not None and verified != len(expected):
        raise ValueError(f"reported unrecovered marker count is stale: {name}")
    counts = project.get("counts", {})
    if "rewrittenBodies" in counts and counts["rewrittenBodies"] != len(expected) + len(promoted):
        raise ValueError(f"original rewritten body count differs: {name}")
    if "preservedDeclarations" in counts and counts["preservedDeclarations"] != len(preserved):
        raise ValueError(f"preserved method count differs: {name}")
    return {"explicitUnrecoveredMethods": len(expected), "preservedDeclarationMethods": len(preserved),
            "reviewedMixedMethods": len(promoted), "primaryMarkerOccurrences": sum(primary.values()),
            "auxiliaryMarkerOccurrences": sum(auxiliary.values()),
            "methodsWithPrimaryMarkerView": len(primary), "methodsWithAuxiliaryMarkerView": len(auxiliary),
            "auxiliaryOnlyMethodViews": len(set(auxiliary) - set(primary)),
            "duplicatePrimaryMarkerViews": sum(n-1 for n in primary.values()),
            "duplicateAuxiliaryMarkerViews": sum(auxiliary.values()) - len(set(auxiliary) - set(primary))}


def inspect(root):
    root = root.resolve()
    source = root / "src"
    manifest = load(source/"manifest.json")
    ownership = load(source/".generation-ledger.json")
    graph = load(root/"evidence/assembly-graph.json")
    scope = load(root/"config/source-scope.json")
    member_ledger = load(root/"evidence/member-ledger.json")
    original_images = {a["name"]: a for a in graph["assemblies"]}
    source_names,dll_names = checked_partition(original_images,scope)
    expected = {name:original_images[name] for name in source_names}
    published = {p["assembly"]: p for p in manifest["projects"]}
    if set(expected) != set(published) or manifest.get("failures"):
        raise ValueError("published game source image set differs from configured scope or contains failures")
    if len(published) != len(manifest["projects"]) or "Il2CppDummyDll" in published:
        raise ValueError("duplicate/synthetic original source assembly")
    if manifest.get("missingAssemblies") or manifest.get("extraAssemblies") or manifest.get("pendingReviewedAssemblies"):
        raise ValueError("source manifest still has missing/extra/pending original identities")
    dll_rows = manifest.get("dllReferences",[])
    dll_published = {row["assembly"]:row for row in dll_rows}
    if set(dll_published)!=dll_names or len(dll_published)!=len(dll_rows):
        raise ValueError("published DLL references differ from configured original external identities")
    checked_dlls=[]
    for name,row in sorted(dll_published.items()):
        path=Path(row["path"])
        if not path.is_absolute():
            path=root/path
        path=path.resolve()
        allowed_names={name+".dll",name} if name=="__Generated" else {name+".dll"}
        if not path.is_file() or path.name not in allowed_names:
            raise ValueError(f"missing or incorrectly named original dependency DLL: {name}")
        if digest(path)!=row["sha256"]:
            raise ValueError(f"dependency DLL hash changed: {name}")
        stated_size=row.get("sizeBytes",row.get("size"))
        if stated_size is None or stated_size!=path.stat().st_size:
            raise ValueError(f"dependency DLL size changed/missing: {name}")
        counts=row.get("originalCounts")
        if counts and any(counts[k]!=original_images[name]["counts"][k] for k in ("types","methods","fields")):
            raise ValueError(f"DLL original counts differ from metadata: {name}")
        declared_identity=row.get("identity",{})
        if declared_identity.get("name")!=name or declared_identity.get("version")!=original_images[name]["version"]:
            raise ValueError(f"DLL declared identity differs from original metadata: {name}")
        if row.get("implementationVerified") is not False or not row.get("referenceKind"):
            raise ValueError(f"DLL dependency lacks explicit reference-only implementation status: {name}")
        checked_dlls.append({"assembly":name,"referenceKind":row.get("referenceKind"),
            "originalAssemblyVersion":original_images[name]["version"],"currentDll":identity(path)})

    solution = (root/"GameAssembly.sln").read_text(encoding="utf-8-sig")
    originals, projects, roles, verifier_count = {}, {}, Counter(), 0
    build_projects = set()
    project_xml = {}
    for label, relative, guid in PROJECT.findall(solution):
        relative = relative.replace("\\", "/")
        path = bounded_file(root, relative)
        xml = ET.parse(path)
        projects[path] = relative
        project_xml[path] = xml
        name = xml.findtext(".//AssemblyName") or path.stem
        enabled = bool(re.search(re.escape(guid) + r'\.[^\n]*\.Build\.0', solution))
        if enabled:
            build_projects.add(path)
        if relative.startswith("src/"):
            if name not in expected or name in originals:
                raise ValueError(f"duplicate/nonoriginal source project in solution: {name}")
            entry = published[name]
            if relative != entry["projectPath"] or relative != f"src/{name}/{name}.csproj":
                raise ValueError(f"project path/assembly identity differs: {name}")
            status = load(source/name/".source-status.json")
            role = status.get("role", entry.get("role"))
            if role not in {"reviewed", "declaration", "mixed"} or role != entry.get("role"):
                raise ValueError(f"unknown or inconsistent source role: {name}")
            if status.get("assembly") != name or status.get("projectPath") != relative:
                raise ValueError(f"status file identity/path differs: {name}")
            default_build = role == "reviewed"
            if entry.get("defaultSolutionBuild") is not default_build or status.get("defaultSolutionBuild") is not default_build or enabled != default_build:
                raise ValueError(f"solution/default-build role mismatch: {name}")
            if default_build:
                for configuration in ("Debug|Any CPU", "Release|Any CPU"):
                    if f"{guid}.{configuration}.Build.0" not in solution:
                        raise ValueError(f"reviewed project missing a maintained build configuration: {name}/{configuration}")
            if role == "mixed":
                for key in ("protectedFiles", "reviewedMembers"):
                    if status.get(key) != entry.get(key):
                        raise ValueError(f"mixed status/manifest {key} differs: {name}")
            originals[name] = {"projectPath": relative, "role": role, "defaultSolutionBuild": default_build}
            roles[role] += 1
        elif relative.startswith("tools/"):
            verifier_count += 1
        elif relative.startswith(("managed/", "reference/")):
            raise ValueError(f"obsolete duplicate source tree remains in solution: {relative}")
    if set(originals) != set(expected):
        raise ValueError("solution does not represent configured game source assemblies exactly once")
    for key, expected_count in (("originalImageCount", len(original_images)), ("publishedProjectCount", len(published)),
                                ("sourceProjectCount", len(published)), ("dllReferenceCount", len(dll_published)),
                                ("reviewedProjectCount", roles["reviewed"]), ("mixedProjectCount", roles["mixed"]),
                                ("declarationProjectCount", roles["declaration"]),
                                ("unrecoveredProjectCount", roles["declaration"] + roles["mixed"])):
        if key in manifest and manifest[key] != expected_count:
            raise ValueError(f"source manifest project aggregate is stale: {key}")
    disk_projects = {p.resolve() for p in source.glob("*/*.csproj")}
    if disk_projects != {path for path,relative in projects.items() if relative.startswith("src/")}:
        raise ValueError("src contains missing/extra original project files")

    # A project dependency can enter a solution build even without its own
    # Build.0 entry. Inspect that transitive boundary as well.
    references = {}
    derivations = {}
    implementations = {}
    for path, xml in project_xml.items():
        targets = []
        for row in xml.findall(".//ProjectReference"):
            target = (path.parent/row.attrib["Include"].replace("\\", "/")).resolve()
            if not target.is_file():
                raise ValueError(f"project reference missing: {path}/{row.attrib['Include']}")
            if target not in projects:
                raise ValueError(f"project dependency is not represented in the maintained solution: {target}")
            targets.append(target)
        references[path] = targets
        for row in xml.findall(".//Reference"):
            hint=row.findtext("HintPath")
            if not hint:
                continue
            dependency_name=row.attrib["Include"].split(",")[0]
            target=(path.parent/hint.replace("\\","/")).resolve()
            if not target.is_file():
                raise ValueError(f"missing compile-time DLL reference: {projects[path]}/{dependency_name}")
            if dependency_name in dll_published:
                declared=Path(dll_published[dependency_name]["path"])
                if not declared.is_absolute():declared=root/declared
            elif dependency_name=="Il2CppDummyDll":
                declared=Path(dll_published["UnityEngine.CoreModule"]["path"]).parent/"Il2CppDummyDll.dll"
            elif projects[path].startswith("src/") and dependency_name not in expected and dependency_name!="Il2CppDummyDll":
                raise ValueError(f"unclassified compile-time DLL dependency: {dependency_name}")
            else:
                continue
            if target!=declared.resolve():
                origin=row.findtext("OriginalHintPath")
                implementation_proof=row.findtext("ImplementationReferenceProvenance")
                if implementation_proof:
                    if projects[path] != "tools/verify-renderstack-zone-geometry/VerifyRenderStackZoneGeometry.csproj" or dependency_name not in {"UnityEngine.CoreModule", "UnityEngine.MathematicsModule"}:
                        raise ValueError("unsupported managed math implementation reference scope")
                    if not origin or (path.parent/origin.replace("\\","/")).resolve()!=declared.resolve():
                        raise ValueError("implementation reference OriginalHintPath differs from catalog")
                    proof_path=(path.parent/implementation_proof.replace("\\","/")).resolve()
                    if proof_path not in implementations:
                        implementations[proof_path]=checked_math_implementation(root,proof_path,path,dll_published)
                    approved=implementations[proof_path]["references"][dependency_name]
                    if target!=Path(approved["implementation"]["path"]).resolve():
                        raise ValueError("implementation HintPath differs from verified input")
                    continue
                provenance=row.findtext("ReferenceProvenance")
                if not origin or not provenance or dependency_name not in DERIVED_IDENTITIES:
                    raise ValueError(f"external dependency HintPath differs from catalog without narrow proof: {dependency_name}")
                if (path.parent/origin.replace("\\","/")).resolve()!=declared.resolve():
                    raise ValueError(f"derived reference OriginalHintPath differs from catalog: {dependency_name}")
                proof_path=(path.parent/provenance.replace("\\","/")).resolve()
                if proof_path not in derivations:
                    derivations[proof_path]=checked_derivation(root,proof_path,dll_published)
                approved=derivations[proof_path]["references"][dependency_name]
                if target!=Path(approved["derived"]["path"]).resolve():
                    raise ValueError(f"derived HintPath differs from verified output: {dependency_name}")
    if implementations:
        checked_implementation_boundary(projects,references,
            {(root / "tools/verify-renderstack-zone-geometry/VerifyRenderStackZoneGeometry.csproj").resolve()})
    closure = set(build_projects)
    queue = list(closure)
    while queue:
        for target in references[queue.pop()]:
            if target not in closure:
                closure.add(target)
                queue.append(target)
    for path in closure:
        relative = projects[path]
        if relative.startswith("src/"):
            name = project_xml[path].findtext(".//AssemblyName") or path.stem
            if originals[name]["role"] != "reviewed":
                raise ValueError(f"unrecovered/mixed project enters the default build through a dependency: {name}")

    old_sources = []
    for old in ("managed", "reference"):
        directory = root/old
        if directory.exists():
            old_sources += [p.relative_to(root).as_posix() for p in directory.rglob("*")
                            if p.is_file() and p.suffix in {".cs", ".csproj"} and not set(p.relative_to(directory).parts)&{"obj", "bin"}]
    if old_sources:
        raise ValueError(f"duplicate current source trees remain: {old_sources[:5]}")

    protected_paths = set()
    protected_records = []
    mixed_members = {}
    for name, entry in published.items():
        if entry["role"] == "mixed":
            mixed_members[name] = checked_mixed_members(entry, source/name)
            protected_paths.add(f"{name}/.source-status.json")
            for relative in entry.get("protectedFiles", []):
                protected_paths.add(f"{name}/{relative}")
                protected_records.append({"assembly": name, "relativePath": relative,
                                          "currentSource": identity(bounded_file(source/name, relative))})
    tracked_bytes = 0
    for relative, expected_hash in ownership["files"].items():
        path = bounded_file(source, relative)
        assembly = Path(relative).parts[0]
        if assembly in published and published[assembly]["role"] == "reviewed":
            raise ValueError(f"reviewed source is still generator-owned: {relative}")
        if relative in protected_paths:
            raise ValueError(f"protected mixed source is still generator-owned: {relative}")
        if digest(path) != expected_hash:
            raise ValueError(f"generator-owned file changed: {relative}")
        tracked_bytes += path.stat().st_size
    # Every file in declaration/mixed directories is generator-owned unless
    # explicitly promoted and protected. Metadata status is the sole exception.
    for name, entry in published.items():
        if entry["role"] == "reviewed":
            continue
        for path in (source/name).rglob("*"):
            if not path.is_file() or set(path.relative_to(source/name).parts)&{"obj", "bin"}:
                continue
            relative = path.relative_to(source).as_posix()
            if relative not in protected_paths and relative not in ownership["files"]:
                raise ValueError(f"untracked generated source artifact: {relative}")

    totals = Counter()
    per_assembly = []
    ledger_methods = {}
    for row in member_ledger["records"]:
        if "methodIndex" in row:
            key = (row["image"].removesuffix(".dll"), normalized_token(row["originalMethodToken"]))
            if key in ledger_methods:
                raise ValueError(f"duplicate reviewed member ledger identity: {key}")
            ledger_methods[key] = row
        for key in ("source", "compilerContract"):
            if row.get(key):
                bounded_file(root,row[key])
    for name, project in published.items():
        counts = project.get("originalCounts", project.get("counts", {}))
        for key in ("types", "methods", "fields"):
            if counts[key] != expected[name]["counts"][key]:
                raise ValueError(f"source/native original count differs: {name}/{key}")
            totals[key] += counts[key]
        directory = source/name
        if project["role"] == "reviewed":
            methods = {token: row for (assembly,token),row in ledger_methods.items() if assembly == name}
            if len(methods) != counts["methods"]:
                raise ValueError(f"reviewed assembly member ledger count differs: {name}")
            abstract = sum(row.get("implementationKind") == "abstract-interface-declaration" for row in methods.values())
            for row in methods.values():
                verification = row.get("verification", {})
                if row.get("implementationKind") == "abstract-interface-declaration" and (verification.get("implemented") or verification.get("bodyRequired")):
                    raise ValueError(f"abstract declaration incorrectly counted as a recovered body: {name}")
                if row.get("implementationKind") != "abstract-interface-declaration" and not verification.get("implemented"):
                    raise ValueError(f"reviewed assembly concrete method lacks implemented status: {name}/{row['originalMethodToken']}")
            totals["reviewedAssemblyMethodDeclarations"] += len(methods)
            totals["reviewedAssemblyConcreteBodies"] += len(methods)-abstract
            totals["reviewedAssemblyAbstractDeclarations"] += abstract
            per_assembly.append({"assembly":name,"role":"reviewed","methodDeclarations":len(methods),
                                 "concreteBodies":len(methods)-abstract,"abstractDeclarations":abstract})
            continue
        mapping = load(directory/".unrecovered-methods.json")
        primary, auxiliary, file_count = marker_views(directory)
        state_counts = inspect_method_states(project,mapping,primary,auxiliary)
        totals.update(state_counts)
        totals["declarationCSharpFiles"] += file_count
        for original, member in mixed_members.get(name,{}).items():
            record = ledger_methods.get((name,original))
            if not record or not record.get("verification", {}).get("implemented"):
                raise ValueError(f"mixed recovered member lacks its concrete member-ledger record: {name}/{original}")
            if record.get("implementationKind") == "abstract-interface-declaration":
                raise ValueError(f"mixed concrete recovery identifies an abstract declaration: {name}/{original}")
            if (normalized_token(record.get("declarationDummyToken","0x0"))!=member["dummyToken"]
                or record.get("source")!=f"src/{name}/{member['sourceFile']}"
                or record.get("status")!=member["status"]):
                raise ValueError(f"mixed status and member ledger provenance differ: {name}/{original}")
            evidence = member.get("evidence", [])
            if isinstance(evidence,str):evidence=[evidence]
            if not evidence:
                raise ValueError(f"mixed recovered member lacks evidence: {name}/{original}")
            for relative in evidence:
                bounded_file(root,relative)
        types = load(directory/".type-reference-map.json")["types"]
        implicit_modules = project["coverage"]["metadataModuleTypeOmitted"]
        if len(types)+implicit_modules != counts["types"]:
            raise ValueError(f"type declaration representation count differs: {name}")
        for row in types:
            if row.get("ilFile"):
                sidecar=bounded_file(directory,row["ilFile"])
                text=sidecar.read_text(encoding="utf-8-sig")
                if ".class" not in text or "not recovered" not in text:
                    raise ValueError(f"compiler/data IL sidecar lacks declaration-only labeling: {name}/{row['name']}")
        totals["csharpTypeDeclarations"] += project["coverage"]["csharpTypeDeclarations"]
        totals["ilOnlyTypeDeclarations"] += project["coverage"]["ilOnlyTypeDeclarations"]
        totals["implicitModuleTypes"] += implicit_modules
        per_assembly.append({"assembly":name,"role":project["role"],**state_counts})

    classified = totals["explicitUnrecoveredMethods"]+totals["preservedDeclarationMethods"]+totals["reviewedAssemblyMethodDeclarations"]+totals["reviewedMixedMethods"]
    if classified != totals["methods"]:
        raise ValueError("whole-workspace method declaration states do not sum to original metadata count")
    reported=manifest.get("counts",{})
    for key in ("explicitUnrecoveredMethods","preservedDeclarationMethods"):
        if key in reported and reported[key] != totals[key]:
            raise ValueError(f"source manifest aggregate is stale: {key}")
    if reported.get("reviewedMemberMethods",totals["reviewedMixedMethods"]) != totals["reviewedMixedMethods"]:
        raise ValueError("source manifest aggregate is stale: reviewedMemberMethods")
    coverage=member_ledger["coverageTotals"]
    for key,value in (("coveredOriginalMethodDefinitions",totals["reviewedAssemblyMethodDeclarations"]+totals["reviewedMixedMethods"]),
                      ("coveredConcreteMethodDefinitions",totals["reviewedAssemblyConcreteBodies"]+totals["reviewedMixedMethods"]),
                      ("coveredAbstractMethodDefinitions",totals["reviewedAssemblyAbstractDeclarations"])):
        if coverage[key]!=value:
            raise ValueError(f"member ledger aggregate is stale: {key}")
    return {"schemaVersion":3,"status":"passed","scope":"Game source projects plus external compile-time DLL references; no declaration build or original game execution.",
        "inputs":[identity(root/"GameAssembly.sln"),identity(source/"manifest.json"),identity(source/".generation-ledger.json"),
                  identity(root/"config/source-scope.json"),identity(root/"evidence/assembly-graph.json"),identity(root/"evidence/member-ledger.json"),identity(Path(__file__))],
        "summary":{"originalAssemblies":len(original_images),"gameSourceProjects":len(expected),"dllDependencies":len(dll_published),
                   "reviewedProjects":roles["reviewed"],"mixedProjects":roles["mixed"],
                   "declarationProjects":roles["declaration"],"unrecoveredProjects":roles["declaration"]+roles["mixed"],"verifierProjects":verifier_count,
                   "trackedGeneratedFiles":len(ownership["files"]),"trackedGeneratedBytes":tracked_bytes,
                   "protectedMixedFiles":len(protected_records),"duplicateOldSourceFiles":len(old_sources),
                   **{("source"+key.capitalize() if key in {"types","methods","fields"} else key):value for key,value in totals.items()}},
        "currentOriginalProjects":originals,"perAssemblyMethodStates":per_assembly,
        "externalDllReferences":checked_dlls,
        "derivedCompileReferenceProofs":list(derivations.values()),
        "selectedImplementationReferenceProofs":list(implementations.values()),
        "allOriginalMetadataTotals":{key:sum(a["counts"][key] for a in original_images.values()) for key in ("types","methods","fields")},
        "sourceMetadataTotals":{key:sum(a["counts"][key] for a in expected.values()) for key in ("types","methods","fields")},
        "dllMetadataTotals":{key:sum(original_images[name]["counts"][key] for name in dll_names) for key in ("types","methods","fields")},
        "protectedMixedSources":protected_records,"reviewedSourceCoverage":member_ledger.get("coverageTotals"),
        "defaultBuildIncludesUnrecoveredOrMixedProjects":False,
        "defaultBuildProjectPaths":sorted(projects[path] for path in build_projects),
        "defaultBuildDependencyClosure":sorted(projects[path] for path in closure),
        "limitations":["An explicitly unrecovered body is a declaration reference, not recovered game logic.",
            "Preserved abstract/runtime/PInvoke declarations are method declarations, not reconstructed implementations.",
            "Generator ownership hashes protect publication boundaries; reviewed and mixed protected files are intentionally outside generator ownership.",
            "Field/property/event inventory counts identify the original metadata surface; this audit does not prove every declaration semantic or original behavior.",
            "Primary/auxiliary marker views may repeat the same original method and never increase original or recovered member counts.",
            "Mixed reviewed member bodies have their own evidence/status and do not make their enclosing type or assembly fully recovered."]}


def main():
    parser=argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output",type=Path)
    args=parser.parse_args()
    root=Path(__file__).resolve().parent.parent
    output=args.output or root/"evidence/source-workspace.json"
    validate_output(output,[root/"src/manifest.json",root/"src/.generation-ledger.json",root/"GameAssembly.sln",Path(__file__)])
    report=inspect(root)
    output.parent.mkdir(parents=True,exist_ok=True)
    output.write_text(json.dumps(report,indent=2)+"\n",encoding="utf-8")
    print(json.dumps(report["summary"],indent=2))


if __name__=="__main__":main()

"""Merge verified RenderStack slices without rewriting older recovery evidence.

Only concrete members explicitly listed in managed-verified, artifact-bound
proofs are promoted. Whole-type and whole-assembly completion are not inferred.
Run after the slice verifiers, then run check_source_workspace.py independently.
"""
from __future__ import annotations

import argparse
from collections import Counter, defaultdict
from copy import deepcopy
import hashlib
import json
from pathlib import Path

from check_source_workspace import bounded_file, inspect_method_states, marker_views, normalized_token

ROOT = Path(__file__).resolve().parent.parent
ASSEMBLY = "RenderStack"
IMAGE = ASSEMBLY + ".dll"


def read(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def encoded(value):
    return (json.dumps(value, indent=2) + "\n").encode("utf-8")


def encoded_for(path, value):
    """Retain exact-file ownership conventions, including CRLF and UTF-8 BOM."""
    existing = path.read_bytes()
    data = encoded(value)
    if b"\r\n" in existing:
        data = data.replace(b"\n", b"\r\n")
    if existing.startswith(b"\xef\xbb\xbf"):
        data = b"\xef\xbb\xbf" + data
    return data


def fingerprint(root, path):
    data = path.read_bytes()
    return {"path": path.relative_to(root).as_posix(), "sha256": hashlib.sha256(data).hexdigest(), "sizeBytes": len(data)}


def collect_methods(root, proof_paths, target_sha256):
    """Reject overlaps and proof identities before preparing any shared writes."""
    methods = {}
    proofs = []
    for relative in proof_paths:
        path = bounded_file(root, relative)
        proof = read(path)
        if proof.get("assembly") != ASSEMBLY or proof.get("status") != "managed-verified":
            raise ValueError(f"slice is not managed-verified RenderStack evidence: {relative}")
        if proof.get("binary", {}).get("sha256") != target_sha256:
            raise ValueError(f"slice native target identity differs: {relative}")
        for source_record in proof.get("sourceFiles", []) + proof.get("sources", []):
            if not isinstance(source_record, dict):
                continue
            relative_source = source_record.get("sourceFile", source_record.get("file"))
            if not relative_source and source_record.get("path"):
                recorded_path = Path(source_record["path"]).resolve()
                source_root = (root / "src/RenderStack").resolve()
                if not recorded_path.is_relative_to(source_root):
                    raise ValueError("slice source identity is outside RenderStack")
                relative_source = recorded_path.relative_to(source_root).as_posix()
            expected_hash = source_record.get("afterSha256", source_record.get("sha256"))
            if relative_source and expected_hash:
                current = bounded_file(root / "src/RenderStack", relative_source)
                if hashlib.sha256(current.read_bytes()).hexdigest() != expected_hash:
                    raise ValueError(f"slice source changed after verification: {relative_source}")
        rows = proof.get("methods", proof.get("reviewedMethods", []))
        if not rows:
            raise ValueError(f"slice has no reviewed concrete members: {relative}")
        proofs.append(fingerprint(root, path))
        for method in rows:
            token = normalized_token(method["originalToken"])
            if token in methods:
                raise ValueError(f"reviewed original member appears in multiple slices: {token}")
            source = method["sourceFile"].replace("\\", "/")
            if source.startswith("src/RenderStack/"):
                source = source.removeprefix("src/RenderStack/")
            bounded_file(root / "src/RenderStack", source)
            if method.get("abstract") or method.get("implementationKind") == "abstract-interface-declaration":
                raise ValueError(f"mixed body promotion cannot identify an abstract declaration: {token}")
            methods[token] = {**method, "originalToken": token,
                "dummyToken": normalized_token(method["dummyToken"]), "sourceFile": source,
                "proof": path.relative_to(root).as_posix()}
    return methods, proofs


def collect_complete_types(root, proof_paths, methods, mapping):
    """A complete type needs explicit contract proof and every original body."""
    type_map = None
    complete = {}
    for relative in proof_paths:
        proof = read(bounded_file(root, relative))
        for reviewed_type in proof.get("reviewedTypes", []):
            if proof.get("contractComparison", {}).get("status") != "passed":
                raise ValueError("whole-type claim lacks a passed declaration contract comparison")
            if type_map is None:
                type_map = {normalized_token(t["originalToken"]): t for t in
                    read(root / "src/RenderStack/.type-reference-map.json")["types"]}
            token = normalized_token(reviewed_type["originalTypeToken"])
            original = type_map.get(token)
            name = reviewed_type["declaringType"]
            if original is None or original["name"] != name or original["primarySourcePath"] != reviewed_type["sourceFile"]:
                raise ValueError(f"whole-type original contract identity differs: {name}")
            expected = {normalized_token(m["originalToken"]) for m in mapping["methods"] if m["declaringType"] == name}
            observed = {t for t, m in methods.items() if m["typeDefinitionIndex"] == reviewed_type["typeDefinitionIndex"]}
            if len(expected) != reviewed_type["methodCount"] or expected != observed:
                raise ValueError(f"whole-type claim does not cover every original method: {name}")
            index = reviewed_type["typeDefinitionIndex"]
            if index in complete:
                raise ValueError(f"duplicate complete reviewed type: {name}")
            complete[index] = {"image": IMAGE, "declaringType": name, "declaringTypeDefinitionIndex": index,
                "originalTypeToken": token, "status": "managed-verified", "implementationKind": "reconstructed-source",
                "source": "src/RenderStack/" + reviewed_type["sourceFile"], "fieldCount": reviewed_type["fieldCount"],
                "methodCount": reviewed_type["methodCount"], "wholeTypeReimplemented": True,
                "wholeAssemblyReimplemented": False, "clientVerified": False, "evidence": [relative]}
    return complete


def prepare(root, proof_paths):
    source = root / "src"
    status_path = source / ASSEMBLY / ".source-status.json"
    mapping_path = source / ASSEMBLY / ".unrecovered-methods.json"
    manifest_path = source / "manifest.json"
    ownership_path = source / ".generation-ledger.json"
    ledger_path = root / "evidence/member-ledger.json"
    status, mapping, manifest, ownership, ledger = [read(p) for p in
        (status_path, mapping_path, manifest_path, ownership_path, ledger_path)]
    methods, proofs = collect_methods(root, proof_paths, ledger["targetSha256"])
    complete_types = collect_complete_types(root, proof_paths, methods, mapping)
    previous = status.get("reviewedMembers", {})
    # Re-running a final frozen set is safe; dropping previously reviewed
    # members would turn implemented source back into an unknown declaration.
    if set(previous) - set(methods):
        raise ValueError("proof list omits previously reviewed RenderStack members")
    maps = {normalized_token(m["originalToken"]): m for m in mapping["methods"]}
    reviewed = {}
    protected = set(status.get("protectedFiles", []))
    records = []
    for token, method in sorted(methods.items()):
        row = maps.get(token)
        if row is None or normalized_token(row["dummyToken"]) != method["dummyToken"]:
            raise ValueError(f"original/dummy member mapping differs: {token}")
        if row["status"] not in {"unrecovered-explicit-throw", "managed-verified"}:
            raise ValueError(f"member is not an unresolved/reviewed concrete body: {token}")
        if method["sourceFile"] not in row["sourceFiles"]:
            raise ValueError(f"proof source differs from declaration map: {token}")
        declared_owner = row["declaringType"]
        if method["declaringType"] != declared_owner and method["declaringType"].lstrip(".") != declared_owner.rsplit("/", 1)[-1]:
            raise ValueError(f"proof declaring type differs from declaration map: {token}")
        evidence = [method["proof"]]
        reviewed[token] = {"dummyToken": method["dummyToken"], "sourceFile": method["sourceFile"],
            "evidence": evidence, "status": "managed-verified"}
        protected.add(method["sourceFile"])
        row.update({"status": "managed-verified", "evidence": evidence})
        native_rvas = method.get("nativeRvas", [])
        if method.get("nativeRva"):
            native_rvas = list(dict.fromkeys(native_rvas + [method["nativeRva"]]))
        if method.get("nativeBodies"):
            native_rvas = list(dict.fromkeys(native_rvas + [b["rva"] for b in method["nativeBodies"]]))
        body = method.get("body", method.get("statement"))
        record = {"image": IMAGE, "declaringType": declared_owner,
            "declaringTypeDefinitionIndex": method["typeDefinitionIndex"],
            "signature": method.get("signature", method.get("method")),
            "methodIndex": method["methodIndex"], "originalMethodToken": token,
            "declarationDummyToken": method["dummyToken"], "originalNativeRvas": native_rvas,
            "status": "managed-verified", "implementationKind": "reviewed-concrete-method",
            "source": "src/RenderStack/" + method["sourceFile"],
            "sourceProject": "src/RenderStack/RenderStack.csproj", "coverage": "partial-method-only",
            "wholeDeclaringTypeReimplemented": False, "wholeAssemblyReimplemented": False,
            "evidence": evidence, "verification": {"nativeReviewed": True, "implemented": True,
                "bodyRequired": True, "managedVerified": True, "il2cppVerified": False,
                "clientVerified": False, "originalNativeExecuted": False,
                "verificationScope": "Selected actual source executes in focused managed verifiers; original native code and the complete RenderStack project are not executed."},
            "bodyEvidence": {"report": method["proof"], "originalToken": token}}
        if body:
            record["managedBody"] = body
        if method.get("behavior"):
            record["behavior"] = method["behavior"]
        if method.get("bytesHex"):
            record["nativeBodySha256"] = hashlib.sha256(bytes.fromhex(method["bytesHex"])).hexdigest()
        if method.get("pattern"):
            record["nativePattern"] = method["pattern"]["kind"]
        if method["typeDefinitionIndex"] in complete_types:
            record.update({"coverage": "complete-type", "wholeDeclaringTypeReimplemented": True})
        records.append(record)
    status.update({"role": "mixed", "status": "partially-reviewed", "recoveryStatus": "partially-reviewed",
        "defaultSolutionBuild": False, "protectedFiles": sorted(protected), "reviewedMembers": reviewed})
    status["limitations"][0] = "Selected reviewedMembers have artifact-bound reimplemented bodies and focused managed checks; remaining UNRECOVERED markers denote unresolved behavior."
    remaining = sum(m["status"] == "unrecovered-explicit-throw" for m in mapping["methods"])
    status["coverage"].update({"verifiedUnrecoveredMethodMarkers": remaining, "reviewedMemberCount": len(reviewed),
        "fullyReviewedTypeCount": len(complete_types)})
    primary, auxiliary, _ = marker_views(source / ASSEMBLY)
    inspect_method_states(status, mapping, primary, auxiliary)
    manifest["projects"] = [deepcopy(status) if p["assembly"] == ASSEMBLY else p for p in manifest["projects"]]
    roles = Counter(p["role"] for p in manifest["projects"])
    manifest.update({"reviewedProjectCount": roles["reviewed"], "mixedProjectCount": roles["mixed"],
        "declarationProjectCount": roles["declaration"], "unrecoveredProjectCount": roles["mixed"] + roles["declaration"]})
    old_count = len(previous)
    delta = len(reviewed) - old_count
    manifest["counts"]["reviewedMemberMethods"] += delta
    manifest["counts"]["explicitUnrecoveredMethods"] -= delta
    ledger["records"] = [r for r in ledger["records"] if r["image"] != IMAGE] + list(complete_types.values()) + records
    groups = defaultdict(list)
    for row in records:
        groups[row["declaringTypeDefinitionIndex"]].append(row)
    partial_types = [{"image": IMAGE, "declaringType": rows[0]["declaringType"],
        "declaringTypeDefinitionIndex": index, "source": rows[0]["source"],
        "reviewedMethodBodies": len(rows), "wholeTypeReimplemented": False}
        for index, rows in sorted(groups.items()) if index not in complete_types]
    ledger["partialTypeCoverage"] = [r for r in ledger["partialTypeCoverage"] if r["image"] != IMAGE] + partial_types
    ledger["reviewedTypesInMixedAssemblies"] = [r for r in ledger.get("reviewedTypesInMixedAssemblies", [])
        if r["image"] != IMAGE] + list(complete_types.values())
    ledger["partialAssemblies"] = [a for a in ledger["partialAssemblies"] if a["image"] != IMAGE] + [{
        "image": IMAGE, "sourceProject": status["projectPath"], "role": "mixed", "status": "partially-managed-verified",
        "originalTypeDefinitions": status["originalCounts"]["types"],
        "originalMethodDefinitions": status["originalCounts"]["methods"],
        "reviewedConcreteMethodBodies": len(records), "affectedPartialTypes": len(partial_types), "fullyRecoveredTypes": len(complete_types),
        "remainingExplicitUnrecoveredBodies": remaining, "preservedDeclarationMethods": status["counts"]["preservedDeclarations"],
        "wholeAssemblyImplementationComplete": False, "wholeAssemblyClientVerified": False,
        "evidence": [p["path"] for p in proofs]}]
    concrete_records = [r for r in ledger["records"] if r.get("originalMethodToken") and r.get("verification", {}).get("implemented")]
    method_records = [r for r in ledger["records"] if r.get("originalMethodToken")]
    identities = [(r["image"], normalized_token(r["originalMethodToken"])) for r in method_records]
    if len(identities) != len(set(identities)):
        raise ValueError("duplicate original method in member ledger")
    totals = ledger["coverageTotals"]
    mixed_count = manifest["counts"]["reviewedMemberMethods"]
    type_records = [r for r in ledger["records"] if not r.get("originalMethodToken")]
    mixed_type_records = ledger["reviewedTypesInMixedAssemblies"]
    totals.update({"coveredOriginalMethodDefinitions": len(method_records), "coveredConcreteMethodDefinitions": len(concrete_records),
        "partiallyReviewedAssemblies": roles["mixed"], "partialTypeDefinitionsWithReviewedMethods": len(ledger["partialTypeCoverage"]),
        "partialReviewedConcreteMethodDefinitions": mixed_count, "reviewedConcreteMethodsInMixedAssemblies": mixed_count,
        "gameSourceAssembliesWithoutReviewedMembers": roles["declaration"],
        "allMetadataImagesWithoutReviewedSourceMembers": totals["externalDllDependencies"] + roles["declaration"],
        "remainingExplicitUnrecoveredSourceMethods": manifest["counts"]["explicitUnrecoveredMethods"],
        "coveredOriginalTypeDefinitions": len(type_records), "allFullyReviewedOriginalTypeDefinitions": len(type_records),
        "authoredSourceTypeDefinitions": sum(r.get("implementationKind") != "compiler-generated" for r in type_records),
        "coveredOriginalFields": sum(r["fieldCount"] for r in type_records),
        "fullyReviewedMixedTypeDefinitions": len(mixed_type_records),
        "fullyReviewedMixedTypeFields": sum(r["fieldCount"] for r in mixed_type_records)})
    ledger["coverageScope"] = ("Game code source only: 39 selected game/support assembly projects and 118 external DLL dependencies. "
        f"Nine assemblies are fully reviewed. Assembly-CSharp and RenderStack are mixed; RenderStack has {len(records)} reviewed concrete bodies "
        f"across {len(groups)} types, including {len(complete_types)} complete types with independent declaration contracts. "
        "Other mixed types and the complete assemblies remain unresolved. External dependency implementations are referenced.")
    proof_names = {p["path"] for p in proofs}
    ledger["sourceCoverageInputs"] = [p for p in ledger["sourceCoverageInputs"] if p["path"] not in proof_names] + proofs
    ledger["partialAssemblyUpdateTool"] = fingerprint(root, root / "tools/update_renderstack_coverage.py")
    ledger["batchProofs"].update({"renderStackReviewedBodies": len(records), "renderStackOriginalMethods": status["originalCounts"]["methods"],
        "renderStackRemainingUnknownBodies": remaining, "renderStackPreservedDeclarations": status["counts"]["preservedDeclarations"],
        "sourceMethodPartition": {"reviewed": len(method_records), "explicitUnknown": manifest["counts"]["explicitUnrecoveredMethods"],
            "preservedUnreviewedDeclarations": manifest["counts"]["preservedDeclarationMethods"],
            "total": manifest["counts"]["nativeMethodsRepresented"]}})
    for relative in protected | {".source-status.json"}:
        ownership["files"].pop("RenderStack/" + relative, None)
    ownership["files"]["RenderStack/.unrecovered-methods.json"] = hashlib.sha256(encoded_for(mapping_path, mapping)).hexdigest()
    ownership["files"]["manifest.json"] = hashlib.sha256(encoded_for(manifest_path, manifest)).hexdigest()
    writes = {status_path: status, mapping_path: mapping, manifest_path: manifest, ownership_path: ownership, ledger_path: ledger}
    return writes, {"assembly": ASSEMBLY, "reviewedConcreteBodies": len(reviewed), "remainingUnknownBodies": remaining,
        "preservedDeclarations": status["counts"]["preservedDeclarations"], "affectedTypes": len(groups), "protectedFiles": len(protected),
        "fullyReviewedTypes": len(complete_types), "sourceMethodPartition": ledger["batchProofs"]["sourceMethodPartition"]}


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--proof", action="append", required=True, help="Repository-relative managed-verified slice evidence; repeat for all current slices.")
    parser.add_argument("--apply", action="store_true", help="Publish the validated shared coverage state.")
    args = parser.parse_args()
    writes, summary = prepare(ROOT, args.proof)
    if args.apply:
        for path, value in writes.items():
            path.write_bytes(encoded_for(path, value))
    print(json.dumps({"applied": args.apply, **summary}))


if __name__ == "__main__":
    main()

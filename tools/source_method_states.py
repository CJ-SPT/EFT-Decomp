"""Resolve original method identities and count source marker views."""
from collections import Counter
from pathlib import Path
import re

MARKER = re.compile(r'UNRECOVERED IL2CPP BODY dummyToken=(0x[0-9A-Fa-f]+)')
REVIEWED_STATES = {"native-reviewed", "implemented", "managed-verified", "IL2cpp-verified", "il2cpp-verified"}
AUXILIARY = {"_ExplicitMembers", "_ExplicitTypes", "_MetadataOnlyIL"}


def normalized_token(value):
    return f"0x{int(value, 16):08X}"


def bounded_file(directory, relative):
    path = (directory / relative).resolve()
    if not path.is_relative_to(directory.resolve()) or not path.is_file():
        raise ValueError(f"missing/outside source file: {relative}")
    return path


def is_auxiliary(relative):
    return bool(set(Path(relative).parts) & AUXILIARY)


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

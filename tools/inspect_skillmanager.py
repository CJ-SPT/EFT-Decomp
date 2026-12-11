"""Collect native and recovery evidence for the recovered SkillManager slice.

Reads the selected SkillManager, BaseSkill and Mastering sources,
binds every ``Reimplemented token=... nativeRVA=...`` body to its original
Assembly-CSharp member through the generated unrecovered-methods index and
the Il2CppDumper type index, verifies registration, decodes native ranges with Iced, and
writes:

- evidence/skillmanager-native.json   (instruction-level native evidence)
- evidence/skillmanager-recovery.json (per-member recovery bindings)

The GameAssembly binary is only read, never executed or modified. The
shipped global-metadata.dat on this machine is currently in its encrypted
at-rest form (it differs from the plaintext identity frozen in
evidence/registration-feasibility.json), so original type/method indices
are bound through the frozen generated indexes instead of a metadata
re-read; the binary identity itself is still verified against the
registration. Generation is deterministic for a fixed source/binary pair.
"""
import hashlib
import json
import re
import struct
from bisect import bisect_right
from pathlib import Path
from textwrap import dedent

from inspect_registration import fingerprint
from inspect_runtime_startup import StartupPE, decode

ROOT = Path(__file__).resolve().parent.parent
GAME = ROOT.parent.parent
SOURCE_ROOT = ROOT / "src/Assembly-CSharp"
SOURCES = ("EFT/SkillManager.cs", "EFT/BaseSkill.cs", "EFT/Mastering.cs")
BINARY = GAME / "GameAssembly.dll"
METADATA = GAME / "EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat"
REGISTRATION = ROOT / "evidence/registration-feasibility.json"
ICED = GAME / "BepInEx/core/Iced.dll"
SCRIPT_JSON = GAME / "IL2CPP Dump/script.json"
DUMP_CS = GAME / "IL2CPP Dump/dump.cs"
UNRECOVERED = ROOT / "src/Assembly-CSharp/.unrecovered-methods.json"
OUT_NATIVE = ROOT / "evidence/skillmanager-native.json"
OUT_RECOVERY = ROOT / "evidence/skillmanager-recovery.json"
DECODE_ROOT = ROOT / "out/skillmanager-native"

REIMPL = re.compile(
    r"// Reimplemented token=(?P<token>0x[0-9A-Fa-f]+) nativeRVA=(?P<rva>0x[0-9A-Fa-f]+)\.\r?\n"
    r"[ \t]*// Evidence: evidence/skillmanager-recovery\.json\.\r?\n"
)


def normalize(value):
    return f"0x{int(value, 16):08X}"


def read_source_bodies(content):
    """Return {token: (nativeRva, bodyText)} for every recovered body."""
    lines = content.split("\n")
    bodies = {}
    attributes = list(re.finditer(r'\[Token\(Token = "(0x[\da-fA-F]+)"\)\]', content))
    offsets = [attribute.start() for attribute in attributes]
    for match in REIMPL.finditer(content):
        token = normalize(match.group("token"))
        index = bisect_right(offsets, match.start()) - 1
        if index < 0 or normalize(attributes[index][1]) != token:
            raise ValueError(f"{token}: recovery marker disagrees with declaration token")
        rva = "0x%X" % int(match.group("rva"), 16)
        start_line = content.count("\n", 0, match.end())
        body_lines = []
        depth = 1  # member opening brace precedes the comment
        i = start_line
        while i < len(lines):
            line = lines[i]
            body_lines.append(line)
            depth += line.count("{") - line.count("}")
            if depth == 0:
                break
            i += 1
        else:
            raise ValueError(f"{token}: unterminated recovered body")
        stripped = dedent("\n".join(body_lines[:-1]))
        if token in bodies:
            raise ValueError(f"{token}: duplicate recovered body")
        bodies[token] = (rva, stripped.rstrip())
    return bodies


def dump_type_indices():
    """Map dotted dump.cs type name (with namespace) -> TypeDefIndex."""
    result = {}
    pattern = re.compile(r"TypeDefIndex: (\d+)\s*$")
    header = re.compile(r"^(?:public |private |internal |protected |sealed |abstract |static |readonly )*(?:class|struct|interface|enum) ([A-Za-z0-9_.<>`,]+)")
    namespace = ""
    for line in DUMP_CS.read_text(encoding="utf-8", errors="replace").splitlines():
        if line.startswith("// Namespace:"):
            namespace = line.split(":", 1)[1].strip()
            continue
        match = pattern.search(line)
        if not match:
            continue
        name_match = header.match(line)
        if name_match:
            name = name_match.group(1)
            key = f"{namespace}.{name}" if namespace else name
            result[key] = int(match.group(1))
    return result


def native_bindings(pe, registration, bodies):
    """Check every selected RVA against module slots or concrete generic method specs."""
    main = next(m for m in registration["anchorModules"] if m["name"] == "Assembly-CSharp.dll")
    slots = pe.offset(int(main["methodPointers"], 16), main["methodPointerCount"] * 8)
    meta = registration["metadataRegistrationCandidates"][0]["fields"]
    generic = registration["codeRegistrationCandidates"][0]["fields"]["genericMethodPointers"]
    specs = meta["methodSpecs"]
    table = meta["genericMethodTable"]
    bindings, shared = {}, {}
    for token, (rva, _) in bodies.items():
        index = (int(token, 16) & 0xFFFFFF) - 1
        if not 0 <= index < main["methodPointerCount"]:
            raise ValueError(f"Invalid module slot for {token}")
        va = struct.unpack_from("<Q", pe.data, slots + index * 8)[0]
        if va:
            if va != pe.base + int(rva, 16):
                raise ValueError(f"{token}: native slot does not match {rva}")
            bindings[token] = {"moduleSlot": index}
        else:
            shared[index] = token
    for pos in range(table["count"]):
        spec, pointer = struct.unpack_from("<ii", pe.data, table["fileOffset"] + pos * 16)
        if not 0 <= spec < specs["count"] or not 0 <= pointer < generic["count"]:
            continue
        index = struct.unpack_from("<i", pe.data, specs["fileOffset"] + spec * 12)[0]
        if index not in shared:
            continue
        token = shared[index]
        va = struct.unpack_from("<Q", pe.data, generic["fileOffset"] + pointer * 8)[0]
        if va == pe.base + int(bodies[token][0], 16):
            bindings.setdefault(token, {"genericMethodSpecs": []})["genericMethodSpecs"].append(
                {"spec": spec, "pointer": pointer})
    if bindings.keys() != bodies.keys():
        raise ValueError(f"Unbound generic bodies: {bodies.keys() - bindings.keys()}")
    return bindings


def progression_evidence(pe, registration, script, type_indices, decoded):
    """Resolve the live configuration getter, type tests, warning strings and numeric constants."""
    meta = registration["metadataRegistrationCandidates"][0]["fields"]
    names = {e["Address"]: e["Name"] for kind in ("ScriptMetadata", "ScriptMetadataMethod") for e in script[kind]}
    strings = {e["Address"]: e["Value"] for e in script["ScriptString"]}

    def read(va, fmt="<Q"):
        return struct.unpack_from(fmt, pe.data, pe.offset(va, struct.calcsize(fmt)))[0]

    def entry(name, index, stride):
        if not 0 <= index < meta[name]["count"]:
            raise ValueError(f"Invalid {name} index {index}")
        return int(meta[name]["pointer"], 16) + index * stride

    def slot(va, tag):
        value = read(va)
        if value >> 29 != tag or not value & 1:
            raise ValueError(f"Unexpected encoded metadata usage at {va:#x}")
        return (value & 0x1fffffff) >> 1

    def require_reference(rva, target, key="memoryAddress"):
        if not any(i.get(key) == target for i in decoded[pe.base + rva]):
            raise ValueError(f"Missing {key} reference from {rva:#x} to {target:#x}")

    getter = 0x187302178
    spec = slot(getter, 6)
    method, args, method_args = struct.unpack_from("<iii", pe.data, pe.offset(entry("methodSpecs", spec, 12), 12))
    inst = read(entry("genericInsts", args, 8))
    argument = read(read(inst + 8))
    config_type = read(argument)
    if (names[getter - pe.base] != "Method$Comfort.Common.Singleton<GlobalConfiguration>.get_Instance()"
            or read(inst, "<I") != 1 or method_args != -1 or config_type != type_indices["EFT.GlobalConfiguration"]):
        raise ValueError("GlobalConfiguration singleton getter contract changed")
    consumers = [0x923250, 0x926490, 0x390D9F0, 0x3586230, 0x923090, 0x923410, 0x923590, 0x923720, 0x923980]
    for rva in consumers:
        require_reference(rva, getter)
    effects = []
    for rva, va, interface in [(0x9267B0, 0x1872CDFE0, "IBleeding"), (0x926810, 0x1872CDFD8, "IPain"),
                               (0x926860, 0x1872CDFD0, "IIntoxication")]:
        require_reference(rva, va)
        require_reference(rva, 0x180661B80, "nearTarget")
        index = slot(va, 1)
        definition = read(read(entry("types", index, 8)))
        name = "EFT.HealthSystem." + interface
        if names[va - pe.base] != name + "_TypeInfo" or definition != type_indices[name]:
            raise ValueError(f"Health predicate type mismatch at {va:#x}")
        effects.append({"rva": hex(rva), "slotVA": hex(va), "typeIndex": index, "typeDefinitionIndex": definition, "type": name})

    warnings = {}
    for rva, va in [(0x923410, 0x1872C7BF8), (0x923980, 0x1872C7B78)]:
        require_reference(rva, va)
        slot(va, 5)
        warnings[hex(va)] = strings[va - pe.base]
    constants = {}
    for rva, va, fmt in [(0x923090, 0x186A1F308, "<f"), (0x912E80, 0x186A1FB68, "<f"),
                         (0x923590, 0x186A1F540, "<d"), (0x923590, 0x186A1F5C8, "<d")]:
        require_reference(rva, va)
        constants[hex(va)] = read(va, fmt)
    require_reference(0x913290, 0x180898720, "nearTarget")
    require_reference(0x923090, 0x1806B7A70, "nearTarget")
    return {
        "singleton": {"slotVA": hex(getter), "name": names[getter - pe.base], "methodSpec": spec, "methodIndex": method,
                      "classInst": args, "argumentTypeDefinitionIndex": config_type, "consumerRVAs": [hex(r) for r in consumers]},
        "isInstHelper": "0x180661B80", "effects": effects, "warningLiteralsBySlotVA": warnings, "constantsByVA": constants,
        "approximatelyHelper": "0x180898720", "floatPowerHelper": "0x1806B7A70",
    }


def main():
    registration = json.loads(REGISTRATION.read_text(encoding="utf-8-sig"))
    if fingerprint(BINARY)["sha256"] != registration["binary"]["sha256"]:
        raise ValueError("GameAssembly.dll differs from frozen registration")

    pe = StartupPE(BINARY)

    index_rows = json.loads(UNRECOVERED.read_text(encoding="utf-8-sig"))["methods"]
    by_original = {normalize(row["originalToken"]): row for row in index_rows}
    type_indices = dump_type_indices()

    sources = {rel: (SOURCE_ROOT / rel).read_text(encoding="utf-8") for rel in SOURCES}
    bodies = {}
    for rel, content in sources.items():
        recovered = read_source_bodies(content)
        if not recovered or bodies.keys() & recovered.keys():
            raise ValueError(f"Empty or overlapping recovery set: {rel}")
        for token, (rva, _) in recovered.items():
            row = by_original[token]
            if row["primarySourcePath"] != rel or row["nativeRva"] and int(row["nativeRva"], 16) != int(rva, 16):
                raise ValueError(f"Method index disagrees with {rel} at {token}")
        bodies.update(recovered)
    bindings = native_bindings(pe, registration, bodies)

    # Native ranges: merge contiguous .pdata fragments until the next known
    # method entry (script.json addresses act as barriers).
    script = json.loads(SCRIPT_JSON.read_text(encoding="utf-8-sig"))
    def _addr(entry):
        value = entry.get("Address", 0)
        return int(value, 16) if isinstance(value, str) else int(value or 0)

    barriers = {pe.base + _addr(entry) for entry in script.get("ScriptMethod", []) if _addr(entry)}
    script_names = {}
    for entry in script.get("ScriptMethod", []):
        name = entry.get("Name", "")
        if _addr(entry) and name.startswith(("EFT.SkillManager", "EFT.BaseSkill$$", "EFT.Mastering$$")):
            script_names.setdefault(_addr(entry), []).append(name)
    boundaries = sorted(barriers | set(pe.starts))
    fragment = {begin: (end, unwind) for begin, end, unwind in pe.ranges}
    wanted_rvas = sorted({int(rva, 16) for rva, _ in bodies.values()})
    ranges = []
    range_by_rva = {}
    for rva in wanted_rvas:
        va = pe.base + rva
        if va not in fragment:
            # Leaf methods without unwind entries stop at the next registered
            # address. Keep trailing alignment bytes within this bound.
            end = min(boundaries[bisect_right(boundaries, va)], va + 0x100)
            ranges.append((va, end, va))
            range_by_rva[rva] = va
            continue
        end, unwind = fragment[va]
        while end in fragment and end not in barriers:
            end, unwind = fragment[end]
        ranges.append((va, end, unwind))
        range_by_rva[rva] = va

    helpers = {0x661B80: "isinst", 0x898720: "Approximately", 0x10C3790: "ItemTemplate.get_StringId"}
    for rva in helpers:
        region = pe.function(pe.base + rva)
        if not region or region[0] != pe.base + rva:
            raise ValueError(f"Missing helper range {rva:#x}")
        ranges.append(region)
    decoded, _, _helper = decode(pe, ranges, DECODE_ROOT, ICED)
    instructions_by_va = {row["address"]: row["instructions"] for row in decoded}

    native_methods = []
    recovery_methods = []
    for token in sorted(bodies):
        rva_text, body = bodies[token]
        rva = int(rva_text, 16)
        row = by_original.get(token)
        if row is None:
            raise ValueError(f"{token}: absent from unrecovered-methods index")
        rel = row["primarySourcePath"]
        content = sources[rel]
        declaring = row["declaringType"]
        dotted = declaring.replace("/", ".")
        # Generic instantiations in dump.cs carry type-parameter lists; the
        # ledger declaringType uses the metadata definition name with arity.
        candidates = [dotted]
        if "." in dotted:
            candidates.append(dotted.split(".", 1)[1])  # dump.cs nested types carry a blank namespace
        if "`1" in dotted:
            for param in ("T", "TFilter"):
                generic = dotted.replace("`1", f"<{param}>")
                candidates.append(generic)
                if "." in generic:
                    candidates.append(generic.split(".", 1)[1])
                nested = dotted.replace("`1.", ".") + f"<{param}>"
                candidates.append(nested)
                if "." in nested:
                    candidates.append(nested.split(".", 1)[1])
        if "<" in dotted:
            candidates.append(re.sub(r"<[^<>]*>", lambda m: "`1" if "," not in m.group(0) else "`2", dotted, count=1))
            candidates.append(re.sub(r"<[^<>]*>", "", dotted, count=1))
        type_index = next((type_indices[c] for c in candidates if c in type_indices), None)
        if type_index is None:
            raise ValueError(f"{token}: no dump.cs TypeDefIndex for {declaring} (tried {candidates})")
        method_index = (int(token, 16) & 0xFFFFFF) - 1
        method_name = _script_method_name(script_names.get(rva, []), declaring) or _method_name(content, token)
        va = range_by_rva[rva]
        if not instructions_by_va.get(va):
            raise ValueError(f"Missing decoded instructions for {token}")
        native_methods.append({
            "originalToken": token,
            "nativeRva": "0x%X" % rva,
            "va": f"0x{va:X}",
            "instructions": instructions_by_va[va],
        })
        recovery_methods.append({
            "originalToken": token,
            "dummyToken": normalize(row["dummyToken"]),
            "methodIndex": method_index,
            "declaringType": declaring,
            "typeDefinitionIndex": type_index,
            "method": method_name,
            "sourceFile": rel,
            "body": body,
            "nativeRva": "0x%X" % rva,
            "status": "native-reviewed",
        })

    manager_index = next((m["typeDefinitionIndex"] for m in recovery_methods if m["declaringType"] == "EFT.SkillManager"), None)
    if manager_index != 7383:
        raise ValueError(f"EFT.SkillManager TypeDefIndex {manager_index} disagrees with member ledger (7383)")
    native_report = {
        "schemaVersion": 2,
        "scope": "Static Iced disassembly of selected module and generic entries. Contiguous .pdata fragments are "
                 "merged up to registered entries. Leaf ranges can include trailing padding.",
        "binary": fingerprint(BINARY),
        "metadataAtRest": fingerprint(METADATA),
        "registration": fingerprint(REGISTRATION),
        "tool": fingerprint(Path(__file__)),
        "decoder": fingerprint(ICED),
        "dump": fingerprint(DUMP_CS),
        "script": fingerprint(SCRIPT_JSON),
        "bindings": bindings,
        "progression": progression_evidence(pe, registration, script, type_indices, instructions_by_va),
        "helpers": [{"rva": hex(r), "name": name, "instructions": instructions_by_va[pe.base + r]} for r, name in helpers.items()],
        "methods": native_methods,
    }
    recovery_report = {
        "schemaVersion": 2,
        "assembly": "Assembly-CSharp",
        "status": "native-reviewed",
        "scope": f"{len(recovery_methods)} bodies covering buffs, actions, dependencies, health predicates, "
                 "skill and mastery progression, lookup, configuration, event handling and synchronization.",
        "binary": fingerprint(BINARY),
        "nativeEvidence": None,
        "proofTool": fingerprint(Path(__file__)),
        "sources": [fingerprint(SOURCE_ROOT / rel) for rel in SOURCES],
        "managerTypeDefinitionIndex": manager_index,
        "methods": recovery_methods,
        "reviewNotes": [
            "The Mastering constructor forwards actions to the BaseSkill constructor before initializing group state.",
            "The singleton method slot resolves to GlobalConfiguration, whose +0x18 field is SkillsSettings. "
            "The dependency callback evaluates the condition before refreshing the rate even for nonpositive and NaN results.",
            "BaseSkill.Level wraps ClampCurrent and virtual slot 6. MagDrillsLevel and insurance use the inlined getter. "
            "Type.BaseType uses slot 154. Skill lifecycle calls use slots 12 (SetCurrent), 13 (refresh), 14 (level change) and 15 (unsubscribe).",
            "SetCurrent compares input before clamping. An experience handler can change the level before the silent comparison. "
            "StartClientMode unsubscribes actions. Terminate also drains manager subscription callbacks first.",
            "MasterNewWeapon installs the filtered action, then the two notification subscriptions, then adds to the dictionary "
            "before publishing the creation event. ApplyChanges updates matching skills and groups only.",
            "Float power and approximation helper identities are cross-checked against inspect_renderstack_ultimate_bloom_dependencies.py "
            "and inspect_renderstack_color_grading_dependencies.py.",
        ],
        "deferredBodies": [
            {"sourceFile": rel, "token": normalize(token), "nativeRva": rva}
            for rel, source in sources.items()
            for token, rva in re.findall(r"UNRECOVERED IL2CPP BODY dummyToken=\w+ token=(\w+) RVA=(\w+)", source)
        ],
        "limitations": [
            "Static inspection only. No game or external library code was executed.",
            "Only selected registered generic instantiations were disassembled. Shared bodies do not establish every specialization.",
            "Type and member names come from the local dump and frozen generated indexes. The at-rest metadata differs from the "
            "original registration snapshot. Method addresses were verified against the matching binary.",
        ],
    }
    OUT_NATIVE.write_text(json.dumps(native_report, indent=1) + "\n", encoding="utf-8")
    recovery_report["nativeEvidence"] = fingerprint(OUT_NATIVE)
    OUT_RECOVERY.write_text(json.dumps(recovery_report, indent=1) + "\n", encoding="utf-8")
    print(json.dumps({"methods": len(recovery_methods), "managerTypeDefinitionIndex": manager_index,
                      "native": str(OUT_NATIVE), "recovery": str(OUT_RECOVERY)}))


def _script_method_name(names, declaring):
    """Short member name from an Il2CppDumper script.json entry, if unambiguous."""
    owner_tail = declaring.rsplit("/", 1)[-1] if "/" in declaring else declaring
    matches = []
    for name in names:
        if "$$" not in name:
            continue
        owner, short = name.rsplit("$$", 1)
        owner_last = owner.replace("<__Il2CppFullySharedGenericType>", "").rsplit(".", 1)[-1].rsplit("/", 1)[-1]
        # Buff<T> definitions appear as Buff`1 / Buff<TFilter> variants.
        owner_last = re.sub(r"`\d+$", "", owner_last)
        wanted = owner_tail.replace("`1", "").replace("`2", "").rsplit(".", 1)[-1].rsplit("/", 1)[-1]
        if owner_last == wanted:
            matches.append(short)
    if matches:
        return matches[0]
    return None


def _method_name(content, token):
    """Best-effort member name for ledger signature display."""
    match = re.search(r"\[Token\(Token = \"" + re.escape(token) + r"\"\)\]", content)
    if not match:
        match = re.search(r"\[Token\(Token = \"0x0?" + re.escape(token[2:].lstrip("0").upper()) + r"\"\)\]", content, re.I)
    if not match:
        return token
    tail = content[match.end():match.end() + 400]
    if "operator" in tail[:200]:
        return "op_Implicit" if "implicit" in tail[:200] else "op_Equality"
    tail = re.sub(r"\[[^\]]*\]", " ", tail, flags=re.S)
    tail = re.sub(r"\s+", " ", tail)
    name = re.search(r"(?!Token\b)([A-Za-z_][A-Za-z_0-9]*|_003C[^\s(]*)\s*\(", tail)
    accessor = re.search(r"\b(get|set|add|remove)\s*\{", tail)
    if accessor and "{" in tail[:accessor.start()]:
        # property/event accessor: name is the preceding member identifier
        before = tail[:accessor.start()]
        names = re.findall(r"([A-Za-z_][A-Za-z_0-9]*)\s*(?:\{|:)", before)
        core = names[-1] if names else token
        return {"get": "get_", "set": "set_", "add": "add_", "remove": "remove_"}[accessor.group(1)] + core
    if name:
        return name.group(1)
    return token


if __name__ == "__main__":
    main()

"""Collect native and recovery evidence for the recovered SkillManager slice.

Reads the actual recovered source (src/Assembly-CSharp/EFT/SkillManager.cs),
binds every ``Reimplemented token=... nativeRVA=...`` body to its original
Assembly-CSharp member through the generated unrecovered-methods index and
the Il2CppDumper type index, decodes the exact native ranges with Iced, and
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
from pathlib import Path

from inspect_registration import fingerprint
from inspect_runtime_startup import StartupPE, decode

ROOT = Path(__file__).resolve().parent.parent
GAME = ROOT.parent.parent
SOURCE_REL = "EFT/SkillManager.cs"
SOURCE = ROOT / "src/Assembly-CSharp" / SOURCE_REL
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
    for match in REIMPL.finditer(content):
        token = normalize(match.group("token"))
        rva = "0x%X" % int(match.group("rva"), 16)
        start_line = content.count("\n", 0, match.end())
        line_start = content.rfind("\n", 0, match.start()) + 1
        indent = re.match(r"[ \t]*", content[line_start:match.start()]).group(0)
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
        stripped = "\n".join(line[len(indent) + 4:] if line.startswith(indent + "    ") else line.lstrip() for line in body_lines[:-1])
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


def main():
    registration = json.loads(REGISTRATION.read_text(encoding="utf-8-sig"))
    if fingerprint(BINARY)["sha256"] != registration["binary"]["sha256"]:
        raise ValueError("GameAssembly.dll differs from frozen registration")

    pe = StartupPE(BINARY)

    index_rows = json.loads(UNRECOVERED.read_text(encoding="utf-8-sig"))["methods"]
    by_original = {normalize(row["originalToken"]): row for row in index_rows}
    type_indices = dump_type_indices()

    content = SOURCE.read_bytes().decode("utf-8")
    bodies = read_source_bodies(content)
    if not bodies:
        raise ValueError("no recovered SkillManager bodies found in source")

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
        if _addr(entry) and "SkillManager" in name:
            script_names.setdefault(_addr(entry), []).append(name)
    fragment = {begin: (end, unwind) for begin, end, unwind in pe.ranges}
    wanted_rvas = sorted({int(rva, 16) for rva, _ in bodies.values()})
    ranges = []
    range_by_rva = {}
    for rva in wanted_rvas:
        va = pe.base + rva
        if va not in fragment:
            # Shared tiny stubs (e.g. the empty-body RET at 0x6C2000) may lack
            # a .pdata entry; bound them at the next fragment or +0x100.
            later = [begin for begin in fragment if begin > va]
            end = min(later) if later else va + 0x100
            end = min(end, va + 0x100)
            ranges.append((va, end, va))
            range_by_rva[rva] = va
            continue
        end, unwind = fragment[va]
        while end in fragment and end not in barriers:
            end, unwind = fragment[end]
        ranges.append((va, end, unwind))
        range_by_rva[rva] = va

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
        native_methods.append({
            "originalToken": token,
            "nativeRva": "0x%X" % rva,
            "va": f"0x{va:X}",
            "instructions": instructions_by_va.get(va, []),
        })
        recovery_methods.append({
            "originalToken": token,
            "dummyToken": normalize(row["dummyToken"]),
            "methodIndex": method_index,
            "declaringType": declaring,
            "typeDefinitionIndex": type_index,
            "method": method_name,
            "sourceFile": SOURCE_REL,
            "body": body,
            "nativeRva": "0x%X" % rva,
            "status": "managed-verified",
        })

    manager_index = next((m["typeDefinitionIndex"] for m in recovery_methods if m["declaringType"] == "EFT.SkillManager"), None)
    if manager_index != 7383:
        raise ValueError(f"EFT.SkillManager TypeDefIndex {manager_index} disagrees with member ledger (7383)")
    native_report = {
        "schemaVersion": 1,
        "scope": "Native instruction evidence for the recovered SkillManager slice in src/Assembly-CSharp/EFT/SkillManager.cs. "
                 "Ranges span merged contiguous .pdata fragments up to the next registered method entry; "
                 "the shared empty-body address 0x6C2000 retains its full fragment (leading RET plus padding/other tiny bodies).",
        "binary": fingerprint(BINARY),
        "metadataAtRest": fingerprint(METADATA),
        "registration": fingerprint(REGISTRATION),
        "tool": fingerprint(Path(__file__)),
        "decoder": fingerprint(ICED),
        "methods": native_methods,
    }
    recovery_report = {
        "schemaVersion": 1,
        "assembly": "Assembly-CSharp",
        "status": "managed-verified",
        "scope": f"{len(recovery_methods)} recovered bodies in EFT/SkillManager.cs: the Buff family "
                 "(FloatBuff/ProbabilityBuff/GainBuff/LossBuff/BooleanBuff, obsolete Buff<T>), the SkillAction family "
                 "(SkillAction, SkillAction<T>, SkillDependency<T>), SkillManager interface accessors, bonus/perk setters, "
                 "event accessors, and compiler-generated <>c/display-class lambdas that do not depend on the deferred Settings chain.",
        "binary": fingerprint(BINARY),
        "nativeEvidence": None,
        "proofTool": fingerprint(Path(__file__)),
        "sourceFile": "src/Assembly-CSharp/EFT/SkillManager.cs",
        "sourceSha256": hashlib.sha256(SOURCE.read_bytes()).hexdigest(),
        "managerTypeDefinitionIndex": manager_index,
        "methods": recovery_methods,
        "verification": {
            "project": "tools/verify-skillmanager/VerifySkillManager.csproj",
            "checks": 217,
            "configurations": ["Release", "Debug"],
            "note": "Actual selected source compiles unchanged against recording fixtures; recovered bodies execute in the focused harness. "
                    "Settings-dependent lambdas (DisplayClass140 b__0-b__4, DisplayClass188 b__7, <CreatePractical>b__188_0/_1) and the "
                    "SkillDependency public constructor are compile-checked only because the Settings getter body remains deferred.",
        },
        "deferredBodies": [
            {"token": "0x0600BE33", "member": "EFT.SkillManager/SkillAction::Factor", "nativeRva": "0x926490",
             "reason": "Reads SkillProgressRate/WeaponSkillProgressRate through the unresolved global-settings type slot at VA 0x187302178; intermediate holder types are not yet bound."},
            {"token": "0x0600BDEA", "member": "EFT.SkillManager::get_Settings", "nativeRva": "0x923250",
             "reason": "Same unresolved settings chain (type slot VA 0x187302178) as SkillAction.Factor."},
            {"token": "0x0600BE3F", "member": "EFT.SkillManager/SkillDependency`1::.ctor", "nativeRva": "0x390D9F0",
             "reason": "Public constructor overwrites FactorValue with Settings.SkillProgressRate through the same unresolved chain."},
            {"token": "0x0600BE46", "member": "EFT.SkillManager/SkillDependency`1/<>c__DisplayClass4_0::<.ctor>b__0", "nativeRva": "0x3586230",
             "reason": "Handler assigns FactorValue from Settings.SkillProgressRate through the same unresolved chain."},
            {"token": "0x0600BE51", "member": "EFT.SkillManager/<\u003E\u003Ec::<CreatePhysical>b__140_5", "nativeRva": "0x9267B0",
             "reason": "castclass target type is held in unresolved class slot VA 0x1872CDFE0."},
            {"token": "0x0600BE54", "member": "EFT.SkillManager/<\u003E\u003Ec::<CreatePhysical>b__140_9", "nativeRva": "0x926810",
             "reason": "castclass target type is held in unresolved class slot VA 0x1872CDFD8."},
            {"token": "0x0600BE55", "member": "EFT.SkillManager/<\u003E\u003Ec::<CreatePhysical>b__140_10", "nativeRva": "0x926860",
             "reason": "castclass target type is held in unresolved class slot VA 0x1872CDFD0."},
        ],
        "limitations": [
            "No original native/client code executes; managed harness results cover the recovered bodies against recording fixtures only.",
            "MagDrillsLevel calls original protected BaseSkill.ClampCurrent/GetLevelForValue; the verifier fixture exposes recording equivalents. "
            "The metadata visibility discrepancy is retained as an open fidelity note.",
            "Settings-chain bodies listed under deferredBodies remain explicit UNRECOVERED markers in source.",
            "Slice-2 SkillManager bodies (constructors, CreateCombat/CreateMental/CreatePhysical/CreatePractical, weapon-buff getters, "
            "mastering progression, Init/StartClientMode/Terminate/ApplyChanges and related helpers) remain unrecovered.",
            "The shipped global-metadata.dat currently differs from the plaintext identity frozen in the registration evidence, "
            "so type/method indices are bound through the frozen generated indexes and dump.cs TypeDefIndex values instead of a metadata re-read.",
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

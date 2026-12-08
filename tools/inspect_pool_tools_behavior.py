"""Recover bounded PoolTools native behavior without executing target code.

Method identities come from metadata and generic registration, never dump-order
matching. Reviewed behavioral conclusions are specific to the frozen target.
"""
from __future__ import annotations

import argparse
import hashlib
import json
from pathlib import Path
import re
import struct

from inspect_registration import fingerprint, validate_output
from inspect_runtime_startup import StartupPE, decode
from inspect_type_contracts import Contracts

REVIEWED_SHA256 = "7a3d51b010301b32a6b92879d86ef1e79b799d41ddaad92eace72a11db7015a3"
HELPERS = {0x37BD1A0, 0x37C6890, 0x37C6A40, 0x37BE1D0, 0x3338C70, 0x3338D10, 0x2DFFDD0}


def method_parameters(table, method):
    count, start = method["parameterCount"], method["parameterStart"]
    if count == 0:
        return []  # The metadata sentinel is -1; [0:-1] would select the table.
    if count < 0 or start < 0 or start+count > len(table):
        raise ValueError("method parameter range is invalid")
    return table[start:start+count]


def collect_registrations(pe, contracts, registration, wanted_methods):
    specs = contracts.reg_fields["methodSpecs"]
    mappings = contracts.reg_fields["genericMethodTable"]
    pointers = registration["codeRegistrationCandidates"][0]["fields"]["genericMethodPointers"]
    spec_rows = [struct.unpack_from("<iii", pe.data, specs["offset"]+i*12) for i in range(specs["count"])]
    rows, helpers = [], {}
    inst_field = contracts.reg_fields["genericInsts"]
    for i in range(mappings["count"]):
        spec, pointer_index, invoker, adjustor = struct.unpack_from("<iiii", pe.data, mappings["offset"]+i*16)
        if not 0 <= spec < len(spec_rows) or not -1 <= pointer_index < pointers["count"]:
            raise ValueError("generic registration index outside recorded bounds")
        if pointer_index < 0:
            continue
        method, class_inst, method_inst = spec_rows[spec]
        va = pe.q(pointers["fileOffset"]+pointer_index*8)
        if method not in wanted_methods and va-pe.base not in HELPERS:
            continue
        m = contracts.tables["methods"][method]
        owner = contracts.tables["typeDefinitions"][m["declaringType"]]
        item = dict(genericMappingIndex=i, methodSpecIndex=spec, methodDefinitionIndex=method,
                    declaringType=owner["name"], method=m["name"],
                    classInstIndex=class_inst, methodInstIndex=method_inst,
                    genericMethodPointerIndex=pointer_index, invokerIndex=invoker, adjustorIndex=adjustor,
                    nativeVA=f"0x{va:X}", nativeRVA=f"0x{va-pe.base:X}", nativeFileOffset=pe.offset(va))
        if class_inst >= 0:
            pointer = pe.q(inst_field["offset"]+class_inst*8)
            instance = contracts.instances[pointer]
            item["typeArguments"] = [contracts.describe_type(t) for t in instance["typeIndices"]]
        if method in wanted_methods:
            rows.append(item)
        if va-pe.base in HELPERS:
            group = helpers.setdefault(va, dict(nativeVA=f"0x{va:X}", nativeRVA=f"0x{va-pe.base:X}",
                methodDefinitions={}, genericMappingCount=0, sampleMappings=[]))
            group["methodDefinitions"][method] = dict(methodIndex=method, method=m["name"],
                declaringType=owner["name"], namespace=owner["namespace"], image=contracts.meta["images"][owner["imageIndex"]]["name"])
            group["genericMappingCount"] += 1
            if len(group["sampleMappings"]) < 2:
                group["sampleMappings"].append(item)
    for h in helpers.values():
        h["methodDefinitions"] = list(h["methodDefinitions"].values())
    return rows, list(helpers.values())


def decode_fragments(pe, seeds, output, iced):
    """Follow only local branch/fallthrough fragments before the next pool body."""
    ordered = sorted(seeds)
    limits = {s: min(ordered[i+1] if i+1 < len(ordered) else s+0x4000, s+0x4000) for i,s in enumerate(ordered)}
    owners, ranges = {}, set()
    for seed in ordered:
        function = pe.function(seed)
        if not function or function[0] != seed:
            raise ValueError(f"method entry0x{seed:X} lacks an exact unwind function start")
        ranges.add(function)
        owners[function[0]] = seed
    rounds = 0
    while True:
        decoded, path, helper = decode(pe, sorted(ranges), output, iced)
        additional = []
        for job in decoded:
            begin = int(job["address"])
            seed = owners[begin]
            instructions = job["instructions"]
            targets = [i["nearTarget"] for i in instructions if i["flow"] in ("ConditionalBranch", "UnconditionalBranch")]
            last = instructions[-1]
            if last["flow"] in ("Next", "Call", "IndirectCall", "ConditionalBranch"):
                targets.append(last["address"]+last["length"])
            for target in targets:
                if not seed <= target < limits[seed]:
                    continue
                function = pe.function(target)
                if function and function not in ranges and seed <= function[0] < limits[seed]:
                    additional.append((function, seed))
        if not additional:
            break
        for function, seed in additional:
            ranges.add(function)
            owners[function[0]] = seed
        rounds += 1
        if rounds > 8 or len(ranges) > 100:
            raise ValueError("local fragment traversal exceeded bounded budget")
    for job in decoded:
        for instruction in job["instructions"]:
            off = pe.offset(instruction["address"], instruction["length"])
            instruction["fileOffset"] = off
            instruction["bytesHex"] = pe.data[off:off+instruction["length"]].hex()
    path.write_text(json.dumps(decoded,indent=2)+"\n",encoding="utf-8")
    return decoded, owners, path, helper


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--binary", type=Path, default=Path(r"E:\SPT 5.0.x\GameAssembly.dll"))
    parser.add_argument("--metadata", type=Path, default=Path(r"E:\SPT 5.0.x\EscapeFromTarkov_Data\il2cpp_data\Metadata\global-metadata.dat"))
    parser.add_argument("--registration", type=Path, default=Path(__file__).resolve().parent.parent/"evidence/registration-feasibility.json")
    parser.add_argument("--runtime-root", type=Path, default=Path(r"F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp"))
    parser.add_argument("--iced", type=Path, default=Path(r"E:\SPT 5.0.x\BepInEx\core\Iced.dll"))
    parser.add_argument("--output", type=Path, default=Path(__file__).resolve().parent.parent/"evidence/pool-tools-behavior.json")
    parser.add_argument("--details", type=Path, default=Path(__file__).resolve().parent.parent/"out/pool-tools/native")
    args = parser.parse_args()
    inputs = [args.binary, args.metadata, args.registration, args.iced, Path(__file__)]
    validate_output(args.output, inputs)
    pe = StartupPE(args.binary)
    if hashlib.sha256(pe.data).hexdigest() != REVIEWED_SHA256:
        raise ValueError("behavioral conclusions require the reviewed original binary hash")
    registration = json.loads(args.registration.read_text(encoding="utf-8-sig"))
    if registration["binary"]["sha256"] != REVIEWED_SHA256 or fingerprint(args.metadata)["sha256"] != registration["metadata"]["sha256"]:
        raise ValueError("binary/metadata identity disagrees with frozen registration evidence")
    kind_source = args.runtime_root/"il2cpp-blob.h"
    kind_names = {int(v,16):n for n,v in re.findall(r"IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9a-fA-F]+)",kind_source.read_text())}
    contracts = Contracts(pe,args.metadata.read_bytes(),registration,kind_names)
    image = next(i for i in contracts.meta["images"] if i["name"] == "PoolTools.dll")
    methods = {}
    for index in range(image["typeStart"],image["typeStart"]+image["typeCount"]):
        owner = contracts.tables["typeDefinitions"][index]
        for i in range(max(owner["methodStart"],0),owner["methodStart"]+owner["method_count"]):
            row = contracts.tables["methods"][i]
            methods[i] = dict(methodIndex=i,type=owner["name"],namespace=owner["namespace"],
                method=row["name"], token=f"0x{row['token']:08X}",flags=row["flags"],
                returnType=contracts.describe_type(row["returnType"]),
                parameters=[{**p,"type":contracts.describe_type(p["typeIndex"])} for p in method_parameters(contracts.tables["parameters"],row)])
    mappings, helpers = collect_registrations(pe,contracts,registration,set(methods))
    seeds = {int(x["nativeVA"],16) for x in mappings}
    decoded, owners, details, helper = decode_fragments(pe,seeds,args.details,args.iced.resolve())
    bodies=[]
    for seed in sorted(seeds):
        fragments=[]
        for job in decoded:
            if owners[int(job["address"])] != seed:
                continue
            function=pe.function(int(job["address"]))
            off=pe.offset(function[0],function[1]-function[0])
            fragments.append(dict(beginVA=f"0x{function[0]:X}",endVAExclusive=f"0x{function[1]:X}",fileOffset=off,
                size=function[1]-function[0],sha256=hashlib.sha256(pe.data[off:off+function[1]-function[0]]).hexdigest(),
                instructionCount=len(job["instructions"]),
                controlTransfers=[i for i in job["instructions"] if i["flow"] != "Next"]))
        bodies.append(dict(nativeVA=f"0x{seed:X}",nativeRVA=f"0x{seed-pe.base:X}",
            methodDefinitions=sorted({m["methodDefinitionIndex"] for m in mappings if int(m["nativeVA"],16)==seed}),fragments=fragments))
    compiler_ctors=[]
    module=contracts.modules["PoolTools.dll"]
    for i,expected in ((213923,b"\xc2\x00\x00"),(213924,b"\x89\x51\x10\xc3")):
        slot=int(methods[i]["token"],16)&0xffffff
        pointer_off=pe.offset(int(module["methodPointers"],16),module["methodPointerCount"]*8)+(slot-1)*8
        va=pe.q(pointer_off);off=pe.offset(va,len(expected));actual=pe.data[off:off+len(expected)]
        if actual != expected:
            raise ValueError("compiler-attribute constructor native bytes differ from reviewed behavior")
        compiler_ctors.append(dict(**methods[i],va=f"0x{va:X}",rva=f"0x{va-pe.base:X}",fileOffset=off,
            bytesHex=actual.hex(),behavior="return without instance-field writes" if i==213923 else "store int32 constructor argument into instance Version field at+0x10"))
    findings=[
        dict(method="ListPool<T>..ctor",methodIndex=213925,kind="native-reviewed inference",source="_pool = new Queue<List<T>>(size); for (int i=0;i<size;i++) _pool.Enqueue(new List<T>(listSize));",
             anchors=["0x1833380A5","0x183338138","0x18333814C","0x18333816C"],
             consequences=["Negative size throws through Queue capacity construction before list construction.","Negative listSize is only evaluated by List construction when size>0.","Configured listSize is not retained in an instance field."]),
        dict(method="ListPool<T>.Withdraw",methodIndex=213926,kind="native-reviewed inference",source="return _pool.Count > 0 ? _pool.Dequeue() : new List<T>();",
             anchors=["0x1833381B6","0x1833381E5","0x18333820F"],consequences=["Empty fallback uses default List capacity; listSize affects prefill only."]),
        dict(method="ListPool<T>.Return",methodIndex=213927,kind="native-reviewed inference",source="list.Clear(); _pool.Enqueue(list);",
             anchors=["0x183338008","0x183338011","0x183338014","0x183338058"],
             consequences=["Null list fails before enqueue.","List identity and capacity survive Clear.","No capacity cap or ownership/duplicate validation is observed."]),
        dict(method="ObjectPool<T>..ctor",methodIndex=213928,kind="native-reviewed inference",source="_pool = new Queue<T>(size); _constructor=constructor; _onReturnInPool=onReturnInPool; _destructor=destructor; for(int i=0;i<size;i++) _pool.Enqueue(_constructor());",
             anchors=["0x18372E542","0x18372E5A0","0x18372E5EF","0x18372E644","0x18372E6A5","0x18372E6C2"],
             consequences=["Factory is called exactly size times for positive size.","Null constructor can survive zero-size construction; invocation fails when needed.","Callbacks run without an added validation/disposed-state layer."]),
        dict(method="ObjectPool<T>.Withdraw",methodIndex=213929,kind="native-reviewed inference",source="return _pool.Count > 0 ? _pool.Dequeue() : _constructor();",
             anchors=["0x18372E6FD","0x18372E71C","0x18372E736"]),
        dict(method="ObjectPool<T>.Return",methodIndex=213930,kind="native-reviewed inference",source="_onReturnInPool?.Invoke(t); _pool.Enqueue(t);",
             anchors=["0x18372E76F","0x18372E77D","0x18372E7A9"],
             consequences=["A throwing return callback prevents enqueue.","Null values and duplicate returns are accepted according to Queue<T> semantics."]),
        dict(method="ObjectPool<T>.Dispose",methodIndex=213931,kind="native-reviewed inference",source="if(_destructor != null) { foreach(T t in _pool) _destructor(t); } _pool.Clear();",
             anchors=["0x18372E7E6","0x18372E8B9","0x18372E8FF","0x18372E912","0x18372E95A"],
             consequences=["Enumeration visits queued values in FIFO order.","Queue.Clear occurs after the enumeration/finally; a throwing destructor aborts Clear.","Enumerator mutation checks preserve reentrant-callback failure behavior.","No disposed flag or permanent shutdown is observed; reuse after Dispose remains possible."]),
    ]
    analysis_path=args.details/"native-analysis.json"
    validate_output(analysis_path,inputs)
    analysis=dict(genericMappings=mappings,nativeBodies=bodies,helperBindings=helpers,
        completeDecodedInstructions=fingerprint(details))
    analysis_payload=json.dumps(analysis,indent=2)+"\n"
    if len(analysis_payload)>16*1024*1024:
        raise ValueError("bounded native analysis exceeds16MiB; refusing accidental table expansion")
    analysis_path.write_text(analysis_payload,encoding="utf-8")
    instruction_by_va={i["address"]:i for j in decoded for i in j["instructions"]}
    for finding in findings:
        finding["keyInstructions"]=[instruction_by_va[int(va,16)] for va in finding["anchors"]]
    compact_bodies=[{**b,"fragments":[{k:v for k,v in f.items() if k!="controlTransfers"}for f in b["fragments"]]}for b in bodies]
    compact_helpers=[{k:v for k,v in h.items() if k!="sampleMappings"}for h in helpers]
    result=dict(schemaVersion=2,evidenceKind="Ordinary offline metadata/native registration inspection and Iced decoding; no original code executed",
        scope="Source behavior reconstruction only; no native build, player run, compatibility bridge, or deployment",
        binary=fingerprint(args.binary),metadata=fingerprint(args.metadata),registration=fingerprint(args.registration),
        sourceInputs=[fingerprint(Path(__file__)),fingerprint(Path(__file__).with_name("inspect_type_contracts.py")),fingerprint(Path(__file__).with_name("inspect_metadata107.py")),fingerprint(Path(__file__).with_name("inspect_runtime_startup.py")),fingerprint(helper),fingerprint(args.iced),fingerprint(kind_source)],
        assemblyImage=image,methods=list(methods.values()),compilerAttributeConstructors=compiler_ctors,
        genericMappingCounts={str(i):sum(m["methodDefinitionIndex"]==i for m in mappings)for i in sorted({m["methodDefinitionIndex"]for m in mappings})},
        nativeBodies=compact_bodies,helperBindings=compact_helpers,findings=findings,
        retainedNativeAnalysis=fingerprint(analysis_path),
        completeDecodedInstructions=fingerprint(details),
        summary=dict(methods=len(methods),genericMethods=len({m["methodDefinitionIndex"] for m in mappings}),genericMappings=len(mappings),nativeBodies=len(bodies),fragments=len(decoded)),
        limitations=["Behavior is inferred from reviewed static native instructions, including shared generic instantiations; original runtime behavior was not observed.",
            "Generic table pairing establishes artifact-bound method/body associations; shared code can serve multiple instantiations.",
            "Local fragment traversal follows branches/fallthrough within bounded method neighborhoods, not arbitrary indirect targets.",
            "Library operation identities are corroborated by generic registration; complete mscorlib/System behavior remains delegated to those library contracts.",
            "Equivalent C# source does not preserve native addresses, metadata indices, allocations, instruction scheduling, or original physical filenames."])
    payload=json.dumps(result,indent=2)+"\n"
    if len(payload)>256*1024:
        raise ValueError("compact evidence exceeds256KiB; move details to out/")
    args.output.write_text(payload,encoding="utf-8")
    print(json.dumps(result["summary"]))


if __name__ == "__main__":
    main()

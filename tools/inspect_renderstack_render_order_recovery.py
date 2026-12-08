"""Bind original render ordering, exact declarations and maintained actual-source checks."""
import ast
from copy import deepcopy
import hashlib
import json
from pathlib import Path
import re
import subprocess

from inspect_buffers_recovery import identity
from inspect_renderstack_leaf_accessors import source_fields
from inspect_renderstack_render_order import collect
from inspect_renderstack_render_order_source import BODIES, INITIALIZERS, SOURCES, path
from recover_renderstack_volumes import member_body, normalized

ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
NATIVE = 'evidence/renderstack-render-order-native.json'
PROOF = 'evidence/renderstack-render-order-recovery.json'
PROJECT = 'tools/verify-renderstack-render-order/VerifyRenderStackRenderOrder.csproj'
RENAMES = {
    '<>c__DisplayClass10_0': '_003C_003Ec__DisplayClass10_0',
    '<>c__DisplayClass9_0': '_003C_003Ec__DisplayClass9_0',
    '<RemoveCommandBuffer>b__0': '_003CRemoveCommandBuffer_003Eb__0',
    '<AddCommandBuffer>b__0': '_003CAddCommandBuffer_003Eb__0',
    '<Point>k__BackingField': 'Point__BackingField',
    '<Buffer>k__BackingField': 'Buffer__BackingField',
    '<Order>k__BackingField': 'Order__BackingField',
}
BEHAVIOR = {
    0x18D1: 'Return the backing array through IEnumerable without copying or null substitution.',
    0x18D2: 'Store the event before Enumerable.ToArray; preserve null-source, enumeration and disposal failures.',
    0x18D3: 'Empty Object constructor; point array remains null.',
    0x18D4: 'Only the original ScriptableObject base constructor.',
    0x18D7: 'Allocate dictionary then container list before constructor assignments. Store order, camera and event, then enumerate points with increasing wrapping weights and indexer overwrite for duplicate keys.',
    0x18D8: 'Allocate original closure, execute and discard FirstOrDefault matching point/buffer, remove all current camera buffers, look up point weight, append a new container, sort by weight and reattach the entire list. Existing matches do not suppress insertion.',
    0x18D9: 'Find the first point/buffer match, remove its container before a single camera detach. Missing pairs do nothing. Unlike bulk paths, the camera is not null guarded.',
    0x18DA: 'Detach all buffers before clearing point weights, then container list. Failure preserves earlier partial effects; clearing also removes future point registration.',
    0x18DB: 'Dictionary index lookup, retaining missing/null key failures.',
    0x18DC: 'Managed camera-null check skips enumeration. Otherwise enumerate the live list and call RemoveCommandBuffer in current sorted order; callbacks and enumeration failures propagate.',
    0x18DD: 'Managed camera-null check skips enumeration. Otherwise enumerate the live list and call AddCommandBuffer in current sorted order; callbacks and enumeration failures propagate.',
    0x18E0: 'Store point, buffer and order, in that order, without validation.',
    0x18E1: 'Null compares below this container; otherwise signed Int32.CompareTo without subtracting and wrapping.',
    0x18E2: 'Empty compiler display-class constructor.',
    0x18E3: 'Short-circuit Unity object point equality before command-buffer managed reference equality.',
    0x18E4: 'Empty compiler display-class constructor.',
    0x18E5: 'Short-circuit Unity object point equality before command-buffer managed reference equality.',
    0x18E6: 'Allocate map first, enumerate profile collections, construct ordered collections with wrapping index*100, then enumerate points again and overwrite the map on duplicate keys. Empty groups still advance the collection index.',
    0x18E7: 'Enumerate map pairs and clear each referenced collection, including repeated references, before clearing map. Failures leave the map and earlier collection effects.',
    0x18E8: 'Require point map entry then delegate AddCommandBuffer.',
    0x18E9: 'TryGetValue then delegate RemoveCommandBuffer; unknown nonnull points do nothing.',
    0x18EA: 'Unity null/destroyed point returns Int32.MaxValue. Otherwise require map entry, read point weight before collection order, then wrapping addition.',
    0x18EB: 'Expose the nullable backing collection array without copying.',
    0x18EC: 'CreateInstance<T> precedes Enumerable.ToArray; publish the array only after materialization. Generic reference sharing is registration-bound, not inferred from an absent module slot.',
    0x18ED: 'Only the original ScriptableObject base constructor.',
    0x19C4: 'Store the camera reference without validation.',
    0x19C5: 'Unity camera liveness check precedes forwarding event and buffer unchanged to Camera.RemoveCommandBuffer.',
    0x19C6: 'Unity camera liveness check precedes forwarding event and buffer unchanged to Camera.AddCommandBuffer.',
}


def run(command, log):
    result = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(result.stdout + result.stderr, encoding='utf-8', newline='\n')
    if result.returncode:
        raise ValueError('verification failed: ' + str(log))
    return result.stdout


def readers(seeds):
    pending, found = list(seeds), set()
    while pending:
        p = pending.pop()
        if p in found:
            continue
        found.add(p)
        for node in ast.walk(ast.parse(p.read_text(encoding='utf-8-sig'))):
            names = [node.module] if isinstance(node, ast.ImportFrom) else [n.name for n in node.names] if isinstance(node, ast.Import) else []
            for name in names:
                candidate = ROOT / 'tools' / ((name or '').split('.')[0] + '.py')
                if candidate.is_file() and candidate not in found:
                    pending.append(candidate)
    return sorted(found)


def shape(value):
    if isinstance(value, str):
        for before, after in RENAMES.items():
            value = value.replace(before, after)
        return value
    if isinstance(value, list):
        return [shape(x) for x in value]
    if isinstance(value, dict):
        return {k: f'0x{int(v, 16):08X}' if k == 'annotationToken' else shape(v) for k, v in value.items() if k not in {'body', 'token'}}
    return value


def contract(native, out):
    template = ROOT / 'tools/read_global_events_contracts.ps1'
    script = template.read_text(encoding='utf-8-sig')
    before = 'types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    names = ['InjectionEventData', 'InjectionPoint', 'OrderedBufferCollection', 'RenderOrderManager', 'RenderOrderProfile', 'UnityCameraHandle']
    predicate = ' -or '.join("$_.FullName -eq 'RenderStackStructure.Core." + n + "'" for n in names)
    predicate += " -or $_.FullName.StartsWith('RenderStackStructure.Core.OrderedBufferCollection/')"
    assert script.count(before) == 1
    script = script.replace(before, 'types=@($assembly.MainModule.GetTypes() | Where-Object { ' + predicate + ' } | ForEach-Object {')
    before = "signature=$_.FullName;token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());"
    annotation = "($_.CustomAttributes | Where-Object { $_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute' } | ForEach-Object { $_.Fields | Where-Object Name -eq 'Token' | ForEach-Object { $_.Argument.Value } })"
    assert script.count(before) == 1
    script = script.replace(before, 'signature=$_.FullName;annotationToken=' + annotation + ";token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());")
    before = "name=$t.FullName;token=('0x{0:X8}' -f $t.MetadataToken.ToUInt32());"
    assert script.count(before) == 1
    script = script.replace(before, 'name=$t.FullName;annotationToken=' + annotation.replace('$_.CustomAttributes', '$t.CustomAttributes') + ";token=('0x{0:X8}' -f $t.MetadataToken.ToUInt32());")
    helper = out / 'read-selected-contracts.ps1'
    helper.write_text(script, encoding='utf-8', newline='\n')
    target = out / 'selected-contracts.json'
    assembly = ROOT / 'out/managed/VerifyRenderStackRenderOrder/Release/net9.0/GameAssembly.RenderStackRenderOrder.Verification.dll'
    run(['pwsh', '-NoProfile', '-File', str(helper), '-CecilPath', str(GAME / 'SPT_Runtime/Mono.Cecil.dll'), '-OriginalPath', str(GAME / 'IL2CPP Dump/DummyDll/RenderStack.dll'), '-RecoveredPath', str(assembly), '-OutputPath', str(target)], out / 'contract-reader.log')
    original, recovered = json.loads(target.read_text(encoding='utf-8-sig'))
    for record in [original, recovered]:
        record['types'].sort(key=lambda t: shape(t['name']))
        for t in record['types']:
            t['methods'].sort(key=lambda m: shape(m['signature']))
    if shape(original['types']) != shape(recovered['types']):
        raise ValueError('independent logical declaration mismatch: ' + str(target))
    counts = {'types': len(original['types']), 'methods': sum(len(t['methods']) for t in original['types']), 'fields': sum(len(t['fields']) for t in original['types'])}
    if counts != {'types': 9, 'methods': 33, 'fields': 17}:
        raise ValueError('logical contract counts differ')
    for record in [original, recovered]:
        type_tokens = {int(t['annotationToken'], 16) for t in record['types']}
        if type_tokens != {t['token'] for t in native['declarations']}: raise ValueError('original type token annotations differ')
        tokens = {int(m['annotationToken'], 16) for t in record['types'] for m in t['methods']}
        if tokens != {m['token'] for m in native['methods']}:
            raise ValueError('original token annotations differ')
    by_token = {m['token']: m for m in native['methods']}
    for t in original['types']:
        declaration = next(d for d in native['declarations'] if d['token'] == int(t['annotationToken'], 16))
        if shape(t['name']) != shape(declaration['declaringType']): raise ValueError('native type token/owner differs')
        for method in t['methods']:
            row = by_token[int(method['annotationToken'], 16)]
            if row['typeDefinitionIndex'] != declaration['typeDefinitionIndex'] or method['signature'].rsplit('::', 1)[1].split('(')[0] != row['name']: raise ValueError('native method token/owner/name differs')
    mutations = []
    for label in ['type flags', 'type parent', 'method flags', 'parameter name', 'field flags', 'field name', 'generic constraint', 'attribute blob', 'swapped method tokens', 'swapped type tokens']:
        mutant = deepcopy(recovered['types'])
        if label == 'type flags': mutant[0]['flags'] ^= 0x100000
        elif label == 'type parent': mutant[0]['parent'] = 'System.ValueType'
        elif label == 'method flags': mutant[0]['methods'][0]['flags'] ^= 0x10
        elif label == 'parameter name': next(m for t in mutant for m in t['methods'] if m['parameters'])['parameters'][0]['name'] += '_mutant'
        elif label == 'field flags': next(t for t in mutant if t['fields'])['fields'][0]['flags'] ^= 0x20
        elif label == 'field name': next(t for t in mutant if t['fields'])['fields'][0]['name'] += '_mutant'
        elif label == 'generic constraint': next(m for t in mutant for m in t['methods'] if m['genericParameters'])['genericParameters'][0]['constraints'] = ['System.IDisposable']
        elif label == 'attribute blob': next(t for t in mutant if t['attributes'])['attributes'][0] += '_mutant'
        elif label == 'swapped method tokens':
            methods = [m for t in mutant for m in t['methods']]
            methods[0]['annotationToken'], methods[1]['annotationToken'] = methods[1]['annotationToken'], methods[0]['annotationToken']
        elif label == 'swapped type tokens': mutant[0]['annotationToken'], mutant[1]['annotationToken'] = mutant[1]['annotationToken'], mutant[0]['annotationToken']
        if shape(original['types']) == shape(mutant): raise ValueError('contract guard accepted ' + label)
        mutations.append({'mutation': label, 'status': 'rejected'})
    return {**counts, 'status': 'passed', 'retainedContracts': identity(target), 'derivedReader': identity(helper), 'readerTemplate': identity(template), 'exactIdentifierRepresentations': RENAMES, 'mutationGuards': mutations,
        'comparison': 'Independent original/recovered Cecil declarations preserve exact flags, hierarchy, interfaces, constraints, fields/constants, properties/events/accessors, parameter names/types/flags/defaults, method implementation flags and attribute signature/raw blob. Original type/method TokenAttribute values are bound to corresponding logical declarations and native metadata owners/names. Physical tokens, instruction bodies and order are excluded; seven exact illegal compiler identifiers are represented narrowly. No flags/default normalization.'}


def main():
    out = ROOT / 'out/renderstack-render-order/final'
    out.mkdir(parents=True, exist_ok=True)
    files = sorted({path(rid) for rid in BODIES})
    inputs = readers([Path(__file__)]) + files + [ROOT / PROJECT, ROOT / 'tools/verify-renderstack-render-order/Program.cs', ROOT / 'tools/verify-renderstack-render-order/Fixtures.cs', ROOT / 'src/RenderStack/RenderStackStructure/Core/ICameraHandle.cs', ROOT / 'src/RenderStack/.type-reference-map.json', ROOT / 'Directory.Build.props', ROOT / 'tools/read_global_events_contracts.ps1', ROOT / 'tools/Prepare-AnimationReferences.ps1', ROOT / 'evidence/registration-feasibility.json', GAME / 'GameAssembly.dll', GAME / 'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat', GAME / 'SPT_Runtime/Mono.Cecil.dll', GAME / 'BepInEx/core/Iced.dll']
    inputs += [GAME / 'IL2CPP Dump/DummyDll' / (name + '.dll') for name in ['RenderStack', 'Il2CppDummyDll', 'UnityEngine.CoreModule', 'UnityEngine.AnimationModule']]
    inputs += [ROOT / 'out/animation-reference-inputs' / name for name in ['Il2CppDummyDll.dll', 'reference-provenance.json']]
    inputs += [Path('F:/Unity/Editor/6000.5.7f1/Editor/Data/il2cpp/libil2cpp') / name for name in ['il2cpp-blob.h', 'il2cpp-class-internals.h', 'il2cpp-metadata.h', 'vm/GlobalMetadata.cpp']]
    snapshots = [identity(p) for p in sorted(set(inputs))]
    native = collect()
    native_identity = identity(ROOT / NATIVE)
    if set(BODIES) != set(BEHAVIOR) or len(BODIES) != 28: raise ValueError('body inventory differs')
    runs = []
    for config in ['Release', 'Debug']:
        log = out / (config + '.log')
        result = run(['dotnet', 'run', '--project', PROJECT, '-c', config], log)
        match = re.search(r'^RENDERSTACK_RENDER_ORDER_OK checks=(\d+)$', result, re.M)
        if not match: raise ValueError('actual-source verifier marker absent')
        runs.append({'configuration': config, 'status': 'passed', 'checks': int(match[1]), 'log': identity(log)})
    declarations = contract(native, out)
    fixture = (ROOT / 'tools/verify-renderstack-render-order/Fixtures.cs').read_text()
    camera_event = next(t for t in native['engineEnumDeclarations'] if t['name'] == 'CameraEvent')
    for name in ['BeforeDepthTexture', 'AfterDepthTexture', 'BeforeGBuffer']:
        value = next(f['default']['value'] for f in camera_event['fields'] if f['name'] == name)
        if not re.search(r'\b' + name + r'\s*=\s*' + str(value) + r'\b', fixture): raise ValueError('fixture original CameraEvent value differs: ' + name)
    methods = []
    for m in native['methods']:
        rid = m['token'] & 0xffffff
        if rid not in BODIES: continue
        source = path(rid); text = source.read_text()
        attr, start, end = member_body(text, m['token'])
        header = text[attr:start]
        rva = m['nativeRva'] or next(r['nativeRVA'] for r in native['genericRegistrations'] if r['methodDefinitionIndex'] == m['methodIndex'])
        lines = text[start+1:end-1].strip().splitlines()
        if [line.strip() for line in lines[:2]] != ['// Reimplemented token=' + m['originalToken'] + ' nativeRVA=' + rva + '.', '// Evidence: ' + NATIVE + '.']: raise ValueError('source provenance differs')
        body = '\n'.join(lines[2:]).strip()
        if normalized(body) != normalized(BODIES[rid]): raise ValueError('reviewed source differs: ' + m['originalToken'])
        if m['nativeRva'] and not re.search(r'RVA\s*=\s*"' + re.escape(rva) + '"', header): raise ValueError('source native address differs')
        fragments = [{k: b[k] for k in ['va', 'rva', 'fileOffset', 'endExclusive', 'sha256']} for b in native['nativeBodies'] if m['originalToken'] in b['originalTokens']]
        if not fragments: raise ValueError('method has no retained registered native body')
        methods.append({'originalToken': m['originalToken'], 'dummyToken': m['originalToken'], 'methodIndex': m['methodIndex'], 'typeDefinitionIndex': m['typeDefinitionIndex'], 'declaringType': m['declaringType'], 'sourceFile': source.relative_to(ROOT / 'src/RenderStack').as_posix(), 'method': m['name'], 'signature': header.strip(), 'nativeRva': rva, 'nativeBodies': fragments, 'body': body, 'sourceBodyNormalizedSha256': hashlib.sha256(normalized(body).encode()).hexdigest(), 'status': 'managed-verified', 'behavior': BEHAVIOR[rid]})
    field_bindings = []
    for t in native['declarations']:
        file = 'OrderedBufferCollection.cs' if '/' in t['declaringType'] else t['name'] + '.cs'
        text = (ROOT / 'src/RenderStack/RenderStackStructure/Core' / file).read_text()
        bindings = source_fields(text)
        for f in t['fields']:
            token = f"0x{f['token']:08X}"
            if bindings.get(token) != RENAMES.get(f['name'], f['name']): raise ValueError('field token/name association differs: ' + token)
            pattern = r'\[Token\(Token\s*=\s*"0x0?' + f"{f['token']:X}" + r'"\)\]\s*\[FieldOffset\(Offset\s*=\s*"(0x[0-9A-Fa-f]+)"\)\]'
            match = re.search(pattern, text)
            if not match or int(match[1], 16) != f['nativeOffset']: raise ValueError('field offset differs: ' + token)
            field_bindings.append({'originalToken': token, 'originalName': f['name'], 'sourceName': bindings[token], 'nativeOffset': f['nativeOffset']})
    for file, initializers in INITIALIZERS.items():
        text = (ROOT / 'src/RenderStack/RenderStackStructure/Core' / file).read_text()
        for declaration in initializers.values():
            if normalized(declaration) not in normalized(text): raise ValueError('native allocation initializer differs')
    for row in snapshots + native['readerInputs'] + [native_identity]:
        if identity(Path(row['path']))['sha256'] != row['sha256']: raise ValueError('verification input changed: ' + row['path'])
    ranges = native['nativeBodies'] + native['dependencyBodies'] + native['unwindRegions'] + native['engineInternalCalls']
    ranges += [row for eh in native['exceptionContracts'] for row in eh['rawRegions']]
    with Path(native['binary']['path']).open('rb') as binary:
        for row in ranges:
            raw = bytes.fromhex(row['bytesHex']);binary.seek(row['fileOffset'])
            if binary.read(len(raw)) != raw or ('sha256' in row and hashlib.sha256(raw).hexdigest() != row['sha256']): raise ValueError('native retained range changed')
    report = {'schemaVersion': 1, 'assembly': 'RenderStack', 'status': 'managed-verified', 'validationStatus': 'passed', 'scope': 'Twenty-eight newly recovered render-order bodies across nine complete logical types, with five previous leaf methods retained separately.', 'binary': native['binary'], 'metadata': native['metadata'], 'nativeEvidence': native_identity, 'proofTool': identity(Path(__file__)), 'verificationInputs': snapshots, 'methods': methods, 'sourceFiles': [{'file': f.relative_to(ROOT / 'src/RenderStack').as_posix(), **identity(f)} for f in files], 'reviewedTypes': [{'declaringType': t['declaringType'], 'typeDefinitionIndex': t['typeDefinitionIndex'], 'originalTypeToken': f"0x{t['token']:08X}", 'fieldCount': t['field_count'], 'methodCount': t['method_count'], 'sourceFile': 'RenderStackStructure/Core/' + ('OrderedBufferCollection' if '/' in t['declaringType'] else t['name']) + '.cs', 'wholeTypeReimplemented': True, 'wholeAssemblyReimplemented': False} for t in native['declarations']], 'counts': {'types': 9, 'fields': 17, 'methods': 28, 'previouslyReviewedLeaves': 5, 'unknownBodiesInSelectedTypes': 0, 'nativeFragments': len(native['nativeBodies']), 'nativeRangesRechecked': len(ranges), 'genericRegistrations': len(native['genericRegistrations']), 'exceptionContracts': len(native['exceptionContracts'])}, 'managedVerification': {'project': PROJECT, 'runs': runs, 'fixtureBoundary': 'All six source files and original ICameraHandle execute together; recording Unity object liveness, ScriptableObject factory and Camera/CommandBuffer boundaries perform no engine or GPU work.'}, 'contractComparison': declarations, 'nativeFieldBindings': field_bindings,
        'limitations': ['Original native/client/GPU code is never executed. Static bytes establish original control flow; focused managed tests execute the recovered source.', 'ScriptableObject allocation, Unity object native liveness and Camera command-buffer submission are recording fixtures, not engine implementation equivalence.', 'Host List/Dictionary/LINQ implementations supply ordinary collection behavior. Original AOT BCL sort stability, pathological comparer behavior, arbitrary concurrent mutation and native-wrapper aliases are not established.', 'Seven illegal compiler identifiers have exact narrow representations. Generic Create<T> is bound through its original reference-sharing method registration; no module RVA is invented.', 'Five previously proved leaves and the ICameraHandle interface remain separate from the twenty-eight new body promotions.']}
    (ROOT / PROOF).write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8', newline='\n')
    print(json.dumps({'status': 'passed', 'newMethods': len(methods), 'types': 9, 'checksPerConfiguration': runs[0]['checks']}))


if __name__ == '__main__':
    main()

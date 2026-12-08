"""Rebind original volume component evidence, compile actual source, and compare declarations."""
import hashlib
import json
from pathlib import Path
import re

from inspect_buffers_recovery import identity
from inspect_renderstack_blend_query_recovery import run, shape
from inspect_renderstack_volume_components import collect
from inspect_renderstack_volume_components_source import BODIES, NATIVE, path, normalized
from recover_renderstack_volumes import member_body

ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
PROJECT = 'tools/verify-renderstack-volume-components/VerifyRenderStackVolumeComponents.csproj'
BEHAVIOR = {
    0xF19: 'Empty derived constructor invokes the original base constructor.',
    0xF1C: 'Clamp weight to [0,1], retaining unordered values and signed negative zero; no notification.',
    0xF1D: 'Initialize weight to one before the base constructor; field initializer preserves native pre-base publication order.',
    0xF8D: 'Clamp with native max(0,value), compare ordered equality, prepare before publication, snapshot geometry delegate after preparation, store distance and invoke. Preparation failure retains old distance; callback failure retains new distance.',
    0xF8E: 'Return bottom opacity by value.', 0xF8F: 'Return top opacity by value.',
    0xF90: 'Return byte one iff all eight components equal exactly one; unordered comparisons fail.',
    0xF91: 'Add blend delegate through Combine and a reference-based CompareExchange retry loop.',
    0xF92: 'Remove the last matching blend delegate through Remove and a reference-based CompareExchange retry loop.',
    0xF93: 'Add geometry delegate through Combine and a reference-based CompareExchange retry loop.',
    0xF94: 'Remove the last matching geometry delegate through Remove and a reference-based CompareExchange retry loop.',
    0xF95: 'Find eligible ancestor volume and bind it; preserve lookup before active-state coercion.',
    0xF96: 'Clamp one value, broadcast all eight components, exact compare and commit both vectors before blend notification.',
    0xF97: 'Clamp bottom and top independently, broadcast four components each, exact compare and commit before notification.',
    0xF98: 'Clamp value, read indexed corner before ordered equality, write selected vector element and invoke blend delegate. Invalid corner indexes preserve Vector4 dependency failures.',
    0xF99: 'Always prepare geometry before reading and invoking the geometry delegate, even when unsubscribed.',
    0xF9A: 'Route enum to integer indexer; indexes below four read bottom and remaining indexes read top at index minus four.',
    0xF9B: 'Compare all eight components exactly, snapshot delegate before writing both vectors and invoke afterward. No clamping; NaN is always a change.',
    0xF9C: 'Read activeAndEnabled first, coerce inactive target to null, no-op on reference equality, remove truthy old target before pointer assignment and add truthy new target after assignment. Callback failures preserve preceding side effects.',
    0xF9D: 'Read bottom index below four, otherwise top index minus four; delegate bounds failures to Vector4.',
    0xF9E: 'Prepare geometry using current blend distance.',
    0xF9F: 'Read transform twice, localToWorld then worldToLocal matrix, pass opacity vectors and distance to TryCreate, return data on success. On failure read object name before geometry error message and throw InvalidOperationException with original literals.',
    0xFA0: 'A nonexcluded own GameObject volume stops search and returns null. Otherwise climb parents until the first nonexcluded volume, returning it iff IsLocal; excluded volumes permit continued climbing and destroyed parents terminate.',
    0xFA1: 'Find and bind with null excluded volume.',
    0xFA2: 'Bind to null through normal active/read/removal path.',
    0xFA3: 'Snapshot default GetComponentsInChildren result, bind each in array order, then prepare/notify only active zones with truthy bound volumes. Failure stops later children.',
    0xFA4: 'Initialize both opacity vectors to Vector4.one before MonoBehaviour initialization; remaining fields default.',
}


def contracts(out, native):
    template = ROOT / 'tools/read_global_events_contracts.ps1'
    script = template.read_text(encoding='utf-8-sig')
    before = 'types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    predicate = " -or ".join("$_.FullName -eq 'RenderStackStructure.Volumes." + n + "'" for n in ['RenderStackVolumeZone', 'RenderStackVolumeZone/Corner', 'RenderStackPlayerVolume', 'RenderStackGlobalVolume'])
    if script.count(before) != 1:
        raise ValueError('Cecil reader template changed')
    helper = out / 'read-selected-contracts.ps1'
    helper.write_text(script.replace(before, 'types=@($assembly.MainModule.GetTypes() | Where-Object { ' + predicate + ' } | ForEach-Object {'), encoding='utf-8')
    target = out / 'selected-contracts.json'
    assembly = ROOT / 'out/managed/VerifyRenderStackVolumeComponents/Release/net9.0/GameAssembly.RenderStackVolumeComponents.Verification.dll'
    run(['pwsh', '-NoProfile', '-File', str(helper), '-CecilPath', str(GAME / 'SPT_Runtime/Mono.Cecil.dll'),
         '-OriginalPath', str(GAME / 'IL2CPP Dump/DummyDll/RenderStack.dll'), '-RecoveredPath', str(assembly),
         '-OutputPath', str(target)], out / 'contract-reader.log')
    original, recovered = json.loads(target.read_text(encoding='utf-8-sig'))
    for assembly in (original, recovered):
        assembly['types'].sort(key=lambda t: t['name'])
        for t in assembly['types']:
            t['methods'].sort(key=lambda m: m['signature'])
    zone = next(t for t in original['types'] if t['name'] == 'RenderStackStructure.Volumes.RenderStackVolumeZone')
    recovered_zone = next(t for t in recovered['types'] if t['name'] == zone['name'])
    aliases = []
    for original_name, source_name in [('BlendChanged', 'm_BlendChanged'), ('GeometryChanged', 'm_GeometryChanged')]:
        field = next(f for f in zone['fields'] if f['name'] == original_name)
        recovered_field = next(f for f in recovered_zone['fields'] if f['name'] == source_name)
        if field['flags'] != 1 or recovered_field['flags'] != 1:
            raise ValueError('event backing-field alias is not private')
        field['name'] = source_name
        aliases.append({'kind': 'fieldName', 'type': zone['name'], 'original': original_name, 'source': source_name,
                        'reason': 'Original metadata gives the event and its compiler-generated private backing field the same name, which C# cannot declare. Only these two private field names are aliased; flags/types/attributes remain exact.'})
    for name in ['Bind', 'FindVolume']:
        method = next(m for m in zone['methods'] if '::' + name + '(' in m['signature'])
        recovered_method = next(m for m in recovered_zone['methods'] if m['signature'] == method['signature'])
        parameter, recovered_parameter = method['parameters'][0], recovered_method['parameters'][0]
        native_method = next(m for m in native['methods'] if m['name'] == name)
        native_parameter = native_method['parameters'][0]
        default = native_parameter['metadataDefault']
        if (native_parameter['parameterIndex'], default['typeIndex'], default['dataIndex']) != (99042 if name == 'Bind' else 99054, 64493, -1):
            raise ValueError('original metadata explicit null parameter default changed')
        if (parameter['name'], parameter['flags'], parameter['hasConstant'], parameter['constant'], recovered_parameter['flags'], recovered_parameter['hasConstant'], recovered_parameter['constant']) != ('excluded', 0x1010, False, None, 0x1010, True, None):
            raise ValueError('metadata-backed DummyDll null default repair boundary changed')
        parameter['hasConstant'] = True
        aliases.append({'kind': 'metadataBackedDummyConstantRepair', 'method': method['signature'], 'parameter': 'excluded',
                        'originalFlags': 0x1010, 'sourceFlags': 0x1010, 'metadataDefault': default,
                        'reason': 'Original metadata row dataIndex -1 explicitly encodes null. Only DummyDll missing Constant presence is repaired; flags and null value remain exact. Source uses = null, preserving reflection/default binder behavior.'})
    if shape(original['types']) != shape(recovered['types']):
        raise ValueError('strict logical original/source declaration contract differs: ' + str(target))
    counts = (len(original['types']), sum(len(t['fields']) for t in original['types']), sum(len(t['methods']) for t in original['types']))
    if counts != (4, 17, 32):
        raise ValueError('selected logical declaration counts differ: ' + str(counts))
    return {'status': 'passed', 'types': 4, 'fields': 17, 'methods': 32, 'details': identity(target),
            'readerTemplate': identity(template), 'derivedReader': identity(helper),
            'comparison': 'Original DummyDll declarations independently compared through Mono.Cecil: logical names, parent, type/member/implementation flags, fields/constants, properties/events/accessors, parameter flags/names/defaults, constraints and all non-annotation attribute constructor signatures and raw blobs. Compiler physical tokens, bodies and method order are excluded. Only two exact private event-field aliases and two metadata-backed missing DummyDll Constant rows are represented differently; no flags are normalized.',
            'exactRepresentationAliases': aliases}


def main():
    out = ROOT / 'out/renderstack-volume-components/final'
    out.mkdir(parents=True, exist_ok=True)
    inputs = [Path(__file__), ROOT / 'tools/inspect_renderstack_volume_components_source.py',
              ROOT / PROJECT, ROOT / 'tools/verify-renderstack-volume-components/Fixtures.cs',
              ROOT / 'tools/verify-renderstack-volume-components/Program.cs', ROOT / 'Directory.Build.props',
              ROOT / 'tools/Prepare-AnimationReferences.ps1', ROOT / 'tools/recover_renderstack_volumes.py',
              ROOT / 'tools/inspect_renderstack_blend_query_recovery.py'] + sorted({path(rid) for rid in BODIES})
    snapshots = [identity(p) for p in inputs]
    native = collect()
    if set(BODIES) != set(BEHAVIOR) or len(BODIES) != 27:
        raise ValueError('reviewed body inventory differs')
    run(['python', 'tools/inspect_renderstack_volume_components_source.py'], out / 'source-check.log')
    runs = []
    for configuration in ['Release', 'Debug']:
        output = run(['dotnet', 'run', '--project', PROJECT, '--configuration', configuration], out / f'{configuration}-verification.log')
        match = re.search(r'^RENDERSTACK_VOLUME_COMPONENTS_MANAGED_OK checks=(\d+)$', output, re.M)
        if not match:
            raise ValueError('focused verifier marker absent')
        runs.append({'configuration': configuration, 'checks': int(match[1]), 'status': 'passed', 'log': identity(out / f'{configuration}-verification.log')})
    contract = contracts(out, native)
    methods = []
    for m in native['methods']:
        rid = m['token'] & 0xffffff
        if rid not in BODIES:
            continue
        source = path(rid)
        text = source.read_text()
        attr, start, end = member_body(text, m['token'])
        header = text[attr:start]
        if not re.search(r'RVA\s*=\s*"' + re.escape(m['nativeRva']) + '"', header):
            raise ValueError('source native address association differs')
        lines = text[start + 1:end - 1].strip().splitlines()
        if [line.strip() for line in lines[:2]] != ['// Reimplemented token=' + m['originalToken'] + ' nativeRVA=' + m['nativeRva'] + '.', '// Evidence: ' + NATIVE + '.']:
            raise ValueError('source provenance differs')
        body = '\n'.join(lines[2:]).strip()
        if normalized(body) != normalized(BODIES[rid]):
            raise ValueError('reviewed source body differs')
        bodies = [{key: b[key] for key in ['va', 'rva', 'fileOffset', 'endExclusive', 'sha256']}
                  for b in native['nativeBodies'] if m['originalToken'] in b['originalTokens']]
        methods.append({'originalToken': m['originalToken'], 'dummyToken': m['originalToken'], 'methodIndex': m['methodIndex'],
                        'typeDefinitionIndex': m['typeDefinitionIndex'], 'declaringType': m['declaringType'],
                        'sourceFile': source.relative_to(ROOT / 'src/RenderStack').as_posix(), 'method': m['name'], 'signature': header.strip(),
                        'nativeRva': m['nativeRva'], 'nativeBodies': bodies, 'body': body,
                        'sourceBodyNormalizedSha256': hashlib.sha256(normalized(body).encode()).hexdigest(),
                        'status': 'managed-verified', 'behavior': BEHAVIOR[rid]})
    sources = sorted({path(rid) for rid in BODIES})
    fields = 0
    for t in native['declarations']:
        source = ROOT / 'src/RenderStack/RenderStackStructure/Volumes' / (t['name'] + '.cs' if t['name'] != 'Corner' else 'RenderStackVolumeZone.cs')
        text = source.read_text()
        for field in t['fields']:
            if field['name'] == 'value__' or 'default' in field:
                continue
            pattern = r'\[Token\(Token\s*=\s*"0x0?' + f"{field['token']:X}" + r'"\)\]\s*\[(?:Il2CppDummyDll\.)?FieldOffset\(Offset\s*=\s*"(0x[0-9A-Fa-f]+)"\)\]'
            match = re.search(pattern, text)
            if not match or int(match[1], 16) != field['nativeOffset']:
                raise ValueError('native field offset differs from source annotation')
            fields += 1
    if fields != 7 or [c['value'] for c in native['floatConstants']] != [1.0]:
        raise ValueError('native field/constant evidence differs')
    for name, lookup, cache in [('get_localToWorldMatrix_Injected', '185C83AC8h', '187600A30h'), ('get_worldToLocalMatrix_Injected', '185C83A90h', '187600A28h'), ('get_isActiveAndEnabled', '185C81780h', '187600210h')]:
        instructions = '\n'.join(i['text'] for b in native['dependencyBodies'] if b['method']['name'] == name for i in b['instructions'])
        if lookup not in instructions or cache not in instructions:
            raise ValueError('engine boundary name/cache matching failed: ' + name)
    expected_initializers = {'RenderStackPlayerVolume.cs': ['private float _weight = 1f;'], 'RenderStackVolumeZone.cs': ['private Vector4 _bottomOpacity = Vector4.one;', 'private Vector4 _topOpacity = Vector4.one;']}
    for filename, statements in expected_initializers.items():
        text = (ROOT / 'src/RenderStack/RenderStackStructure/Volumes' / filename).read_text()
        if any(statement not in text for statement in statements):
            raise ValueError('native pre-base field initialization changed')
    for record in snapshots + native['readerInputs'] + [native['binary'], native['metadata'], native['registration']]:
        if identity(Path(record['path']))['sha256'] != record['sha256']:
            raise ValueError('verification input changed: ' + record['path'])
    with Path(native['binary']['path']).open('rb') as binary:
        for body in native['nativeBodies'] + native['dependencyBodies']:
            raw = bytes.fromhex(body['bytesHex'])
            binary.seek(body['fileOffset'])
            if binary.read(len(raw)) != raw or hashlib.sha256(raw).hexdigest() != body['sha256']:
                raise ValueError('retained native bytes changed')
    report = {'schemaVersion': 1, 'assembly': 'RenderStack', 'status': 'managed-verified', 'validationStatus': 'passed',
              'scope': 'Twenty-seven new bodies complete zone/player/global volume components with five previously reviewed leaves; four full logical type declarations independently compared.',
              'binary': native['binary'], 'metadata': native['metadata'], 'nativeEvidence': identity(ROOT / NATIVE),
              'proofTool': identity(Path(__file__)), 'sourcePublisher': identity(ROOT / 'tools/inspect_renderstack_volume_components_source.py'),
              'verificationInputs': snapshots,
              'methods': methods, 'sourceFiles': [{'file': source.relative_to(ROOT / 'src/RenderStack').as_posix(), **identity(source)} for source in sources],
              'reviewedTypes': [{'declaringType': t['declaringType'], 'typeDefinitionIndex': t['typeDefinitionIndex'],
                                 'originalTypeToken': f"0x{t['token']:08X}", 'fieldCount': t['field_count'], 'methodCount': t['method_count'],
                                 'sourceFile': 'RenderStackStructure/Volumes/' + (t['name'] + '.cs' if t['name'] != 'Corner' else 'RenderStackVolumeZone.cs'),
                                 'wholeTypeReimplemented': True, 'wholeAssemblyReimplemented': False} for t in native['declarations']],
              'counts': {'types': 4, 'fields': 17, 'methods': 27, 'previouslyReviewedLeaves': 5, 'unknownBodiesInSelectedTypes': 0, 'nativeFragments': len(native['nativeBodies'])},
              'managedVerification': {'project': PROJECT, 'runs': runs,
                                      'sourceFiles': [identity(ROOT / PROJECT), identity(ROOT / 'tools/verify-renderstack-volume-components/Program.cs'), identity(ROOT / 'tools/verify-renderstack-volume-components/Fixtures.cs')],
                                      'dependencyFixtures': 'Explicit managed Unity object liveness, engine getters/hierarchy/indexers/math, external MonoBehaviour/base-volume constructor and mutation callbacks, matrix conversion markers, and geometry TryCreate/Message boundary fixtures. Actual selected three source files are compiled unchanged.'},
              'contractComparison': {**contract, 'nativeInstanceFieldOffsetsChecked': fields},
              'limitations': ['Original client and native code were inspected offline and never loaded or executed. Static native evidence is not observed client rendering.',
                             'Managed tests compile actual selected source with explicit engine, geometry and base-volume fixtures; no dependency implementation or complete Unity runtime behavior is claimed.',
                             'Event subscription races are exercised with managed CompareExchange; arbitrary concurrent field mutation and external engine races are not modeled.',
                             'Internal-call lookup names are obfuscated in the binary; original registered engine wrapper identity and matching lookup/cache references bind the two matrix getters and active-state getter.',
                             'Five existing leaf bodies retain their earlier proof and are excluded from the twenty-seven newly recovered method records.',
                             'Original annotation tokens and native offsets are navigation facts; verifier physical metadata tokens and original physical C# layout are not recovered.']}
    target = ROOT / 'evidence/renderstack-volume-components-recovery.json'
    target.write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'output': str(target), 'status': 'passed', 'types': 4, 'newMethods': 27, 'checksPerConfiguration': runs[0]['checks']}))


if __name__ == '__main__':
    main()

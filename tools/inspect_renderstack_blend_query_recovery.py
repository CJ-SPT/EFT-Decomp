"""Rebind and verify the recovered RenderStack volume blend-query closure."""
import hashlib
import json
from pathlib import Path
import re
import subprocess

from inspect_buffers_recovery import identity
from inspect_renderstack_blend_query import collect
from recover_renderstack_blend_query import BODIES, NATIVE, SOURCE, normalized
from recover_renderstack_volumes import member_body

ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
PROJECT = 'tools/verify-renderstack-blend-query/VerifyRenderStackBlendQuery.csproj'
FILENAME = 'RenderStackStructure/Volumes/VolumeBlendQuery.cs'
BEHAVIOR = {
    0xFB9: 'Order priority descending, world volume ascending and then volume index ascending. Unordered unequal world volumes return positive one, including two NaNs.',
    0xFBA: 'Compute distance outside the centered half-unit box in world-scale units. Nonpositive inverse blend distance gives hard inclusion or negative-one rejection. Otherwise reject squared distance greater than one and return one minus the float-rounded double square root. Preserve native max-with-zero and unordered cases.',
    0xFBB: 'Return the existing shared NativeList<BlendData> value.',
    0xFBC: 'Resize zone and volume buffers together when the zone buffer is absent or has a different volume count; copy no old entries. Create count/player buffers as needed, resize state masks, clear and grow blends, and optionally reset every zone sentinel and cached count. Preserve dependency-call and publication order.',
    0xFBD: 'Read old player count, compare incoming count, resize without clearing, then repeatedly query input Count and indexer. Compare start/count/weight and always write each layer. NaN weight is unequal to itself; earlier changes survive later indexer failures.',
    0xFBE: 'Clear blends before reading dependencies, populate the resolve job in observed dependency order and invoke synchronous IJobExtensions.Run.',
    0xFBF: 'Dispose zone, volume, count and mask arrays in order, then conditionally dispose and explicitly clear blend and player list handles.',
    0xFC0: 'Empty managed constructor; all resource handles retain default initialization.',
    0xFC1: 'Refresh active volume selection only when QueryZones is nonzero, then collect from the current cached active-volume count.',
    0xFC2: 'Clear only previously active zone slots; inspect caller-counted hit volumes and their wrapped-end zone ranges. Admit inclusive AABBs, select zones, populate priority/size sort data and sort only an unsorted prefix longer than one; publish active count after sorting.',
    0xFC3: 'For one volume choose the smallest eligible world-volume zone, breaking equal size by lower ZoneIndex. An outside candidate does not replace the previous zone. Admit edge opacity zero and NaN, append a volume only on first eligibility, and multiply edge opacity by trilinear opacity unless AllOpaque is any nonzero byte.',
    0xFC4: 'Inclusive ordered containment on all three coordinates; unordered position or bound comparisons fail.',
    0xFC5: 'Check adjacent active-volume comparisons, returning false for the first positive comparison; count at most one is sorted.',
    0xFC6: 'Zero all closed masks before the zero-field early return. Traverse players in input order, sorted zones and then the global range at full opacity. Stop zone traversal when all fields close, skip nonpositive zone opacity and preserve cached-zone use.',
    0xFC7: 'Filter set and additive masks by open state fields. Remove discrete set bits at opacity at most one-half, append surviving blends before closing fields, close all set bits at opacity at least one or just discrete set bits otherwise, subtract their population count and stop exactly at zero. Preserve NaN branches, wrapping range end and append-before-mask-update order.',
    0xFC8: 'Clamp local coordinates plus one-half, mapping unordered coordinates to one, and interpolate x then z on bottom/top corner values before interpolating y. Preserve unclamped opacity values and single-precision arithmetic order.',
    0xFC9: 'Use the same priority/size/index ordering for native sorting.',
    0xFCA: 'Compare start and count exactly and weight with ordered float equality; NaN is unequal and signed zeros compare equal.',
}


def run(command, log):
    result = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(result.stdout + result.stderr, encoding='utf-8')
    if result.returncode:
        raise ValueError(f'verification command failed: {log}')
    return result.stdout


def shape(value):
    if isinstance(value, list):
        return [shape(item) for item in value]
    if isinstance(value, dict):
        return {key: shape(item) for key, item in value.items() if key not in {'token', 'body'}}
    return value


def contracts(out):
    template = ROOT / 'tools/read_global_events_contracts.ps1'
    helper = out / 'read-selected-contracts.ps1'
    script = template.read_text(encoding='utf-8-sig')
    before = 'types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    after = "types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -eq 'RenderStackStructure.Volumes.VolumeBlendQuery' -or $_.FullName.StartsWith('RenderStackStructure.Volumes.VolumeBlendQuery/') } | ForEach-Object {"
    if script.count(before) != 1:
        raise ValueError('contract reader template changed')
    raw_attribute = "        $_.Constructor.FullName + ':' + [Convert]::ToBase64String($_.GetBlob())"
    decoded_attribute = """        if ($_.AttributeType.FullName -eq 'Unity.Burst.BurstCompileAttribute') {
            $_.Constructor.FullName + ':args=' + (@($_.ConstructorArguments | ForEach-Object { $_.Type.FullName + '=' + $_.Value }) -join ',') + ';properties=' + (@($_.Properties | ForEach-Object { $_.Name + ':' + $_.Argument.Type.FullName + '=' + $_.Argument.Value } | Sort-Object) -join ',') + ';fields=' + (@($_.Fields | ForEach-Object { $_.Name + ':' + $_.Argument.Type.FullName + '=' + $_.Argument.Value } | Sort-Object) -join ',')
        } else {
            $_.Constructor.FullName + ':' + [Convert]::ToBase64String($_.GetBlob())
        }"""
    if script.count(raw_attribute) != 1:
        raise ValueError('attribute reader template changed')
    script = script.replace(raw_attribute, decoded_attribute)
    script = script.replace('$records=foreach($path', '$resolver=[Mono.Cecil.DefaultAssemblyResolver]::new()\n$resolver.AddSearchDirectory([IO.Path]::GetDirectoryName($OriginalPath))\n$resolver.AddSearchDirectory([IO.Path]::GetDirectoryName($RecoveredPath))\n$readerParameters=[Mono.Cecil.ReaderParameters]::new()\n$readerParameters.AssemblyResolver=$resolver\n$records=foreach($path')
    script = script.replace('[Mono.Cecil.AssemblyDefinition]::ReadAssembly($path)', '[Mono.Cecil.AssemblyDefinition]::ReadAssembly($path,$readerParameters)')
    helper.write_text(script.replace(before, after), encoding='utf-8')
    target = out / 'selected-contracts.json'
    assembly = ROOT / 'out/managed/VerifyRenderStackBlendQuery/Release/net9.0/GameAssembly.RenderStackBlendQuery.Verification.dll'
    run(['pwsh', '-NoProfile', '-File', str(helper), '-CecilPath', str(GAME / 'SPT_Runtime/Mono.Cecil.dll'),
         '-OriginalPath', str(GAME / 'IL2CPP Dump/DummyDll/RenderStack.dll'), '-RecoveredPath', str(assembly),
         '-OutputPath', str(target)], out / 'contract-reader.log')
    original, recovered = json.loads(target.read_text(encoding='utf-8-sig'))
    original['types'].sort(key=lambda t: t['name'])
    recovered['types'].sort(key=lambda t: t['name'])
    for assembly in (original, recovered):
        for t in assembly['types']:
            t['methods'].sort(key=lambda m: m['signature'])
    if shape(original['types']) != shape(recovered['types']):
        raise ValueError('logical original/source contract differs: ' + str(target))
    if len(original['types']) != 7 or sum(len(t['methods']) for t in original['types']) != 18 or sum(len(t['fields']) for t in original['types']) != 36:
        raise ValueError('selected original logical declaration counts differ')
    return {'status': 'passed', 'types': 7, 'fields': 36, 'methods': 18,
            'details': identity(target), 'readerTemplate': identity(template), 'derivedReader': identity(helper),
            'methodOrderNormalization': 'Compare logical members by full signature; compiler-assigned method order and physical tokens are not original source-layout claims.',
            'fixtureNormalization': 'BurstCompileAttribute constructor signature and decoded argument/property/field names, types and values are compared; only assembly qualification of fixture-defined enum argument types is normalized. Other non-annotation custom attribute blobs remain byte-exact.'}


def main():
    out = ROOT / 'out/renderstack-blend-query/final'
    out.mkdir(parents=True, exist_ok=True)
    native = collect()
    if set(BODIES) != set(BEHAVIOR) or len(BODIES) != 18:
        raise ValueError('reviewed body inventory differs')
    run(['python', 'tools/recover_renderstack_blend_query.py'], out / 'source-check.log')
    runs = []
    for configuration in ['Release', 'Debug']:
        output = run(['dotnet', 'run', '--project', PROJECT, '--configuration', configuration], out / f'{configuration}-verification.log')
        match = re.search(r'^RENDERSTACK_BLEND_QUERY_MANAGED_OK checks=(\d+)$', output, re.M)
        if not match:
            raise ValueError('focused managed marker absent')
        runs.append({'configuration': configuration, 'checks': int(match[1]), 'status': 'passed', 'log': identity(out / f'{configuration}-verification.log')})
    contract = contracts(out)
    text = SOURCE.read_text()
    if 'UNRECOVERED IL2CPP BODY' in text:
        raise ValueError('complete query source still has unknown methods')
    methods = []
    for m in native['methods']:
        rid = m['token'] & 0xffffff
        attribute_end, start, end = member_body(text, m['token'])
        header = text[attribute_end:start]
        if not re.search(r'RVA\s*=\s*"' + re.escape(m['nativeRva']) + r'"', header):
            raise ValueError('source original/native address association differs')
        lines = text[start + 1:end - 1].strip().splitlines()
        expected_comments = ['// Reimplemented token=' + m['originalToken'] + ' nativeRVA=' + m['nativeRva'] + '.', '// Evidence: ' + NATIVE + '.']
        if [line.strip() for line in lines[:2]] != expected_comments:
            raise ValueError('source provenance comments differ')
        body = '\n'.join(lines[2:]).strip()
        if normalized(body) != normalized(BODIES[rid]):
            raise ValueError('source body differs from reviewed implementation')
        bodies = [{key: b[key] for key in ['va', 'rva', 'fileOffset', 'endExclusive', 'sha256']}
                  for b in native['nativeBodies'] if m['originalToken'] in b['originalTokens']]
        if not bodies:
            raise ValueError('native entry has no retained body')
        methods.append({'originalToken': m['originalToken'], 'dummyToken': m['originalToken'], 'methodIndex': m['methodIndex'],
                        'typeDefinitionIndex': m['typeDefinitionIndex'], 'declaringType': m['declaringType'],
                        'sourceFile': FILENAME, 'method': m['name'], 'signature': header.strip(), 'nativeRva': m['nativeRva'],
                        'nativeBodies': bodies, 'body': body, 'sourceBodyNormalizedSha256': hashlib.sha256(normalized(body).encode()).hexdigest(),
                        'status': 'managed-verified', 'behavior': BEHAVIOR[rid]})
    fields = 0
    for t in native['declarations']:
        for field in t['fields']:
            expected = field['nativeOffset'] - (0 if t['name'] == 'VolumeBlendQuery' else 16)
            pattern = r'\[Token\(Token\s*=\s*"0x0?' + f"{field['token']:X}" + r'"\)\]\s*\[FieldOffset\(Offset\s*=\s*"(0x[0-9A-Fa-f]+)"\)\]'
            match = re.search(pattern, text)
            if not match or int(match[1], 16) != expected:
                raise ValueError('native field offset differs from source annotation')
            fields += 1
    if fields != 36 or [row['value'] for row in native['floatConstants']] != [1.0, 0.5, -1.0]:
        raise ValueError('native field/constant evidence differs')
    sqrt = native['dependencyBodies'][0]['instructions']
    if not all(any(i['mnemonic'] == op for i in sqrt) for op in ['Cvtss2sd', 'Sqrtsd', 'Cvtpd2ps']):
        raise ValueError('float-rounded double square-root dependency differs')
    expected_dependencies = {('0x1872C3500', 'Sort'), ('0x1872C34F0', 'AddNoResize'), ('0x1872C3420', 'Run')}
    if not expected_dependencies <= {(row['va'], row.get('method', {}).get('method')) for row in native['metadataUsageSlots']}:
        raise ValueError('sort/list/job dependency binding differs')
    report = {'schemaVersion': 1, 'assembly': 'RenderStack', 'status': 'managed-verified', 'validationStatus': 'passed',
              'scope': 'Complete selected VolumeBlendQuery managed closure: eighteen original bodies across seven logical types, with original declarations and static native evidence.',
              'binary': native['binary'], 'metadata': native['metadata'], 'nativeEvidence': identity(ROOT / NATIVE),
              'proofTool': identity(Path(__file__)), 'sourcePublisher': identity(ROOT / 'tools/recover_renderstack_blend_query.py'),
              'methods': methods, 'sourceFiles': [{'file': FILENAME, **identity(SOURCE)}],
              'reviewedTypes': [{'declaringType': t['declaringType'], 'typeDefinitionIndex': t['typeDefinitionIndex'],
                                 'originalTypeToken': f"0x{t['token']:08X}", 'fieldCount': t['field_count'], 'methodCount': t['method_count'],
                                 'sourceFile': FILENAME, 'wholeTypeReimplemented': True, 'wholeAssemblyReimplemented': False}
                                for t in native['declarations']],
              'counts': {'types': 7, 'fields': 36, 'methods': 18, 'unknownBodiesInSelectedTypes': 0,
                         'nativeFragments': len(native['nativeBodies']), 'retainedDependencyBodies': len(native['dependencyBodies'])},
              'managedVerification': {'project': PROJECT, 'runs': runs,
                                      'sourceFiles': [identity(ROOT / PROJECT), identity(ROOT / 'tools/verify-renderstack-blend-query/Program.cs'), identity(ROOT / 'tools/verify-renderstack-blend-query/Fixtures.cs')],
                                      'dependencyFixtures': 'Explicit pinned NativeArray buffers, shared NativeList storage, finite-order pointer sorting, synchronous job runner, mathematics and volume-data/resize fixtures. No Unity or enclosing volume-system implementation is claimed.'},
              'contractComparison': {**contract, 'nativeFieldOffsetsChecked': fields},
              'limitations': ['Original client/native code was inspected as bytes and was never loaded or executed. Static recovered behavior is not observed client rendering.',
                             'The actual selected source is compiled and executed with clearly identified dependency fixtures, not the complete RenderStack assembly or Unity runtime.',
                             'Sort fixtures use .NET span sorting on finite total-order data. Native sort results for inconsistent NaN comparers, concurrent changes, invalid/aliasing native buffers, allocator exhaustion and extreme buffer sizes are not claimed.',
                             'NativeArrayUtils Resize/Dispose and engine/native collection internals remain dependency calls. Fixtures verify caller argument/order and ordinary effects rather than recovering those external implementations.',
                             'Uninitialized new native entries are not assigned invented original values; checks rely on explicit reset or already initialized cache state.',
                             'Annotation tokens identify original members; verifier physical metadata tokens are compiler-assigned.']}
    target = ROOT / 'evidence/renderstack-blend-query-recovery.json'
    target.write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'output': str(target), 'status': 'passed', 'types': 7, 'methods': 18, 'fields': fields, 'checksPerConfiguration': runs[0]['checks']}))


if __name__ == '__main__':
    main()

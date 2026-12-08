"""Verify actual recovered bounds, index-difference and target-pool utilities."""
import hashlib
import json
from pathlib import Path
import re
import subprocess

from inspect_buffers_recovery import identity
from inspect_renderstack_utility_next import collect
from recover_renderstack_volumes import member_body, normalized

ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
NATIVE = 'evidence/renderstack-utility-next-native.json'
PROJECT = 'tools/verify-renderstack-utility-next/VerifyRenderStackUtilityNext.csproj'
BEHAVIOR = {
    0x1265: 'Store min and max float2 bit patterns without normalization.',
    0x1266: 'Return component-wise center minus radius and center plus radius with single-precision arithmetic, retaining negative radii, infinities and NaNs.',
    0x1267: 'Test both ordered inclusive endpoint comparisons on both axes; NaN in any compared component fails the overlap.',
    0x12AA: 'Merge the caller-counted sorted input prefixes. Equal indices consume one from each side; emit unequal elements in encounter order and preserve duplicate multiplicity. Append remaining tails, then write added and removed counts to slots zero and one. Negative counts behave as empty prefixes. Does not sort or validate caller buffers.',
    0x12AB: 'Create an empty List<int>, request/reserve index zero through the private getter, then increment the cursor only after successful resolution.',
    0x12AC: 'Resolve the current index, increment cursor after success with int32 wrapping, and return the resolved identifier.',
    0x12AD: 'While the pool count is at most the requested index, resolve Shader.PropertyToID of the metadata string _TargetPool plus that requested index formatted using current culture, and append. Gaps repeat the same requested identifier. Return the indexed pool entry; negative indices throw through List indexing.',
    0x12AE: 'Set the cursor to zero, retaining cached identifiers.',
}

EXPECTED_BODIES = {'0x06001265': 'Min = min;\n        Max = max;', '0x06001266': 'return new Bounds2(new float2(center.x - radius, center.y - radius), new float2(center.x + radius, center.y + radius));', '0x06001267': 'return (Max.x >= other.Min.x & Max.y >= other.Min.y) & (other.Max.x >= Min.x & other.Max.y >= Min.y);', '0x060012AA': 'int oldIndex = 0;\n        int newIndex = 0;\n        int addedCount = 0;\n        int removedCount = 0;\n\n        while (oldIndex < OldCount && newIndex < NewCount)\n        {\n            int oldValue = OldIndices[oldIndex];\n            int newValue = NewIndices[newIndex];\n            if (oldValue == newValue)\n            {\n                oldIndex++;\n                newIndex++;\n            }\n            else if (oldValue < newValue)\n            {\n                RemovedIndices[removedCount++] = oldValue;\n                oldIndex++;\n            }\n            else\n            {\n                AddedIndices[addedCount++] = newValue;\n                newIndex++;\n            }\n        }\n\n        while (oldIndex < OldCount)\n        {\n            RemovedIndices[removedCount++] = OldIndices[oldIndex++];\n        }\n        while (newIndex < NewCount)\n        {\n            AddedIndices[addedCount++] = NewIndices[newIndex++];\n        }\n\n        Counts[0] = addedCount;\n        Counts[1] = removedCount;', '0x060012AB': 'm_Pool = new List<int>();\n        Get(m_Current);\n        m_Current = unchecked(m_Current + 1);', '0x060012AC': 'int result = Get(m_Current);\n        m_Current = unchecked(m_Current + 1);\n        return result;', '0x060012AD': 'while (m_Pool.Count <= i)\n        {\n            m_Pool.Add(Shader.PropertyToID("_TargetPool" + i));\n        }\n        return m_Pool[i];', '0x060012AE': 'm_Current = 0;'}



def run(command, log):
    process = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(process.stdout + process.stderr, encoding='utf-8')
    if process.returncode:
        raise ValueError(f'command failed: {log}')
    return process.stdout


def shape(value):
    if isinstance(value, list):
        return [shape(item) for item in value]
    if isinstance(value, dict):
        return {key: shape(item) for key, item in value.items() if key not in {'token', 'body'}}
    return value


def main():
    out = ROOT / 'out/renderstack-utility-next/final'
    out.mkdir(parents=True, exist_ok=True)
    native = collect()
    verifier_runs = []
    for configuration in ['Release', 'Debug']:
        output = run(['dotnet', 'run', '--project', PROJECT, '--configuration', configuration], out / f'{configuration}-verification.log')
        match = re.search(r'^RENDERSTACK_UTILITY_NEXT_MANAGED_OK checks=(\d+)$', output, re.M)
        if not match:
            raise ValueError('focused managed marker missing')
        verifier_runs.append({'configuration': configuration, 'checks': int(match[1]), 'status': 'passed',
                              'log': identity(out / f'{configuration}-verification.log')})
    contract_source = ROOT / 'tools/read_global_events_contracts.ps1'
    helper = out / 'read-selected-contracts.ps1'
    script = contract_source.read_text(encoding='utf-8-sig')
    before = 'types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    after = "types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -in @('RenderStackStructure.Utils.Bounds2','RenderStackStructure.Utils.SortedIndexDiffJob','RenderStackStructure.Utils.TargetPool') } | ForEach-Object {"
    if script.count(before) != 1:
        raise ValueError('contract reader template changed')
    # The dependency fixture defines the same named Burst enum contract in
    # the verification assembly. Compare its decoded named values instead of
    # the raw blob's assembly-qualified enum type name.
    raw_attribute = "        $_.Constructor.FullName + ':' + [Convert]::ToBase64String($_.GetBlob())"
    decoded_attribute = """        if ($_.AttributeType.FullName -eq 'Unity.Burst.BurstCompileAttribute') {
            $_.Constructor.FullName + ':args=' + (@($_.ConstructorArguments | ForEach-Object { $_.Type.FullName + '=' + $_.Value }) -join ',') + ';properties=' + (@($_.Properties | ForEach-Object { $_.Name + ':' + $_.Argument.Type.FullName + '=' + $_.Argument.Value } | Sort-Object) -join ',') + ';fields=' + (@($_.Fields | ForEach-Object { $_.Name + ':' + $_.Argument.Type.FullName + '=' + $_.Argument.Value } | Sort-Object) -join ',')
        } else {
            $_.Constructor.FullName + ':' + [Convert]::ToBase64String($_.GetBlob())
        }"""
    if script.count(raw_attribute) != 1:
        raise ValueError('contract attribute reader template changed')
    script = script.replace(raw_attribute, decoded_attribute)
    script = script.replace('$records=foreach($path', '$resolver=[Mono.Cecil.DefaultAssemblyResolver]::new()\n$resolver.AddSearchDirectory([IO.Path]::GetDirectoryName($OriginalPath))\n$resolver.AddSearchDirectory([IO.Path]::GetDirectoryName($RecoveredPath))\n$readerParameters=[Mono.Cecil.ReaderParameters]::new()\n$readerParameters.AssemblyResolver=$resolver\n$records=foreach($path')
    script = script.replace('[Mono.Cecil.AssemblyDefinition]::ReadAssembly($path)', '[Mono.Cecil.AssemblyDefinition]::ReadAssembly($path,$readerParameters)')
    helper.write_text(script.replace(before, after), encoding='utf-8')
    contracts = out / 'selected-contracts.json'
    assembly = ROOT / 'out/managed/VerifyRenderStackUtilityNext/Release/net9.0/GameAssembly.RenderStackUtilityNext.Verification.dll'
    run(['pwsh', '-NoProfile', '-File', str(helper), '-CecilPath', str(GAME / 'SPT_Runtime/Mono.Cecil.dll'),
         '-OriginalPath', str(GAME / 'IL2CPP Dump/DummyDll/RenderStack.dll'), '-RecoveredPath', str(assembly),
         '-OutputPath', str(contracts)], out / 'contract-reader.log')
    original, recovered = json.loads(contracts.read_text(encoding='utf-8-sig'))
    original['types'].sort(key=lambda t: t['name'])
    recovered['types'].sort(key=lambda t: t['name'])
    if shape(original['types']) != shape(recovered['types']):
        raise ValueError(f'logical selected declaration contract differs: {contracts}')
    if len(original['types']) != 3 or sum(len(t['methods']) for t in original['types']) != 8:
        raise ValueError('logical contract count differs')
    methods, sources = [], {}
    for m in native['methods']:
        filename = 'RenderStackStructure/Utils/' + m['declaringType'].rsplit('.', 1)[-1] + '.cs'
        path = ROOT / 'src/RenderStack' / filename
        text = path.read_text(encoding='utf-8-sig')
        token = m['originalToken']
        attribute_end, start, end = member_body(text, m['token'])
        header = text[attribute_end:start]
        if not re.search(r'RVA\s*=\s*"' + re.escape(m['nativeRva']) + r'"', header):
            raise ValueError('source original/native address association differs')
        lines = text[start + 1:end - 1].strip().splitlines()
        expected_comments = ['// Reimplemented token=' + token + ' nativeRVA=' + m['nativeRva'] + '.', '// Evidence: ' + NATIVE + '.']
        if [line.strip() for line in lines[:2]] != expected_comments:
            raise ValueError('source provenance comments differ')
        body = '\n'.join(lines[2:]).strip()
        if normalized(body) != normalized(EXPECTED_BODIES[token]):
            raise ValueError('source body differs from reviewed implementation: ' + token)
        if 'UNRECOVERED IL2CPP BODY' in text:
            raise ValueError('selected complete source type still has an unknown method')
        sources[filename] = identity(path)
        bodies = [{k: b[k] for k in ['va', 'rva', 'fileOffset', 'endExclusive', 'sha256']}
                  for b in native['nativeBodies'] if token in b['originalTokens']]
        if not bodies:
            raise ValueError('member lacks native body evidence')
        methods.append({'originalToken': token, 'dummyToken': token, 'methodIndex': m['methodIndex'],
                        'typeDefinitionIndex': m['typeDefinitionIndex'], 'declaringType': m['declaringType'],
                        'sourceFile': filename, 'method': m['name'], 'signature': header.strip(),
                        'nativeRva': m['nativeRva'], 'nativeBodies': bodies,
                        'body': body, 'sourceBodyNormalizedSha256': hashlib.sha256(normalized(body).encode()).hexdigest(),
                        'status': 'managed-verified', 'behavior': BEHAVIOR[int(token, 16) & 0xffffff]})
    fields_checked = 0
    for t in native['declarations']:
        text = (ROOT / 'src/RenderStack/RenderStackStructure/Utils' / (t['name'] + '.cs')).read_text()
        for f in t['fields']:
            expected = f['nativeOffset'] - (16 if t['name'] in {'Bounds2', 'SortedIndexDiffJob'} else 0)
            pattern = r'\[Token\(Token\s*=\s*"0x0?' + f"{f['token']:X}" + r'"\)\]\s*\[FieldOffset\(Offset\s*=\s*"(0x[0-9A-Fa-f]+)"\)\]'
            match = re.search(pattern, text)
            if not match or int(match[1], 16) != expected:
                raise ValueError('native field offsets differ from source annotations')
            fields_checked += 1
    if not any(row.get('literal') == '_TargetPool' and row['va'] == '0x1872C7740' for row in native['metadataUsageSlots']):
        raise ValueError('target pool name literal binding differs')
    if not any(row['va'] == '0x1854BF930' and row['type'] == 'UnityEngine.Shader' and row['method'] == 'PropertyToID' for row in native['managedCallCandidates']):
        raise ValueError('target pool shader-call binding differs')
    report = {'schemaVersion': 1, 'assembly': 'RenderStack', 'status': 'managed-verified', 'validationStatus': 'passed',
              'scope': 'Eight original RenderStack utility method bodies and the logical declarations of three selected types.',
              'binary': native['binary'], 'metadata': native['metadata'],
              'nativeEvidence': identity(ROOT / NATIVE), 'proofTool': identity(Path(__file__)),
              'methods': methods, 'sourceFiles': [{'file': key, **value} for key, value in sorted(sources.items())],
              'reviewedTypes': [{'declaringType': t['namespace'] + '.' + t['name'],
                                 'typeDefinitionIndex': t['typeDefinitionIndex'], 'originalTypeToken': f"0x{t['token']:08X}",
                                 'fieldCount': t['field_count'], 'methodCount': t['method_count'],
                                 'sourceFile': 'RenderStackStructure/Utils/' + t['name'] + '.cs',
                                 'wholeTypeReimplemented': True, 'wholeAssemblyReimplemented': False}
                                for t in native['declarations']],
              'counts': {'types': 3, 'fields': 11, 'methods': 8, 'unknownBodiesInSelectedTypes': 0},
              'managedVerification': {'project': PROJECT, 'sourceFiles': [identity(ROOT / PROJECT), identity(ROOT / 'tools/verify-renderstack-utility-next/Program.cs'), identity(ROOT / 'tools/verify-renderstack-utility-next/Fixtures.cs')],
                                      'runs': verifier_runs, 'dependencyFixtures': 'Explicit float2, NativeArray, IJob, Burst and Shader fixtures in tools/verify-renderstack-utility-next/Fixtures.cs. NativeArray buffer behavior is compared only for valid caller buffers; Shader fixture records calls, returns test identifiers and injects failure. These are not recovered Unity implementations.'},
              'contractComparison': {'status': 'passed', 'types': 3, 'methods': 8, 'fields': 11,
                                     'fieldOffsetsAndDefaultsChecked': fields_checked, 'retainedContracts': identity(contracts),
                                     'readerTemplate': identity(contract_source), 'derivedReader': identity(helper),
                                     'fixtureNormalization': 'BurstCompileAttribute is compared by constructor signature and decoded argument/property/field types, names and values, excluding the fixture assembly qualification of its enum. All other non-annotation custom attributes retain exact serialized blobs.'},
              'limitations': ['Original client/native code was read as bytes and was never loaded or executed.',
                             'Focused managed checks execute the actual three recovered source files; the full RenderStack assembly is not compiled.',
                             'NativeArray accesses are unchecked native pointers. Invalid or aliasing buffer behavior, allocator exhaustion, concurrent mutation, engine Shader.PropertyToID implementation and inaccessible extreme pool sizes are not tested.',
                             'Annotation metadata associates original tokens; physical tokens in the isolated verifier are assigned by its compiler.']}
    target = ROOT / 'evidence/renderstack-utility-next-recovery.json'
    target.write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'output': str(target), 'types': 3, 'methods': 8, 'fields': 11,
                      'checksPerConfiguration': verifier_runs[0]['checks'], 'status': 'passed'}))


if __name__ == '__main__':
    main()

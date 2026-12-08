"""Rebind generic VolumeValue behavior, execute actual source, and check its contract."""
import hashlib
import json
from pathlib import Path
import re
import subprocess

from inspect_buffers_recovery import identity
from inspect_renderstack_volume_value import collect
from recover_renderstack_volumes import member_body, normalized

ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
SOURCE = 'RenderStackStructure/Core/VolumeValue.cs'
PROJECT = 'tools/verify-renderstack-volume-value/VerifyRenderStackVolumeValue.csproj'
PROOF = 'evidence/renderstack-volume-value-recovery.json'


EXPECTED = {'0x060019C7': 'return _baseline;',
 '0x060019C8': '_normalize(ref value);\n'
               'if (_baseline.Equals(value))\n'
               '{\n'
               '    return;\n'
               '}\n'
               '_baseline = value;\n'
               'if (_bindings == 0 || !_applied)\n'
               '{\n'
               '    SetCurrent(in value);\n'
               '}\n'
               'm_BaselineChanged?.Invoke();',
 '0x060019C9': 'return ref _current;',
 '0x060019CA': 'Action observed = m_BaselineChanged;\n'
               'Action expected;\n'
               'do\n'
               '{\n'
               '    expected = observed;\n'
               '    Action updated = (Action)Delegate.Combine(expected, value);\n'
               '    observed = Interlocked.CompareExchange(ref m_BaselineChanged, updated, expected);\n'
               '}\n'
               'while (!ReferenceEquals(observed, expected));',
 '0x060019CB': 'Action observed = m_BaselineChanged;\n'
               'Action expected;\n'
               'do\n'
               '{\n'
               '    expected = observed;\n'
               '    Action updated = (Action)Delegate.Remove(expected, value);\n'
               '    observed = Interlocked.CompareExchange(ref m_BaselineChanged, updated, expected);\n'
               '}\n'
               'while (!ReferenceEquals(observed, expected));',
 '0x060019CC': 'Action observed = m_CurrentChanged;\n'
               'Action expected;\n'
               'do\n'
               '{\n'
               '    expected = observed;\n'
               '    Action updated = (Action)Delegate.Combine(expected, value);\n'
               '    observed = Interlocked.CompareExchange(ref m_CurrentChanged, updated, expected);\n'
               '}\n'
               'while (!ReferenceEquals(observed, expected));',
 '0x060019CD': 'Action observed = m_CurrentChanged;\n'
               'Action expected;\n'
               'do\n'
               '{\n'
               '    expected = observed;\n'
               '    Action updated = (Action)Delegate.Remove(expected, value);\n'
               '    observed = Interlocked.CompareExchange(ref m_CurrentChanged, updated, expected);\n'
               '}\n'
               'while (!ReferenceEquals(observed, expected));',
 '0x060019CE': '_normalize = normalize ?? throw new ArgumentNullException(nameof(normalize));\n'
               '_normalize(ref value);\n'
               '_baseline = value;\n'
               '_current = value;',
 '0x060019CF': '_bindings = unchecked(_bindings + 1);',
 '0x060019D0': 'if (_bindings == 0)\n'
               '{\n'
               '    throw new InvalidOperationException("Volume value is not bound");\n'
               '}\n'
               '_bindings = unchecked(_bindings - 1);\n'
               'if (_bindings == 0)\n'
               '{\n'
               '    _applied = false;\n'
               '    SetCurrent(in _baseline);\n'
               '}',
 '0x060019D1': 'Staged = _baseline;',
 '0x060019D2': '_normalize(ref Staged);\n_applied = true;\nSetCurrent(in Staged);',
 '0x060019D3': 'm_BaselineChanged = null;\nm_CurrentChanged = null;',
 '0x060019D4': 'if (_current.Equals(value))\n{\n    return;\n}\n_current = value;\nm_CurrentChanged?.Invoke();'}

def run(command, log):
    result = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(result.stdout + result.stderr, encoding='utf-8')
    if result.returncode:
        raise ValueError(f'command failed: {log}')
    return result.stdout


def shape(value):
    if isinstance(value, list):
        return [shape(row) for row in value]
    if isinstance(value, dict):
        return {key: shape(row) for key, row in value.items() if key not in {'token', 'body'}}
    return value


def main():
    output = ROOT / 'out/renderstack-volume-value/final'
    output.mkdir(parents=True, exist_ok=True)
    native = collect()
    source_path = ROOT / 'src/RenderStack' / SOURCE
    source_identity = identity(source_path)
    text = source_path.read_text(encoding='utf-8-sig')
    template = ROOT / 'tools/read_global_events_contracts.ps1'
    script = template.read_text(encoding='utf-8-sig')
    before = 'types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    after = "types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName.StartsWith('RenderStackStructure.Core.VolumeValue`1') } | ForEach-Object {"
    if script.count(before) != 1:
        raise ValueError('contract reader template changed')
    helper = output / 'read-selected-contracts.ps1'
    helper.write_text(script.replace(before, after), encoding='utf-8')
    input_paths = [source_path, ROOT / PROJECT, ROOT / 'tools/verify-renderstack-volume-value/Program.cs',
                   ROOT / 'Directory.Build.props', ROOT / 'tools/Prepare-AnimationReferences.ps1',
                   ROOT / 'tools/recover_renderstack_volumes.py',
                   Path(__file__), template, helper]
    inputs = [identity(path) for path in input_paths]
    runs = []
    for configuration in ['Release', 'Debug']:
        log = output / (configuration + '.log')
        result = run(['dotnet', 'run', '--project', PROJECT, '-c', configuration, '--verbosity', 'quiet'], log)
        match = re.search(r'^RENDERSTACK_VOLUME_VALUE_OK checks=(\d+)$', result, re.M)
        if not match:
            raise ValueError('managed verification marker missing')
        runs.append({'configuration': configuration, 'checks': int(match[1]), 'status': 'passed', 'log': identity(log)})
    contracts = output / 'selected-contracts.json'
    assembly = ROOT / 'out/managed/VerifyRenderStackVolumeValue/Release/net9.0/GameAssembly.RenderStackVolumeValue.Verification.dll'
    run(['pwsh', '-NoProfile', '-File', str(helper), '-CecilPath', str(GAME / 'SPT_Runtime/Mono.Cecil.dll'),
         '-OriginalPath', str(GAME / 'IL2CPP Dump/DummyDll/RenderStack.dll'), '-RecoveredPath', str(assembly),
         '-OutputPath', str(contracts)], output / 'contracts.log')
    original, recovered = json.loads(contracts.read_text(encoding='utf-8-sig'))
    original['types'].sort(key=lambda row: row['name'])
    recovered['types'].sort(key=lambda row: row['name'])
    original_value = next(t for t in original['types'] if t['name'] == 'RenderStackStructure.Core.VolumeValue`1')
    recovered_value = next(t for t in recovered['types'] if t['name'] == original_value['name'])
    differences = []
    # The generated C# already renamed explicit event backing fields to avoid
    # collisions with event identifiers. Require their exact original tokens.
    for original_name in ['BaselineChanged', 'CurrentChanged']:
        old = next(f for f in original_value['fields'] if f['name'] == original_name)
        new = next(f for f in recovered_value['fields'] if f['name'] == 'm_' + original_name)
        original_field = next(f for f in native['declarations'][0]['fields'] if f['name'] == original_name)
        annotation = f"[Token(Token = \"0x{original_field['token']:X}\")]"
        if not re.search(re.escape(annotation) + r'.*?\b' + re.escape(new['name']) + r'\s*;', text, re.S):
            raise ValueError('explicit backing field lacks original token')
        differences.append({'kind': 'preexisting-generated-backing-field-name', 'originalFieldToken': f"0x{original_field['token']:08X}",
                            'originalName': original_name, 'sourceName': new['name']})
        old['name'] = new['name']
    old_current = next(p for p in original_value['properties'] if p['name'] == 'Current')
    new_current = next(p for p in recovered_value['properties'] if p['name'] == 'Current')
    readonly_attribute = 'System.Void System.Runtime.CompilerServices.IsReadOnlyAttribute::.ctor():AQAAAA=='
    if readonly_attribute not in old_current['attributes'] or old_current['attributes'] != new_current['attributes']:
        raise ValueError('original Current property readonly contract is absent or changed')
    modifier = ' modreq(System.Runtime.InteropServices.InAttribute)'
    if old_current['type'] != 'T&' or new_current['type'] != 'T&' + modifier:
        raise ValueError('unexpected readonly reference representation')
    for key in ['type', 'get']:
        if new_current[key].count(modifier) != 1 or new_current[key].replace(modifier, '') != old_current[key]:
            raise ValueError('Current readonly representation differs beyond the compiler modifier')
        new_current[key] = new_current[key].replace(modifier, '')
    old_getter = next(m for m in original_value['methods'] if '::get_Current()' in m['signature'])
    new_getter = next(m for m in recovered_value['methods'] if '::get_Current()' in m['signature'])
    if new_getter['signature'].replace(modifier, '') != old_getter['signature']:
        raise ValueError('Current getter signature differs')
    new_getter['signature'] = new_getter['signature'].replace(modifier, '')
    differences.append({'kind': 'readonly-reference-compiler-modifier', 'originalMethodToken': '0x060019C9',
                        'originalPropertyHasIsReadOnlyAttribute': True,
                        'originalExtractedReturn': 'T&', 'recoveredReturn': 'T&' + modifier,
                        'meaning': 'The original property readonly attribute is preserved; compiling ref readonly adds its required return modifier and return IsReadOnlyAttribute omitted by the extracted API DLL.'})
    if shape(original['types']) != shape(recovered['types']):
        raise ValueError(f'logical VolumeValue/Normalizer declaration differs: {contracts}')
    if len(original['types']) != 2:
        raise ValueError('unexpected VolumeValue logical type count')
    expected_literals = {'normalize', 'Volume value is not bound'}
    if not expected_literals.issubset({row.get('literal') for row in native['metadataUsageSlots']}):
        raise ValueError('native exception literals do not bind')
    methods = []
    owner = native['declarations'][0]
    for method in owner['methods']:
        token = method['tokenHex']
        _, start, end = member_body(text, method['token'])
        import textwrap
        lines = textwrap.dedent(text[start + 1:end - 1]).strip().splitlines()
        provenance = [f'// Reimplemented token={token}; native variants in evidence/renderstack-volume-value-native.json.', f'// Evidence: {PROOF}.']
        if lines[:2] != provenance:
            raise ValueError('reviewed member/provenance association differs: ' + token)
        body = '\n'.join(lines[2:]).strip()
        if normalized(body) != normalized(EXPECTED[token]):
            raise ValueError('reviewed body differs: ' + token)
        if 'UNRECOVERED IL2CPP BODY' in body:
            raise ValueError('reviewed body marker differs: ' + token)
        native_bodies = [row for row in native['nativeBodies'] if method['methodIndex'] in row['methodIndices']]
        if not native_bodies:
            raise ValueError('original generic registration/body missing: ' + token)
        methods.append({'originalToken': token, 'dummyToken': token, 'methodIndex': method['methodIndex'],
                        'typeDefinitionIndex': owner['typeDefinitionIndex'],
                        'declaringType': owner['namespace'] + '.' + owner['name'], 'sourceFile': SOURCE,
                        'method': method['name'], 'body': EXPECTED[token], 'nativeBodies': native_bodies,
                        'sourceBodyTokensSha256': hashlib.sha256(normalized(body).encode()).hexdigest(),
                        'status': 'managed-verified'})
    # Bind source field annotations and original metadata names, keeping generic
    # runtime field-layout interpretation separate from dummy offset zeroes.
    for field in owner['fields']:
        token = f"0x{field['token']:X}"
        source_name = 'm_' + field['name'] if field['name'] in {'BaselineChanged', 'CurrentChanged'} else field['name']
        if not re.search(r'\[Token\(Token = "' + token + r'"\)\].*?\b' + re.escape(source_name) + r'\s*;', text, re.S):
            raise ValueError('original field declaration annotation missing')
    for recorded in inputs + native['readerInputs'] + [native['binary'], native['metadata'], native['registration']]:
        if identity(Path(recorded['path']))['sha256'] != recorded['sha256']:
            raise ValueError('input changed during verification: ' + recorded['path'])
    if identity(source_path) != source_identity:
        raise ValueError('source changed during verification')
    report = {'schemaVersion': 1, 'assembly': 'RenderStack', 'status': 'managed-verified',
              'scope': 'Fourteen generic VolumeValue concrete bodies and complete logical VolumeValue/Normalizer declarations.',
              'binary': native['binary'], 'metadata': native['metadata'],
              'nativeEvidence': identity(ROOT / 'evidence/renderstack-volume-value-native.json'),
              'proofTool': identity(Path(__file__)), 'verificationInputs': inputs, 'currentReadonlyAttributes': native['currentReadonlyAttributes'],
              'methods': methods, 'sourceFiles': [{'sourceFile': SOURCE, 'sha256': source_identity['sha256']}],
              'reviewedTypes': [{'declaringType': owner['namespace'] + '.' + owner['name'],
                                 'typeDefinitionIndex': owner['typeDefinitionIndex'], 'originalTypeToken': f"0x{owner['token']:08X}",
                                 'fieldCount': owner['field_count'], 'methodCount': owner['method_count'], 'sourceFile': SOURCE}],
              'contractComparison': {'status': 'passed', 'typesCompared': 2, 'concreteMethods': 14,
                                     'runtimeDelegateDeclarations': 4, 'fields': 8,
                                     'retainedContracts': identity(contracts), 'readerTemplate': identity(template), 'derivedReader': identity(helper)},
              'metadataRepresentationDifferences': differences,
              'managedVerification': {'project': PROJECT, 'runs': runs, 'dependencyFixtures': 'None; actual VolumeValue source executes with framework delegates, Interlocked and IEquatable. Annotation DLL is provenance checked.'},
              'reviewDecisions': [
                  'Constructor rejects a null normalizer, stores it before invocation, normalizes a local value and copies it to baseline/current; staged remains default.',
                  'Baseline normalization precedes equality on the actual existing baseline receiver. Commit baseline, conditionally set current, then notify baseline. Exceptions retain earlier state changes.',
                  'Current is a readonly reference to the field. Equality is constrained IEquatable<T> on the existing mutable field, not an assumed symmetric comparison.',
                  'Bind increments unchecked. Unbind rejects zero only, decrements unchecked, clears applied at the last binding then restores current from the aliased baseline field.',
                  'Stage copies baseline only. ApplyStaged normalizes the actual staged field, sets applied then commits current. Dispose clears both event fields only.',
                  'Event additions/removals use Delegate.Combine/Remove and Interlocked.CompareExchange loops with reference-identity retry conditions.',
                  'Compiler-folded cold fragments can belong to multiple entry graphs. Reachability excludes bytes after the proven no-normal-return exception helper.'],
              'limitations': [
                  'Original native code was read as bytes and never loaded or executed.',
                  'Native generic sharing/GC barriers are expressed with managed generic assignments; JIT layout, allocation exhaustion and native GC execution are not reproduced.',
                  'All 21 relocated SetCurrent direct tail bodies are retained and compared with registered instantiations, including three explicit ABI-only normalizations. Indirect delegate dispatch follows recorded managed contracts; original execution is unobserved.',
                  'Threaded tests cover event subscription CAS behavior; value updates and disposal have no added thread-safety guarantees.']}
    (ROOT / PROOF).write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'status': 'passed', 'methods': len(methods), 'fullyReviewedTypes': 1, 'checksPerConfiguration': runs[0]['checks']}))


if __name__ == '__main__':
    main()

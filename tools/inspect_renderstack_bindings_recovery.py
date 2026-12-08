"""Rebind reviewed generic binding bodies and verify the actual source."""
import hashlib
import json
from pathlib import Path
import re
import subprocess
from inspect_buffers_recovery import identity
from inspect_renderstack_bindings import collect
from recovery_source_checks import code_tokens, token_attribute
ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
PROJECT = 'tools/verify-renderstack-bindings/VerifyRenderStackBindings.csproj'
PROOF = 'evidence/renderstack-bindings-recovery.json'
EXPECTED = {'0x0600101F': 'Binding<T> binding = new Binding<T>(this, resolve);\nbinding.SetSource(value);\n_bindings.Add(binding);', '0x06001020': '_bindings.Add(new Binding<T>(this, resolve, collect));', '0x06001021': '_bindings.Add(new Binding<T>(this, resolve, select: select));', '0x06001022': 'return parameter.Resolve(this, baseline);', '0x06001039': '_values = new List<VolumeValue<T>>();\n_entries = Array.Empty<VolumeValue<T>>();\n_owner = owner;\n_resolve = resolve;\n_collect = collect;\n_select = select;', '0x0600103A': 'foreach (VolumeValue<T> value in _entries)\n{\n    if (enabled)\n    {\n        value.Bind();\n    }\n    else\n    {\n        value.Unbind();\n    }\n}', '0x0600103B': '_values.Clear();\nif (value != null)\n{\n    _values.Add(value);\n}\nBindValues();', '0x0600103C': 'if (_collect == null)\n{\n    ((IBinding)this).Refresh(stack);\n    return;\n}\n_values.Clear();\n_collect(stack, _values);\nBindValues();', '0x0600103D': 'if (_select != null)\n{\n    SetSource(stack != null ? _select(stack) : null);\n}', '0x0600103E': 'foreach (VolumeValue<T> value in _entries)\n{\n    value.Stage();\n}', '0x0600103F': 'foreach (VolumeValue<T> value in _entries)\n{\n    _resolve(state, ref value.Staged);\n}', '0x06001040': 'foreach (VolumeValue<T> value in _entries)\n{\n    value.ApplyStaged();\n}', '0x06001041': 'foreach (VolumeValue<T> value in _entries)\n{\n    Unbind(value);\n}\n_entries = Array.Empty<VolumeValue<T>>();\n_values.Clear();', '0x06001042': 'for (int i = 0; i < _values.Count; i++)\n{\n    if (_values[i] == null || _values.IndexOf(_values[i]) != i)\n    {\n        _values.RemoveAt(i--);\n    }\n}\nbool unchanged = _values.Count == _entries.Length;\nif (unchanged)\n{\n    for (int i = 0; i < _values.Count; i++)\n    {\n        unchanged = _values[i] == _entries[i];\n        if (!unchanged)\n        {\n            break;\n        }\n    }\n}\nif (unchanged)\n{\n    return;\n}\nVolumeValue<T>[] entries = _values.ToArray();\nforeach (VolumeValue<T> value in entries)\n{\n    if (Array.IndexOf(_entries, value) < 0)\n    {\n        if (_owner.Enabled)\n        {\n            value.Bind();\n        }\n        value.BaselineChanged += _owner.OnBaselineChanged;\n    }\n}\nforeach (VolumeValue<T> value in _entries)\n{\n    if (!_values.Contains(value))\n    {\n        Unbind(value);\n    }\n}\n_entries = entries;\n_owner.OnBaselineChanged();', '0x06001043': 'value.BaselineChanged -= _owner.OnBaselineChanged;\nif (_owner.Enabled)\n{\n    value.Unbind();\n}'}


def run(command, log):
    result = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(result.stdout + result.stderr, encoding='utf-8')
    if result.returncode:
        raise ValueError('Command failed: ' + str(log))
    return result.stdout


def shape(method):
    result = {k: v for k, v in method.items() if k not in {'body', 'token', 'annotationToken'}}
    # The extracted dummy has Optional|HasDefault but no Constant row for two
    # nullable callback arguments. C# preserves Optional without that orphan bit.
    token = int(method.get('annotationToken') or method['token'], 16)
    result['parameters'] = [{**p, 'flags': p['flags'] & ~0x1000 if token == 0x06001039 and p['name'] in {'collect', 'select'} and not p['hasConstant'] else p['flags']} for p in method['parameters']]
    return result


def main():
    out = ROOT / 'out/renderstack-bindings/final'
    out.mkdir(parents=True, exist_ok=True)
    native = collect()
    runs = []
    for configuration in ['Release', 'Debug']:
        log = out / (configuration + '-verification.log')
        output = run(['dotnet', 'run', '--project', PROJECT, '--configuration', configuration, '--verbosity', 'quiet'], log)
        match = re.search(r'^RENDERSTACK_BINDINGS_MANAGED_OK checks=(\d+)$', output, re.M)
        if not match:
            raise ValueError('Managed marker absent')
        runs.append({'configuration': configuration, 'checks': int(match[1]), 'status': 'passed', 'log': identity(log)})
    template = ROOT / 'tools/read_global_events_contracts.ps1'
    script = template.read_text(encoding='utf-8-sig')
    before = 'types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    after = "types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -like 'RenderStackStructure.Volumes.VolumePropertyState*' -or $_.FullName -like 'RenderStackStructure.Volumes.VolumePropertySet*' } | ForEach-Object {"
    if script.count(before) != 1:
        raise ValueError('Contract reader template changed')
    script = script.replace(before, after)
    before = "signature=$_.FullName;token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());"
    after = "signature=$_.FullName;annotationToken=($_.CustomAttributes | Where-Object { $_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute' } | ForEach-Object { $_.Fields | Where-Object Name -eq 'Token' | ForEach-Object { $_.Argument.Value } });token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());"
    if script.count(before) != 1:
        raise ValueError('Contract method template changed')
    helper = out / 'read-selected-contracts.ps1'
    helper.write_text(script.replace(before, after), encoding='utf-8')
    contracts = out / 'selected-contracts.json'
    assembly = ROOT / 'out/managed/VerifyRenderStackBindings/Release/net9.0/GameAssembly.RenderStackBindings.Verification.dll'
    run(['pwsh', '-NoProfile', '-File', str(helper), '-CecilPath', str(GAME / 'SPT_Runtime/Mono.Cecil.dll'), '-OriginalPath', str(GAME / 'IL2CPP Dump/DummyDll/RenderStack.dll'), '-RecoveredPath', str(assembly), '-OutputPath', str(contracts)], out / 'contract-reader.log')
    original, recovered = json.loads(contracts.read_text(encoding='utf-8-sig'))
    original_methods = {int(m['token'], 16): m for t in original['types'] for m in t['methods']}
    recovered_methods = {int(m['annotationToken'], 16): m for t in recovered['types'] for m in t['methods'] if m['annotationToken']}
    for token in EXPECTED:
        if shape(original_methods[int(token, 16)]) != shape(recovered_methods[int(token, 16)]):
            raise ValueError('Selected method declaration differs: ' + token)
    original_binding = next(t for t in original['types'] if t['name'].endswith('/IBinding'))
    recovered_binding = next(t for t in recovered['types'] if t['name'].endswith('/IBinding'))
    if [shape(m) for m in original_binding['methods']] != [shape(m) for m in recovered_binding['methods']]:
        raise ValueError('Original binding dispatch interface differs')
    methods = []
    relative = 'RenderStackStructure/Volumes/VolumePropertyState.cs'
    source = ROOT / 'src/RenderStack' / relative
    text = source.read_text(encoding='utf-8-sig')
    import textwrap
    for t in native['declarations']:
        for m in t['methods']:
            token = m['tokenHex']
            attribute = token_attribute(text, token)
            start = text.index('{', attribute.end())
            cursor, depth = start + 1, 1
            while depth:
                depth += (text[cursor] == '{') - (text[cursor] == '}')
                cursor += 1
            lines = textwrap.dedent(text[start + 1:cursor - 1]).strip().splitlines()
            expected_comments = ['// Reimplemented token=' + token + '; native variants in evidence/renderstack-bindings-native.json.', '// Evidence: ' + PROOF + '.']
            if lines[:2] != expected_comments:
                raise ValueError('Original token/provenance association differs: ' + token)
            body = '\n'.join(lines[2:]).strip()
            if code_tokens(body) != code_tokens(EXPECTED[token]):
                raise ValueError('Reviewed binding statement changed: ' + token)
            bound = [b for b in native['nativeBodies'] if m['methodIndex'] in b['methodIndices']]
            if not bound:
                raise ValueError('Original generic method lacks native registration: ' + token)
            owner = 'RenderStackStructure.Volumes.VolumePropertyState' + ('/Binding`1' if t['name'] == 'Binding`1' else '')
            methods.append({'originalToken': token, 'dummyToken': token, 'methodIndex': m['methodIndex'], 'typeDefinitionIndex': t['typeDefinitionIndex'], 'declaringType': owner, 'sourceFile': relative, 'method': m['name'], 'nativeRvas': list(dict.fromkeys(b['rva'] for b in bound)), 'nativeBodies': bound, 'body': body, 'sourceBodyTokensSha256': hashlib.sha256(json.dumps(code_tokens(body)).encode()).hexdigest(), 'status': 'managed-verified'})
    sources = {relative: identity(source)}
    fields_checked = 0
    report = {'schemaVersion': 1, 'assembly': 'RenderStack', 'status': 'managed-verified', 'validationStatus': 'passed', 'scope': 'Fifteen original generic methods covering volume bindings, source collection, baseline subscriptions and typed resolution.', 'binary': native['binary'], 'metadata': native['metadata'], 'nativeEvidence': identity(ROOT / 'evidence/renderstack-bindings-native.json'), 'proofTool': identity(Path(__file__)), 'methods': methods, 'sourceFiles': [{'file': key, **value} for key, value in sorted(sources.items())],
        'managedVerification': {'project': PROJECT, 'runs': runs, 'sourceFiles': [identity(ROOT / PROJECT), identity(ROOT / 'tools/verify-renderstack-bindings/Program.cs'), identity(ROOT / 'tools/verify-renderstack-bindings/Fixtures.cs')], 'dependencyFixtures': 'Actual VolumePropertyState, VolumeValue, VolumeParameter, VolumeLinearParameter, VolumeFloat, VolumeChoice and VolumeTime source executes together. Explicit fixtures supply Unity data/math and the property/stack boundary.'},
        'contractComparison': {'status': 'passed', 'scope': 'Selected generic method signatures, logical flags/defaults, generic constraints and seven original IBinding slots; no complete-type claim.', 'methods': len(methods), 'bindingInterfaceMethods': 7, 'fieldOffsetsChecked': fields_checked, 'retainedContracts': identity(contracts), 'readerTemplate': identity(template), 'derivedReader': identity(helper)},
        'reviewDecisions': ['The three Add overloads create and append bindings; direct-value Add establishes its source before appending. Collector/selector Add defer source lookup until binding/refresh.', 'Binding construction allocates an empty list and empty array before storing owner, resolver, collector and selector.', 'SetEnabled invokes Bind or Unbind for each captured entry. Stage, Evaluate and Apply traverse captured arrays and preserve callback failures and ref staged-value mutations.', 'Bind prioritizes the collector. Without one it calls interface Refresh; Refresh invokes the selector only for a nonnull stack and then SetSource.', 'BindValues removes nulls/duplicates, compares ordered reference identity, binds/subscribes additions before releasing removals, then replaces entries and dirties owner. Failures preserve preceding partial effects.', 'Unbind removes the owner baseline event before conditionally releasing the value. Dispose clears entries/list only after all releases succeed.', 'Typed Resolve delegates to the original parameter resolver, retaining null, bounds and generic-state cast failures.'],
        'representationRepairs': [], 'metadataRepresentationDifferences': [{'originalMethodToken': '0x06001039', 'parameter': name, 'originalFlags': '0x1010', 'recoveredFlags': '0x0010', 'constantRowsPresent': False, 'meaning': 'Original extracted dummy sets HasDefault without a Constant row. C# preserves Optional but cannot emit the orphan HasDefault bit; nullable callback omission behavior is preserved.'} for name in ['collect', 'select']],
        'actualSourceDependencies': [identity(ROOT / 'src/RenderStack/RenderStackStructure' / (name + '.cs')) for name in ['Core/VolumeValue', 'Volumes/VolumeParameter', 'Volumes/VolumeLinearParameter', 'Volumes/VolumeFloat', 'Volumes/VolumeChoice', 'Volumes/VolumeTime', 'Volumes/RenderStackVolumeOperation']],
        'limitations': ['Original client/native code was read as bytes and never loaded or executed.', 'The actual binding, value and parameter source executes together with explicit Unity data/math and property/stack fixtures; complete RenderStack compilation/rendering is not established.', 'Fifteen original generic definitions are promoted once each; 385 registered instantiations and shared/specialized native entries do not increase original method counts.', 'Generic source retains original zero FieldOffset placeholders; concrete value layouts are interpreted from retained native variants and original generic-context contracts rather than claiming one universal offset for T.', 'Native allocation exhaustion, runtime GC write barriers and arbitrary unregistered AOT instantiations are not executed.', 'Only selected concrete methods are promoted; enclosing types/assembly remain mixed.']}
    (ROOT / PROOF).write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'output': PROOF, 'methods': len(methods), 'checksPerConfiguration': runs[0]['checks'], 'status': 'passed'}))


if __name__ == '__main__':
    main()

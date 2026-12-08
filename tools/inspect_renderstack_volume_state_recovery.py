"""Rebind reviewed native volume-state bodies and verify the actual source."""
import hashlib
import json
from pathlib import Path
import re
import subprocess
from inspect_buffers_recovery import identity
from inspect_renderstack_volume_state import collect
from recovery_source_checks import code_tokens, extract_body
ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
PROJECT = 'tools/verify-renderstack-volume-state/VerifyRenderStackVolumeState.csproj'
PROOF = 'evidence/renderstack-volume-state-recovery.json'
EXPECTED = {'0x06001018': 'State = state;', '0x06001019': 'Start = start;\nCount = count;', '0x0600101A': 'Volume = volume;\nRange = range;', '0x06001004': 'Ranges__BackingField = value;', '0x06001005': 'return GlobalRange__BackingField;', '0x06001006': 'GlobalRange__BackingField = value;', '0x06001007': 'return _players;', '0x0600101B': 'return _parameters[parameter.Index];', '0x0600101D': 'if (_enabled == value)\n{\n    return;\n}\n_enabled = value;\nforeach (IBinding binding in _bindings)\n{\n    binding.SetEnabled(value);\n}\n_mask = 0;\n_appliedMask = 0;\n_applyBaseline = false;\n_baselineDirty = value;', '0x0600101E': '_bindings = new List<IBinding>();\n_enabled = true;\n_applyWithoutOverrides = applyWithoutOverrides;\nVolumeParameter[] parameters = property.Parameters;\n_parameters = new VolumeParameter.State[parameters.Length];\nfor (int i = 0; i < parameters.Length; i++)\n{\n    _parameters[i] = parameters[i].CreateState();\n}', '0x06001023': 'return _parameters[parameter.Index].Active;', '0x06001024': 'return _parameters[parameter.Index].Scale;', '0x06001025': '_stack = renderStack;\nforeach (IBinding binding in _bindings)\n{\n    binding.Bind(renderStack);\n}', '0x06001026': 'foreach (IBinding binding in _bindings)\n{\n    binding.Refresh(_stack);\n}\nreturn _baselineDirty;', '0x06001027': '_mask = 0;\nforeach (VolumeParameter.State parameter in _parameters)\n{\n    parameter.Reset();\n}', '0x06001028': '_mask |= setMask | addMask;\nVolumeParameter[] parameters = property.Parameters;\nuint mask = setMask | addMask;\nfor (int i = 0; i < parameters.Length; i++)\n{\n    uint bit = 1u << i;\n    if ((mask & bit) != 0)\n    {\n        _parameters[i].Blend(parameters[i], opacity, (addMask & bit) != 0);\n    }\n}', '0x06001029': 'foreach (IBinding binding in _bindings)\n{\n    binding.Stage();\n}', '0x0600102A': '_applyBaseline |= _baselineDirty;\n_baselineDirty = false;\nforeach (IBinding binding in _bindings)\n{\n    binding.Evaluate(this);\n}', '0x0600102B': 'if ((_appliedMask | _mask) != 0 || _applyWithoutOverrides || _applyBaseline)\n{\n    _applyBaseline = false;\n    foreach (IBinding binding in _bindings)\n    {\n        binding.Apply();\n    }\n}\n_appliedMask = _mask;', '0x0600102C': 'foreach (IBinding binding in _bindings)\n{\n    binding.Dispose();\n}\n_bindings.Clear();\n_stack = null;\n_baselineDirty = false;\n_applyBaseline = false;', '0x0600102D': '_baselineDirty = true;'}


def run(command, log):
    result = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(result.stdout + result.stderr, encoding='utf-8')
    if result.returncode:
        raise ValueError('Command failed: ' + str(log))
    return result.stdout


def shape(method):
    return {k: v for k, v in method.items() if k not in {'body', 'token', 'annotationToken'}}


def main():
    out = ROOT / 'out/renderstack-volume-state/final'
    out.mkdir(parents=True, exist_ok=True)
    native = collect()
    runs = []
    for configuration in ['Release', 'Debug']:
        log = out / (configuration + '-verification.log')
        output = run(['dotnet', 'run', '--project', PROJECT, '--configuration', configuration, '--verbosity', 'quiet'], log)
        match = re.search(r'^RENDERSTACK_VOLUME_STATE_MANAGED_OK checks=(\d+)$', output, re.M)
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
    assembly = ROOT / 'out/managed/VerifyRenderStackVolumeState/Release/net9.0/GameAssembly.RenderStackVolumeState.Verification.dll'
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
    methods, sources, fields_checked = [], {}, 0
    for m in native['methods']:
        name = 'VolumePropertySet' if 'VolumePropertySet' in m['declaringType'] else 'VolumePropertyState'
        relative = 'RenderStackStructure/Volumes/' + name + '.cs'
        path = ROOT / 'src/RenderStack' / relative
        token = m['originalToken']
        body, header = extract_body(path.read_text(encoding='utf-8-sig'), token, m['nativeRva'], PROOF)
        if code_tokens(body) != code_tokens(EXPECTED[token]):
            raise ValueError('Reviewed statement changed: ' + token)
        sources[relative] = identity(path)
        bodies = [{k: b[k] for k in ['va', 'rva', 'fileOffset', 'endExclusive', 'sha256']} for b in native['nativeBodies'] if token in b['originalTokens']]
        if not bodies:
            raise ValueError('Selected method lacks native evidence')
        methods.append({'originalToken': token, 'dummyToken': token, 'methodIndex': m['methodIndex'], 'typeDefinitionIndex': m['typeDefinitionIndex'], 'declaringType': m['declaringType'], 'sourceFile': relative, 'method': m['name'], 'signature': header.strip(), 'nativeRva': m['nativeRva'], 'nativeBodies': bodies, 'body': body, 'sourceBodyTokensSha256': hashlib.sha256(json.dumps(code_tokens(body)).encode()).hexdigest(), 'status': 'managed-verified'})
    for t in native['declarations']:
        name = 'VolumePropertyState' if t['name'] == 'VolumePropertyState' else 'VolumePropertySet'
        text = (ROOT / 'src/RenderStack/RenderStackStructure/Volumes' / (name + '.cs')).read_text()
        for field in t['fields']:
            offset = field['nativeOffset'] - (16 if t['name'] in {'Range', 'PlayerRange'} else 0)
            pattern = r'\[Token\(Token\s*=\s*"0x0?' + f"{field['token']:X}" + r'"\)\]\s*\[(?:Il2CppDummyDll\.)?FieldOffset\(Offset\s*=\s*"(0x[0-9A-Fa-f]+)"\)\]'
            match = re.search(pattern, text)
            if not match or int(match[1], 16) != offset:
                raise ValueError('Original native field offset differs: ' + field['name'])
            fields_checked += 1
    report = {'schemaVersion': 1, 'assembly': 'RenderStack', 'status': 'managed-verified', 'validationStatus': 'passed', 'scope': 'Twenty-one selected nongeneric volume-state and range methods; enclosing types remain mixed.', 'binary': native['binary'], 'metadata': native['metadata'], 'nativeEvidence': identity(ROOT / 'evidence/renderstack-volume-state-native.json'), 'proofTool': identity(Path(__file__)), 'methods': methods, 'sourceFiles': [{'file': key, **value} for key, value in sorted(sources.items())],
        'managedVerification': {'project': PROJECT, 'runs': runs, 'sourceFiles': [identity(ROOT / PROJECT), identity(ROOT / 'tools/verify-renderstack-volume-state/Program.cs'), identity(ROOT / 'tools/verify-renderstack-volume-state/Fixtures.cs')], 'dependencyFixtures': 'Actual two recovered source files compile unchanged with explicit parameter/property/engine/native-container fixtures. Runtime-generated callbacks implement the actual private IBinding interface to test order, failure and enumerator invalidation.'},
        'contractComparison': {'status': 'passed', 'scope': 'Selected signatures, flags, defaults and seven original IBinding slots; no complete-type claim.', 'methods': len(methods), 'bindingInterfaceMethods': 7, 'fieldOffsetsChecked': fields_checked, 'retainedContracts': identity(contracts), 'readerTemplate': identity(template), 'derivedReader': identity(helper)},
        'reviewDecisions': ['Enabled commits its new flag before callbacks and resets masks/baseline only after successful callbacks.', 'Constructor initializes bindings/enabled/apply-without-overrides before reading property.Parameters and allocates/creates states in order, allowing null factory results.', 'Bind stores the stack before callbacks. BaselineChanged refreshes each binding and reads dirtiness afterward.', 'Reset clears current mask before virtual resets; applied mask remains unchanged.', 'Blend unions masks before property access and uses low five shift-count bits, preserving partial effects and active-state update order.', 'Evaluate updates baseline flags before callbacks. Apply clears apply-baseline before callbacks and commits appliedMask after success. Dispose clears list/stack/baseline flags only after all callbacks.', 'Reference-write barrier sequences are represented by normal managed reference assignments.'],
        'representationRepairs': ['Seven escaped Binding<T> method spellings restored to explicit IBinding implementations. Their unresolved markers and recovery status remain unchanged.'],
        'limitations': ['Original client/native code was read as bytes, never loaded or executed.', 'Only the actual two selected source files execute in isolation. Engine, container, parameter and property dependencies are explicit fixtures; complete RenderStack compilation/rendering is not established.', 'Generic binding construction/collection/resolution remains unrecovered and is not executed. Nongeneric orchestration is checked using callbacks implementing the original private interface.', 'Native allocation exhaustion and runtime GC write barriers are not executed.', 'Only selected concrete methods are promoted; enclosing types/assembly remain mixed.']}
    (ROOT / PROOF).write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'output': PROOF, 'methods': len(methods), 'checksPerConfiguration': runs[0]['checks'], 'status': 'passed'}))


if __name__ == '__main__':
    main()

"""Rebind volume-property native behavior and test actual property/state/value source."""
import hashlib
import json
from pathlib import Path
import re
import subprocess
import textwrap

from inspect_buffers_recovery import identity
from inspect_renderstack_volume_property import collect
from recover_renderstack_volumes import member_body, normalized

ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
SOURCE = 'RenderStackStructure/Volumes/RenderStackVolumeProperty.cs'
PROJECT = 'tools/verify-renderstack-volume-property/VerifyRenderStackVolumeProperty.csproj'
PROOF = 'evidence/renderstack-volume-property-recovery.json'


EXPECTED = {'0x06000F4B': 'return _parameters ?? PrepareParameters();',
 '0x06000F4C': 'VolumeParameter[] parameters = Parameters;\n'
               'uint overrides = 0, add = 0, discrete = 0;\n'
               'for (int i = 0; i < parameters.Length; i++)\n'
               '{\n'
               '    VolumeParameter parameter = parameters[i];\n'
               '    if (parameter.Override)\n'
               '    {\n'
               '        uint bit = 1u << i;\n'
               '        bool choice = parameter.IsChoice;\n'
               '        overrides |= bit;\n'
               '        if (choice)\n'
               '        {\n'
               '            discrete |= bit;\n'
               '        }\n'
               '        else if (parameter.Operation == RenderStackVolumeOperation.Add)\n'
               '        {\n'
               '            add |= bit;\n'
               '        }\n'
               '    }\n'
               '}\n'
               'return new VolumePropertyMask(overrides, add, discrete);',
 '0x06000F4F': 'var state = new VolumePropertyState(this);\nstate.Add(value, resolve);\nreturn state;',
 '0x06000F50': 'IEnumerable<ImageEffectProfileBase> profiles = stack.Profile.ImageEffects;\n'
               'var predicate = _003C_003Ec__8<TEffect, TValue>._003C_003E9__8_0\n'
               '    ??= _003C_003Ec__8<TEffect, TValue>._003C_003E9._003CBindImageEffect_003Eb__8_0;\n'
               'if (profiles == null)\n'
               '{\n'
               '    throw new ArgumentNullException("source");\n'
               '}\n'
               'bool present = false;\n'
               'foreach (ImageEffectProfileBase profile in profiles)\n'
               '{\n'
               '    if (predicate(profile))\n'
               '    {\n'
               '        present = true;\n'
               '        break;\n'
               '    }\n'
               '}\n'
               'if (!present)\n'
               '{\n'
               '    throw new MissingDependencyException(typeof(TEffect));\n'
               '}\n'
               'var find = _003C_003Ec__8<TEffect, TValue>._003C_003E9__8_1\n'
               '    ??= _003C_003Ec__8<TEffect, TValue>._003C_003E9._003CBindImageEffect_003Eb__8_1;\n'
               'return BindCameras(stack, find, select, resolve);',
 '0x06000F51': 'var find = _003C_003Ec__9<TRenderer, TValue>._003C_003E9__9_0\n'
               '    ??= _003C_003Ec__9<TRenderer, TValue>._003C_003E9._003CBindRenderer_003Eb__9_0;\n'
               'return BindCameras(stack, find, select, resolve);',
 '0x06000F52': '',
 '0x06000F53': '_parameters = null;',
 '0x06000F54': 'VolumeParameter[] parameters = GetParameters();\n'
               'if (parameters == null || parameters.Length == 0 || parameters.Length > 32)\n'
               '{\n'
               '    throw new InvalidOperationException("Volume property " + GetType().Name + " must contain '
               'between 1 and 32 fields");\n'
               '}\n'
               'for (int i = 0; i < parameters.Length; i++)\n'
               '{\n'
               '    if (parameters[i] == null)\n'
               '    {\n'
               '        throw new InvalidOperationException(string.Format("Volume property {0} has a missing '
               'parameter at index {1}", GetType().Name, i));\n'
               '    }\n'
               '    parameters[i].Index = i;\n'
               '}\n'
               '_parameters = parameters;\n'
               'return parameters;',
 '0x06000F55': 'VolumeParameter[] parameters = Parameters;\n'
               'VolumeParameter[] from = start?.Parameters;\n'
               'VolumeParameter[] to = end?.Parameters;\n'
               'bool changed = false;\n'
               'for (int i = 0; i < parameters.Length; i++)\n'
               '{\n'
               '    changed |= parameters[i].Lerp(from == null ? null : from[i], to == null ? null : to[i], t);\n'
               '}\n'
               'return changed;',
 '0x06000F56': 'T feature = renderStack.GetFeature<T>();\n'
               'if (feature != null)\n'
               '{\n'
               '    return feature;\n'
               '}\n'
               'throw new MissingDependencyException(typeof(T));',
 '0x06000F57': 'var closure = new _003C_003Ec__DisplayClass16_0<TOwner, TValue>();\n'
               'closure.find = find;\n'
               'closure.select = select;\n'
               'var state = new VolumePropertyState(this);\n'
               'state.Add(resolve, closure._003CBindCameras_003Eb__0);\n'
               'state.Bind(stack);\n'
               'return state;',
 '0x06000F58': '',
 '0x06000F5A': 'RequiredType__BackingField = requiredType;',
 '0x06000F5B': '_003C_003E9 = new _003C_003Ec__8<TEffect, TValue>();',
 '0x06000F5C': '',
 '0x06000F5D': 'return typeof(TEffect).IsAssignableFrom(profile.EffectType);',
 '0x06000F5E': 'return camera.GetImageEffect<TEffect>();',
 '0x06000F5F': '_003C_003E9 = new _003C_003Ec__9<TRenderer, TValue>();',
 '0x06000F60': '',
 '0x06000F61': 'return camera.GetFeatureRenderer<TRenderer>();',
 '0x06000F62': '',
 '0x06000F63': 'foreach (CameraRenderer camera in renderStack.Renderers)\n'
               '{\n'
               '    TOwner owner = find(camera);\n'
               '    if (owner != null)\n'
               '    {\n'
               '        values.Add(select(owner));\n'
               '    }\n'
               '}'}


def run(command, log):
    result = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(result.stdout + result.stderr, encoding='utf-8')
    if result.returncode:
        raise ValueError(f'command failed: {log}')
    return result.stdout


RENAMES = {
    '_003C_003Ec__8`2': '<>c__8`2', '_003C_003Ec__9`2': '<>c__9`2',
    '_003C_003Ec__DisplayClass16_0`2': '<>c__DisplayClass16_0`2',
    '_003CBindImageEffect_003Eb__8_0': '<BindImageEffect>b__8_0',
    '_003CBindImageEffect_003Eb__8_1': '<BindImageEffect>b__8_1',
    '_003CBindRenderer_003Eb__9_0': '<BindRenderer>b__9_0',
    '_003CBindCameras_003Eb__0': '<BindCameras>b__0',
    'RequiredType__BackingField': '<RequiredType>k__BackingField',
    '_003C_003E9': '<>9',
}


def shape(value):
    if isinstance(value, str):
        for before, after in sorted(RENAMES.items(), key=lambda row: -len(row[0])):
            value = value.replace(before, after)
        return value
    if isinstance(value, list):
        return [shape(row) for row in value]
    if isinstance(value, dict):
        return {key: shape(row) for key, row in value.items() if key not in {'body', 'token', 'annotationToken'}}
    return value


def main():
    out = ROOT / 'out/renderstack-volume-property/final'
    out.mkdir(parents=True, exist_ok=True)
    native = collect()
    source_path = ROOT / 'src/RenderStack' / SOURCE
    template = ROOT / 'tools/read_global_events_contracts.ps1'
    inputs = [identity(ROOT / path) for path in [PROJECT, 'tools/verify-renderstack-volume-property/Program.cs',
              'tools/verify-renderstack-volume-property/Fixtures.cs', 'Directory.Build.props',
              'tools/Prepare-AnimationReferences.ps1', 'tools/recover_renderstack_volumes.py']]
    inputs += [identity(Path(__file__)), identity(source_path), identity(template)]
    dependencies = [identity(ROOT / 'src/RenderStack/RenderStackStructure' / (name + '.cs')) for name in
                    ['Volumes/VolumeParameter', 'Volumes/VolumeLinearParameter', 'Volumes/VolumeFloat', 'Volumes/VolumeChoice',
                     'Volumes/VolumeTime', 'Volumes/VolumePropertyMask', 'Volumes/VolumePropertyState',
                     'Volumes/RenderStackVolumeOperation', 'Core/VolumeValue']]
    runs = []
    for configuration in ['Release', 'Debug']:
        log = out / (configuration + '.log')
        text = run(['dotnet', 'run', '--project', PROJECT, '-c', configuration, '--verbosity', 'quiet'], log)
        match = re.search(r'^RENDERSTACK_VOLUME_PROPERTY_OK checks=(\d+)$', text, re.M)
        if not match:
            raise ValueError('actual-source verification marker missing')
        runs.append({'configuration': configuration, 'status': 'passed', 'checks': int(match[1]), 'log': identity(log)})
    script = template.read_text(encoding='utf-8-sig')
    before = 'types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    after = "types=@($assembly.MainModule.GetTypes() | Where-Object { ($_.FullName -eq 'RenderStackStructure.Volumes.RenderStackVolumeProperty' -or $_.FullName.StartsWith('RenderStackStructure.Volumes.RenderStackVolumeProperty/')) } | ForEach-Object {"
    if script.count(before) != 1:
        raise ValueError('contract type selector template changed')
    script = script.replace(before, after)
    before = "signature=$_.FullName;token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());"
    after = "signature=$_.FullName;annotationToken=($_.CustomAttributes | Where-Object { $_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute' } | ForEach-Object { $_.Fields | Where-Object Name -eq 'Token' | ForEach-Object { $_.Argument.Value } });token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());"
    if script.count(before) != 1:
        raise ValueError('contract method token template changed')
    helper = out / 'read-selected-contracts.ps1'
    helper.write_text(script.replace(before, after), encoding='utf-8')
    contracts = out / 'selected-contracts.json'
    assembly = ROOT / 'out/managed/VerifyRenderStackVolumeProperty/Release/net9.0/GameAssembly.RenderStackVolumeProperty.Verification.dll'
    run(['pwsh', '-NoProfile', '-File', str(helper), '-CecilPath', str(GAME / 'SPT_Runtime/Mono.Cecil.dll'),
         '-OriginalPath', str(GAME / 'IL2CPP Dump/DummyDll/RenderStack.dll'), '-RecoveredPath', str(assembly),
         '-OutputPath', str(contracts)], out / 'contracts.log')
    original, recovered = json.loads(contracts.read_text(encoding='utf-8-sig'))
    original_methods = {int(m['token'], 16): m for t in original['types'] for m in t['methods']}
    recovered_methods = {int(m['annotationToken'], 16): m for t in recovered['types'] for m in t['methods'] if m['annotationToken']}
    if len(original_methods) != 25 or set(original_methods) != set(recovered_methods):
        raise ValueError('logical property declaration inventory differs')
    for token, method in original_methods.items():
        if shape(method) != shape(recovered_methods[token]):
            raise ValueError('property declaration differs: ' + hex(token))
    original_types = {t['name']: t for t in original['types']}
    recovered_types = {shape(t['name']): t for t in recovered['types']}
    type_representation_differences = []
    for name, old in original_types.items():
        new = recovered_types[name]
        if old['flags'] != new['flags']:
            if name not in {'RenderStackStructure.Volumes.RenderStackVolumeProperty/<>c__8`2', 'RenderStackStructure.Volumes.RenderStackVolumeProperty/<>c__9`2'} or old['flags'] ^ new['flags'] != 0x00100000:
                raise ValueError('type flags differ beyond retained generated static-constructor representation: ' + name)
            type_representation_differences.append({'type':name,'originalFlags':old['flags'],'sourceFlags':new['flags'],'difference':'BeforeFieldInit differs because the generated scaffold retains an explicit static constructor for the separately tracked original method; original native cache initialization order is expressed explicitly.'})
        for facet in ['attributes', 'fields', 'properties', 'events', 'genericParameters', 'parent', 'interfaces']:
            if shape(old[facet]) != shape(new[facet]):
                raise ValueError(f'logical property facet differs: {name}/{facet}')
    text = source_path.read_text(encoding='utf-8-sig')
    mapping = {int(row['originalToken'], 16): row for row in
               json.loads((ROOT / 'src/RenderStack/.unrecovered-methods.json').read_text())['methods']}
    methods = []
    for owner in native['declarations']:
        for method in owner['methods']:
            token = method['tokenHex']
            attribute_end, start, end = member_body(text, method['token'])
            lines = textwrap.dedent(text[start + 1:end - 1]).strip().splitlines()
            expected_provenance = [f'// Reimplemented token={token}; native variants in evidence/renderstack-volume-property-native.json.', f'// Evidence: {PROOF}.']
            if lines[:2] != expected_provenance:
                raise ValueError('source token/provenance association differs: ' + token)
            body = '\n'.join(lines[2:]).strip()
            if normalized(body) != normalized(EXPECTED[token]):
                raise ValueError('reviewed body differs: ' + token)
            if token == '0x06000F5A' and normalized(': base(requiredType.Name + " is missing")') not in normalized(text[attribute_end:start]):
                raise ValueError('missing dependency exception constructor initializer differs')
            bound = [b for b in native['nativeBodies'] if method['methodIndex'] in b['methodIndices']]
            if not bound:
                raise ValueError('native method association absent: ' + token)
            methods.append({'originalToken': token, 'dummyToken': mapping[method['token']]['dummyToken'],
                            'methodIndex': method['methodIndex'], 'typeDefinitionIndex': owner['typeDefinitionIndex'],
                            'declaringType': mapping[method['token']]['declaringType'], 'sourceFile': SOURCE,
                            'method': method['name'], 'nativeBodies': bound, 'body': EXPECTED[token],
                            'sourceBodyNormalizedSha256': hashlib.sha256(normalized(body).encode()).hexdigest(), 'status': 'managed-verified'})
    for record in inputs + dependencies + native['readerInputs'] + [native['binary'], native['metadata'], native['registration']]:
        if identity(Path(record['path']))['sha256'] != record['sha256']:
            raise ValueError('input changed during verification: ' + record['path'])
    report = {'schemaVersion': 1, 'assembly': 'RenderStack', 'status': 'managed-verified',
              'scope': 'Twenty-two concrete property preparation, interpolation and binding definitions. Two abstract declarations and one previously reviewed accessor are separately compared.',
              'binary': native['binary'], 'metadata': native['metadata'], 'nativeEvidence': identity(ROOT / 'evidence/renderstack-volume-property-native.json'),
              'proofTool': identity(Path(__file__)), 'verificationInputs': inputs, 'actualSourceDependencies': dependencies,
              'methods': methods, 'sourceFiles': [{'sourceFile': SOURCE, 'sha256': identity(source_path)['sha256']}],
              'managedVerification': {'project': PROJECT, 'runs': runs,
                                      'boundaryFixtures': 'Actual property, state, parameter and value source executes together. Explicit profile/camera/registry/interface and Unity value/attribute fixtures provide controllable boundary calls, not engine implementations.'},
              'contractComparison': {'status': 'passed', 'scope': 'All 25 method signatures/flags/defaults/constraints, owned fields/properties/interfaces and generic constraints; compiler identifiers use the explicit rename table. No whole-type completion claim.',
                                     'typeFlagRepresentationDifferences': type_representation_differences, 'methodsCompared': 25, 'concreteBodiesPromoted': 22, 'preservedAbstractDeclarations': 2, 'previousLeafAccessor': 1,
                                     'retainedContracts': identity(contracts), 'identifierMapping': RENAMES, 'readerTemplate': identity(template), 'derivedReader': identity(helper)},
              'representationRepairs': ['Two generated escaped serialization method names restored to actual explicit interface implementations.'],
              'reviewDecisions': ['Parameter factories must return 1..32 nonnull entries. Preparation updates indices in order before committing the cached array; duplicate parameter references are retained.',
                                  'Fields reads Override, then virtual IsChoice, then Operation for linear values. Choice parameters contribute discrete but never additive bits.',
                                  'Lerp prepares destination/start/end in order, permits null endpoints, visits all destination parameters with non-short-circuit flag accumulation and retains earlier effects on later failures.',
                                  'Direct binding creates actual state then adds a value. Camera binding allocates closure before state, adds the collector before binding the stack, and preserves collection failures.',
                                  'Image-effect binding explicitly enumerates assignable profile EffectTypes before collecting per-camera values, preserving original Any version checks and disposal rather than modern span shortcuts. Feature renderer binding defers lookup until collection.',
                                  'Compiler-generated caches and closures retain observed allocation, assignment, enumeration and null/callback order.'],
              'limitations': ['Original native client code was inspected as bytes, never executed; complete RenderStack compilation/rendering remains unestablished.',
                              'Camera/feature/profile operations execute only through explicit boundary fixtures. Their external implementations are not recovered by this slice.',
                              'Compiler-generated source identifiers and preexisting explicit static constructor representation remain documented; arbitrary allocation exhaustion and GC write barriers are not executed.',
                              'All generic definitions are counted once regardless of registered specialization count; unsupported target AOT/runtime behavior remains outside managed execution.']}
    (ROOT / PROOF).write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'status': 'passed', 'methods': len(methods), 'checksPerConfiguration': runs[0]['checks']}))


if __name__ == '__main__':
    main()

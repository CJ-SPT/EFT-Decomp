"""Static recovery data and helpers for RenderStack volume property."""
from pathlib import Path
import subprocess
ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
SOURCE = 'RenderStackStructure/Volumes/RenderStackVolumeProperty.cs'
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

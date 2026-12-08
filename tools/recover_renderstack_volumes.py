"""Publish reviewed volume-parameter source and bind every concrete body to native evidence.

Run with --apply once to replace the original unresolved markers. Subsequent
runs validate the actual source and record focused Debug/Release verification.
No original library is loaded or executed.
"""
import argparse
import hashlib
import json
from pathlib import Path
import re
import subprocess

from inspect_buffers_recovery import identity

ROOT = Path(__file__).resolve().parents[1]
PROOF = 'evidence/renderstack-volumes-recovery.json'
FOLDER = ROOT / 'src/RenderStack/RenderStackStructure/Volumes'

# Bodies were reviewed against all retained native variants, local fragments,
# generic-context type/call slots, and metadata-backed exception literals.
BODIES = {
    0xFD7: ('VolumeColor', '', ': base(value, @override, operation)'),
    0xFD8: ('VolumeColor', 'return new Vector4(value.r, value.g, value.b, value.a);', None),
    0xFD9: ('VolumeColor', 'return new Color(value.x, value.y, value.z, value.w);', None),
    0xFDA: ('VolumeFloat', '', ': base(value, @override, operation)'),
    0xFDB: ('VolumeFloat', 'return new Vector4(value, 0f, 0f, 0f);', None),
    0xFDC: ('VolumeFloat', 'return value.x;', None),
    0xFDD: ('VolumeLinearParameter', '', ': base(value, @override, operation)'),
    0xFDE: ('VolumeLinearParameter', 'return new LinearState(this);', None),
    0xFDF: ('VolumeLinearParameter', '''Vector4 from = Pack(((VolumeParameter<T>)start).Value);
Vector4 to = Pack(((VolumeParameter<T>)end).Value);
Value = Unpack(Vector4.LerpUnclamped(from, to, t));''', None),
    0xFE2: ('VolumeLinearParameter', 'return _scale;', None),
    0xFE3: ('VolumeLinearParameter', '_scale = 1f;\n_parameter = parameter;', None),
    0xFE4: ('VolumeLinearParameter', 'base.Reset();\n_scale = 1f;\n_offset = default;', None),
    0xFE5: ('VolumeLinearParameter', '''Vector4 value = _parameter.Pack(((VolumeParameter<T>)parameter).Value);
if (add)
{
    _offset = value * opacity + _offset;
}
else
{
    float remaining = 1f - opacity;
    _scale = remaining * _scale;
    _offset = value * opacity + _offset * remaining;
}''', None),
    0xFE6: ('VolumeLinearParameter', 'return _parameter.Unpack(_parameter.Pack(baseline) * _scale + _offset);', None),
    0xFE7: ('VolumeParameter', 'return _override;', None),
    0xFE8: ('VolumeParameter', '_override = value;', None),
    0xFE9: ('VolumeParameter', 'return _operation;', None),
    0xFEA: ('VolumeParameter', '''if (value == RenderStackVolumeOperation.Add && IsChoice)
{
    throw new ArgumentException("[rs] Choice parameters support only Set", nameof(value));
}
_operation = value;''', None),
    0xFEB: ('VolumeParameter', 'return false;', None),
    0xFEC: ('VolumeParameter', 'return Index__BackingField;', None),
    0xFED: ('VolumeParameter', 'Index__BackingField = value;', None),
    0xFEE: ('VolumeParameter', '_override = @override;\n_operation = operation;', None),
    0xFF0: ('VolumeParameter', '''bool previousOverride = _override;
RenderStackVolumeOperation previousOperation = _operation;
VolumeParameter selected = t < 0.5f ? start : end;
if (selected != null && selected._override)
{
    _override = true;
}
else
{
    _override = false;
}
if (_override)
{
    _operation = selected._operation;
    if (Overrides(start, _operation) && Overrides(end, _operation))
    {
        LerpInternal(start, end, t);
    }
    else
    {
        LerpInternal(selected, selected, 0f);
    }
}
return _override != previousOverride || _operation != previousOperation;''', None),
    0xFF2: ('VolumeParameter', 'return parameter != null && parameter._override && parameter._operation == operation;', None),
    0xFF3: ('VolumeParameter', 'return Active__BackingField;', None),
    0xFF4: ('VolumeParameter', 'Active__BackingField = value;', None),
    0xFF5: ('VolumeParameter', 'return 1f;', None),
    0xFF6: ('VolumeParameter', 'Active = false;', None),
    0xFF7: ('VolumeParameter', '''if (Active || opacity > 0f)
{
    Active = true;
}
else
{
    Active = false;
}
Accumulate(parameter, opacity, add);''', None),
    0xFF9: ('VolumeParameter', '', None),
    0xFFA: ('VolumeParameter', 'return _value;', None),
    0xFFB: ('VolumeParameter', '_value = value;', None),
    0xFFC: ('VolumeParameter', '_value = value;', ': base(@override, operation)'),
    0xFFD: ('VolumeParameter', 'return ((State)state[this]).Resolve(baseline);', None),
    0xFFF: ('VolumeParameter', '', None),
    0x1000: ('VolumePropertyMask', 'Override = @override;\nAdd = add;\nDiscrete = discrete;', None),
    0x1001: ('VolumePropertyMask', 'return new VolumePropertyMask(left.Override | right.Override, left.Add | right.Add, left.Discrete | right.Discrete);', None),
    0x1069: ('VolumeVector2', '', ': base(value, @override, operation)'),
    0x106A: ('VolumeVector2', 'return new Vector4(value.x, value.y, 0f, 0f);', None),
    0x106B: ('VolumeVector2', 'return new Vector2(value.x, value.y);', None),
    0x106C: ('VolumeVector4', '', ': base(value, @override, operation)'),
    0x106D: ('VolumeVector4', 'return value;', None),
    0x106E: ('VolumeVector4', 'return value;', None),
}


def member_body(text, token):
    attribute = re.search(r'\[Token\(Token = "0x' + format(token, 'X') + r'"\)\]', text)
    if not attribute:
        raise ValueError(f'original token absent {token:X}')
    start = text.index('{', attribute.end())
    depth, cursor = 1, start + 1
    while depth:
        depth += (text[cursor] == '{') - (text[cursor] == '}')
        cursor += 1
    return attribute.end(), start, cursor


def normalized(text):
    # Pinned CSharpier may insert optional trailing commas and change whitespace.
    # Preserve whitespace inside C# strings, including the original exception.
    tokens = re.findall(r'"(?:\\.|[^"\\])*"|\S', text)
    return re.sub(r',(?=\))', '', ''.join(tokens))


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--apply', action='store_true')
    args = parser.parse_args()
    native_path = ROOT / 'evidence/renderstack-volumes-native.json'
    native = json.loads(native_path.read_text())
    if len(BODIES) != 43:
        raise ValueError('selected concrete-body inventory differs')
    edited = {}
    records = []
    for t in native['declarations']:
        for m in t['methods']:
            if m['flags'] & 0x400:
                continue
            rid = m['token'] & 0xffffff
            name, body, initializer = BODIES[rid]
            path = FOLDER / (name + '.cs')
            text = edited.get(path, path.read_text())
            end_attribute, start, end = member_body(text, m['token'])
            token = f"0x{m['token']:08X}"
            bound = [b for b in native['nativeBodies'] if m['methodIndex'] in b['methodIndices']]
            if not bound:
                raise ValueError('native evidence absent ' + token)
            provenance = f'// Reimplemented token={token}; native variants in evidence/renderstack-volumes-native.json.\n// Evidence: {PROOF}.'
            expected = provenance + ('\n' + body if body else '')
            if args.apply and 'UNRECOVERED IL2CPP BODY' in text[start:end]:
                header = text[end_attribute:start]
                if initializer:
                    header = header.rstrip() + '\n        ' + initializer + '\n    '
                text = text[:end_attribute] + header + '{\n' + expected + '\n}' + text[end:]
            else:
                if normalized(text[start+1:end-1]) != normalized(expected):
                    raise ValueError('reviewed source body differs ' + token)
                if initializer and normalized(initializer) not in normalized(text[end_attribute:start]):
                    raise ValueError('constructor initializer differs ' + token)
            edited[path] = text
            records.append({'originalToken': token, 'dummyToken': token, 'methodIndex': m['methodIndex'],
                'typeDefinitionIndex': t['typeDefinitionIndex'], 'declaringType': t['namespace'] + '.' + t['name'],
                'method': m['name'], 'sourceFile': path.relative_to(ROOT / 'src/RenderStack').as_posix(),
                'body': body, 'behavior': body or ('Delegate to the original base constructor.' if initializer else 'No additional work.'),
                'nativeBodies': bound})
    for path, text in edited.items():
        if args.apply:
            text = text.replace('// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.\n// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.\n',
                '// Reviewed RenderStack volume-parameter behavior reconstructed from matching native artifacts.\n// See evidence/renderstack-volumes-recovery.json for provenance and verification limits.\n')
            path.write_text(text, encoding='utf-8', newline='\n')
    if args.apply:
        subprocess.run(['dotnet', 'csharpier', 'format'] + [str(p) for p in edited], cwd=ROOT, check=True)
    verifications = []
    out = ROOT / 'out/renderstack-volumes/verification'
    out.mkdir(parents=True, exist_ok=True)
    for configuration in ['Release', 'Debug']:
        command = ['dotnet', 'run', '--project', 'tools/verify-renderstack-volumes/VerifyRenderStackVolumes.csproj', '-c', configuration]
        result = subprocess.run(command, cwd=ROOT, text=True, capture_output=True, timeout=180)
        log = out / (configuration + '.log')
        log.write_text(result.stdout + result.stderr, encoding='utf-8')
        match = re.search(r'RENDERSTACK_VOLUMES_OK checks=(\d+)', result.stdout)
        if result.returncode or not match:
            raise ValueError(f'focused verifier failed: {log}')
        verifications.append({'configuration': configuration, 'checks': int(match[1]), 'log': identity(log)})
    report = {'schemaVersion': 1, 'assembly': 'RenderStack', 'status': 'managed-verified',
        'scope': '43 concrete volume parameter, linear state, packing and mask bodies; 6 abstract declarations preserved.',
        'binary': native['binary'], 'metadata': native['metadata'], 'nativeEvidence': identity(native_path),
        'reader': identity(Path(__file__)), 'methods': records,
        'sources': [identity(p) for p in sorted(edited)], 'managedVerifications': verifications,
        'verificationInputs': [identity(ROOT / path) for path in [
            'tools/verify-renderstack-volumes/Program.cs', 'tools/verify-renderstack-volumes/Fixtures.cs',
            'tools/verify-renderstack-volumes/VerifyRenderStackVolumes.csproj',
            'src/RenderStack/RenderStackStructure/Volumes/RenderStackVolumeOperation.cs',
            'tools/Prepare-AnimationReferences.ps1']],
        'limitations': ['Offline native reconstruction; original game and Unity runtime not executed.',
            'Actual selected source executes with explicit Unity value/attribute and VolumePropertyState lookup fixtures.',
            'Focused verification does not recover VolumePropertyState or the enclosing RenderStack assembly.',
            'Managed JIT arithmetic can reorder commutative operations; exact arithmetic NaN payload selection and floating-point environment identity are not guaranteed. Copy/packing bit patterns are verified separately.',
            'Generic native variants include fully shared runtime machinery; C# expresses their managed generic contract.']}
    (ROOT / PROOF).write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'methods': len(records), 'files': len(edited), 'verifications': verifications}))


if __name__ == '__main__':
    main()

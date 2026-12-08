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
PROOF = 'evidence/renderstack-choice-time-recovery.json'
FOLDER = ROOT / 'src/RenderStack/RenderStackStructure/Volumes'

# Bodies were reviewed against all retained native variants, local fragments,
# generic-context type/call slots, and metadata-backed exception literals.
BODIES = {
    0xFCB: ('VolumeChoice', 'return true;', None),
    0xFCC: ('VolumeChoice', '', ': base(value, @override, RenderStackVolumeOperation.Set)'),
    0xFCD: ('VolumeChoice', 'return new ChoiceState();', None),
    0xFCE: ('VolumeChoice', 'Value = ((VolumeChoice<T>)(t < 0.5f ? start : end)).Value;', None),
    0xFCF: ('VolumeChoice', 'return Value__BackingField;', None),
    0xFD0: ('VolumeChoice', 'Value__BackingField = value;', None),
    0xFD1: ('VolumeChoice', 'return Selected__BackingField;', None),
    0xFD2: ('VolumeChoice', 'Selected__BackingField = value;', None),
    0xFD3: ('VolumeChoice', 'base.Reset();\nValue = default;\nSelected = false;', None),
    0xFD4: ('VolumeChoice', 'Value = ((VolumeChoice<T>)parameter).Value;\nSelected = true;', None),
    0xFD5: ('VolumeChoice', 'return Selected ? Value : baseline;', None),
    0xFD6: ('VolumeChoice', '', None),
    0x1061: ('VolumeTime', '', ': base(value, @override, operation)'),
    0x1062: ('VolumeTime', 'return new TimeState();', None),
    0x1063: ('VolumeTime', '''float from = ((VolumeTime)start).Value;
float to = ((VolumeTime)end).Value;
if (Operation == RenderStackVolumeOperation.Add)
{
    Value = from + (to - from) * t;
}
else
{
    Value = Mathf.Repeat(from + Mathf.DeltaAngle(from * 15f, to * 15f) / 15f * t, 24f);
}''', None),
    0x1064: ('VolumeTime', 'base.Reset();\n_steps.Clear();', None),
    0x1065: ('VolumeTime', '_steps.Add(new Step(((VolumeTime)parameter).Value, opacity, add));', None),
    0x1066: ('VolumeTime', '''foreach (Step step in _steps)
{
    if (step.Add)
    {
        baseline += step.Value * step.Opacity;
    }
    else
    {
        baseline += Mathf.DeltaAngle(baseline * 15f, step.Value * 15f) / 15f * step.Opacity;
    }
}
return baseline;''', None),
    0x1067: ('VolumeTime', '_steps = new List<Step>();', None),
    0x1068: ('VolumeTime', 'Value = value;\nOpacity = opacity;\nAdd = add;', None),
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
    native_path = ROOT / 'evidence/renderstack-choice-time-native.json'
    native = json.loads(native_path.read_text())
    # Rebind saved static observations to the current binary, metadata and reader inputs.
    for record in [native['binary'],native['metadata'],native['registration'],native['retainedNativeAnalysis'],native['retainedCallBindings']] + native['readerInputs']:
        path=Path(record['path'])
        if not path.is_absolute():path=ROOT/path
        if identity(path)['sha256'] != record['sha256']:
            raise ValueError('native proof input changed: '+str(path))
    binary_data=Path(native['binary']['path']).read_bytes()
    retained=json.loads(Path(native['retainedNativeAnalysis']['path']).read_text())
    for body in retained + native['dependencyNativeBodies']:
        raw=binary_data[body['fileOffset']:body['fileOffset']+len(bytes.fromhex(body['bytesHex']))]
        if raw.hex()!=body['bytesHex'] or hashlib.sha256(raw).hexdigest()!=body['sha256']:
            raise ValueError('native range differs: '+body['va'])
    for constant in native['selectedDataConstants']:
        raw=bytes.fromhex(constant['bytesHex'])
        if binary_data[constant['fileOffset']:constant['fileOffset']+len(raw)]!=raw:
            raise ValueError('native data constant differs')
    if len(BODIES) != 20:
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
            if name == 'VolumeTime' and 'using UnityEngine;' not in text:
                text = text.replace('using Il2CppDummyDll;', 'using Il2CppDummyDll;\nusing UnityEngine;')
            end_attribute, start, end = member_body(text, m['token'])
            token = f"0x{m['token']:08X}"
            bound = [b for b in native['nativeBodies'] if m['methodIndex'] in b['methodIndices']]
            if not bound:
                raise ValueError('native evidence absent ' + token)
            provenance = f'// Reimplemented token={token}; native variants in evidence/renderstack-choice-time-native.json.\n// Evidence: {PROOF}.'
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
                '// Reviewed RenderStack volume-parameter behavior reconstructed from matching native artifacts.\n// See evidence/renderstack-choice-time-recovery.json for provenance and verification limits.\n')
            path.write_text(text, encoding='utf-8', newline='\n')
    if args.apply:
        subprocess.run(['dotnet', 'csharpier', 'format'] + [str(p) for p in edited], cwd=ROOT, check=True)
    verifications = []
    out = ROOT / 'out/renderstack-choice-time/verification'
    out.mkdir(parents=True, exist_ok=True)
    for configuration in ['Release', 'Debug']:
        command = ['dotnet', 'run', '--project', 'tools/verify-renderstack-choice-time/VerifyRenderStackChoiceTime.csproj', '-c', configuration]
        result = subprocess.run(command, cwd=ROOT, text=True, capture_output=True, timeout=180)
        log = out / (configuration + '.log')
        log.write_text(result.stdout + result.stderr, encoding='utf-8')
        match = re.search(r'RENDERSTACK_CHOICE_TIME_OK checks=(\d+)', result.stdout)
        if result.returncode or not match:
            raise ValueError(f'focused verifier failed: {log}')
        verifications.append({'configuration': configuration, 'checks': int(match[1]), 'log': identity(log)})
    report = {'schemaVersion': 1, 'assembly': 'RenderStack', 'status': 'managed-verified',
        'scope': '20 concrete choice/time volume bodies; five type contracts remain partial until independent complete declaration verification.',
        'binary': native['binary'], 'metadata': native['metadata'], 'nativeEvidence': identity(native_path),
        'reader': identity(Path(__file__)), 'methods': records,
        'sourceFiles': [{'sourceFile':p.relative_to(ROOT/'src/RenderStack').as_posix(),'sha256':identity(p)['sha256']} for p in sorted(edited)], 'managedVerifications': verifications,
        'verificationInputs': [identity(ROOT / path) for path in [
            'tools/verify-renderstack-choice-time/Program.cs', 'tools/verify-renderstack-choice-time/Fixtures.cs',
            'tools/verify-renderstack-choice-time/VerifyRenderStackChoiceTime.csproj',
            'src/RenderStack/RenderStackStructure/Volumes/RenderStackVolumeOperation.cs',
            'tools/Prepare-AnimationReferences.ps1',
            'src/RenderStack/RenderStackStructure/Volumes/VolumeParameter.cs']],
        'limitations': ['Offline native reconstruction; original game and Unity runtime not executed.',
            'Actual selected source executes with explicit Unity attributes/Mathf and VolumePropertyState lookup fixtures.',
            'Focused verification does not recover VolumePropertyState or the enclosing RenderStack assembly.',
            'Unity Mathf is a managed dependency fixture checked against the retained DeltaAngle and float-floor native bodies. Floor helper NaN handling tail 0x1806A6768 remains external; exact NaN payloads and floating-point environment identity are not established.',
            'Generic native variants include fully shared runtime machinery; C# expresses their managed generic contract.']}
    (ROOT / PROOF).write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'methods': len(records), 'files': len(edited), 'verifications': verifications}))


if __name__ == '__main__':
    main()

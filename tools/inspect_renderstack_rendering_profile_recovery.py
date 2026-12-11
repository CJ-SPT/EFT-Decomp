"""Static recovery data and helpers for RenderStack rendering profile."""
import copy
import hashlib
import json
from pathlib import Path
import re
import struct
import subprocess
from inspect_buffers_recovery import identity
from inspect_renderstack_leaf_accessors import source_fields
from inspect_renderstack_rendering_profile import validate_fragments, bind_icall_caches
from inspect_renderstack_rendering_profile_source import BODIES, INITIALIZERS, NATIVE, PROOF, LEAVES
from recover_renderstack_volumes import member_body, normalized
ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
ALIASES = {}


def run(command, log):
    process = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(process.stdout + process.stderr, encoding='utf-8', newline='\n')
    if process.returncode:
        raise ValueError('verification failed: ' + str(log))
    return process.stdout


def shape(value):
    if isinstance(value, list):
        return [shape(v) for v in value]
    if isinstance(value, dict):
        return {k: (f'0x{int(v, 16):08X}' if k == 'annotationToken' else shape(v))
            for k, v in value.items() if k not in {'token', 'body'}}
    if isinstance(value, str):
        for before, after in ALIASES.items():
            value = value.replace(before, after)
    return value


def native_type_name(contract):
    if contract['kind'] == 'GENERICINST':
        name = native_type_name(contract['definition']) + '<' + ','.join(native_type_name(a) for a in contract['arguments']) + '>'
    elif contract['kind'] == 'SZARRAY':
        name = native_type_name(contract['element']) + '[]'
    elif 'declaringType' in contract:
        name = native_type_name(contract['declaringType']) + '/' + contract['name']
    elif 'name' in contract:
        name = (contract.get('namespace', '') + '.' if contract.get('namespace') else '') + contract['name']
    else:
        raise ValueError('unsupported selected original type contract')
    return name + ('&' if contract.get('byref') else '')


def native_signature(owner, method):
    return native_type_name(method['returnTypeContract']) + ' ' + owner + '::' + method['name'] + '(' + ','.join(native_type_name(p['typeContract']) for p in method['parameters']) + ')'


def bind_annotations(record, native, implicit):
    expected = {t['token']: t for t in native['declarations']}
    seen_types = set()
    for t in record['types']:
        token = int(t['annotationToken'], 16)
        if token not in expected or token in seen_types:
            raise ValueError('logical type token inventory differs')
        owner = expected[token]
        owner_name = owner['namespace'] + '.' + owner['name']
        if t['name'] != owner_name or t['flags'] != owner['flags']:
            raise ValueError('logical type token/owner differs')
        seen_types.add(token)
        methods = {m['token']: m for m in owner['methods']}
        seen = set()
        for method in t['methods']:
            annotation = method.get('annotationToken')
            if not annotation:
                raise ValueError('original method TokenAttribute absent')
            token = int(annotation, 16)
            if token not in methods or token in seen:
                raise ValueError('logical method token inventory differs')
            row = methods[token]
            if method['signature'] != native_signature(owner_name, row) or method['flags'] != row['flags'] or method['implementationFlags'] != row['iflags']:
                raise ValueError('logical method token/native full signature/flags differs')
            if len(method['parameters']) != row['parameterCount'] or len(method['genericParameters']) != 0:
                raise ValueError('logical native parameter/generic count differs')
            for compiled, parameter in zip(method['parameters'], row['parameters']):
                if compiled['name'] != parameter['name'] or compiled['type'] != native_type_name(parameter['typeContract']) or compiled['flags'] != int(parameter['typeContract']['attrs'], 16):
                    raise ValueError('logical native parameter name/type/flags differs')
            if method['returnFlags'] != int(row['returnTypeContract']['attrs'], 16):
                raise ValueError('logical native return flags differ')
            method['annotationToken'] = f'0x{token:08X}'
            seen.add(token)
        if seen != set(methods):
            raise ValueError('original method token inventory incomplete')
        fields = {f['token']: f for f in owner['fields']}
        seen_fields = set()
        for field in t['fields']:
            token = int(field['annotationToken'], 16)
            if token not in fields or token in seen_fields:
                raise ValueError('logical field token inventory differs')
            row = fields[token]
            expected_name = ALIASES.get(row['name'], row['name']) if implicit else row['name']
            if field['name'] != expected_name or field['type'] != native_type_name(row['typeContract']) or field['flags'] != int(row['typeContract']['attrs'], 16):
                raise ValueError('logical field token/native owner/name/type/flags differs')
            seen_fields.add(token)
        if seen_fields != set(fields):
            raise ValueError('logical field token inventory incomplete')
        properties = {p['token']: p for p in owner['properties']}
        seen_properties = set()
        for prop in t['properties']:
            token = int(prop['annotationToken'], 16)
            if token not in properties or token in seen_properties:
                raise ValueError('logical property token inventory differs')
            row = properties[token]
            if prop['name'] != row['name'] or prop['type'] != native_type_name(row['typeContract']) or prop['flags'] != row['attrs']:
                raise ValueError('logical property token/native owner/name/type/flags differs')
            for native_key, cecil_key in [('getterToken', 'get'), ('setterToken', 'set')]:
                expected_accessor = native_signature(owner_name, methods[row[native_key]]) if row[native_key] else None
                if prop[cecil_key] != expected_accessor:
                    raise ValueError('logical property accessor token/signature association differs')
            seen_properties.add(token)
        if seen_properties != set(properties):
            raise ValueError('logical property token inventory incomplete')
    if seen_types != set(expected):
        raise ValueError('original type token inventory incomplete')


def check_ctor_order(recovered):
    expected = {
        'RenderStackStructure.Data.Profile': ['ldarg.0', 'call System.Void UnityEngine.ScriptableObject::.ctor()', 'ret'],
        'RenderStackStructure.Data.CameraOutputSettingsPair': ['ldarg.0', 'call System.Void System.Object::.ctor()', 'ret'],
        'RenderStackStructure.Data.ImageEffectProfileBase': ['ldarg.0', 'ldc.i4.1', 'stfld System.Boolean RenderStackStructure.Data.ImageEffectProfileBase::_isEnabled', 'ldarg.0', 'call System.Void UnityEngine.ScriptableObject::.ctor()', 'ret'],
    }
    for t in recovered['types']:
        ctor = next(m for m in t['methods'] if '::.ctor(' in m['signature'])
        operations = [re.sub(r'^IL_[0-9a-fA-F]+: ', '', line) for line in ctor['body']]
        if operations != expected[t['name']]:
            raise ValueError('exact selected constructor field/base-call order differs')


def compare_contracts(original, recovered, native):
    original = copy.deepcopy(original)
    recovered = copy.deepcopy(recovered)
    check_ctor_order(recovered)
    bind_annotations(original, native, False)
    bind_annotations(recovered, native, True)
    for side in (original, recovered):
        side['types'].sort(key=lambda t: t['name'])
        for t in side['types']:
            t['methods'].sort(key=lambda m: m['signature'])
    if shape(original['types']) != shape(recovered['types']):
        raise ValueError('independent original/source declaration contracts differ')


def validate_source(texts, native):
    for rid, (name, expected) in BODIES.items():
        _, start, end = member_body(texts[name], 0x06000000 | rid)
        lines = texts[name][start + 1:end - 1].strip().splitlines()
        comments = [f'// Reimplemented token=0x{0x06000000 | rid:08X}; original native variants in {NATIVE}.', '// Evidence: ' + PROOF + '.']
        if [line.strip() for line in lines[:2]] != comments or normalized('\n'.join(lines[2:])) != normalized(expected):
            raise ValueError('reviewed native-backed source body changed')
    for name, mapping in INITIALIZERS.items():
        for expected in mapping.values():
            if normalized(expected) not in normalized(texts[name]):
                raise ValueError('native field initialization changed')
    for rid, (name, expected) in LEAVES.items():
        _, start, end = member_body(texts[name], 0x06000000 | rid)
        body = texts[name][start + 1:end - 1].strip().splitlines()
        if '// Evidence: evidence/renderstack-leaf-accessors-recovery.json.' not in '\n'.join(body) or normalized('\n'.join(body[2:])) != normalized(expected):
            raise ValueError('retained reviewed leaf changed')
    for t in native['declarations']:
        text = texts[t['name']]
        expected = {f"0x{f['token']:08X}": ALIASES.get(f['name'], f['name']) for f in t['fields']}
        if source_fields(re.sub(r'(?m)^[ \t]*//[^\n]*(?:\n|$)', '', text)) != expected:
            raise ValueError('original field TokenAttribute/identifier mapping changed')
        for f in t['fields']:
            match = re.search(r'\[Token\(Token = "0x' + format(f['token'], 'X') + r'"\)\]\s*\[FieldOffset\(Offset = "(0x[0-9A-Fa-f]+)"\)\]', text)
            if not match or int(match[1], 16) != f['nativeOffset']:
                raise ValueError('native field offset binding changed')
    if any('UNRECOVERED IL2CPP BODY' in text for text in texts.values()):
        raise ValueError('selected body remains unknown')


def raw_range(pe, row):
    raw = bytes.fromhex(row['bytesHex'])
    if pe[row['fileOffset']:row['fileOffset'] + len(raw)] != raw or hashlib.sha256(raw).hexdigest() != row['sha256']:
        raise ValueError('native raw range/hash changed')
    if 'endExclusive' in row and int(row['endExclusive'], 16) - int(row['va'], 16) != len(raw):
        raise ValueError('native range extent changed')


def check_native(native):
    binary = Path(native['binary']['path']).read_bytes()
    metadata = Path(native['metadata']['path']).read_bytes()
    if hashlib.sha256(binary).hexdigest() != native['binary']['sha256'] or hashlib.sha256(metadata).hexdigest() != native['metadata']['sha256']:
        raise ValueError('original native/metadata identities differ')
    retained = {}
    for key in ['retainedNativeAnalysis', 'retainedSupportAnalysis', 'retainedCallBindings', 'retainedExceptionAnalysis']:
        row = native[key]
        if identity(Path(row['path']))['sha256'] != row['sha256']:
            raise ValueError('retained original analysis identity differs')
        retained[key] = json.loads(Path(row['path']).read_text())
    bodies = retained['retainedNativeAnalysis']
    support = retained['retainedSupportAnalysis']
    validate_fragments(bodies, {int(r['targetVA'], 16) for r in native['externalTailTransfers']})
    validate_fragments(support)
    raw_count = 0
    for row in bodies + support + [native['noNormalReturnHelper']]:
        raw_range(binary, row)
        raw_count += 1
    for t in native['declarations']:
        row = t['fieldOffsetTableEvidence']
        raw_range(binary, row)
        raw = bytes.fromhex(row['registrationPointerBytesHex'])
        if binary[row['registrationPointerFileOffset']:row['registrationPointerFileOffset'] + len(raw)] != raw:
            raise ValueError('original field-offset registration pointer changed')
        values = bytes.fromhex(row['bytesHex'])
        for i, f in enumerate(t['fields']):
            if struct.unpack_from('<i', values, i * 4)[0] != f['nativeOffset']:
                raise ValueError('native declared field offset does not match retained table')
        raw_count += 2
    for b in bodies:
        for m in b['mappings']:
            if 'pointerFileOffset' not in m or struct.unpack_from('<Q', binary, m['pointerFileOffset'])[0] != int(m['nativeVA'], 16):
                raise ValueError('original selected module method pointer changed')
    for r in native['nativeContainers']:
        if 'unwindBytesHex' in r:
            raw = bytes.fromhex(r['unwindBytesHex'])
            if binary[r['unwindFileOffset']:r['unwindFileOffset'] + len(raw)] != raw:
                raise ValueError('original selected unwind bytes changed')
            raw_count += 1
    if native['exceptionContracts'] or retained['retainedExceptionAnalysis'] or native['parameterDefaults'] or native['selectedDataConstants'] or native['engineEnumLiterals'] or native['internalCallBindings']['keys']:
        raise ValueError('selected original EH/default/scalar/enum/ICALL inventory differs')
    if bind_icall_caches(bodies, native['internalCallBindings']) != native['internalCallCacheBindings']:
        raise ValueError('unexpected selected ICALL cache binding')
    if {m['methodIndex'] for t in native['declarations'] for m in t['methods'] if m['genericContainerIndex'] >= 0}:
        raise ValueError('unexpected selected original generic declaration')
    constructor_bindings = []
    for row in native['metadataUsageSlots']:
        raw_range(binary, row)
        raw_count += 1
    for expected in ['FeatureProfileBase', 'ImageEffectProfileBase']:
        matches = [r for r in native['metadataUsageSlots'] if r.get('method', {}).get('type') == 'List`1' and r['method']['method'] == '.ctor'
            and len(r['classArguments']) == 1 and r['classArguments'][0].get('name') == expected
            and r['classArguments'][0].get('namespace') == 'RenderStackStructure.Data']
        if not matches:
            raise ValueError('selected original closed list-constructor binding absent')
        for match in matches:
            generic = [r for r in retained['retainedCallBindings']['generic'] if r['methodIndex'] == match['method']['methodIndex'] and r['va'] == '0x183525200'
                and len(r['classArguments']) == 1 and r['classArguments'][0].get('name') == '__Canon']
            if not generic:
                raise ValueError('closed list constructor lacks original canonical generic method pointer')
            constructor_bindings.append({'closedOriginalMetadataUsage': match, 'canonicalOriginalGenericEntries': generic})
    app = next(m for t in native['declarations'] for m in t['methods'] if m['token'] == 0x06001871)
    instructions = [i for b in bodies if any(m['methodDefinitionIndex'] == app['methodIndex'] for m in b['mappings']) for i in b['instructions']]
    if len(instructions) != 3 or [i['text'] for i in instructions[:2]] != ['xor edx,edx', 'mov byte ptr [rcx+20h],1'] or instructions[2]['nearTarget'] != 0x185507030:
        raise ValueError('original enabled-field-before-base constructor witness differs')
    api = next((x for x in native['managedCallCandidates'] if x['va'] == '0x185507030'), None)
    if not api or not any(c['type'] == 'UnityEngine.ScriptableObject' and c['method'] == '.ctor' for c in api['candidates']):
        raise ValueError('original external ScriptableObject constructor identity differs')
    return binary, bodies, raw_count, constructor_bindings

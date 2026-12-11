"""Static recovery data and helpers for RenderStack image effects."""
import copy
import hashlib
import json
from pathlib import Path
import re
import struct
import subprocess
from inspect_buffers_recovery import identity
from inspect_renderstack_leaf_accessors import source_fields
from inspect_renderstack_image_effects import validate_fragments, bind_icall_caches
from inspect_renderstack_image_effects_eh import validate_fragments as validate_eh
from inspect_renderstack_image_effects_source import BODIES, INITIALIZERS, NATIVE, PROOF
from recover_renderstack_volumes import member_body, normalized
ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
LEAVES = {0x18BB: ('ImageEffectContext', 'return this.CommandBuffer__BackingField;'),
    0x18BE: ('ImageEffectContext', 'return this.Source__BackingField;'),
    0x18C0: ('ImageEffectContext', 'return this.Destination__BackingField;'),
    0x18C6: ('ImageEffects', 'return this.Context__BackingField;')}
ALIASES = {'<CommandBuffer>k__BackingField': 'CommandBuffer__BackingField',
    '<Source>k__BackingField': 'Source__BackingField', '<Destination>k__BackingField': 'Destination__BackingField',
    '<Context>k__BackingField': 'Context__BackingField'}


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


def profiler_cctor_ops(method):
    return [line.split(': ', 1)[1] for line in method['body']]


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
            if implicit and owner['name'] == 'ProfilerMarkers' and method['signature'] == 'System.Void RenderStackStructure.Utils.ProfilerMarkers::.cctor()':
                if t['flags'] & 0x100000 == 0:
                    raise ValueError('implicit original cctor requires BeforeFieldInit')
                expected_ops = [
                    'newobj System.Void System.Collections.Generic.Dictionary`2<System.Type,System.ValueTuple`2<System.String,Unity.Profiling.ProfilerMarker>>::.ctor()',
                    'stsfld System.Collections.Generic.Dictionary`2<System.Type,System.ValueTuple`2<System.String,Unity.Profiling.ProfilerMarker>> RenderStackStructure.Utils.ProfilerMarkers::Markers',
                    'ret']
                if profiler_cctor_ops(method) != expected_ops:
                    raise ValueError('implicit profiler cctor IL differs')
                annotation = annotation or '0x06001293'
            elif not annotation:
                raise ValueError('unannotated original method')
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


def compare_contracts(original, recovered, native):
    original = copy.deepcopy(original)
    recovered = copy.deepcopy(recovered)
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
        comments = [f'// Reimplemented token=0x{0x06000000 | rid:08X}; native variants in {NATIVE}.', '// Evidence: ' + PROOF + '.']
        if [line.strip() for line in lines[:2]] != comments or normalized('\n'.join(lines[2:])) != normalized(expected):
            raise ValueError('reviewed native-backed source body changed')
    for name, mapping in INITIALIZERS.items():
        for expected in mapping.values():
            if normalized(expected) not in normalized(texts[name]):
                raise ValueError('native field initialization changed')
    if re.search(r'\bstatic\s+ProfilerMarkers\s*\(', texts['ProfilerMarkers']):
        raise ValueError('native BeforeFieldInit representation changed')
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
    pe = Path(native['binary']['path']).read_bytes()
    metadata = Path(native['metadata']['path']).read_bytes()
    if hashlib.sha256(pe).hexdigest() != native['binary']['sha256'] or hashlib.sha256(metadata).hexdigest() != native['metadata']['sha256']:
        raise ValueError('original PE/metadata identity differs')
    for name in ['retainedNativeAnalysis', 'retainedSupportAnalysis', 'retainedCallBindings']:
        row = native[name]
        if identity(Path(row['path']))['sha256'] != row['sha256']:
            raise ValueError('retained native analysis changed')
    bodies = json.loads(Path(native['retainedNativeAnalysis']['path']).read_text())
    support = json.loads(Path(native['retainedSupportAnalysis']['path']).read_text())
    tails = {int(r['targetVA'], 16) for r in native['externalTailTransfers']}
    validate_fragments(bodies, tails)
    validate_fragments(support)
    for row in bodies + support + native['internalCallBindings']['nativeWrapperRegions'] + native['internalCallBindings']['keys'] + [native['noNormalReturnHelper']]:
        raw_range(pe, row)
    if bind_icall_caches(bodies, native['internalCallBindings']) != native['internalCallCacheBindings']:
        raise ValueError('original ICALL key/resolver/cache association changed')
    if [(r['originalCallerToken'], r['method'], r['virtualSlot'], r['nativeVtableOperand']) for r in native['virtualApiBindings']] != [
        ('0x06001292', 'get_FullName', 37, '[rdx+388h]'), ('0x060018CD', 'IsAssignableFrom', 33, '[r8+348h]')]:
        raise ValueError('original System.Type virtual API association changed')
    for body in bodies:
        for method in body['mappings']:
            if struct.unpack_from('<Q', pe, method['pointerFileOffset'])[0] != int(method['nativeVA'], 16):
                raise ValueError('original module entry changed')
    for region in native['internalCallBindings']['nativeWrapperRegions']:
        for method in region['methods']:
            if struct.unpack_from('<Q', pe, method['pointerFileOffset'])[0] != int(region['va'], 16):
                raise ValueError('original wrapper module entry changed')
    for record in native['exceptionHandling']:
        validate_eh([{'ownerEntryVA': r['va'], **r} for r in record['nativeBodies']])
        for row in record['nativeBodies'] + record['rawRegions']:
            raw_range(pe, row)
    for region in native['nativeContainers']:
        if 'unwindBytesHex' in region:
            raw = bytes.fromhex(region['unwindBytesHex'])
            if pe[region['unwindFileOffset']:region['unwindFileOffset'] + len(raw)] != raw:
                raise ValueError('native unwind changed')
    for t in native['engineEnumLiterals']:
        for row in t['values']:
            raw = bytes.fromhex(row['rawBytes'])
            if metadata[row['metadataFileOffset']:row['metadataFileOffset'] + len(raw)] != raw:
                raise ValueError('original enum metadata literal changed')
    result = next(t for t in native['engineEnumLiterals'] if t['name'] == 'RenderStackStructure.Core.RenderResult')
    if [(v['name'], v['value']) for v in result['values']] != [('Execute', 0), ('Skip', 1)]:
        raise ValueError('original RenderResult contract differs')
    if native['parameterDefaults'] or len(native['exceptionHandling']) != 4 or len(native['internalCallBindings']['keys']) != 3:
        raise ValueError('native EH/ICALL/default inventory changed')
    if {r['literal'] for r in native['metadataUsageSlots'] if 'literal' in r} != {'[rs] ', '_imageEffects', 'Image Effects', 'ImgEffectsTex1', 'ImgEffectsTex2'}:
        raise ValueError('original string literal inventory differs')
    return pe, bodies


def mutations(texts, native, pe, bodies, original, recovered):
    passed = []
    def reject(label, action):
        try:
            action()
        except (ValueError, KeyError, IndexError, TypeError):
            passed.append(label)
            return
        raise ValueError('negative guard accepted ' + label)
    changed = dict(texts)
    changed['ImageEffects'] = changed['ImageEffects'].replace('result != RenderResult.Skip', 'result == RenderResult.Execute')
    reject('invalid RenderResult swap behavior', lambda: validate_source(changed, native))
    changed = dict(texts)
    changed['ImageEffects'] = changed['ImageEffects'].replace('0x4001894', 'SWAP').replace('0x4001895', '0x4001894').replace('SWAP', '0x4001895')
    reject('swapped field TokenAttribute identifiers', lambda: validate_source(changed, native))
    changed = dict(texts)
    changed['ImageEffectContext'] = changed['ImageEffectContext'].replace('Offset = "0x10"', 'Offset = "0x18"')
    reject('native field offset', lambda: validate_source(changed, native))
    changed = dict(texts)
    changed['ProfilerMarkers'] = re.sub(r'Markers\s*=\s*new Dictionary', 'Markers = null; // new Dictionary', changed['ProfilerMarkers'])
    reject('implicit static field initializer', lambda: validate_source(changed, native))
    changed = copy.deepcopy(recovered)
    changed['types'][0]['flags'] ^= 0x100000
    reject('BeforeFieldInit flag', lambda: compare_contracts(copy.deepcopy(original), changed, native))
    changed = copy.deepcopy(recovered)
    ms = changed['types'][0]['methods']
    ms[0]['annotationToken'], ms[1]['annotationToken'] = ms[1]['annotationToken'], ms[0]['annotationToken']
    reject('swapped original method tokens', lambda: compare_contracts(copy.deepcopy(original), changed, native))
    changed = copy.deepcopy(recovered)
    changed['types'][0]['annotationToken'], changed['types'][1]['annotationToken'] = changed['types'][1]['annotationToken'], changed['types'][0]['annotationToken']
    reject('swapped original type tokens', lambda: compare_contracts(copy.deepcopy(original), changed, native))
    changed = copy.deepcopy(recovered)
    changed['types'][0]['methods'][0]['flags'] ^= 0x20
    reject('method declaration flags', lambda: compare_contracts(copy.deepcopy(original), changed, native))
    changed = copy.deepcopy(original)
    fields = next(t for t in changed['types'] if t['name'].endswith('.ImageEffectContext'))['fields']
    fields[0]['annotationToken'], fields[1]['annotationToken'] = fields[1]['annotationToken'], fields[0]['annotationToken']
    reject('independent original Cecil field token association', lambda: compare_contracts(changed, recovered, native))
    changed = copy.deepcopy(original)
    properties = next(t for t in changed['types'] if t['name'].endswith('.ImageEffectContext'))['properties']
    properties[0]['annotationToken'], properties[1]['annotationToken'] = properties[1]['annotationToken'], properties[0]['annotationToken']
    reject('independent original Cecil property token association', lambda: compare_contracts(changed, recovered, native))
    changed = copy.deepcopy(native)
    method = next(m for t in changed['declarations'] for m in t['methods'] if m['token'] == 0x060018C4)
    method['returnTypeContract']['name'] = 'Vector3'
    reject('full native return type association', lambda: compare_contracts(original, recovered, changed))
    changed = copy.deepcopy(native)
    method = next(m for t in changed['declarations'] for m in t['methods'] if m['token'] == 0x06001292)
    method['parameters'][0]['typeContract']['attrs'] = '0x0010'
    reject('full native parameter flags association', lambda: compare_contracts(original, recovered, changed))
    changed = copy.deepcopy(native)
    method = next(m for t in changed['declarations'] for m in t['methods'] if m['token'] == 0x06001292)
    method['iflags'] ^= 1
    reject('full native implementation flags association', lambda: compare_contracts(original, recovered, changed))
    changed = copy.deepcopy(recovered)
    cctor = next(m for t in changed['types'] for m in t['methods'] if 'ProfilerMarkers::.cctor()' in m['signature'])
    cctor['body'][1] = cctor['body'][1].replace('stsfld ', 'ldsfld ')
    reject('exact implicit cctor opcode order', lambda: compare_contracts(original, changed, native))
    cctor['annotationToken'] = '0x06001293'
    reject('implicit cctor IL after logical token normalization', lambda: compare_contracts(original, changed, native))
    changed = copy.deepcopy(recovered)
    next(t for t in changed['types'] if t['name'].endswith('.ProfilerMarkers'))['methods'][0]['returnAttributes'].append('unexpected')
    reject('return parameter attributes', lambda: compare_contracts(original, changed, native))
    changed = copy.deepcopy(bodies)
    changed[0]['instructions'].pop(0)
    reject('missing native CFG instruction', lambda: validate_fragments(changed, {int(r['targetVA'], 16) for r in native['externalTailTransfers']}))
    changed = copy.deepcopy(bodies[0])
    changed['bytesHex'] = '00' + changed['bytesHex'][2:]
    reject('native raw range corruption', lambda: raw_range(pe, changed))
    changed = copy.deepcopy(native['internalCallBindings'])
    cache = int(native['internalCallCacheBindings'][0]['matchedCacheVA'], 16)
    store = next(i for r in changed['nativeWrapperRegions'] for i in r['instructions'] if i.get('memoryAddress') == cache and i.get('op0Kind') == 'Memory' and i.get('op1Register') == 'RAX')
    store['memoryAddress'] ^= 8
    reject('original ICALL cache association', lambda: bind_icall_caches(bodies, changed))
    changed = copy.deepcopy(native)
    changed['virtualApiBindings'][0]['method'] = 'get_Name'
    reject('FullName versus inherited Name virtual slot', lambda: check_native(changed))
    return {'status': 'passed', 'guards': passed}

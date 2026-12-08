"""Read-only byte, external API and source-layout guards for frustum recovery.

These checks inspect original files and retained offline decodes. They never
execute the original module, Unity, jobs, Burst or GPU code.
"""
import hashlib
import json
from pathlib import Path
import re
import struct

from inspect_buffers_recovery import identity
from inspect_metadata107 import read_header, determine_widths, schemas, make_struct
from inspect_renderstack_frustum_search import bind_icall_caches, validate_fragments
from inspect_renderstack_leaf_accessors import source_fields
from inspect_registration import METADATA_FIELDS
from inspect_runtime_startup import StartupPE
from inspect_type_contracts import constant_value


def _number(value):
    return int(value, 0) if isinstance(value, str) else value


def _type(contract):
    kind = contract['kind']
    if kind in {'VAR', 'MVAR'}:
        name = contract['name']
    elif kind == 'GENERICINST':
        name = _type(contract['definition']) + '<' + ','.join(_type(c) for c in contract['arguments']) + '>'
    elif kind == 'PTR':
        name = _type(contract['element']) + '*'
    elif kind == 'SZARRAY':
        name = _type(contract['element']) + '[]'
    elif 'declaringType' in contract:
        name = _type(contract['declaringType']) + '/' + contract['name']
    elif 'name' in contract:
        name = (contract.get('namespace', '') + '.' if contract.get('namespace') else '') + contract['name']
    else:
        raise ValueError('Unsupported/unbound native API type: ' + str(contract))
    return name + ('&' if contract.get('byref') else '')


def _consumed_json(record):
    path = Path(record['path'])
    raw = path.read_bytes()
    if hashlib.sha256(raw).hexdigest() != record['sha256']:
        raise ValueError('Retained native file identity differs: ' + str(path))
    return json.loads(raw.decode('utf-8-sig'))


def guard_raw_ranges(native):
    """Return (entry fragments, checked byte-range count, layout/dispatch evidence)."""
    binary_path = Path(native['binary']['path'])
    pe = StartupPE(binary_path)
    binary = pe.data
    metadata = Path(native['metadata']['path']).read_bytes()
    if hashlib.sha256(binary).hexdigest() != native['binary']['sha256'] or hashlib.sha256(metadata).hexdigest() != native['metadata']['sha256']:
        raise ValueError('Original module/metadata identity differs')
    registration = _consumed_json(native['registration'])
    if registration['binary']['sha256'] != native['binary']['sha256'] or registration['metadata']['sha256'] != native['metadata']['sha256']:
        raise ValueError('Frozen registration input identity differs')
    fields = registration['metadataRegistrationCandidates'][0]['fields']
    generic_pointers = registration['codeRegistrationCandidates'][0]['fields']['genericMethodPointers']
    sections = read_header(metadata); widths, _ = determine_widths(sections, fields['types']['count'])
    metadata_schemas = schemas(widths)
    def metadata_row(table, index):
        decoder, names = make_struct(metadata_schemas[table], widths); section = sections[table]
        if not 0 <= index < section['count'] or section['size'] != section['count'] * decoder.size:
            raise ValueError('Original metadata table index/stride differs')
        result = {}
        for (name, kind), value in zip(names, decoder.unpack_from(metadata, section['offset'] + index * decoder.size)):
            result[name] = -1 if kind.startswith('@') and value == (1 << (8 * widths[kind[1:]])) - 1 else value
        return result
    def metadata_string(index):
        section = sections['strings']; begin = section['offset'] + index
        end = metadata.find(b'\0', begin, section['offset'] + section['size'])
        if not 0 <= index < section['size'] or end < 0:
            raise ValueError('Original metadata name outside string section')
        return metadata[begin:end].decode('utf-8')
    images = [metadata_row('images', i) for i in range(sections['images']['count'])]
    modules = {m['name']: m for m in registration['codeRegistrationCandidates'][0]['modules']}
    checked = 0

    def raw(row, data=binary, offset='fileOffset', key='bytesHex', digest='sha256'):
        nonlocal checked
        value = bytes.fromhex(row[key]); position = row[offset]
        if not isinstance(position, int) or position < 0 or position + len(value) > len(data) or data[position:position + len(value)] != value:
            raise ValueError('Retained original byte range differs: ' + str((position, key)))
        if digest in row and hashlib.sha256(value).hexdigest() != row[digest]:
            raise ValueError('Retained original range digest differs')
        if value and offset == 'fileOffset' and 'va' in row and pe.offset(_number(row['va']), len(value)) != position:
            raise ValueError('Original range virtual/file address association differs')
        if key == 'bytesHex' and 'endExclusive' in row and _number(row['endExclusive']) - _number(row['va']) != len(value):
            raise ValueError('Retained original code extent differs')
        checked += 1
        return value

    def pointer(position, target):
        nonlocal checked
        if not isinstance(position, int) or position < 0 or position + 8 > len(binary) or struct.unpack_from('<Q', binary, position)[0] != _number(target):
            raise ValueError('Original method/registration pointer differs')
        checked += 1

    metadata_registration = registration['metadataRegistrationCandidates'][0]
    for index, (name, stride) in enumerate(METADATA_FIELDS):
        position = pe.offset(_number(metadata_registration['va']), 128) + index * 16
        count, target = struct.unpack_from('<QQ', binary, position)
        if count != fields[name]['count'] or target != _number(fields[name]['pointer']) or (count and pe.offset(target, count * stride) != fields[name]['fileOffset']):
            raise ValueError('Original metadata registration count/table pointer differs')
        checked += 1
    code_registration = registration['codeRegistrationCandidates'][0]
    count, target = struct.unpack_from('<QQ', binary, pe.offset(_number(code_registration['va']), 32) + 16)
    if count != generic_pointers['count'] or target != _number(generic_pointers['pointer']) or pe.offset(target, count * 8) != generic_pointers['fileOffset']:
        raise ValueError('Original generic method pointer registration differs')
    checked += 1

    def scalar(row, kind):
        value = raw(row, metadata, offset='metadataFileOffset', key='rawBytes', digest='unused')
        if row.get('dataIndex', -1) >= 0 and row['metadataFileOffset'] != sections['fieldAndParameterDefaultValueData']['offset'] + row['dataIndex']:
            raise ValueError('Original constant data-index association differs')
        kinds = {'I4': 8, 'U4': 9, 'R4': 12, 'R8': 13, 'BOOLEAN': 2}
        decoded, end = constant_value(value, 0, kinds[kind])
        if end != len(value) or (struct.pack('<f', decoded) != struct.pack('<f', row['value']) if kind == 'R4' else decoded != row['value']):
            raise ValueError('Original constant decoded value differs')

    retained = {k: _consumed_json(native[k]) for k in ['retainedNativeAnalysis', 'retainedSupportAnalysis', 'retainedCallBindings', 'retainedExceptionAnalysis']}
    bodies = retained['retainedNativeAnalysis']; support = retained['retainedSupportAnalysis']; calls = retained['retainedCallBindings']
    validate_fragments(bodies, {_number(r['targetVA']) for r in native['externalTailTransfers']})
    validate_fragments(support)
    icalls = native['internalCallBindings']; dependencies = native['dependencies']
    validate_fragments(dependencies['nativeRegions'])
    for row in bodies + support + retained['retainedExceptionAnalysis'] + [native['noNormalReturnHelper'], native['classInitializationRuntimeBoundary']] + icalls['nativeWrapperRegions'] + icalls['keys'] + native['selectedDataConstants'] + dependencies['initialRegions'] + dependencies['nativeRegions']:
        raw(row)
    for row in native['nativeContainers'] + [native['classInitializationRuntimeBoundary']] + dependencies['initialRegions'] + dependencies['nativeRegions']:
        if 'unwindBytesHex' in row:
            function = pe.function(_number(row.get('ownerEntryVA', row['va'])))
            if not function or not function[2] or pe.offset(function[2]) != row['unwindFileOffset']:
                raise ValueError('Original code-to-unwind pointer association differs')
            raw(row, offset='unwindFileOffset', key='unwindBytesHex', digest='unused')
    for context in native['exceptionContracts']:
        # The selected original methods currently have no language-handler EH.
        # Refuse a changed schema rather than silently dropping handler tables.
        raise ValueError('New frustum language-handler EH requires an explicit raw table guard: ' + str(context))

    mappings = [m for body in bodies for m in body['mappings']] + calls['direct'] + calls['generic']
    for row in mappings:
        pointer(row['pointerFileOffset'], row.get('nativeVA', row.get('va')))
        method_index = row.get('methodDefinitionIndex', row.get('methodIndex'))
        declaration = metadata_row('methods', method_index); owner = metadata_row('typeDefinitions', declaration['declaringType'])
        if row['method'] != metadata_string(declaration['nameIndex']):
            raise ValueError('Original called method definition/name differs')
        owner_name = metadata_string(owner['nameIndex']); namespace = metadata_string(owner['namespaceIndex'])
        if ('type' in row and row['type'] not in {owner_name, namespace + '.' + owner_name}) or ('namespace' in row and row['namespace'] != namespace):
            raise ValueError('Original called method declaring type identity differs')
        image = next(im for im in images if im['typeStart'] <= declaration['declaringType'] < im['typeStart'] + im['typeCount'])
        image_name = metadata_string(image['nameIndex'])
        if 'image' in row and row['image'] != image_name:
            raise ValueError('Original called method image owner differs')
        if 'methodSpecBytesHex' not in row:
            position = pe.offset(_number(modules[image_name]['methodPointers'])) + ((declaration['token'] & 0xFFFFFF) - 1) * 8
            if row['pointerFileOffset'] != position:
                raise ValueError('Original called module token-to-pointer association differs')
            continue
        spec = raw(row, offset='methodSpecFileOffset', key='methodSpecBytesHex', digest='unused')
        mapping = raw(row, offset='genericMappingFileOffset', key='genericMappingBytesHex', digest='unused')
        method, class_inst, method_inst = struct.unpack('<iii', spec)
        spec_index, pointer_index, invoker, adjustor = struct.unpack('<iiii', mapping)
        if method != row.get('methodDefinitionIndex', row.get('methodIndex')) or spec_index != row['methodSpecIndex'] or pointer_index != row['genericMethodPointerIndex']:
            raise ValueError('Original generic method/spec/mapping association differs')
        if row['methodSpecFileOffset'] != fields['methodSpecs']['fileOffset'] + spec_index * 12 or row['pointerFileOffset'] != generic_pointers['fileOffset'] + pointer_index * 8:
            raise ValueError('Original generic table/pointer index differs')
        if (row['genericMappingFileOffset'] - fields['genericMethodTable']['fileOffset']) % 16:
            raise ValueError('Original generic mapping row is unaligned')
        if 'invokerIndex' in row and (invoker, adjustor) != (row['invokerIndex'], row['adjustorIndex']):
            raise ValueError('Original generic invoker/adjustor differs')
        for label, index in [('class', class_inst), ('method', method_inst)]:
            arguments = row.get(label + 'Arguments', row.get('typeArguments' if label == 'class' else 'methodArguments', []))
            if index < 0:
                if arguments:
                    raise ValueError('Arguments supplied for absent generic instantiation')
                continue
            position = fields['genericInsts']['fileOffset'] + index * 8
            if not 0 <= index < fields['genericInsts']['count']:
                raise ValueError('Generic instantiation index exceeds original table')
            instance = struct.unpack_from('<Q', binary, position)[0]; pointer(position, instance)
            inst_offset = pe.offset(instance, 16)
            count, types_pointer = struct.unpack_from('<I4xQ', binary, inst_offset)
            if count != len(arguments):
                raise ValueError('Original generic argument count differs')
            for i, argument in enumerate(arguments):
                argument_pointer = struct.unpack_from('<Q', binary, pe.offset(types_pointer, count * 8) + i * 8)[0]
                expected_pointer = struct.unpack_from('<Q', binary, fields['types']['fileOffset'] + argument['index'] * 8)[0]
                if argument_pointer != expected_pointer:
                    raise ValueError('Original generic argument type pointer differs')
                pointer(pe.offset(types_pointer, count * 8) + i * 8, expected_pointer)

    for usage in native['metadataUsageSlots']:
        value = _number(usage['encoded']); position = pe.offset(_number(usage['va']), 8)
        pointer(position, value)
        if usage['kind'] != value >> 29 or usage['index'] != (value & 0x1FFFFFFE) >> 1 or not value & 1:
            raise ValueError('Original metadata usage kind/index/tag differs')
    for context in native['genericContexts']:
        raw(context, offset='rangeFileOffset', key='rangeBytesHex', digest='unused')
        for entry in context['entries']:
            raw(entry)

    for t in native['declarations']:
        original_type = metadata_row('typeDefinitions', t['typeDefinitionIndex'])
        if any(t[k] != original_type[k] for k in original_type):
            raise ValueError('Selected native type metadata row differs')
        table = t['fieldOffsetTableEvidence']; values = raw(table)
        raw(table, offset='registrationPointerFileOffset', key='registrationPointerBytesHex', digest='unused')
        if table['registrationPointerFileOffset'] != fields['fieldOffsets']['fileOffset'] + t['typeDefinitionIndex'] * 8:
            raise ValueError('Selected field offset registration index differs')
        pointer(table['registrationPointerFileOffset'], _number(table['va']))
        if list(struct.unpack('<' + 'i' * len(t['fields']), values)) != [f['nativeOffset'] for f in t['fields']]:
            raise ValueError('Selected native field offset association differs')
        for f in t['fields']:
            if 'default' in f:
                scalar(f['default'], f['typeContract']['kind'])
        if len(t['virtualSlots']) != t['vtable_count'] or len(t['interfaceOffsets']) != t['interface_offsets_count']:
            raise ValueError('Selected original vtable/interface row inventory differs')
        for slot, row in enumerate(t['virtualSlots']):
            value = struct.unpack('<I', raw(row, metadata, offset='metadataFileOffset'))[0]
            if row['metadataFileOffset'] != sections['vtableMethods']['offset'] + (t['vtableStart'] + slot) * 4 or row['slot'] != slot or value != row['encoded'] or value >> 29 != row['usageKind'] or (value & 0x1FFFFFFE) >> 1 != row['usageIndex']:
                raise ValueError('Original vtable slot/encoded owner association differs')
        for index, row in enumerate(t['interfaceOffsets']):
            if row['metadataFileOffset'] != sections['interfaceOffsets']['offset'] + (t['interfaceOffsetsStart'] + index) * 8 or struct.unpack('<ii', raw(row, metadata, offset='metadataFileOffset')) != (row['interfaceTypeIndex'], row['offset']):
                raise ValueError('Original interface offset row differs')
    for row in native['parameterDefaults']:
        if row['dataIndex'] < 0:
            if row['value'] is not None or row['rawBytes'] or row['metadataFileOffset'] is not None:
                raise ValueError('Original null/default-struct parameter row differs')
        else:
            scalar(row, row['constantType']['kind'])
    for enum in native['engineEnumLiterals']:
        for row in enum['values']:
            if row['metadataFileOffset'] is not None:
                scalar(row, 'I4')

    layouts = {}
    for layout in dependencies['layouts']:
        ti = layout['typeDefinitionIndex']; size = raw(layout['sizeRecord']); offsets = raw(layout['fieldOffsetTable'])
        raw(layout, offset='registrationPointerFileOffset', key='registrationPointerBytesHex', digest='unused')
        if struct.unpack_from('<I', size)[0] != layout['instanceSize'] or layout['registrationPointerFileOffset'] != fields['typeDefinitionsSizes']['fileOffset'] + ti * 8:
            raise ValueError('Original type instance-size/registration association differs')
        pointer(layout['registrationPointerFileOffset'], struct.unpack('<Q', bytes.fromhex(layout['registrationPointerBytesHex']))[0])
        if pe.offset(struct.unpack('<Q', bytes.fromhex(layout['registrationPointerBytesHex']))[0], len(size)) != layout['sizeRecord']['fileOffset']:
            raise ValueError('Original type size record pointer differs')
        if list(struct.unpack('<' + 'i' * len(layout['fields']), offsets)) != [f['nativeOffset'] for f in layout['fields']]:
            raise ValueError('External layout field-offset table differs')
        field_pointer_offset = fields['fieldOffsets']['fileOffset'] + ti * 8
        field_pointer = struct.unpack_from('<Q', binary, field_pointer_offset)[0]
        if layout['fields'] and pe.offset(field_pointer, len(offsets)) != layout['fieldOffsetTable']['fileOffset']:
            raise ValueError('External field-offset table registration pointer differs')
        pointer(field_pointer_offset, field_pointer)
        layouts[layout['name']] = layout
    required = {'Unity.Mathematics.float3': (28, {'x': 16, 'y': 20, 'z': 24}),
        'Unity.Mathematics.float4': (32, {'x': 16, 'y': 20, 'z': 24, 'w': 28}),
        'Unity.Burst.Intrinsics.v256': (48, {'Float' + str(i): 16 + i * 4 for i in range(8)})}
    for name, (size, offsets) in required.items():
        layout = layouts[name]; actual = {f['name']: f['nativeOffset'] for f in layout['fields']}
        if layout['instanceSize'] != size or any(actual.get(k) != v for k, v in offsets.items()):
            raise ValueError('Original selected numeric boxed layout differs: ' + name)

    zero = next(r for r in dependencies['initialRegions'] if r['va'] == '0x1806BBB50')
    instructions = {i['text'] for i in zero['instructions']}
    if len(dependencies['zeroFillJumpTables']) != 4 or 'lea r10,[180000000h]' not in instructions:
        raise ValueError('External zero-fill base/table inventory differs')
    for row, (displacement, count, register) in zip(dependencies['zeroFillJumpTables'], [(0x6A277A0, 16, 'r8'), (0x6A277E0, 9, 'r11'), (0x6A27804, 9, 'r11'), (0x6A27828, 9, 'r11')]):
        values = raw(row)
        operand = f'mov {"r9d" if register == "r8" else "r11d"},[r10+{register}*4+{displacement:X}h]'
        targets = [pe.base + v for v in struct.unpack('<' + 'I' * count, values)]
        if row['fileOffset'] != pe.offset(pe.base + displacement, count * 4) or row['sourceOperand'] != operand or operand not in instructions or targets != [_number(v) for v in row['targets']] or any(not _number(zero['va']) <= v < _number(zero['endExclusive']) for v in targets):
            raise ValueError('Original zero-fill table operand/target/bounds differs')

    expected = {'0x185C75C98': ('Unity.Jobs.LowLevel.Unsafe.JobsUtility', 'Schedule_Injected'),
        '0x185C75CE0': ('Unity.Jobs.LowLevel.Unsafe.JobsUtility', 'ScheduleParallelFor_Injected')}
    if {k['va'] for k in icalls['keys']} != set(expected) or bind_icall_caches(bodies, icalls) != native['internalCallCacheBindings']:
        raise ValueError('Original job scheduling ICALL/cache inventory differs')
    for key in icalls['keys']:
        api = key['canonicalOriginalApi']; name = expected[key['va']]
        matches = {(w['registeredEntryVA'], m['methodIndex']) for w in key['registeredWrapperMatches'] for m in w['methods'] if (m['declaringType'], m['method']) == name}
        if (api['declaringType'], api['method']) != name or matches != {(key['canonicalWrapperEntryVA'], api['methodIndex'])}:
            raise ValueError('Canonical original scheduling API owner/wrapper differs')
        pointer(api['pointerFileOffset'], key['canonicalWrapperEntryVA'])
        cache = next(r for r in native['internalCallCacheBindings'] if r['lookupStringVA'] == key['va'])
        if key['canonicalWrapperEntryVA'] not in {r['ownerEntryVA'] for r in cache['registeredWrapperLookupSites']}:
            raise ValueError('Canonical scheduling wrapper lacks matching resolver/cache/dispatch closure')
    evidence = {'status': 'passed', 'retainedFragments': len(bodies), 'supportFragments': len(support), 'dependencyClosedFragments': len(dependencies['nativeRegions']),
        'layoutCount': len(layouts), 'numericBoxedLayouts': {name: {'instanceSize': size, 'fieldOffsets': offsets} for name, (size, offsets) in required.items()},
        'canonicalSchedulingIcalls': len(expected), 'zeroFillJumpTables': 4,
        'scope': 'Original bytes, method/spec/mapping/type pointers, defaults, metadata usage slots, field/size tables, virtual/interface rows, closed dependencies and scheduling ICALL cache closure. External runtime/CRT/jobs/Burst implementations are retained boundaries, not executed or promoted.'}
    return bodies, checked, evidence


def guard_apis(native, path):
    """Bind the 18 independently required actual-source API declarations."""
    path = Path(path); before = identity(path); raw = path.read_bytes()
    if hashlib.sha256(raw).hexdigest() != before['sha256']:
        raise ValueError('Required API proof changed during consumption')
    report = json.loads(raw.decode('utf-8-sig')); required = report['apis']
    expected = {('Unity.Burst.dll', token) for token in [0x06000024, 0x06000019, 0x060000DC, 0x06000A9F]}
    expected |= {('UnityEngine.CoreModule.dll', token) for token in [0x0600014B, 0x0600000F, 0x06000021, 0x060003F2, 0x060003F0]}
    expected |= {('UnityEngine.MathematicsModule.dll', token) for token in [0x060000D1, 0x060000DA, 0x060000D9, 0x060000D8, 0x060000D7, 0x060000D6, 0x060000DC, 0x0600002D, 0x06000028]}
    if report['status'] != 'passed' or report['requiredApisDerivedFromActualGameIL'] is not True or len(required) != 18 or {(r['image'], _number(r['originalToken'])) for r in required} != expected or len({r['requiredSourceCall'] for r in required}) != 18:
        raise ValueError('Independent actual-source API inventory differs')
    bindings = []
    for row in required:
        candidates = [a for a in native['dependencies']['apis'] if a['image'] == row['image'] and a['token'] == _number(row['originalToken'])]
        if len(candidates) != 1:
            raise ValueError('Original native API token/image binding absent or ambiguous')
        api = candidates[0]
        parameters = [{'name': p['name'], 'type': _type(p['typeContract']), 'flags': _number(p['typeContract']['attrs'])} for p in api['parameters']]
        generics = [{'name': g['name'], 'flags': g['flags'], 'constraints': [_type(c) for c in g['constraints']]} for g in api['genericParameters']]
        signature = _type(api['returnTypeContract']) + ' ' + api['declaringTypeName'] + '::' + api['name'] + '(' + ','.join(p['type'] for p in parameters) + ')'
        if row['owner'] != api['declaringTypeName'] or row['originalSignature'] != signature or row['returnType'] != _type(api['returnTypeContract']) or row['flags'] != api['flags'] or row['implementationFlags'] != api['iflags'] or row['hasThis'] != (not bool(api['flags'] & 0x10)) or row['parameters'] != parameters or row['genericParameters'] != generics:
            raise ValueError('Independent Cecil/native API owner/signature/flags/constraints differ: ' + row['originalSignature'])
        bindings.append({'image': row['image'], 'originalToken': row['originalToken'], 'methodIndex': api['methodIndex'], 'signature': signature, 'genericParameters': generics})
    if identity(path)['sha256'] != before['sha256']:
        raise ValueError('Required API proof changed during guard')
    return {'status': 'passed', 'requiredApis': 18, 'requiredApiEvidence': before, 'bindings': bindings,
        'scope': 'Exact image/token/owner/return/parameters/static shape/flags/generic constraints bind independently inspected original Cecil APIs to original native metadata. External implementations and fixture equivalence are not claimed.'}


def guard_source_offsets(native, source_path):
    """Check all 55 original source fields and 51 annotated native offsets."""
    source_path = Path(source_path); raw = source_path.read_bytes(); text = raw.decode('utf-8-sig')
    expected = {f"0x{f['token']:08X}": f['name'] for t in native['declarations'] for f in t['fields']}
    if len(expected) != 55 or source_fields(re.sub(r'(?m)^\s*//[^\n]*(?:\n|$)', '', text)) != expected:
        raise ValueError('Original source field token/identifier inventory differs')
    annotated = []; literals = []
    for t in native['declarations']:
        value_type = bool(t['bitfield'] & 1)
        for f in t['fields']:
            token = f['token']; flags = _number(f['typeContract']['attrs'])
            match = re.search(r'\[Token\(Token = "0x0*' + format(token, 'X') + r'"\)\]([^\[]*(?:\[(?!Token\()[^\]]*\][^\[]*)*)', text)
            if not match:
                raise ValueError('Source field declaration annotation absent')
            offsets = re.findall(r'(?:Il2CppDummyDll\.)?FieldOffset\(Offset = "(0x[0-9A-Fa-f]+)"\)', match[1])
            if flags & 0x40:
                if offsets:
                    raise ValueError('Literal source field unexpectedly has instance offset')
                literals.append(f'0x{token:08X}'); continue
            expected_offset = f['nativeOffset'] - (16 if value_type and not flags & 0x10 else 0)
            if len(offsets) != 1 or int(offsets[0], 16) != expected_offset:
                raise ValueError('Source original field/native boxed offset differs: ' + f'0x{token:08X}')
            annotated.append({'originalToken': f'0x{token:08X}', 'field': f['name'], 'nativeBoxedOffset': f['nativeOffset'], 'sourceOffset': expected_offset, 'boxedHeaderAdjustment': 16 if value_type and not flags & 0x10 else 0})
    if len(annotated) != 51 or len(literals) != 4:
        raise ValueError('Original source annotated/literal field inventory differs')
    if hashlib.sha256(source_path.read_bytes()).hexdigest() != hashlib.sha256(raw).hexdigest():
        raise ValueError('Source changed during field-offset guard')
    return {'status': 'passed', 'source': {'path': str(source_path.resolve()), 'sha256': hashlib.sha256(raw).hexdigest()},
        'fields': 55, 'annotatedOffsets': 51, 'literalFieldsWithoutOffsets': literals, 'bindings': annotated,
        'scope': 'Original Token-to-field identity and exact native offset annotations. Seven value-type owners use native boxed offsets minus the 16-byte object header; outer class and static offsets remain exact.'}

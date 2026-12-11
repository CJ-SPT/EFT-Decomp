"""Static recovery data and helpers for RenderStack profile factories."""
import copy, hashlib, json, re, struct
from pathlib import Path
from inspect_buffers_recovery import identity
from inspect_runtime_startup import StartupPE
from inspect_type_contracts import Contracts
from inspect_metadata107 import read_header, determine_widths, schemas, make_struct
from inspect_renderstack_camera_resources_recovery import shape
from inspect_renderstack_camera_renderer_recovery import type_name
from inspect_renderstack_leaf_accessors import source_fields
from inspect_renderstack_profile_factories import validate_fragments
from recover_renderstack_profile_factories import BODIES, SOURCES, NATIVE, PROOF
from recover_renderstack_volumes import member_body, normalized
ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
NAMES = {'FeatureProfile`1': 'FeatureProfile', 'ImageEffectProfile`1': 'ImageEffectProfile', 'QualitySettings`2': 'QualitySettings', 'Container': 'QualitySettings'}


def owner(t):
    return type_name(t['declaringTypeContract']) + '/' + t['name'] if t['declaringTypeContract'] else t['namespace'] + '.' + t['name']


def source(t): return SOURCES[NAMES[t['name']]]


def signature(t, m):
    return type_name(m['returnTypeContract']) + ' ' + owner(t) + '::' + m['name'] + '(' + ','.join(type_name(p['typeContract']) for p in m['parameters']) + ')'


def recheck(rows):
    for row in rows:
        if identity(Path(row['path']))['sha256'] != row['sha256']:
            raise ValueError('Consumed input changed: ' + row['path'])


def bind_native(original, native):
    types = {t['originalToken']: t for t in original['types']}; bindings = []
    if len(types) != 4 or len(original['types']) != 4: raise ValueError('Selected logical type inventory differs')
    refs = {int(t['originalToken'], 16): t for t in json.loads((ROOT / 'src/RenderStack/.type-reference-map.json').read_text())['types']}

    def generics(before, after, container, index, is_method):
        if len(before) != len(after) or (after and (container['ownerIndex'] != index or bool(container['is_method']) != is_method or container['type_argc'] != len(after))): raise ValueError('Generic container owner/arity/kind differs')
        for i, (a, b) in enumerate(zip(before, after)):
            if a['name'] != b['name'] or a['flags'] != b['flags'] or a['constraints'] != [type_name(c) for c in b['constraints']] or b['num'] != i or b['genericParameterIndex'] != container['genericParameterStart'] + i: raise ValueError('Generic parameter name/index/flags/constraints differs')

    for t in native['declarations']:
        token = f"0x{t['token']:08X}"; old = types.get(token); r = refs.get(t['token'])
        if not old or not r or old['name'] != owner(t) or old['flags'] != t['flags'] or r['name'] != owner(t) or r['primarySourcePath'] != source(t): raise ValueError('Original/native/map type owner/token/flags differ')
        if old['parent'] != type_name(t['parentTypeContract']) or old['interfaces'] != [type_name(c) for c in t['interfaceTypeContracts']] or old['events'] or t['event_count']: raise ValueError('Original/native type hierarchy/events differ')
        generics(old['genericParameters'], t['genericParameters'], t['genericContainer'], t['typeDefinitionIndex'], False)
        variables = {g['genericParameterIndex']: g for g in t['genericParameters']}

        def variable(c):
            if c['kind'] in {'VAR', 'MVAR'}:
                g = variables.get(c['genericParameterIndex'])
                if c['kind'] != 'VAR' or not g or g['name'] != c['name'] or g['num'] != c['genericParameterNumber'] or g['ownerIndex'] != t['genericContainerIndex']: raise ValueError('Type variable owner/kind/name/number differs')
            for key in ['element', 'definition', 'declaringType']:
                if key in c: variable(c[key])
            for child in c.get('arguments', []): variable(child)

        methods = {m['originalToken']: m for m in old['methods']}; fields = {f['originalToken']: f for f in old['fields']}; props = {p['originalToken']: p for p in old['properties']}
        if len(methods) != t['method_count'] or len(fields) != t['field_count'] or len(props) != t['property_count']: raise ValueError('Original method/field/property token inventory differs')
        for m in t['methods']:
            p = methods.get(f"0x{m['token']:08X}"); sig = signature(t, m)
            if not p or (p['signature'], p['flags'], p['implementationFlags'], p['returnFlags']) != (sig, m['flags'], m['iflags'], int(m['returnTypeContract']['attrs'], 16)): raise ValueError('Original/native method identity/signature/flags differ')
            generics(p['genericParameters'], m['genericParameters'], m['genericContainer'], m['methodIndex'], True)
            variable(m['returnTypeContract'])
            if len(p['parameters']) != len(m['parameters']): raise ValueError('Original parameter arity differs')
            for a, b in zip(p['parameters'], m['parameters']):
                variable(b['typeContract'])
                if (a['name'], a['type'], a['flags']) != (b['name'], type_name(b['typeContract']), int(b['typeContract']['attrs'], 16)): raise ValueError('Original/native parameter identity/type/flags differ')
            bindings.append({'originalToken': f"0x{m['token']:08X}", 'dummyToken': p['token'], 'declaringType': owner(t), 'originalSignature': sig, 'methodIndex': m['methodIndex'], 'typeDefinitionIndex': t['typeDefinitionIndex']})
        for f in t['fields']:
            p = fields.get(f"0x{f['token']:08X}"); variable(f['typeContract'])
            if not p or (p['name'], p['type'], p['flags']) != (f['name'], type_name(f['typeContract']), int(f['typeContract']['attrs'], 16)): raise ValueError('Original/native field identity/type/flags differ')
        for prop in t['properties']:
            p = props.get(f"0x{prop['token']:08X}")
            if not p or (p['name'], p['type'], p['flags']) != (prop['name'], type_name(prop['typeContract']), prop['attrs']): raise ValueError('Original/native property identity/type/flags differ')
            for key, kind in [('get', 'getterToken'), ('set', 'setterToken')]:
                expected = next((signature(t, m) for m in t['methods'] if m['token'] == prop[kind]), None)
                if p[key] != expected: raise ValueError('Property accessor association differs')
    return bindings


def compare_contracts(original, recovered, native):
    bindings = bind_native(original, native)
    a, b = copy.deepcopy(original['types']), copy.deepcopy(recovered['types'])
    for types in [a, b]:
        types.sort(key=lambda t: t['name'])
        for t in types:
            for key, sort in [('methods', 'signature'), ('fields', 'name'), ('properties', 'name')]: t[key].sort(key=lambda m: m[sort])
    if shape(a) != shape(b): raise ValueError('Original/source complete logical declaration contracts differ')
    return bindings


def validate_source(texts, native):
    for rid, (name, body) in BODIES.items():
        begin, a, b = member_body(texts[name], 0x06000000 | rid)
        if re.search(r'\[Address\(', texts[name][begin:a]): raise ValueError('Open-generic declaration acquired an invented concrete Address')
        lines = texts[name][a + 1:b - 1].strip().splitlines()
        expected = [f'// Reimplemented token=0x{0x06000000 | rid:08X}; native variants in {NATIVE}.', '// Evidence: ' + PROOF + '.']
        if [x.strip() for x in lines[:2]] != expected or normalized('\n'.join(lines[2:])) != normalized(body): raise ValueError('Native-backed source body/ownership differs')
    for name, text in texts.items():
        if re.search(r'\[(?:Il2CppDummyDll\.)?Address\b',text):raise ValueError('Open-generic source contains an invented concrete Address')
        fields = {f"0x{f['token']:08X}": f['name'] for t in native['declarations'] if NAMES[t['name']] == name for f in t['fields']}
        if source_fields(re.sub(r'(?m)^[ \t]*//[^\n]*(?:\n|$)', '', text)) != fields: raise ValueError('Original source field token association differs')
        for t in native['declarations']:
            if NAMES[t['name']] != name: continue
            for f in t['fields']:
                match = re.search(r'\[Token\(Token = "0x' + format(f['token'], 'X') + r'"\)\]\s*\[FieldOffset\(Offset = "(0x[0-9A-Fa-f]+)"\)\]', text)
                if not match or int(match[1], 16) != f['nativeOffset']: raise ValueError('Original open-generic field offset annotation differs')
        if 'UNRECOVERED IL2CPP BODY' in text: raise ValueError('Selected concrete body remains unknown')


def check_native(native):
    pe = StartupPE(Path(native['binary']['path'])); binary = pe.data
    metadata = Path(native['metadata']['path']).read_bytes(); checked = 0
    if hashlib.sha256(binary).hexdigest() != native['binary']['sha256'] or hashlib.sha256(metadata).hexdigest() != native['metadata']['sha256']: raise ValueError('Original PE/metadata changed')
    reg = json.loads((ROOT / 'evidence/registration-feasibility.json').read_text(encoding='utf-8-sig'))
    fields = reg['metadataRegistrationCandidates'][0]['fields']; sections = read_header(metadata)
    header=Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    kinds={int(v,16):n for n,v in re.findall(r'IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9a-fA-F]+)',header.read_text())}
    fresh=Contracts(pe,metadata,reg,kinds)
    def description(index):
        def enrich(c):
            if 'genericParameterIndex'in c:
                g=fresh.tables['genericParameters'][c['genericParameterIndex']];c['name']=g['name'];c['genericParameterNumber']=g['num']
            for key in ['element','definition','declaringType']:
                if key in c:enrich(c[key])
            for child in c.get('arguments',[]):enrich(child)
            return c
        return enrich(fresh.describe_type(index))
    typed_slot_bindings=[]
    widths, _ = determine_widths(sections, fields['types']['count']); layout = schemas(widths)

    def row(table, index):
        nonlocal checked
        section = sections[table]; decoder, names = make_struct(layout[table], widths)
        if not 0 <= index < section['count'] or section['size'] != section['count'] * decoder.size: raise ValueError('Original metadata index/stride differs')
        checked += 1
        return {name: -1 if kind.startswith('@') and value == (1 << (8 * widths[kind[1:]])) - 1 else value for (name, kind), value in zip(names, decoder.unpack_from(metadata, section['offset'] + index * decoder.size))}

    def raw(r, data=binary, offset='fileOffset', key='bytesHex', digest='sha256'):
        nonlocal checked
        value = bytes.fromhex(r[key]); position = r[offset]
        if data[position:position + len(value)] != value or (digest in r and hashlib.sha256(value).hexdigest() != r[digest]): raise ValueError('Retained original raw bytes/hash differ')
        if key == 'bytesHex' and 'va' in r and value and pe.offset(int(r['va'], 16), len(value)) != position: raise ValueError('Original native virtual/file association differs')
        checked += 1
        return value

    bodies = json.loads(Path(native['retainedNativeAnalysis']['path']).read_text())
    support = json.loads(Path(native['retainedSupportAnalysis']['path']).read_text())
    recheck([native[k] for k in ['retainedNativeAnalysis', 'retainedCallBindings', 'retainedSupportAnalysis', 'retainedExceptionAnalysis']])
    validate_fragments(bodies, {int(x['targetVA'], 16) for x in native['externalTailTransfers']})
    validate_fragments(support, {int(x, 16) for x in native['supportExternalTailTargets']})
    for r in bodies + support + native['runtimeBoundaries'] + [native['noNormalReturnHelper']]: raw(r)
    if native['exceptionContracts'] or native['parameterDefaults'] or native['selectedDataConstants'] or native['engineEnumLiterals'] or native['internalCallBindings']['keys']: raise ValueError('Unexpected selected EH/default/ICALL boundary')
    for t in native['declarations']:
        actual = row('typeDefinitions', t['typeDefinitionIndex'])
        if any(t[k] != v for k, v in actual.items()): raise ValueError('Selected original type row differs')
        table = t['fieldOffsetTableEvidence']; values = raw(table)
        raw(table, offset='registrationPointerFileOffset', key='registrationPointerBytesHex', digest='unused')
        if table['registrationPointerFileOffset'] != fields['fieldOffsets']['fileOffset'] + t['typeDefinitionIndex'] * 8: raise ValueError('Open-generic field-offset registration association differs')
        if values and pe.offset(struct.unpack('<Q', bytes.fromhex(table['registrationPointerBytesHex']))[0]) != table['fileOffset']: raise ValueError('Open-generic field-offset pointer differs')
        if [struct.unpack_from('<i', values, i * 4)[0] for i in range(t['field_count'])] != [f['nativeOffset'] for f in t['fields']]: raise ValueError('Original generic field offsets differ')
        for table_name, key, index in [('fields', 'fields', 'fieldIndex'), ('methods', 'methods', 'methodIndex'), ('properties', 'properties', 'propertyIndex')]:
            for item in t[key]:
                actual = row(table_name, item[index])
                if any(item[k] != v for k, v in actual.items()): raise ValueError('Original selected member row differs')
                if key == 'methods':
                    for i, p in enumerate(item['parameters']):
                        actual = row('parameters', item['parameterStart'] + i)
                        if any(p[k] != v for k, v in actual.items()): raise ValueError('Original parameter row differs')
        if row('genericContainers', t['genericContainerIndex']) != t['genericContainer']: raise ValueError('Original type generic container differs')
        for g in t['genericParameters']:
            actual = row('genericParameters', g['genericParameterIndex'])
            if any(g[k] != v for k, v in actual.items()): raise ValueError('Original type generic parameter row differs')
            width = widths['typeIndex']; start = sections['genericParameterConstraints']['offset'] + g['constraintsStart'] * width
            if [int.from_bytes(metadata[start + i * width:start + (i + 1) * width], 'little') for i in range(g['constraintsCount'])] != [c['index'] for c in g['constraints']]: raise ValueError('Original generic constraint indices differ')
        width = widths['typeIndex']; start = sections['interfaces']['offset'] + max(0, t['interfacesStart']) * width
        if [int.from_bytes(metadata[start + i * width:start + (i + 1) * width], 'little') for i in range(t['interfaces_count'])] != [c['index'] for c in t['interfaceTypeContracts']]: raise ValueError('Original interface indices differ')
    for b in bodies:
        for mapping in b['mappings']:
            if struct.unpack_from('<Q',binary,mapping['pointerFileOffset'])[0]!=int(mapping['nativeVA'],16):raise ValueError('Original method pointer registration differs')
            checked+=1
            definition=row('methods',mapping['methodDefinitionIndex'])
            if 'methodSpecBytesHex'not in mapping:
                module=next(m for m in reg['codeRegistrationCandidates'][0]['modules']if m['name']=='RenderStack.dll')
                expected=pe.offset(int(module['methodPointers'],16),module['methodPointerCount']*8)+((definition['token']&0xffffff)-1)*8
                if mapping['pointerFileOffset']!=expected:raise ValueError('Original module method identity/pointer slot differs')
                continue
            spec=raw(mapping,offset='methodSpecFileOffset',key='methodSpecBytesHex',digest='unused')
            record=raw(mapping,offset='genericMappingFileOffset',key='genericMappingBytesHex',digest='unused')
            mi,ci,mii=struct.unpack('<iii',spec);si,pi,inv,adj=struct.unpack('<iiii',record)
            gp=reg['codeRegistrationCandidates'][0]['fields']['genericMethodPointers']
            if mi!=mapping['methodDefinitionIndex']or si!=mapping['methodSpecIndex']or pi!=mapping['genericMethodPointerIndex']or(inv,adj)!=(mapping['invokerIndex'],mapping['adjustorIndex']):raise ValueError('Original generic spec/mapping method identity differs')
            if not 0<=si<fields['methodSpecs']['count']or mapping['methodSpecFileOffset']!=fields['methodSpecs']['fileOffset']+si*12 or mapping['genericMappingFileOffset']!=fields['genericMethodTable']['fileOffset']+mapping['genericMappingIndex']*16 or not 0<=mapping['genericMappingIndex']<fields['genericMethodTable']['count']or not 0<=pi<gp['count']or mapping['pointerFileOffset']!=gp['fileOffset']+pi*8:raise ValueError('Original generic registration row/index/address differs')
            for index,key,recorded in [(ci,'typeArguments','classInstIndex'),(mii,'methodArguments','methodInstIndex')]:
                args=mapping.get(key,[])
                if mapping[recorded]!=index:raise ValueError('Original generic instantiation index differs')
                if index<0:
                    if args:raise ValueError('Absent generic instantiation has arguments')
                    continue
                if not 0<=index<fields['genericInsts']['count']:raise ValueError('Generic argument instantiation outside original registration')
                position=fields['genericInsts']['fileOffset']+index*8;inst=struct.unpack_from('<Q',binary,position)[0]
                count,argv=struct.unpack_from('<I4xQ',binary,pe.offset(inst,16));checked+=2
                if count!=len(args):raise ValueError('Original generic instantiation arity differs')
                for i,arg in enumerate(args):
                    ptr=struct.unpack_from('<Q',binary,pe.offset(argv,count*8)+i*8)[0]
                    actual=struct.unpack_from('<Q',binary,fields['types']['fileOffset']+arg['index']*8)[0];checked+=2
                    if ptr!=actual or arg!=fresh.describe_type(arg['index']):raise ValueError('Original generic argument pointer/description differs')
    for r in native['nativeContainers']:
        if 'unwindBytesHex' in r: raw(r, offset='unwindFileOffset', key='unwindBytesHex', digest='unused')
    for r in native['metadataUsageSlots']: raw(r)
    module_offset = pe.offset(int(fresh.modules['RenderStack.dll']['va'], 16), 96)
    range_count, range_pointer, definition_count, definition_pointer = struct.unpack_from('<QQQQ', binary, module_offset + 64)
    range_offset = pe.offset(range_pointer, range_count * 12)
    definition_offset = pe.offset(definition_pointer, definition_count * 16)
    if {c['originalToken'] for c in native['genericContexts']} != {'0x0200039E', '0x020003A0', '0x020003A3', '0x020003A4'}: raise ValueError('Original RGCTX owner inventory differs')
    for context in native['genericContexts']:
        if context['moduleRangePointerFileOffset'] != module_offset + 72 or context['moduleDefinitionPointerFileOffset'] != module_offset + 88: raise ValueError('Original RGCTX module pointer owner differs')
        if not range_offset <= context['rangeFileOffset'] < range_offset + range_count * 12 or (context['rangeFileOffset'] - range_offset) % 12: raise ValueError('Original RGCTX range position differs')
        raw(context, offset='rangeFileOffset', key='rangeBytesHex', digest='unused')
        for prefix in ['moduleRangePointer', 'moduleDefinitionPointer']: raw(context, offset=prefix + 'FileOffset', key=prefix + 'BytesHex', digest='unused')
        token, start, count = struct.unpack('<Iii', bytes.fromhex(context['rangeBytesHex']))
        if token != int(context['originalToken'], 16) or count != len(context['entries']) or not 0 <= start <= start + count <= definition_count: raise ValueError('Original RGCTX owner/arity differs')
        for slot, e in enumerate(context['entries']):
            if e['definitionFileOffset'] != definition_offset + (start + slot) * 16: raise ValueError('Original RGCTX definition slot association differs')
            raw(e, offset='definitionFileOffset', key='definitionBytesHex', digest='unused'); raw(e, offset='dataFileOffset', key='dataBytesHex', digest='unused')
            kind, pointer = struct.unpack('<I4xQ', bytes.fromhex(e['definitionBytesHex']))
            if e['slot'] != slot or (kind, e['index']) != (e['kind'], struct.unpack_from('<i', binary, e['dataFileOffset'])[0]) or pe.offset(pointer) != e['dataFileOffset']: raise ValueError('Original RGCTX definition/data pointer/index differs')
            if kind in(1,2,4,5):
                if e['type']!=description(e['index']):raise ValueError('Original RGCTX raw type description differs')
                type_pointer=struct.unpack_from('<Q',binary,fields['types']['fileOffset']+e['index']*8)[0];off=pe.offset(type_pointer,16);value=binary[off:off+16];checked+=2
                typed_slot_bindings.append({'originalContextToken':context['originalToken'],'slot':slot,'typeIndex':e['index'],'description':e['type'],'typePointerRegistrationOffset':fields['types']['fileOffset']+e['index']*8,'typePointerBytesHex':binary[fields['types']['fileOffset']+e['index']*8:fields['types']['fileOffset']+(e['index']+1)*8].hex(),'typeRecord':{'fileOffset':off,'bytesHex':value.hex(),'sha256':hashlib.sha256(value).hexdigest()}})
            if kind == 3:
                mi, ci, mii = struct.unpack_from('<iii', binary, fields['methodSpecs']['fileOffset'] + e['index'] * 12)
                if mi != e['method']['methodIndex']: raise ValueError('Original RGCTX method target differs')
            if kind == 5:
                encoded = struct.unpack_from('<I', binary, e['dataFileOffset'] + 4)[0]
                if encoded != e['encodedMethodIndex'] or encoded >> 29 != 3 or ((encoded & 0x1fffffff) >> 1) != 107798 or e['method']['methodIndex'] != 107798: raise ValueError('Original constrained Enum.CompareTo target differs')
    for api in native['externalApiContracts']:
        actual = row('methods', api['methodIndex'])
        if any(api[k] != v for k, v in actual.items()): raise ValueError('Original external public API row differs')
        raw(api['nativeEntry'], offset='pointerFileOffset', key='pointerBytesHex', digest='unused')
        if struct.unpack('<Q', bytes.fromhex(api['nativeEntry']['pointerBytesHex']))[0] != int(api['nativeEntry']['va'], 16): raise ValueError('Original public API pointer differs')
    semantic=semantic_bindings(native,bodies,support);semantic['rawTypeSlotDescriptions']=typed_slot_bindings
    return bodies,checked,semantic


def semantic_bindings(native, bodies, support):
    methods = {m['token']: m for t in native['declarations'] for m in t['methods']}
    contexts = {c['originalToken']: c for c in native['genericContexts']}

    def code(entry, regions=bodies): return [i for b in regions if b['ownerEntryVA'] == entry for i in b['instructions']]

    def require(entry, expected, regions=bodies):
        texts = [i['text'] for i in code(entry, regions)]
        if any(x not in texts for x in expected): raise ValueError('Original semantic native witness changed: ' + entry)

    if methods[0x06001863]['slot'] != 5 or methods[0x0600186B]['slot'] != 6: raise ValueError('Original virtual CreateInternal slots differ')
    require('0x180D30740', ['mov rax,[rdx+188h]', 'mov rdx,[rdx+190h]', 'jmp rax'])
    require('0x1821C7EC0', ['mov rax,[r8+198h]', 'mov r8,[r8+1A0h]', 'jmp rax'])
    enum_api = next(a for a in native['externalApiContracts'] if a['methodIndex'] == 107053)
    if 0xB88 - enum_api['slot'] * 16 != 0x138: raise ValueError('Original Type.GetEnumValues virtual slot differs')
    require('0x1847F8F40', ['mov rax,[rdx+0B88h]', 'mov rdx,[rdx+0B90h]', 'jmp rax'], support)
    for entry in ['0x1837BAC00', '0x1837BB110']:
        if 'mov rax,[rdx+0B88h]' not in [i['text'] for i in code(entry)] or not any(i.get('nearTarget') == 0x1847E6760 for i in code(entry)): raise ValueError('Original Enum.GetValues/Array.GetValue witness absent')
    require('0x1847D9000', ['call 00000001805D6E80h', 'lea rcx,[rax+20h]', 'jmp near ptr 00000001806497D0h'], support)
    require('0x1830ACA10', ['call 00000001805D6E80h', 'lea rcx,[rax+20h]', 'jmp near ptr 00000001806497D0h'])
    constrained = contexts['0x020003A4']['entries'][3]
    if constrained['kind'] != 5 or constrained['type']['genericParameterIndex'] != 2484 or constrained['method']['methodIndex'] != 107798: raise ValueError('Original generic Matches constrained comparison differs')
    for token, slot, index in [('0x0200039E', 1, 124068), ('0x020003A0', 3, 124076), ('0x020003A3', 2, 124103), ('0x020003A3', 6, 124109), ('0x020003A3', 7, 124107), ('0x020003A3', 10, 124108)]:
        if contexts[token]['entries'][slot]['method']['methodIndex'] != index: raise ValueError('Original RGCTX factory/container target differs')
    if [i['text'] for i in code('0x1806C2000')] != ['ret 0']: raise ValueError('Original empty constructor/deserializer differs')
    require('0x1806C2010', ['mov [rcx+10h],edx', 'ret'])
    require('0x180765DD0', ['mov rax,[rcx+18h]', 'ret'])
    return {'status': 'passed', 'virtualTableOffset': 0x138, 'featureFactorySlot': 5, 'effectFactorySlot': 6, 'enumValuesVirtualSlot': 165,
        'genericContexts': native['genericContexts'], 'scope': 'Exact registered slots, shared/specialized entries and public Type/Enum wrappers anchor source semantics. AOT allocation/boxing/field-copy/reflection helpers remain runtime boundaries; raw extents are retained without claiming their full internals. Open-generic offset zero annotations are registration placeholders, not physical layout.'}


def guard_apis(report, native):
    if report['status'] != 'passed' or report['requiredApisDerivedFromActualGameIL'] is not True or report['actualSourceOwnerMethodCount'] != 16 or sorted(report['actualSourceOwners']) != sorted(owner(t) for t in native['declarations']) or len(report['apis']) != 8: raise ValueError('Actual-source external API inspection incomplete')
    bindings = []
    for r in report['apis']:
        found = [a for a in native['externalApiContracts'] if a['image'] == r['image'] and a['token'] == int(r['originalToken'], 16)]
        if len(found) != 1: raise ValueError('Original API image/token absent or ambiguous')
        a = found[0]; sig = type_name(a['returnTypeContract']) + ' ' + a['owner'] + '::' + a['name'] + '(' + ','.join(type_name(p['typeContract']) for p in a['parameters']) + ')'
        parameters = [{'name': p['name'], 'type': type_name(p['typeContract']), 'flags': int(p['typeContract']['attrs'], 16)} for p in a['parameters']]
        if r['owner'] != a['owner'] or r['originalSignature'] != sig or r['requiredSignature'] != sig or r['returnType'] != type_name(a['returnTypeContract']) or r['hasThis'] != (not bool(a['flags'] & 0x10)) or r['flags'] != a['flags'] or r['implementationFlags'] != a['iflags'] or r['parameters'] != parameters or r['genericParameters'] or r['declaringTypeGenericParameters'] or not r['requiredSourceCalls']: raise ValueError('Original external API full signature/flags differs')
        bindings.append({'image': r['image'], 'originalToken': r['originalToken'], 'methodIndex': a['methodIndex'], 'signature': sig, 'actualSourceCalls': r['requiredSourceCalls']})
    return {'status': 'passed', 'requiredApis': len(bindings), 'bindings': bindings, 'scope': 'Every external method reference in the four actual selected types binds to an independent original Cecil API and native metadata row. Two protected actual base constructors are explicitly allowed; BCL/Unity/runtime implementations remain boundaries.'}

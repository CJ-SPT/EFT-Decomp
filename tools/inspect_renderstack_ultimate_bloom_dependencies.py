"""Offline Bloom scalar/helper/generic-factory evidence; no original code executes."""
import copy
import hashlib
import json
from pathlib import Path
import re
import struct

from inspect_buffers_recovery import identity
from inspect_pool_tools_behavior import method_parameters
from inspect_runtime_startup import StartupPE, decode
from inspect_type_contracts import Contracts
from inspect_renderstack_tone_mapping_math import metadata_record

ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
HEADER = Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
FLOAT_POW = 0x1806B7A70
FLOAT_EXP = 0x1806B51F0
METHOD_INDEX = 118173
METHOD_TOKEN = 0x0600015C
SPECS = {264181: (240, 234339, 235089, 0x182D1E5B0, 'Boolean'), 264182: (302, 234340, 235090, 0x182D1E630, 'Color'), 264183: (346, 234341, 235091, 0x182D1E6B0, 'Single'), 264184: (12465, 234342, 235092, 0x182D1E730, '__Il2CppFullySharedGenericType')}
HELPERS = {FLOAT_POW: 'Original compiler float pow helper', FLOAT_EXP: 'Original compiler float exp helper', 0x1806B4DF0: 'Double exp used by original registered Mathf.Exp', 0x180544F20: 'Compiler Single CreateScaleValues wrapper', 0x180544FA0: 'Compiler constant-true Boolean CreateScaleValues wrapper', 0x180660E50: 'IL2CPP array allocation boundary', 0x1805F1640: 'IL2CPP runtime generic-context initialization boundary', 0x18068BD60: 'Runtime dynamic-stack probe boundary', 0x1806BB4B0: 'Runtime generic value-copy boundary'}
TABLES = {0x185ACA0D0: (257, 'Pow rounded-log reciprocal table'), 0x186A25290: (257, 'Pow rounded-log correction table'), 0x186A263A0: (64, 'Float Pow/Exp exp2 table'), 0x186A265A0: (64, 'Double Exp correction table'), 0x186A267A0: (64, 'Double Exp correction table')}
POW_SITES = {0x184A0274F: 0x0600014F, 0x184A0276D: 0x0600014F, 0x184A032BB: 0x06000150, 0x184A032DA: 0x06000150, 0x184A03834: 0x06000151, 0x184A0385B: 0x06000151}


def consume(record):
    raw = Path(record['path']).read_bytes()
    if hashlib.sha256(raw).hexdigest() != record['sha256']:
        raise ValueError('Bloom dependency consumed artifact changed')
    return json.loads(raw.decode('utf-8-sig'))


def raw_range(pe, va, size):
    offset = pe.offset(va, size)
    raw = pe.data[offset:offset + size]
    return {'va': f'0x{va:X}', 'fileOffset': offset, 'bytesHex': raw.hex(), 'sha256': hashlib.sha256(raw).hexdigest()}


def type_binding(pe, c, index):
    native = c.types[index]
    return {'typeIndex': index, 'contract': c.describe_type(index), 'registrationPointer': raw_range(pe, c.reg_fields['types']['pointer'] + index * 8, 8), 'nativeType': raw_range(pe, int(native['va'], 16), 16)}


def instance_binding(pe, c, index):
    field = c.reg_fields['genericInsts']
    pointer = pe.q(field['offset'] + index * 8)
    instance = c.instances[pointer]
    return {'registrationIndex': index, 'registrationPointer': raw_range(pe, field['pointer'] + index * 8, 8), 'instance': raw_range(pe, pointer, 16), 'arguments': raw_range(pe, int(instance['typeArgvVA'], 16), instance['typeArgc'] * 8), 'types': [type_binding(pe, c, t) for t in instance['typeIndices']]}


def layout_binding(pe, c, ti):
    t = c.tables['typeDefinitions'][ti]
    sizes_pointer = pe.q(c.reg_fields['typeDefinitionsSizes']['offset'] + ti * 8)
    offsets_pointer = pe.q(c.reg_fields['fieldOffsets']['offset'] + ti * 8)
    values = list(struct.unpack_from('<IiII', pe.data, pe.offset(sizes_pointer, 16)))
    offsets = list(struct.unpack_from('<' + 'i' * t['field_count'], pe.data, pe.offset(offsets_pointer, t['field_count'] * 4))) if t['field_count'] else []
    return {'typeDefinitionIndex': ti, 'typeRecord': metadata_record(c, 'typeDefinitions', ti), 'name': t['namespace'] + '.' + t['name'], 'sizeRegistrationPointer': raw_range(pe, c.reg_fields['typeDefinitionsSizes']['pointer'] + ti * 8, 8), 'sizes': raw_range(pe, sizes_pointer, 16), 'sizeValues': values, 'fieldOffsetRegistrationPointer': raw_range(pe, c.reg_fields['fieldOffsets']['pointer'] + ti * 8, 8), 'fieldOffsets': raw_range(pe, offsets_pointer, t['field_count'] * 4) if t['field_count'] else None, 'fields': [{'metadata': metadata_record(c, 'fields', t['fieldStart'] + local), 'name': c.tables['fields'][t['fieldStart'] + local]['name'], 'offset': offsets[local], 'type': type_binding(pe, c, c.tables['fields'][t['fieldStart'] + local]['typeIndex'])} for local in range(t['field_count'])]}


def factory_bindings(pe, c):
    specs = c.reg_fields['methodSpecs']
    mappings = c.reg_fields['genericMethodTable']
    reg = consume(identity(ROOT / 'evidence/registration-feasibility.json'))
    pointers = reg['codeRegistrationCandidates'][0]['fields']['genericMethodPointers']
    result = []
    for spec_index, (inst_index, pointer_index, mapping_index, entry, name) in SPECS.items():
        spec = struct.unpack_from('<iii', pe.data, specs['offset'] + spec_index * 12)
        mapping = struct.unpack_from('<iiii', pe.data, mappings['offset'] + mapping_index * 16)
        if spec != (METHOD_INDEX, -1, inst_index) or mapping[:2] != (spec_index, pointer_index) or pe.q(pointers['fileOffset'] + pointer_index * 8) != entry:
            raise ValueError('Exact four generic CreateScaleValues registration routes differ')
        result.append({'methodSpecIndex': spec_index, 'methodDefinitionIndex': METHOD_INDEX, 'methodInstIndex': inst_index, 'genericMappingIndex': mapping_index, 'genericMethodPointerIndex': pointer_index, 'nativeVA': f'0x{entry:X}', 'argumentName': name, 'methodSpec': raw_range(pe, specs['pointer'] + spec_index * 12, 12), 'mapping': raw_range(pe, mappings['pointer'] + mapping_index * 16, 16), 'pointer': raw_range(pe, int(pointers['va'], 16) + pointer_index * 8, 8) if 'va' in pointers else {'fileOffset': pointers['fileOffset'] + pointer_index * 8, 'bytesHex': pe.data[pointers['fileOffset'] + pointer_index * 8:pointers['fileOffset'] + (pointer_index + 1) * 8].hex()}, 'instance': instance_binding(pe, c, inst_index)})
    method = c.tables['methods'][METHOD_INDEX]
    generic_index = method['genericContainerIndex']
    generic = c.tables['genericContainers'][generic_index]
    parameter_index = generic['genericParameterStart']
    parameter = c.tables['genericParameters'][parameter_index]
    declaration = {'methodIndex': METHOD_INDEX, 'method': metadata_record(c, 'methods', METHOD_INDEX), 'owner': metadata_record(c, 'typeDefinitions', method['declaringType']), 'parameter': metadata_record(c, 'parameters', method['parameterStart']), 'genericContainer': metadata_record(c, 'genericContainers', generic_index), 'genericParameter': metadata_record(c, 'genericParameters', parameter_index), 'methodFields': method, 'genericContainerFields': generic, 'genericParameterFields': parameter, 'returnType': type_binding(pe, c, method['returnType']), 'parameterType': type_binding(pe, c, c.tables['parameters'][method['parameterStart']]['typeIndex'])}
    usages = []
    for slot, spec_index, argument in [(0x187310E60, 264183, 'Single'), (0x187310E80, 264181, 'Boolean')]:
        encoded = pe.q(pe.offset(slot, 8))
        if ((encoded >> 29) & 7, (encoded & 0x1fffffff) >> 1, encoded & 1) != (6, spec_index, 1):
            raise ValueError('Exact typed factory wrapper MethodSpec slot differs')
        usages.append({'slot': raw_range(pe, slot, 8), 'encoded': f'0x{encoded:X}', 'methodSpecIndex': spec_index, 'argumentName': argument})
    layouts = [layout_binding(pe, c, ti) for ti in [17388, 17500, 23560, 33105]]
    return {'declaration': declaration, 'registrations': result, 'usageSlots': usages, 'layouts': layouts}


def collect_dependencies(pe, contracts, out, iced, native_or_declarations):
    out = Path(out); out.mkdir(parents=True, exist_ok=True)
    original_inputs = [Path(__file__), Path(iced), HEADER, HEADER.parent / 'il2cpp-class-internals.h', HEADER.parent / 'il2cpp-metadata.h', HEADER.parent / 'vm/GlobalMetadata.cpp', ROOT / 'evidence/registration-feasibility.json', GAME / 'GameAssembly.dll', GAME / 'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat']
    original_inputs += [ROOT/'tools'/name for name in ['inspect_buffers_recovery.py','inspect_pool_tools_behavior.py','inspect_runtime_startup.py','inspect_type_contracts.py','inspect_metadata107.py','inspect_registration.py','inspect_renderstack_tone_mapping_math.py']]
    original_inputs += [HEADER.parent/'vm-utils/BlobReader.cpp',HEADER.parent/'utils/MemoryRead.cpp']
    before = [identity(p) for p in original_inputs]
    apis = []
    for ti, t in enumerate(contracts.tables['typeDefinitions']):
        owner = t['namespace'] + '.' + t['name']
        if owner not in {'UnityEngine.Mathf', 'System.Math'}: continue
        for mi in range(t['methodStart'], t['methodStart'] + t['method_count']):
            m = contracts.tables['methods'][mi]
            if m['name'] not in {'Pow', 'Exp'}: continue
            image = contracts.meta['images'][t['imageIndex']]['name']; module = contracts.modules[image]
            position = pe.offset(int(module['methodPointers'], 16)) + ((m['token'] & 0xffffff) - 1) * 8; entry = pe.q(position)
            apis.append({'image': image, 'owner': owner, 'methodIndex': mi, **m, 'originalToken': f"0x{m['token']:08X}", 'declaringTypeRecord': metadata_record(contracts, 'typeDefinitions', ti), 'metadataMethodRecord': metadata_record(contracts, 'methods', mi), 'returnTypeContract': contracts.describe_type(m['returnType']), 'parameters': [{**p, 'typeContract': contracts.describe_type(p['typeIndex'])} for p in method_parameters(contracts.tables['parameters'], m)], 'nativeVA': f'0x{entry:X}', 'pointerFileOffset': position, 'pointerBytesHex': pe.data[position:position + 8].hex()})
    entries = sorted(set(HELPERS) | {int(a['nativeVA'], 16) for a in apis})
    ranges = []
    for entry in entries:
        region = pe.function(entry)
        if region and region[0] != entry: raise ValueError('Original Bloom helper lacks exact pdata entry')
        if not region:
            position = pe.offset(entry, 4096); size = pe.data[position:position + 4096].find(b'\xcc\xcc')
            if size < 0: raise ValueError('Original Bloom leaf helper lacks bounded padding')
            region = (entry, entry + size, 0)
        ranges.append(region)
    jobs, _, reader = decode(pe, ranges, out / 'numeric-generic-helpers', Path(iced))
    bodies = []; operands = []; seen = set()
    for (begin, end, unwind), job in zip(ranges, jobs):
        row = {**raw_range(pe, begin, end - begin), 'endExclusive': f'0x{end:X}', 'instructions': job['instructions'], 'role': HELPERS.get(begin, 'Original registered scalar API wrapper'), 'scope': 'Complete initial containing pdata/leaf bytes only, including internal jump-table data if present. External CRT/runtime branches and dispatch internals are not claimed closed.'}
        if unwind:
            position = pe.offset(unwind, 4); flags, _, count, _ = pe.data[position:position + 4]; size = 4 + ((count + 1) // 2) * 4 + (12 if flags >> 3 & 4 else 4 if flags >> 3 & 3 else 0)
            row['unwind'] = raw_range(pe, unwind, size)
        bodies.append(row)
        for i in job['instructions']:
            address = i.get('memoryAddress')
            if not address or address in seen: continue
            try: context = raw_range(pe, address, 16)
            except ValueError: continue
            seen.add(address); operands.append({**context, 'ownerVA': f'0x{begin:X}', 'referenceVA': f"0x{i['address']:X}", 'instruction': i['text']})
    tables = [{**raw_range(pe, va, count * 8), 'elementSize': 8, 'elementCount': count, 'label': label} for va, (count, label) in TABLES.items()]
    factories = factory_bindings(pe, contracts)
    for row in before:
        if identity(Path(row['path']))['sha256'] != row['sha256']: raise ValueError('Bloom dependency permanent input changed during collection')
    return {'schemaVersion': 1, 'status': 'static-boundaries-retained', 'originalApis': apis, 'helperBodies': bodies, 'dataOperands': operands, 'lookupTables': tables, 'factories': factories, 'inputs': before, 'decoderInputs': [identity(reader)], 'scope': 'Original compiler float Pow/Exp routes remain distinct from widened registered SDK/BCL APIs. Four generic factory registrations, typed constant wrappers, exact metadata generic contract and native layout bytes retained. No helper promotion, original execution, full runtime/CRT CFG, allocation/FP-mode or host/native bitwise equivalence claim.'}


def check_dependencies(native):
    boundary = native['dependencyBoundaries']
    def recheck_inputs():
        for row in boundary['inputs']+boundary['decoderInputs']:
            if identity(Path(row['path']))['sha256']!=row['sha256']:raise ValueError('Consumed Bloom dependency input changed')
    recheck_inputs()
    pe = StartupPE(Path(native['binary']['path'])); metadata = Path(native['metadata']['path']).read_bytes()
    if hashlib.sha256(pe.data).hexdigest() != native['binary']['sha256'] or hashlib.sha256(metadata).hexdigest() != native['metadata']['sha256']: raise ValueError('Original Bloom dependency input identity differs')
    registration = consume(native['registration'])
    if registration['binary']['sha256'] != native['binary']['sha256'] or registration['metadata']['sha256'] != native['metadata']['sha256']: raise ValueError('Bloom dependency registration mismatch')
    kinds = {int(v, 16): n for n, v in re.findall(r'IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9A-Fa-f]+)', HEADER.read_text())}
    c = Contracts(pe, metadata, registration, kinds); checked = 0
    def raw(row, data=pe.data, offset='fileOffset'):
        nonlocal checked
        value = bytes.fromhex(row['bytesHex']); position = row[offset]
        if position < 0 or data[position:position + len(value)] != value or 'sha256' in row and hashlib.sha256(value).hexdigest() != row['sha256']: raise ValueError('Bloom dependency raw bytes/hash differ')
        if offset == 'fileOffset' and 'va' in row and value and pe.offset(int(row['va'], 16), len(value)) != position: raise ValueError('Bloom dependency VA/file mapping differs')
        if 'endExclusive' in row and int(row['endExclusive'], 16) - int(row['va'], 16) != len(value): raise ValueError('Bloom helper extent differs')
        checked += 1
    def nested_raw(value):
        if isinstance(value, dict):
            if 'bytesHex' in value and ('fileOffset' in value or 'metadataFileOffset' in value): raw(value, metadata if 'metadataFileOffset' in value else pe.data, 'metadataFileOffset' if 'metadataFileOffset' in value else 'fileOffset')
            for v in value.values(): nested_raw(v)
        elif isinstance(value, list):
            for v in value: nested_raw(v)
    nested_raw(boundary)
    expected_factories = factory_bindings(pe, c)
    if boundary['factories'] != expected_factories: raise ValueError('Bloom generic factory metadata/spec/mapping/pointer/type/layout association differs')
    declaration = boundary['factories']['declaration']; m = declaration['methodFields']; g = declaration['genericContainerFields']; p = declaration['genericParameterFields']
    if (m['name'], m['token'], m['flags'], m['iflags'], m['declaringType'], m['parameterCount'], g['ownerIndex'], g['type_argc'], g['is_method'], p['ownerIndex'], p['name'], p['num'], p['flags'], p['constraintsCount']) != ('CreateScaleValues', METHOD_TOKEN, 145, 0, 19078, 1, METHOD_INDEX, 1, 1, 1856, 'T', 0, 0, 0): raise ValueError('Exact unconstrained generic factory contract differs')
    if declaration['returnType']['contract']['kind'] != 'SZARRAY' or declaration['returnType']['contract']['element']['genericParameterIndex'] != 2443 or declaration['parameterType']['contract']['genericParameterIndex'] != 2443: raise ValueError('Original factory return T[] / value T association differs')
    for layout, name, size, offsets in zip(boundary['factories']['layouts'], ['System.Boolean','System.Single','UnityEngine.Color','Unity.IL2CPP.Metadata.__Il2CppFullySharedGenericType'], [1,4,16,None], [[16],[16],[16,20,24,28],None]):
        if layout['name'] != name: raise ValueError('Factory generic argument layout owner differs')
        if size is not None and (layout['sizeValues'][0] != 16 + size or [f['offset'] for f in layout['fields'] if not int(f['type']['contract']['attrs'],16)&0x10] != offsets): raise ValueError('Factory original boxed layout/field order differs')
    entries = {int(b['va'],16): b for b in boundary['helperBodies']}
    apis = boundary['originalApis']; expected_apis = {('UnityEngine.Mathf','Pow',152008,0x1854F30D0),('UnityEngine.Mathf','Exp',152009,0x1854F3150),('System.Math','Pow',106303,0x1847B7E60),('System.Math','Exp',106299,0x1847B7E20)}
    if len(apis) != 4 or {(a['owner'],a['name'],a['methodIndex'],int(a['nativeVA'],16)) for a in apis} != expected_apis or set(entries) != set(HELPERS) | {int(a['nativeVA'],16) for a in apis}: raise ValueError('Exact Bloom numeric original API/helper inventory differs')
    for api in apis:
        m = c.tables['methods'][api['methodIndex']]; t = c.tables['typeDefinitions'][m['declaringType']]; image = c.meta['images'][t['imageIndex']]['name']; module = c.modules[image]
        pointer = pe.offset(int(module['methodPointers'],16)) + ((m['token'] & 0xffffff)-1)*8
        params = [{**p,'typeContract':c.describe_type(p['typeIndex'])} for p in method_parameters(c.tables['parameters'],m)]
        if any(api[k] != m[k] for k in m) or api['image'] != image or api['owner'] != t['namespace']+'.'+t['name'] or api['originalToken'] != f"0x{m['token']:08X}" or api['returnTypeContract'] != c.describe_type(m['returnType']) or api['parameters'] != params or pointer != api['pointerFileOffset'] or pe.q(pointer) != int(api['nativeVA'],16): raise ValueError('Bloom numeric API native metadata/module-slot association differs')
        for key, table, index in [('declaringTypeRecord','typeDefinitions',m['declaringType']),('metadataMethodRecord','methods',api['methodIndex'])]:
            if api[key] != metadata_record(c,table,index): raise ValueError('Bloom numeric API metadata row association differs')
        if pe.data[pointer:pointer+8].hex() != api['pointerBytesHex']: raise ValueError('Numeric API pointer bytes differ')
        checked += 1
    for body in boundary['helperBodies']:
        region = pe.function(int(body['va'],16))
        if region and (int(body['va'],16),int(body['endExclusive'],16)) != region[:2]: raise ValueError('Bloom initial pdata helper region differs')
        if region and region[2] and body.get('unwind',{}).get('va') != f'0x{region[2]:X}': raise ValueError('Bloom helper unwind association differs')
    for operand in boundary['dataOperands']:
        code = entries[int(operand['ownerVA'],16)]['instructions']
        if len([i for i in code if i['address'] == int(operand['referenceVA'],16) and i.get('memoryAddress') == int(operand['va'],16) and i['text'] == operand['instruction']]) != 1: raise ValueError('Bloom numeric helper operand instruction association differs')
    if len(boundary['lookupTables']) != len(TABLES) or {int(t['va'],16):(t['elementCount'],t['elementSize']) for t in boundary['lookupTables']} != {va:(count,8) for va,(count,_) in TABLES.items()}: raise ValueError('Bloom Pow/Exp bounded table inventory differs')
    operands = {int(r['va'],16):r for r in boundary['dataOperands']}
    mask = struct.unpack('<Q',bytes.fromhex(operands[0x186A25280]['bytesHex'])[:8])[0]
    if mask != 0xFFFFFFFFFFFFF or (mask >> 44)+1 != 256: raise ValueError('Pow rounded-log 257-entry table bound differs')
    pow_code = [i['text'] for i in entries[FLOAT_POW]['instructions']]
    if pow_code.count('lea rcx,[185ACA0D0h]') != 2 or pow_code.count('lea rcx,[186A25290h]') != 2 or pow_code.count('mov rax,3Fh') != 2 or pow_code.count('and eax,ecx') != 2 or not any('cvtsd2ss' in i for i in pow_code): raise ValueError('Pow float return and exact64/257 table-index routes differ')
    sdk_pow = entries[0x1854F30D0]['instructions']; sdk_exp = entries[0x1854F3150]['instructions']
    if sum(i['mnemonic']=='Cvtss2sd' for i in sdk_pow) != 2 or not any(i['mnemonic']=='Cvtsd2ss' for i in sdk_pow) or not any(i.get('nearTarget')==0x1847B7E60 for i in sdk_pow) or not any(i.get('nearTarget')==0x1806B4DF0 for i in sdk_exp): raise ValueError('Original widened registered Pow/Exp API route differs')
    caller_bodies = consume(native['retainedNativeAnalysis']); caller_methods = {m['token']:m['methodIndex'] for t in native['declarations'] for m in t['methods']}; routes=[]
    all_code = {i['address']:i for b in caller_bodies for i in b['instructions']}
    for address, token in POW_SITES.items():
        owned = sorted({i['address']:i for b in caller_bodies if any(m['methodDefinitionIndex']==caller_methods[token] for m in b['mappings']) for i in b['instructions']}.values(),key=lambda i:i['address'])
        pos = next(j for j,i in enumerate(owned) if i['address']==address)
        call=owned[pos]
        if call.get('nearTarget')!=FLOAT_POW or not any(i['text']=='cvttss2si ecx,xmm0' for i in owned[pos+1:pos+7]) or not any(i['text']=='idiv ecx' for i in owned[pos+1:pos+15]): raise ValueError('Bloom float Pow -> CVTTSS2SI -> signed division route differs')
        load=next(i for i in reversed(owned[:pos]) if i.get('op0Register')=='XMM0')
        if load['mnemonic']=='Movaps' and load.get('op1Register','').startswith('XMM'):load=next(i for i in reversed(owned[:pos])if i.get('op0Register')==load['op1Register'])
        if load['mnemonic']!='Movss' or pe.data[pe.offset(load['memoryAddress'],4):pe.offset(load['memoryAddress'],4)+4]!=struct.pack('<f',2.0): raise ValueError('Bloom scale Pow input differs from exact2f')
        routes.append({'originalToken':f'0x{token:08X}','callSiteVA':f'0x{address:X}','helperEntryVA':f'0x{FLOAT_POW:X}','truncation':'CVTTSS2SI invalid/out-of-range INT_MIN; source explicit bounded conversion; no NET9 saturating cast assumption'})
    exp_site=all_code.get(0x184A03961)
    if not exp_site or exp_site.get('nearTarget')!=FLOAT_EXP: raise ValueError('Bloom CachedDown inline fixed-exp call differs')
    owner_code=sorted({i['address']:i for b in caller_bodies if any(m['methodDefinitionIndex']==caller_methods[0x06000151] for m in b['mappings']) for i in b['instructions']}.values(),key=lambda i:i['address']);pos=next(j for j,i in enumerate(owner_code)if i['address']==0x184A03961);load=next(i for i in reversed(owner_code[:pos])if i.get('op0Register')=='XMM0')
    if load['mnemonic']=='Movaps' and load.get('op1Register','').startswith('XMM'):load=next(i for i in reversed(owner_code[:pos])if i.get('op0Register')==load['op1Register'])
    if load['mnemonic']!='Movss' or pe.data[pe.offset(load['memoryAddress'],4):pe.offset(load['memoryAddress'],4)+4]!=struct.pack('<f',-2.0): raise ValueError('CachedDown inline Curve.GetExposure exp input differs')
    support=consume(native['retainedSupportAnalysis']);support_code={b['ownerEntryVA']:[i for row in support if row['ownerEntryVA']==b['ownerEntryVA']for i in row['instructions']] for b in support}
    for va,slot,store in [(0x180544F20,0x187310E60,'movss dword ptr [rcx],xmm6'),(0x180544FA0,0x187310E80,'mov byte ptr [rcx],1')]:
        code=support_code.get(f'0x{va:X}',[])
        if not any(i.get('memoryAddress')==slot for i in code) or not any(i['text']=='mov edx,8' for i in code) or not any(i.get('nearTarget')==0x180660E50 for i in code) or not any(i['text']==store for i in code): raise ValueError('Typed Single/booltrue wrapper slot/allocate8/value-store witness differs')
    for spec,(inst,pointer,mapping,entry,name) in SPECS.items():
        selected=[b for b in caller_bodies if b['ownerEntryVA']==f'0x{entry:X}'];mapped=[m for b in selected for m in b['mappings'] if m['methodDefinitionIndex']==METHOD_INDEX]
        if len(mapped)!=1 or (mapped[0]['methodSpecIndex'],mapped[0]['methodInstIndex'],mapped[0]['genericMethodPointerIndex'],mapped[0]['genericMappingIndex'])!=(spec,inst,pointer,mapping): raise ValueError('Selected factory native body -> original generic mapping association differs')
        code=[i for b in selected for i in b['instructions']]
        if not any(i['text']=='mov edx,8' for i in code) or not any(i.get('nearTarget')==0x180660E50 for i in code): raise ValueError('Registered generic factory does not allocate original8-element array')
        texts=[i['text']for i in code]
        value_witnesses={'Boolean':['mov [rcx],bl','inc rcx'],'Color':['movups xmm0,[rdi]','movups [rcx],xmm0','add rcx,10h'],'Single':['movss dword ptr [rcx],xmm6','add rcx,4']}
        if name in value_witnesses and any(w not in texts for w in value_witnesses[name]):raise ValueError('Typed registered factory does not preserve incoming value/element stride')
        if name=='__Il2CppFullySharedGenericType'and(sum(i.get('nearTarget')==0x1806BB4B0 for i in code)!=2 or 'mov esi,[r8+0FCh]'not in texts or 'mov ecx,[rax+104h]'not in texts):raise ValueError('Fully shared generic value-size/copy/element-size route differs')

    profile_index=caller_methods[0x0600015D]
    ctor_code={i['address']:i for b in caller_bodies if any(m['methodDefinitionIndex']==profile_index for m in b['mappings'])for i in b['instructions']}
    typed_sites={0x184A05A2A:0x180544F20,0x184A05B3B:0x180544FA0,0x184A05C41:0x180544F20,0x184A05D4B:0x180544FA0}
    if {i['address']:i['nearTarget']for i in ctor_code.values()if i.get('nearTarget')in{0x180544F20,0x180544FA0}}!=typed_sites:raise ValueError('Actual original profile ctor typed-factory caller sites differ')
    recheck_inputs()
    return {'status':'passed','checkedRawRanges':checked,'originalNumericApis':4,'originalHelperInitialRegions':len(entries),'lookupTables':len(TABLES),'factoryGenericRegistrations':4,'typedFactoryWrappers':2,'typedFactoryCallerSites':{f'0x{k:X}':f'0x{v:X}'for k,v in typed_sites.items()},'callerRoutes':routes+[{'originalToken':'0x06000151','callSiteVA':'0x184A03961','helperEntryVA':f'0x{FLOAT_EXP:X}','input':-2.0}],'scope':'Reparsed original metadata binds generic declaration/spec/mapping/instantiation/type/layout and typed wrapper usage slots. Exact initial scalar/helper/operand/table bytes are retained. Source SDK math operations and INT_MIN conversion intent are bound; no full CRT/runtime/FP-mode, exact floating result, exception-object or native execution equivalence is claimed.'}


def negative_controls(native, out, api_path=None):
    out = Path(out); out.mkdir(parents=True,exist_ok=True); passed=[]
    check_dependencies(native)
    for label, mutate in [
        ('factory argument name',lambda b:b['factories']['registrations'][0].__setitem__('argumentName','Single')),
        ('factory generic constraint',lambda b:b['factories']['declaration']['genericParameterFields'].__setitem__('flags',4)),
        ('factory spec raw bytes',lambda b:b['factories']['registrations'][0]['methodSpec'].__setitem__('bytesHex','00'*12)),
        ('factory instance type pointer',lambda b:b['factories']['registrations'][0]['instance']['types'][0]['contract'].__setitem__('name','Int32')),
        ('typed wrapper usage slot',lambda b:b['factories']['usageSlots'][0].__setitem__('methodSpecIndex',264181)),
        ('Color field order',lambda b:b['factories']['layouts'][2]['fields'][0].__setitem__('offset',20)),
        ('Pow original API signature',lambda b:next(a for a in b['originalApis']if a['methodIndex']==152008)['parameters'][0]['typeContract'].__setitem__('name','Double')),
        ('numeric API metadata bytes',lambda b:b['originalApis'][0]['metadataMethodRecord'].__setitem__('bytesHex','ff'+b['originalApis'][0]['metadataMethodRecord']['bytesHex'][2:])),
        ('factory generic container arity',lambda b:b['factories']['declaration']['genericContainerFields'].__setitem__('type_argc',2)),
        ('consumed decoder identity',lambda b:b['decoderInputs'][0].__setitem__('sha256','0'*64)),
        ('Pow table count',lambda b:b['lookupTables'][0].__setitem__('elementCount',256)),
        ('Pow table bytes',lambda b:b['lookupTables'][0].__setitem__('bytesHex','ff'+b['lookupTables'][0]['bytesHex'][2:])),
        ('float helper code bytes',lambda b:b['helperBodies'][0].__setitem__('bytesHex','00'+b['helperBodies'][0]['bytesHex'][2:])),
    ]:
        changed=copy.deepcopy(native);mutate(changed['dependencyBoundaries'])
        try:check_dependencies(changed)
        except(ValueError,KeyError,IndexError,StopIteration):passed.append(label);continue
        raise ValueError('Bloom dependency negative accepted '+label)
    if api_path is not None:
        from inspect_renderstack_ultimate_bloom_apis import check_apis
        api_path=Path(api_path);api_input=identity(api_path);required=consume(api_input);check_apis(native,api_path)
        for label,mutate in [
            ('actual API signature',lambda r:r['apis'][0].__setitem__('originalSignature','invented')),
            ('actual API return',lambda r:r['apis'][0].__setitem__('returnType','System.Int32')),
            ('actual API native Token',lambda r:r['apis'][0].__setitem__('originalToken','0x06000000')),
            ('actual API owner',lambda r:r['apis'][0].__setitem__('owner','System.Invented')),
            ('actual API caller Token',lambda r:r['apis'][0]['requiredSourceCalls'][0].__setitem__('callerOriginalToken','0x06000000')),
            ('actual API parameter flags',lambda r:next(a for a in r['apis']if a['parameters'])['parameters'][0].__setitem__('flags',1)),
        ]:
            changed=copy.deepcopy(required);mutate(changed);path=out/(label.replace(' ','-')+'.json');path.write_text(json.dumps(changed)+'\n',encoding='utf-8',newline='\n')
            try:check_apis(native,path)
            except(ValueError,KeyError,IndexError,StopIteration):passed.append(label);continue
            raise ValueError('Bloom API negative accepted '+label)
        check_apis(native,api_path)
        if identity(api_path)['sha256']!=api_input['sha256']:raise ValueError('API negative controls changed retained original API report')
    check_dependencies(native)
    return passed

"""Read selected RenderStack volume state and range bodies without execution.

Original module registration binds each token to native code. Full bounded
instruction streams remain in the report; static evidence is not runtime proof.
"""
import hashlib
import json
from pathlib import Path
import re
import struct

from inspect_buffers_recovery import identity
from inspect_pool_tools_behavior import method_parameters
from inspect_runtime_startup import StartupPE, decode
from inspect_type_contracts import Contracts, constant_value
from inspect_renderstack_volumes import validate_fragments
from inspect_renderstack_property_set_eh import inspect_creation_catch

ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
NAMES = {'VolumePropertySet', 'StateEntry', 'Range', 'PlayerRange', 'PropertyData'}
TOKENS = {0x06001002,0x06001008,0x06001009,*range(0x0600100C,0x06001018)}


def collect():
    binary = GAME / 'GameAssembly.dll'
    metadata = GAME / 'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat'
    registration = ROOT / 'evidence/registration-feasibility.json'
    reg = json.loads(registration.read_text(encoding='utf-8-sig'))
    pe = StartupPE(binary)
    if hashlib.sha256(pe.data).hexdigest() != reg['binary']['sha256'] or identity(metadata)['sha256'] != reg['metadata']['sha256']:
        raise ValueError('Original artifacts differ from frozen registration')
    header = Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    kinds = {int(v, 16): n for n, v in re.findall(r'IL2CPP_TYPE_(\w+)\s*=\s*(0x[0-9a-fA-F]+)', header.read_text())}
    c = Contracts(pe, metadata.read_bytes(), reg, kinds)
    image = next(i for i in c.meta['images'] if i['name'] == 'RenderStack.dll')
    module = c.modules['RenderStack.dll']
    pointers = pe.offset(int(module['methodPointers'], 16), module['methodPointerCount'] * 8)
    declarations, methods, groups = [], [], {}
    def type_name(t):
        if t['declaringTypeIndex'] >= 0:
            parent = c.describe_type(t['declaringTypeIndex'])
            return parent['namespace'] + '.' + parent['name'] + '/' + t['name']
        return t['namespace'] + '.' + t['name']

    for ti in range(image['typeStart'], image['typeStart'] + image['typeCount']):
        t = c.tables['typeDefinitions'][ti]
        if t['name'] not in NAMES:
            continue
        fields = [{'fieldIndex': fi, **c.tables['fields'][fi],
                   'typeContract': c.describe_type(c.tables['fields'][fi]['typeIndex'])}
                  for fi in range(max(0, t['fieldStart']), t['fieldStart'] + t['field_count'])]
        offset_pointer = pe.q(c.reg_fields['fieldOffsets']['offset'] + ti * 8)
        default_rows = {row['fieldIndex']: row for row in c.tables['fieldDefaultValues']}
        default_section = c.meta['sections']['fieldAndParameterDefaultValueData']
        default_data = c.metadata[default_section['offset']:default_section['offset'] + default_section['size']]
        for local, field in enumerate(fields):
            field['nativeOffset'] = struct.unpack_from('<i', pe.data, pe.offset(offset_pointer) + local * 4)[0]
            if field['fieldIndex'] in default_rows:
                default = default_rows[field['fieldIndex']]
                value, end = constant_value(default_data, default['dataIndex'], c.types[default['typeIndex']]['kind'])
                field['default'] = {'value': value, 'metadataFileOffset': default_section['offset'] + default['dataIndex'],
                                    'rawBytes': default_data[default['dataIndex']:end].hex()}
        tm = []
        for mi in range(max(0, t['methodStart']), t['methodStart'] + t['method_count']):
            m = c.tables['methods'][mi]
            if m['token'] not in TOKENS:
                continue
            slot = (m['token'] & 0xffffff) - 1
            if not 0 <= slot < module['methodPointerCount']:
                raise ValueError('method slot outside original module')
            va = pe.q(pointers + slot * 8)
            if not va:
                raise ValueError('selected nongeneric method missing native entry')
            item = {'methodIndex': mi, **m, 'typeDefinitionIndex': ti, 'declaringType': type_name(t),
                    'originalToken': f"0x{m['token']:08X}", 'returnTypeContract': c.describe_type(m['returnType']),
                    'parameters': [{**p, 'typeContract': c.describe_type(p['typeIndex'])} for p in method_parameters(c.tables['parameters'], m)],
                    'nativeVA': f'0x{va:X}', 'nativeRva': f'0x{va-pe.base:X}',
                    'pointerFileOffset': pointers + slot * 8}
            tm.append(item)
            methods.append(item)
            groups.setdefault(va, []).append(item)
        declarations.append({'typeDefinitionIndex': ti, **t, 'fields': fields, 'methods': tm})
    if {int(m['originalToken'],16) for m in methods} != TOKENS:
        raise ValueError('selected token set differs from original module')
    ranges = []
    for va in sorted(groups):
        f = pe.function(va)
        if f and f[0] == va:
            ranges.append(f)
        else:
            raw = pe.data[pe.offset(va, 512):pe.offset(va, 512) + 512]
            padding = raw.find(b'\xcc\xcc')
            if padding < 0:
                raise ValueError(f'no bounded leaf padding at {va:X}')
            ranges.append((va, va + padding, 0))
    out = ROOT / 'out/renderstack-property-set/native'
    out.mkdir(parents=True, exist_ok=True)
    owners = {begin: begin for begin, _, _ in ranges}
    seeds = sorted(groups)
    limits = {va: min(seeds[i + 1] if i + 1 < len(seeds) else va + 0x4000, va + 0x4000)
              for i, va in enumerate(seeds)}
    for _ in range(9):
        decoded, _, helper = decode(pe, ranges, out, GAME / 'BepInEx/core/Iced.dll')
        extra = {}
        for job in decoded:
            seed = owners[job['address']]
            targets = [i['nearTarget'] for i in job['instructions'] if i['flow'] in ('ConditionalBranch', 'UnconditionalBranch')]
            last = job['instructions'][-1]
            if last['flow'] in ('Next', 'Call', 'IndirectCall', 'ConditionalBranch'):
                targets.append(last['address'] + last['length'])
            for target in targets:
                if seed <= target < limits[seed]:
                    f = pe.function(target)
                    if f and f[0] not in owners and seed <= f[0] < limits[seed]:
                        extra[f[0]] = (f, seed)
        if not extra:
            break
        for begin, (function, seed) in extra.items():
            ranges.append(function)
            owners[begin] = seed
    else:
        raise ValueError('native fragment traversal exceeded nine rounds')
    bodies = []
    for job, function in zip(decoded, ranges):
        va, end, _ = function
        if va != job['address']:
            raise ValueError('decoder job order differs')
        instructions = job['instructions']
        if not pe.function(va) and instructions[-1]['flow'] not in {'Return', 'UnconditionalBranch'}:
            raise ValueError(f'nonterminal leaf range requires additional analysis: {va:X}')
        offset = pe.offset(va, end - va)
        raw = pe.data[offset:offset + end - va]
        bodies.append({'va': f'0x{va:X}', 'rva': f'0x{va-pe.base:X}', 'fileOffset': offset,
                       'endExclusive': f'0x{end:X}', 'bytesHex': raw.hex(), 'sha256': hashlib.sha256(raw).hexdigest(),
                       'ownerEntryVA': f'0x{owners[va]:X}',
                       'originalTokens': [m['originalToken'] for m in groups[owners[va]]], 'instructions': instructions})
    validate_fragments(bodies)
    called = {i['nearTarget'] for b in bodies for i in b['instructions'] if i['flow'] in ('Call', 'UnconditionalBranch')}
    bindings = []
    for im in c.meta['images']:
        mod = c.modules.get(im['name'])
        if not mod or not mod['methodPointerCount']:
            continue
        po = pe.offset(int(mod['methodPointers'], 16), mod['methodPointerCount'] * 8)
        for ti in range(im['typeStart'], im['typeStart'] + im['typeCount']):
            t = c.tables['typeDefinitions'][ti]
            for mi in range(max(0, t['methodStart']), t['methodStart'] + t['method_count']):
                m = c.tables['methods'][mi]
                slot = (m['token'] & 0xffffff) - 1
                if not 0 <= slot < mod['methodPointerCount']:
                    continue
                va = pe.q(po + slot * 8)
                if va in called:
                    bindings.append({'va': f'0x{va:X}', 'image': im['name'], 'type': t['namespace'] + '.' + t['name'],
                                     'method': m['name'], 'methodIndex': mi})
    dispatch_contracts = []
    for ti in range(image['typeStart'], image['typeStart'] + image['typeCount']):
        t = c.tables['typeDefinitions'][ti]
        if t['token'] not in {0x02000247, 0x02000252}:
            continue
        dispatch_contracts.append({'declaringType': type_name(t), 'typeDefinitionIndex': ti,
            'methods': [{'methodIndex': mi, **c.tables['methods'][mi]}
                        for mi in range(t['methodStart'], t['methodStart'] + t['method_count'])]})
    specs_field=c.reg_fields['methodSpecs'];map_field=c.reg_fields['genericMethodTable']
    pointers=reg['codeRegistrationCandidates'][0]['fields']['genericMethodPointers']
    def arguments(index):
        if index<0:return []
        instance=c.instances[pe.q(c.reg_fields['genericInsts']['offset']+index*8)]
        return [c.describe_type(i) for i in instance['typeIndices']]
    def describe_method(mi):
        m=c.tables['methods'][mi];owner=c.tables['typeDefinitions'][m['declaringType']]
        return {'methodIndex':mi,'type':owner['name'],'namespace':owner['namespace'],'method':m['name'],
            'image':c.meta['images'][owner['imageIndex']]['name']}
    generic_helpers=[]
    for i in range(map_field['count']):
        spec,pi,invoker,adjustor=struct.unpack_from('<iiii',pe.data,map_field['offset']+i*16)
        if pi<0:continue
        va=pe.q(pointers['fileOffset']+pi*8)
        if va not in called:continue
        mi,ci,mii=struct.unpack_from('<iii',pe.data,specs_field['offset']+spec*12)
        generic_helpers.append({'va':f'0x{va:X}','rva':f'0x{va-pe.base:X}',**describe_method(mi),
            'methodSpecIndex':spec,'classArguments':arguments(ci),'methodArguments':arguments(mii)})
    usages={}
    for b in bodies:
        for instruction in b['instructions']:
            for match in re.finditer(r'\[([0-9A-Fa-f]{9})h\]',instruction['text']):
                va=int(match.group(1),16)
                try:encoded=pe.q(pe.offset(va))
                except ValueError:continue
                kind=(encoded>>29)&7;index=(encoded&0x1fffffff)>>1
                if encoded>>32 or not encoded&1 or kind not in range(1,7):continue
                row={'va':f'0x{va:X}','encoded':f'0x{encoded:X}','kind':kind,'index':index}
                try:
                    if kind in (1,2):row['type']=c.describe_type(index)
                    elif kind==3:row['method']=describe_method(index)
                    elif kind==5:
                        table=c.meta['sections']['stringLiterals'];data=c.meta['sections']['stringLiteralData']
                        a,z=struct.unpack_from('<II',c.metadata,table['offset']+index*4)
                        if not 0<=a<=z<=data['size']:continue
                        row['literal']=c.metadata[data['offset']+a:data['offset']+z].decode('utf-8')
                    elif kind==6:
                        mi,ci,mii=struct.unpack_from('<iii',pe.data,specs_field['offset']+index*12)
                        row['method']=describe_method(mi);row['classArguments']=arguments(ci);row['methodArguments']=arguments(mii)
                    else:row['fieldRef']=c.tables['fieldRefs'][index]
                except (IndexError,KeyError,UnicodeDecodeError,struct.error):continue
                usages[va]=row
    exception_contract = inspect_creation_catch(pe,c,out/'eh',GAME/'BepInEx/core/Iced.dll')
    report = {'schemaVersion': 1, 'scope': 'Static original volume property compilation declarations and complete selected native bodies; no target code executed.',
              'binary': identity(binary), 'metadata': identity(metadata), 'registration': identity(registration),
              'readerInputs': [identity(Path(__file__)), identity(ROOT / 'tools/inspect_renderstack_volumes.py'), identity(ROOT / 'tools/inspect_renderstack_property_set_eh.py'), identity(header), identity(helper), identity(GAME / 'BepInEx/core/Iced.dll')] + [identity(ROOT/'tools'/name) for name in ['inspect_buffers_recovery.py','inspect_pool_tools_behavior.py','inspect_runtime_startup.py','inspect_type_contracts.py','inspect_metadata107.py','inspect_registration.py']],
              'assemblyImage': image, 'assemblyIdentity': c.assembly_identity(image), 'declarations': declarations,
              'stateCreationExceptionContract': exception_contract, 'methods': methods, 'nativeBodies': bodies, 'managedCallCandidates': bindings, 'genericCallCandidates': generic_helpers, 'metadataUsageSlots': list(usages.values()), 'dispatchContracts': dispatch_contracts,
              'limitations': ['Native instructions establish static behavior only; target code was not executed.', 'Only selected original nongeneric entries are retained.']}
    path = ROOT / 'evidence/renderstack-property-set-native.json'
    path.write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'output': str(path), 'types': len(declarations), 'methods': len(methods), 'nativeBodies': len(bodies)}))
    return report


if __name__ == '__main__':
    collect()

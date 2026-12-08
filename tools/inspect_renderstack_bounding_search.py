"""Read RenderStack bounding search algorithms without execution.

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

ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
TYPE_TOKENS = set(range(0x020003D9, 0x020003E2))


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
    def contract_name(contract):
        if 'declaringType' in contract:
            return contract_name(contract['declaringType']) + '/' + contract['name']
        return contract['namespace'] + '.' + contract['name']
    def type_name(t):
        if t['declaringTypeIndex'] >= 0:
            return contract_name(c.describe_type(t['declaringTypeIndex'])) + '/' + t['name']
        return t['namespace'] + '.' + t['name']
    for ti in range(image['typeStart'], image['typeStart'] + image['typeCount']):
        t = c.tables['typeDefinitions'][ti]
        if t['token'] not in TYPE_TOKENS:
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
            if (m['iflags'] & 3) == 3:
                continue
            slot = (m['token'] & 0xffffff) - 1
            if not 0 <= slot < module['methodPointerCount']:
                raise ValueError('method slot outside original module')
            va = pe.q(pointers + slot * 8)
            if not va:
                if (m['iflags'] & 3) == 3:
                    continue
                raise ValueError('selected concrete method missing native entry')
            item = {'methodIndex': mi, **m, 'typeDefinitionIndex': ti, 'declaringType': type_name(t),
                    'originalToken': f"0x{m['token']:08X}", 'returnTypeContract': c.describe_type(m['returnType']),
                    'parameters': [{**p, 'typeContract': c.describe_type(p['typeIndex'])} for p in method_parameters(c.tables['parameters'], m)],
                    'nativeVA': f'0x{va:X}', 'nativeRva': f'0x{va-pe.base:X}',
                    'pointerFileOffset': pointers + slot * 8}
            tm.append(item)
            methods.append(item)
            groups.setdefault(va, []).append(item)
        declarations.append({'typeDefinitionIndex': ti, **t, 'declaringType': type_name(t), 'fields': fields, 'methods': tm})
    selected_parameters={pi:m for m in methods for pi in range(m['parameterStart'],m['parameterStart']+m['parameterCount'])}
    default_section=c.meta['sections']['fieldAndParameterDefaultValueData']
    default_data=c.metadata[default_section['offset']:default_section['offset']+default_section['size']]
    parameter_defaults=[]
    for row in c.tables['parameterDefaultValues']:
        if row['parameterIndex'] not in selected_parameters:continue
        m=selected_parameters[row['parameterIndex']];p=c.tables['parameters'][row['parameterIndex']]
        if row['dataIndex']==-1:value=None;raw=b''
        else:
            value,end=constant_value(default_data,row['dataIndex'],c.types[row['typeIndex']]['kind'])
            raw=default_data[row['dataIndex']:end]
        parameter_defaults.append({**row,'originalMethodToken':f"0x{m['token']:08X}",'parameter':p['name'],
            'originalParameterToken':f"0x{p['token']:08X}",'value':value,'rawBytes':raw.hex(),
            'parameterType':c.describe_type(p['typeIndex']),'constantType':c.describe_type(row['typeIndex']),
            'metadataFileOffset':default_section['offset']+row['dataIndex'] if row['dataIndex']>=0 else None})
    if len(declarations) != 9 or len(methods) != 34:
        raise ValueError(f'unexpected selected declaration count {len(declarations)} types {len(methods)} methods')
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
    out = ROOT / 'out/renderstack-bounding-search/native'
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
    specs = c.reg_fields['methodSpecs']
    generic_table = c.reg_fields['genericMethodTable']
    generic_pointers = reg['codeRegistrationCandidates'][0]['fields']['genericMethodPointers']
    def arguments(index):
        if index < 0:
            return []
        instance = c.instances[pe.q(c.reg_fields['genericInsts']['offset'] + index * 8)]
        return [c.describe_type(i) for i in instance['typeIndices']]
    def describe_method(index):
        method = c.tables['methods'][index]
        owner = c.tables['typeDefinitions'][method['declaringType']]
        return {'methodIndex': index, 'method': method['name'], 'type': owner['namespace'] + '.' + owner['name']}
    generic_helpers = []
    for index in range(generic_table['count']):
        spec, pi, invoker, adjustor = struct.unpack_from('<iiii', pe.data, generic_table['offset'] + index * 16)
        if pi < 0:
            continue
        va = pe.q(generic_pointers['fileOffset'] + pi * 8)
        if va not in called:
            continue
        mi, ci, mii = struct.unpack_from('<iii', pe.data, specs['offset'] + spec * 12)
        generic_helpers.append({'va': f'0x{va:X}', **describe_method(mi), 'methodSpecIndex': spec,
                                'classArguments': arguments(ci), 'methodArguments': arguments(mii)})
    usages = {}
    for body in bodies:
        for instruction in body['instructions']:
            for match in re.finditer(r'\[([0-9A-Fa-f]{9})h\]', instruction['text']):
                va = int(match.group(1), 16)
                try:
                    offset = pe.offset(va, 8)
                    encoded = pe.q(offset)
                except ValueError:
                    continue
                kind, index = (encoded >> 29) & 7, (encoded & 0x1fffffff) >> 1
                if encoded >> 32 or not encoded & 1 or kind not in (1, 2, 3, 5, 6):
                    continue
                row = {'va': f'0x{va:X}', 'nativeFileOffset': offset, 'encoded': f'0x{encoded:X}', 'kind': kind, 'index': index}
                if kind in (1, 2):
                    row['type'] = c.describe_type(index)
                elif kind == 3:
                    row['method'] = describe_method(index)
                elif kind == 5:
                    table, data = c.meta['sections']['stringLiterals'], c.meta['sections']['stringLiteralData']
                    if not 0 <= index < table['size'] // 4 - 1:
                        raise ValueError('string literal index outside metadata')
                    a, z = struct.unpack_from('<II', c.metadata, table['offset'] + index * 4)
                    if not 0 <= a <= z <= data['size']:
                        raise ValueError('string literal range outside metadata')
                    row.update(literal=c.metadata[data['offset'] + a:data['offset'] + z].decode('utf-8'),
                               metadataFileOffset=data['offset'] + a,
                               bytesHex=c.metadata[data['offset'] + a:data['offset'] + z].hex())
                elif kind == 6:
                    mi, ci, mii = struct.unpack_from('<iii', pe.data, specs['offset'] + index * 12)
                    row.update(method=describe_method(mi), classArguments=arguments(ci), methodArguments=arguments(mii))
                usages[va] = row
    float_constants = []
    for va in (0x186A20158, 0x186A1FE04):
        offset = pe.offset(va, 4)
        raw = pe.data[offset:offset + 4]
        float_constants.append({'va': f'0x{va:X}', 'fileOffset': offset, 'bytesHex': raw.hex(), 'value': struct.unpack('<f', raw)[0]})
    sign_mask_offset = pe.offset(0x186A21C30, 16)
    sign_mask = {'va': '0x186A21C30', 'fileOffset': sign_mask_offset, 'bytesHex': pe.data[sign_mask_offset:sign_mask_offset + 16].hex()}
    dependency_entries = {
        0x184A91990: 'Outlined SSE-query fallback called by Query$BurstManaged',
        0x184A8F070: 'SearchHits.Store4 speculative ordered stores',
        0x184A8F220: 'SearchHits.Writer.FinishChunk',
        0x184A8EE90: 'SearchHits.GetWriter',
        0x184A89130: 'AabbStreams.Write',
        0x184A89210: 'AabbStreams.Move',
        0x184A893C0: 'AabbStreams.CopyTo',
        0x184A8EF20: 'SearchHits.CopyTo',
    }
    dependency_ranges = [pe.function(va) for va in sorted(dependency_entries)]
    if any(not row or row[0] not in dependency_entries for row in dependency_ranges):
        raise ValueError('dependency entry function extent differs')
    dependency_owners = {row[0]: row[0] for row in dependency_ranges}
    for _ in range(9):
        dependency_jobs, _, dependency_helper = decode(pe, dependency_ranges, ROOT / 'out/renderstack-bounding-search/dependencies', GAME / 'BepInEx/core/Iced.dll')
        extra = {}
        for job in dependency_jobs:
            owner = dependency_owners[job['address']]
            targets = [i['nearTarget'] for i in job['instructions'] if i['flow'] in ('ConditionalBranch', 'UnconditionalBranch')]
            last = job['instructions'][-1]
            if last['flow'] in ('Next', 'Call', 'IndirectCall', 'ConditionalBranch'):
                targets.append(last['address'] + last['length'])
            following = min((va for va in dependency_entries if va > owner), default=owner + 0x4000)
            for target in targets:
                function = pe.function(target)
                if owner <= target < min(following, owner + 0x4000) and function and function[0] not in dependency_owners:
                    extra[function[0]] = (function, owner)
        if not extra:
            break
        for begin, (function, owner) in extra.items():
            dependency_ranges.append(function)
            dependency_owners[begin] = owner
    else:
        raise ValueError('dependency local-fragment traversal exceeded nine rounds')
    dependency_bodies = []
    for job, function in zip(dependency_jobs, dependency_ranges):
        begin, end, _ = function
        offset = pe.offset(begin, end - begin)
        raw = pe.data[offset:offset + end - begin]
        dependency_bodies.append({'va': f'0x{begin:X}', 'rva': f'0x{begin-pe.base:X}', 'fileOffset': offset,
            'endExclusive': f'0x{end:X}', 'bytesHex': raw.hex(), 'sha256': hashlib.sha256(raw).hexdigest(),
            'ownerEntryVA': f'0x{dependency_owners[begin]:X}', 'observation': dependency_entries[dependency_owners[begin]],
            'instructions': job['instructions']})
    dependency_code = {}
    for body in dependency_bodies:
        code = dependency_code.setdefault(body['ownerEntryVA'], {})
        for instruction in body['instructions']:
            if instruction['address'] in code:
                raise ValueError('overlapping dependency fragment ownership')
            code[instruction['address']] = instruction
    for owner, code in dependency_code.items():
        for instruction in code.values():
            flow = instruction['flow']
            if flow in ('ConditionalBranch', 'UnconditionalBranch') and instruction['nearTarget'] not in code:
                raise ValueError(f'unresolved dependency branch at {instruction["address"]:X}')
            if flow in ('Next', 'Call', 'IndirectCall', 'ConditionalBranch') and instruction['address'] + instruction['length'] not in code:
                raise ValueError(f'unresolved dependency fallthrough at {instruction["address"]:X}')
    dependencies = []
    for ti in range(image['typeStart'], image['typeStart'] + image['typeCount']):
        t = c.tables['typeDefinitions'][ti]
        if t['token'] not in {0x020003D5, 0x020003EE, 0x020003EF}:
            continue
        offset_pointer = pe.q(c.reg_fields['fieldOffsets']['offset'] + ti * 8)
        fields = []
        for local, fi in enumerate(range(t['fieldStart'], t['fieldStart'] + t['field_count'])):
            field = c.tables['fields'][fi]
            fields.append({'fieldIndex': fi, **field, 'typeContract': c.describe_type(field['typeIndex']),
                'nativeOffset': struct.unpack_from('<i', pe.data, pe.offset(offset_pointer) + local * 4)[0]})
        dependencies.append({'typeDefinitionIndex': ti, **t, 'declaringType': type_name(t), 'fields': fields,
            'methods': [{'methodIndex': mi, **c.tables['methods'][mi], 'parameters': method_parameters(c.tables['parameters'], c.tables['methods'][mi])}
                        for mi in range(t['methodStart'], t['methodStart'] + t['method_count'])]})
    # Local CFG must be closed, except registered direct tail calls.
    method_entries = set(groups) | {int(b['va'], 16) for b in bindings + generic_helpers}
    owner_instructions = {}
    for body in bodies:
        instructions = owner_instructions.setdefault(body['ownerEntryVA'], {})
        for instruction in body['instructions']:
            if instruction['address'] in instructions:
                raise ValueError('overlapping native fragment ownership')
            instructions[instruction['address']] = instruction
    tail_calls = []
    for owner, instructions in owner_instructions.items():
        for instruction in instructions.values():
            flow = instruction['flow']
            if flow in ('ConditionalBranch', 'UnconditionalBranch') and instruction['nearTarget'] not in instructions:
                if flow != 'UnconditionalBranch' or instruction['nearTarget'] not in method_entries:
                    raise ValueError(f'unresolved native branch at {instruction["address"]:X}')
                tail_calls.append({'ownerEntryVA': owner, 'instructionVA': f'0x{instruction["address"]:X}', 'targetVA': f'0x{instruction["nearTarget"]:X}'})
            if flow in ('Next', 'Call', 'IndirectCall', 'ConditionalBranch') and instruction['address'] + instruction['length'] not in instructions:
                raise ValueError(f'unresolved native fallthrough at {instruction["address"]:X}')
    report = {'schemaVersion': 1, 'scope': 'Original RenderStack bounding-search declarations, complete registered native bodies, dependency layouts, metadata usage bindings and explicit direct tail calls; no target execution.',
              'binary': identity(binary), 'metadata': identity(metadata), 'registration': identity(registration),
              'readerInputs': [identity(Path(__file__)), identity(ROOT / 'tools/inspect_type_contracts.py'), identity(ROOT / 'tools/inspect_metadata107.py'), identity(ROOT / 'tools/inspect_registration.py'), identity(ROOT / 'tools/inspect_runtime_startup.py'), identity(header), identity(helper), identity(dependency_helper), identity(GAME / 'BepInEx/core/Iced.dll')],
              'assemblyImage': image, 'assemblyIdentity': c.assembly_identity(image), 'declarations': declarations,
              'methods': methods, 'parameterDefaults':parameter_defaults, 'nativeBodies': bodies, 'managedCallCandidates': bindings, 'genericCallCandidates': generic_helpers, 'metadataUsageSlots': list(usages.values()),
              'floatConstants': float_constants, 'signMask': sign_mask, 'tailCalls': tail_calls, 'dependencyBodies': dependency_bodies, 'dependencyDeclarations': dependencies,
              'limitations': ['Native instructions establish static behavior only.',
                             'NativeArray/stream pointer operations assume valid allocated buffers. Compiled Burst code, erased intrinsic expressions and original job execution are not observed.']}
    path = ROOT / 'evidence/renderstack-bounding-search-native.json'
    path.write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'output': str(path), 'types': len(declarations), 'methods': len(methods), 'nativeBodies': len(bodies)}))
    return report


if __name__ == '__main__':
    collect()

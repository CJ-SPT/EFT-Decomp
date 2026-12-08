"""Read RenderStack texture-atlas algorithms without execution.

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
from inspect_renderstack_texture_atlas_eh import collect_cleanup_dependencies

ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
TYPE_TOKENS = {0x020003F2, 0x020003F3}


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
        parameter_defaults = {row['parameterIndex']: row for row in c.tables['parameterDefaultValues']}
        for mi in range(max(0, t['methodStart']), t['methodStart'] + t['method_count']):
            m = c.tables['methods'][mi]
            slot = (m['token'] & 0xffffff) - 1
            if not 0 <= slot < module['methodPointerCount']:
                raise ValueError('method slot outside original module')
            va = pe.q(pointers + slot * 8)
            if not va:
                raise ValueError('selected nongeneric method missing native entry')
            item = {'methodIndex': mi, **m, 'typeDefinitionIndex': ti, 'declaringType': type_name(t),
                    'originalToken': f"0x{m['token']:08X}", 'returnTypeContract': c.describe_type(m['returnType']),
                    'parameters': [{'parameterIndex': m['parameterStart'] + local, **p, 'typeContract': c.describe_type(p['typeIndex'])}
                                   for local, p in enumerate(method_parameters(c.tables['parameters'], m))],
                    'nativeVA': f'0x{va:X}', 'nativeRva': f'0x{va-pe.base:X}',
                    'pointerFileOffset': pointers + slot * 8}
            for parameter in item['parameters']:
                default = parameter_defaults.get(parameter['parameterIndex'])
                if default is not None:
                    if default['dataIndex'] == -1:
                        parameter['metadataDefault'] = {**default, 'value': None, 'interpretation': 'Explicit null default encoded by original metadata dataIndex -1.'}
                    else:
                        value, end = constant_value(default_data, default['dataIndex'], c.types[default['typeIndex']]['kind'])
                        parameter['metadataDefault'] = {**default, 'value': value,
                            'metadataFileOffset': default_section['offset'] + default['dataIndex'], 'bytesHex': default_data[default['dataIndex']:end].hex()}
            tm.append(item)
            methods.append(item)
            groups.setdefault(va, []).append(item)
        declarations.append({'typeDefinitionIndex': ti, **t, 'declaringType': type_name(t), 'fields': fields, 'methods': tm})
    if len(declarations) != 2 or len(methods) != 30:
        raise ValueError('unexpected selected utility declaration count')
    registered_entries = {pe.q(pointers + slot * 8) for slot in range(module['methodPointerCount'])}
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
    out = ROOT / 'out/renderstack-texture-atlas/native'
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
                    if f and f[0] not in owners and f[0] not in registered_entries and seed <= f[0] < limits[seed]:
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
    float_constants, dependency_bodies, dependencies = [], [], []
    for va in [0x186A1F5A4]:
        offset = pe.offset(va, 4)
        raw = pe.data[offset:offset + 4]
        float_constants.append({'va': f'0x{va:X}', 'fileOffset': offset, 'bytesHex': raw.hex(), 'value': struct.unpack('<f', raw)[0]})
    helper_ranges = []
    for va in [0x180700480, 0x180879010, 0x180018410, 0x1847B7030, 0x180002890]:
        function = pe.function(va)
        if not function or function[0] != va:
            off = pe.offset(va, 512)
            raw = pe.data[off:off + 512]
            end = raw.find(b'\xcc\xcc')
            if end < 0:
                raise ValueError('atlas numeric helper has no bounded region')
            function = (va, va + end, 0)
        helper_ranges.append(function)
    numeric_owners = {f[0]: f[0] for f in helper_ranges}
    for _ in range(8):
        helper_decoded, _, numeric_decoder = decode(pe, helper_ranges, out / 'numeric-helpers', GAME / 'BepInEx/core/Iced.dll')
        extra = {}
        for job in helper_decoded:
            owner = numeric_owners[job['address']]
            targets = [i['nearTarget'] for i in job['instructions'] if i['flow'] in ('ConditionalBranch', 'UnconditionalBranch')]
            last = job['instructions'][-1]
            if last['flow'] in ('Next', 'Call', 'IndirectCall', 'ConditionalBranch'):
                targets.append(last['address'] + last['length'])
            for target in targets:
                if owner <= target < owner + 0x1000 and not any(a <= target < z for a, z, _ in helper_ranges):
                    function = pe.function(target)
                    if function and function[0] == target:
                        extra[target] = function
                        numeric_owners[target] = owner
        if not extra:
            break
        helper_ranges.extend(extra.values())
    else:
        raise ValueError('atlas numeric helper closure did not converge')
    numeric_instructions = {}
    for job in helper_decoded:
        numeric_instructions.setdefault(numeric_owners[job['address']], {}).update({i['address']: i for i in job['instructions']})
    for owner, instructions in numeric_instructions.items():
        for i in instructions.values():
            if i['flow'] == 'ConditionalBranch' and i['nearTarget'] not in instructions:
                raise ValueError('atlas numeric helper conditional target is absent')
            if i['flow'] in ('Next', 'Call', 'IndirectCall', 'ConditionalBranch') and i['address'] + i['length'] not in instructions:
                raise ValueError('atlas numeric helper fallthrough is absent')
    for job, function in zip(helper_decoded, helper_ranges):
        va, end, _ = function
        offset = pe.offset(va, end - va)
        raw = pe.data[offset:offset + end - va]
        dependency_bodies.append({'va': f'0x{va:X}', 'fileOffset': offset, 'endExclusive': f'0x{end:X}', 'bytesHex': raw.hex(),
            'sha256': hashlib.sha256(raw).hexdigest(), 'instructions': job['instructions'],
            'ownerEntryVA': f'0x{numeric_owners[va]:X}',
            'scope': 'Original direct numeric or managed-null-check helper used by atlas constructor/diagnostics; not a promoted game method.'})
    eh_records, unwind_records = [], []
    for va in sorted(groups):
        function = pe.function(va)
        if not function or function[0] != va:
            continue
        u = pe.offset(function[2], 4)
        flags, _, codes, _ = struct.unpack_from('<BBBB', pe.data, u)
        size = 4 + ((codes + 1) // 2) * 4 + (8 if flags & 0x18 else 0)
        raw = pe.data[u:u + size]
        unwind_records.append({'entryVA': f'0x{va:X}', 'unwindVA': f'0x{function[2]:X}', 'fileOffset': u,
                               'bytesHex': raw.hex(), 'sha256': hashlib.sha256(raw).hexdigest(), 'flags': flags})
        if flags == 0x19:
            retained, eh = collect_cleanup_dependencies(pe, va, out / ('eh-' + f'{va:X}'), GAME / 'BepInEx/core/Iced.dll')
            dependency_bodies.extend(retained)
            eh_records.append(eh)
    lookup_vas = set()
    lookup_sites = {}
    for body in bodies:
        for previous, instruction in zip(body['instructions'], body['instructions'][1:]):
            if instruction.get('nearTarget') == 0x1805DD390 and previous['mnemonic'] == 'Lea' and 'memoryAddress' in previous:
                lookup_vas.add(previous['memoryAddress'])
                index = body['instructions'].index(instruction)
                stores = [i for i in body['instructions'][index + 1:index + 8]
                          if i['mnemonic'] == 'Mov' and i.get('op0Kind') == 'Memory' and i.get('op1Register') == 'RAX' and 'memoryAddress' in i]
                if len(stores) != 1:
                    raise ValueError('original caller internal-call cache publication shape changed')
                lookup_sites.setdefault(previous['memoryAddress'], []).append({'ownerEntryVA': body['ownerEntryVA'],
                    'resolverCallVA': f'0x{instruction["address"]:X}', 'cacheVA': f'0x{stores[0]["memoryAddress"]:X}'})
    engine = c.modules['UnityEngine.CoreModule.dll']
    engine_image = next(i for i in c.meta['images'] if i['name'] == 'UnityEngine.CoreModule.dll')
    engine_pointers = pe.offset(int(engine['methodPointers'], 16))
    engine_bindings, boundary_groups, virtual_members = [], {}, []
    engine_enum_contracts = []
    for ti in range(engine_image['typeStart'], engine_image['typeStart'] + engine_image['typeCount']):
        t = c.tables['typeDefinitions'][ti]
        if t['name'] in {'TextureCreationFlags', 'ComputeBufferType', 'ComputeBufferMode', 'CopyTextureSupport'}:
            engine_enum_contracts.append({'typeDefinitionIndex': ti, **t,
                'fields': [{'fieldIndex': fi, **c.tables['fields'][fi]} for fi in range(t['fieldStart'], t['fieldStart'] + t['field_count'])]})
        for mi in range(max(0, t['methodStart']), t['methodStart'] + t['method_count']):
            m = c.tables['methods'][mi]
            va = pe.q(engine_pointers + ((m['token'] & 0xffffff) - 1) * 8)
            record = {'methodIndex': mi, **m, 'typeDefinitionIndex': ti, 'declaringType': type_name(t),
                      'parameters': [{**p, 'typeContract': c.describe_type(p['typeIndex'])} for p in method_parameters(c.tables['parameters'], m)],
                      'returnTypeContract': c.describe_type(m['returnType']), 'nativeVA': f'0x{va:X}', 'nativeRva': f'0x{va-pe.base:X}',
                      'pointerFileOffset': engine_pointers + ((m['token'] & 0xffffff) - 1) * 8}
            if t['name'] in {'Texture', 'Texture2D'} and m['slot'] != 65535:
                virtual_members.append(record)
            if va in called and (m['name'] == '.ctor' or t['name'] in {'Graphics', 'GraphicsTexture'}):
                engine_bindings.append(record)
            if t['name'] == 'Mathf' and (m['name'] == 'Log' and m['parameterCount'] == 2 or m['name'] == 'RoundToInt'):
                engine_bindings.append(record)
                if pe.function(va) and pe.function(va)[0] == va:
                    boundary_groups.setdefault(va, []).append(record)
            function = pe.function(va) if va else None
            if not function or function[0] != va:
                continue
            start = pe.offset(va, function[1] - va)
            raw = pe.data[start:start + function[1] - va]
            hits = set()
            for match in re.finditer(b'\x48\x8d\x0d....', raw, re.S):
                target = va + match.start() + 7 + struct.unpack_from('<i', match[0], 3)[0]
                if target in lookup_vas:
                    hits.add(target)
            if hits:
                record['lookupStringVAs'] = [f'0x{v:X}' for v in sorted(hits)]
                boundary_groups.setdefault(va, []).append(record)
    boundary_ranges = [pe.function(va) for va in sorted(boundary_groups)]
    boundary_decoded, _, boundary_helper = decode(pe, boundary_ranges, out / 'engine-boundaries', GAME / 'BepInEx/core/Iced.dll')
    found_lookups = set()
    internal_calls = []
    for job, function in zip(boundary_decoded, boundary_ranges):
        va, end, _ = function
        offset = pe.offset(va, end - va)
        raw = pe.data[offset:offset + end - va]
        refs = {i.get('memoryAddress') for i in job['instructions']}
        matches = refs & lookup_vas
        found_lookups |= matches
        dependency_bodies.append({'va': f'0x{va:X}', 'fileOffset': offset, 'endExclusive': f'0x{end:X}',
            'bytesHex': raw.hex(), 'sha256': hashlib.sha256(raw).hexdigest(), 'instructions': job['instructions'],
            'methods': boundary_groups[va], 'scope': 'Original registered engine wrapper region; matching opaque lookup string identifies the external API, not its implementation.'})
        for lookup in sorted(matches):
            off = pe.offset(lookup)
            z = pe.data.index(0, off, off + 200)
            caller_caches = {int(site['cacheVA'], 16) for site in lookup_sites[lookup]}
            wrapper_caches = {i.get('memoryAddress') for i in job['instructions'] if i['mnemonic'] == 'Mov' and i.get('op0Kind') == 'Memory' and i.get('op1Register') == 'RAX'}
            matched_caches = caller_caches & wrapper_caches
            if len(matched_caches) != 1 or caller_caches != matched_caches:
                raise ValueError('registered wrapper and selected caller internal-call cache differ')
            internal_calls.append({'lookupStringVA': f'0x{lookup:X}', 'fileOffset': off, 'bytesHex': pe.data[off:z+1].hex(),
                'obfuscatedLookupString': pe.data[off:z].decode('ascii'), 'originalRegisteredMethods': boundary_groups[va],
                'matchedCacheVA': f'0x{next(iter(matched_caches)):X}', 'selectedCallerLookupSites': lookup_sites[lookup],
                'cacheReferences': [f'0x{v:X}' for v in sorted(refs - {None, lookup}) if v and v >= 0x187000000]})
    if lookup_vas != found_lookups:
        raise ValueError('opaque internal call lacks original registered engine wrapper: ' + str(lookup_vas - found_lookups))
    # Local CFG must be closed, except registered direct tail calls.
    method_entries = set(groups) | {int(b['va'], 16) for b in bindings + generic_helpers} | {0x1805E48E0}
    owner_instructions = {}
    for body in bodies:
        instructions = owner_instructions.setdefault(body['ownerEntryVA'], {})
        for instruction in body['instructions']:
            if instruction['address'] in instructions:
                raise ValueError('overlapping native fragment ownership')
            instructions[instruction['address']] = instruction
    tail_calls = []
    noreturn_helpers = {0x1805D3C70, 0x18064F8B0, 0x1805D3CB0}
    for owner, instructions in owner_instructions.items():
        pending, reachable = [int(owner, 16)], set()
        while pending:
            address = pending.pop()
            if address in reachable:
                continue
            if address not in instructions:
                raise ValueError(f'unresolved reachable native instruction at {address:X}')
            reachable.add(address)
            instruction = instructions[address]
            flow = instruction['flow']
            if flow in ('ConditionalBranch', 'UnconditionalBranch') and instruction['nearTarget'] not in instructions:
                if flow != 'UnconditionalBranch' or instruction['nearTarget'] not in method_entries:
                    raise ValueError(f'unresolved native branch at {instruction["address"]:X}')
                tail_calls.append({'ownerEntryVA': owner, 'instructionVA': f'0x{instruction["address"]:X}', 'targetVA': f'0x{instruction["nearTarget"]:X}'})
            if flow in ('ConditionalBranch', 'UnconditionalBranch') and instruction['nearTarget'] in instructions:
                pending.append(instruction['nearTarget'])
            if flow in ('Next', 'Call', 'IndirectCall', 'ConditionalBranch') and not (flow == 'Call' and instruction['nearTarget'] in noreturn_helpers):
                pending.append(instruction['address'] + instruction['length'])
    report = {'schemaVersion': 1, 'scope': 'Original RenderStack texture-atlas declarations, complete registered native bodies, dependency layouts, metadata usage bindings and explicit direct tail calls; no target execution.',
              'binary': identity(binary), 'metadata': identity(metadata), 'registration': identity(registration),
              'readerInputs': [identity(Path(__file__)), identity(ROOT / 'tools/inspect_type_contracts.py'), identity(ROOT / 'tools/inspect_metadata107.py'), identity(ROOT / 'tools/inspect_registration.py'), identity(ROOT / 'tools/inspect_runtime_startup.py'), identity(header), identity(helper), identity(numeric_decoder), identity(boundary_helper), identity(GAME / 'BepInEx/core/Iced.dll')],
              'assemblyImage': image, 'assemblyIdentity': c.assembly_identity(image), 'declarations': declarations,
              'methods': methods, 'nativeBodies': bodies, 'managedCallCandidates': bindings, 'genericCallCandidates': generic_helpers, 'metadataUsageSlots': list(usages.values()),
              'floatConstants': float_constants, 'tailCalls': tail_calls, 'dependencyBodies': dependency_bodies, 'dependencyDeclarations': dependencies,
              'exceptionContracts': eh_records, 'unwindRegions': unwind_records,
              'engineInternalCalls': internal_calls, 'engineCallSignatures': engine_bindings, 'engineVirtualMembers': virtual_members,
              'engineEnumDeclarations': engine_enum_contracts,
              'runtimeHelperBoundaries': [{'va': '0x1805E48E0', 'role': 'IL2CPP runtime class-initialization helper; constructor tail call, inferred runtime infrastructure rather than an original managed declaration.'}],
              'limitations': ['Native instructions establish static behavior only.',
                             'Engine textures, native graphics and GPU work remain explicit dependencies.']}
    path = ROOT / 'evidence/renderstack-texture-atlas-native.json'
    path.write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8', newline='\n')
    print(json.dumps({'output': str(path), 'types': len(declarations), 'methods': len(methods), 'nativeBodies': len(bodies)}))
    return report


if __name__ == '__main__':
    collect()

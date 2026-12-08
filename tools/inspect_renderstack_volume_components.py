"""Read RenderStack volume component algorithms without execution.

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
TYPE_TOKENS = {0x02000227, 0x02000228, 0x02000233, 0x02000234}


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
                    if default['dataIndex'] != -1:
                        raise ValueError('selected volume component default requires a new explicit decoder')
                    parameter['metadataDefault'] = {**default, 'value': None,
                        'interpretation': 'Original metadata explicitly encodes null default with dataIndex -1.'}
            tm.append(item)
            methods.append(item)
            groups.setdefault(va, []).append(item)
        declarations.append({'typeDefinitionIndex': ti, **t, 'declaringType': type_name(t), 'fields': fields, 'methods': tm})
    if len(declarations) != 4 or len(methods) != 32:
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
    out = ROOT / 'out/renderstack-volume-components/native'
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
    float_constants = []
    for va in sorted({i['memoryAddress'] for b in bodies for i in b['instructions']
                      if i.get('memoryAddress') == 0x186A1F308}):
        offset = pe.offset(va, 4)
        raw = pe.data[offset:offset + 4]
        float_constants.append({'va': f'0x{va:X}', 'fileOffset': offset, 'bytesHex': raw.hex(),
                                'value': struct.unpack('<f', raw)[0]})
    boundary_methods = []
    boundary_ranges = []
    engine = c.modules['UnityEngine.CoreModule.dll']
    engine_pointers = pe.offset(int(engine['methodPointers'], 16))
    for ti, t in enumerate(c.tables['typeDefinitions']):
        if (t['namespace'], t['name']) not in {('UnityEngine', 'Transform'), ('UnityEngine', 'Behaviour')}:
            continue
        for mi in range(t['methodStart'], t['methodStart'] + t['method_count']):
            m = c.tables['methods'][mi]
            if m['name'] not in {'get_localToWorldMatrix_Injected', 'get_worldToLocalMatrix_Injected', 'get_isActiveAndEnabled'}:
                continue
            va = pe.q(engine_pointers + ((m['token'] & 0xffffff) - 1) * 8)
            boundary_methods.append({'methodIndex': mi, **m, 'typeDefinitionIndex': ti, 'declaringType': type_name(t),
                                     'nativeVA': f'0x{va:X}', 'nativeRva': f'0x{va-pe.base:X}'})
            boundary_ranges.append(pe.function(va))
    if len(boundary_methods) != 3 or any(f is None for f in boundary_ranges):
        raise ValueError('original engine boundary binding changed')
    boundary_owners = {f[0]: method for f, method in zip(boundary_ranges, boundary_methods)}
    for _ in range(8):
        boundary_decoded, _, boundary_helper = decode(pe, boundary_ranges, out / 'boundary', GAME / 'BepInEx/core/Iced.dll')
        extra = {}
        for job in boundary_decoded:
            method = boundary_owners[job['address']]
            entry = int(method['nativeVA'], 16)
            targets = [i['nearTarget'] for i in job['instructions'] if i['flow'] in ('ConditionalBranch', 'UnconditionalBranch')]
            last = job['instructions'][-1]
            if last['flow'] in ('Next', 'Call', 'IndirectCall', 'ConditionalBranch'):
                targets.append(last['address'] + last['length'])
            for target in targets:
                if entry <= target < entry + 0x500 and not any(a <= target < z for a, z, _ in boundary_ranges):
                    fragment = pe.function(target)
                    if fragment and fragment[0] == target:
                        extra[target] = fragment
                        boundary_owners[target] = method
        if not extra:
            break
        boundary_ranges.extend(extra.values())
    else:
        raise ValueError('engine boundary fragment traversal did not converge')
    dependency_bodies = []
    for job, f in zip(boundary_decoded, boundary_ranges):
        method = boundary_owners[job['address']]
        begin, end, unwind = f
        offset = pe.offset(begin, end - begin)
        raw = pe.data[offset:offset + end - begin]
        dependency_bodies.append({'method': method, 'va': f'0x{begin:X}', 'endExclusive': f'0x{end:X}',
                                  'fileOffset': offset, 'bytesHex': raw.hex(), 'sha256': hashlib.sha256(raw).hexdigest(),
                                  'instructions': job['instructions'], 'scope': 'Original registered boundary wrapper local unwind fragment; identifies the engine internal-call cache and lookup string, not the external implementation.'})
    internal_calls = []
    for name, va, cache in [('Behaviour.isActiveAndEnabled', 0x185C81780, 0x187600210),
                            ('Transform.localToWorldMatrix_Injected', 0x185C83AC8, 0x187600A30),
                            ('Transform.worldToLocalMatrix_Injected', 0x185C83A90, 0x187600A28)]:
        offset = pe.offset(va)
        end = pe.data.index(0, offset, offset + 200)
        internal_calls.append({'logicalMethod': name, 'lookupStringVA': f'0x{va:X}', 'cacheVA': f'0x{cache:X}',
                               'fileOffset': offset, 'bytesHex': pe.data[offset:end + 1].hex(),
                               'obfuscatedLookupString': pe.data[offset:end].decode('ascii')})
    dependencies = []
    dependency_tokens = {0x02000229, 0x0200025F, 0x02000261}
    for ti in range(image['typeStart'], image['typeStart'] + image['typeCount']):
        t = c.tables['typeDefinitions'][ti]
        if t['token'] not in dependency_tokens:
            continue
        offset_pointer = pe.q(c.reg_fields['fieldOffsets']['offset'] + ti * 8)
        fields = []
        for local, fi in enumerate(range(max(0, t['fieldStart']), t['fieldStart'] + t['field_count'])):
            field = c.tables['fields'][fi]
            fields.append({'fieldIndex': fi, **field, 'typeContract': c.describe_type(field['typeIndex']),
                           'nativeOffset': struct.unpack_from('<i', pe.data, pe.offset(offset_pointer) + local * 4)[0]})
        dependencies.append({'typeDefinitionIndex': ti, **t, 'declaringType': type_name(t), 'fields': fields,
                             'methods': [{'methodIndex': mi, **c.tables['methods'][mi], 'parameters': method_parameters(c.tables['parameters'], c.tables['methods'][mi])}
                                         for mi in range(t['methodStart'], t['methodStart'] + t['method_count'])]})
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
    for owner, instructions in owner_instructions.items():
        for instruction in instructions.values():
            flow = instruction['flow']
            if flow in ('ConditionalBranch', 'UnconditionalBranch') and instruction['nearTarget'] not in instructions:
                if flow != 'UnconditionalBranch' or instruction['nearTarget'] not in method_entries:
                    raise ValueError(f'unresolved native branch at {instruction["address"]:X}')
                tail_calls.append({'ownerEntryVA': owner, 'instructionVA': f'0x{instruction["address"]:X}', 'targetVA': f'0x{instruction["nearTarget"]:X}'})
            if flow in ('Next', 'Call', 'IndirectCall', 'ConditionalBranch') and instruction['address'] + instruction['length'] not in instructions:
                raise ValueError(f'unresolved native fallthrough at {instruction["address"]:X}')
    report = {'schemaVersion': 1, 'scope': 'Original RenderStack volume component declarations, complete registered native bodies, dependency layouts, metadata usage bindings and explicit direct tail calls; no target execution.',
              'binary': identity(binary), 'metadata': identity(metadata), 'registration': identity(registration),
              'readerInputs': [identity(Path(__file__)), identity(ROOT / 'tools/inspect_type_contracts.py'), identity(ROOT / 'tools/inspect_metadata107.py'), identity(ROOT / 'tools/inspect_registration.py'), identity(ROOT / 'tools/inspect_runtime_startup.py'), identity(header), identity(helper), identity(boundary_helper), identity(GAME / 'BepInEx/core/Iced.dll')],
              'assemblyImage': image, 'assemblyIdentity': c.assembly_identity(image), 'declarations': declarations,
              'methods': methods, 'nativeBodies': bodies, 'managedCallCandidates': bindings, 'genericCallCandidates': generic_helpers, 'metadataUsageSlots': list(usages.values()),
              'floatConstants': float_constants, 'tailCalls': tail_calls, 'dependencyBodies': dependency_bodies, 'dependencyDeclarations': dependencies,
              'engineBoundaryMethods': boundary_methods, 'engineInternalCalls': internal_calls,
              'runtimeHelperBoundaries': [{'va': '0x1805E48E0', 'role': 'IL2CPP runtime class-initialization helper; constructor tail call, inferred runtime infrastructure rather than an original managed declaration.'}],
              'limitations': ['Native instructions establish static behavior only.',
                             'Engine internal calls, Unity object truthiness, geometry creation, list mutation and base volume callbacks remain explicit dependency boundaries.',
                             'Injected matrix method identities come from original engine module registration and matching internal-call lookup/cache references; obfuscated lookup text is retained verbatim.']}
    path = ROOT / 'evidence/renderstack-volume-components-native.json'
    path.write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'output': str(path), 'types': len(declarations), 'methods': len(methods), 'nativeBodies': len(bodies)}))
    return report


if __name__ == '__main__':
    collect()

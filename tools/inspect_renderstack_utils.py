"""Read the RenderStack GPU copy-range and Halton utilities without execution.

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
NAMES = {'GpuCopyRangeBuilder', 'GpuCopyRange', 'HaltonSeq'}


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
    for ti in range(image['typeStart'], image['typeStart'] + image['typeCount']):
        t = c.tables['typeDefinitions'][ti]
        if t['namespace'] != 'RenderStackStructure.Utils' or t['name'] not in NAMES:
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
            slot = (m['token'] & 0xffffff) - 1
            if not 0 <= slot < module['methodPointerCount']:
                raise ValueError('method slot outside original module')
            va = pe.q(pointers + slot * 8)
            if not va:
                raise ValueError('selected nongeneric method missing native entry')
            item = {'methodIndex': mi, **m, 'typeDefinitionIndex': ti, 'declaringType': t['namespace'] + '.' + t['name'],
                    'originalToken': f"0x{m['token']:08X}", 'returnTypeContract': c.describe_type(m['returnType']),
                    'parameters': [{**p, 'typeContract': c.describe_type(p['typeIndex'])} for p in method_parameters(c.tables['parameters'], m)],
                    'nativeVA': f'0x{va:X}', 'nativeRva': f'0x{va-pe.base:X}',
                    'pointerFileOffset': pointers + slot * 8}
            tm.append(item)
            methods.append(item)
            groups.setdefault(va, []).append(item)
        declarations.append({'typeDefinitionIndex': ti, **t, 'fields': fields, 'methods': tm})
    if len(declarations) != 3 or len(methods) != 11:
        raise ValueError('unexpected selected utility declaration count')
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
    out = ROOT / 'out/renderstack-utils/native'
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
    report = {'schemaVersion': 1, 'scope': 'Static original RenderStack utility declarations and full selected native bodies; no target code executed.',
              'binary': identity(binary), 'metadata': identity(metadata), 'registration': identity(registration),
              'readerInputs': [identity(Path(__file__)), identity(header), identity(helper), identity(GAME / 'BepInEx/core/Iced.dll')],
              'assemblyImage': image, 'assemblyIdentity': c.assembly_identity(image), 'declarations': declarations,
              'methods': methods, 'nativeBodies': bodies, 'managedCallCandidates': bindings,
              'floatConstants': [{'va': '0x186A1F308', 'fileOffset': pe.offset(0x186A1F308, 4),
                                  'bytesHex': pe.data[pe.offset(0x186A1F308, 4):pe.offset(0x186A1F308, 4) + 4].hex(),
                                  'value': struct.unpack_from('<f', pe.data, pe.offset(0x186A1F308, 4))[0]}],
              'limitations': ['Native instructions establish static behavior only.',
                             'Allocation and runtime helper effects are interpreted from IL2CPP code patterns; allocation exhaustion is not tested.',
                             'HaltonSeq with positive index and radix one does not terminate; no artificial input guard is added.']}
    path = ROOT / 'evidence/renderstack-utils-native.json'
    path.write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'output': str(path), 'types': len(declarations), 'methods': len(methods), 'nativeBodies': len(bodies)}))
    return report


if __name__ == '__main__':
    collect()

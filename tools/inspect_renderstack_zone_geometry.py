"""Read original RenderStack zone geometry declarations and native bodies without execution.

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

ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
TYPE_TOKENS = {0x0200025F,0x02000260,0x02000261}
TOKENS = set(range(0x0600106F,0x06001076))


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
        raise ValueError('selected token set differs from original module: '+str([(t['name'],hex(t['token']),[hex(m['token']) for m in t['methods']]) for t in declarations]))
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
    out = ROOT / 'out/renderstack-zone-geometry/native'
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
    referenced_data={}
    usages={}
    for body in bodies:
        for instruction in body['instructions']:
            for match in re.finditer(r'\[([0-9A-Fa-f]{9})h\]',instruction['text']):
                va=int(match[1],16)
                try:offset=pe.offset(va,16)
                except ValueError:continue
                raw=pe.data[offset:offset+16]
                referenced_data[va]={'va':f'0x{va:X}','fileOffset':offset,'bytesHex':raw.hex(),'float32':list(struct.unpack('<ffff',raw))}
                encoded=pe.q(offset);kind=(encoded>>29)&7;index=(encoded&0x1fffffff)>>1
                if encoded>>32 or not encoded&1 or kind!=5:continue
                table=c.meta['sections']['stringLiterals'];data=c.meta['sections']['stringLiteralData']
                a,z=struct.unpack_from('<II',c.metadata,table['offset']+index*4)
                if not 0<=a<=z<=data['size']:continue
                usages[va]={'va':f'0x{va:X}','encoded':f'0x{encoded:X}','kind':kind,'index':index,
                    'literal':c.metadata[data['offset']+a:data['offset']+z].decode('utf-8')}
    dependency_ranges=[pe.function(0x18559E2F0),pe.function(0x180F83860)]
    if any(r is None for r in dependency_ranges):raise ValueError('dependency function range absent')
    dependency_decoded,_,_=decode(pe,dependency_ranges,out/'dependencies',GAME/'BepInEx/core/Iced.dll')
    dependencies=[]
    for job,(va,end,_) in zip(dependency_decoded,dependency_ranges):
        if va!=job['address']:raise ValueError('dependency decode order differs')
        offset=pe.offset(va,end-va);raw=pe.data[offset:offset+end-va]
        dependencies.append({'va':f'0x{va:X}','rva':f'0x{va-pe.base:X}','fileOffset':offset,
            'endExclusive':f'0x{end:X}','ownerEntryVA':f'0x{va:X}','bytesHex':raw.hex(),
            'sha256':hashlib.sha256(raw).hexdigest(),'instructions':job['instructions'],
            'identity':('metadata-bound Unity.Mathematics.math.determinant(float4x4)' if va==0x18559E2F0 else 'Observed float->double square-root helper; normal path SQRTSD then float conversion, negative path delegated to external helper')})
    validate_fragments(dependencies)
    report = {'schemaVersion': 1, 'scope': 'Static original RenderStack zone geometry declarations and full selected native bodies; no target code executed.',
              'binary': identity(binary), 'metadata': identity(metadata), 'registration': identity(registration),
              'readerInputs': [identity(Path(__file__)), identity(ROOT / 'tools/inspect_renderstack_volumes.py'), identity(header), identity(helper), identity(GAME / 'BepInEx/core/Iced.dll')] + [identity(ROOT/'tools'/name) for name in ['inspect_buffers_recovery.py','inspect_pool_tools_behavior.py','inspect_runtime_startup.py','inspect_type_contracts.py','inspect_metadata107.py','inspect_registration.py']],
              'assemblyImage': image, 'assemblyIdentity': c.assembly_identity(image), 'declarations': declarations,
              'methods': methods, 'nativeBodies': bodies, 'managedCallCandidates': bindings, 'dependencyNativeBodies': dependencies,'referencedData':list(referenced_data.values()),'metadataUsageSlots':list(usages.values()),
              'limitations': ['Native instructions establish static behavior only; target code was not executed.', 'Only selected original nongeneric entries are retained.']}
    path = ROOT / 'evidence/renderstack-zone-geometry-native.json'
    path.write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'output': str(path), 'types': len(declarations), 'methods': len(methods), 'nativeBodies': len(bodies)}))
    return report


if __name__ == '__main__':
    collect()

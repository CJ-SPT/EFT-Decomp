"""Rebind original image-effect/native identities and verify the actual C# source."""
import copy
import hashlib
import json
from pathlib import Path
import re
import struct
import subprocess

from inspect_buffers_recovery import identity
from inspect_renderstack_leaf_accessors import source_fields
from inspect_renderstack_image_effects import collect, validate_fragments, bind_icall_caches
from inspect_renderstack_image_effects_eh import validate_fragments as validate_eh
from inspect_renderstack_image_effects_source import BODIES, INITIALIZERS, SOURCES, NATIVE, PROOF
from recover_renderstack_volumes import member_body, normalized

ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
PROJECT = 'tools/verify-renderstack-image-effects/VerifyRenderStackImageEffects.csproj'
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


def contracts(out, native):
    template = ROOT / 'tools/read_global_events_contracts.ps1'
    text = template.read_text(encoding='utf-8-sig')
    types = [t['namespace'] + '.' + t['name'] for t in native['declarations']]
    before = 'types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    after = "types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -in @(" + ','.join("'" + n + "'" for n in types) + ') } | ForEach-Object {'
    if text.count(before) != 1:
        raise ValueError('Cecil type selection template differs')
    text = text.replace(before, after)
    annotation = "($_.CustomAttributes | Where-Object { $_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute' } | ForEach-Object { $_.Fields | Where-Object Name -eq 'Token' | ForEach-Object { $_.Argument.Value } })"
    before = "signature=$_.FullName;token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());"
    if text.count(before) != 1:
        raise ValueError('Cecil method template differs')
    text = text.replace(before, 'signature=$_.FullName;annotationToken=' + annotation + ";token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());")
    before = "name=$t.FullName;token=('0x{0:X8}' -f $t.MetadataToken.ToUInt32());"
    if text.count(before) != 1:
        raise ValueError('Cecil type annotation template differs')
    text = text.replace(before, 'name=$t.FullName;annotationToken=' + annotation.replace('$_.CustomAttributes', '$t.CustomAttributes') + ";token=('0x{0:X8}' -f $t.MetadataToken.ToUInt32());")
    for category in ['Field', 'Property']:
        before = '[ordered]@{name=$_.Name;type=$_.' + category + 'Type.FullName;flags='
        if text.count(before) != 1:
            raise ValueError('Cecil field/property annotation template differs')
        text = text.replace(before, '[ordered]@{annotationToken=' + annotation + ';name=$_.Name;type=$_.' + category + 'Type.FullName;flags=')
    before = 'implementationFlags=[int]$_.ImplAttributes;parameters='
    if text.count(before) != 1:
        raise ValueError('Cecil method return contract template differs')
    text = text.replace(before, 'implementationFlags=[int]$_.ImplAttributes;returnFlags=[int]$_.MethodReturnType.Attributes;returnAttributes=(Attrs $_.MethodReturnType);parameters=')
    helper = out / 'read-contracts.ps1'
    helper.write_text(text, encoding='utf-8', newline='\n')
    retained = out / 'contracts.json'
    assembly = ROOT / 'out/managed/VerifyRenderStackImageEffects/Release/net9.0/GameAssembly.RenderStackImageEffects.Verification.dll'
    run(['pwsh', '-NoProfile', '-File', str(helper), '-CecilPath', str(GAME / 'SPT_Runtime/Mono.Cecil.dll'),
        '-OriginalPath', str(GAME / 'IL2CPP Dump/DummyDll/RenderStack.dll'), '-RecoveredPath', str(assembly), '-OutputPath', str(retained)], out / 'contracts.log')
    original, recovered = json.loads(retained.read_text(encoding='utf-8-sig'))
    untouched = copy.deepcopy(original)
    compare_contracts(original, recovered, native)
    if len(original['types']) != 4 or sum(len(t['methods']) for t in original['types']) != 28 or sum(len(t['fields']) for t in original['types']) != 14:
        raise ValueError('independent logical declaration counts differ')
    return untouched, recovered, {'status': 'passed', 'types': 4, 'methods': 28, 'fields': 14,
        'retainedContracts': identity(retained), 'derivedReader': identity(helper), 'template': identity(template),
        'originalAssembly': identity(GAME / 'IL2CPP Dump/DummyDll/RenderStack.dll'), 'cecil': identity(GAME / 'SPT_Runtime/Mono.Cecil.dll'),
        'verifierAssembly': identity(assembly), 'exactFieldNameAliases': ALIASES,
        'scope': 'Independent complete logical type/base/interface/field/property/method contracts, return/parameter flags and attributes, defaults and constraints. Original per-declaration type/method/field/property TokenAttributes are bound to complete native owner/name/type/signature/flags/accessor identities; physical compiler tokens and method IL are excluded from shape. Every comparison uses fresh raw original/recovered copies and always checks exact ordered implicit-cctor IL.',
        'normalization': 'Only four exact illegal compiler backing-field identifier representations are mapped. Only ProfilerMarkers .cctor may omit its original method TokenAttribute after exact owner/signature/BeforeFieldInit and generated IL checks. No flag/default/attribute omission or masking.'}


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


def main():
    out = ROOT / 'out/renderstack-image-effects/final'
    out.mkdir(parents=True, exist_ok=True)
    header = Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    names = ['inspect_renderstack_image_effects.py', 'inspect_renderstack_image_effects_eh.py', 'inspect_renderstack_image_effects_source.py',
        'inspect_buffers_recovery.py', 'inspect_pool_tools_behavior.py', 'inspect_runtime_startup.py', 'inspect_type_contracts.py',
        'inspect_metadata107.py', 'inspect_registration.py', 'inspect_renderstack_constant_buffer_dependencies.py',
        'inspect_renderstack_leaf_accessors.py', 'inspect_simple_methods.py', 'recover_renderstack_volumes.py',
        'read_global_events_contracts.ps1', 'Prepare-AnimationReferences.ps1']
    inputs = [Path(__file__), ROOT / 'Directory.Build.props', ROOT / 'src/RenderStack/.type-reference-map.json', ROOT / 'evidence/registration-feasibility.json',
        GAME / 'GameAssembly.dll', GAME / 'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat', GAME / 'IL2CPP Dump/DummyDll/RenderStack.dll',
        GAME / 'SPT_Runtime/Mono.Cecil.dll', GAME / 'BepInEx/core/Iced.dll', header, header.parent / 'vm/GlobalMetadata.cpp',
        header.parent / 'il2cpp-class-internals.h', header.parent / 'il2cpp-metadata.h']
    inputs += [ROOT / 'tools' / name for name in names]
    inputs += [ROOT / 'src/RenderStack' / path for path in list(SOURCES.values()) + ['RenderStackStructure/Core/RenderResult.cs']]
    inputs += [p for p in (ROOT / 'tools/verify-renderstack-image-effects').glob('*') if p.is_file()]
    inputs += [GAME / 'IL2CPP Dump/DummyDll' / (name + '.dll') for name in ['Il2CppDummyDll', 'UnityEngine.CoreModule', 'UnityEngine.AnimationModule']]
    inputs += [ROOT / 'out/animation-reference-inputs' / (name + '.dll') for name in ['Il2CppDummyDll', 'UnityEngine.CoreModule', 'UnityEngine.AnimationModule']]
    inputs += [ROOT / 'out/animation-reference-inputs/reference-provenance.json']
    before = [identity(p) for p in dict.fromkeys(p.resolve() for p in inputs)]
    native = collect()
    native_identity = identity(ROOT / NATIVE)
    if native['summary'] != {'types': 4, 'methods': 28, 'fields': 14, 'genericMappings': 0, 'nativeEntryBodies': 24, 'nativeFragmentRanges': 31}:
        raise ValueError('original declaration/native range inventory differs')
    generated = [identity(Path(native[k]['path'])) for k in ['retainedNativeAnalysis', 'retainedSupportAnalysis', 'retainedCallBindings']] + native['readerInputs']
    generated += [record['decoderHelper'] for record in native['exceptionHandling']]
    pe, bodies = check_native(native)
    texts = {name: (ROOT / 'src/RenderStack' / path).read_text() for name, path in SOURCES.items()}
    validate_source(texts, native)
    runs = []
    for config in ['Release', 'Debug']:
        log = out / (config + '.log')
        result = run(['dotnet', 'run', '--project', PROJECT, '-c', config], log)
        match = re.search(r'^RENDERSTACK_IMAGE_EFFECTS_OK checks=(\d+)$', result, re.M)
        if not match:
            raise ValueError('actual source verification marker missing')
        runs.append({'configuration': config, 'checks': int(match[1]), 'status': 'passed', 'log': identity(log)})
    original, recovered, contract = contracts(out, native)
    guards = mutations(texts, native, pe, bodies, original, recovered)
    methods = []
    for t in native['declarations']:
        for m in t['methods']:
            rid = m['token'] & 0xffffff
            if rid not in BODIES and rid != 0x1293:
                continue
            ranges = [{k: b[k] for k in ['va', 'rva', 'fileOffset', 'endExclusive', 'sha256', 'ownerEntryVA']} for b in bodies if any(x['methodDefinitionIndex'] == m['methodIndex'] for x in b['mappings'])]
            if not ranges:
                raise ValueError('original selected body has no native entry')
            token = f"0x{m['token']:08X}"
            methods.append({'originalToken': token, 'dummyToken': token, 'typeDefinitionIndex': t['typeDefinitionIndex'], 'methodIndex': m['methodIndex'],
                'declaringType': t['namespace'] + '.' + t['name'], 'method': m['name'], 'sourceFile': SOURCES[t['name']],
                'nativeRvas': sorted({b['rva'] for b in ranges}), 'nativeBodies': ranges, 'status': 'managed-verified',
                'sourceRepresentation': 'Original attributed body.' if rid != 0x1293 else 'Exact implicit static dictionary initializer preserves original BeforeFieldInit; generated IL independently checked.'})
    if len(methods) != 20:
        raise ValueError('new method count differs')
    for row in before + generated + [native_identity, contract['retainedContracts'], contract['derivedReader'], contract['verifierAssembly']]:
        if identity(Path(row['path']))['sha256'] != row['sha256']:
            raise ValueError('permanent/generated input changed during verification: ' + row['path'])
    check_native(native)
    report = {'schemaVersion': 1, 'assembly': 'RenderStack', 'status': 'managed-verified',
        'scope': '20 new native-backed image-effect/context/profiler/default-interface bodies, four retained leaves, three complete concrete types and independent full logical contracts for four selected types. No native/client/GPU execution.',
        'binary': native['binary'], 'metadata': native['metadata'], 'nativeEvidence': native_identity, 'proofTool': identity(Path(__file__)),
        'methods': methods, 'sourceFiles': [{'sourceFile': path, 'sha256': identity(ROOT / 'src/RenderStack' / path)['sha256']} for path in SOURCES.values()],
        'reviewedTypes': [{'declaringType': t['namespace'] + '.' + t['name'], 'typeDefinitionIndex': t['typeDefinitionIndex'], 'originalTypeToken': f"0x{t['token']:08X}",
            'sourceFile': SOURCES[t['name']], 'fieldCount': t['field_count'], 'methodCount': t['method_count'], 'wholeTypeReimplemented': True, 'wholeAssemblyReimplemented': False} for t in native['declarations'] if t['name'] != 'IImageEffect'],
        'counts': {'newMethods': 20, 'priorReviewedLeaves': 4, 'abstractDeclarations': 4, 'completeTypes': 3, 'logicalMethods': 28, 'fields': 14, 'nativeEntryBodies': 24, 'nativeFragments': 31, 'ehClosures': 4, 'icallKeys': 3},
        'contractComparison': contract, 'mutationGuards': guards, 'managedVerification': {'project': PROJECT, 'runs': runs, 'sourceInputs': before,
            'fixtureBoundary': 'Actual ImageEffects, ImageEffectContext, ProfilerMarkers, IImageEffect and RenderResult sources execute. FeatureContext/TargetPool/InjectionPoint and RenderStackUtils lifetime ref callback remain explicit recording boundaries. Engine camera/texture/descriptor/command-buffer/profiler methods record ordered calls and injectable failures; no rendering occurs.'},
        'generatedInputsRechecked': generated,
        'inputConsistency': 'All permanent source/project/fixture/publisher/reader/header/PE/metadata/registration/original DummyDLL/Cecil/Iced/Prepare/annotation inputs are snapshotted before native collection and rehashed after managed/contract/negative controls. Every retained native body/helper/wrapper/cache key and FH4 metadata/funclet range and original module slot is rebound before and after verification.',
        'reviewDecisions': ['Render snapshots both texture fields before Clear; preliminary enabled enumeration short-circuits, then render enumeration rechecks enabled. Only numeric Skip1 avoids swapping; other values swap. Sample end is after callback rather than finally; exception cleanup is enumerator-only.',
            'Both old textures are released before descriptor lookup; replacement1 then replacement2 publish after each name setter. Both publish before first Create; Create false results are ignored. Notify obtains its size from a second descriptor after complete recreation.',
            'Get uses requestedType.IsAssignableFrom(effect.GetType()) in an index loop and caches first result including null with Add. Add appends before clearing the type cache. Profiler marker cache uses Type.FullName and Type keys and Add after marker construction, preserving duplicate/reentrant failure.',
            'Original FH4 catches retain native Il2CppExceptionWrapper and native thread-abort routing plus exact list-enumerator cleanup. Managed foreach supplies observed enumeration cleanup; no sample balancing or resource rollback is invented.'],
        'limitations': ['No original native, Unity, profiler backend, renderer, client or GPU code executes; engine validation/device/lifetime/ABI equivalence is not established.',
            'FeatureContext integration is a separate maintained check once sibling source is stable; the focused context fixture establishes caller boundary/order, not context implementation.',
            'Original AOT collection/comparer internals, arbitrary concurrent mutation, host exception formatting and native thread-abort routing are not claimed equivalent to host .NET implementations.',
            'Shader/effect-specific implementations and full renderer orchestration remain outside this slice.']}
    (ROOT / PROOF).write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8', newline='\n')
    print(json.dumps({'output': PROOF, 'newMethods': len(methods), 'checks': runs[0]['checks'], 'guards': len(guards['guards']), 'status': 'passed'}))


if __name__ == '__main__':
    main()

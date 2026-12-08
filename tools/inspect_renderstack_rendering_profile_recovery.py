"""Rebind original rendering-profile/native identities and verify the actual C# source."""
import copy
import hashlib
import json
from pathlib import Path
import re
import struct
import subprocess

from inspect_buffers_recovery import identity
from inspect_renderstack_leaf_accessors import source_fields
from inspect_renderstack_rendering_profile import collect, validate_fragments, bind_icall_caches
from inspect_renderstack_rendering_profile_source import BODIES, INITIALIZERS, SOURCES, NATIVE, PROOF, LEAVES
from recover_renderstack_volumes import member_body, normalized

ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
PROJECT = 'tools/verify-renderstack-rendering-profile/VerifyRenderStackRenderingProfile.csproj'
ALIASES = {}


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
            if not annotation:
                raise ValueError('original method TokenAttribute absent')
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


def check_ctor_order(recovered):
    expected = {
        'RenderStackStructure.Data.Profile': ['ldarg.0', 'call System.Void UnityEngine.ScriptableObject::.ctor()', 'ret'],
        'RenderStackStructure.Data.CameraOutputSettingsPair': ['ldarg.0', 'call System.Void System.Object::.ctor()', 'ret'],
        'RenderStackStructure.Data.ImageEffectProfileBase': ['ldarg.0', 'ldc.i4.1', 'stfld System.Boolean RenderStackStructure.Data.ImageEffectProfileBase::_isEnabled', 'ldarg.0', 'call System.Void UnityEngine.ScriptableObject::.ctor()', 'ret'],
    }
    for t in recovered['types']:
        ctor = next(m for m in t['methods'] if '::.ctor(' in m['signature'])
        operations = [re.sub(r'^IL_[0-9a-fA-F]+: ', '', line) for line in ctor['body']]
        if operations != expected[t['name']]:
            raise ValueError('exact selected constructor field/base-call order differs')


def compare_contracts(original, recovered, native):
    original = copy.deepcopy(original)
    recovered = copy.deepcopy(recovered)
    check_ctor_order(recovered)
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
    before = 'genericParameters=(Generics $t);attributes=(Attrs $t)'
    if text.count(before) != 1:
        raise ValueError('Cecil layout template differs')
    text = text.replace(before, 'packingSize=[int]$t.PackingSize;classSize=[int]$t.ClassSize;' + before)
    helper = out / 'read-contracts.ps1'
    helper.write_text(text, encoding='utf-8', newline='\n')
    retained = out / 'contracts.json'
    assembly = ROOT / 'out/managed/VerifyRenderStackRenderingProfile/Release/net9.0/GameAssembly.RenderStackRenderingProfile.Verification.dll'
    run(['pwsh', '-NoProfile', '-File', str(helper), '-CecilPath', str(GAME / 'SPT_Runtime/Mono.Cecil.dll'),
        '-OriginalPath', str(GAME / 'IL2CPP Dump/DummyDll/RenderStack.dll'), '-RecoveredPath', str(assembly), '-OutputPath', str(retained)], out / 'contracts.log')
    original, recovered = json.loads(retained.read_text(encoding='utf-8-sig'))
    check_ctor_order(recovered)
    untouched = copy.deepcopy(original)
    compare_contracts(original, recovered, native)
    if len(original['types']) != 3 or sum(len(t['methods']) for t in original['types']) != 26 or sum(len(t['fields']) for t in original['types']) != 11:
        raise ValueError('independent logical declaration counts differ')
    return untouched, recovered, {'status': 'passed', 'types': 3, 'methods': 26, 'fields': 11,
        'retainedContracts': identity(retained), 'derivedReader': identity(helper), 'template': identity(template),
        'originalAssembly': identity(GAME / 'IL2CPP Dump/DummyDll/RenderStack.dll'), 'cecil': identity(GAME / 'SPT_Runtime/Mono.Cecil.dll'),
        'verifierAssembly': identity(assembly), 'exactFieldNameAliases': ALIASES,
        'scope': 'Independent complete logical type/base/interface/field/property/method contracts, return/parameter flags and attributes, defaults and constraints. Original per-declaration type/method/field/property TokenAttributes are bound to complete native owner/name/type/signature/flags/accessor identities; physical compiler tokens and method IL are excluded from shape. Every comparison uses fresh raw original/recovered copies.',
        'normalization': 'No declaration aliases, missing token exceptions, flag/default masks or attribute omissions. Constructor IL order is independently checked against the original observed fields/base-call order.'}


def validate_source(texts, native):
    for rid, (name, expected) in BODIES.items():
        _, start, end = member_body(texts[name], 0x06000000 | rid)
        lines = texts[name][start + 1:end - 1].strip().splitlines()
        comments = [f'// Reimplemented token=0x{0x06000000 | rid:08X}; original native variants in {NATIVE}.', '// Evidence: ' + PROOF + '.']
        if [line.strip() for line in lines[:2]] != comments or normalized('\n'.join(lines[2:])) != normalized(expected):
            raise ValueError('reviewed native-backed source body changed')
    for name, mapping in INITIALIZERS.items():
        for expected in mapping.values():
            if normalized(expected) not in normalized(texts[name]):
                raise ValueError('native field initialization changed')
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
    binary = Path(native['binary']['path']).read_bytes()
    metadata = Path(native['metadata']['path']).read_bytes()
    if hashlib.sha256(binary).hexdigest() != native['binary']['sha256'] or hashlib.sha256(metadata).hexdigest() != native['metadata']['sha256']:
        raise ValueError('original native/metadata identities differ')
    retained = {}
    for key in ['retainedNativeAnalysis', 'retainedSupportAnalysis', 'retainedCallBindings', 'retainedExceptionAnalysis']:
        row = native[key]
        if identity(Path(row['path']))['sha256'] != row['sha256']:
            raise ValueError('retained original analysis identity differs')
        retained[key] = json.loads(Path(row['path']).read_text())
    bodies = retained['retainedNativeAnalysis']
    support = retained['retainedSupportAnalysis']
    validate_fragments(bodies, {int(r['targetVA'], 16) for r in native['externalTailTransfers']})
    validate_fragments(support)
    raw_count = 0
    for row in bodies + support + [native['noNormalReturnHelper']]:
        raw_range(binary, row)
        raw_count += 1
    for t in native['declarations']:
        row = t['fieldOffsetTableEvidence']
        raw_range(binary, row)
        raw = bytes.fromhex(row['registrationPointerBytesHex'])
        if binary[row['registrationPointerFileOffset']:row['registrationPointerFileOffset'] + len(raw)] != raw:
            raise ValueError('original field-offset registration pointer changed')
        values = bytes.fromhex(row['bytesHex'])
        for i, f in enumerate(t['fields']):
            if struct.unpack_from('<i', values, i * 4)[0] != f['nativeOffset']:
                raise ValueError('native declared field offset does not match retained table')
        raw_count += 2
    for b in bodies:
        for m in b['mappings']:
            if 'pointerFileOffset' not in m or struct.unpack_from('<Q', binary, m['pointerFileOffset'])[0] != int(m['nativeVA'], 16):
                raise ValueError('original selected module method pointer changed')
    for r in native['nativeContainers']:
        if 'unwindBytesHex' in r:
            raw = bytes.fromhex(r['unwindBytesHex'])
            if binary[r['unwindFileOffset']:r['unwindFileOffset'] + len(raw)] != raw:
                raise ValueError('original selected unwind bytes changed')
            raw_count += 1
    if native['exceptionContracts'] or retained['retainedExceptionAnalysis'] or native['parameterDefaults'] or native['selectedDataConstants'] or native['engineEnumLiterals'] or native['internalCallBindings']['keys']:
        raise ValueError('selected original EH/default/scalar/enum/ICALL inventory differs')
    if bind_icall_caches(bodies, native['internalCallBindings']) != native['internalCallCacheBindings']:
        raise ValueError('unexpected selected ICALL cache binding')
    if {m['methodIndex'] for t in native['declarations'] for m in t['methods'] if m['genericContainerIndex'] >= 0}:
        raise ValueError('unexpected selected original generic declaration')
    constructor_bindings = []
    for row in native['metadataUsageSlots']:
        raw_range(binary, row)
        raw_count += 1
    for expected in ['FeatureProfileBase', 'ImageEffectProfileBase']:
        matches = [r for r in native['metadataUsageSlots'] if r.get('method', {}).get('type') == 'List`1' and r['method']['method'] == '.ctor'
            and len(r['classArguments']) == 1 and r['classArguments'][0].get('name') == expected
            and r['classArguments'][0].get('namespace') == 'RenderStackStructure.Data']
        if not matches:
            raise ValueError('selected original closed list-constructor binding absent')
        for match in matches:
            generic = [r for r in retained['retainedCallBindings']['generic'] if r['methodIndex'] == match['method']['methodIndex'] and r['va'] == '0x183525200'
                and len(r['classArguments']) == 1 and r['classArguments'][0].get('name') == '__Canon']
            if not generic:
                raise ValueError('closed list constructor lacks original canonical generic method pointer')
            constructor_bindings.append({'closedOriginalMetadataUsage': match, 'canonicalOriginalGenericEntries': generic})
    app = next(m for t in native['declarations'] for m in t['methods'] if m['token'] == 0x06001871)
    instructions = [i for b in bodies if any(m['methodDefinitionIndex'] == app['methodIndex'] for m in b['mappings']) for i in b['instructions']]
    if len(instructions) != 3 or [i['text'] for i in instructions[:2]] != ['xor edx,edx', 'mov byte ptr [rcx+20h],1'] or instructions[2]['nearTarget'] != 0x185507030:
        raise ValueError('original enabled-field-before-base constructor witness differs')
    api = next((x for x in native['managedCallCandidates'] if x['va'] == '0x185507030'), None)
    if not api or not any(c['type'] == 'UnityEngine.ScriptableObject' and c['method'] == '.ctor' for c in api['candidates']):
        raise ValueError('original external ScriptableObject constructor identity differs')
    return binary, bodies, raw_count, constructor_bindings


def guards(texts, native, binary, bodies, original, recovered):
    results = []
    def reject(label, action):
        try:
            action()
        except (ValueError, KeyError, IndexError, TypeError):
            results.append({'mutation': label, 'status': 'rejected'})
            return
        raise ValueError('guard accepted mutation: ' + label)
    changed = dict(texts)
    changed['Profile'] = changed['Profile'].replace('_features = new List<FeatureProfileBase>(features);', '_features.Clear();')
    reject('replacement constructor/publication behavior', lambda: validate_source(changed, native))
    changed = dict(texts)
    changed['ImageEffectProfileBase'] = changed['ImageEffectProfileBase'].replace('_isEnabled = true;', '_isEnabled = false;')
    reject('serialized enabled initializer', lambda: validate_source(changed, native))
    changed = dict(texts)
    changed['Profile'] = changed['Profile'].replace('0x400187C', 'SWAP').replace('0x400187D', '0x400187C').replace('SWAP', '0x400187D')
    reject('source field token/identifier association', lambda: validate_source(changed, native))
    changed = dict(texts)
    changed['Profile'] = changed['Profile'].replace('Offset = "0x30"', 'Offset = "0x38"')
    reject('source/native field offset', lambda: validate_source(changed, native))
    changed = copy.deepcopy(recovered)
    changed['types'][0]['flags'] ^= 0x100000
    reject('BeforeFieldInit flags', lambda: compare_contracts(original, changed, native))
    changed = copy.deepcopy(recovered)
    changed['types'][0]['packingSize'] = 4
    reject('original type layout contract', lambda: compare_contracts(original, changed, native))
    def selected(record, name):
        return next(t for t in record['types'] if t['name'].endswith('.' + name))
    changed = copy.deepcopy(original)
    methods = selected(changed, 'Profile')['methods']
    methods[0]['annotationToken'], methods[1]['annotationToken'] = methods[1]['annotationToken'], methods[0]['annotationToken']
    reject('independent original method annotations', lambda: compare_contracts(changed, recovered, native))
    changed = copy.deepcopy(original)
    fields = selected(changed, 'Profile')['fields']
    fields[0]['annotationToken'], fields[1]['annotationToken'] = fields[1]['annotationToken'], fields[0]['annotationToken']
    reject('independent original field annotations', lambda: compare_contracts(changed, recovered, native))
    changed = copy.deepcopy(original)
    props = selected(changed, 'Profile')['properties']
    props[0]['annotationToken'], props[1]['annotationToken'] = props[1]['annotationToken'], props[0]['annotationToken']
    reject('independent original property annotations', lambda: compare_contracts(changed, recovered, native))
    changed = copy.deepcopy(original)
    changed['types'][0]['annotationToken'], changed['types'][1]['annotationToken'] = changed['types'][1]['annotationToken'], changed['types'][0]['annotationToken']
    reject('independent original type annotations', lambda: compare_contracts(changed, recovered, native))
    changed = copy.deepcopy(native)
    next(m for t in changed['declarations'] for m in t['methods'] if m['token'] == 0x0600187F)['parameters'][0]['typeContract']['attrs'] = '0x0010'
    reject('native parameter flags', lambda: compare_contracts(original, recovered, changed))
    changed = copy.deepcopy(native)
    next(m for t in changed['declarations'] for m in t['methods'] if m['token'] == 0x06001872)['returnTypeContract']['arguments'][0]['name'] = 'CameraType'
    reject('native return generic argument', lambda: compare_contracts(original, recovered, changed))
    changed = copy.deepcopy(native)
    next(p for t in changed['declarations'] for p in t['properties'] if p['token'] == 0x17000908)['getterToken'] = 0x06001873
    reject('native property accessor association', lambda: compare_contracts(original, recovered, changed))
    changed = copy.deepcopy(recovered)
    next(m for m in selected(changed, 'Profile')['methods'] if '::AddFeature(' in m['signature'])['flags'] ^= 1
    reject('method visibility flags', lambda: compare_contracts(original, changed, native))
    changed = copy.deepcopy(recovered)
    next(m for m in selected(changed, 'Profile')['methods'] if '::AddFeature(' in m['signature'])['implementationFlags'] ^= 1
    reject('method implementation flags', lambda: compare_contracts(original, changed, native))
    changed = copy.deepcopy(recovered)
    next(m for m in selected(changed, 'Profile')['methods'] if '::AddFeature(' in m['signature'])['returnAttributes'].append('unexpected')
    reject('return attributes', lambda: compare_contracts(original, changed, native))
    changed = copy.deepcopy(recovered)
    ctor = next(m for m in selected(changed, 'ImageEffectProfileBase')['methods'] if '::.ctor(' in m['signature'])
    ctor['body'][1] = ctor['body'][1].replace('ldc.i4.1', 'ldc.i4.0')
    reject('exact bool-before-base constructor IL', lambda: compare_contracts(original, changed, native))
    changed = copy.deepcopy(recovered)
    ctor = next(m for m in selected(changed, 'Profile')['methods'] if '::.ctor(' in m['signature'])
    ctor['body'].insert(1, 'IL_0001: nop')
    reject('no invented serialized-list constructor initialization', lambda: compare_contracts(original, changed, native))
    changed = copy.deepcopy(bodies)
    next(b for b in changed if len(b['instructions']) > 1)['instructions'].pop(0)
    reject('native CFG entry truncation', lambda: validate_fragments(changed, {int(r['targetVA'], 16) for r in native['externalTailTransfers']}))
    changed = copy.deepcopy(bodies[0])
    changed['bytesHex'] = '00' + changed['bytesHex'][2:]
    reject('native raw bytes', lambda: raw_range(binary, changed))
    return {'status': 'passed', 'guards': results}


def main():
    out = ROOT / 'out/renderstack-rendering-profile/final'
    out.mkdir(parents=True, exist_ok=True)
    header = Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp\il2cpp-blob.h')
    tools = ['inspect_renderstack_rendering_profile.py', 'inspect_renderstack_rendering_profile_source.py',
        'inspect_buffers_recovery.py', 'inspect_pool_tools_behavior.py', 'inspect_runtime_startup.py', 'inspect_type_contracts.py',
        'inspect_metadata107.py', 'inspect_registration.py', 'inspect_renderstack_constant_buffer_dependencies.py',
        'inspect_renderstack_camera_resources_dependencies.py', 'inspect_renderstack_camera_renderer_eh.py',
        'inspect_renderstack_leaf_accessors.py', 'inspect_simple_methods.py', 'recover_renderstack_volumes.py',
        'read_global_events_contracts.ps1', 'Prepare-AnimationReferences.ps1']
    inputs = [Path(__file__), ROOT / 'Directory.Build.props', ROOT / 'src/RenderStack/.type-reference-map.json',
        ROOT / 'evidence/registration-feasibility.json', GAME / 'GameAssembly.dll', GAME / 'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',
        GAME / 'IL2CPP Dump/DummyDll/RenderStack.dll', GAME / 'SPT_Runtime/Mono.Cecil.dll', GAME / 'BepInEx/core/Iced.dll',
        header, header.parent / 'vm/GlobalMetadata.cpp', header.parent / 'il2cpp-class-internals.h', header.parent / 'il2cpp-metadata.h']
    inputs += [ROOT / 'tools' / name for name in tools]
    inputs += [ROOT / 'src/RenderStack' / path for path in SOURCES.values()]
    inputs += [p for p in (ROOT / 'tools/verify-renderstack-rendering-profile').glob('*') if p.is_file()]
    inputs += [GAME / 'IL2CPP Dump/DummyDll' / (name + '.dll') for name in ['Il2CppDummyDll', 'UnityEngine.CoreModule', 'UnityEngine.AnimationModule']]
    inputs += [ROOT / 'out/animation-reference-inputs' / (name + '.dll') for name in ['Il2CppDummyDll', 'UnityEngine.CoreModule', 'UnityEngine.AnimationModule']]
    inputs += [ROOT / 'out/animation-reference-inputs/reference-provenance.json']
    before = [identity(p) for p in dict.fromkeys(p.resolve() for p in inputs)]
    native = collect()
    native_identity = identity(ROOT / NATIVE)
    if native['summary'] != {'types': 3, 'methods': 26, 'fields': 11, 'genericMappings': 0, 'nativeEntryBodies': 20, 'nativeFragmentRanges': 26}:
        raise ValueError('selected original declaration/native entry inventory differs')
    generated = [identity(Path(native[k]['path'])) for k in ['retainedNativeAnalysis', 'retainedSupportAnalysis', 'retainedCallBindings', 'retainedExceptionAnalysis']] + native['readerInputs']
    binary, bodies, raw_count, list_bindings = check_native(native)
    texts = {name: (ROOT / 'src/RenderStack' / path).read_text() for name, path in SOURCES.items()}
    validate_source(texts, native)
    runs = []
    for config in ['Release', 'Debug']:
        log = out / (config + '.log')
        output = run(['dotnet', 'run', '--project', PROJECT, '-c', config], log)
        marker = re.search(r'^RENDERSTACK_RENDERING_PROFILE_OK checks=(\d+)$', output, re.M)
        if not marker or re.search(r'\bwarning [A-Z]+\d+:', output):
            raise ValueError('focused actual-source verifier missing/warnings')
        runs.append({'configuration': config, 'status': 'passed', 'checks': int(marker[1]), 'log': identity(log)})
    original, recovered, contract = contracts(out, native)
    negative = guards(texts, native, binary, bodies, original, recovered)
    records = []
    reviewed = []
    for t in native['declarations']:
        for m in t['methods']:
            rid = m['token'] & 0xffffff
            if rid not in BODIES:
                continue
            ranges = [{k: b[k] for k in ['va', 'rva', 'fileOffset', 'endExclusive', 'sha256', 'ownerEntryVA']} for b in bodies if any(x['methodDefinitionIndex'] == m['methodIndex'] for x in b['mappings'])]
            if not ranges:
                raise ValueError('new selected method has no original native entry')
            token = f"0x{m['token']:08X}"
            records.append({'originalToken': token, 'dummyToken': token, 'declaringType': t['namespace'] + '.' + t['name'], 'method': m['name'],
                'typeDefinitionIndex': t['typeDefinitionIndex'], 'methodIndex': m['methodIndex'], 'sourceFile': SOURCES[t['name']],
                'nativeRvas': sorted({r['rva'] for r in ranges}), 'nativeBodies': ranges, 'body': BODIES[rid][1], 'status': 'managed-verified'})
        if t['name'] != 'ImageEffectProfileBase':
            reviewed.append({'declaringType': t['namespace'] + '.' + t['name'], 'typeDefinitionIndex': t['typeDefinitionIndex'],
                'originalTypeToken': f"0x{t['token']:08X}", 'sourceFile': SOURCES[t['name']], 'fieldCount': t['field_count'],
                'methodCount': t['method_count'], 'wholeTypeReimplemented': True, 'wholeAssemblyReimplemented': False})
    if len(records) != 16 or len(reviewed) != 2:
        raise ValueError('coverage promotion counts differ')
    for item in before + generated + [native_identity, contract['retainedContracts'], contract['derivedReader'], contract['verifierAssembly']]:
        if identity(Path(item['path']))['sha256'] != item['sha256']:
            raise ValueError('permanent/generated input changed during checks: ' + item['path'])
    check_native(native)
    report = {'schemaVersion': 1, 'assembly': 'RenderStack', 'status': 'managed-verified',
        'scope': '16 new rendering-profile/list mutation/constructor methods, eight retained leaves, two complete concrete types. Abstract ImageEffectProfileBase has an independently compared complete declaration contract but its two abstract members remain unpromoted.',
        'binary': native['binary'], 'metadata': native['metadata'], 'nativeEvidence': native_identity, 'proofTool': identity(Path(__file__)),
        'methods': records, 'reviewedTypes': reviewed,
        'sourceFiles': [{'sourceFile': path, 'sha256': identity(ROOT / 'src/RenderStack' / path)['sha256']} for path in SOURCES.values()],
        'counts': {'newMethods': 16, 'retainedReviewedLeaves': 8, 'abstractDeclarations': 2, 'completeTypes': 2, 'declarationTypes': 3,
            'declarationMethods': 26, 'fields': 11, 'nativeEntries': 20, 'nativeFragments': 26, 'genericMappings': 0, 'checkedRawRanges': raw_count},
        'contractComparison': contract, 'mutationGuards': negative, 'originalClosedListConstructorBindings': list_bindings,
        'managedVerification': {'project': PROJECT, 'runs': runs, 'sourceInputs': before,
            'fixtureBoundary': 'Actual Profile, CameraOutputSettingsPair and ImageEffectProfileBase sources compile unchanged. ScriptableObject is an explicit recorded external constructor boundary; other profile/settings/context/effect types are controlled type boundaries. Host collection operations execute and expose caller publication/alias/failure order; no engine/client/native code executes.',
            'scopedWarningSuppression': {'diagnostic': 'CS0649', 'reason': 'Six selected SerializeField fields have no original managed assignment; controlled deserialization reflection supplies values. Source fields/constructors remain unchanged.'}},
        'generatedInputsRechecked': generated,
        'inputConsistency': 'All permanent original PE/metadata/registration/header/readers/EH-wrapper helpers/DummyDll/Cecil/Iced/Prepare/annotation inputs plus selected sources/project/fixtures/publisher/proof are captured before native collection and rechecked after managed/contract/negative checks. Every retained code/helper range, field-offset table/registration pointer, module method slot and unwind bytes are rebound before and after verification.',
        'reviewDecisions': ['Profile constructor delegates only to original external ScriptableObject constructor; seven serialized references remain null before serialization. Add/Remove do not initialize missing lists.',
            'SetFeatures/SetEffects call the exact original closed List<T>(IEnumerable<T>) constructor before field publication. Both source aliases and reentrant callback publication on copy failure are retained; getters expose the original typed/non-generic list identity.',
            'ImageEffectProfileBase writes enabled=true before original external ScriptableObject constructor. The source uses an instance field initializer and an empty protected ctor; exact emitted IL and original native three-instruction witness establish the order.',
            'CameraOutputSettingsPair constructor is a native no-op apart from implicit Object base. Existing leaves, serialized field flags, attributes, defaults and abstract signatures are retained.'],
        'limitations': ['No original native/client/Unity/GPU execution, runtime replacement or complete engine serialization/lifetime behavior is established.',
            'Ordinary .NET List/IList and managed exception behavior supplies collection contracts. Source caller ordering and valid-buffer copy/equality callbacks are tested; original AOT collection internals, allocation failure details, malformed ICollection counts and arbitrary concurrent mutation are not claimed equivalent.',
            'Feature, effect, settings and camera-context implementations are explicit external game boundaries in this focused verifier; their separate native proofs remain independent. The two abstract ImageEffectProfileBase members add no body/type promotion.',
            'Physical original source layout and generated machine code are not reconstructed by logical declaration matching.']}
    (ROOT / PROOF).write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8', newline='\n')
    print(json.dumps({'output': PROOF, 'newMethods': len(records), 'completeTypes': len(reviewed), 'checks': runs[0]['checks'], 'guards': len(negative['guards']), 'status': 'passed'}))


if __name__ == '__main__':
    main()

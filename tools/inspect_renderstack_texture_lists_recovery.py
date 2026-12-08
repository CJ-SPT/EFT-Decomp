"""Verify actual texture-list sources against original native bytes and logical declarations."""
import ast
import hashlib
import json
from pathlib import Path
import re
import subprocess

from inspect_buffers_recovery import identity
from inspect_renderstack_texture_lists import collect
from inspect_renderstack_texture_lists_source import BODIES, INITIALIZERS, NATIVE, normalized, path
from inspect_type_contracts import RUNTIME_SOURCES
from recover_renderstack_volumes import member_body

ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
PROJECT = 'tools/verify-renderstack-texture-lists/VerifyRenderStackTextureLists.csproj'
BEHAVIOR = {
    0x1AC4: 'Assign all five descriptor fields without validation.', 0x1AC5: 'Return static None value by copy.',
    0x1AC6: 'Only width, height and mip count must be positive; format and color-space flag do not participate in validity.',
    0x1AC7: 'Read virtual width, virtual height, virtual graphicsFormat, mipmapCount and isDataSRGB in that order; null reaches the original dependency failure.',
    0x1AC8: 'Exact equality of width, height, format, mip count and color-space flag.',
    0x1AC9: 'Only a boxed descriptor of the same original type is eligible for five-field value equality.',
    0x1ACA: 'Wrapping 397-multiply/xor hash in field order, with boolean encoded as zero or one.',
    0x1ACB: 'Initialize static None to default. Compiler-emitted static field initialization preserves original BeforeFieldInit type flags.',
    0x1ACC: 'Return number of distinct referenced texture keys, excluding freed keys.',
    0x1ACE: 'Allocate collections in native order and initialize mip state before validating descriptor; then retain descriptor, sampler and exact-capacity setting.',
    0x1ACF: 'Validate Unity liveness, increment existing reference count before returning cached slice, and validate descriptor only for new keys. Reuse freed slices LIFO or append, then add slice/ref maps, mark mip dirty, mark slice dirty and request growth only when backing slot count exceeds capacity. No disposed guard.',
    0x1AD0: 'Dictionary index lookup, preserving missing/null-key exceptions; no disposed guard.',
    0x1AD1: 'Only known slices are marked dirty, then mip selection is marked dirty; unknown nonnull keys do nothing.',
    0x1AD2: 'Wrapping decrement; positive counts are retained. Otherwise read slice, remove ref and slice maps, clear backing slot, remove dirty slice, push free index and mark mip selection dirty.',
    0x1AD3: 'Merge mip-settings dirty flag before writing out false; skip fully clean state. Select mip only when dirty, snapshot dirty count, publish arrayChanged before rebuild/copy, clear dirty state only after successful work and report array or content changes.',
    0x1AD4: 'Mark disposed before destroying published then pending arrays, clear pending then published handles, clear textures/slices/refs/dirty/free collections in order. Failed disposal is not retried.',
    0x1AD5: 'Maximum clamped source mip limit across live ref keys; any missing source prevents selection below previous mip limit. Preserve dictionary enumeration and external failures.',
    0x1AD6: 'Compute wrapping mip offset and exact/power-of-two capacity from backing slots, destroy previous pending handle before allocation, publish pending before flags/sampler/Apply and slice copies. Reuse eligible clean prior slices; otherwise copy from source. Destroy prior published array before committing pending, capacity/mip state and dirty/rebuild clears.',
    0x1AD7: 'Short-circuit previous liveness, upper slice bound, dirty membership, nonnegative mip offset and sufficient mip count. Negative slice is not independently rejected.',
    0x1AD8: 'Require array support and DifferentTypes copy bit before reading device layer limit. Size/mip dimensions shift with CLR masked count and clamp to at least one, retain original graphics format, flags five and default mipmap-limit descriptor.',
    0x1AD9: 'Read/clamp active source mip before array work, reject source limit exceeding target with original diagnostic, then copy source graphics texture at wrapping target-source mip offset.',
    0x1ADA: 'Read destination mip count on every loop test and destination graphics texture on every submitted copy. Copy source slice/mip+offset to destination slice/mip in ascending mip order.',
    0x1ADB: 'Read activeMipmapLimit before mipmapCount, clamp to [0,max(0,wrapping mipCount-1)].',
    0x1ADC: 'Return unique source list count.', 0x1ADF: 'Ready iff not disposed and automatic state is clean.', 0x1AE0: 'Return shared array list.',
    0x1AE2: 'Allocate seven collections in original order, retain nullable sampler and exact capacity, initialize global mip cache to minus one.',
    0x1AE3: 'Disposed check precedes liveness validation. Existing source IDs are stable and do not create references. Append source before inserting ID and marking automatic state dirty.',
    0x1AE4: 'Return cached source ID or minus one; delegate null-key failure to dictionary and allow lookup after disposal.',
    0x1AE5: 'Disposed check first; lazily construct and cache one manual list per descriptor after construction succeeds, without changing automatic dirty state.',
    0x1AE6: 'Disposed and quality-setting reads precede out initialization. Changed global mip with any sources disposes automatic state first. Update nonempty manual lists, then dirty automatic state; increment wrapping version only for array changes and commit global mip cache last.',
    0x1AE7: 'Mark disposed first, dispose automatic state then every manual list; clear manual/source/ID collections afterward. Failure preserves prior side effects and suppresses subsequent retries.',
    0x1AE8: 'Append grouping for new sources, update each automatic list and publish its array by index. Dispose/null old bindings before buffer construction, publish new structured buffer before SetData and clear dirty flag only after success.',
    0x1AE9: 'Resume from binding count, require live source, group by complete descriptor plus clamped active mip. Insert new group ID before constructing/appending list and null array slot. Add source to group before appending float(group,slice,0,0) binding.',
    0x1AEA: 'Dispose automatic lists in enumeration order, then clear automatic/group/binding/array collections, dispose binding buffer and finally null handle.',
    0x1AEB: 'Throw ObjectDisposedException naming Texture2DListStorage only when disposed.',
    0x1AEC: 'Retain six sampler values without clamping or validation, including floating-point bit patterns.',
    0x1AED: 'Write filter, U/V/W wrap, anisotropy and mip bias in order; setter failures preserve earlier mutations and skip later setters.',
}


def run(command, log):
    result = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(result.stdout + result.stderr, encoding='utf-8')
    if result.returncode:
        raise ValueError('verification failed: ' + str(log))
    return result.stdout


def shape(value):
    if isinstance(value, list):
        return [shape(x) for x in value]
    if isinstance(value, dict):
        return {k: shape(v) for k, v in value.items() if k not in {'body', 'token'}}
    return value


def contracts(native, out):
    template = ROOT / 'tools/read_global_events_contracts.ps1'
    script = template.read_text(encoding='utf-8-sig')
    before = 'types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    names = ['Texture2DDescriptor', 'TextureSamplerState', 'Texture2DList', 'Texture2DListStorage']
    predicate = ' -or '.join("$_.FullName -eq 'RenderStackStructure.Core.Collections." + name + "'" for name in names)
    if script.count(before) != 1:
        raise ValueError('Cecil declaration reader shape changed')
    helper = out / 'read-selected-contracts.ps1'
    helper.write_text(script.replace(before, 'types=@($assembly.MainModule.GetTypes() | Where-Object { ' + predicate + ' } | ForEach-Object {'), encoding='utf-8')
    target = out / 'selected-contracts.json'
    assembly = ROOT / 'out/managed/VerifyRenderStackTextureLists/Release/net9.0/GameAssembly.RenderStackTextureLists.Verification.dll'
    run(['pwsh', '-NoProfile', '-File', str(helper), '-CecilPath', str(GAME / 'SPT_Runtime/Mono.Cecil.dll'),
         '-OriginalPath', str(GAME / 'IL2CPP Dump/DummyDll/RenderStack.dll'), '-RecoveredPath', str(assembly), '-OutputPath', str(target)], out / 'contract-reader.log')
    original, recovered = json.loads(target.read_text(encoding='utf-8-sig'))
    for assembly_record in (original, recovered):
        assembly_record['types'].sort(key=lambda t: t['name'])
        for t in assembly_record['types']:
            t['methods'].sort(key=lambda m: m['signature'])
    aliases = []
    for type_name, before_name, after_name in [('Texture2DDescriptor', '<None>k__BackingField', 'None__BackingField'), ('Texture2DListStorage', '<Version>k__BackingField', 'Version__BackingField')]:
        t = next(t for t in original['types'] if t['name'].endswith('.' + type_name))
        field = next(f for f in t['fields'] if f['name'] == before_name)
        field['name'] = after_name
        aliases.append({'kind': 'fieldName', 'type': t['name'], 'original': before_name, 'source': after_name, 'reason': 'Original compiler backing-field name is not a legal C# identifier; only this exact field name is represented differently.'})
    default_repairs = []
    for token in ['0x06001ACE', '0x06001AE2']:
        native_method = next(m for m in native['methods'] if m['originalToken'] == token)
        parameter = next(p for p in native_method['parameters'] if p['name'] == 'sampler')
        default = parameter['metadataDefault']
        if default['dataIndex'] != -1 or default['value'] is not None or parameter['typeContract']['attrs'] != '0x1010':
            raise ValueError('native nullable sampler default differs')
        t = next(t for t in original['types'] if t['name'] == native_method['declaringType'])
        method = next(m for m in t['methods'] if m['token'] == token)
        p = next(p for p in method['parameters'] if p['name'] == 'sampler')
        if p['flags'] != 0x1010 or p['hasConstant'] or p['constant'] is not None:
            raise ValueError('DummyDll explicit-null default gap changed')
        p['hasConstant'] = True
        default_repairs.append({'method': method['signature'], 'originalToken': token, 'parameter': 'sampler', 'metadataDefault': default,
                               'reason': 'Original metadata explicitly encodes null via dataIndex -1; repair only the DummyDll missing Constant presence. Parameter flags, types, names and null value stay exact.'})
    if shape(original['types']) != shape(recovered['types']):
        raise ValueError('strict original/source declaration contract differs: ' + str(target))
    counts = (len(original['types']), sum(len(t['fields']) for t in original['types']), sum(len(t['methods']) for t in original['types']))
    if counts != (4, 41, 42):
        raise ValueError('logical declaration counts differ: ' + str(counts))
    return {'status': 'passed', 'types': 4, 'fields': 41, 'methods': 42, 'retainedContracts': identity(target), 'readerTemplate': identity(template),
            'derivedReader': identity(helper), 'exactFieldNameRepresentations': aliases, 'metadataBackedDummyDefaultRepairs': default_repairs,
            'comparison': 'Independent Cecil comparison preserves exact type/member/implementation flags, hierarchy, names, interfaces, constraints, fields/constants, properties/events/accessors, parameter names/types/flags/defaults and non-annotation attribute signatures/raw blobs. Only physical tokens, method order and bodies are excluded, with the two exact identifier representations and metadata-proven missing nullable Constant rows recorded above. No type flag normalization.'}


def imported_readers(seeds):
    pending, result = list(seeds), set()
    while pending:
        file = pending.pop()
        if file in result:
            continue
        result.add(file)
        tree = ast.parse(file.read_text(encoding='utf-8-sig'))
        for node in ast.walk(tree):
            modules = [node.module] if isinstance(node, ast.ImportFrom) else [v.name for v in node.names] if isinstance(node, ast.Import) else []
            for module in modules:
                candidate = ROOT / 'tools' / ((module or '').split('.')[0] + '.py')
                if candidate.is_file() and candidate not in result:
                    pending.append(candidate)
    return sorted(result)


def main():
    out = ROOT / 'out/renderstack-texture-lists/final'
    out.mkdir(parents=True, exist_ok=True)
    sources = sorted({path(rid) for rid in BODIES})
    readers = imported_readers([Path(__file__), ROOT / 'tools/inspect_renderstack_texture_lists.py', ROOT / 'tools/inspect_renderstack_texture_lists_source.py'])
    runtime = Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp')
    permanent = readers + sources + [ROOT / PROJECT, ROOT / 'tools/verify-renderstack-texture-lists/Fixtures.cs', ROOT / 'tools/verify-renderstack-texture-lists/Program.cs',
        ROOT / 'Directory.Build.props', ROOT / 'tools/Prepare-AnimationReferences.ps1', ROOT / 'tools/read_global_events_contracts.ps1',
        ROOT / 'evidence/registration-feasibility.json', GAME / 'GameAssembly.dll', GAME / 'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',
        GAME / 'SPT_Runtime/Mono.Cecil.dll', GAME / 'BepInEx/core/Iced.dll', GAME / 'IL2CPP Dump/DummyDll/RenderStack.dll']
    permanent += [runtime / name for name in RUNTIME_SOURCES]
    permanent += [GAME / 'IL2CPP Dump/DummyDll' / (name + '.dll') for name in ['Il2CppDummyDll', 'UnityEngine.CoreModule', 'UnityEngine.AnimationModule']]
    permanent += [ROOT / 'out/animation-reference-inputs' / name for name in ['Il2CppDummyDll.dll', 'reference-provenance.json']]
    snapshots = [identity(p) for p in sorted(set(permanent))]
    native = collect()
    if set(BODIES) != set(BEHAVIOR) or len(BODIES) != 38:
        raise ValueError('reviewed body inventory differs')
    run(['python', 'tools/inspect_renderstack_texture_lists_source.py'], out / 'source-check.log')
    runs = []
    for configuration in ['Release', 'Debug']:
        output = run(['dotnet', 'run', '--project', PROJECT, '--configuration', configuration], out / (configuration + '.log'))
        match = re.search(r'^RENDERSTACK_TEXTURE_LISTS_MANAGED_OK checks=(\d+)$', output, re.M)
        if not match:
            raise ValueError('managed actual-source marker missing')
        runs.append({'configuration': configuration, 'status': 'passed', 'checks': int(match[1]), 'log': identity(out / (configuration + '.log'))})
    contract = contracts(native, out)
    methods = []
    for m in native['methods']:
        rid = m['token'] & 0xffffff
        if rid not in BODIES:
            continue
        source = path(rid)
        text = source.read_text()
        if rid == 0x1ACB:
            witness = 'private static readonly Texture2DDescriptor None__BackingField = default;'
            if text.count(witness) != 1 or 'static Texture2DDescriptor()' in text or '// Reimplemented token=0x06001ACB nativeRVA=0x4A92830.' not in text:
                raise ValueError('compiler-emitted original initializer witness changed')
            header, body = 'static Texture2DDescriptor::.cctor() emitted by field initializer', BODIES[rid]
            representation = {'kind': 'compiler-emitted-static-initializer', 'sourceWitness': witness, 'reason': 'Exact original BeforeFieldInit flag and logical .cctor require a field initializer rather than an explicit C# static constructor.'}
        else:
            attr, start, end = member_body(text, m['token'])
            header = text[attr:start]
            if not re.search(r'RVA\s*=\s*"' + re.escape(m['nativeRva']) + '"', header):
                raise ValueError('source native address association differs')
            lines = text[start + 1:end - 1].strip().splitlines()
            if [line.strip() for line in lines[:2]] != ['// Reimplemented token=' + m['originalToken'] + ' nativeRVA=' + m['nativeRva'] + '.', '// Evidence: ' + NATIVE + '.']:
                raise ValueError('source provenance differs')
            body = '\n'.join(lines[2:]).strip()
            if normalized(body) != normalized(BODIES[rid]):
                raise ValueError('reviewed body differs: ' + m['originalToken'])
            representation = {'kind': 'managed-method-body'}
        bodies = [{k: b[k] for k in ['va', 'rva', 'fileOffset', 'endExclusive', 'sha256']} for b in native['nativeBodies'] if m['originalToken'] in b['originalTokens']]
        if not bodies:
            raise ValueError('method has no retained original native fragment')
        methods.append({'originalToken': m['originalToken'], 'dummyToken': m['originalToken'], 'methodIndex': m['methodIndex'],
            'typeDefinitionIndex': m['typeDefinitionIndex'], 'declaringType': m['declaringType'], 'sourceFile': source.relative_to(ROOT / 'src/RenderStack').as_posix(),
            'method': m['name'], 'signature': header.strip(), 'nativeRva': m['nativeRva'], 'nativeBodies': bodies, 'body': body,
            'sourceBodyNormalizedSha256': hashlib.sha256(normalized(body).encode()).hexdigest(), 'sourceRepresentation': representation,
            'status': 'managed-verified', 'behavior': BEHAVIOR[rid]})
    field_count = 0
    for t in native['declarations']:
        text = (ROOT / 'src/RenderStack/RenderStackStructure/Core/Collections' / (t['name'] + '.cs')).read_text()
        for field in t['fields']:
            static = int(field['typeContract']['attrs'], 16) & 0x10
            expected = field['nativeOffset'] - (16 if not static and t['name'] in {'Texture2DDescriptor', 'TextureSamplerState'} else 0)
            pattern = r'\[Token\(Token\s*=\s*"0x0?' + f"{field['token']:X}" + r'"\)\]\s*\[(?:Il2CppDummyDll\.)?FieldOffset\(Offset\s*=\s*"(0x[0-9A-Fa-f]+)"\)\]'
            match = re.search(pattern, text)
            if not match or int(match[1], 16) != expected:
                raise ValueError('native field offset differs: ' + field['name'])
            field_count += 1
        for name, expression in INITIALIZERS.get(t['name'] + '.cs', {}).items():
            if normalized(name + ' = ' + expression + ';') not in normalized(text):
                raise ValueError('native instance initializer changed: ' + name)
    if field_count != 41 or len(native['exceptionContracts']) != 6 or len(native['engineInternalCalls']) != 12:
        raise ValueError('native declaration/EH/engine boundary scope changed')
    for record in snapshots + native['readerInputs'] + [x['decoderHelper'] for x in native['exceptionContracts']]:
        if identity(Path(record['path']))['sha256'] != record['sha256']:
            raise ValueError('permanent verification input changed: ' + record['path'])
    with Path(native['binary']['path']).open('rb') as binary:
        rows = native['nativeBodies'] + native['dependencyBodies'] + native['unwindRegions'] + native['engineInternalCalls']
        rows += [r for e in native['exceptionContracts'] for r in e['rawRegions']]
        for row in rows:
            raw = bytes.fromhex(row['bytesHex'])
            binary.seek(row['fileOffset'])
            if binary.read(len(raw)) != raw or ('sha256' in row and hashlib.sha256(raw).hexdigest() != row['sha256']):
                raise ValueError('retained native raw range changed')
    report = {'schemaVersion': 1, 'assembly': 'RenderStack', 'status': 'managed-verified', 'validationStatus': 'passed',
        'scope': 'Thirty-eight newly recovered texture descriptor/sampler/list/storage bodies across four complete logical types; four previously reviewed leaf accessors remain separately proved.',
        'binary': native['binary'], 'metadata': native['metadata'], 'nativeEvidence': identity(ROOT / NATIVE), 'proofTool': identity(Path(__file__)),
        'sourcePublisher': identity(ROOT / 'tools/inspect_renderstack_texture_lists_source.py'), 'verificationInputs': snapshots,
        'methods': methods, 'sourceFiles': [{'file': p.relative_to(ROOT / 'src/RenderStack').as_posix(), **identity(p)} for p in sources],
        'reviewedTypes': [{'declaringType': t['declaringType'], 'typeDefinitionIndex': t['typeDefinitionIndex'], 'originalTypeToken': f"0x{t['token']:08X}",
            'fieldCount': t['field_count'], 'methodCount': t['method_count'], 'sourceFile': 'RenderStackStructure/Core/Collections/' + t['name'] + '.cs',
            'wholeTypeReimplemented': True, 'wholeAssemblyReimplemented': False} for t in native['declarations']],
        'counts': {'types': 4, 'fields': 41, 'methods': 38, 'previouslyReviewedLeaves': 4, 'unknownBodiesInSelectedTypes': 0, 'nativeFragments': len(native['nativeBodies']), 'exceptionContracts': 6},
        'managedVerification': {'project': PROJECT, 'runs': runs, 'fixtureBoundary': 'All four selected sources execute unchanged together. Explicit recording textures, graphics textures, GPU copy submissions, device/quality properties, texture arrays, compute buffers and SafeDestroy expose argument/order/failure contracts without engine/GPU execution.'},
        'contractComparison': {**contract, 'nativeFieldOffsetsChecked': field_count},
        'limitations': ['Original client/native/GPU code is never loaded or executed; this is offline native evidence and managed verification of recovered sources.',
            'Engine calls and SafeDestroy remain recording dependencies. Real graphics format/device allocation, GPU copy validity, texture ownership and rendering results are not established.',
            'Managed List/Dictionary/HashSet/Stack behavior supplies explicit ordinary collection contracts. Original AOT collection internals, memory exhaustion, native object wrapper aliasing and arbitrary concurrent mutation are not executed.',
            'Six retained FH4 contracts expose native wrapper/thread-abort cleanup and enumerator disposal; C# foreach preserves cleanup propagation without inventing recoverable managed catches.',
            'Two illegal original compiler field names are represented narrowly; two nullable default Constant omissions in DummyDll are repaired only from explicit original metadata null rows. No flag normalization is used.',
            'The descriptor .cctor is represented by a compiler-emitted field initializer to preserve the original BeforeFieldInit flag, with exact source witness, original native binding and independent declaration comparison.',
            'Four existing leaf methods retain earlier provenance and are excluded from the thirty-eight new method records; whole-type coverage requires those separate proofs as well.']}
    target = ROOT / 'evidence/renderstack-texture-lists-recovery.json'
    target.write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'output': str(target), 'status': 'passed', 'newMethods': 38, 'types': 4, 'checksPerConfiguration': runs[0]['checks']}))


if __name__ == '__main__':
    main()

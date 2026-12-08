"""Rebind and verify actual atlas source, original declarations and native raw ranges."""
import ast
from copy import deepcopy
import hashlib
import json
from pathlib import Path
import re
import subprocess

from inspect_buffers_recovery import identity
from inspect_renderstack_leaf_accessors import source_fields
from inspect_renderstack_texture_atlas import collect
from inspect_renderstack_texture_atlas_source import BODIES, INITIALIZERS, NATIVE, SOURCE, normalized
from inspect_type_contracts import RUNTIME_SOURCES
from recover_renderstack_volumes import member_body

ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
PROJECT = 'tools/verify-renderstack-texture-atlas/VerifyRenderStackTextureAtlas.csproj'
FILENAME = 'RenderStackStructure/Core/Collections/Texture2DAtlas.cs'
BEHAVIOR = {
    0x1AA9: 'Allocate four collections before validating power-of-two page/min sizes and min range [4,page]. Retain original float Log-base-two and RoundToInt helper behavior for block-adjusted mip count before storing sampler.',
    0x1AAA: 'Validate Unity liveness, increment existing ref count with wrap and no revalidation. For first refs place region, insert reference count, then query clamped texture mip and monotonically raise cached source limit. Failures preserve preceding placement/ref mutations.',
    0x1AAB: 'Wrapping decrement; positive counts update only. Otherwise remove ref first, append old region to free list, remove region and dirty key. Missing-region failure occurs after ref removal; never coalesce or reduce page count.',
    0x1AAC: 'Known equal-size regions are marked dirty without format or mip revalidation. Changed size calls Place; unknown nonnull keys do nothing and null retains dictionary failure.',
    0x1AAD: 'Return raw rectangle width/height/x/y individually divided by float page size in scale-scale-offset-offset order.',
    0x1AAE: 'Return mapped page; preserve dictionary missing/null-key failure.',
    0x1AAF: 'Set out false before empty-region exit. Rebuild for missing/destroyed array, depth mismatch or changed clamped mip and set out true only after Rebuild succeeds. Enumerate dirty textures, copy only live ones through current region mapping, clear dirty only after successful enumeration and return content change even if all dirty sources were destroyed.',
    0x1AB0: 'SafeDestroy published array before nulling handle; retain all packing/reference/mip state and allow repeated disposal or later rebuild.',
    0x1AB1: 'Read virtual width before height into a size value.',
    0x1AB2: 'Validate first, append previous region to free list if present, allocate from freshly read size, replace mapping and mark dirty. Preserve assignment receiver evaluation and partial allocation effects.',
    0x1AB3: 'Short-circuit width then height power/range tests before format. None is an unset sentinel; initialize it from first valid texture, otherwise require exact graphics format. Original diagnostics read texture name only on failure. No mip-count or explicit liveness validation.',
    0x1AB4: 'Wrapping size-1 power-of-two test plus inclusive configured min/max bounds.',
    0x1AB5: 'Take best free region or increment page count, repeatedly split until exact raw size matches. Evaluate height ratio before width ratio; width ratio ties split width. Append second half before retaining first; private invalid inputs preserve divide-by-zero/overflow after prior mutation.',
    0x1AB6: 'Scan free list in order; candidates must fit both dimensions. Prefer lower page then smaller wrapping signed area; retain first ties.',
    0x1AB7: 'Read region before ordered RemoveAt and return copy.',
    0x1AB8: 'Return full square region on old page index and increment page count with wrap; do not append a free entry.',
    0x1AB9: 'Maximum of mutable minimum and sticky source mip, lower-clamped at zero then upper-clamped to wrapping pageMipCount-1.',
    0x1ABA: 'Capture previous array, create replacement completely before publishing it, then publish before old-page copies or all-source dirty union. Reuse old pages only when previous is live and mip becomes no finer. Destroy previous before committing new mip limit. Failure preserves publication and earlier side effects.',
    0x1ABB: 'Create shifted square array at current page count/format, exact flags five and pageMipCount-limit. Apply hide flags61, actual sampler then Apply(false,true) before returning; no device-support checks or invented allocation cleanup.',
    0x1ABC: 'Reread source depth each outer iteration and destination mip count each inner iteration. Copy square destination.width>>mip from source mip+offset to matching page/mip; preserve unchecked shifts and argument order.',
    0x1ABD: 'Snapshot mip offset from initial atlas limit and clamped active source limit, snapshot min(texture.mipCount-atlasLimit,array.mipCount), region and page. Reread atlas mip and array each copy, shifting cached rectangle coordinates/dimensions. Preserve negative source offsets rather than inventing validation.',
    0x1ABE: 'Retain page and rectangle without validation.', 0x1ABF: 'Return page value.', 0x1AC0: 'Return rectangle by copy.',
    0x1AC1: 'Inclusive signed width then height fit; no normalization or rotation.',
    0x1AC2: 'Lower signed page wins, otherwise compare wrapping signed width-times-height area; location and shape do not break ties.',
    0x1AC3: 'Halve selected dimension with signed division truncating toward zero and emit equal-size first/second rectangles at old position and wrapping offset. Odd remainders are discarded; no page change.',
}


def run(command, log):
    result = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(result.stdout + result.stderr, encoding='utf-8', newline='\n')
    if result.returncode:
        raise ValueError('verification failed: ' + str(log))
    return result.stdout


def shape(value):
    if isinstance(value, list):
        return [shape(x) for x in value]
    if isinstance(value, dict):
        return {k: shape(v) for k, v in value.items() if k not in {'token', 'body'}}
    return value


def contracts(out, native):
    template = ROOT / 'tools/read_global_events_contracts.ps1'
    text = template.read_text(encoding='utf-8-sig')
    before = 'types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    predicate = "($_.FullName -eq 'RenderStackStructure.Core.Collections.Texture2DAtlas' -or $_.FullName -eq 'RenderStackStructure.Core.Collections.Texture2DAtlas/Region')"
    if text.count(before) != 1:
        raise ValueError('independent Cecil reader template changed')
    helper = out / 'read-selected-contracts.ps1'
    text = text.replace(before, 'types=@($assembly.MainModule.GetTypes() | Where-Object { ' + predicate + ' } | ForEach-Object {')
    before = "signature=$_.FullName;token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());"
    annotation = "($_.CustomAttributes | Where-Object { $_.AttributeType.FullName -eq 'Il2CppDummyDll.TokenAttribute' } | ForEach-Object { $_.Fields | Where-Object Name -eq 'Token' | ForEach-Object { $_.Argument.Value } })"
    if text.count(before) != 1:
        raise ValueError('independent Cecil token reader template changed')
    text = text.replace(before, 'signature=$_.FullName;annotationToken=' + annotation + ";token=('0x{0:X8}' -f $_.MetadataToken.ToUInt32());")
    helper.write_text(text, encoding='utf-8', newline='\n')
    target = out / 'selected-contracts.json'
    assembly = ROOT / 'out/managed/VerifyRenderStackTextureAtlas/Release/net9.0/GameAssembly.RenderStackTextureAtlas.Verification.dll'
    run(['pwsh', '-NoProfile', '-File', str(helper), '-CecilPath', str(GAME / 'SPT_Runtime/Mono.Cecil.dll'),
         '-OriginalPath', str(GAME / 'IL2CPP Dump/DummyDll/RenderStack.dll'), '-RecoveredPath', str(assembly), '-OutputPath', str(target)], out / 'contract-reader.log')
    original, recovered = json.loads(target.read_text(encoding='utf-8-sig'))
    for assembly_record in (original, recovered):
        assembly_record['types'].sort(key=lambda t: t['name'])
        for t in assembly_record['types']:
            t['methods'].sort(key=lambda m: m['signature'])
            owner = next(owner for owner in native['declarations'] if owner['declaringType'] == t['name'])
            expected_tokens = {m['token']: m for m in owner['methods']}
            observed = set()
            for method in t['methods']:
                token = int(method['annotationToken'], 16)
                if token not in expected_tokens or token in observed or '::' + expected_tokens[token]['name'] + '(' not in method['signature']:
                    raise ValueError('original Cecil TokenAttribute/member identity association differs')
                observed.add(token)
                method['annotationToken'] = f'0x{token:08X}'
            if observed != set(expected_tokens):
                raise ValueError('original Cecil TokenAttribute/member inventory differs')
    aliases = []
    for owner, source_name in [('Texture2DAtlas', 'MinMipLimit'), ('Texture2DAtlas/Region', 'Page'), ('Texture2DAtlas/Region', 'Rect')]:
        t = next(t for t in original['types'] if t['name'] == 'RenderStackStructure.Core.Collections.' + owner)
        old, new = '<' + source_name + '>k__BackingField', source_name + '__BackingField'
        field = next(f for f in t['fields'] if f['name'] == old)
        field['name'] = new
        aliases.append({'type': t['name'], 'originalField': old, 'sourceField': new,
            'reason': 'Original compiler field identifier is illegal in C#; only this exact field name is represented differently.'})
    if shape(original['types']) != shape(recovered['types']):
        raise ValueError('strict atlas logical declaration contract differs: ' + str(target))
    if (len(original['types']), sum(len(t['fields']) for t in original['types']), sum(len(t['methods']) for t in original['types'])) != (2, 17, 30):
        raise ValueError('atlas logical declaration inventory changed')
    mutations = []
    for label in ['type flags', 'type parent', 'method flags', 'implementation flags', 'method TokenAttribute', 'parameter name', 'parameter flags', 'parameter default', 'field name', 'field flags', 'constant value', 'attribute blob']:
        mutant = deepcopy(recovered['types'])
        if label == 'type flags': mutant[0]['flags'] ^= 0x100000
        elif label == 'type parent': mutant[0]['parent'] = 'System.ValueType'
        elif label == 'method flags': mutant[0]['methods'][0]['flags'] ^= 0x10
        elif label == 'implementation flags': mutant[0]['methods'][0]['implementationFlags'] ^= 0x1000
        elif label == 'method TokenAttribute': mutant[0]['methods'][0]['annotationToken'] = mutant[0]['methods'][1]['annotationToken']
        elif label == 'parameter name': next(m for t in mutant for m in t['methods'] if m['parameters'])['parameters'][0]['name'] += '_mutant'
        elif label == 'parameter flags': next(m for t in mutant for m in t['methods'] if m['parameters'])['parameters'][0]['flags'] ^= 0x10
        elif label == 'parameter default': next(m for t in mutant for m in t['methods'] if m['parameters'])['parameters'][0]['hasConstant'] = True
        elif label == 'field name': mutant[0]['fields'][1]['name'] += '_mutant'
        elif label == 'field flags': mutant[0]['fields'][1]['flags'] ^= 0x20
        elif label == 'constant value': next(f for t in mutant for f in t['fields'] if f['hasConstant'])['constant'] = 8
        elif label == 'attribute blob': next(t for t in mutant if t['attributes'])['attributes'][0] += '_mutant'
        if shape(original['types']) == shape(mutant):
            raise ValueError('atlas declaration guard accepted mutation: ' + label)
        mutations.append({'mutation': label, 'status': 'rejected'})
    return {'status': 'passed', 'types': 2, 'fields': 17, 'methods': 30, 'details': identity(target), 'readerTemplate': identity(template),
        'derivedReader': identity(helper), 'exactFieldNameRepresentations': aliases, 'mutationGuards': mutations,
        'originalTokenAttributeAssociation': 'All thirty original-reference and source method TokenAttribute values are independently bound to original metadata declaring type and method name; corresponding full signatures and logical token identities compare exactly. Physical Cecil tokens are excluded.',
        'comparison': 'Independent Cecil original DummyDll/source comparison of exact logical names, hierarchy, type/member/implementation flags, fields/constants, properties/accessors, parameter names/types/flags/defaults, generic constraints and non-annotation attribute constructor signatures/raw blobs. Only physical metadata tokens, method order and bodies are excluded, plus three exact illegal backing-field name aliases. No default, attribute or flag omission/normalization.'}


def imported_readers(seeds):
    pending, seen = list(seeds), set()
    while pending:
        file = pending.pop()
        if file in seen:
            continue
        seen.add(file)
        for node in ast.walk(ast.parse(file.read_text(encoding='utf-8-sig'))):
            modules = [node.module] if isinstance(node, ast.ImportFrom) else [v.name for v in node.names] if isinstance(node, ast.Import) else []
            for module in modules:
                candidate = ROOT / 'tools' / ((module or '').split('.')[0] + '.py')
                if candidate.is_file() and candidate not in seen:
                    pending.append(candidate)
    return sorted(seen)


def main():
    out = ROOT / 'out/renderstack-texture-atlas/final'
    out.mkdir(parents=True, exist_ok=True)
    dependencies = [ROOT / 'src/RenderStack/RenderStackStructure/Core/Collections' / (name + '.cs') for name in ['TextureSamplerState', 'Texture2DList', 'Texture2DDescriptor']]
    readers = imported_readers([Path(__file__), ROOT / 'tools/inspect_renderstack_texture_atlas.py', ROOT / 'tools/inspect_renderstack_texture_atlas_source.py'])
    runtime = Path(r'F:\Unity\Editor\6000.5.7f1\Editor\Data\il2cpp\libil2cpp')
    permanent = readers + dependencies + [SOURCE, ROOT / PROJECT, ROOT / 'tools/verify-renderstack-texture-atlas/Fixtures.cs', ROOT / 'tools/verify-renderstack-texture-atlas/Program.cs',
        ROOT / 'Directory.Build.props', ROOT / 'tools/Prepare-AnimationReferences.ps1', ROOT / 'tools/read_global_events_contracts.ps1',
        ROOT / 'evidence/registration-feasibility.json', GAME / 'GameAssembly.dll', GAME / 'EscapeFromTarkov_Data/il2cpp_data/Metadata/global-metadata.dat',
        GAME / 'SPT_Runtime/Mono.Cecil.dll', GAME / 'BepInEx/core/Iced.dll', GAME / 'IL2CPP Dump/DummyDll/RenderStack.dll',
        ROOT / 'out/animation-reference-inputs/Il2CppDummyDll.dll', ROOT / 'out/animation-reference-inputs/reference-provenance.json']
    permanent += [runtime / name for name in RUNTIME_SOURCES]
    permanent += [GAME / 'IL2CPP Dump/DummyDll' / (name + '.dll') for name in ['Il2CppDummyDll', 'UnityEngine.CoreModule', 'UnityEngine.AnimationModule']]
    snapshots = [identity(p) for p in sorted(set(permanent))]
    native = collect()
    if set(BODIES) != set(BEHAVIOR) or len(BODIES) != 27:
        raise ValueError('atlas body inventory differs')
    if any('metadataDefault' in p for m in native['methods'] for p in m['parameters']):
        raise ValueError('selected atlas defaults require explicit review')
    run(['python', 'tools/inspect_renderstack_texture_atlas_source.py'], out / 'source-check.log')
    runs = []
    for configuration in ['Release', 'Debug']:
        result = run(['dotnet', 'run', '--project', PROJECT, '--configuration', configuration], out / (configuration + '.log'))
        match = re.search(r'^RENDERSTACK_TEXTURE_ATLAS_MANAGED_OK checks=(\d+)$', result, re.M)
        if not match:
            raise ValueError('actual-source atlas marker absent')
        runs.append({'configuration': configuration, 'status': 'passed', 'checks': int(match[1]), 'log': identity(out / (configuration + '.log'))})
    contract = contracts(out, native)
    text = SOURCE.read_text()
    if 'UNRECOVERED IL2CPP BODY' in text:
        raise ValueError('completed atlas still contains unresolved methods')
    methods = []
    for m in native['methods']:
        rid = m['token'] & 0xffffff
        if rid not in BODIES:
            continue
        attr, start, end = member_body(text, m['token'])
        header = text[attr:start]
        if not re.search(r'RVA\s*=\s*"' + re.escape(m['nativeRva']) + '"', header):
            raise ValueError('atlas source/native association changed')
        lines = text[start + 1:end - 1].strip().splitlines()
        if [s.strip() for s in lines[:2]] != ['// Reimplemented token=' + m['originalToken'] + ' nativeRVA=' + m['nativeRva'] + '.', '// Evidence: ' + NATIVE + '.']:
            raise ValueError('atlas original provenance changed')
        body = '\n'.join(lines[2:]).strip()
        if normalized(body) != normalized(BODIES[rid]):
            raise ValueError('reviewed atlas body differs')
        bodies = [{k: b[k] for k in ['va', 'rva', 'fileOffset', 'endExclusive', 'sha256']} for b in native['nativeBodies'] if m['originalToken'] in b['originalTokens']]
        methods.append({'originalToken': m['originalToken'], 'dummyToken': m['originalToken'], 'methodIndex': m['methodIndex'],
            'typeDefinitionIndex': m['typeDefinitionIndex'], 'declaringType': m['declaringType'], 'sourceFile': FILENAME, 'method': m['name'],
            'signature': header.strip(), 'nativeRva': m['nativeRva'], 'nativeBodies': bodies, 'body': body,
            'sourceBodyNormalizedSha256': hashlib.sha256(normalized(body).encode()).hexdigest(), 'status': 'managed-verified', 'behavior': BEHAVIOR[rid]})
    fields = 0
    field_bindings = []
    bound_fields = source_fields(text)
    field_aliases = {'<Page>k__BackingField': 'Page__BackingField', '<Rect>k__BackingField': 'Rect__BackingField', '<MinMipLimit>k__BackingField': 'MinMipLimit__BackingField'}
    for t in native['declarations']:
        for f in t['fields']:
            token = f"0x{f['token']:08X}"
            expected_name = field_aliases.get(f['name'], f['name'])
            if bound_fields.get(token) != expected_name:
                raise ValueError('original atlas field token/name association differs: ' + token)
            field_bindings.append({'originalToken': token, 'originalName': f['name'], 'sourceName': expected_name, 'nativeOffset': f['nativeOffset']})
            if 'default' in f:
                if (f['name'], f['default']['value']) != ('BlockSize', 4):
                    raise ValueError('atlas block constant changed')
                continue
            pattern = r'\[Token\(Token\s*=\s*"0x0?' + f"{f['token']:X}" + r'"\)\]\s*\[(?:Il2CppDummyDll\.)?FieldOffset\(Offset\s*=\s*"(0x[0-9A-Fa-f]+)"\)\]'
            match = re.search(pattern, text)
            expected = f['nativeOffset'] - (16 if t['name'] == 'Region' else 0)
            if not match or int(match[1], 16) != expected:
                raise ValueError('atlas original native field offset changed')
            fields += 1
    for name, expression in INITIALIZERS.items():
        if normalized(name + ' = ' + expression + ';') not in normalized(text):
            raise ValueError('atlas original collection initializer changed')
    mutant = text.replace('private readonly int _pageSize;', 'private readonly int _atlas_guard_swap;', 1)
    mutant = mutant.replace('private readonly int _minSize;', 'private readonly int _pageSize;', 1)
    mutant = mutant.replace('private readonly int _atlas_guard_swap;', 'private readonly int _minSize;', 1)
    if mutant == text or source_fields(mutant) == bound_fields:
        raise ValueError('atlas field token/name guard accepted swapped source identifiers')
    expected_fields = {r['originalToken']: r['sourceName'] for r in field_bindings}
    if all(source_fields(mutant).get(token) == name for token, name in expected_fields.items()):
        raise ValueError('atlas field token/name guard accepted swapped source declarations')
    contract['mutationGuards'].append({'mutation': 'source field TokenAttribute to identifier swap', 'status': 'rejected'})
    if fields != 16 or len(native['exceptionContracts']) != 1 or len(native['engineInternalCalls']) != 4 or [r['value'] for r in native['floatConstants']] != [2.0]:
        raise ValueError('atlas native declaration/helper scope changed')
    if {m['name'] for m in native['engineCallSignatures'] if m['declaringType'] == 'UnityEngine.Mathf'} != {'Log', 'RoundToInt'}:
        raise ValueError('atlas original numeric API contract changed')
    for record in snapshots + native['readerInputs'] + [e['decoderHelper'] for e in native['exceptionContracts']]:
        if identity(Path(record['path']))['sha256'] != record['sha256']:
            raise ValueError('atlas permanent verification input changed: ' + record['path'])
    rows = native['nativeBodies'] + native['dependencyBodies'] + native['unwindRegions'] + native['engineInternalCalls'] + native['floatConstants']
    rows += [r for e in native['exceptionContracts'] for r in e['rawRegions']]
    with Path(native['binary']['path']).open('rb') as binary:
        for r in rows:
            raw = bytes.fromhex(r['bytesHex']); binary.seek(r['fileOffset'])
            if binary.read(len(raw)) != raw or ('sha256' in r and hashlib.sha256(raw).hexdigest() != r['sha256']):
                raise ValueError('atlas original retained raw range changed')
    report = {'schemaVersion': 1, 'assembly': 'RenderStack', 'status': 'managed-verified', 'validationStatus': 'passed',
        'scope': 'Twenty-seven new atlas bodies complete outer atlas and nested Region with three earlier reviewed leaves. Actual selected atlas executes with actual sampler and mip-limit source dependencies.',
        'binary': native['binary'], 'metadata': native['metadata'], 'nativeEvidence': identity(ROOT / NATIVE), 'proofTool': identity(Path(__file__)),
        'sourcePublisher': identity(ROOT / 'tools/inspect_renderstack_texture_atlas_source.py'), 'verificationInputs': snapshots,
        'methods': methods, 'sourceFiles': [{'file': FILENAME, **identity(SOURCE)}], 'actualSourceDependencies': [identity(p) for p in dependencies],
        'reviewedTypes': [{'declaringType': t['declaringType'], 'typeDefinitionIndex': t['typeDefinitionIndex'], 'originalTypeToken': f"0x{t['token']:08X}",
            'fieldCount': t['field_count'], 'methodCount': t['method_count'], 'sourceFile': FILENAME, 'wholeTypeReimplemented': True, 'wholeAssemblyReimplemented': False} for t in native['declarations']],
        'counts': {'types': 2, 'fields': 17, 'methods': 27, 'previouslyReviewedLeaves': 3, 'unknownBodiesInSelectedTypes': 0, 'nativeFragments': len(native['nativeBodies']), 'exceptionContracts': 1},
        'managedVerification': {'project': PROJECT, 'runs': runs, 'boundaryFixtures': 'Actual atlas, TextureSamplerState, Texture2DList and Texture2DDescriptor sources compile unchanged together. Recording fixtures expose texture dimension/mip reads, array construction, sampler setters, region-copy arguments and SafeDestroy failure order without native/GPU execution.'},
        'contractComparison': {**contract, 'nativeInstanceFieldOffsetsChecked': fields, 'fieldTokenNameBindings': field_bindings},
        'limitations': ['Original native/client/GPU code was inspected offline and never loaded or executed. Managed tests establish recovered source contracts, not rendered output.',
            'Engine textures, memory/device allocation, GPU copy bounds and destruction are explicit recording dependencies. Negative copy mip/invalid private inputs are preserved as caller arguments rather than assigned invented engine results.',
            'Native floating Log and rounding helper closure is retained; valid public constructor inputs are positive powers of two. Managed fixtures use matching double Log and nearest-even Round with original float conversion order.',
            'One original FH4 native wrapper/thread-abort enumeration cleanup contract is retained. C# foreach preserves cleanup propagation; no recoverable user exception catch is added.',
            'Replacement array publication before page-copy/destruction failures and unreleased old/new objects are retained as observed caller behavior; tests do not claim GPU recovery after those failures.',
            'Three private compiler backing-field identifiers are represented narrowly. All logical flags, attributes and defaults remain exact; no source-layout or physical verifier metadata-token identity is claimed.',
            'Three existing leaf accessors retain separate provenance and are excluded from the twenty-seven new method records; whole-type coverage also requires those earlier proofs.']}
    target = ROOT / 'evidence/renderstack-texture-atlas-recovery.json'
    target.write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8', newline='\n')
    print(json.dumps({'output': str(target), 'status': 'passed', 'newMethods': 27, 'types': 2, 'checksPerConfiguration': runs[0]['checks']}))


if __name__ == '__main__':
    main()

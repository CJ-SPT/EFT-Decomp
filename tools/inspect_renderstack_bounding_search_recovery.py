"""Rebind and verify the recovered RenderStack bounding-search source slice."""
import hashlib
import json
from pathlib import Path
import re
import subprocess

from inspect_buffers_recovery import identity
from inspect_renderstack_bounding_search import collect
from recover_renderstack_bounding_search import BODIES, NATIVE, SOURCE, normalized
from recover_renderstack_volumes import member_body

ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
PROJECT = 'tools/verify-renderstack-bounding-search/VerifyRenderStackBoundingSearch.csproj'
FILENAME = 'RenderStackStructure/Core/Collections/FastBoundingSearch.cs'
BEHAVIOR = {
    0x1A0C: 'Return the existing hit-index array.',
    0x1A0D: 'Read the current hit count.',
    0x1A0E: 'Clamp logical capacity to at least sixty-four, select inverse-specific finite padding, allocate aligned bound streams and hit storage, fill padded storage and then initialize count to zero.',
    0x1A0F: 'Dispose bound streams before hit storage.',
    0x1A10: 'Reject null destination and destination logical capacity smaller than source capacity. Copy active bounds, pad any prior destination tail, publish count and copy cached hits.',
    0x1A11: 'Return negative one at capacity; otherwise write bounds before incrementing count and returning the old index.',
    0x1A12: 'Reject index outside unsigned count range, then update existing bounds without invalidating cached hits.',
    0x1A13: 'Reject arrays exceeding logical capacity, transpose through WriteAll, pad removed tail and publish count. Preserve stale cached hits.',
    0x1A14: 'Reject invalid unsigned index; move the final record into its slot, pad the old final slot and decrement count.',
    0x1A15: 'Pad the entire stream stride and set count to zero, preserving cached hits.',
    0x1A16: 'Return the existing result slice prefix.',
    0x1A17: 'Clear hit count for empty searches; otherwise reset writer chunk completion, query padded groups and publish hit count after query, then return the result view.',
    0x1A18: 'Empty searches clear hits and return the incoming dependency. Otherwise schedule one job below 65536 items or 32768-item chunks at and above it, with batch size one.',
    0x1A19: 'Publish null output before capacity test. Grow to max(required, wrapped doubled capacity), publish new instance before copying, preserve allocator/inverse mode, copy old data and hits, then dispose the old instance.',
    0x1A1A: 'Return arithmetic right shift by three of wrapped count plus seven.',
    0x1A1B: 'Return 255 for any true inverse flag, otherwise zero.',
    0x1A1C: 'Forward through the retained Burst direct-call dispatcher; its function-pointer initialization helpers remain unknown.',
    0x1A1D: 'Forward query arguments through the retained Burst direct-call dispatcher.',
    0x1A1F: 'Process twice the requested eight-record group range as four-record lanes. Form ordered inclusive masks; x-axis all-reject shortcut emits all four lanes for any nonzero inverse mask. Otherwise combine y/z masks, XOR inverse bits and preserve speculative Store4 writes and ascending selected indices.',
    0x1A20: 'Transpose caller-counted AABB records into six bound streams without changing count or padding.',
    0x1A21: 'Shipped managed fallback masks inverse bits to four and calls the outlined SSE kernel, statically compared to QuerySse2. No erased AVX intrinsic expression or compiled Burst implementation is claimed.',
    0x1A22: 'Store both stream pointers and broadcast the point into all eight float lanes using the original v256 constructor API.',
    0x1A24: 'Query the complete group range and publish count after query completion.',
    0x1A25: 'Query one 4096-group chunk into its 32768-index output partition, clamp last group to total groups and forward its count to the hit-writer completion callback.',
    0x1A2C: 'When Burst is enabled, request a function pointer and invoke a nonzero Cdecl pointer; otherwise use the managed writer fallback. Pointer initialization remains explicitly unresolved.',
    0x1A33: 'When Burst is enabled, request a function pointer and invoke a nonzero Cdecl pointer; otherwise use the managed query fallback. Pointer initialization remains explicitly unresolved.',
}



def run(command, log):
    result = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(result.stdout + result.stderr, encoding='utf-8')
    if result.returncode:
        raise ValueError(f'verification command failed: {log}')
    return result.stdout


def shape(value):
    if isinstance(value, list):
        return [shape(item) for item in value]
    if isinstance(value, dict):
        return {key: shape(item) for key, item in value.items() if key not in {'token', 'body'}}
    return value


def contracts(out):
    template = ROOT / 'tools/read_global_events_contracts.ps1'
    helper = out / 'read-selected-contracts.ps1'
    script = template.read_text(encoding='utf-8-sig')
    before = 'types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    after = "types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -eq 'RenderStackStructure.Core.Collections.FastBoundingSearch' -or $_.FullName.StartsWith('RenderStackStructure.Core.Collections.FastBoundingSearch/') } | ForEach-Object {"
    if script.count(before) != 1:
        raise ValueError('contract reader template changed')
    raw_attribute = "        $_.Constructor.FullName + ':' + [Convert]::ToBase64String($_.GetBlob())"
    decoded_attribute = """        if ($_.AttributeType.FullName -eq 'Unity.Burst.BurstCompileAttribute') {
            $_.Constructor.FullName + ':args=' + (@($_.ConstructorArguments | ForEach-Object { $_.Type.FullName + '=' + $_.Value }) -join ',') + ';properties=' + (@($_.Properties | ForEach-Object { $_.Name + ':' + $_.Argument.Type.FullName + '=' + $_.Argument.Value } | Sort-Object) -join ',') + ';fields=' + (@($_.Fields | ForEach-Object { $_.Name + ':' + $_.Argument.Type.FullName + '=' + $_.Argument.Value } | Sort-Object) -join ',')
        } else {
            $_.Constructor.FullName + ':' + [Convert]::ToBase64String($_.GetBlob())
        }"""
    if script.count(raw_attribute) != 1:
        raise ValueError('attribute reader template changed')
    script = script.replace(raw_attribute, decoded_attribute)
    script = script.replace('$records=foreach($path', '$resolver=[Mono.Cecil.DefaultAssemblyResolver]::new()\n$resolver.AddSearchDirectory([IO.Path]::GetDirectoryName($OriginalPath))\n$resolver.AddSearchDirectory([IO.Path]::GetDirectoryName($RecoveredPath))\n$readerParameters=[Mono.Cecil.ReaderParameters]::new()\n$readerParameters.AssemblyResolver=$resolver\n$records=foreach($path')
    script = script.replace('[Mono.Cecil.AssemblyDefinition]::ReadAssembly($path)', '[Mono.Cecil.AssemblyDefinition]::ReadAssembly($path,$readerParameters)')
    helper.write_text(script.replace(before, after), encoding='utf-8')
    target = out / 'selected-contracts.json'
    assembly = ROOT / 'out/managed/VerifyRenderStackBoundingSearch/Release/net9.0/GameAssembly.RenderStackBoundingSearch.Verification.dll'
    run(['pwsh', '-NoProfile', '-File', str(helper), '-CecilPath', str(GAME / 'SPT_Runtime/Mono.Cecil.dll'),
         '-OriginalPath', str(GAME / 'IL2CPP Dump/DummyDll/RenderStack.dll'), '-RecoveredPath', str(assembly),
         '-OutputPath', str(target)], out / 'contract-reader.log')
    original, recovered = json.loads(target.read_text(encoding='utf-8-sig'))
    original['types'].sort(key=lambda t: t['name'])
    recovered['types'].sort(key=lambda t: t['name'])
    for assembly in (original, recovered):
        for t in assembly['types']:
            t['methods'].sort(key=lambda m: m['signature'])
    def canonical(value):
        if isinstance(value, str):
            return value.replace('_0024', '$').replace('FastBoundingSearch/RenderStackStructure.Core.Collections.', 'FastBoundingSearch/')
        if isinstance(value, list):
            return [canonical(item) for item in value]
        if isinstance(value, dict):
            result = {key: canonical(item) for key, item in value.items()}
            if result.get('hasConstant') is False and 'flags' in result and 'type' in result:
                result['flags'] &= ~0x1000
            return result
        return value
    wanted = {0x06000000 | rid for rid in BODIES}
    compiled = {}
    for t in recovered['types']:
        for m in t['methods']:
            item = canonical({key: m[key] for key in ['signature', 'flags', 'implementationFlags', 'parameters', 'genericParameters']})
            if item['signature'] in compiled:
                raise ValueError('compiled selected signature is ambiguous')
            compiled[item['signature']] = item
    checked = 0
    method_owners = {}
    for t in original['types']:
        for m in t['methods']:
            if int(m['token'], 16) not in wanted:
                continue
            item = canonical({key: m[key] for key in ['signature', 'flags', 'implementationFlags', 'parameters', 'genericParameters']})
            if compiled.get(item['signature']) != item:
                raise ValueError('selected original/source method contract differs: ' + item['signature'])
            method_owners[f"0x{int(m['token'], 16):08X}"] = t['name']
            checked += 1
    if checked != 26:
        raise ValueError('selected original method contract count differs')
    return {'status': 'passed', 'scope': 'Twenty-six selected method signatures, access/implementation flags, parameter names/types/flags/attributes and generic declarations; no whole-type completion claim.',
            'methods': checked, 'dummyMethodOwners': method_owners, 'details': identity(target), 'readerTemplate': identity(template), 'derivedReader': identity(helper),
            'nameNormalization': 'Generated C# _0024 name escaping is mapped to original dollar signs, and the dummy nested-name namespace prefix is normalized to the original metadata owner; compiler physical tokens and declaration order are excluded. The malformed dummy HasDefault bit is ignored only for parameters with no decoded Constant; existing MetadataOffset annotations remain unchanged and their original values are not claimed recovered.'}



def compare_sse_clone(native):
    def instructions(bodies, predicate):
        return [i for b in sorted(bodies, key=lambda b: int(b['va'], 16)) if predicate(b)
                for i in b['instructions'] if i['mnemonic'] != 'Nop']
    left = instructions(native['nativeBodies'], lambda b: '0x06001A1F' in b['originalTokens'])
    right = instructions(native['dependencyBodies'], lambda b: b['ownerEntryVA'] == '0x184A91990')
    if len(left) != 366 or len(right) != 366:
        raise ValueError('outlined SSE instruction count differs')
    stack = re.compile(r'\[(rsp(?:[+-][0-9A-Fa-f]+h?)?|rax-[0-9A-Fa-f]+h?)\]')
    slots, reverse = {}, {}
    for a, b in zip(left, right):
        aa, bb = stack.findall(a['text']), stack.findall(b['text'])
        if len(aa) != len(bb):
            raise ValueError('outlined SSE operand structure differs')
        for x, y in zip(aa, bb):
            if (x in slots and slots[x] != y) or (y in reverse and reverse[y] != x):
                raise ValueError('outlined SSE stack-slot mapping is inconsistent')
            slots[x], reverse[y] = y, x
    def canonical(instruction, rows, side):
        if instruction['flow'] in ('ConditionalBranch', 'UnconditionalBranch'):
            target = instruction['nearTarget']
            index = next((i for i, row in enumerate(rows) if row['address'] >= target), None)
            if index is None:
                raise ValueError('outlined SSE branch target absent')
            return (instruction['mnemonic'], instruction['flow'], index)
        text = instruction['text']
        if re.fullmatch(r'(sub|add) rsp,[0-9A-Fa-f]+h', text):
            text = text.split(',')[0] + ',STACK_FRAME'
        text = stack.sub(lambda m: '[slot:' + (m[1] if side == 'left' else reverse[m[1]]) + ']', text)
        return instruction['mnemonic'], instruction['flow'], text
    for a, b in zip(left, right):
        if canonical(a, left, 'left') != canonical(b, right, 'right'):
            raise ValueError('outlined SSE instruction operands or CFG differ')
    return {'status': 'passed', 'selectedEntryVA': '0x184A8A830', 'calledOutlinedEntryVA': '0x184A91990',
            'nonNopInstructionsPerBody': len(left), 'branchesCompared': sum(i['flow'] in ('ConditionalBranch', 'UnconditionalBranch') for i in left),
            'stackSlotMapping': slots, 'stackFrameBytes': {'selected': 56, 'outlined': 40},
            'scope': 'Every non-NOP mnemonic, flow kind, non-stack operand and branch target ordinal matches after the explicit consistent one-to-one stack-slot mapping and stack-allocation normalization. This is static equivalence of the two shipped fallback kernels, not compiled Burst proof.'}


def main():
    out = ROOT / 'out/renderstack-bounding-search/final'
    out.mkdir(parents=True, exist_ok=True)
    native = collect()
    if set(BODIES) != set(BEHAVIOR) or len(BODIES) != 26:
        raise ValueError('reviewed body inventory differs')
    run(['python', 'tools/recover_renderstack_bounding_search.py'], out / 'source-check.log')
    runs = []
    for configuration in ['Release', 'Debug']:
        output = run(['dotnet', 'run', '--project', PROJECT, '--configuration', configuration], out / f'{configuration}-verification.log')
        match = re.search(r'^RENDERSTACK_BOUNDING_SEARCH_MANAGED_OK checks=(\d+)$', output, re.M)
        if not match:
            raise ValueError('focused managed marker absent')
        runs.append({'configuration': configuration, 'checks': int(match[1]), 'status': 'passed', 'log': identity(out / f'{configuration}-verification.log')})
    contract = contracts(out)
    text = SOURCE.read_text()
    unknown = {int(value, 16) for value in re.findall(r'UNRECOVERED IL2CPP BODY dummyToken=(0x[0-9A-Fa-f]+)', text)}
    if unknown != {0x06001A1E, 0x06001A23, 0x06001A2A, 0x06001A2B, 0x06001A31, 0x06001A32}:
        raise ValueError('explicit unresolved intrinsic/dispatch surface differs')
    methods = []
    for m in native['methods']:
        rid = m['token'] & 0xffffff
        if rid not in BODIES:
            continue
        attribute_end, start, end = member_body(text, m['token'])
        header = text[attribute_end:start]
        if not re.search(r'RVA\s*=\s*"' + re.escape(m['nativeRva']) + r'"', header):
            raise ValueError('source original/native address association differs')
        lines = text[start + 1:end - 1].strip().splitlines()
        expected_comments = ['// Reimplemented token=' + m['originalToken'] + ' nativeRVA=' + m['nativeRva'] + '.', '// Evidence: ' + NATIVE + '.']
        if [line.strip() for line in lines[:2]] != expected_comments:
            raise ValueError('source provenance comments differ')
        body = '\n'.join(lines[2:]).strip()
        if normalized(body) != normalized(BODIES[rid]):
            raise ValueError('source body differs from reviewed implementation')
        bodies = [{key: b[key] for key in ['va', 'rva', 'fileOffset', 'endExclusive', 'sha256']}
                  for b in native['nativeBodies'] if m['originalToken'] in b['originalTokens']]
        if not bodies:
            raise ValueError('native entry has no retained body')
        methods.append({'originalToken': m['originalToken'], 'dummyToken': m['originalToken'], 'methodIndex': m['methodIndex'],
                        'typeDefinitionIndex': m['typeDefinitionIndex'], 'declaringType': contract['dummyMethodOwners'][m['originalToken']],
                        'nativeDeclaringType': m['declaringType'],
                        'sourceFile': FILENAME, 'method': m['name'], 'signature': header.strip(), 'nativeRva': m['nativeRva'],
                        'nativeBodies': bodies, 'body': body, 'sourceBodyNormalizedSha256': hashlib.sha256(normalized(body).encode()).hexdigest(),
                        'status': 'managed-verified', 'behavior': BEHAVIOR[rid]})
    if [abs(row['value']) for row in native['floatConstants']] != [1e30, 1e30]:
        # Compare float32 bit patterns rather than Python decimal conversion.
        if {row['bytesHex'] for row in native['floatConstants']} != {'caf24971', 'caf249f1'}:
            raise ValueError('native pad constants differ')
    field_offsets = 0
    for declaration in native['declarations']:
        for field in declaration['fields']:
            if 'default' in field:
                continue
            expected = field['nativeOffset'] - (16 if declaration['name'] in {'Aabb', 'WideAxis', 'QueryJob', 'ChunkJob'} else 0)
            pattern = r'\[Token\(Token\s*=\s*"0x0?' + f"{field['token']:X}" + r'"\)\]\s*\[(?:Il2CppDummyDll\.)?FieldOffset\(Offset\s*=\s*"(0x[0-9A-Fa-f]+)"\)\]'
            match = re.search(pattern, text)
            if not match or int(match[1], 16) != expected:
                raise ValueError('native field offset differs from retained source annotation')
            field_offsets += 1
    for name, literal in [('PARALLEL_MIN', '65536'), ('PARALLEL_CHUNK_SIZE', '32768'), ('PadValue', '1E+30f')]:
        if not re.search(r'const\s+(?:int|float)\s+' + name + r'\s*=\s*' + re.escape(literal) + ';', text):
            raise ValueError('retained source scalar constant differs')
    if native['signMask']['bytesHex'] != '00000080000000800000008000000080':
        raise ValueError('native floating sign-negation mask differs')
    equivalence = compare_sse_clone(native)
    report = {'schemaVersion': 1, 'assembly': 'RenderStack', 'status': 'managed-verified', 'validationStatus': 'passed',
              'scope': 'Twenty-six selected FastBoundingSearch methods, including scalar/SSE managed fallback search, updates, jobs and lifecycle. Two earlier leaf methods retain their separate proof; six intrinsic/dispatch members remain unknown.',
              'binary': native['binary'], 'metadata': native['metadata'], 'nativeEvidence': identity(ROOT / NATIVE),
              'proofTool': identity(Path(__file__)), 'sourcePublisher': identity(ROOT / 'tools/recover_renderstack_bounding_search.py'),
              'methods': methods, 'sourceFiles': [{'file': FILENAME, **identity(SOURCE)}], 'reviewedTypes': [],
              'counts': {'methods': 26, 'previouslyReviewedLeafMethods': 2, 'remainingUnknownBodiesInSourceFile': 6,
                         'nativeFragments': len(native['nativeBodies']), 'retainedDependencyFragments': len(native['dependencyBodies'])},
              'managedVerification': {'project': PROJECT, 'runs': runs,
                  'sourceFiles': [identity(ROOT / PROJECT), identity(ROOT / 'tools/verify-renderstack-bounding-search/Program.cs'), identity(ROOT / 'tools/verify-renderstack-bounding-search/Fixtures.cs')],
                  'dependencyFixtures': 'Explicit unmanaged AabbStreams storage, pinned NativeArray/NativeSlice views, SearchHits storage/compaction, mathematics and deferred sequential job scheduler. BurstCompiler.IsEnabled is false for executable recovery checks; no compiled Burst or erased intrinsic behavior is substituted.'},
              'contractComparison': {**contract, 'nativeFieldOffsetsChecked': field_offsets}, 'outlinedSseComparison': equivalence,
              'limitations': ['Original client/native code was read as bytes and never loaded or executed.',
                  'The actual source file is compiled with explicit storage and scheduler fixtures; no complete RenderStack or Unity runtime execution is claimed.',
                  'Four function-pointer initialization helpers, QueryAvx2 and WideAxis.Inside remain explicit unknowns. Zero native intrinsic fallbacks are not promoted into invented original expressions.',
                  'Dispatcher fallback paths execute with Burst disabled. Compiled Burst functions and their native-pointer initialization/execution paths are not verified.',
                  'External AabbStreams/SearchHits allocation and compaction remain dependency calls. Fixtures verify ordinary effects and caller ordering rather than recover their implementations.',
                  'Unsafe invalid/dangling/aliasing pointers, concurrent source mutation, allocation exhaustion, huge overflowing capacities and actual native scheduler races are not executed.',
                  'Padded lanes are intentionally preserved; inverse queries with NaN/extreme coordinates can return indices beyond logical Count within scanned groups.',
                  'Physical verifier tokens are compiler-assigned, and escaped generated C# names are representation aliases. No whole-type completion claim is made.']}
    target = ROOT / 'evidence/renderstack-bounding-search-recovery.json'
    target.write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'output': str(target), 'status': 'passed', 'methods': 26, 'checksPerConfiguration': runs[0]['checks']}))


if __name__ == '__main__':
    main()

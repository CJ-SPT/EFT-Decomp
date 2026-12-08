"""Verify the actual recovered RenderStack utilities and retain member proofs."""
import hashlib
import json
from pathlib import Path
import re
import subprocess

from inspect_buffers_recovery import identity
from inspect_renderstack_utils import collect
from recovery_source_checks import code_tokens, extract_body

ROOT = Path(__file__).resolve().parents[1]
GAME = ROOT.parent.parent
NATIVE = 'evidence/renderstack-utils-native.json'
PROJECT = 'tools/verify-renderstack-utils/VerifyRenderStackUtils.csproj'
BEHAVIOR = {
    0x125D: 'Return the existing ranges array without copying.',
    0x125E: 'Read the number of flushed ranges.',
    0x125F: 'Read the accumulated dispatch group count.',
    0x1260: 'Reset flushed range/group counters and pending run count before ensuring the hinted array capacity; retain old slots and run starts.',
    0x1261: 'Ignore nonpositive counts. Merge an existing positive run only when both source and destination are adjacent under int32 wrapping; otherwise flush first. Pending count addition wraps.',
    0x1262: 'Ignore nonpositive pending runs. Compute signed rounded group count, ensure space, postincrement range count and write the range using the previous group start, then add groups and reset pending count.',
    0x1263: 'Read the current nonnull array length. If insufficient, choose at least sixteen and repeatedly grow by half with signed truncation and int32 wrapping; Array.Resize retains existing slots.',
    0x1264: 'Initialize the backing array with Array.Empty<GpuCopyRange>; all int fields retain zero initialization.',
    0x128A: 'Store all four signed arguments as their unchecked uint32 bit patterns.',
    0x128B: 'Return signed truncating division of unchecked(count + 63) by 64; overflow and negative inputs are preserved.',
    0x128C: 'Compute a single-precision radical-inverse sample by signed division/remainder. Return positive zero for nonpositive indices. Positive index with radix zero reaches integer division; radix one does not terminate.',
}


def run(command, log):
    process = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(process.stdout + process.stderr, encoding='utf-8')
    if process.returncode:
        raise ValueError(f'command failed: {log}')
    return process.stdout


def shape(value):
    if isinstance(value, list):
        return [shape(item) for item in value]
    if isinstance(value, dict):
        return {key: shape(item) for key, item in value.items() if key not in {'token', 'body'}}
    return value


def main():
    out = ROOT / 'out/renderstack-utils/final'
    out.mkdir(parents=True, exist_ok=True)
    native = collect()
    verifier_runs = []
    for configuration in ['Release', 'Debug']:
        output = run(['dotnet', 'run', '--project', PROJECT, '--configuration', configuration], out / f'{configuration}-verification.log')
        match = re.search(r'^RENDERSTACK_UTILS_MANAGED_OK checks=(\d+)$', output, re.M)
        if not match:
            raise ValueError('focused managed marker missing')
        verifier_runs.append({'configuration': configuration, 'checks': int(match[1]), 'status': 'passed',
                              'log': identity(out / f'{configuration}-verification.log')})
    contract_source = ROOT / 'tools/read_global_events_contracts.ps1'
    helper = out / 'read-selected-contracts.ps1'
    script = contract_source.read_text(encoding='utf-8-sig')
    before = 'types=@($assembly.MainModule.GetTypes() | ForEach-Object {'
    after = "types=@($assembly.MainModule.GetTypes() | Where-Object { $_.FullName -in @('RenderStackStructure.Utils.GpuCopyRangeBuilder','RenderStackStructure.Utils.GpuCopyRange','RenderStackStructure.Utils.HaltonSeq') } | ForEach-Object {"
    if script.count(before) != 1:
        raise ValueError('contract reader template changed')
    helper.write_text(script.replace(before, after), encoding='utf-8')
    contracts = out / 'selected-contracts.json'
    assembly = ROOT / 'out/managed/VerifyRenderStackUtils/Release/net9.0/GameAssembly.RenderStackUtils.Verification.dll'
    run(['pwsh', '-NoProfile', '-File', str(helper), '-CecilPath', str(GAME / 'SPT_Runtime/Mono.Cecil.dll'),
         '-OriginalPath', str(GAME / 'IL2CPP Dump/DummyDll/RenderStack.dll'), '-RecoveredPath', str(assembly),
         '-OutputPath', str(contracts)], out / 'contract-reader.log')
    original, recovered = json.loads(contracts.read_text(encoding='utf-8-sig'))
    original['types'].sort(key=lambda t: t['name'])
    recovered['types'].sort(key=lambda t: t['name'])
    if shape(original['types']) != shape(recovered['types']):
        raise ValueError(f'logical selected declaration contract differs: {contracts}')
    if len(original['types']) != 3 or sum(len(t['methods']) for t in original['types']) != 11:
        raise ValueError('logical contract count differs')
    methods, sources = [], {}
    for m in native['methods']:
        filename = 'RenderStackStructure/Utils/' + m['declaringType'].rsplit('.', 1)[-1] + '.cs'
        path = ROOT / 'src/RenderStack' / filename
        text = path.read_text(encoding='utf-8-sig')
        token = m['originalToken']
        body, header = extract_body(text, token, m['nativeRva'], NATIVE, provenance_token=f"0x{int(token, 16):X}")
        if 'UNRECOVERED IL2CPP BODY' in text:
            raise ValueError('selected complete source type still has an unknown method')
        sources[filename] = identity(path)
        bodies = [{k: b[k] for k in ['va', 'rva', 'fileOffset', 'endExclusive', 'sha256']}
                  for b in native['nativeBodies'] if token in b['originalTokens']]
        if not bodies:
            raise ValueError('member lacks native body evidence')
        methods.append({'originalToken': token, 'dummyToken': token, 'methodIndex': m['methodIndex'],
                        'typeDefinitionIndex': m['typeDefinitionIndex'], 'declaringType': m['declaringType'],
                        'sourceFile': filename, 'method': m['name'], 'signature': header.strip(),
                        'nativeRva': m['nativeRva'], 'nativeBodies': bodies,
                        'body': body, 'sourceBodyTokensSha256': hashlib.sha256(json.dumps(code_tokens(body)).encode()).hexdigest(),
                        'status': 'managed-verified', 'behavior': BEHAVIOR[int(token, 16) & 0xffffff]})
    fields_checked = 0
    for t in native['declarations']:
        filename = 'RenderStackStructure/Utils/' + t['name'] + '.cs'
        text = (ROOT / 'src/RenderStack' / filename).read_text()
        for f in t['fields']:
            if 'default' in f:
                if f['default']['value'] != 64 or not re.search(r'const\s+int\s+ItemsPerGroup\s*=\s*64\s*;', text):
                    raise ValueError('native group-size literal differs')
                fields_checked += 1
                continue
            expected = f['nativeOffset'] - (16 if t['name'] == 'GpuCopyRange' else 0)
            pattern = r'\[Token\(Token\s*=\s*"0x0?' + f"{f['token']:X}" + r'"\)\]\s*\[FieldOffset\(Offset\s*=\s*"(0x[0-9A-Fa-f]+)"\)\]'
            match = re.search(pattern, text)
            if not match or int(match[1], 16) != expected:
                raise ValueError('native field offsets differ from source annotations')
            fields_checked += 1
    if native['floatConstants'][0]['value'] != 1.0:
        raise ValueError('Halton reciprocal numerator constant differs')
    report = {'schemaVersion': 1, 'assembly': 'RenderStack', 'status': 'managed-verified', 'validationStatus': 'passed',
              'scope': 'Eleven original RenderStack utility method bodies and the complete logical declarations of three selected types.',
              'binary': native['binary'], 'metadata': native['metadata'],
              'nativeEvidence': identity(ROOT / NATIVE), 'proofTool': identity(Path(__file__)),
              'methods': methods, 'sourceFiles': [{'file': key, **value} for key, value in sorted(sources.items())],
              'reviewedTypes': [{'declaringType': t['namespace'] + '.' + t['name'],
                                 'typeDefinitionIndex': t['typeDefinitionIndex'], 'originalTypeToken': f"0x{t['token']:08X}",
                                 'fieldCount': t['field_count'], 'methodCount': t['method_count'],
                                 'sourceFile': 'RenderStackStructure/Utils/' + t['name'] + '.cs',
                                 'wholeTypeReimplemented': True, 'wholeAssemblyReimplemented': False}
                                for t in native['declarations']],
              'counts': {'types': 3, 'fields': 11, 'methods': 11, 'unknownBodiesInSelectedTypes': 0},
              'managedVerification': {'project': PROJECT, 'sourceFiles': [identity(ROOT / PROJECT), identity(ROOT / 'tools/verify-renderstack-utils/Program.cs')],
                                      'runs': verifier_runs, 'dependencyFixtures': 'No engine fixtures. Actual recovered source links against the existing provenance-checked annotation reference.'},
              'contractComparison': {'status': 'passed', 'types': 3, 'methods': 11, 'fields': 11,
                                     'fieldOffsetsAndDefaultsChecked': fields_checked, 'retainedContracts': identity(contracts),
                                     'readerTemplate': identity(contract_source), 'derivedReader': identity(helper)},
              'limitations': ['Original client/native code was read as bytes and was never loaded or executed.',
                             'Focused managed checks execute the actual three recovered source files; the full RenderStack assembly is not compiled.',
                             'Native allocation exhaustion, capacity growth after int32 overflow and the nonterminating radix-one Halton case are retained but not executed.',
                             'Annotation metadata associates original tokens; physical tokens in the isolated verifier are assigned by its compiler.']}
    target = ROOT / 'evidence/renderstack-utils-recovery.json'
    target.write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'output': str(target), 'types': 3, 'methods': 11, 'fields': 11,
                      'checksPerConfiguration': verifier_runs[0]['checks'], 'status': 'passed'}))


if __name__ == '__main__':
    main()

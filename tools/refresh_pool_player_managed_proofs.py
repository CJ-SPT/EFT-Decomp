"""Refresh current PoolTools/PlayerEnums managed proofs after formatting.

Immutable historical native reports are read only. Old PoolTools compiled files
were already overwritten; this report explicitly preserves that limitation.
"""
import argparse
import hashlib
import json
from pathlib import Path
import re
import shutil
import subprocess

ROOT = Path(__file__).resolve().parent.parent


def ident(path):
    path = Path(path)
    return {'path': str(path.resolve()), 'sha256': hashlib.sha256(path.read_bytes()).hexdigest(), 'sizeBytes': path.stat().st_size}


def load(path):
    return json.loads(Path(path).read_text(encoding='utf-8-sig'))


def run(command, log):
    value = subprocess.run(command, cwd=ROOT, capture_output=True, text=True, timeout=180)
    log.write_text(value.stdout + value.stderr, encoding='utf-8')
    if value.returncode:
        raise ValueError(f'command failed: {log}')
    return value.stdout


def changes(journal, prefixes, explicit=()):
    rows = []
    for row in journal['changedFiles']:
        rel = row['path']
        if not rel.startswith(tuple(prefixes)) and rel not in explicit:
            continue
        before = Path(journal['snapshotDirectory']) / rel
        after = ROOT / rel
        if ident(before)['sha256'] != row['beforeSha256'] or ident(after)['sha256'] != row['afterSha256']:
            raise ValueError(f'format source identity mismatch: {rel}')
        rows.append({'path': rel, 'beforeSnapshot': ident(before), 'after': ident(after), 'verification': row['verification']})
    return rows


def snapshot(path, destination):
    destination.parent.mkdir(parents=True, exist_ok=True)
    shutil.copy2(path, destination)
    return ident(destination)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--format-journal', type=Path, required=True)
    args = parser.parse_args()
    journal = load(args.format_journal)
    if journal['status'] != 'passed' or journal['skipSyntaxTreeValidation'] or journal['exitCode']:
        raise ValueError('formatter syntax validation did not pass')
    jid = ident(args.format_journal)
    out = ROOT / 'out/current-managed-validation'
    out.mkdir(parents=True, exist_ok=True)
    pool_path = ROOT / 'evidence/pool-tools-validation.json'
    pool = load(pool_path)
    if pool.get('formatRevision', {}).get('journal', {}).get('sha256') == jid['sha256']:
        revision = pool['formatRevision']
    else:
        old_id = ident(pool_path)
        archive = ROOT / 'out/recovery-history/pool-tools-validation' / old_id['sha256']
        archive.mkdir(parents=True, exist_ok=True)
        if not (archive / 'report.json').exists():
            shutil.copy2(pool_path, archive / 'report.json')
        if ident(archive / 'report.json')['sha256'] != old_id['sha256']:
            raise ValueError('old PoolTools report archival identity differs')
        previous_outputs = []
        for role in ['compiledManagedAssembly', 'verifierAssembly']:
            old = pool[role]
            old_path = Path(old['path'])
            available = old_path.is_file() and ident(old_path)['sha256'] == old['sha256']
            row = {'role': role, 'recordedIdentity': old,
                'availability': 'archived' if available else 'unavailable; prior mutable output overwritten before refresh'}
            if available:
                row['snapshot'] = snapshot(old_path, archive / 'files' / old_path.relative_to(ROOT))
            previous_outputs.append(row)
        revision = {'kind': 'format-only-current-managed-proof-refresh', 'journal': jid,
            'previousReport': ident(archive / 'report.json'),
            'sourceInputChanges': changes(journal, ['src/PoolTools/', 'tools/verify-pool-tools/'], ['Directory.Build.props']),
            'previousMutableCompiledOutputs': previous_outputs,
            'compiledPrePostIlEquivalence': 'not established; prior mutable compiled outputs were unavailable. Current declaration/behavior verification reran.',
            'nativeReportsUnchanged': True}
    for key in ['originalContract', 'nativeBehaviorEvidence']:
        record = pool[key]
        if ident(record['path'])['sha256'] != record['sha256']:
            raise ValueError('immutable PoolTools native evidence changed')
    run(['dotnet', 'build', 'src/PoolTools/PoolTools.csproj', '-c', 'Release'], out / 'pool-build.log')
    text = run(['dotnet', 'run', '--project', 'tools/verify-pool-tools/VerifyPoolTools.csproj', '-c', 'Release', '--', str(ROOT)], out / 'pool-verification.log')
    marker = re.search(r'^POOL_TOOLS_MANAGED_OK scenarios=(\d+) checks=(\d+) methods=(\d+)$', text, re.M)
    if marker is None or tuple(map(int, marker.groups())) != (16, 151, 9):
        raise ValueError('PoolTools expected managed marker missing')
    run(['python', '-m', 'unittest', 'discover', '-s', 'tools', '-p', 'test_pool_tools_behavior.py', '-v'], out / 'pool-reader-tests.log')
    pool['sourceInputs'] = [ident(row['path']) for row in pool['sourceInputs']]
    pool['readerInputs'] = [ident(Path(__file__))]
    pool['managedVerification'].update({'marker': marker.group(0), 'log': ident(out / 'pool-verification.log'),
        'buildLog': ident(out / 'pool-build.log'), 'checks': 151, 'scenarios': 16})
    pool['compiledManagedAssembly'] = snapshot(ROOT / 'out/managed/PoolTools/Release/netstandard2.1/PoolTools.dll', out / 'PoolTools/PoolTools.dll')
    pool['verifierAssembly'] = snapshot(ROOT / 'out/managed/VerifyPoolTools/Release/net9.0/GameAssembly.PoolTools.Verification.dll', out / 'PoolTools/GameAssembly.PoolTools.Verification.dll')
    pool['nativeReaderRegressionTests'].update({'log': ident(out / 'pool-reader-tests.log')})
    pool['formatRevision'] = revision
    pool['schemaVersion'] = 3
    pool_path.write_text(json.dumps(pool, indent=2) + '\n', encoding='utf-8')

    player_path = ROOT / 'evidence/player-enums-managed-validation.json'
    history_paths = ['evidence/behavioral-slice.json', 'evidence/player-enums-contract-validation.json']
    history_ids = [ident(ROOT / path) for path in history_paths]
    run(['pwsh', '-NoProfile', '-File', 'tools/Test-PlayerEnumsSlice.ps1'], out / 'player-runner.log')
    result_path = ROOT / 'out/managed-verification/result.json'
    result = load(result_path)
    checked = result['managedVerification']
    if checked['exitCode'] or checked['cases'] != 65678 or checked['contractChecks'] != 890:
        raise ValueError('PlayerEnums expected behavior/contract results differ')
    for record in history_ids:
        if ident(record['path'])['sha256'] != record['sha256']:
            raise ValueError('historical PlayerEnums report changed')
    source = [ident(ROOT / row['path']) for row in result['sourceFiles']]
    for old, current in zip(result['sourceFiles'], source):
        if old['sha256'] != current['sha256']:
            raise ValueError('PlayerEnums source changed during validation')
    player = {'schemaVersion': 1, 'assembly': 'PlayerEnums',
        'scope': 'Current formatted managed source behavior/declaration validation. Historical native proofs are immutable and are not refreshed or reclassified.',
        'status': 'managed-verified', 'historicalNativeEvidence': history_ids,
        'nativeInspection': {'nativeBinary': result['nativeBinary'], 'seed': result['seed'], 'method': result['method']},
        'sourceInputs': source, 'readerInputs': [ident(Path(__file__))],
        'managedVerification': dict(checked, log=ident(ROOT / checked['log']), runnerLog=ident(out / 'player-runner.log'),
            result=snapshot(result_path, out / 'PlayerEnums/result.json')),
        'compiledManagedAssembly': snapshot(ROOT / 'out/managed-verification/bin/PlayerEnums/release/PlayerEnums.dll', out / 'PlayerEnums/PlayerEnums.dll'),
        'verifierAssembly': snapshot(ROOT / 'out/managed-verification/bin/VerifyPlayerEnums/release/GameAssembly.PlayerEnums.Verification.dll', out / 'PlayerEnums/GameAssembly.PlayerEnums.Verification.dll'),
        'coverage': {'originalTypesIncludingCompilerModule': 14, 'originalMethods': 3, 'originalFields': 275,
            'authoredBehaviorMethod': 'CollidersHelper.IsHeadCollider', 'compilerPatternConstructors': 2},
        'formatRevision': {'kind': 'current-managed-validation-after-format', 'journal': jid,
            'sourceInputChanges': changes(journal, ['src/PlayerEnums/', 'tools/verify-player-enums/', 'probe/Unity/Assets/PlayerEnums'], ['Directory.Build.props']),
            'historicalNativeSourceInputsRewritten': False,
            'compiledPrePostIlEquivalence': 'not claimed by this current-only report; declaration and native-byte interpretation checks reran.'},
        'executionBoundary': result['executionBoundary'],
        'limitations': result['limitations'] + ['Historical IL2CPP/client proof statuses are not newly established by this managed rerun.']}
    player_path.write_text(json.dumps(player, indent=2) + '\n', encoding='utf-8')
    print(json.dumps({'pool': {'checks': 151, 'scenarios': 16, 'report': ident(pool_path)},
        'player': {'cases': 65678, 'contracts': 890, 'report': ident(player_path)}, 'historicalReportsUnchanged': True}))


if __name__ == '__main__':
    main()

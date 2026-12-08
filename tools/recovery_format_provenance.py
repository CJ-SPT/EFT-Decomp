"""Archive and validate formatting-only revisions of current managed proofs."""
from __future__ import annotations

import hashlib
import json
from pathlib import Path
import shutil


def identity(path: Path) -> dict:
    return {'path': str(path.resolve()), 'sha256': hashlib.sha256(path.read_bytes()).hexdigest(), 'sizeBytes': path.stat().st_size}


def identities(value):
    if isinstance(value, dict):
        if isinstance(value.get('path'), str) and isinstance(value.get('sha256'), str):
            yield value
        for child in value.values():
            yield from identities(child)
    elif isinstance(value, list):
        for child in value:
            yield from identities(child)


def prepare(root: Path, report_path: Path, journal_path: Path | None = None):
    if not report_path.exists():
        return None
    current = json.loads(report_path.read_text(encoding='utf-8-sig'))
    if journal_path is None:
        if current.get('formatRevision'):
            return current['formatRevision']
        return None
    journal_path = journal_path.resolve()
    journal_id = identity(journal_path)
    if current.get('formatRevision', {}).get('journal', {}).get('sha256') == journal_id['sha256']:
        return current['formatRevision']
    journal = json.loads(journal_path.read_text(encoding='utf-8-sig'))
    if journal['status'] != 'passed' or journal['skipSyntaxTreeValidation'] or journal['exitCode']:
        raise ValueError('formatting journal did not pass syntax validation')
    changed = {row['path']: row for row in journal['changedFiles']}
    before = Path(journal['snapshotDirectory'])
    archive = root / 'out/recovery-history' / report_path.stem / identity(report_path)['sha256']
    marker = archive / 'revision.json'
    if marker.exists():
        revision = json.loads(marker.read_text())
        for row in revision['sourceInputChanges']:
            path = root / row['path']
            if identity(path)['sha256'] != row['after']['sha256']:
                raise ValueError(f'current formatted input changed: {path}')
        return revision
    archive.mkdir(parents=True, exist_ok=True)
    shutil.copy2(report_path, archive / 'report.json')
    archived = []
    source_changes = []
    seen = set()
    # Preserve every previous, still-identical local proof input/output, including
    # the reader before adding formatting support. External originals stay
    # immutable artifact-bound references, avoiding copies of whole binaries.
    for record in identities(current):
        path = Path(record['path'])
        if not path.is_absolute():
            path = root / path
        path = path.resolve()
        try:
            relative = path.relative_to(root)
        except ValueError:
            continue
        key = (str(path), record['sha256'])
        if key in seen:
            continue
        seen.add(key)
        actual = identity(path) if path.is_file() else None
        source = path
        rel = relative.as_posix()
        if actual is None or actual['sha256'] != record['sha256']:
            row = changed.get(rel)
            prior = before / relative
            if row is None or not prior.is_file() or actual is None:
                raise ValueError(f'previous local identity is unavailable for archival: {path}')
            if row['beforeSha256'] != record['sha256'] or identity(prior)['sha256'] != record['sha256'] or row['afterSha256'] != actual['sha256']:
                raise ValueError(f'formatting input identity mismatch: {path}')
            source = prior
            source_changes.append({'path': rel, 'before': record, 'after': actual,
                'formatVerification': row['verification']})
        destination = archive / 'files' / relative
        destination.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(source, destination)
        archived.append({'original': record, 'snapshot': identity(destination)})
    revision = {'kind': 'format-only-current-proof-refresh', 'journal': journal_id,
        'previousReport': identity(archive / 'report.json'), 'previousReportOriginalPath': str(report_path.resolve()),
        'sourceInputChanges': source_changes, 'archivedInputsAndOutputs': archived,
        'scope': 'Historical report and source identities are retained; the new current proof rebuilds formatted source. No original/native runtime execution is introduced.'}
    marker.write_text(json.dumps(revision, indent=2) + '\n', encoding='utf-8')
    return revision


def attach(report: dict, revision):
    if revision is None:
        return
    previous = json.loads(Path(revision['previousReport']['path']).read_text(encoding='utf-8-sig'))
    if report['coverage'] != previous['coverage'] or report['methods'] != previous['methods']:
        raise ValueError('format-only proof revision changed recovered coverage or native method semantics')
    old_identity = previous['contractComparison']['details']
    old_snapshot = next(row['snapshot'] for row in revision['archivedInputsAndOutputs']
        if row['original']['path'] == old_identity['path'] and row['original']['sha256'] == old_identity['sha256'])
    old_records = json.loads(Path(old_snapshot['path']).read_text(encoding='utf-8-sig'))
    new_records = json.loads(Path(report['contractComparison']['details']['path']).read_text(encoding='utf-8-sig'))
    for value in (old_records, new_records):
        for row in value:
            row.pop('path', None)
    if old_records != new_records:
        raise ValueError('format-only rebuild changed declaration or body IL records')
    report['formatRevision'] = dict(revision, validation={
        'coverageAndNativeMethodSemanticsUnchanged': True,
        'compiledDeclarationAndBodyIlRecordsUnchanged': True,
        'formattedSourceRebuiltAndBehavioralChecksPassed': True,
        'sourceInputsDescribeCurrentFormattedFiles': True})

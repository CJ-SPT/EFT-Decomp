"""Guards for archival and formatting-only managed proof revisions."""
import json
from pathlib import Path
import sys
import tempfile
import unittest

sys.path.insert(0, str(Path(__file__).resolve().parent))
from recovery_format_provenance import attach, identity, prepare


class FormatProofTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)
        self.source = self.root / 'src/A.cs'
        self.source.parent.mkdir()
        self.source.write_text('class A { }\n')
        self.before = identity(self.source)
        self.before_bytes = self.source.read_bytes()
        self.contract = self.root / 'out/contracts.json'
        self.contract.parent.mkdir()
        self.body = [{'path': 'old.dll', 'types': [{'methods': [{'body': ['ret']}]}]}]
        self.contract.write_text(json.dumps(self.body))
        self.report = self.root / 'evidence/recovery.json'
        self.report.parent.mkdir()
        self.old = {'coverage': {'methods': 1}, 'methods': [{'originalToken': '0x06000001'}],
                    'sourceInputs': [self.before], 'contractComparison': {'details': identity(self.contract)}}
        self.report.write_text(json.dumps(self.old))
        self.snapshots = self.root / 'out/formatting/before'
        (self.snapshots / 'src').mkdir(parents=True)
        (self.snapshots / 'src/A.cs').write_bytes(self.source.read_bytes())
        self.source.write_text('class A\n{\n}\n')
        self.after = identity(self.source)
        self.journal = self.root / 'out/formatting/formatting.json'
        self.journal_value = {'status': 'passed', 'skipSyntaxTreeValidation': False, 'exitCode': 0,
            'snapshotDirectory': str(self.snapshots), 'changedFiles': [{'path': 'src/A.cs',
            'beforeSha256': self.before['sha256'], 'afterSha256': self.after['sha256'],
            'verification': 'C# syntax-tree validation enabled'}]}
        self.write_journal()

    def write_journal(self):
        self.journal.write_text(json.dumps(self.journal_value))

    def rebuilt(self):
        return dict(self.old, sourceInputs=[identity(self.source)],
                    contractComparison={'details': identity(self.contract)})

    def test_archives_old_source_and_retains_logical_il_identity(self):
        revision = prepare(self.root, self.report, self.journal)
        archived = next(row for row in revision['archivedInputsAndOutputs']
                        if row['original']['path'] == str(self.source.resolve()))
        self.assertEqual(Path(archived['snapshot']['path']).read_bytes(), self.before_bytes)
        self.body[0]['path'] = 'new.dll'
        self.contract.write_text(json.dumps(self.body))
        current = self.rebuilt()
        attach(current, revision)
        self.assertTrue(current['formatRevision']['validation']['compiledDeclarationAndBodyIlRecordsUnchanged'])
        self.assertEqual(len(revision['sourceInputChanges']), 1)
        self.assertEqual(prepare(self.root, self.report, self.journal), revision)

    def test_rejects_disabled_syntax_validation(self):
        self.journal_value['skipSyntaxTreeValidation'] = True
        self.write_journal()
        with self.assertRaisesRegex(ValueError, 'syntax validation'):
            prepare(self.root, self.report, self.journal)

    def test_rejects_current_source_hash_drift(self):
        self.source.write_text('class Different {}')
        with self.assertRaisesRegex(ValueError, 'identity mismatch'):
            prepare(self.root, self.report, self.journal)

    def test_rejects_before_snapshot_hash_drift(self):
        (self.snapshots / 'src/A.cs').write_text('wrong snapshot')
        with self.assertRaisesRegex(ValueError, 'identity mismatch'):
            prepare(self.root, self.report, self.journal)

    def test_rejects_compiled_body_change(self):
        revision = prepare(self.root, self.report, self.journal)
        self.body[0]['types'][0]['methods'][0]['body'] = ['ldc.i4.0', 'ret']
        self.contract.write_text(json.dumps(self.body))
        with self.assertRaisesRegex(ValueError, 'body IL'):
            attach(self.rebuilt(), revision)

    def test_rejects_recovery_coverage_change(self):
        revision = prepare(self.root, self.report, self.journal)
        current = self.rebuilt()
        current['coverage'] = {'methods': 2}
        with self.assertRaisesRegex(ValueError, 'coverage'):
            attach(current, revision)


if __name__ == '__main__':
    unittest.main()

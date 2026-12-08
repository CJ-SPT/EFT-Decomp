"""Failure guards for merging independently recovered RenderStack slices."""
import json
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

from update_renderstack_coverage import collect_methods, encoded, encoded_for, prepare


class SliceMergeTests(unittest.TestCase):
    def setUp(self):
        self.temporary = TemporaryDirectory()
        self.addCleanup(self.temporary.cleanup)
        self.root = Path(self.temporary.name)
        source = self.root / "src/RenderStack/Volumes"
        source.mkdir(parents=True)
        (source / "Example.cs").write_text("class Example {}", encoding="utf-8")
        self.proof = {"assembly": "RenderStack", "status": "managed-verified", "binary": {"sha256": "target"},
            "methods": [{"originalToken": "0x6000011", "dummyToken": "0x6000022", "sourceFile": "Volumes/Example.cs"}]}

    def save(self, name="proof.json"):
        (self.root / name).write_text(json.dumps(self.proof), encoding="utf-8")
        return name

    def test_distinct_original_and_dummy_tokens_are_retained(self):
        methods, proofs = collect_methods(self.root, [self.save()], "target")
        self.assertEqual(methods["0x06000011"]["dummyToken"], "0x06000022")
        self.assertEqual(proofs[0]["path"], "proof.json")

    def test_existing_json_line_endings_and_bom_are_retained(self):
        path = self.root / "owned.json"
        path.write_bytes(b'\xef\xbb\xbf{\r\n  "value": 1\r\n}\r\n')
        result = encoded_for(path, {"value": 2})
        self.assertEqual(result, b'\xef\xbb\xbf{\r\n  "value": 2\r\n}\r\n')

    def test_unverified_slice_cannot_promote_members(self):
        self.proof["status"] = "native-reviewed"
        with self.assertRaisesRegex(ValueError, "not managed-verified"):
            collect_methods(self.root, [self.save()], "target")

    def test_other_native_target_cannot_promote_members(self):
        with self.assertRaisesRegex(ValueError, "target identity differs"):
            collect_methods(self.root, [self.save()], "other-target")

    def test_source_changed_after_verification_is_rejected(self):
        self.proof["sourceFiles"] = [{"sourceFile": "Volumes/Example.cs", "afterSha256": "old-hash"}]
        with self.assertRaisesRegex(ValueError, "source changed after verification"):
            collect_methods(self.root, [self.save()], "target")

    def test_duplicate_member_in_independent_slices_is_rejected(self):
        paths = [self.save("first.json"), self.save("second.json")]
        with self.assertRaisesRegex(ValueError, "multiple slices"):
            collect_methods(self.root, paths, "target")

    def test_absolute_source_identity_changed_after_verification_is_rejected(self):
        self.proof["sources"] = [{"path": str(self.root / "src/RenderStack/Volumes/Example.cs"), "sha256": "old-hash"}]
        with self.assertRaisesRegex(ValueError, "source changed after verification"):
            collect_methods(self.root, [self.save()], "target")

    def test_absolute_source_identity_cannot_escape_renderstack(self):
        self.proof["sources"] = [{"path": str(self.root / "outside.cs"), "sha256": "old-hash"}]
        with self.assertRaisesRegex(ValueError, "outside RenderStack"):
            collect_methods(self.root, [self.save()], "target")

    def test_source_path_cannot_escape_renderstack(self):
        self.proof["methods"][0]["sourceFile"] = "../../outside.cs"
        (self.root / "outside.cs").write_text("", encoding="utf-8")
        with self.assertRaisesRegex(ValueError, "outside source file"):
            collect_methods(self.root, [self.save()], "target")

    def test_abstract_declaration_cannot_be_counted_as_body(self):
        self.proof["methods"][0]["abstract"] = True
        with self.assertRaisesRegex(ValueError, "abstract declaration"):
            collect_methods(self.root, [self.save()], "target")


class CoveragePublicationTests(unittest.TestCase):
    def setUp(self):
        self.temporary = TemporaryDirectory()
        self.addCleanup(self.temporary.cleanup)
        self.root = Path(self.temporary.name)
        for directory in ["src/RenderStack", "evidence", "tools"]:
            (self.root / directory).mkdir(parents=True)
        (self.root / "tools/update_renderstack_coverage.py").write_text("# fixture", encoding="utf-8")
        (self.root / "src/RenderStack/Example.cs").write_text(
            '// Reimplemented token=0x06000001.\nreturn 7;\n'
            'throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000002");\n', encoding="utf-8")
        self.status = {"assembly": "RenderStack", "role": "declaration", "limitations": ["declarations"],
            "projectPath": "src/RenderStack/RenderStack.csproj", "originalCounts": {"types": 1, "methods": 3, "fields": 1},
            "counts": {"methods": 3, "rewrittenBodies": 2, "preservedDeclarations": 1},
            "coverage": {"verifiedUnrecoveredMethodMarkers": 2}}
        self.save("src/RenderStack/.source-status.json", self.status)
        self.save("src/RenderStack/.unrecovered-methods.json", {"methods": [
            {"originalToken": "0x6000001", "dummyToken": "0x6000001", "declaringType": "Example",
                "sourceFiles": ["Example.cs"], "status": "unrecovered-explicit-throw"},
            {"originalToken": "0x6000002", "dummyToken": "0x6000002", "declaringType": "Example",
                "sourceFiles": ["Example.cs"], "status": "unrecovered-explicit-throw"},
            {"originalToken": "0x6000003", "dummyToken": "0x6000003", "declaringType": "Example",
                "sourceFiles": ["Example.cs"], "status": "declaration-preserved"}]})
        self.save("src/manifest.json", {"projects": [self.status], "counts": {"reviewedMemberMethods": 0,
            "explicitUnrecoveredMethods": 2, "preservedDeclarationMethods": 1, "nativeMethodsRepresented": 3}})
        self.save("src/.generation-ledger.json", {"files": {"RenderStack/Example.cs": "generated",
            "RenderStack/.source-status.json": "generated", "RenderStack/.unrecovered-methods.json": "generated"}})
        self.save("evidence/member-ledger.json", {"targetSha256": "target", "records": [], "partialTypeCoverage": [],
            "partialAssemblies": [], "sourceCoverageInputs": [], "coverageTotals": {"externalDllDependencies": 118}, "batchProofs": {}})
        self.save("evidence/proof.json", {"assembly": "RenderStack", "status": "managed-verified", "binary": {"sha256": "target"},
            "methods": [{"originalToken": "0x6000001", "dummyToken": "0x6000001", "sourceFile": "Example.cs",
                "declaringType": "Example", "typeDefinitionIndex": 5, "methodIndex": 6, "method": "get_Value()",
                "nativeRva": "0x1234", "statement": "return 7;"}]})

    def save(self, relative, value):
        (self.root / relative).write_bytes(encoded(value))

    def test_promoted_file_leaves_generator_ownership_and_retains_unknowns(self):
        writes, summary = prepare(self.root, ["evidence/proof.json"])
        status = writes[self.root / "src/RenderStack/.source-status.json"]
        ownership = writes[self.root / "src/.generation-ledger.json"]["files"]
        self.assertEqual(status["role"], "mixed")
        self.assertEqual(status["protectedFiles"], ["Example.cs"])
        self.assertNotIn("RenderStack/Example.cs", ownership)
        self.assertNotIn("RenderStack/.source-status.json", ownership)
        self.assertIn("RenderStack/.unrecovered-methods.json", ownership)
        self.assertEqual(summary["sourceMethodPartition"], {"reviewed": 1, "explicitUnknown": 1,
            "preservedUnreviewedDeclarations": 1, "total": 3})
        self.assertFalse(status["defaultSolutionBuild"])

    def test_reapplying_same_verified_slices_is_idempotent(self):
        writes, first = prepare(self.root, ["evidence/proof.json"])
        for path, value in writes.items():
            path.write_bytes(encoded(value))
        second_writes, second = prepare(self.root, ["evidence/proof.json"])
        self.assertEqual(writes, second_writes)
        self.assertEqual(first, second)

    def test_reviewed_body_cannot_keep_an_unknown_marker(self):
        path = self.root / "src/RenderStack/Example.cs"
        path.write_text(path.read_text() + '// UNRECOVERED IL2CPP BODY dummyToken=0x06000001\n', encoding="utf-8")
        with self.assertRaisesRegex(ValueError, "markers differ"):
            prepare(self.root, ["evidence/proof.json"])

    def complete_type_claim(self):
        path = self.root / "evidence/proof.json"
        proof = json.loads(path.read_text())
        proof["reviewedTypes"] = [{"declaringType": "Example", "typeDefinitionIndex": 5,
            "originalTypeToken": "0x02000001", "sourceFile": "Example.cs", "fieldCount": 1, "methodCount": 3}]
        self.save("src/RenderStack/.type-reference-map.json", {"types": [{"originalToken": "0x02000001",
            "name": "Example", "primarySourcePath": "Example.cs"}]})
        return proof

    def test_whole_type_needs_independent_declaration_contract(self):
        self.save("evidence/proof.json", self.complete_type_claim())
        with self.assertRaisesRegex(ValueError, "lacks a passed declaration contract"):
            prepare(self.root, ["evidence/proof.json"])

    def test_whole_type_cannot_hide_other_unknown_bodies(self):
        proof = self.complete_type_claim()
        proof["contractComparison"] = {"status": "passed"}
        self.save("evidence/proof.json", proof)
        with self.assertRaisesRegex(ValueError, "does not cover every original method"):
            prepare(self.root, ["evidence/proof.json"])


if __name__ == "__main__":
    unittest.main()

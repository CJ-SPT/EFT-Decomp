"""Focused failure checks for mixed member classification and source protection."""
from collections import Counter
from copy import deepcopy
from pathlib import Path
from tempfile import TemporaryDirectory
import unittest

from check_source_workspace import checked_mixed_members, checked_partition, checked_bcl_scopes, checked_file_record, inspect_method_states, checked_math_implementation, checked_implementation_boundary


class MethodStatesTests(unittest.TestCase):
    def setUp(self):
        self.project = {"assembly": "Example", "counts": {"methods": 3, "rewrittenBodies": 2,
            "preservedDeclarations": 1}, "coverage": {"verifiedUnrecoveredMethodMarkers": 1},
            "reviewedMembers": {"0x06000003": {"dummyToken": "0x06000013", "status": "managed-verified"}}}
        self.mapping = {"methods": [
            {"originalToken": "0x06000001", "dummyToken": "0x06000011", "status": "unrecovered-explicit-throw"},
            {"originalToken": "0x06000002", "dummyToken": "0x06000012", "status": "declaration-preserved"},
            {"originalToken": "0x06000003", "dummyToken": "0x06000013", "status": "reviewed"}]}

    def check(self, primary=None, auxiliary=None):
        return inspect_method_states(self.project, self.mapping,
            Counter({"0x06000011": 1}) if primary is None else primary,
            Counter() if auxiliary is None else auxiliary)

    def test_partial_review_counts_member_once(self):
        result = self.check()
        self.assertEqual((result["explicitUnrecoveredMethods"], result["preservedDeclarationMethods"],
            result["reviewedMixedMethods"]), (1, 1, 1))

    def test_auxiliary_views_do_not_inflate_member_count(self):
        result = self.check(auxiliary=Counter({"0x06000011": 2}))
        self.assertEqual(result["explicitUnrecoveredMethods"], 1)
        self.assertEqual(result["duplicateAuxiliaryMarkerViews"], 2)

    def test_auxiliary_only_marker_is_counted(self):
        result = self.check(primary=Counter(), auxiliary=Counter({"0x06000011": 1}))
        self.assertEqual(result["auxiliaryOnlyMethodViews"], 1)
        self.assertEqual(result["duplicateAuxiliaryMarkerViews"], 0)

    def test_reviewed_method_cannot_keep_unknown_marker(self):
        with self.assertRaisesRegex(ValueError, "markers differ"):
            self.check(primary=Counter({"0x06000011": 1, "0x06000013": 1}))

    def test_reviewed_member_cannot_remain_unrecovered(self):
        self.mapping["methods"][2]["status"] = "unrecovered-explicit-throw"
        with self.assertRaisesRegex(ValueError, "still classified unrecovered"):
            self.check()

    def test_original_and_dummy_tokens_are_distinct_contracts(self):
        self.project["reviewedMembers"]["0x06000003"]["dummyToken"] = "0x06000003"
        with self.assertRaisesRegex(ValueError, "mapping differs"):
            self.check()

    def test_duplicate_native_member_is_rejected(self):
        self.mapping["methods"].append(deepcopy(self.mapping["methods"][0]))
        with self.assertRaisesRegex(ValueError, "duplicate method map token"):
            self.check()

    def test_stale_aggregate_cannot_hide_reviewed_method(self):
        self.project["coverage"]["verifiedUnrecoveredMethodMarkers"] = 2
        with self.assertRaisesRegex(ValueError, "marker count is stale"):
            self.check()

    def test_preserved_declaration_is_not_a_recovered_body(self):
        self.mapping["methods"][1]["status"] = "reviewed"
        with self.assertRaisesRegex(ValueError, "unclassified method state"):
            self.check()


class SourceProtectionTests(unittest.TestCase):
    def test_source_cannot_import_implementation_through_verifier_chain(self):
        projects = {"game": "src/Game/Game.csproj", "middle": "tools/verify-other/Other.csproj", "math": "tools/verify-math/Math.csproj"}
        for graph in [{"game": ["math"]}, {"game": ["middle"], "middle": ["math"]}]:
            with self.assertRaisesRegex(ValueError, "enters a game project's dependency closure"):
                checked_implementation_boundary(projects, graph, {"math"})

    def test_verifier_can_use_math_while_source_cycle_stays_separate(self):
        projects = {"game": "src/Game/Game.csproj", "other": "src/Other/Other.csproj", "test": "tools/verify-other/Other.csproj", "math": "tools/verify-math/Math.csproj"}
        checked_implementation_boundary(projects, {"game": ["other"], "other": ["game"], "test": ["game", "math"]}, {"math"})

    def test_math_implementation_permission_does_not_extend_to_game_projects(self):
        root = Path("example-root").resolve()
        with self.assertRaisesRegex(ValueError, "unsupported managed math implementation reference scope"):
            checked_math_implementation(root, root / "evidence/renderstack-math-reference-contracts.json",
                                        root / "src/RenderStack/RenderStack.csproj", {})

    def test_math_implementation_proof_cannot_be_redirected(self):
        root = Path("example-root").resolve()
        with self.assertRaisesRegex(ValueError, "unsupported managed math implementation reference scope"):
            checked_math_implementation(root, root / "evidence/other.json",
                                        root / "tools/verify-renderstack-zone-geometry/VerifyRenderStackZoneGeometry.csproj", {})

    def test_math_implementation_requires_passed_il_derived_contract(self):
        import json
        with TemporaryDirectory() as temporary:
            root = Path(temporary)
            proof = root / "evidence/renderstack-math-reference-contracts.json"
            proof.parent.mkdir()
            project = root / "tools/verify-renderstack-zone-geometry/VerifyRenderStackZoneGeometry.csproj"
            for value in [{"status": "failed", "requiredApiFromVerifierIL": True}, {"status": "passed"}]:
                proof.write_text(json.dumps(value), encoding="utf-8")
                with self.assertRaisesRegex(ValueError, "lacks a passed required-API comparison"):
                    checked_math_implementation(root, proof, project, {})

    def test_only_framework_scopes_can_be_retargeted(self):
        checked_bcl_scopes(['mscorlib, Version=4.0.0.0','System.Private.CoreLib, Version=8.0.0.0'])
        with self.assertRaisesRegex(ValueError,"non-permitted"):
            checked_bcl_scopes(['UnityEngine.CoreModule, Version=0.0.0.0'])
        with self.assertRaisesRegex(ValueError,"non-permitted"):
            checked_bcl_scopes([])

    def test_proof_hash_cannot_authorize_another_path(self):
        with TemporaryDirectory() as temporary:
            path=Path(temporary)/'original.dll';path.write_bytes(b'not executed')
            with self.assertRaisesRegex(ValueError,"path differs"):
                checked_file_record({'path':str(path),'sha256':'0','sizeBytes':12},path.parent/'other.dll')
            with self.assertRaisesRegex(ValueError,"hash/size differs"):
                checked_file_record({'path':str(path),'sha256':'0','sizeBytes':12},path)

    def test_sources_and_dlls_form_complete_original_partition(self):
        self.assertEqual(checked_partition({'Game','Library'}, {'sourceAssemblies':['Game'],
            'dllAssemblies':['Library']}), ({'Game'},{'Library'}))

    def test_original_cannot_have_both_source_project_and_external_dll_role(self):
        with self.assertRaisesRegex(ValueError, "disjoint complete"):
            checked_partition({'Game','Library'}, {'sourceAssemblies':['Game','Library'],
                'dllAssemblies':['Library']})

    def test_original_identity_cannot_disappear_during_dll_migration(self):
        with self.assertRaisesRegex(ValueError, "disjoint complete"):
            checked_partition({'Game','Library'}, {'sourceAssemblies':['Game'],'dllAssemblies':[]})

    def test_duplicate_library_identity_is_rejected(self):
        with self.assertRaisesRegex(ValueError, "duplicate source/DLL"):
            checked_partition({'Game','Library'}, {'sourceAssemblies':['Game'],
                'dllAssemblies':['Library','Library']})

    def test_reviewed_source_must_be_explicitly_protected(self):
        with TemporaryDirectory() as temporary:
            directory = Path(temporary)
            (directory/"Thing.cs").write_text("class Thing {}", encoding="utf-8")
            project = {"protectedFiles": [], "reviewedMembers": {"0x06000001": {
                "sourceFile": "Thing.cs", "dummyToken": "0x06000010", "status": "managed-verified"}}}
            with self.assertRaisesRegex(ValueError, "not protected"):
                checked_mixed_members(project, directory)
            project["protectedFiles"] = ["Thing.cs"]
            self.assertEqual(len(checked_mixed_members(project,directory)), 1)

    def test_protected_path_cannot_escape_assembly(self):
        with TemporaryDirectory() as temporary:
            root = Path(temporary)
            directory = root/"Example"
            directory.mkdir()
            (root/"Other.cs").write_text("class Other {}", encoding="utf-8")
            project = {"protectedFiles": ["../Other.cs"], "reviewedMembers": {"0x06000001": {
                "sourceFile": "../Other.cs", "dummyToken": "0x06000010", "status": "managed-verified"}}}
            with self.assertRaisesRegex(ValueError, "outside source file"):
                checked_mixed_members(project,directory)


if __name__ == "__main__":
    unittest.main()

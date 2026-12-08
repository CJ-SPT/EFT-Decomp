"""Mutation checks for canonical PlayerEnums contract comparisons."""
import copy
import json
from pathlib import Path
import unittest

import verify_player_enums_contract as verifier


class CanonicalContractTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        project = Path(__file__).resolve().parent.parent
        cls.reference = json.loads((project / "evidence/type-contracts.json").read_text())

    def test_reference_matches_itself(self):
        self.assertEqual(verifier.compare(self.reference, self.reference)["status"], "passed")

    def test_index_address_token_and_order_remapping_preserves_contract(self):
        candidate = copy.deepcopy(self.reference)
        token_map = {}
        for c in candidate["selectedContracts"]:
            c["typeDefinitionIndex"] += 999
            c["byvalType"]["index"] += 999
            c["sizes"]["va"] = "0x12340000"
            old = c["token"]
            c["token"] += 1000
            token_map[f"0x{old:08X}"] = f"0x{c['token']:08X}"
            for field in c["fields"]:
                field["fieldIndex"] += 999
                old = field["token"]
                field["token"] += 2000
                token_map[f"0x{old:08X}"] = f"0x{field['token']:08X}"
            for method in c["methods"]:
                method["methodIndex"] += 999
                old = method["token"]
                method["token"] += 3000
                token_map[f"0x{old:08X}"] = f"0x{method['token']:08X}"
                method["nativeReference"]["rva"] = "0x123456"
                for param in method["parameters"]:
                    old = param["token"]
                    param["token"] += 4000
                    token_map[f"0x{old:08X}"] = f"0x{param['token']:08X}"
            c["fields"].reverse()
            c["methods"].reverse()
        for group in candidate["customAttributes"]:
            group["ownerToken"] = token_map.get(group["ownerToken"], group["ownerToken"])
            group["attributes"].reverse()
        candidate["selectedContracts"].reverse()
        candidate["customAttributes"].reverse()
        self.assertEqual(verifier.compare(self.reference, candidate)["status"], "passed")

    def test_missing_type_is_reported(self):
        candidate = copy.deepcopy(self.reference)
        candidate["selectedContracts"] = [c for c in candidate["selectedContracts"] if c["name"] != "ETagFilter"]
        result = verifier.compare(self.reference, candidate)
        self.assertIn("ETagFilter", result["missingTypes"])
        self.assertEqual(result["status"], "failed")

    def test_float_bits_are_checked_independently_of_decimal_text(self):
        candidate = copy.deepcopy(self.reference)
        c = next(c for c in candidate["selectedContracts"] if c["name"] == "PlayerConstants")
        c["fields"][0]["default"]["rawBytes"] = "01005041"
        result = verifier.compare(self.reference, candidate)
        self.assertTrue(any(m["contract"].endswith("SHOT_MAX_FLY_TIME.default") for m in result["mismatches"]))

    def test_method_parameter_names_are_checked(self):
        candidate = copy.deepcopy(self.reference)
        c = next(c for c in candidate["selectedContracts"] if c["name"] == "CollidersHelper")
        c["methods"][0]["parameters"][0]["name"] = "differentName"
        result = verifier.compare(self.reference, candidate)
        self.assertTrue(any(m["contract"].endswith(".parameterNames") for m in result["mismatches"]))

    def test_layout_change_is_reported(self):
        candidate = copy.deepcopy(self.reference)
        c = next(c for c in candidate["selectedContracts"] if c["name"] == "RefSafetyRulesAttribute")
        c["fields"][0]["nativeOffset"] += 4
        c["sizes"]["instance_size"] += 8
        result = verifier.compare(self.reference, candidate)
        self.assertTrue(any(m["contract"].endswith(".nativeOffset") for m in result["mismatches"]))
        self.assertTrue(any(m["contract"].endswith(".instance_size") for m in result["mismatches"]))

    def test_missing_custom_attribute_is_not_silently_ignored(self):
        candidate = copy.deepcopy(self.reference)
        candidate["customAttributes"][0]["attributes"].clear()
        result = verifier.compare(self.reference, candidate)
        self.assertTrue(any(m["contract"].startswith("module:") and m["observed"] == "missing" for m in result["mismatches"]))

    def test_unknown_attribute_owner_is_explicit(self):
        candidate = copy.deepcopy(self.reference)
        candidate["customAttributes"][0]["ownerToken"] = "0xDEADBEEF"
        result = verifier.compare(self.reference, candidate)
        self.assertTrue(any(m["contract"] == "candidateAttributeOwner:0xDEADBEEF" for m in result["mismatches"]))

    def test_enum_underlying_width_change_is_reported(self):
        candidate = copy.deepcopy(self.reference)
        c = next(c for c in candidate["selectedContracts"] if c["name"] == "EInteraction")
        c["metadataParentType"]["name"] = "Int32"
        result = verifier.compare(self.reference, candidate)
        self.assertTrue(any(m["contract"] == "type:EInteraction.metadataParentType" for m in result["mismatches"]))

    def test_equal_vtable_count_does_not_hide_wrong_inherited_method(self):
        reference = copy.deepcopy(self.reference)
        reference["vtableContracts"] = {verifier.declaration_identity(c): [] for c in reference["selectedContracts"]}
        reference["vtableContracts"]["Microsoft.CodeAnalysis.EmbeddedAttribute"] = [
            {"declaringType": "mscorlib.dll::System.Attribute", "method": "Match",
             "parameterTypes": ["mscorlib.dll::System.Object"], "returnType": "mscorlib.dll::System.Boolean",
             "flags": 454, "iflags": 0}]
        candidate = copy.deepcopy(reference)
        candidate["vtableContracts"]["Microsoft.CodeAnalysis.EmbeddedAttribute"][0]["method"] = "IsDefaultAttribute"
        result = verifier.compare(reference, candidate)
        self.assertTrue(any(m["contract"].endswith(".vtable[0]") for m in result["mismatches"]))
        self.assertEqual(result["status"], "failed")

    def test_vtable_slot_order_is_part_of_contract(self):
        reference = copy.deepcopy(self.reference)
        reference["vtableContracts"] = {verifier.declaration_identity(c): [] for c in reference["selectedContracts"]}
        reference["vtableContracts"]["Microsoft.CodeAnalysis.EmbeddedAttribute"] = [
            {"declaringType": "mscorlib.dll::System.Attribute", "method": "get_TypeId", "parameterTypes": [],
             "returnType": "mscorlib.dll::System.Object", "flags": 2502, "iflags": 0},
            {"declaringType": "mscorlib.dll::System.Attribute", "method": "Match",
             "parameterTypes": ["mscorlib.dll::System.Object"], "returnType": "mscorlib.dll::System.Boolean",
             "flags": 454, "iflags": 0}]
        candidate = copy.deepcopy(reference)
        candidate["vtableContracts"]["Microsoft.CodeAnalysis.EmbeddedAttribute"].reverse()
        result = verifier.compare(reference, candidate)
        self.assertEqual(sum(m["contract"].endswith((".vtable[0]", ".vtable[1]")) for m in result["mismatches"]), 2)


if __name__ == "__main__":
    unittest.main(verbosity=2)

"""Keep native leaf-pattern recovery narrow and reject ambiguous source fields."""
import unittest

from inspect_simple_methods import csharp_field, identify, reference_type, storage_matches


def code(hex_bytes):
    return bytes.fromhex(hex_bytes)+b"\xcc"*32


class SimpleMethodPatternTests(unittest.TestCase):
    def test_signed_stack_count_predicate(self):
        self.assertEqual(identify(code("837924000f9ec0c3")),
            dict(kind="signed-zero-predicate",offset=36,storage="I4",length=8))

    def test_wide_instance_field_displacement(self):
        self.assertEqual(identify(code("488b8190010000c3")),
            dict(kind="field-getter",offset=400,storage="reference",length=8))

    def test_float_return_register_pattern(self):
        self.assertEqual(identify(code("f30f104120c3")),
            dict(kind="field-getter",offset=32,storage="R4",length=6))

    def test_integer_setter_pattern(self):
        self.assertEqual(identify(code("89516cc3")),
            dict(kind="field-setter",offset=108,storage="I4",length=4))

    def test_call_or_unrecognized_trailing_instructions_are_rejected(self):
        self.assertIsNone(identify(code("e800000000c3")))
        self.assertIsNone(identify(code("488b413090c3")))

    def test_byte_boolean_clear_is_not_an_integer_return_claim(self):
        self.assertEqual(identify(code("32c0c3"))["storage"],"BOOLEAN")

    def test_value_type_generic_instance_is_not_a_reference_load(self):
        nullable=dict(kind="GENERICINST",definition=dict(kind="VALUETYPE"))
        self.assertFalse(reference_type(nullable))
        self.assertFalse(storage_matches("reference",nullable))

    def test_compiler_backing_field_is_not_fabricated_csharp(self):
        self.assertIsNone(csharp_field("<Id>k__BackingField"))
        self.assertEqual(csharp_field("StackObjectsCount"),"StackObjectsCount")


if __name__=="__main__":
    unittest.main()

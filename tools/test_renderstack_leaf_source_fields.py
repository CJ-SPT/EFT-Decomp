"""Regression checks for field ownership when recovered constructors gain initializers."""
import unittest

from inspect_renderstack_leaf_accessors import source_fields


class LeafFieldDeclarationTests(unittest.TestCase):
    def test_uninitialized_field_still_binds(self):
        self.assertEqual(source_fields('[Token(Token = "0x4000001")] [FieldOffset(Offset="0x20")] private float _weight;'),
                         {'0x04000001': '_weight'})

    def test_initialized_fields_bind_declaration_not_expression_names(self):
        source = '''
        [Token(Token = "0x4000001")] private float _weight = 1f;
        [Token(Token = "0x4000002")] private readonly List<object> _zones = new List<object>();
        [Token(Token = "0x4000003")] private Vector4 _opacity = Vector4.one;
        [Token(Token = "0x4000004")] private object[] _items = new object[] { new object() };
        '''
        self.assertEqual(source_fields(source), {'0x04000001':'_weight', '0x04000002':'_zones',
                                                '0x04000003':'_opacity', '0x04000004':'_items'})

    def test_property_and_method_prefixes_are_rejected(self):
        for declaration in ('public float Weight => _weight;', 'public float Weight { get => _weight; }',
                            'public float Weight() => _weight;', 'public float Weight() { return _weight; }'):
            with self.subTest(declaration=declaration):
                self.assertEqual(source_fields('[Token(Token = "0x4000001")] ' + declaration), {})

    def test_non_field_tokens_cannot_claim_ownership(self):
        self.assertEqual(source_fields('[Token(Token = "0x6000001")] private float _weight = 1;'), {})


if __name__ == '__main__':
    unittest.main()

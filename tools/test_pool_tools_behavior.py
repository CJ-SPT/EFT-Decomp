"""Guard metadata parameter sentinels against accidental whole-table expansion."""
import unittest

from inspect_pool_tools_behavior import method_parameters


class MethodParameterTests(unittest.TestCase):
    def test_zero_parameters_with_negative_sentinel_are_empty(self):
        self.assertEqual(method_parameters([1,2,3],{"parameterCount":0,"parameterStart":-1}),[])

    def test_nonempty_range_is_exact(self):
        self.assertEqual(method_parameters([1,2,3],{"parameterCount":1,"parameterStart":1}),[2])

    def test_negative_start_for_nonempty_method_is_rejected(self):
        with self.assertRaises(ValueError):
            method_parameters([1,2,3],{"parameterCount":1,"parameterStart":-1})

    def test_out_of_bounds_count_is_rejected(self):
        with self.assertRaises(ValueError):
            method_parameters([1,2,3],{"parameterCount":3,"parameterStart":1})


if __name__ == "__main__":
    unittest.main()

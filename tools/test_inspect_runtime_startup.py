"""Checks that bounded startup CFG evidence does not invent unresolved edges."""
import unittest

from inspect_runtime_startup import path_witness


def row(address, flow="Next", target=None):
    result = dict(address=address, length=1, flow=flow, text=flow)
    if target is not None:
        result["nearTarget"] = target
    return result


class StartupCFGTests(unittest.TestCase):
    def test_return_does_not_reach_trailing_linear_decode(self):
        result = path_witness([row(10, "Return"), row(11)], 11)
        self.assertEqual(result["status"], "no-path-in-bounded-CFG")

    def test_unconditional_branch_does_not_fall_through(self):
        result = path_witness([row(10, "UnconditionalBranch", 12), row(11), row(12, "Return")], 11)
        self.assertEqual(result["status"], "no-path-in-bounded-CFG")

    def test_indirect_jump_is_unresolved(self):
        result = path_witness([row(10, "IndirectBranch"), row(11)], 11)
        self.assertEqual(result["status"], "no-path-in-bounded-CFG")

    def test_conditional_edge_has_explicit_witness(self):
        result = path_witness([row(10, "ConditionalBranch", 12), row(11, "Return"), row(12)], 12)
        self.assertEqual(result["status"], "reachable-in-overapproximated-CFG")
        self.assertEqual(result["branchWitness"][0]["nextAddress"], "0xC")

    def test_call_falls_through_without_inventing_callee_body(self):
        result = path_witness([row(10, "Call", 50), row(11, "Return")], 11)
        self.assertEqual(result["status"], "reachable-in-overapproximated-CFG")
        self.assertEqual(path_witness([row(10, "Call", 50), row(11, "Return")], 50)["status"], "no-path-in-bounded-CFG")


if __name__ == "__main__":
    unittest.main()

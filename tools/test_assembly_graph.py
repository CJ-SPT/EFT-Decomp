"""Dependency-cycle and metadata range regression checks."""
import unittest

from inspect_assembly_graph import (classification, component_dependency_order,
    member_rows, strongly_connected_components, transitive_closure)


class AssemblyGraphTests(unittest.TestCase):
    def test_cycles_form_one_component_and_keep_external_dependencies(self):
        graph = {"game": {"a", "utility"}, "a": {"b"}, "b": {"a", "framework"},
                 "utility": {"framework"}, "framework": set()}
        components = strongly_connected_components(graph)
        self.assertIn(["a", "b"], components)
        self.assertEqual(len(components), 4)
        order, edges = component_dependency_order(graph, components)
        positions = {component: i for i, component in enumerate(order)}
        for component, dependencies in edges.items():
            for dependency in dependencies:
                self.assertLess(positions[dependency], positions[component])

    def test_transitive_closure_excludes_self_in_cycle(self):
        graph = {"a": {"b"}, "b": {"a", "c"}, "c": set()}
        self.assertEqual(transitive_closure(graph, "a"), {"b", "c"})

    def test_diamond_dependency_is_not_counted_twice(self):
        graph = {"top": {"left", "right"}, "left": {"base"}, "right": {"base"}, "base": set()}
        self.assertEqual(transitive_closure(graph, "top"), {"left", "right", "base"})

    def test_disconnected_nodes_are_retained(self):
        components = strongly_connected_components({"unused": set(), "game": set()})
        self.assertEqual(components, [["game"], ["unused"]])

    def test_zero_member_sentinel_never_slices_entire_table(self):
        self.assertEqual(member_rows([1, 2, 3], -1, 0), [])

    def test_member_ranges_are_bounded(self):
        self.assertEqual(member_rows([1, 2, 3], 1, 2), [2, 3])
        for start, count in ((-1, 1), (0, -1), (2, 2), (4, 0)):
            with self.subTest(start=start, count=count), self.assertRaises(ValueError):
                member_rows([1, 2, 3], start, count)

    def test_unity_named_project_wrapper_is_not_assumed_engine_module(self):
        self.assertEqual(classification("UnityProfilerWrapper")["family"], "project-candidate")
        self.assertEqual(classification("UnityEngine.CoreModule")["family"], "unity-family")

    def test_classification_never_establishes_source_availability(self):
        for name in ("mscorlib", "UnityEngine.CoreModule", "Newtonsoft.Json", "PoolTools", "UnknownAssembly"):
            self.assertEqual(classification(name)["implementationSourceAvailability"], "unknown")


if __name__ == "__main__":
    unittest.main(verbosity=2)

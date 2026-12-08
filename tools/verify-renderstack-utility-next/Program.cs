using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using RenderStackStructure.Utils;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

internal static class Program
{
    private static int _checks;

    private static void Check(bool value, string name)
    {
        _checks++;
        if (!value)
        {
            throw new InvalidOperationException(name);
        }
    }

    private static void Bits(float actual, float expected, string name)
    {
        Check(
            float.IsNaN(expected)
                ? float.IsNaN(actual)
                : BitConverter.SingleToInt32Bits(actual) == BitConverter.SingleToInt32Bits(expected),
            name
        );
    }

    private static void Bounds()
    {
        float[] scalars =
        {
            0f,
            -0f,
            1f,
            -1f,
            0.25f,
            float.Epsilon,
            float.MaxValue,
            float.MinValue,
            float.PositiveInfinity,
            float.NegativeInfinity,
            float.NaN,
        };
        foreach (float x in scalars)
        {
            foreach (float y in scalars)
            {
                var center = new float2(x, y);
                var direct = new Bounds2(center, new float2(y, x));
                Bits(direct.Min.x, x, "constructor min x");
                Bits(direct.Min.y, y, "constructor min y");
                Bits(direct.Max.x, y, "constructor max x");
                Bits(direct.Max.y, x, "constructor max y");
                foreach (float radius in scalars)
                {
                    Bounds2 bounds = Bounds2.FromCenterRadius(center, radius);
                    Bits(bounds.Min.x, x - radius, "radius min x");
                    Bits(bounds.Min.y, y - radius, "radius min y");
                    Bits(bounds.Max.x, x + radius, "radius max x");
                    Bits(bounds.Max.y, y + radius, "radius max y");
                }
            }
        }

        var unit = new Bounds2(new float2(0, 0), new float2(1, 1));
        Check(unit.Overlaps(unit), "self overlap");
        Check(unit.Overlaps(new Bounds2(new float2(1, 1), new float2(2, 2))), "touching corner overlaps");
        Check(unit.Overlaps(new Bounds2(new float2(1, -3), new float2(2, 0))), "touching edge overlaps");
        Check(!unit.Overlaps(new Bounds2(new float2(1.0001f, 0), new float2(2, 2))), "separated x");
        Check(!unit.Overlaps(new Bounds2(new float2(0, 1.0001f), new float2(2, 2))), "separated y");

        // Independently model x86 COMISS/SETAE: unordered compares cannot pass.
        foreach (float left in scalars)
        {
            foreach (float right in scalars)
            {
                for (int component = 0; component < 4; component++)
                {
                    var a =
                        component < 2
                            ? new Bounds2(new float2(0, 0), new float2(component == 0 ? left : 1, component == 1 ? left : 1))
                            : new Bounds2(new float2(component == 2 ? right : 0, component == 3 ? right : 0), new float2(1, 1));
                    var b =
                        component < 2
                            ? new Bounds2(new float2(component == 0 ? right : 0, component == 1 ? right : 0), new float2(1, 1))
                            : new Bounds2(new float2(0, 0), new float2(component == 2 ? left : 1, component == 3 ? left : 1));
                    bool expected = !float.IsNaN(left) && !float.IsNaN(right) && left.CompareTo(right) >= 0;
                    Check(a.Overlaps(b) == expected, "ordered overlap lane " + component);
                }
            }
        }
    }

    private static void Diff(int[] old, int oldCount, int[] next, int newCount, int[] expectedAdded, int[] expectedRemoved, string name)
    {
        const int sentinel = 0x76543210;
        int[] added = Enumerable.Repeat(sentinel, next.Length + 2).ToArray();
        int[] removed = Enumerable.Repeat(sentinel, old.Length + 2).ToArray();
        int[] counts = { -777, -888, sentinel };
        int[] originalOld = (int[])old.Clone();
        int[] originalNew = (int[])next.Clone();
        var job = new SortedIndexDiffJob
        {
            OldIndices = new NativeArray<int>(old),
            NewIndices = new NativeArray<int>(next),
            AddedIndices = new NativeArray<int>(added),
            RemovedIndices = new NativeArray<int>(removed),
            Counts = new NativeArray<int>(counts),
            OldCount = oldCount,
            NewCount = newCount,
        };
        job.Execute();
        Check(counts[0] == expectedAdded.Length, name + " added count");
        Check(counts[1] == expectedRemoved.Length, name + " removed count");
        Check(added.Take(expectedAdded.Length).SequenceEqual(expectedAdded), name + " added sequence");
        Check(removed.Take(expectedRemoved.Length).SequenceEqual(expectedRemoved), name + " removed sequence");
        Check(added.Skip(expectedAdded.Length).All(i => i == sentinel), name + " added tail untouched");
        Check(removed.Skip(expectedRemoved.Length).All(i => i == sentinel), name + " removed tail untouched");
        Check(counts[2] == sentinel, name + " trailing count untouched");
        Check(old.SequenceEqual(originalOld) && next.SequenceEqual(originalNew), name + " input buffers unchanged");
    }

    private static int[] Difference(int[] left, int[] right)
    {
        // Frequency subtraction is independent of the recovered merge traversal.
        var remaining = new Dictionary<int, int>();
        foreach (int value in right)
        {
            remaining[value] = remaining.GetValueOrDefault(value) + 1;
        }
        var result = new List<int>();
        foreach (int value in left)
        {
            if (remaining.GetValueOrDefault(value) > 0)
            {
                remaining[value]--;
            }
            else
            {
                result.Add(value);
            }
        }
        return result.ToArray();
    }

    private static void SortedDiff()
    {
        Diff(Array.Empty<int>(), 0, Array.Empty<int>(), 0, Array.Empty<int>(), Array.Empty<int>(), "empty");
        Diff(new[] { 7, 99 }, -1, new[] { 2, 3, 88 }, 2, new[] { 2, 3 }, Array.Empty<int>(), "negative old count");
        Diff(new[] { 7, 8, 99 }, 2, new[] { 2, 88 }, int.MinValue, Array.Empty<int>(), new[] { 7, 8 }, "negative new count");
        Diff(new[] { 5, 1 }, 2, new[] { 2, 5 }, 2, new[] { 2 }, new[] { 1 }, "unsorted input is not sorted internally");
        Diff(
            new[] { int.MinValue, -1, 0, int.MaxValue },
            4,
            new[] { int.MinValue, 1, int.MaxValue },
            3,
            new[] { 1 },
            new[] { -1, 0 },
            "signed comparisons"
        );
        Diff(new[] { 1, 1, 1, 3 }, 4, new[] { 1, 2, 2, 3, 3 }, 5, new[] { 2, 2, 3 }, new[] { 1, 1 }, "duplicates preserve multiplicity");
        var random = new Random(71241);
        for (int trial = 0; trial < 2000; trial++)
        {
            int[] old = Enumerable.Range(0, random.Next(0, 70)).Select(_ => random.Next(-12, 13)).OrderBy(i => i).ToArray();
            int[] next = Enumerable.Range(0, random.Next(0, 70)).Select(_ => random.Next(-12, 13)).OrderBy(i => i).ToArray();
            int oldCount = random.Next(old.Length + 1);
            int newCount = random.Next(next.Length + 1);
            int[] oldPrefix = old.Take(oldCount).ToArray();
            int[] newPrefix = next.Take(newCount).ToArray();
            Diff(
                old,
                oldCount,
                next,
                newCount,
                Difference(newPrefix, oldPrefix),
                Difference(oldPrefix, newPrefix),
                "random multiset " + trial
            );
        }
    }

    private static void Pool()
    {
        Shader.Names.Clear();
        Shader.Resolve = name => 10000 + int.Parse(name.AsSpan("_TargetPool".Length), CultureInfo.CurrentCulture);
        var pool = new TargetPool();
        Check(Shader.Names.SequenceEqual(new[] { "_TargetPool0" }), "constructor reserves zero");
        Check(pool.Get() == 10001 && Shader.Names.Last() == "_TargetPool1", "first public request starts at one");
        Check(pool.Get() == 10002, "next target");
        pool.Reset();
        Check(pool.Get() == 10000 && pool.Get() == 10001 && pool.Get() == 10002, "reset reuses cached IDs including zero");
        Check(Shader.Names.Count == 3, "cached replay avoids external resolution");

        MethodInfo indexed = typeof(TargetPool).GetMethod("Get", BindingFlags.NonPublic | BindingFlags.Instance, new[] { typeof(int) });
        Check((int)indexed.Invoke(pool, new object[] { 6 }) == 10006, "gap request result");
        Check(Shader.Names.Skip(3).SequenceEqual(Enumerable.Repeat("_TargetPool6", 4)), "gap growth repeats requested ID");
        Check((int)indexed.Invoke(pool, new object[] { 3 }) == 10006, "gap slots retain repeated ID");
        try
        {
            indexed.Invoke(pool, new object[] { -1 });
            Check(false, "negative index should fail");
        }
        catch (TargetInvocationException e) when (e.InnerException is ArgumentOutOfRangeException)
        {
            Check(Shader.Names.Count == 7, "negative lookup does not resolve or append");
        }

        FieldInfo cursor = typeof(TargetPool).GetField("m_Current", BindingFlags.NonPublic | BindingFlags.Instance);
        cursor.SetValue(pool, 7);
        Shader.Resolve = _ => throw new InvalidOperationException("injected shader failure");
        try
        {
            pool.Get();
            Check(false, "external failure should escape");
        }
        catch (InvalidOperationException e) when (e.Message == "injected shader failure")
        {
            Check((int)cursor.GetValue(pool) == 7, "failure preserves cursor");
        }
        Shader.Resolve = _ => -456;
        Check(pool.Get() == -456 && (int)cursor.GetValue(pool) == 8, "retry only advances after success");
        Check(Shader.Names.TakeLast(2).SequenceEqual(new[] { "_TargetPool7", "_TargetPool7" }), "failed resolution not cached");

        CultureInfo previous = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("fr-FR");
            Shader.Resolve = _ => 314;
            Check((int)indexed.Invoke(pool, new object[] { 8 }) == 314, "current culture format contract");
            Check(Shader.Names.Last() == "_TargetPool8", "positive integer name");
        }
        finally
        {
            CultureInfo.CurrentCulture = previous;
        }
    }

    private static void Main()
    {
        Bounds();
        SortedDiff();
        Pool();
        Console.WriteLine("RENDERSTACK_UTILITY_NEXT_MANAGED_OK checks=" + _checks);
    }
}

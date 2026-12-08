using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RenderStackStructure.Utils;

internal static class Program
{
    private static int _checks;

    private static void Check(bool condition, string name)
    {
        _checks++;
        if (!condition)
        {
            throw new InvalidOperationException(name);
        }
    }

    private static void Range(GpuCopyRange actual, int source, int destination, int count, int group, string name)
    {
        Check(actual.SourceStart == unchecked((uint)source), name + " source");
        Check(actual.DestinationStart == unchecked((uint)destination), name + " destination");
        Check(actual.Count == unchecked((uint)count), name + " count");
        Check(actual.GroupStart == unchecked((uint)group), name + " group");
    }

    private static void CopyRanges()
    {
        Range(new GpuCopyRange(-1, int.MinValue, int.MaxValue, -2), -1, int.MinValue, int.MaxValue, -2, "uint storage");
        foreach (
            (int count, int groups) in new[]
            {
                (0, 0),
                (1, 1),
                (63, 1),
                (64, 1),
                (65, 2),
                (128, 2),
                (129, 3),
                (-1, 0),
                (-63, 0),
                (-64, 0),
                (-127, -1),
                (int.MaxValue, -33554431),
                (int.MinValue, -33554431),
            }
        )
        {
            Check(GpuCopyRange.GroupCount(count) == groups, "signed group rounding " + count);
        }

        var builder = new GpuCopyRangeBuilder();
        Check(builder.Ranges.Length == 0 && builder.RangeCount == 0 && builder.GroupCount == 0, "empty construction");
        builder.Begin(-1);
        Check(builder.Ranges.Length == 0, "negative capacity hint");
        builder.Begin(1);
        Check(builder.Ranges.Length == 16, "minimum growth");
        builder.AddRun(10, 20, 30);
        Check(builder.RangeCount == 0 && builder.GroupCount == 0, "pending run remains unflushed");
        builder.AddRun(40, 50, 35);
        builder.AddRun(123, 456, 0);
        builder.AddRun(123, 456, -1);
        Check(builder.RangeCount == 0, "ignored counts preserve pending run");
        builder.AddRun(100, 85, 1);
        Check(builder.RangeCount == 1 && builder.GroupCount == 2, "source discontinuity flush");
        Range(builder.Ranges[0], 10, 20, 65, 0, "merged range");
        builder.AddRun(101, 500, 64);
        Check(builder.RangeCount == 2 && builder.GroupCount == 3, "destination discontinuity flush");
        builder.Flush();
        Check(builder.RangeCount == 3 && builder.GroupCount == 4, "final flush");
        Range(builder.Ranges[1], 100, 85, 1, 2, "second range");
        Range(builder.Ranges[2], 101, 500, 64, 3, "third range");
        builder.Flush();
        Check(builder.RangeCount == 3 && builder.GroupCount == 4, "empty flush stable");
        GpuCopyRange[] retained = builder.Ranges;
        builder.Begin(0);
        Check(ReferenceEquals(builder.Ranges, retained), "begin retains allocation");
        Check(builder.RangeCount == 0 && builder.GroupCount == 0, "begin clears counters");
        Range(builder.Ranges[0], 10, 20, 65, 0, "begin retains stale slot");
        builder.AddRun(1, 2, 3);
        builder.Begin(17);
        Check(builder.Ranges.Length == 24, "one-half growth");
        builder.Flush();
        Check(builder.RangeCount == 0, "begin discards pending run");
        builder.Begin(35);
        Check(builder.Ranges.Length == 36, "repeated one-half growth");

        builder.Begin(0);
        builder.AddRun(int.MaxValue, int.MaxValue, 1);
        builder.AddRun(int.MinValue, int.MinValue, 1);
        builder.Flush();
        Check(builder.RangeCount == 1 && builder.GroupCount == 1, "adjacency wraps int32");
        Range(builder.Ranges[0], int.MaxValue, int.MaxValue, 2, 0, "wrapped adjacency");

        builder.Begin(0);
        builder.AddRun(0, 0, int.MaxValue);
        builder.AddRun(int.MaxValue, int.MaxValue, 1);
        builder.Flush();
        Check(builder.RangeCount == 0 && builder.GroupCount == 0, "overflowed negative pending count is ignored by flush");
        builder.AddRun(7, 9, 4);
        builder.Flush();
        Range(builder.Ranges[0], 7, 9, 4, 0, "next positive run replaces overflowed pending count");

        var random = new Random(0x73126);
        var items = new List<(int Source, int Destination)>();
        builder.Begin(0);
        for (int n = 0; n < 600; n++)
        {
            int source = random.Next(-500, 500);
            int destination = random.Next(-500, 500);
            int count = random.Next(1, 34);
            builder.AddRun(source, destination, count);
            for (int i = 0; i < count; i++)
            {
                items.Add((source + i, destination + i));
            }
        }
        builder.Flush();
        var expanded = new List<(int Source, int Destination)>();
        int expectedGroups = 0;
        for (int n = 0; n < builder.RangeCount; n++)
        {
            GpuCopyRange range = builder.Ranges[n];
            Check(range.GroupStart == expectedGroups, "group offsets remain contiguous");
            expectedGroups += (int)Math.Ceiling(range.Count / 64.0);
            for (int i = 0; i < range.Count; i++)
            {
                expanded.Add((unchecked((int)range.SourceStart) + i, unchecked((int)range.DestinationStart) + i));
            }
            if (n > 0)
            {
                GpuCopyRange previous = builder.Ranges[n - 1];
                Check(
                    previous.SourceStart + previous.Count != range.SourceStart
                        || previous.DestinationStart + previous.Count != range.DestinationStart,
                    "adjacent output ranges cannot merge"
                );
            }
        }
        Check(items.SequenceEqual(expanded), "random copy plan preserves every source/destination item in order");
        Check(builder.GroupCount == expectedGroups, "random total groups");
        Check(builder.RangeCount > 500 && builder.Ranges.Length >= builder.RangeCount, "capacity growth preserves large plan");
    }

    private static void Halton()
    {
        float[] binary = { 0f, 0.5f, 0.25f, 0.75f, 0.125f, 0.625f, 0.375f, 0.875f, 0.0625f };
        for (int i = 0; i < binary.Length; i++)
        {
            Check(BitConverter.SingleToInt32Bits(HaltonSeq.Get(i, 2)) == BitConverter.SingleToInt32Bits(binary[i]), "binary Halton " + i);
        }
        Check(HaltonSeq.Get(1, 3) == 1f / 3f && HaltonSeq.Get(2, 3) == 2f / 3f, "ternary first samples");
        Check(
            HaltonSeq.Get(1, -2) == -0.5f && HaltonSeq.Get(2, -2) == 0f && HaltonSeq.Get(3, -2) == -0.5f,
            "negative radix preserves signed division"
        );
        Check(HaltonSeq.Get(123, -1) == 0f, "negative one radix terminates after one iteration");
        foreach (int radix in new[] { int.MinValue, -1, 0, 1, 2, int.MaxValue })
        {
            foreach (int index in new[] { int.MinValue, -1, 0 })
            {
                Check(BitConverter.SingleToInt32Bits(HaltonSeq.Get(index, radix)) == 0, "nonpositive index returns positive zero");
            }
        }
        bool divisionFailed = false;
        try
        {
            HaltonSeq.Get(1, 0);
        }
        catch (DivideByZeroException)
        {
            divisionFailed = true;
        }
        Check(divisionFailed, "positive index with zero radix fails on integer division");
        foreach (int radix in new[] { 2, 3, 5, 7, 11, 31, 251, int.MaxValue })
        {
            for (int index = 1; index < 1000; index += 7)
            {
                var digits = new List<int>();
                for (int remaining = index; remaining > 0; remaining /= radix)
                {
                    digits.Add(remaining % radix);
                }
                double expected = 0;
                for (int i = digits.Count - 1; i >= 0; i--)
                {
                    expected = (expected + digits[i]) / radix;
                }
                float actual = HaltonSeq.Get(index, radix);
                Check(Math.Abs(actual - expected) <= 0.00000025 && actual >= 0 && actual < 1, "Halton matches reversed-digit fraction");
            }
        }
    }

    private static void Contracts()
    {
        Type builder = typeof(GpuCopyRangeBuilder);
        Check(builder.IsSealed && builder.IsNotPublic, "builder visibility and sealed contract");
        Check(builder.GetFields(BindingFlags.Instance | BindingFlags.NonPublic).Length == 6, "builder six fields");
        Check(builder.GetProperties().Length == 3, "builder three properties");
        Check(builder.GetConstructors().Length == 1, "builder constructor");
        Check(typeof(GpuCopyRange).IsValueType && typeof(GpuCopyRange).IsNotPublic, "range value type contract");
        Check(
            typeof(GpuCopyRange)
                .GetFields(BindingFlags.Public | BindingFlags.Instance)
                .All(field => field.IsInitOnly && field.FieldType == typeof(uint)),
            "range four readonly uint fields"
        );
        Check(
            typeof(GpuCopyRange).GetFields(BindingFlags.Public | BindingFlags.Instance).Length == 4 && GpuCopyRange.ItemsPerGroup == 64,
            "range field and constant contract"
        );
        Check(typeof(HaltonSeq).IsPublic && typeof(HaltonSeq).IsAbstract && typeof(HaltonSeq).IsSealed, "Halton public static contract");
    }

    private static void Main()
    {
        CopyRanges();
        Halton();
        Contracts();
        Console.WriteLine("RENDERSTACK_UTILS_MANAGED_OK checks=" + _checks);
    }
}

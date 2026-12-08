using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RenderStackStructure.Core.Collections;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

internal static unsafe class Program
{
    private static int _checks;
    private const BindingFlags Hidden = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static;
    private delegate int QueryDelegate(in AabbStreams bounds, float3 point, int inverse, int start, int end, int* hits);

    private static void Check(bool condition, string name)
    {
        _checks++;
        if (!condition)
        {
            throw new InvalidOperationException(name);
        }
    }

    private static object Field(object owner, string name) => owner.GetType().GetField(name, Hidden).GetValue(owner);

    private static int[] Values(NativeSlice<int> values) => Enumerable.Range(0, values.Length).Select(i => values[i]).ToArray();

    private static bool Inside(FastBoundingSearch.Aabb bounds, float3 point) =>
        point.x >= bounds.Min.x
        && point.y >= bounds.Min.y
        && point.z >= bounds.Min.z
        && bounds.Max.x >= point.x
        && bounds.Max.y >= point.y
        && bounds.Max.z >= point.z;

    private static FastBoundingSearch.Aabb Box(float x, float y, float z, float size = 1) =>
        new FastBoundingSearch.Aabb { Min = new float3(x, y, z), Max = new float3(x + size, y + size, z + size) };

    private static void Compare(FastBoundingSearch search, FastBoundingSearch.Aabb[] items, float3 point, bool inverse, string name)
    {
        int scanned = ((items.Length + 7) >> 3) * 8;
        var expected = new List<int>();
        float min = inverse ? -1e30f : 1e30f;
        var padding = new FastBoundingSearch.Aabb { Min = new float3(min, min, min), Max = new float3(-min, -min, -min) };
        for (int i = 0; i < scanned; i++)
        {
            bool inside = Inside(i < items.Length ? items[i] : padding, point);
            if (inverse ? !inside : inside)
            {
                expected.Add(i);
            }
        }
        Check(Values(search.Find(point)).SequenceEqual(expected), name);
        Check(search.HitsCount == expected.Count && Values(search.GetResults()).SequenceEqual(expected), name + " cached hits");
    }

    private static void Search()
    {
        var random = new Random(261984);
        foreach (bool inverse in new[] { false, true })
        {
            using var search = new FastBoundingSearch(257, inverse, Allocator.Persistent);
            for (int trial = 0; trial < 140; trial++)
            {
                int count = trial < 9 ? trial : random.Next(1, 258);
                var boxes = Enumerable
                    .Range(0, count)
                    .Select(_ => Box(random.Next(-10, 10), random.Next(-10, 10), random.Next(-10, 10), random.Next(1, 12)))
                    .ToArray();
                search.SetAll(new NativeArray<FastBoundingSearch.Aabb>(boxes));
                for (int point = 0; point < 12; point++)
                {
                    Compare(
                        search,
                        boxes,
                        new float3(random.Next(-12, 12), random.Next(-12, 12), random.Next(-12, 12)),
                        inverse,
                        "random bounding-box oracle"
                    );
                }
            }
            var unusual = new[]
            {
                Box(0, 0, 0),
                new FastBoundingSearch.Aabb { Min = new float3(float.NaN, 0, 0), Max = new float3(1, 1, 1) },
                new FastBoundingSearch.Aabb { Min = new float3(-1, -1, -1), Max = new float3(float.NaN, 1, 1) },
                new FastBoundingSearch.Aabb
                {
                    Min = new float3(float.NegativeInfinity, float.NegativeInfinity, float.NegativeInfinity),
                    Max = new float3(float.PositiveInfinity, float.PositiveInfinity, float.PositiveInfinity),
                },
                new FastBoundingSearch.Aabb { Min = new float3(2, 2, 2), Max = new float3(1, 1, 1) },
            };
            search.SetAll(new NativeArray<FastBoundingSearch.Aabb>(unusual));
            foreach (float value in new[] { -0f, 0f, 1f, float.NaN, float.NegativeInfinity, float.PositiveInfinity })
            {
                for (int axis = 0; axis < 3; axis++)
                {
                    Compare(
                        search,
                        unusual,
                        new float3(axis == 0 ? value : 0, axis == 1 ? value : 0, axis == 2 ? value : 0),
                        inverse,
                        "ordered inclusive comparisons and padded inverse lanes"
                    );
                }
            }
        }
    }

    private static void Updates()
    {
        FixtureLog.Events.Clear();
        using var search = new FastBoundingSearch(-5, false, Allocator.TempJob);
        Check(search.Capacity == 64 && search.Count == 0, "minimum logical capacity");
        Check(
            FixtureLog.Events.Take(3).SequenceEqual(new[] { "streams-new:64:TempJob:0", "hits-new:64:32768:TempJob", "streams-fill:0:64" }),
            "constructor argument/publication order"
        );
        var boxes = new[] { Box(0, 0, 0), Box(10, 10, 10), Box(20, 20, 20) };
        search.SetAll(new NativeArray<FastBoundingSearch.Aabb>(boxes));
        Check(search.Find(default).Length == 1 && search.HitsCount == 1, "initial query");
        Check(!search.Set(-1, default, default) && !search.Set(3, default, default), "unsigned set bounds");
        Check(search.Set(1, new float3(0, 0, 0), new float3(1, 1, 1)), "set existing slot");
        Check(search.HitsCount == 1, "set preserves stale hit result");
        Check(Values(search.Find(default)).SequenceEqual(new[] { 0, 1 }), "set affects next query");
        Check(search.RemoveAt(0) && search.Count == 2, "remove decrements count");
        Check(Values(search.Find(new float3(20, 20, 20))).SequenceEqual(new[] { 0 }), "remove replaces removed slot with last");
        Check(!search.RemoveAt(-1) && !search.RemoveAt(search.Count), "unsigned remove bounds");
        search.Clear();
        Check(search.Count == 0 && search.HitsCount == 1, "clear retains stale hit count");
        Check(search.Find(default).Length == 0 && search.HitsCount == 0, "empty find clears hits");
        for (int i = 0; i < 64; i++)
        {
            Check(search.Add(new float3(i, 0, 0), new float3(i + 1, 1, 1)) == i, "append returns prior index");
        }
        Check(search.Add(default, default) == -1 && search.Count == 64, "full append returns negative sentinel");
        search.SetAll(new NativeArray<FastBoundingSearch.Aabb>(new[] { Box(500, 500, 500) }));
        Check(search.Count == 1 && search.Find(default).Length == 0, "bulk shrink pads removed tail");
        try
        {
            search.SetAll(new NativeArray<FastBoundingSearch.Aabb>(new FastBoundingSearch.Aabb[65]));
            Check(false, "oversized bulk update must fail");
        }
        catch (ArgumentException e)
        {
            Check(e.ParamName == "bounds" && e.Message.StartsWith("Bounds exceed search capacity"), "original bulk error contract");
        }
        Check(search.Count == 1, "failed bulk update keeps prior count");

        using var src = new FastBoundingSearch(128, false, Allocator.Persistent);
        src.SetAll(new NativeArray<FastBoundingSearch.Aabb>(boxes));
        src.Find(default);
        using var tooSmall = new FastBoundingSearch(64);
        try
        {
            src.CopyTo(tooSmall);
            Check(false, "capacity guard must fail despite count fitting");
        }
        catch (ArgumentException e)
        {
            Check(e.Message == "Dest capacity too small", "copy uses full logical capacity guard");
        }
        try
        {
            src.CopyTo(null);
            Check(false, "null destination must fail");
        }
        catch (ArgumentNullException e)
        {
            Check(e.ParamName == "dst", "null destination parameter");
        }
        using var dst = new FastBoundingSearch(129);
        dst.SetAll(new NativeArray<FastBoundingSearch.Aabb>(Enumerable.Repeat(Box(50, 50, 50), 20).ToArray()));
        src.CopyTo(dst);
        Check(dst.Count == 3 && Values(dst.GetResults()).SequenceEqual(new[] { 0 }), "copy carries count and cached results");
        Check(dst.Find(new float3(50, 50, 50)).Length == 0, "copy pads previous destination tail");
        Check(!FastBoundingSearch.ResizeIfNeeded(src, 128, out FastBoundingSearch retained) && retained == null, "no-growth result null");
        Check(
            FastBoundingSearch.ResizeIfNeeded(src, 129, out FastBoundingSearch grown) && grown.Capacity == 256 && grown.Count == 3,
            "growth doubles and copies existing search"
        );
        Check(Values(grown.GetResults()).SequenceEqual(new[] { 0 }), "growth carries cached results");
        grown.Dispose();
        FixtureLog.Events.Clear();
        using var lifetime = new FastBoundingSearch(64);
        FixtureLog.Events.Clear();
        lifetime.Dispose();
        Check(FixtureLog.Events.SequenceEqual(new[] { "streams-dispose", "hits-dispose" }), "dispose bounds before hits");
    }

    private static void Scheduling()
    {
        foreach (int count in new[] { 0, 1, 65535, 65536, 65537, 98305 })
        foreach (bool reverse in new[] { false, true })
        {
            using var search = new FastBoundingSearch(count, false, Allocator.Persistent);
            var boxes = Enumerable.Range(0, count).Select(i => i % 3 == 0 ? Box(0, 0, 0) : Box(10, 10, 10)).ToArray();
            search.SetAll(new NativeArray<FastBoundingSearch.Aabb>(boxes));
            FixtureLog.Events.Clear();
            FixtureLog.ReverseChunks = reverse;
            bool dependencyRan = false;
            JobHandle dependency = JobHandle.FromAction(() => dependencyRan = true);
            JobHandle handle = search.ScheduleFind(default, dependency);
            Check(!dependencyRan && search.HitsCount == 0, "schedule defers query and dependency");
            if (count == 0)
            {
                Check(FixtureLog.Events.Count == 0, "empty schedule returns incoming dependency");
            }
            else if (count < 65536)
            {
                Check(FixtureLog.Events.Single() == "schedule-single:QueryJob", "single-job threshold");
            }
            else
            {
                Check(
                    FixtureLog.Events.Single() == "schedule-parallel:ChunkJob:" + ((count + 32767) / 32768) + ":1",
                    "parallel chunk count and batch size"
                );
            }
            handle.Complete();
            Check(dependencyRan, "scheduled dependency completed");
            Check(
                Values(search.GetResults()).SequenceEqual(Enumerable.Range(0, count).Where(i => i % 3 == 0)),
                "chunk offsets and tail groups return ascending compacted hits"
            );
        }
        FixtureLog.ReverseChunks = false;
    }

    private static void Kernel()
    {
        var method = typeof(FastBoundingSearch).GetMethod("QuerySse2", Hidden);
        var query = (QueryDelegate)method.CreateDelegate(typeof(QueryDelegate));
        using var bounds = new AabbStreams(32, Allocator.Persistent);
        bounds.Fill(0, 32, 10, 11);
        for (int i = 0; i < 8; i++)
        {
            bounds.Write(i, new float3(0, 0, 0), new float3(1, i % 2 == 0 ? 1 : -1, 1));
        }
        int* hits = stackalloc int[40];
        for (int i = 0; i < 40; i++)
        {
            hits[i] = -777;
        }
        int count = query(in bounds, default, 0, 0, 1, hits);
        Check(count == 4 && new ReadOnlySpan<int>(hits, count).SequenceEqual(new[] { 0, 2, 4, 6 }), "four-lane scalar masks");
        Check(hits[count] == 7, "native speculative trailing store retained");
        count = query(in bounds, default, 15, 0, 1, hits);
        Check(count == 4 && new ReadOnlySpan<int>(hits, count).SequenceEqual(new[] { 1, 3, 5, 7 }), "four-bit inverse mask");
        count = query(in bounds, default, 1, 1, 2, hits);
        Check(
            count == 8 && new ReadOnlySpan<int>(hits, count).SequenceEqual(Enumerable.Range(8, 8).ToArray()),
            "x-axis rejection shortcut uses any nonzero inverse mask"
        );
        Check(query(in bounds, default, 0, 2, 1, hits) == 0, "empty reversed group range");
        Check(query(in bounds, new float3(float.NaN, 0, 0), 15, 0, 1, hits) == 8, "unordered x rejected then inverted");
        Type wideType = typeof(FastBoundingSearch).GetNestedType("WideAxis", Hidden);
        object wide = wideType
            .GetConstructors(Hidden)
            .Single()
            .Invoke(new object[] { Pointer.Box(bounds.Stream(0), typeof(float*)), Pointer.Box(bounds.Stream(3), typeof(float*)), -0f });
        Check(
            (float*)Pointer.Unbox(Field(wide, "_min")) == bounds.Stream(0)
                && (float*)Pointer.Unbox(Field(wide, "_max")) == bounds.Stream(3),
            "wide-axis constructor preserves pointers"
        );
        object vector = Field(wide, "_point");
        for (int lane = 0; lane < 8; lane++)
        {
            Check(
                BitConverter.SingleToInt32Bits((float)Field(vector, "Float" + lane)) == int.MinValue,
                "wide-axis broadcast preserves signed zero"
            );
        }
    }

    private static void Main()
    {
        try
        {
            BurstCompiler.IsEnabled = false;
            Defaults();
            Search();
            Updates();
            Scheduling();
            Kernel();
            _checks += BurstResolverChecks.Run();
            Console.WriteLine("RENDERSTACK_BOUNDING_SEARCH_MANAGED_OK checks=" + _checks);
        }
        finally
        {
            FixtureLog.Release();
        }
    }

    private static void Defaults()
    {
        ConstructorInfo ctor = typeof(FastBoundingSearch).GetConstructors().Single();
        ParameterInfo[] parameters = ctor.GetParameters();
        Check(
            parameters[1].IsOptional && parameters[1].HasDefaultValue && parameters[1].DefaultValue.Equals(false),
            "original inverse default"
        );
        Check(
            parameters[2].IsOptional && parameters[2].HasDefaultValue && parameters[2].DefaultValue.Equals(Allocator.Persistent),
            "original allocator default"
        );
        Check((int)parameters[1].Attributes == 0x1010 && (int)parameters[2].Attributes == 0x1010, "constructor Optional HasDefault flags");
        MethodInfo schedule = typeof(FastBoundingSearch).GetMethod("ScheduleFind");
        ParameterInfo dependency = schedule.GetParameters()[1];
        Check(
            dependency.IsOptional && dependency.HasDefaultValue && dependency.DefaultValue == null && (int)dependency.Attributes == 0x1010,
            "JobHandle default metadata and flags"
        );
        using FastBoundingSearch omitted = new FastBoundingSearch(1);
        Check(
            (Allocator)Field(omitted, "_allocator") == Allocator.Persistent && !(bool)Field(omitted, "_inverseLogic"),
            "omitted constructor defaults execute"
        );
        JobHandle empty = omitted.ScheduleFind(default);
        Check(Field(empty, "Pending") == null && omitted.HitsCount == 0, "omitted empty dependency is default JobHandle");
        omitted.Add(new float3(-1, -1, -1), new float3(1, 1, 1));
        JobHandle pending = omitted.ScheduleFind(default);
        Check(Field(pending, "Pending") != null && omitted.HitsCount == 0, "omitted dependency schedules deferred managed work");
        pending.Complete();
        Check(omitted.HitsCount == 1 && omitted.GetResults()[0] == 0, "default dependency completes query");
        using FastBoundingSearch reflected = (FastBoundingSearch)ctor.Invoke(new object[] { 1, Type.Missing, Type.Missing });
        Check(
            (Allocator)Field(reflected, "_allocator") == Allocator.Persistent && !(bool)Field(reflected, "_inverseLogic"),
            "reflection binder consumes original constructor defaults"
        );
        JobHandle reflectedDefault = (JobHandle)schedule.Invoke(reflected, new object[] { default(float3), Type.Missing });
        Check(Field(reflectedDefault, "Pending") == null, "reflection binder consumes original struct default");
    }
}

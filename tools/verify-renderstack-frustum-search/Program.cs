using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using RenderStackStructure.Core.Collections;
using Unity.Burst;
using Unity.Burst.Intrinsics;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

internal static unsafe class Program
{
    private static int checks;
    private static readonly Type Outer = typeof(FastFrustumSearch);

    private static void Check(bool yes, string label)
    {
        checks++;
        if (!yes)
            throw new Exception(label);
    }

    private static T Throws<T>(Action action)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T e)
        {
            checks++;
            return e;
        }
        throw new Exception("Missing " + typeof(T).Name);
    }

    private static object Field(object value, string name) =>
        value.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).GetValue(value);

    private static void Set(object value, string name, object data) =>
        value.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public).SetValue(value, data);

    private static object Invoke(MethodBase method, object target, params object[] args)
    {
        try
        {
            return method is ConstructorInfo c ? c.Invoke(args) : ((MethodInfo)method).Invoke(target, args);
        }
        catch (TargetInvocationException e) when (e.InnerException != null)
        {
            ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            throw;
        }
    }

    private static object Call(object value, string name, params object[] args) =>
        Invoke(value.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic), value, args);

    private static Type Nested(string name) => Outer.GetNestedType(name, BindingFlags.NonPublic | BindingFlags.Public);

    private static AabbStreams Bounds(FastFrustumSearch s) => (AabbStreams)Field(s, "_bounds");

    private static int* Counters(FastFrustumSearch s) => (int*)((NativeArray<int>)Field(Field(s, "_hits"), "_counters")).GetUnsafePtr();

    private static Plane[] Cube(float d = 1f) =>
        new[]
        {
            new Plane(new Vector3(1, 0, 0), d),
            new Plane(new Vector3(-1, 0, 0), d),
            new Plane(new Vector3(0, 1, 0), d),
            new Plane(new Vector3(0, -1, 0), d),
            new Plane(new Vector3(0, 0, 1), d),
            new Plane(new Vector3(0, 0, -1), d),
        };

    private static Plane[] Constant(float d) => Enumerable.Range(0, 6).Select(_ => new Plane(new Vector3(0, 0, 0), d)).ToArray();

    private static int Bits(float f) => BitConverter.SingleToInt32Bits(f);

    private static float F(int n) => BitConverter.Int32BitsToSingle(n);

    private static int[] Copy(NativeSlice<int> slice)
    {
        int[] a = new int[slice.Length];
        for (int i = 0; i < a.Length; i++)
            a[i] = slice[i];
        return a;
    }

    private static void LayoutsAndStorage()
    {
        Check(
            Unsafe.SizeOf<float3>() == 12
                && Unsafe.SizeOf<float4>() == 16
                && Unsafe.SizeOf<v256>() == 32
                && Unsafe.SizeOf<Plane>() == 16
                && Unsafe.SizeOf<JobHandle>() == 16,
            "boundary layouts"
        );
        foreach (
            var p in new[]
            {
                ("FrustumPlane", 40),
                ("Frustum", 240),
                ("DistanceLimit", 72),
                ("WidePlane", 152),
                ("WideLimit", 184),
                ("QueryJob", 368),
                ("ChunkJob", 368),
            }
        )
            Check(Marshal.SizeOf(Nested(p.Item1)) == p.Item2, "selected layout " + p.Item1);
        foreach (string n in new[] { "FrustumPlane", "Frustum", "DistanceLimit" })
            Check(Nested(n).IsNestedPrivate, "original visibility restored");
        Check(
            Marshal.OffsetOf(Nested("FrustumPlane"), "Normal").ToInt32() == 24
                && Marshal.OffsetOf(Nested("QueryJob"), "Hits").ToInt32() == 320,
            "selected offsets"
        );
        foreach (int capacity in new[] { int.MinValue, -1, 0, 63, 64, 65, 79, 80 })
        {
            using FastFrustumSearch s = new(capacity);
            Check(s.Capacity == Math.Max(capacity, 64) && s.Count == 0 && s.HitsCount == 0, "capacity clamp");
            AabbStreams b = Bounds(s);
            Check(b.Stride == (unchecked(s.Capacity + 15) & ~15), "stride");
            for (int stream = 0; stream < 7; stream++)
            for (int i = 0; i < b.Stride; i++)
                Check(
                    Bits(b.Stream(stream)[i])
                        == Bits(
                            stream < 3 ? 1E30f
                            : stream < 6 ? -1E30f
                            : 0f
                        ),
                    "whole stride padding"
                );
        }
        FixtureLog.Reset();
        Throws<FixtureException>(() => new FastFrustumSearch(int.MaxValue));
        Check(FixtureLog.Events[0].StartsWith("allocate:-60129542144:64:"), "wrapped stride allocation");
        for (int fail = 1; fail <= 5; fail++)
        {
            FixtureLog.Reset();
            FixtureLog.FailAllocation = fail;
            Throws<FixtureException>(() => new FastFrustumSearch(64));
            Check(FixtureLog.AllocationCalls == fail && FixtureLog.FreeCalls == 0, "constructor no failure cleanup");
        }
        FixtureLog.Reset();
        FastFrustumSearch search = new(70);
        float3 z = new(0, 0, 0);
        float[] inputs = { -3, 0, F(int.MinValue), float.MaxValue, float.PositiveInfinity, float.NegativeInfinity, float.NaN, 2 };
        for (int i = 0; i < inputs.Length; i++)
        {
            Check(search.Add(z, z, inputs[i]) == i, "Add index");
            float sq = inputs[i] * inputs[i];
            Check(Bits(Bounds(search).Stream(6)[i]) == Bits(sq < float.MaxValue ? sq : float.MaxValue), "distance saturation");
        }
        Check(search.Find(Cube()).Length == 8, "initial hits");
        Check(search.Set(0, new float3(5, 5, 5), new float3(6, 6, 6), 4), "Set");
        Check(search.HitsCount == 8, "Set stale hits");
        Check(!search.Set(-1, z, z) && !search.RemoveAt(int.MaxValue), "unsigned bounds");
        Check(search.RemoveAt(0) && search.Count == 7, "move last");
        Check(Bounds(search).Stream(6)[0] == 4 && Bounds(search).Stream(6)[7] == 0, "move and pad distance");
        search.Clear();
        Check(search.Count == 0 && search.HitsCount == 8, "Clear stale cache");
        Check(search.Find(null).Length == 0, "empty skips null planes");
        for (int i = 0; i < 70; i++)
            Check(search.Add(z, z) == i, "fill capacity");
        Check(search.Add(z, z) == -1, "full Add");
        using FastFrustumSearch smaller = new(64);
        Throws<ArgumentException>(() => search.CopyTo(smaller));
        for (int i = 0; i < 60; i++)
            search.RemoveAt(0);
        smaller.Add(z, z);
        smaller.Find(Cube());
        search.CopyTo(smaller);
        Check(smaller.Count == 10 && smaller.HitsCount == 0, "copy active count not logical capacity");
        Check(Throws<ArgumentNullException>(() => search.CopyTo(null)).ParamName == "dst", "copy null identity");
        search.CopyTo(search);
        Check(search.HitsCount == 0, "self copy clears cache");
        Check(
            FastFrustumSearch.ResizeIfNeeded(search, 71, out FastFrustumSearch grown) && grown.Capacity == 140 && grown.Count == 10,
            "resize publication/copy"
        );
        Check(!FastFrustumSearch.ResizeIfNeeded(grown, 140, out FastFrustumSearch none) && none == null, "resize no-op");
        grown.Dispose();
    }

    private static void MasksAndPrivateHelpers()
    {
        using FastFrustumSearch s = new(64);
        float3 zero = new(0, 0, 0);
        for (int i = 0; i < 8; i++)
            s.Add(zero, zero, 2);
        Check(s.Find(Constant(F(0x7FC01234))).Length == 8, "positive NaN sign accepted");
        Check(s.Find(Constant(float.NaN)).Length == 0, "negative NaN sign rejected");
        Plane[] negativeZero = Constant(F(int.MinValue));
        for (int i = 0; i < 6; i++)
            negativeZero[i].normal = new Vector3(F(int.MinValue), F(int.MinValue), F(int.MinValue));
        Check(s.Find(negativeZero).Length == 0, "negative zero sign rejected");
        int* hits = (int*)s.Hits.GetUnsafePtr();
        hits[0] = 123;
        Check(s.Find(Constant(-1)).Length == 0 && hits[0] == 123, "first-pair shortcut skips stores");
        Plane[] p = Constant(1);
        p[2].distance = -1;
        hits[0] = 123;
        Check(s.Find(p).Length == 0 && hits[0] == 7, "later rejection retains mask0 speculative stores");
        hits[0] = 123;
        Check(s.Find(Constant(1), new float3(float.PositiveInfinity, 0, 0)).Length == 0 && hits[0] == 123, "distance rejection shortcut");
        using FastFrustumSearch tail = new(64);
        tail.Add(zero, zero, 1);
        Check(tail.Find(Constant(1)).Length == 8 && tail.Find(Constant(1), zero).Length == 8, "degenerate planes expose padded lanes");
        Check(
            tail.Find(Constant(1), new float3(.25f, 0, 0)).Length == 1 && tail.Find(Cube()).Length == 1,
            "normal finite padding exclusion"
        );
        object plane = Call(tail, "CreatePlane", new Plane(new Vector3(F(0x7FC00001), F(int.MinValue), -1), 1));
        AabbStreams b = Bounds(tail);
        Check(
            Pointer.Unbox(Field(plane, "X")) == b.Stream(0)
                && Pointer.Unbox(Field(plane, "Y")) == b.Stream(4)
                && Pointer.Unbox(Field(plane, "Z")) == b.Stream(2),
            "NaN,negative-zero,negative support choices"
        );
        object wide = Invoke(Nested("WidePlane").GetConstructors()[0], null, plane);
        v256 normal = (v256)Field(wide, "_ny");
        Check(Bits(normal.Float0) == int.MinValue && Bits(normal.Float7) == int.MinValue, "wide broadcast bits");
        object limit = Call(tail, "CreateLimit", new float3(1, 2, 3), Pointer.Box(b.Stream(6), typeof(float*)));
        object wideLimit = Invoke(Nested("WideLimit").GetConstructors()[0], null, limit);
        Check(((v256)Field(wideLimit, "_half")).Float7 == .5f && ((v256)Field(wideLimit, "_y")).Float0 == 2, "wide limit broadcasts");
        Check(
            (int)Call(Activator.CreateInstance(Nested("DistanceLimit")), "Inside", int.MinValue) == 15,
            "null limit returns before pointer reads"
        );
        Throws<NotImplementedException>(() => Call(wide, "Distance", 0));
        Throws<NotImplementedException>(() => Call(wideLimit, "Inside", 0));
        for (int i = 0; i < 4; i++)
        {
            b.Stream(3)[i] = 1E20f;
            b.Stream(4)[i] = -1E20f;
            b.Stream(5)[i] = 3;
        }
        float4 result = (float4)Call(Call(tail, "CreatePlane", new Plane(new Vector3(1, 1, 1), 4)), "Distance", 0);
        Check(result.x == 7 && result.w == 7, "rounded plane addition association");
        for (int count = 0; count <= 17; count++)
        {
            using FastFrustumSearch q = new(64);
            for (int i = 0; i < count; i++)
                q.Add(zero, zero);
            Check(q.Find(Cube()).Length == count, "tail lengths");
        }
    }

    private static bool Oracle(float3 min, float3 max, float distance, Plane[] planes, float3 position, bool limited)
    {
        if (limited)
        {
            float x = (max.x + min.x) * .5f - position.x,
                y = (max.y + min.y) * .5f - position.y,
                z = (max.z + min.z) * .5f - position.z;
            float sq = (y * y + x * x) + z * z;
            float cap = distance * distance;
            cap = cap < float.MaxValue ? cap : float.MaxValue;
            if (!(cap >= sq))
                return false;
        }
        foreach (Plane p in planes)
        {
            float x = p.normal.x >= 0 ? max.x : min.x,
                y = p.normal.y >= 0 ? max.y : min.y,
                z = p.normal.z >= 0 ? max.z : min.z;
            if (Bits(((p.normal.y * y + p.normal.x * x) + p.normal.z * z) + p.distance) < 0)
                return false;
        }
        return true;
    }

    private static void RandomAndJobs()
    {
        Random r = new(0x1A4F);
        using FastFrustumSearch search = new(160);
        Plane[] planes = Cube(3);
        float3 position = new(.5f, -.25f, .75f);
        for (int trial = 0; trial < 180; trial++)
        {
            search.Clear();
            List<(float3 Min, float3 Max, float Distance)> rows = new();
            int count = r.Next(1, 160);
            for (int i = 0; i < count; i++)
            {
                float3 min = new((float)r.NextDouble() * 12 - 6, (float)r.NextDouble() * 12 - 6, (float)r.NextDouble() * 12 - 6);
                float3 max = new(min.x + (float)r.NextDouble() * 3, min.y + (float)r.NextDouble() * 3, min.z + (float)r.NextDouble() * 3);
                float distance = (float)r.NextDouble() * 10;
                rows.Add((min, max, distance));
                search.Add(min, max, distance);
            }
            foreach (bool limited in new[] { false, true })
            {
                int[] actual = Copy(limited ? search.Find(planes, position) : search.Find(planes));
                int[] expected = rows.Select((v, i) => (v, i))
                    .Where(x => Oracle(x.v.Min, x.v.Max, x.v.Distance, planes, position, limited))
                    .Select(x => x.i)
                    .ToArray();
                Check(actual.Length == expected.Length, "random count");
                for (int i = 0; i < actual.Length; i++)
                    Check(actual[i] == expected[i], "random ordered hit");
            }
        }
        foreach (int count in new[] { 1, 4095, 4096, 4097, 32767, 32768, 32769, 36865 })
        {
            using FastFrustumSearch s = new(count);
            for (int i = 0; i < count; i++)
                s.Add(new float3(i % 3 == 0 ? 0 : 9, 0, 0), new float3(i % 3 == 0 ? 0 : 9, 0, 0));
            s.Find(Cube());
            int cached = s.HitsCount,
                done = 0;
            FixtureLog.Events.Clear();
            FixtureLog.ReverseChunks = count % 2 == 1;
            JobHandle handle = s.ScheduleFind(Cube(), JobHandle.FromAction(() => done++));
            Check(done == 0 && s.HitsCount == cached, "deferred schedule");
            Check(
                FixtureLog.Events.Contains(
                    count < 32768 ? "schedule-single:QueryJob" : "schedule-parallel:ChunkJob:" + ((count + 4095) / 4096) + ":1"
                ),
                "threshold chunks batch"
            );
            handle.Complete();
            Check(done == 1 && s.HitsCount == (count + 2) / 3, "job dependency/count");
            int[] result = Copy(s.GetResults());
            for (int i = 0; i < result.Length; i++)
                Check(result[i] == i * 3, "reverse chunk ordered compaction");
        }
        FixtureLog.ReverseChunks = false;
        using FastFrustumSearch empty = new(64);
        int dep = 0;
        JobHandle original = JobHandle.FromAction(() => dep++);
        JobHandle returned = empty.ScheduleFind(null, original);
        Check(dep == 0 && empty.HitsCount == 0, "empty schedule");
        returned.Complete();
        Check(dep == 1, "incoming dependency returned");
        using FastFrustumSearch invalid = new(64);
        invalid.Add(default, default);
        invalid.Find(Cube());
        int* counters = Counters(invalid);
        counters[1] = 123;
        Throws<NullReferenceException>(() => invalid.Find(null));
        Check(counters[1] == 0 && counters[0] == 1, "Find resets completion first");
        counters[1] = 123;
        Throws<NullReferenceException>(() => invalid.ScheduleFind(null));
        Check(counters[1] == 123 && counters[0] == 1, "Schedule validates first");
        for (int n = 0; n < 6; n++)
            Throws<IndexOutOfRangeException>(() => invalid.Find(new Plane[n]));
        foreach (int n in new[] { int.MinValue, -8, -1, 0, 1, 8, int.MaxValue })
        {
            Set(invalid, "_count", n);
            Check(
                (int)Outer.GetProperty("GroupCount", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(invalid)
                    == (unchecked(n + 7) >> 3),
                "group wrap"
            );
        }
        Set(invalid, "_count", 1);
        FixtureLog.Reset();
        FixtureLog.FailMemory = 1;
        Throws<FixtureException>(invalid.Clear);
        Check(invalid.Count == 1, "failed Clear count retained");
        FixtureLog.Reset();
        FixtureLog.FailFree = 1;
        Throws<FixtureException>(invalid.Dispose);
        Check(FixtureLog.FreeCalls == 1, "bounds dispose failure aborts hits cleanup");
        FixtureLog.Reset();
    }

    private static void BurstCache()
    {
        Type type = Nested("Query_00001A2D_0024BurstDirectCall");
        FieldInfo pointer = type.GetField("Pointer", BindingFlags.NonPublic | BindingFlags.Static);
        MethodInfo getter = type.GetMethod("GetFunctionPointer", BindingFlags.NonPublic | BindingFlags.Static),
            discard = type.GetMethod("GetFunctionPointerDiscard", BindingFlags.NonPublic | BindingFlags.Static);
        int calls = 0;
        Delegate captured = null;
        pointer.SetValue(null, IntPtr.Zero);
        BurstCompiler.Compile = d =>
        {
            calls++;
            captured = d;
            return IntPtr.Zero;
        };
        object[] args = { new IntPtr(99) };
        Invoke(discard, null, args);
        Check((IntPtr)args[0] == IntPtr.Zero && calls == 1, "discard ref write");
        Delegate first = captured;
        Check((IntPtr)Invoke(getter, null) == IntPtr.Zero && calls == 2, "zero cache retries");
        Check(!ReferenceEquals(first, captured), "each zero-pointer retry creates a fresh delegate");
        BurstCompiler.Compile = d =>
        {
            calls++;
            captured = d;
            return new IntPtr(123);
        };
        Check((IntPtr)Invoke(getter, null) == new IntPtr(123) && calls == 3, "cache publish");
        Check((IntPtr)Invoke(getter, null) == new IntPtr(123) && calls == 3, "cache reuse");
        Check(
            captured.Method.Name == "Query"
                && captured.Target == null
                && captured.GetType().GetCustomAttribute<UnmanagedFunctionPointerAttribute>().CallingConvention == CallingConvention.Cdecl,
            "original static Query/Cdecl delegate"
        );
        BurstCompiler.IsEnabled = false;
        using FastFrustumSearch s = new(64);
        s.Add(default, default);
        Check(s.Find(Cube()).Length == 1 && calls == 3, "disabled skips pointer and compiler");
        pointer.SetValue(null, IntPtr.Zero);
        BurstCompiler.Compile = d =>
        {
            calls++;
            return IntPtr.Zero;
        };
        BurstCompiler.IsEnabled = true;
        Check(s.Find(Cube()).Length == 1 && calls == 4, "enabled zero pointer fallback");
        BurstCompiler.Compile = d => throw new FixtureException("compile");
        Throws<FixtureException>(() => s.Find(Cube()));
        Check((IntPtr)pointer.GetValue(null) == IntPtr.Zero, "compile failure no publish");
        BurstCompiler.IsEnabled = false;
        BurstCompiler.Compile = null;
        pointer.SetValue(null, IntPtr.Zero);
    }

    private static void Main()
    {
        try
        {
            LayoutsAndStorage();
            MasksAndPrivateHelpers();
            RandomAndJobs();
            BurstCache();
            Console.WriteLine("RENDERSTACK_FRUSTUM_SEARCH_OK checks=" + checks);
        }
        finally
        {
            FixtureLog.Release();
        }
    }
}

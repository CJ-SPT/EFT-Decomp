using System;
using System.Collections.Generic;
using System.Reflection;
using RenderStackStructure.Core.Collections;
using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;

internal static unsafe class BurstResolverChecks
{
    private static int checks;
    private delegate void Discard(ref IntPtr result);
    private const BindingFlags Static = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;

    private static void Check(bool value, string name)
    {
        checks++;
        if (!value)
            throw new InvalidOperationException(name);
    }

    private static void Throws(Action action, string name)
    {
        try
        {
            action();
        }
        catch (ApplicationException)
        {
            checks++;
            return;
        }
        throw new InvalidOperationException(name);
    }

    private static void Resolver(string name, string targetName)
    {
        Type type = typeof(FastBoundingSearch).GetNestedType(name, BindingFlags.NonPublic);
        FieldInfo cache = type.GetField("Pointer", Static);
        Discard discard = type.GetMethod("GetFunctionPointerDiscard", Static).CreateDelegate<Discard>();
        Func<IntPtr> get = type.GetMethod("GetFunctionPointer", Static).CreateDelegate<Func<IntPtr>>();
        IntPtr Read() => (IntPtr)cache.GetValue(null);
        void Write(long value) => cache.SetValue(null, new IntPtr(value));
        List<Delegate> delegates = new();
        BurstCompiler.IsEnabled = false;
        Write(0);
        BurstCompiler.Compile = method =>
        {
            delegates.Add(method);
            Check(method.Target == null && method.Method.IsStatic, "fresh delegate has static null target");
            Check(
                method.Method.DeclaringType == typeof(FastBoundingSearch) && method.Method.Name == targetName,
                "delegate targets original entry, not managed fallback"
            );
            Check(
                method.GetType().DeclaringType == typeof(FastBoundingSearch) && method.GetInvocationList().Length == 1,
                "exact nested typed delegate"
            );
            return IntPtr.Zero;
        };
        IntPtr result = new(77);
        discard(ref result);
        Check(result == IntPtr.Zero && Read() == IntPtr.Zero && delegates.Count == 1, "zero compile overwrites incoming ref result");
        Check(
            get() == IntPtr.Zero && delegates.Count == 2 && !ReferenceEquals(delegates[0], delegates[1]),
            "zero cache retries with fresh delegate"
        );
        Write(123);
        result = new(888);
        discard(ref result);
        Check(
            result == new IntPtr(123) && get() == result && delegates.Count == 2,
            "cached pointer bypasses compiler and overwrites result"
        );
        Write(0);
        BurstCompiler.Compile = method =>
        {
            delegates.Add(method);
            return new IntPtr(456);
        };
        Check(get() == new IntPtr(456) && Read() == new IntPtr(456), "successful compile publishes pointer");
        int count = delegates.Count;
        Check(get() == new IntPtr(456) && delegates.Count == count, "success reuses cached pointer");
        Write(0);
        BurstCompiler.Compile = _ => throw new ApplicationException("compile");
        result = new(91);
        Throws(() => discard(ref result), "compiler exception propagates");
        Check(result == new IntPtr(91) && Read() == IntPtr.Zero, "exception leaves ref result and cache unchanged");
        BurstCompiler.Compile = _ =>
        {
            Write(789);
            throw new ApplicationException("reentrant");
        };
        Throws(() => discard(ref result), "reentrant compiler failure propagates");
        Check(result == new IntPtr(91) && Read() == new IntPtr(789), "compiler failure preserves callback cache mutation");
        foreach (long returned in new long[] { 0, 654, -1, long.MinValue, long.MaxValue })
        {
            Write(0);
            BurstCompiler.Compile = _ =>
            {
                Check(Read() == IntPtr.Zero, "cache stays zero during compile");
                Write(321);
                return new IntPtr(returned);
            };
            result = new(92);
            discard(ref result);
            Check(
                Read() == new IntPtr(returned) && result == new IntPtr(returned),
                "compiler return replaces callback cache then ref rereads cache"
            );
        }
        Write(0);
        int depth = 0;
        BurstCompiler.Compile = _ =>
        {
            if (depth++ == 0)
            {
                Check(get() == new IntPtr(222), "nested zero resolver can publish inner result");
                return new IntPtr(111);
            }
            return new IntPtr(222);
        };
        Check(get() == new IntPtr(111) && Read() == new IntPtr(111) && depth == 2, "outer compiler publication replaces inner cache");
        Write(0);
        BurstCompiler.Compile = null;
    }

    public static int Run()
    {
        checks = 0;
        Resolver("WriteAll_00001A0C_0024BurstDirectCall", "WriteAll");
        Resolver("Query_00001A0D_0024BurstDirectCall", "Query");
        int calls = 0;
        BurstCompiler.Compile = _ =>
        {
            calls++;
            return IntPtr.Zero;
        };
        using FastBoundingSearch search = new(8, allocator: Allocator.Temp);
        FastBoundingSearch.Aabb[] values =
        {
            new() { Min = new float3(-1, -1, -1), Max = new float3(1, 1, 1) },
        };
        BurstCompiler.IsEnabled = true;
        search.SetAll(new NativeArray<FastBoundingSearch.Aabb>(values));
        Check(search.Count == 1 && calls == 1, "enabled writer zero pointer uses original managed writer");
        Check(search.Find(new float3(0, 0, 0)).Length == 1 && calls == 2, "enabled query zero pointer uses original SSE fallback");
        Check(search.Find(new float3(3, 0, 0)).Length == 0 && calls == 3, "zero query retries and handles miss");
        BurstCompiler.IsEnabled = false;
        int prior = calls;
        Check(search.Find(new float3(0, 0, 0)).Length == 1 && calls == prior, "disabled dispatch skips resolver");
        BurstCompiler.IsEnabled = true;
        BurstCompiler.Compile = _ => throw new ApplicationException("dispatch");
        Throws(() => search.Find(new float3(0, 0, 0)), "enabled dispatcher propagates compiler failure");
        Check(search.HitsCount == 1, "query failure retains prior published hit count");
        BurstCompiler.IsEnabled = false;
        BurstCompiler.Compile = null;
        return checks;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using RenderStackStructure.Core.Collections;
using UnityEngine;
using UnityEngine.Rendering;

internal static class Program
{
    private static int checks;

    private sealed class Failure : Exception
    {
        public Failure(string message)
            : base(message) { }
    }

    [StructLayout(LayoutKind.Sequential, Size = 12)]
    private struct Small
    {
        public int Value;
    }

    [StructLayout(LayoutKind.Sequential, Size = 80)]
    private struct Large
    {
        public int Value;
    }

    [StructLayout(LayoutKind.Sequential, Size = 480)]
    private struct CameraSized
    {
        public int Value;
    }

    private struct References
    {
        public string Value;
    }

    private static void Check(bool condition, string name)
    {
        checks++;
        if (!condition)
            throw new Exception(name + " calls=" + string.Join(",", Boundary.Calls));
    }

    private static T Throws<T>(Action action, string name)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T error)
        {
            Check(true, name);
            return error;
        }
        throw new Exception("Expected " + typeof(T).Name + ": " + name);
    }

    private static T Field<T>(object value, string name) =>
        (T)value.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(value);

    private static GraphicsBuffer Gpu<T>(ConstantBuffer<T> value)
        where T : struct => Field<GraphicsBuffer>(value, "_gpuBuffer");

    private static HashSet<Material> Materials<T>(ConstantBuffer<T> value)
        where T : struct => Field<HashSet<Material>>(value, "_materials");

    private static HashSet<ComputeShader> Computes<T>(ConstantBuffer<T> value)
        where T : struct => Field<HashSet<ComputeShader>>(value, "_computeShaders");

    private static void Sequence(params string[] expected) =>
        Check(Boundary.Calls.SequenceEqual(expected), "sequence " + string.Join(",", expected));

    private static bool Has(string call) => Boundary.Calls.Contains(call);

    private static ConstantBuffer<int> New(string name = "test", GraphicsBuffer.UsageFlags flags = 0)
    {
        Boundary.Reset();
        var value = new ConstantBuffer<int>(7, name, flags);
        Boundary.Reset();
        return value;
    }

    private static void Generic<T>(T data, T changed)
        where T : struct
    {
        Boundary.Reset();
        int size = System.Runtime.CompilerServices.Unsafe.SizeOf<T>();
        var b = new ConstantBuffer<T>(data);
        Sequence(
            "sizeof:" + typeof(T).Name,
            $"buffer.ctor:512:0:1:{size}",
            "buffer.name:" + typeof(T).Name,
            "property.id:" + typeof(T).Name,
            "buffer.data"
        );
        Check(b.IsValid && EqualityComparer<T>.Default.Equals(b.Data, data), "generic construction " + typeof(T));
        Check(Field<T[]>(b, "_data").Length == 1 && Gpu(b).Count == 1 && Gpu(b).Stride == size, "single CPU/GPU element " + typeof(T));
        var gpu = Gpu(b);
        Boundary.Reset();
        b.Data = changed;
        Sequence("buffer.data");
        Check(
            EqualityComparer<T>.Default.Equals(b.Data, changed)
                && EqualityComparer<T>.Default.Equals((T)gpu.LastUpload.GetValue(0), changed),
            "generic upload " + typeof(T)
        );
        Boundary.Reset();
        var unopened = b.Open();
        Sequence("buffer.usage");
        Check(!unopened.IsCreated, "open None default " + typeof(T));
        gpu.Flags = GraphicsBuffer.UsageFlags.LockBufferForWrite;
        Boundary.Reset();
        var view = b.Open();
        Sequence("buffer.usage", "buffer.lock:0:1");
        Check(view.IsCreated && view.Length == 1, "open write view " + typeof(T));
        view[0] = data;
        Boundary.Reset();
        b.Close();
        Sequence("buffer.unlock:1");
        Check(EqualityComparer<T>.Default.Equals(b.Data, changed), "GPU write never mutates CPU data " + typeof(T));
        gpu.Flags = (GraphicsBuffer.UsageFlags)3;
        Boundary.Reset();
        Check(!b.Open().IsCreated, "usage equality not flag containment " + typeof(T));
        Boundary.Reset();
        b.Dispose();
        Sequence("buffer.dispose");
        Check(!b.IsValid && gpu.Disposed && EqualityComparer<T>.Default.Equals(b.Data, default), "dispose lifetime " + typeof(T));
        Boundary.Reset();
        b.Data = data;
        Sequence();
        Check(EqualityComparer<T>.Default.Equals(b.Data, data), "postdispose CPU write " + typeof(T));
        b.Dispose();
        Check(EqualityComparer<T>.Default.Equals(b.Data, data), "duplicate dispose skips clear " + typeof(T));
        b.Clear();
        Check(EqualityComparer<T>.Default.Equals(b.Data, default), "clear invalid CPU " + typeof(T));
        Throws<NullReferenceException>(() => b.Open(), "disposed Open has raw null failure " + typeof(T));
        Throws<NullReferenceException>(() => b.Close(), "disposed Close has raw null failure " + typeof(T));
    }

    private static void ConstructorsAndData()
    {
        var b = New("");
        Check(Gpu(b).RecordedName == "" && Field<string>(b, "_name") == "", "empty name retained");
        b = New(null);
        Check(Gpu(b).RecordedName == "Int32", "null name type name");
        var ctor = typeof(ConstantBuffer<int>).GetConstructor(new[] { typeof(int), typeof(string), typeof(GraphicsBuffer.UsageFlags) });
        var parameters = ctor.GetParameters();
        Check(parameters[1].HasDefaultValue && parameters[1].DefaultValue == null, "metadata-backed reflected null name default");
        Check(
            parameters[2].HasDefaultValue && (GraphicsBuffer.UsageFlags)parameters[2].DefaultValue == GraphicsBuffer.UsageFlags.None,
            "metadata-backed reflected zero usage default"
        );
        Check((int)parameters[1].Attributes == 0x1010 && (int)parameters[2].Attributes == 0x1010, "optional default flags preserved");
        b = (ConstantBuffer<int>)ctor.Invoke(new object[] { 13, Type.Missing, Type.Missing });
        Check(b.Data == 13 && Gpu(b).RecordedName == "Int32" && Gpu(b).Flags == 0, "reflection binder consumes native defaults");
        b = New("lock", GraphicsBuffer.UsageFlags.LockBufferForWrite);
        Check(Field<GraphicsBuffer.UsageFlags>(b, "_flags") == GraphicsBuffer.UsageFlags.LockBufferForWrite, "usage stored");
        Boundary.Callback = call =>
        {
            if (call == "buffer.data")
                throw new Failure(call);
        };
        Throws<Failure>(() => b.Data = 18, "upload failure");
        Check(b.Data == 18, "CPU commits before upload failure");
        Boundary.Reset();
        var privateCtor = typeof(ConstantBuffer<int>).GetConstructor(
            BindingFlags.Instance | BindingFlags.NonPublic,
            null,
            Type.EmptyTypes,
            null
        );
        b = (ConstantBuffer<int>)privateCtor.Invoke(null);
        Check(!b.IsValid && b.Data == 0 && Field<int>(b, "_stride") == 0, "private constructor no GPU");
        b.Data = 11;
        Boundary.Reset();
        b.Dispose();
        Sequence();
        Check(b.Data == 11, "private invalid dispose skips CPU cleanup");
        Check(
            Throws<ObjectDisposedException>(() => b.BindTo(new Material()), "private disposed binding").ObjectName == "ConstantBuffer ",
            "disposed name concatenation null"
        );
        foreach (string stage in new[] { "sizeof:Int32", "buffer.ctor:512:0:1:4", "buffer.name:fault", "property.id:fault", "buffer.data" })
        {
            Boundary.Reset();
            int before = Boundary.Created.Count;
            Boundary.Callback = call =>
            {
                if (call == stage)
                    throw new Failure(call);
            };
            Throws<Failure>(() => new ConstantBuffer<int>(5, "fault"), "constructor failure " + stage);
            Check(!Has("buffer.dispose"), "constructor adds no cleanup " + stage);
            Check(Boundary.Created.Count == before + (stage == "sizeof:Int32" ? 0 : 1), "constructor allocation order " + stage);
        }
        Boundary.Reset();
        b = New();
        Boundary.Callback = call =>
        {
            if (call == "buffer.usage")
                throw new Failure(call);
        };
        Throws<Failure>(() => b.Open(), "Open usage failure");
        Check(!Has("buffer.lock:0:1"), "no lock after usage failure");
        Boundary.Reset();
        b.Close();
        Sequence("buffer.unlock:1");
        Boundary.Reset();
        Gpu(b).Disposed = true;
        Check(b.IsValid, "validity tests reference only");
    }

    private static void Bindings()
    {
        var b = New();
        var m = new Material() { Label = "m" };
        var c = new ComputeShader() { Label = "c" };
        var command = new CommandBuffer();
        var block = new MaterialPropertyBlock();
        b.BindTo(m);
        b.BindTo(m);
        Check(Materials(b).Count == 1 && Boundary.Calls.Count == 2, "duplicate material binds still invoke API");
        Sequence("material:m:71:live:0:4", "material:m:71:live:0:4");
        Boundary.Reset();
        b.BindTo(c);
        b.BindTo(command, c);
        Check(Computes(b).Count == 1, "shared compute tracking across command/direct");
        Sequence("compute:c:71:live:0:4", "command.compute:c:71:live:0:4");
        Boundary.Reset();
        b.BindTo(block);
        b.BindTo(command);
        Sequence("block:71:live:0:4", "command.global:71:live:0:4");
        Check(Field<bool>(b, "_usedGlobal"), "global flag after API");
        Boundary.Reset();
        Check(b.UnbindFrom(command) && b.UnbindFrom(command), "global unbind repeat remains true");
        Check(Field<bool>(b, "_usedGlobal"), "global unbind doesn't reset tracking");
        Sequence("command.global:71:null:0:4", "command.global:71:null:0:4");
        Boundary.Reset();
        Check(b.UnbindFrom(m) && !b.UnbindFrom(m) && Materials(b).Count == 0, "material removes once");
        Sequence("material:m:71:null:0:4");
        Boundary.Reset();
        var error = Throws<ArgumentNullException>(() => b.UnbindFrom(c), "compute null buffer wrapper failure");
        Check(error.ParamName == "buffer" && Computes(b).Count == 0 && !b.UnbindFrom(c), "compute removes before wrapper failure");
        Sequence("compute:c:71:null:0:4");
        Boundary.Reset();
        Check(b.UnbindFrom(block) && b.UnbindFrom(block), "block unbind unconditional");
        Sequence("block:71:null:0:4", "block:71:null:0:4");
        b = New();
        Check(!b.UnbindFrom((CommandBuffer)null), "unused global short-circuits null command");
        Check(!b.UnbindFrom((Material)null) && !b.UnbindFrom((ComputeShader)null), "absent null tracking removes false");
        Throws<NullReferenceException>(() => b.BindTo((Material)null), "material null after tracking");
        Check(Materials(b).Contains(null), "material null was added");
        Throws<NullReferenceException>(() => b.UnbindFrom((Material)null), "material null remove then invoke");
        Check(Materials(b).Count == 0, "null material removed before failure");
        Throws<NullReferenceException>(() => b.BindTo((ComputeShader)null), "compute null after tracking");
        Check(Computes(b).Contains(null), "compute null added");
        Throws<NullReferenceException>(() => b.UnbindFrom((ComputeShader)null), "null compute remove then invoke");
        Check(Computes(b).Count == 0, "null compute removed before failure");
        Throws<NullReferenceException>(() => b.BindTo((CommandBuffer)null, c), "null command before external call");
        Check(Computes(b).Contains(c), "compute tracked before command failure");
        Check(
            Throws<ArgumentNullException>(() => b.BindTo(command, null), "null shader command wrapper").ParamName == "computeShader",
            "command shader parameter"
        );
        Check(Computes(b).Contains(null), "null shader tracked before validation");
        Throws<NullReferenceException>(() => b.BindTo((MaterialPropertyBlock)null), "null block");
        b = New();
        Boundary.Callback = call =>
        {
            if (call.StartsWith("command.global:"))
                throw new Failure(call);
        };
        Throws<Failure>(() => b.BindTo(command), "global bind external failure");
        Check(!Field<bool>(b, "_usedGlobal"), "global flag only after success");
        Boundary.Reset();
        b.BindTo(command);
        Boundary.Callback = call =>
        {
            if (call.StartsWith("command.global:"))
                throw new Failure(call);
        };
        Throws<Failure>(() => b.UnbindFrom(command), "global unbind failure");
        Check(Field<bool>(b, "_usedGlobal"), "failed unbind keeps tracking");
        Boundary.Reset();
        b = New();
        Boundary.Callback = call =>
        {
            if (call.StartsWith("material:"))
                throw new Failure(call);
        };
        Throws<Failure>(() => b.BindTo(m), "material bind failure");
        Check(Materials(b).Contains(m), "material retained before failed API");
        Throws<Failure>(() => b.UnbindFrom(m), "material unbind failure");
        Check(!Materials(b).Contains(m), "material removed before failed API");
        Boundary.Reset();
        b = New();
        b.Dispose();
        foreach (
            Action call in new Action[]
            {
                () => b.BindTo((CommandBuffer)null),
                () => b.BindTo((Material)null),
                () => b.BindTo((ComputeShader)null),
                () => b.BindTo(null, (ComputeShader)null),
                () => b.BindTo((MaterialPropertyBlock)null),
            }
        )
            Check(
                Throws<ObjectDisposedException>(call, "disposed binding before arguments").ObjectName == "ConstantBuffer test",
                "disposed object name"
            );
        Boundary.Reset();
        Check(b.UnbindFrom(block) && !b.UnbindFrom(command), "unbinding after disposal has no lifetime check");
    }

    private static void ClearingAndDisposal()
    {
        var b = New();
        var m = new Material() { Label = "m" };
        var dead = new Material() { Label = "dead" };
        var c = new ComputeShader() { Label = "c" };
        var command = new CommandBuffer();
        b.BindTo(m);
        b.BindTo(dead);
        dead.Destroyed = true;
        b.BindTo(c);
        b.BindTo(command);
        Gpu(b).Stride = 99;
        Boundary.Reset();
        b.Clear();
        Sequence("material:m:71:null:0:4", "buffer.stride", "global:71:null:0:99");
        Check(
            b.Data == 0 && Materials(b).Count == 0 && Computes(b).Count == 0 && !Field<bool>(b, "_usedGlobal"),
            "clear data then tracking then global flag"
        );
        Check(!Has("buffer.data") && !Has("compute:c:71:null:0:4"), "clear no upload or individual compute unbind");
        b = New();
        b.BindTo(m);
        b.BindTo(c);
        b.BindTo(command);
        Boundary.Reset();
        Boundary.Callback = call =>
        {
            if (call.StartsWith("material:"))
                throw new Failure(call);
        };
        Throws<Failure>(() => b.Clear(), "material clear boundary failure");
        Check(
            b.Data == 0 && Materials(b).Count == 1 && Computes(b).Count == 1 && Field<bool>(b, "_usedGlobal"),
            "failed material clear skips set/global cleanup"
        );
        Boundary.Reset();
        b.Clear();
        Check(Materials(b).Count == 0 && Computes(b).Count == 0 && !Field<bool>(b, "_usedGlobal"), "clear retry succeeds");
        foreach (string stage in new[] { "buffer.stride", "global:71:null:0:4" })
        {
            b = New();
            b.BindTo(m);
            b.BindTo(c);
            b.BindTo(command);
            Boundary.Reset();
            Boundary.Callback = call =>
            {
                if (call == stage)
                    throw new Failure(call);
            };
            Throws<Failure>(() => b.Clear(), "global clear stage " + stage);
            Check(
                b.Data == 0 && Materials(b).Count == 0 && Computes(b).Count == 0 && Field<bool>(b, "_usedGlobal"),
                "global failure after tracking cleanup " + stage
            );
        }
        Boundary.Reset();
        b = New();
        b.BindTo(m);
        b.BindTo(command);
        var gpu = Gpu(b);
        Boundary.Reset();
        b.Dispose();
        Sequence("material:m:71:null:0:4", "buffer.stride", "global:71:null:0:4", "buffer.dispose");
        Check(!b.IsValid && gpu.Disposed, "dispose null commit after engine success");
        Boundary.Reset();
        b.Dispose();
        Sequence();
        b = New();
        b.BindTo(m);
        gpu = Gpu(b);
        Boundary.Reset();
        Boundary.Callback = call =>
        {
            if (call == "buffer.dispose")
                throw new Failure(call);
        };
        Throws<Failure>(() => b.Dispose(), "dispose engine failure");
        Check(b.IsValid && b.Data == 0 && Materials(b).Count == 0, "dispose failure retains buffer for retry after clear");
        Boundary.Reset();
        b.Dispose();
        Sequence("buffer.dispose");
        Check(!b.IsValid, "dispose retry null commit");
        b = New();
        b.BindTo(m);
        Boundary.Reset();
        Boundary.Callback = call =>
        {
            if (call.StartsWith("material:"))
                throw new Failure(call);
        };
        Throws<Failure>(() => b.Dispose(), "dispose clear failure");
        Check(b.IsValid && !Has("buffer.dispose"), "clear failure skips engine disposal");
        Boundary.Reset();
        b = New();
        Throws<NullReferenceException>(() => b.BindTo((Material)null), "tracked null for Clear");
        Boundary.Reset();
        b.Clear();
        Sequence();
        Check(Materials(b).Count == 0, "clear skips raw null materials");
        Boundary.Reset();
    }

    private static void Main()
    {
        Generic(3, 9);
        Generic(2.5f, -8f);
        Generic(4L, 88L);
        Generic(new Small() { Value = 3 }, new Small() { Value = 7 });
        Generic(new Large() { Value = 4 }, new Large() { Value = 8 });
        Generic(new CameraSized() { Value = 5 }, new CameraSized() { Value = 9 });
        Generic(new References() { Value = "a" }, new References() { Value = "b" });
        ConstructorsAndData();
        Bindings();
        ClearingAndDisposal();
        Console.WriteLine("RENDERSTACK_CONSTANT_BUFFER_OK checks=" + checks);
    }
}

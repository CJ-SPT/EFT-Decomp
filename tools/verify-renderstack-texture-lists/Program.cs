using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RenderStackStructure.Core.Collections;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;

internal static class Program
{
    private static int checks;

    private static void Check(bool value, string name)
    {
        checks++;
        if (!value)
            throw new Exception(name + " trace=" + string.Join(",", Trace.Events));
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
        throw new Exception("missing " + typeof(T).Name + ": " + name);
    }

    private static FieldInfo Field(object instance, string name) =>
        instance.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance);

    private static T Read<T>(object instance, string name) => (T)Field(instance, name).GetValue(instance);

    private static void Set(object instance, string name, object value) => Field(instance, name).SetValue(instance, value);

    private static object Call(object instance, string name, params object[] args)
    {
        try
        {
            return instance
                .GetType()
                .GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static)
                .Invoke(instance, args);
        }
        catch (TargetInvocationException e)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            throw;
        }
    }

    private static Texture2DDescriptor Descriptor(int width, int height, int format, int mips, bool srgb) =>
        (Texture2DDescriptor)
            Activator.CreateInstance(
                typeof(Texture2DDescriptor),
                BindingFlags.Instance | BindingFlags.NonPublic,
                null,
                new object[] { width, height, (GraphicsFormat)format, mips, srgb },
                null
            );

    private static Texture2D Tex(int limit = 0, int width = 16) => new() { ActiveMip = limit, Width = width };

    private static Texture2DList List(Texture2D texture, bool exact = false, TextureSamplerState? sampler = null) =>
        new(Texture2DDescriptor.From(texture), sampler, exact);

    private static void Reset()
    {
        Trace.Reset();
        SystemInfo.Supports = true;
        SystemInfo.CopySupport = CopyTextureSupport.DifferentTypes;
        SystemInfo.MaxSlices = 64;
        QualitySettings.GlobalMip = 0;
    }

    private static void Descriptors()
    {
        Reset();
        Check(Texture2DDescriptor.None.Equals(default(Texture2DDescriptor)) && !Texture2DDescriptor.None.IsValid, "none descriptor");
        foreach (
            var item in new[]
            {
                (1, 1, 0, 1, false, -991777271),
                (16, 8, 8, 4, false, -1483101532),
                (16, 8, 9, 4, true, -1482947100),
                (int.MaxValue, int.MinValue, -1, int.MaxValue, true, -1218119542),
            }
        )
            Check(
                Descriptor(item.Item1, item.Item2, item.Item3, item.Item4, item.Item5).GetHashCode() == item.Item6,
                "retained hash arithmetic and overflow"
            );
        var random = new Random(721);
        for (int i = 0; i < 128; i++)
        {
            int w = random.Next(-3, 20),
                h = random.Next(-3, 20),
                f = random.Next(-2, 12),
                m = random.Next(-3, 8);
            bool s = (i & 1) != 0;
            var d = Descriptor(w, h, f, m, s);
            var copy = Descriptor(w, h, f, m, s);
            Check(d.IsValid == (w > 0 && h > 0 && m > 0), "validity ignores format");
            Check(d.Equals(copy) && d.Equals((object)copy) && d.GetHashCode() == copy.GetHashCode(), "descriptor value and boxed equality");
            Check(!d.Equals(null) && !d.Equals((object)w), "boxed wrong type");
            Check(
                !d.Equals(Descriptor(w + 1, h, f, m, s))
                    && !d.Equals(Descriptor(w, h + 1, f, m, s))
                    && !d.Equals(Descriptor(w, h, f + 1, m, s))
                    && !d.Equals(Descriptor(w, h, f, m + 1, s))
                    && !d.Equals(Descriptor(w, h, f, m, !s)),
                "each descriptor field participates"
            );
        }
        var texture = Tex();
        Trace.Events.Clear();
        var from = Texture2DDescriptor.From(texture);
        Check(from.Equals(Descriptor(16, 8, 8, 4, false)), "descriptor extraction");
        Check(Trace.Events.SequenceEqual(new[] { "width", "height", "format", "mips", "srgb" }), "descriptor getter order");
        Throws<NullReferenceException>(() => Texture2DDescriptor.From(null), "From null dependency failure");
        Trace.Events.Clear();
        Trace.Calling = (name, _) =>
        {
            if (name == "height")
                throw new ApplicationException();
        };
        Throws<ApplicationException>(() => Texture2DDescriptor.From(texture), "descriptor getter failure");
        Check(Trace.Events.SequenceEqual(new[] { "width", "height" }), "descriptor failure stops later getters");
        Trace.Calling = null;
    }

    private static void Sampling()
    {
        Reset();
        float nan = BitConverter.Int32BitsToSingle(unchecked((int)0xFFC01234));
        var state = new TextureSamplerState(
            (FilterMode)17,
            (TextureWrapMode)(-1),
            TextureWrapMode.Mirror,
            TextureWrapMode.MirrorOnce,
            -99,
            nan
        );
        var t = Tex();
        state.Apply(t);
        Check(Trace.Events.SequenceEqual(new[] { "filter", "wrapU", "wrapV", "wrapW", "aniso", "bias" }), "six sampler setters in order");
        Check(
            (int)t.Filter == 17
                && (int)t.U == -1
                && t.V == TextureWrapMode.Mirror
                && t.W == TextureWrapMode.MirrorOnce
                && t.Aniso == -99
                && BitConverter.SingleToInt32Bits(t.Bias) == BitConverter.SingleToInt32Bits(nan),
            "sampler retains unvalidated values and NaN bits"
        );
        Trace.Events.Clear();
        Trace.Calling = (name, _) =>
        {
            if (name == "wrapV")
                throw new ApplicationException();
        };
        var partial = Tex();
        Throws<ApplicationException>(() => state.Apply(partial), "sampler setter failure");
        Check(
            Trace.Events.SequenceEqual(new[] { "filter", "wrapU", "wrapV" }) && (int)partial.Filter == 17 && partial.Aniso == 0,
            "sampler partial failure order"
        );
        Trace.Calling = null;
        Throws<NullReferenceException>(() => state.Apply(null), "sampler null");
    }

    private static void ReferencesAndCapacity()
    {
        Reset();
        var textures = Enumerable.Range(0, 7).Select(_ => Tex()).ToArray();
        var list = List(textures[0]);
        Check(
            list.Count == 0 && list.Array is null && Read<int>(list, "_mipLimit") == -1 && Read<bool>(list, "_mipLimitDirty"),
            "list initial state"
        );
        Check(
            list.Add(textures[0]) == 0 && list.Add(textures[1]) == 1 && list.Add(textures[0]) == 0 && list.Count == 2,
            "distinct count and duplicate refs"
        );
        textures[0].Width = 999;
        Trace.Events.Clear();
        Check(list.Add(textures[0]) == 0 && Trace.Events.Count == 0, "existing reference bypasses descriptor query");
        textures[0].Width = 16;
        list.RemoveRef(textures[0]);
        list.RemoveRef(textures[0]);
        Check(list.Count == 2, "decrement keeps remaining reference");
        list.RemoveRef(textures[0]);
        Check(
            list.Count == 1 && Read<List<Texture2D>>(list, "_textures")[0] is null && !Read<HashSet<int>>(list, "_dirtySlices").Contains(0),
            "final removal leaves reusable hole"
        );
        Check(list.Add(textures[2]) == 0, "free slice reused");
        list.RemoveRef(textures[1]);
        list.RemoveRef(textures[2]);
        Check(list.Add(textures[3]) == 0 && list.Add(textures[4]) == 1, "LIFO free slices");
        Throws<KeyNotFoundException>(() => list.RemoveRef(textures[6]), "remove missing reference");
        Throws<KeyNotFoundException>(() => list.IndexOf(textures[6]), "list index missing throws");
        int dirty = Read<HashSet<int>>(list, "_dirtySlices").Count;
        list.Invalidate(textures[6]);
        Check(Read<HashSet<int>>(list, "_dirtySlices").Count == dirty, "invalidate missing no-op");
        Throws<ArgumentNullException>(() => list.Invalidate(null), "invalidate delegates null-key failure");
        Throws<ArgumentException>(() => list.Add(null), "add null validated");
        var dead = Tex();
        dead.NativeAlive = false;
        Throws<ArgumentException>(() => list.Add(dead), "add destroyed validated");
        var wrong = Tex(width: 32);
        var mismatch = Throws<ArgumentException>(() => list.Add(wrong), "descriptor mismatch");
        Check(mismatch.ParamName == "texture" && mismatch.Message.Contains("does not match"), "mismatch diagnostic");
        Check(list.UpdateIfNeeded(false, out bool changed) && changed && list.Array.Depth == 2, "first array build");
        Check(!list.UpdateIfNeeded(false, out changed) && !changed, "clean no-op");
        list.Add(textures[5]);
        list.UpdateIfNeeded(false, out changed);
        Check(changed && list.Array.Depth == 4, "rounded capacity grows power of two");
        var exact = List(textures[0], true);
        exact.Add(textures[0]);
        exact.Add(textures[1]);
        exact.Add(textures[2]);
        exact.UpdateIfNeeded(false, out changed);
        Check(exact.Array.Depth == 3, "exact capacity");
        var empty = List(textures[0]);
        Check(empty.UpdateIfNeeded(false, out changed) && changed && empty.Array.Depth == 1, "direct empty list builds minimum array");
        Check(
            empty.Array.Applied
                && !empty.Array.UpdateMipmaps
                && empty.Array.MadeUnreadable
                && (int)empty.Array.Flags == 61
                && (int)empty.Array.CreationFlags == 5,
            "array flags and Apply arguments"
        );
        var invalid = Throws<ArgumentException>(() => new Texture2DList(Texture2DDescriptor.None, null), "invalid descriptor constructor");
        Check(invalid.ParamName == "descriptor", "constructor parameter");
        Set(list, "_refs", new Dictionary<Texture2D, int> { [textures[3]] = int.MaxValue });
        Check(
            list.Add(textures[3]) == list.IndexOf(textures[3])
                && Read<Dictionary<Texture2D, int>>(list, "_refs")[textures[3]] == int.MinValue,
            "wrapping reference count increment"
        );
    }

    private static void MipsAndCopy()
    {
        Reset();
        var t = Tex();
        foreach (int mips in new[] { int.MinValue, -2, 0, 1, 4 })
        foreach (int limit in new[] { int.MinValue, -1, 0, 1, 7, int.MaxValue })
        {
            t.Mips = mips;
            t.ActiveMip = limit;
            int maximum = unchecked(mips - 1);
            if (maximum < 0)
                maximum = 0;
            int expected = limit < 0 ? 0 : Math.Min(limit, maximum);
            Trace.Events.Clear();
            Check(Texture2DList.GetTextureMipLimit(t) == expected, "mip clamp including integer wrap");
            Check(Trace.Events.SequenceEqual(new[] { "activeMip", "mips" }), "mip getter order");
        }
        t.Mips = 4;
        t.ActiveMip = 0;
        var all = Enumerable.Range(0, 5).Select(_ => Tex()).ToArray();
        var list = List(all[0]);
        foreach (var x in all.Take(4))
            list.Add(x);
        list.UpdateIfNeeded(false, out _);
        var previous = list.Array;
        Trace.Reset();
        list.Add(all[4]);
        list.UpdateIfNeeded(false, out bool changed);
        Check(changed && list.Array.Depth == 8 && Graphics.Copies.Count == 20, "rebuild copies every destination mip");
        Check(
            Graphics.Copies.Take(16).All(x => ReferenceEquals(x.Source.Owner, previous))
                && Graphics.Copies.Skip(16).All(x => ReferenceEquals(x.Source.Owner, all[4])),
            "clean slices reused from prior array"
        );
        Check(
            !previous.NativeAlive && Read<Texture2DArray>(list, "_pendingArray") is null,
            "successful array publication and old destruction"
        );
        Trace.Reset();
        list.Invalidate(all[2]);
        list.UpdateIfNeeded(false, out changed);
        Check(
            !changed
                && Graphics.Copies.Count == 4
                && Graphics.Copies.All(c => ReferenceEquals(c.Source.Owner, all[2]) && c.DestinationSlice == 2),
            "dirty-only slice copy"
        );
        foreach (var x in all)
            x.ActiveMip = 1;
        previous = list.Array;
        Trace.Reset();
        list.UpdateIfNeeded(true, out changed);
        Check(
            changed
                && list.Array.Width == 8
                && list.Array.Height == 4
                && list.Array.Mips == 3
                && Graphics.Copies.All(c => ReferenceEquals(c.Source.Owner, previous) && c.SourceMip == c.DestinationMip + 1),
            "coarser limit reuses prior mip offset"
        );
        all[0].NativeAlive = false;
        foreach (var x in all.Skip(1))
            x.ActiveMip = 0;
        Trace.Reset();
        Check(
            !list.UpdateIfNeeded(true, out changed) && !changed && Read<int>(list, "_mipLimit") == 1 && Graphics.Copies.Count == 0,
            "missing source holds previous mip floor"
        );
        all[0].NativeAlive = true;
        all[0].ActiveMip = 0;
        Trace.Reset();
        list.UpdateIfNeeded(true, out changed);
        Check(changed && Graphics.Copies.All(c => c.Source.Owner is Texture2D), "finer limit cannot reuse prior array");
        Check((bool)Call(list, "CanCopyFrom", list.Array, list.Array, -1, 0), "copy guard preserves no negative slice check");
        Check(
            !(bool)Call(list, "CanCopyFrom", null, null, 0, 0) && !(bool)Call(list, "CanCopyFrom", list.Array, null, 999, 0),
            "copy guard short circuit"
        );
        all[0].ActiveMip = 3;
        Trace.Reset();
        var error = Throws<InvalidOperationException>(
            () => Call(list, "CopyTextureToArray", all[0], list.Array, 0, 1),
            "source mip exceeds array"
        );
        Check(
            error.Message == "[rs] Texture 'texture' active mipmap limit (3) exceeds array mipmap limit (1)."
                && Trace.Events.SequenceEqual(new[] { "activeMip", "mips", "name" }),
            "mip diagnostic before GPU"
        );
        var destination = new Texture2DArray(2, 2, 1, GraphicsFormat.None, 0, 3, default);
        int mipReads = 0;
        destination.MipsRead = () => ++mipReads < 3 ? 3 : 1;
        Trace.Reset();
        Call(list, "Copy", all[1].graphicsTexture, 7, 2, destination, 9);
        Check(
            Graphics.Copies.Count == 2
                && Graphics.Copies[1].SourceMip == 3
                && Graphics.Copies[1].SourceSlice == 7
                && Graphics.Copies[1].DestinationSlice == 9,
            "copy rereads destination mip count each iteration"
        );
    }

    private static void FailuresAndDisposal()
    {
        Reset();
        var t = Tex();
        var list = List(t);
        list.Add(t);
        list.UpdateIfNeeded(false, out _);
        var old = list.Array;
        list.Add(Tex());
        bool changed = false;
        Trace.Calling = (name, _) =>
        {
            if (name == "copy")
                throw new ApplicationException();
        };
        Throws<ApplicationException>(() => list.UpdateIfNeeded(false, out changed), "copy failure");
        var pending = Read<Texture2DArray>(list, "_pendingArray");
        Check(
            changed
                && ReferenceEquals(list.Array, old)
                && pending is not null
                && old.NativeAlive
                && Read<bool>(list, "_rebuildRequested")
                && Read<bool>(list, "_mipLimitDirty"),
            "failed rebuild retains published and pending state"
        );
        Trace.Calling = null;
        Trace.Events.Clear();
        list.UpdateIfNeeded(false, out changed);
        Check(!pending.NativeAlive && !old.NativeAlive && !ReferenceEquals(list.Array, old), "retry destroys prior pending before success");
        list.Add(Tex());
        var committed = list.Array;
        Trace.Calling = (name, value) =>
        {
            if (name == "destroy" && ReferenceEquals(value, committed))
                throw new ApplicationException();
        };
        Throws<ApplicationException>(() => list.UpdateIfNeeded(false, out changed), "old destroy failure before commit");
        Check(
            ReferenceEquals(list.Array, committed) && Read<Texture2DArray>(list, "_pendingArray") is not null,
            "old destroy failure retains both handles"
        );
        Trace.Calling = null;
        list.UpdateIfNeeded(false, out _);
        var failureList = List(t);
        failureList.Add(t);
        failureList.UpdateIfNeeded(false, out _);
        Trace.Calling = (name, _) =>
        {
            if (name == "destroy")
                throw new ApplicationException();
        };
        Throws<ApplicationException>(() => failureList.Dispose(), "dispose destroy failure");
        Check(
            Read<bool>(failureList, "_disposed") && failureList.Count == 1 && failureList.Array is not null,
            "disposed flag before destruction and clears"
        );
        Trace.Calling = null;
        Trace.Events.Clear();
        failureList.Dispose();
        Check(Trace.Events.Count == 0, "failed disposal is not retried");
        var array = list.Array;
        list.Dispose();
        Check(
            !array.NativeAlive && list.Array is null && list.Count == 0 && Read<List<Texture2D>>(list, "_textures").Count == 0,
            "normal disposal"
        );
        Check(list.Add(t) == 0 && list.Count == 1, "list Add deliberately has no disposed guard");
        var device = List(t);
        device.Add(t);
        SystemInfo.Supports = false;
        Trace.Reset();
        Throws<NotSupportedException>(() => device.UpdateIfNeeded(false, out _), "array unsupported");
        Check(!Trace.Events.Contains("copySupport"), "supports short circuit");
        SystemInfo.Supports = true;
        SystemInfo.CopySupport = CopyTextureSupport.Basic;
        Trace.Reset();
        Throws<NotSupportedException>(() => device.UpdateIfNeeded(false, out _), "different-types copy unsupported");
        Check(!Trace.Events.Contains("maxSlices"), "copy support short circuit");
        SystemInfo.CopySupport = CopyTextureSupport.DifferentTypes;
        SystemInfo.MaxSlices = 0;
        Trace.Reset();
        Throws<NotSupportedException>(() => device.UpdateIfNeeded(false, out _), "array layer capacity limit");
        Check(!Trace.Events.Contains("arrayCtor"), "device capacity checked before allocation");
        SystemInfo.MaxSlices = 64;
    }

    private static void Storage()
    {
        Reset();
        var storage = new Texture2DListStorage(null);
        var arraysView = storage.Arrays;
        Check(
            storage.Count == 0
                && storage.Version == 0
                && storage.IsReady
                && storage.Bindings is null
                && !storage.UpdateIfNeeded(out bool changed)
                && !changed,
            "empty storage readiness and no allocation"
        );
        var a = Tex();
        var b = Tex(1);
        var c = Tex();
        var d = Tex(width: 32);
        Check(
            storage.Add(a) == 0
                && storage.Add(b) == 1
                && storage.Add(c) == 2
                && storage.Add(a) == 0
                && storage.Count == 3
                && !storage.IsReady,
            "stable unique source IDs"
        );
        Check(
            storage.UpdateIfNeeded(out changed) && changed && storage.Version == 1 && storage.Arrays.Count == 2 && storage.IsReady,
            "descriptor plus mip grouping"
        );
        var data = (Vector4[])storage.Bindings.Data;
        Check(
            data.Length == 3
                && data[0].x == 0
                && data[0].y == 0
                && data[1].x == 1
                && data[1].y == 0
                && data[2].x == 0
                && data[2].y == 1
                && data.All(x => x.z == 0 && x.w == 0),
            "GPU binding IDs and slice layout"
        );
        Check(
            storage.Bindings.Count == 3
                && storage.Bindings.Stride == 16
                && (int)storage.Bindings.Type == 16
                && ReferenceEquals(arraysView, storage.Arrays),
            "binding buffer and shared array view"
        );
        Check(!storage.UpdateIfNeeded(out changed) && !changed && storage.Version == 1, "storage clean no-op");
        var oldBuffer = storage.Bindings;
        storage.Add(d);
        storage.UpdateIfNeeded(out changed);
        Check(
            changed
                && storage.Arrays.Count == 3
                && oldBuffer.Disposed
                && storage.Version == 2
                && ((Vector4[])storage.Bindings.Data)[3].x == 2,
            "incremental new group and binding replacement"
        );
        var manual = storage.Get(Texture2DDescriptor.From(a));
        Check(ReferenceEquals(manual, storage.Get(Texture2DDescriptor.From(a))), "manual descriptor cache");
        manual.Add(a);
        storage.UpdateIfNeeded(out changed);
        Check(
            changed && storage.Version == 3 && storage.Arrays.Count == 3,
            "manual array change affects version but not automatic array view"
        );
        manual.Invalidate(a);
        Check(storage.UpdateIfNeeded(out changed) && !changed && storage.Version == 3, "manual dirty copy changes content without version");
        var previous = storage.Arrays.ToArray();
        var priorBindings = storage.Bindings;
        QualitySettings.GlobalMip = 1;
        storage.UpdateIfNeeded(out changed);
        Check(
            changed && previous.All(x => !x.NativeAlive) && priorBindings.Disposed && storage.Version == 4,
            "global mip setting destroys and recreates automatic groups"
        );
        Set(storage, "Version__BackingField", int.MaxValue);
        storage.Add(Tex());
        storage.UpdateIfNeeded(out _);
        Check(storage.Version == int.MinValue, "version wrapping");
        Check(storage.IndexOf(Tex()) == -1 && storage.IndexOf(a) == 0, "storage IndexOf sentinel");
        Throws<ArgumentNullException>(() => storage.IndexOf(null), "storage null dictionary key");
        var invalid = Descriptor(0, 1, 8, 1, false);
        int before = Read<Dictionary<Texture2DDescriptor, Texture2DList>>(storage, "_lists").Count;
        Throws<ArgumentException>(() => storage.Get(invalid), "manual invalid descriptor");
        Check(
            Read<Dictionary<Texture2DDescriptor, Texture2DList>>(storage, "_lists").Count == before,
            "failed manual constructor not cached"
        );
        storage.Dispose();
        Check(!storage.IsReady && storage.Count == 0 && storage.Arrays.Count == 0 && storage.Bindings is null, "storage full disposal");
        Throws<ObjectDisposedException>(() => storage.Add(null), "disposed precedes add validation");
        Throws<ObjectDisposedException>(() => storage.Get(invalid), "disposed precedes descriptor validation");
        changed = true;
        Throws<ObjectDisposedException>(() => storage.UpdateIfNeeded(out changed), "disposed update");
        Check(changed && storage.IndexOf(a) == -1, "throw before out assignment and IndexOf remains available");
    }

    private static void StorageFailures()
    {
        Reset();
        var a = Tex();
        var storage = new Texture2DListStorage(null);
        storage.Add(a);
        storage.UpdateIfNeeded(out _);
        storage.Add(Tex());
        var oldBuffer = storage.Bindings;
        Trace.Calling = (name, _) =>
        {
            if (name == "bufferCtor")
                throw new ApplicationException();
        };
        bool changed = false;
        Throws<ApplicationException>(() => storage.UpdateIfNeeded(out changed), "buffer constructor failure");
        Check(
            oldBuffer.Disposed && storage.Bindings is null && !storage.IsReady && storage.Version == 1 && !changed,
            "buffer failure occurs before storage publication"
        );
        Trace.Calling = (name, _) =>
        {
            if (name == "setData")
                throw new ApplicationException();
        };
        Throws<ApplicationException>(() => storage.UpdateIfNeeded(out changed), "buffer upload failure");
        var failedBuffer = storage.Bindings;
        Check(
            failedBuffer is not null && !storage.IsReady && storage.Version == 1 && Read<List<Vector4>>(storage, "_bindingData").Count == 2,
            "upload failure retains buffer and grouping prefix"
        );
        Trace.Calling = null;
        storage.UpdateIfNeeded(out changed);
        Check(
            changed && failedBuffer.Disposed && storage.Version == 2 && storage.IsReady,
            "retry reuses completed grouping without duplicate refs"
        );
        Trace.Calling = (name, _) =>
        {
            if (name == "globalMip")
                throw new ApplicationException();
        };
        changed = true;
        Throws<ApplicationException>(() => storage.UpdateIfNeeded(out changed), "quality read failure");
        Check(changed, "quality failure before out initialization");
        Trace.Calling = null;
        var invalidStorage = new Texture2DListStorage(null);
        invalidStorage.Add(Tex(width: 0));
        Set(invalidStorage, "_globalMipLimit", QualitySettings.GlobalMip);
        Throws<ArgumentException>(() => invalidStorage.UpdateIfNeeded(out _), "automatic invalid descriptor");
        Check(
            Read<Dictionary<(Texture2DDescriptor, int), int>>(invalidStorage, "_groups").Count == 1
                && Read<List<Texture2DList>>(invalidStorage, "_automaticLists").Count == 0,
            "group key committed before list construction failure"
        );
        Throws<ArgumentOutOfRangeException>(() => invalidStorage.UpdateIfNeeded(out _), "retry preserves earlier partial group mutation");
        var unloaded = new Texture2DListStorage(null);
        var live = Tex();
        var dead = Tex();
        unloaded.Add(live);
        unloaded.Add(dead);
        dead.NativeAlive = false;
        Throws<InvalidOperationException>(() => unloaded.UpdateIfNeeded(out _), "unloaded source during grouping");
        Check(Read<List<Vector4>>(unloaded, "_bindingData").Count == 1 && unloaded.Count == 2, "grouping failure retains completed prefix");
        var disposedBuffer = storage.Bindings;
        Trace.Calling = (name, _) =>
        {
            if (name == "bufferDispose")
                throw new ApplicationException();
        };
        QualitySettings.GlobalMip++;
        changed = true;
        Throws<ApplicationException>(() => storage.UpdateIfNeeded(out changed), "automatic disposal failure");
        Check(
            storage.Arrays.Count == 0
                && Read<List<Vector4>>(storage, "_bindingData").Count == 0
                && ReferenceEquals(storage.Bindings, disposedBuffer)
                && changed
                && Read<int>(storage, "_globalMipLimit") == 0,
            "automatic clear before buffer failure and out/cache publication"
        );
        Trace.Calling = null;
        var failingDispose = new Texture2DListStorage(null);
        failingDispose.Add(Tex());
        failingDispose.UpdateIfNeeded(out _);
        Trace.Calling = (name, _) =>
        {
            if (name == "destroy")
                throw new ApplicationException();
        };
        Throws<ApplicationException>(() => failingDispose.Dispose(), "storage disposal failure");
        Check(!failingDispose.IsReady && failingDispose.Count == 1, "storage disposed flag precedes dependency failure");
        Trace.Calling = null;
        Trace.Events.Clear();
        failingDispose.Dispose();
        Check(Trace.Events.Count == 0, "storage failed dispose not retried");
    }

    private static void ReferenceModelAndSamplerForwarding()
    {
        Reset();
        var sources = Enumerable.Range(0, 13).Select(_ => Tex()).ToArray();
        var list = List(sources[0]);
        var references = new int[sources.Length];
        var slices = Enumerable.Repeat(-1, sources.Length).ToArray();
        var free = new Stack<int>();
        int slotCount = 0;
        var random = new Random(3271);
        for (int operation = 0; operation < 300; operation++)
        {
            int source = random.Next(sources.Length);
            if (references[source] != 0 && random.Next(3) == 0)
            {
                list.RemoveRef(sources[source]);
                if (--references[source] == 0)
                {
                    free.Push(slices[source]);
                    slices[source] = -1;
                }
            }
            else
            {
                if (references[source]++ == 0)
                {
                    slices[source] = free.Count == 0 ? slotCount++ : free.Pop();
                }
                Check(list.Add(sources[source]) == slices[source], "reference model stable and recycled slice");
            }
            Check(list.Count == references.Count(x => x > 0), "reference model unique count");
            for (int i = 0; i < sources.Length; i++)
            {
                if (references[i] > 0)
                {
                    Check(list.IndexOf(sources[i]) == slices[i], "reference model existing slices");
                }
            }
            if (operation % 17 == 0)
            {
                list.UpdateIfNeeded(false, out _);
                Check(
                    list.Array.Depth >= slotCount && list.Array.Depth > 0 && (list.Array.Depth & (list.Array.Depth - 1)) == 0,
                    "reference model capacity covers holes and remains power of two"
                );
            }
        }
        Reset();
        float negativeZero = BitConverter.Int32BitsToSingle(int.MinValue);
        var sampler = new TextureSamplerState(
            FilterMode.Trilinear,
            TextureWrapMode.Clamp,
            TextureWrapMode.Mirror,
            TextureWrapMode.Repeat,
            7,
            negativeZero
        );
        var sampled = List(sources[0], sampler: sampler);
        sampled.Add(sources[0]);
        Trace.Events.Clear();
        sampled.UpdateIfNeeded(false, out _);
        Check(
            sampled.Array.Filter == FilterMode.Trilinear
                && sampled.Array.U == TextureWrapMode.Clamp
                && sampled.Array.V == TextureWrapMode.Mirror
                && sampled.Array.W == TextureWrapMode.Repeat
                && sampled.Array.Aniso == 7
                && BitConverter.SingleToInt32Bits(sampled.Array.Bias) == int.MinValue,
            "nullable sampler forwarded through list construction to actual Apply"
        );
        int hide = Trace.Events.IndexOf("hideFlags"),
            filter = Trace.Events.IndexOf("filter"),
            bias = Trace.Events.IndexOf("bias"),
            apply = Trace.Events.IndexOf("arrayApply"),
            copy = Trace.Events.IndexOf("copy");
        Check(hide < filter && filter < bias && bias < apply && apply < copy, "sampler runs after hide flags before Apply and copies");
    }

    private static void Main()
    {
        Descriptors();
        Sampling();
        ReferencesAndCapacity();
        MipsAndCopy();
        FailuresAndDisposal();
        Storage();
        StorageFailures();
        ReferenceModelAndSamplerForwarding();
        Console.WriteLine($"RENDERSTACK_TEXTURE_LISTS_MANAGED_OK checks={checks}");
    }
}

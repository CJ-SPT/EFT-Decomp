using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using RenderStackStructure;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;
using UnityEngine.Rendering;
using CameraType = RenderStackStructure.Data.CameraType;

internal static class Program
{
    private static int checks;

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new InvalidOperationException(label + " | " + string.Join(", ", Boundary.Calls));
    }

    private static void Throws<T>(Action action, string label)
        where T : Exception
    {
        checks++;
        try
        {
            action();
        }
        catch (T)
        {
            return;
        }
        throw new InvalidOperationException(label);
    }

    private static FieldInfo Field(Type type, string name) =>
        type.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);

    private static T Get<T>(object owner, string name) => (T)Field(owner.GetType(), name).GetValue(owner);

    private static void Set(object owner, string name, object value) => Field(owner.GetType(), name).SetValue(owner, value);

    private static T Uninitialized<T>() => (T)RuntimeHelpers.GetUninitializedObject(typeof(T));

    private static CameraOutputSettings Settings()
    {
        return new CameraOutputSettings(.5f, 250f, 67f, true, CameraClearFlags.Depth, -7);
    }

    private static CameraInfo Info(Camera camera)
    {
        return new CameraInfo(camera, new CameraType(), null);
    }

    private sealed class Presenter : IPresenter
    {
        public readonly Queue<Vector2Int> Sizes = new();
        public Vector2Int Size = new(640, 480);
        public Vector2Int ScreenSize
        {
            get
            {
                Boundary.Hit("presenter.size");
                return Sizes.Count > 0 ? Sizes.Dequeue() : Size;
            }
        }

        public void Dispose() => Boundary.Hit("presenter.dispose");

        public void SetUpscaler(IUpscaler value) => Boundary.Hit("presenter.upscaler");

        public void Render() => Boundary.Hit("presenter.render");

        public void PostRender() => Boundary.Hit("presenter.post");
    }

    private sealed class Upscaler : IUpscaler
    {
        public bool Empty;
        public InjectionPoint Point;
        public DynamicRenderTarget High,
            Low;
        public Func<bool> EmptyCallback;
        public Action PointCallback;
        public DynamicRenderTarget HighResTarget
        {
            get
            {
                Boundary.Hit("up.high");
                return High;
            }
        }
        public DynamicRenderTarget LowResTarget
        {
            get
            {
                Boundary.Hit("up.low");
                return Low;
            }
        }
        public DepthTextureMode DepthTextureMode => DepthTextureMode.None;
        public InjectionPoint InjectionPoint
        {
            get
            {
                Boundary.Hit("up.point");
                PointCallback?.Invoke();
                return Point;
            }
        }

        public bool IsEmpty()
        {
            Boundary.Hit("up.empty");
            return EmptyCallback?.Invoke() ?? Empty;
        }

        public void PrepareRender(FeatureContext context) => Boundary.Hit("up.prepare");

        public void Render(FeatureContext context) => Boundary.Hit("up.render");

        public void Dispose() => Boundary.Hit("up.dispose");

        public void NotifySizeChanged(Vector2Int size) => Boundary.Hit("up.size");
    }

    private sealed class Setup
    {
        public readonly Camera Camera = new() { Hdr = true };
        public readonly Presenter Presenter = new();
        public readonly InjectionPoint A = new(),
            B = new(),
            C = new();
        public readonly FeatureContext Context;
        public readonly Upscaler Upscaler;

        public Setup()
        {
            Camera.name = "camera";
            var profile = RenderOrderProfile.Create<RenderOrderProfile>(
                new[] { new InjectionEventData(CameraEvent.BeforeGBuffer, new[] { A, B, C }) }
            );
            Context = new FeatureContext(Info(Camera), profile, Settings(), Presenter);
            Upscaler = new Upscaler
            {
                Point = B,
                High = new DynamicRenderTarget("high", RenderTextureFormat.ARGBHalf, new Vector2Int(100, 80)),
                Low = new DynamicRenderTarget("low", RenderTextureFormat.ARGB32, new Vector2Int(50, 40)),
            };
            Context.SetUpscaler(Upscaler);
            Boundary.Reset();
        }
    }

    private static void KeywordScope()
    {
        var camera = new Camera();
        Boundary.Reset();
        var scope = new CameraScope(camera);
        var before = Get<CommandBuffer>(scope, "_beforeGBuffer");
        var forward = Get<CommandBuffer>(scope, "_beforeForwardOpaque");
        Check(camera.Buffers.Select(p => (int)p.Event).SequenceEqual(new[] { 4, 10 }), "scope attachment order/events");
        Check(
            before.RecordedName == "[rs] Camera Shader State (Deferred)" && forward.RecordedName == "[rs] Camera Shader State (Forward)",
            "scope names"
        );
        Check(
            Boundary.Calls.IndexOf("camera.add:10:" + forward.RecordedName)
                < Boundary.Calls.IndexOf("command.clear:" + before.RecordedName),
            "attach both before filling"
        );
        foreach (bool taa in new[] { false, true })
        foreach (bool dlss in new[] { false, true })
        {
            bool changed = Get<bool>(scope, "_taaEnabled") != taa || Get<bool>(scope, "_dlssEnabled") != dlss;
            Boundary.Reset();
            scope.SetTemporalKeywords(taa, dlss);
            Check(Boundary.Calls.Count == (changed ? 6 : 0), "keyword change gate");
            Check(
                before.Keywords.SequenceEqual(new[] { ("TAA", taa), ("DLSS", dlss) }) && forward.Keywords.SequenceEqual(before.Keywords),
                "keyword pair order/state"
            );
            Boundary.Reset();
            scope.SetTemporalKeywords(taa, dlss);
            Check(Boundary.Calls.Count == 0, "repeated keyword state skips work");
        }
        for (int failure = 0; failure < 6; failure++)
        {
            scope.SetTemporalKeywords(false, false);
            Boundary.Reset();
            int seen = 0;
            Boundary.Callback = _ =>
            {
                Check(Get<bool>(scope, "_taaEnabled") && Get<bool>(scope, "_dlssEnabled"), "both flags committed before buffer work");
                if (seen++ == failure)
                    throw new ApplicationException();
            };
            Throws<ApplicationException>(() => scope.SetTemporalKeywords(true, true), "keyword rebuild boundary failure");
            Boundary.Reset();
            scope.SetTemporalKeywords(true, true);
            Check(Boundary.Calls.Count == 0, "failed rebuild keeps committed flags and skips same-state retry");
            Check(!before.Disposed && !forward.Disposed, "failed rebuild adds no disposal");
        }
        foreach (int failure in new[] { 0, 1, 2, 3 })
        {
            var c = new Camera();
            var s = new CameraScope(c);
            var x = Get<CommandBuffer>(s, "_beforeGBuffer");
            var y = Get<CommandBuffer>(s, "_beforeForwardOpaque");
            Boundary.Reset();
            int seen = 0;
            Boundary.Callback = _ =>
            {
                if (seen++ == failure)
                    throw new ApplicationException();
            };
            Throws<ApplicationException>(s.Dispose, "scope disposal failure");
            Check(x.Disposed == (failure == 3) && !y.Disposed, "scope disposal preserves earlier effects");
            Boundary.Reset();
        }
        var destroyed = new Camera();
        var destroyedScope = new CameraScope(destroyed);
        destroyed.Destroyed = true;
        Boundary.Reset();
        destroyedScope.Dispose();
        Check(
            !Boundary.Calls.Any(c => c.StartsWith("camera.remove")) && Boundary.Calls.Count == 2,
            "destroyed camera skips removals but disposes both"
        );
        int prior = CommandBuffer.Created.Count;
        Boundary.Reset();
        Throws<NullReferenceException>(() => new CameraScope(null), "null camera constructor");
        Check(
            CommandBuffer.Created.Count == prior + 2 && !CommandBuffer.Created[^1].Disposed,
            "null camera allocates both buffers without rollback"
        );
        for (int failure = 0; failure < 8; failure++)
        {
            Boundary.Reset();
            prior = CommandBuffer.Created.Count;
            int seen = 0;
            Boundary.Callback = _ =>
            {
                if (seen++ == failure)
                    throw new ApplicationException();
            };
            Throws<ApplicationException>(() => new CameraScope(new Camera()), "scope construction failure order");
            Check(CommandBuffer.Created.Skip(prior).All(c => !c.Disposed), "scope construction adds no failure cleanup");
        }
        Boundary.Reset();
        scope.Dispose();
        Check(before.Disposed && forward.Disposed && camera.Buffers.Count == 0, "scope normal dispose");
    }

    private static void ConstructionAndSettings()
    {
        foreach (bool hdr in new[] { false, true })
        {
            var camera = new Camera { Hdr = hdr };
            camera.name = "named";
            var info = Info(camera);
            var profile = RenderOrderProfile.Create<RenderOrderProfile>(Array.Empty<InjectionEventData>());
            Boundary.Reset();
            var context = new FeatureContext(info, profile, Settings(), null);
            Check(
                context.Camera == camera && context.CameraType == info.CameraType && context.CameraName == "named",
                "constructor data publication"
            );
            Check(context.TargetFormat == (hdr ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32), "HDR target format choice");
            Check(
                Boundary.Calls[0] == "sizeof:CameraConstant"
                    && Boundary.Calls.IndexOf("buffer.data:1") < Boundary.Calls.IndexOf("name.get"),
                "camera data allocation before info/name reads"
            );
            Check(
                Boundary.Calls.IndexOf("name.get") < Boundary.Calls.IndexOf("property.id:_TargetPool0")
                    && Boundary.Calls.IndexOf("property.id:_TargetPool0") < Boundary.Calls.IndexOf("camera.hdr"),
                "name pool HDR order"
            );
            Check(
                camera.Near == .5f
                    && camera.Far == 250f
                    && camera.FieldOfView == 67
                    && camera.Orthographic
                    && camera.Depth == -7
                    && camera.ClearFlags == CameraClearFlags.Depth,
                "settings values"
            );
            Check(
                Boundary
                    .Calls.TakeLast(6)
                    .Select(c => c.Split(':')[0])
                    .SequenceEqual(
                        new[]
                        {
                            "camera.near.set",
                            "camera.far.set",
                            "camera.clear.set",
                            "camera.fov.set",
                            "camera.ortho.set",
                            "camera.depth.set",
                        }
                    ),
                "settings setter order"
            );
            Throws<NullReferenceException>(() => _ = context.ScreenSize, "null presenter accepted until use");
            context.Dispose();
        }
        int prior = Boundary.Created.Count;
        Boundary.Reset();
        Throws<NullReferenceException>(() => new FeatureContext(null, null, null, null), "constructor null info after allocation");
        Check(
            Boundary.Created.Count == prior + 1 && !Boundary.Created[^1].Disposed,
            "constructor info failure leaks prior allocation as original"
        );
        for (int failure = 0; failure < 6; failure++)
        {
            var s = new Setup();
            var c = s.Camera;
            c.Near = c.Far = c.FieldOfView = c.Depth = 0;
            c.Orthographic = false;
            c.ClearFlags = 0;
            int seen = 0;
            Boundary.Callback = _ =>
            {
                if (seen++ == failure)
                    throw new ApplicationException();
            };
            Throws<ApplicationException>(() => s.Context.ApplySettings(Settings()), "settings failure");
            Boundary.Reset();
            Check(c.Near == (failure > 0 ? .5f : 0) && c.Far == (failure > 1 ? 250 : 0), "settings failure partial near/far");
            Check(
                c.ClearFlags == (failure > 2 ? CameraClearFlags.Depth : 0) && c.FieldOfView == (failure > 3 ? 67 : 0),
                "settings failure partial clear/FOV"
            );
            Check(c.Orthographic == (failure > 4) && c.Depth == 0, "settings failure partial ortho/depth");
        }
    }

    private static void Descriptor(RenderTextureDescriptor d, int width, int height, RenderTextureFormat format, int depth)
    {
        Check(
            d.width == width && d.height == height && d.colorFormat == format && d.depthBufferBits == depth,
            "descriptor dimensions/format/depth"
        );
        Check(
            d.dimension == TextureDimension.Tex2D
                && d.volumeDepth == 1
                && d.msaaSamples == 1
                && d.shadowSamplingMode == ShadowSamplingMode.None,
            "descriptor sample/dimension/shadow"
        );
        Check(
            d.vrUsage == VRTextureUsage.None
                && d.memoryless == RenderTextureMemoryless.None
                && !d.useMipMap
                && !d.autoGenerateMips
                && !d.enableRandomWrite,
            "descriptor flags"
        );
    }

    private static void Targets()
    {
        var s = new Setup();
        var context = s.Context;
        var up = s.Upscaler;
        foreach (bool empty in new[] { false, true })
        foreach (InjectionPoint point in new[] { s.A, s.B, s.C, null })
        {
            up.Empty = empty;
            bool after = !empty && (point == s.C || point is null);
            Boundary.Reset();
            var current = context.GetCurrentActive(point);
            Check(
                after
                    ? ReferenceEquals(current.Texture, (RenderTexture)up.High)
                    : Equals(current.Value, BuiltinRenderTextureType.CurrentActive),
                "current target boundary"
            );
            Check(Boundary.Calls.Count(c => c == "up.point") == (empty ? 0 : 1), "empty short-circuits injection point");
            var target = context.GetCameraTarget(point);
            Check(
                after
                    ? ReferenceEquals(target.Texture, (RenderTexture)up.High)
                    : Equals(target.Value, BuiltinRenderTextureType.CameraTarget),
                "camera target boundary"
            );
            Check(
                context.GetInputSize() == (empty ? s.Presenter.Size : new Vector2Int(50, 40)),
                "input size independent of requested point"
            );
            Check(
                context.GetOutputSize(point) == (empty || after ? s.Presenter.Size : new Vector2Int(50, 40)),
                "output size before/equal/after"
            );
            var descriptor = context.GetActiveTargetDescriptor(point);
            if (after)
                Check(
                    descriptor.width == 100 && descriptor.height == 80 && descriptor.colorFormat == RenderTextureFormat.ARGBHalf,
                    "after upscaler uses high descriptor directly"
                );
            else
                Descriptor(descriptor, empty ? 640 : 50, empty ? 480 : 40, RenderTextureFormat.ARGBHalf, 24);
            context.GetTargetsInfo(point, out var src, out var dst, out var desc);
            Check(
                Equals(src.Value, current.Value) && Equals(dst.Value, target.Value) && desc.width == descriptor.width,
                "combined target outputs"
            );
        }
        up.Empty = true;
        s.Presenter.Sizes.Enqueue(new Vector2Int(11, 22));
        s.Presenter.Sizes.Enqueue(new Vector2Int(33, 44));
        Boundary.Reset();
        Descriptor(context.GetActiveTargetDescriptor(s.A), 11, 44, RenderTextureFormat.ARGBHalf, 24);
        Check(Boundary.Calls.Count(c => c == "presenter.size") == 2, "empty descriptor independently reads width and height");
        var method = typeof(FeatureContext).GetMethod(
            "GetTargetDescriptor",
            BindingFlags.NonPublic | BindingFlags.Instance,
            null,
            new[] { typeof(int), typeof(int), typeof(int) },
            null
        );
        Check((int)method.GetParameters()[2].DefaultValue == 24, "original optional descriptor depth");
        Descriptor((RenderTextureDescriptor)method.Invoke(context, new object[] { -3, 0, 13 }), -3, 0, RenderTextureFormat.ARGBHalf, 13);
        up.Empty = false;
        up.Point = null;
        Check(Equals(context.GetCameraTarget(null).Value, BuiltinRenderTextureType.CameraTarget), "null point max order equality");
        up.Point = s.B;
        up.High = null;
        Throws<NullReferenceException>(() => context.GetCurrentActive(s.C), "null high wrapper conversion preserves failure");
        up.Low = null;
        Throws<NullReferenceException>(() => context.GetInputSize(), "null low wrapper size failure");
        context.SetUpscaler(null);
        Throws<NullReferenceException>(() => context.GetInputSize(), "null upscaler accepted until use");
    }

    private static void ManagedCallbacksAndPartialOutputs()
    {
        var s = new Setup();
        var first = s.Upscaler;
        var second = new Upscaler
        {
            Point = s.A,
            High = first.High,
            Low = first.Low,
        };
        first.EmptyCallback = () =>
        {
            s.Context.SetUpscaler(second);
            return false;
        };
        var target = s.Context.GetCurrentActive(s.B);
        Check(ReferenceEquals(target.Texture, (RenderTexture)second.High), "managed IsEmpty callback swaps subsequent receiver");
        Check(!Boundary.Calls.Contains("presenter.upscaler"), "SetUpscaler assigns without forwarding");
        first.EmptyCallback = null;
        s.Context.SetUpscaler(first);
        first.Point = s.A;
        first.PointCallback = () => s.Context.SetUpscaler(second);
        Check(
            ReferenceEquals(s.Context.GetCameraTarget(s.B).Texture, (RenderTexture)second.High),
            "injection callback changes later target receiver"
        );
        first.PointCallback = null;
        s.Context.SetUpscaler(first);
        first.Point = s.B;
        int calls = 0;
        first.EmptyCallback = () =>
        {
            if (++calls == 3)
                throw new ApplicationException();
            return true;
        };
        RenderTargetIdentifier source = default,
            destination = default;
        RenderTextureDescriptor descriptor = new(1, 2, RenderTextureFormat.ARGB32, 3);
        Throws<ApplicationException>(
            () => s.Context.GetTargetsInfo(s.A, out source, out destination, out descriptor),
            "combined descriptor failure"
        );
        Check(
            Equals(source.Value, BuiltinRenderTextureType.CurrentActive)
                && Equals(destination.Value, BuiltinRenderTextureType.CameraTarget),
            "combined commits earlier out targets before failure"
        );
        Check(descriptor.width == 1 && descriptor.height == 2, "failed descriptor assignment preserves caller output");
        first.EmptyCallback = () => throw new ApplicationException();
        source = default;
        destination = default;
        Throws<ApplicationException>(
            () => s.Context.GetTargetsInfo(s.A, out source, out destination, out descriptor),
            "first combined call fails"
        );
        Check(source.Value is null && destination.Value is null, "first failure does not assign outputs");
    }

    private static void CommandBuffersAndDispose()
    {
        var s = new Setup();
        var buffer = new CommandBuffer { name = "effect" };
        Boundary.Reset();
        s.Context.AddCommandBuffer(s.A, buffer);
        s.Context.AddCommandBuffer(s.A, buffer);
        Check(buffer.RecordedName == "[rs] [rs] effect" && s.Camera.Buffers.Count == 2, "renaming and duplicate registrations retained");
        s.Context.RemoveCommandBuffer(s.A, buffer);
        Check(s.Camera.Buffers.Count == 1, "remove only first duplicate");
        var unknown = new InjectionPoint();
        Throws<KeyNotFoundException>(() => s.Context.AddCommandBuffer(unknown, buffer), "unmapped point add");
        Check(buffer.RecordedName == "[rs] [rs] [rs] effect", "rename commits before map lookup fails");
        s.Context.RemoveCommandBuffer(unknown, null);
        Throws<ArgumentNullException>(() => s.Context.AddCommandBuffer(null, buffer), "null point map failure");
        Check(buffer.RecordedName.StartsWith("[rs] [rs] [rs] [rs]"), "null point still renames before failure");
        Throws<NullReferenceException>(() => s.Context.AddCommandBuffer(unknown, null), "null buffer fails before lookup");
        s.Context.TargetPool.Get();
        Check(Get<int>(s.Context.TargetPool, "m_Current") == 2, "actual pool increment");
        Boundary.Reset();
        s.Context.PrepareRender();
        Check(Get<int>(s.Context.TargetPool, "m_Current") == 0 && Boundary.Calls.Count == 0, "PrepareRender only resets pool");
        var gpu = Boundary.Created[^1];
        Boundary.Reset();
        Boundary.Callback = call =>
        {
            if (call.StartsWith("camera.remove"))
                throw new ApplicationException();
        };
        Throws<ApplicationException>(s.Context.Dispose, "manager clear failure prevents camera-data disposal");
        Check(!gpu.Disposed, "manager failure retains GPU buffer");
        Boundary.Reset();
        s.Context.Dispose();
        Check(
            gpu.Disposed && !Boundary.Calls.Any(c => c.StartsWith("up.") || c.StartsWith("presenter.")),
            "context dispose does not own upscaler or presenter"
        );
    }

    private static void Main()
    {
        KeywordScope();
        Boundary.Reset();
        ConstructionAndSettings();
        Boundary.Reset();
        Targets();
        Boundary.Reset();
        ManagedCallbacksAndPartialOutputs();
        Boundary.Reset();
        CommandBuffersAndDispose();
        Console.WriteLine("RENDERSTACK_FEATURE_CONTEXT_OK checks=" + checks);
    }
}

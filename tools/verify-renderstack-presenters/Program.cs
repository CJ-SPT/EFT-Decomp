using System;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using RenderStackStructure;
using RenderStackStructure.Core;
using UnityEngine;
using UnityEngine.Rendering;

internal static class Program
{
    private sealed class Failure : Exception { }

    private static int checks;

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new Exception(label + " calls=" + string.Join(",", Boundary.Calls.Select(c => c.Op)));
    }

    private static void EqSize(Vector2Int value, int width, int height, string label) =>
        Check(value.x == width && value.y == height, label);

    private static T Throws<T>(Action action, string label)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T error)
        {
            checks++;
            return error;
        }
        throw new Exception("missing " + typeof(T).Name + ": " + label);
    }

    private static T Field<T>(object target, string name) =>
        (T)target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target);

    private static void Set(object target, string name, object value) =>
        target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);

    private static object Call(object target, string name, params object[] args)
    {
        try
        {
            return target
                .GetType()
                .GetMethod(name, BindingFlags.Static | BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(target, args);
        }
        catch (TargetInvocationException error) when (error.InnerException != null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(error.InnerException).Throw();
            throw;
        }
    }

    private static void Ops(params string[] expected) =>
        Check(Boundary.Calls.Select(c => c.Op).SequenceEqual(expected), "exact external call order");

    private static void Fail(string operation, int occurrence = 1)
    {
        Boundary.Hook = call =>
        {
            if (call.Op == operation && --occurrence == 0)
                throw new Failure();
        };
    }

    private static RenderTexture Texture(int width = 320, int height = 180) => new() { Width = width, Height = height };

    private static Camera Camera(int width = 640, int height = 360) => new() { PixelWidth = width, PixelHeight = height };

    private static DynamicRenderTarget Target(int width, int height) => new() { Texture = Texture(width, height) };

    private sealed class Upscaler : IUpscaler
    {
        public DynamicRenderTarget High = Target(640, 360),
            Low = Target(320, 180);
        public bool Empty;
        public DynamicRenderTarget HighResTarget
        {
            get
            {
                Boundary.Record("Upscaler.High", this);
                return High;
            }
        }
        public DynamicRenderTarget LowResTarget
        {
            get
            {
                Boundary.Record("Upscaler.Low", this);
                return Low;
            }
        }
        public DepthTextureMode DepthTextureMode => DepthTextureMode.None;
        public InjectionPoint InjectionPoint => null;

        public bool IsEmpty()
        {
            Boundary.Record("Upscaler.Empty", this);
            return Empty;
        }

        public void PrepareRender(FeatureContext featureContext) { }

        public void Render(FeatureContext featureContext) { }

        public void Dispose() { }

        public void NotifySizeChanged(Vector2Int newSize) { }
    }

    private sealed class DefaultUpscaler : IUpscaler
    {
        public DynamicRenderTarget HighResTarget => null;
        public DynamicRenderTarget LowResTarget => null;
        public DepthTextureMode DepthTextureMode => 0;
        public InjectionPoint InjectionPoint => null;

        public void PrepareRender(FeatureContext context) { }

        public void Render(FeatureContext context) { }

        public void Dispose() { }

        public void NotifySizeChanged(Vector2Int size) { }
    }

    private sealed class Presenter : IPresenter
    {
        public readonly string Name;

        public Presenter(string name)
        {
            Name = name;
        }

        public Vector2Int ScreenSize
        {
            get
            {
                Boundary.Record(Name + ".Size");
                return new(17, 19);
            }
        }

        public void Dispose() => Boundary.Record(Name + ".Dispose");

        public void SetUpscaler(IUpscaler upscaler) => Boundary.Record(Name + ".Set", upscaler);

        public void Render() => Boundary.Record(Name + ".Render");

        public void PostRender() => Boundary.Record(Name + ".Post");
    }

    private static void EmptyAndSize()
    {
        EmptyUpscaler empty = new();
        Boundary.Reset();
        Check(empty.HighResTarget == null && empty.LowResTarget == null && empty.InjectionPoint == null, "old empty leaf values");
        Check(empty.DepthTextureMode == DepthTextureMode.None && empty.IsEmpty(), "empty values");
        empty.PrepareRender(null);
        empty.Render(null);
        empty.Dispose();
        empty.NotifySizeChanged(new(int.MinValue, int.MaxValue));
        Check(!((IUpscaler)new DefaultUpscaler()).IsEmpty(), "actual default interface leaf");
        EmptyPresenter none = new(null);
        none.Dispose();
        none.SetUpscaler(null);
        none.Render();
        none.PostRender();
        Ops();
        Throws<NullReferenceException>(() => _ = none.ScreenSize, "empty null camera deferred to size");
        Camera camera = Camera(-31, int.MaxValue);
        EmptyPresenter presenter = new(camera);
        Boundary.Reset();
        EqSize(presenter.ScreenSize, -31, int.MaxValue, "pixel sizes forwarded without clamp");
        Ops("Camera.pixelWidth", "Camera.pixelHeight");
        Camera other = Camera(8, 9);
        Boundary.Reset();
        Boundary.Hook = call =>
        {
            if (call.Op == "Camera.pixelWidth")
                Set(presenter, "_camera", other);
        };
        EqSize(presenter.ScreenSize, -31, 9, "camera field reread between size getters");
        Boundary.Reset();
        Fail("Camera.pixelWidth");
        Throws<Failure>(() => _ = presenter.ScreenSize, "first size failure");
        Ops("Camera.pixelWidth");
        Boundary.Reset();
    }

    private static void Required()
    {
        int[] values = { int.MinValue, -1, 0, 1, 2147483647 };
        foreach (int lx in values)
        foreach (int ly in values)
        foreach (int hx in values)
        foreach (int hy in values)
        {
            Upscaler up = new() { Low = Target(lx, ly), High = Target(hx, hy) };
            Boundary.Reset();
            Check(SupersamplingPresenter.IsRequired(up) == (lx > hx || ly > hy), "signed component dimension criterion");
            Ops("Upscaler.Empty", "Upscaler.Low", "Texture.width", "Texture.height", "Upscaler.High", "Texture.width", "Texture.height");
        }
        Upscaler empty = new()
        {
            Empty = true,
            High = null,
            Low = null,
        };
        Boundary.Reset();
        Check(!SupersamplingPresenter.IsRequired(empty), "empty short circuit");
        Ops("Upscaler.Empty");
        Throws<NullReferenceException>(() => SupersamplingPresenter.IsRequired(null), "null required");
        Upscaler missing = new() { Low = null };
        Boundary.Reset();
        Throws<NullReferenceException>(() => SupersamplingPresenter.IsRequired(missing), "missing low target");
        Ops("Upscaler.Empty", "Upscaler.Low");
        Boundary.Reset();
    }

    private static void CameraHelper()
    {
        Boundary.Reset();
        PresenterCamera helper = new(-17);
        Ops(
            "Buffer.new",
            "Buffer.name",
            "GameObject.new",
            "GameObject.AddComponent",
            "Camera.depth.set",
            "Camera.clearFlags",
            "Camera.cullingMask",
            "Camera.farClipPlane",
            "Camera.renderingPath",
            "Camera.allowMSAA",
            "Camera.allowHDR",
            "Camera.useOcclusionCulling",
            "Camera.opaqueSortMode",
            "Camera.eventMask",
            "Camera.Add"
        );
        Camera camera = Field<Camera>(helper, "_presenterCamera");
        CommandBuffer buffer = Field<CommandBuffer>(helper, "_copyOutputBuffer");
        Check(buffer.Name == "Presenter Copy Output" && camera.Owner.Label == "Presenter", "original literal names");
        Check(camera.Depth == -17 && camera.FarClip == 1 && camera.Clear == CameraClearFlags.Nothing, "native creation values");
        Check(camera.Rendering == RenderingPath.Forward && camera.Sort == OpaqueSortMode.NoDistanceSort, "native creation enums");
        Check(camera.Culling == 0 && camera.EventMask == 0 && !camera.MSAA && !camera.HDR && !camera.Occlusion, "native creation switches");
        Check(
            camera.Buffers.Single().Event == CameraEvent.BeforeImageEffects && ReferenceEquals(camera.Buffers.Single().Buffer, buffer),
            "presenter camera event18"
        );
        Boundary.Reset();
        helper.SetActive(false);
        Check(!camera.Enabled, "disable helper");
        Ops("Camera.enabled");
        camera.Destroyed = true;
        Boundary.Reset();
        helper.SetActive(true);
        Ops();
        Check(!camera.Enabled, "destroyed helper skip");
        camera.Destroyed = false;
        camera.PixelWidth = 91;
        camera.PixelHeight = 73;
        Boundary.Reset();
        EqSize(helper.ScreenSize, 91, 73, "helper size");
        Ops("Camera.pixelWidth", "Camera.pixelHeight");
        DynamicRenderTarget target = Target(10, 20);
        Boundary.Reset();
        helper.Render(target);
        Ops("Buffer.Clear", "Buffer.Blit");
        Check(
            ReferenceEquals(buffer.Commands.Single().Args[0], target.Texture)
                && (BuiltinRenderTextureType)buffer.Commands.Single().Args[1] == BuiltinRenderTextureType.CameraTarget,
            "helper blit identity and target2"
        );
        Boundary.Reset();
        Throws<NullReferenceException>(() => helper.Render(null), "null output clears before conversion");
        Ops("Buffer.Clear");
        Check(buffer.Commands.Count == 0, "clear partial effect");
        Boundary.Reset();
        Fail("Buffer.Clear");
        Throws<Failure>(() => helper.Render(target), "clear failure prevents blit");
        Ops("Buffer.Clear");
        Boundary.Reset();
        Fail("Utils.SafeDestroy");
        Throws<Failure>(helper.Dispose, "destroy failure prevents disposal");
        Ops("Camera.gameObject", "Utils.SafeDestroy");
        Check(buffer.DisposeCount == 0, "buffer retained after destroy failure");
        Boundary.Reset();
        helper.Dispose();
        Ops("Camera.gameObject", "Utils.SafeDestroy", "Buffer.Dispose");
        Check(buffer.DisposeCount == 1, "dispose buffer");
        // The SafeDestroy fixture destroys the GameObject; camera lifetime is an explicit engine boundary.
        camera.Destroyed = true;
        Boundary.Reset();
        helper.Dispose();
        Ops("Buffer.Dispose");
        Check(buffer.DisposeCount == 2, "no helper disposed guard");
        Boundary.Reset();
        Fail("Camera.Add");
        int before = CommandBuffer.All.Count;
        Throws<Failure>(() => _ = new PresenterCamera(3), "late constructor engine failure");
        Check(CommandBuffer.All.Count == before + 1 && CommandBuffer.All.Last().DisposeCount == 0, "constructor does not invent cleanup");
        Boundary.Reset();
    }

    private static void RenderTexturePresenter()
    {
        Camera camera = Camera();
        RenderTexture target = Texture(133, 77);
        Upscaler up = new();
        Boundary.Reset();
        RenderToTexturePresenter presenter = new(camera, target);
        Ops("Camera.target.get");
        Boundary.Reset();
        EqSize(presenter.ScreenSize, 133, 77, "target dimensions");
        Ops("Texture.width", "Texture.height");
        Boundary.Reset();
        presenter.Render();
        Ops("Camera.target.get", "Camera.target.get", "Camera.target.set");
        Check(ReferenceEquals(camera.Target, target), "initial render target");
        Boundary.Reset();
        presenter.SetUpscaler(up);
        Ops("Upscaler.Empty", "Buffer.new", "Buffer.name", "Upscaler.High", "Buffer.Blit", "Camera.Add");
        CommandBuffer first = Field<CommandBuffer>(presenter, "_finalBlitBuffer");
        Check(first.Name == "Grab Upscaler Result" && camera.Buffers.Single().Event == CameraEvent.AfterImageEffects, "rtt name/event19");
        Check(
            ReferenceEquals(first.Commands.Single().Args[0], up.High.Texture) && ReferenceEquals(first.Commands.Single().Args[1], target),
            "rtt high-to-fixed-target"
        );
        Boundary.Reset();
        presenter.SetUpscaler(up);
        CommandBuffer second = Field<CommandBuffer>(presenter, "_finalBlitBuffer");
        Check(
            !ReferenceEquals(first, second) && first.DisposeCount == 0 && camera.Buffers.Count == 2,
            "repeated nonempty setter replaces field without removing old buffer"
        );
        Boundary.Reset();
        presenter.Render();
        Check(ReferenceEquals(camera.Target, up.Low.Texture), "rtt low target assignment");
        Check(Boundary.Calls.First().Op == "Upscaler.Low", "rtt reads low before target checks");
        Boundary.Reset();
        presenter.PostRender();
        Ops();
        Upscaler empty = new() { Empty = true };
        Boundary.Reset();
        presenter.SetUpscaler(empty);
        Ops("Upscaler.Empty", "Camera.Remove", "Buffer.Dispose", "Camera.target.get", "Camera.target.get", "Camera.target.set");
        Check(
            second.DisposeCount == 1 && first.DisposeCount == 0 && Field<CommandBuffer>(presenter, "_finalBlitBuffer") == null,
            "only current buffer removed"
        );
        Check(!Field<bool>(presenter, "_isUpscaling") && ReferenceEquals(camera.Target, target), "empty setter restores target");
        Boundary.Reset();
        presenter.Dispose();
        Ops();
        Boundary.Reset();
        presenter.SetUpscaler(up);
        CommandBuffer active = Field<CommandBuffer>(presenter, "_finalBlitBuffer");
        Boundary.Reset();
        Throws<NullReferenceException>(() => presenter.SetUpscaler(null), "null upscaler publishes before dispatch");
        Check(
            Field<IUpscaler>(presenter, "_upscaler") == null
                && Field<bool>(presenter, "_isUpscaling")
                && ReferenceEquals(Field<CommandBuffer>(presenter, "_finalBlitBuffer"), active),
            "null failure retains prior flag/buffer"
        );
        Boundary.Reset();
        Fail("Buffer.name");
        Throws<Failure>(() => presenter.SetUpscaler(up), "name failure before field publication");
        Check(ReferenceEquals(Field<CommandBuffer>(presenter, "_finalBlitBuffer"), active), "old buffer survives name failure");
        Boundary.Reset();
        Fail("Upscaler.High");
        Throws<Failure>(() => presenter.SetUpscaler(up), "high getter failure after buffer publication");
        CommandBuffer failed = Field<CommandBuffer>(presenter, "_finalBlitBuffer");
        Check(
            !ReferenceEquals(failed, active) && failed.Commands.Count == 0 && Field<bool>(presenter, "_isUpscaling"),
            "new buffer retained on high failure"
        );
        Boundary.Reset();
        Fail("Camera.Remove");
        Throws<Failure>(presenter.Dispose, "remove failure prevents dispose and reset");
        Check(
            ReferenceEquals(Field<CommandBuffer>(presenter, "_finalBlitBuffer"), failed) && failed.DisposeCount == 0,
            "remove failure field retained"
        );
        Boundary.Reset();
        Fail("Buffer.Dispose");
        Throws<Failure>(presenter.Dispose, "buffer dispose failure prevents field reset");
        Check(ReferenceEquals(Field<CommandBuffer>(presenter, "_finalBlitBuffer"), failed), "failed dispose field retained");
        Boundary.Reset();
        Boundary.Hook = call =>
        {
            if (call.Op == "Camera.Remove")
                Set(presenter, "_finalBlitBuffer", null);
        };
        presenter.Dispose();
        Ops("Camera.Remove");
        Check(Field<CommandBuffer>(presenter, "_finalBlitBuffer") == null, "field reread and nullguard after external remove");
        Boundary.Reset();
        presenter.SetUpscaler(up);
        camera.Destroyed = true;
        Boundary.Reset();
        presenter.Dispose();
        Ops("Buffer.Dispose");
        Check(Field<bool>(presenter, "_isUpscaling"), "rtt dispose retains upscaling flag");
        Boundary.Reset();
    }

    private static void Viewport()
    {
        Camera camera = Camera(640, 360);
        Upscaler up = new();
        Boundary.Reset();
        ViewportPresenter presenter = new(camera);
        Ops("Buffer.new", "Buffer.name");
        CommandBuffer buffer = Field<CommandBuffer>(presenter, "_presentBuffer");
        Check(buffer.Name == "[rs] Present", "viewport name");
        Boundary.Reset();
        EqSize(presenter.ScreenSize, 640, 360, "unscaled pixel size");
        Boundary.Reset();
        presenter.SetUpscaler(up);
        Ops(
            "Camera.pixelWidth",
            "Camera.pixelHeight",
            "Upscaler.Empty",
            "Camera.Add",
            "Upscaler.Low",
            "Texture.width",
            "Texture.height",
            "Camera.rect.get",
            "Camera.rect.set"
        );
        Check(camera.Rectangle.width == .5f && camera.Rectangle.height == .5f, "initial scaled viewport");
        EqSize(Field<Vector2Int>(presenter, "_screenSize"), 640, 360, "screen captured before detach");
        Boundary.Reset();
        EqSize(presenter.ScreenSize, 640, 360, "saved size before presenting");
        Ops();
        Screen.Width = 1921;
        Screen.Height = 1081;
        Boundary.Reset();
        presenter.Render();
        Ops(
            "Buffer.Clear",
            "Camera.target.get",
            "Screen.width",
            "Screen.height",
            "Buffer.SetRenderTarget",
            "Buffer.SetViewport",
            "Upscaler.High",
            "Buffer.Blit"
        );
        Check(Field<bool>(presenter, "_isPresenting"), "presenting flag");
        Check((BuiltinRenderTextureType)buffer.Commands[0].Args[0] == BuiltinRenderTextureType.CameraTarget, "present target2");
        Rect viewport = (Rect)buffer.Commands[1].Args[0];
        Check(viewport.x == 0 && viewport.y == 0 && viewport.width == 1921 && viewport.height == 1081, "display pixel viewport");
        Check(
            ReferenceEquals(buffer.Commands[2].Args[0], up.High.Texture)
                && (BuiltinRenderTextureType)buffer.Commands[2].Args[1] == BuiltinRenderTextureType.CurrentActive,
            "present blit target1"
        );
        UnityEngine.Camera.Current = camera;
        Screen.Width = 900;
        Screen.Height = 700;
        Boundary.Reset();
        EqSize(presenter.ScreenSize, 900, 700, "current camera reads live display");
        Ops("Camera.current", "Screen.width", "Screen.height");
        UnityEngine.Camera.Current = Camera();
        Boundary.Reset();
        EqSize(presenter.ScreenSize, 1921, 1081, "different current camera uses saved display");
        Ops("Camera.current");
        Boundary.Reset();
        presenter.PostRender();
        Check(
            camera.Rectangle.width == (float)320 / 1921 && camera.Rectangle.height == (float)180 / 1081,
            "post adjusts viewport from present saved size"
        );
        camera.Target = Texture();
        Boundary.Reset();
        presenter.Render();
        Ops("Buffer.Clear", "Camera.target.get");
        Check(!Field<bool>(presenter, "_isPresenting") && buffer.Commands.Count == 0, "render target disables presenting after clear");
        Boundary.Reset();
        presenter.PostRender();
        Ops();
        camera.Target = new RenderTexture { Destroyed = true };
        Boundary.Reset();
        presenter.Render();
        Check(Field<bool>(presenter, "_isPresenting"), "destroyed target compares equal to Unity null");
        camera.Target = null;
        Boundary.Reset();
        Fail("Buffer.SetRenderTarget");
        Screen.Width = 123;
        Screen.Height = 456;
        Throws<Failure>(presenter.Render, "present failure after flag/size publication");
        Check(Field<bool>(presenter, "_isPresenting"), "failed present leaves presenting flag");
        EqSize(Field<Vector2Int>(presenter, "_screenSize"), 123, 456, "failed present saved display size");
        Boundary.Reset();
        Fail("Camera.Remove");
        Throws<Failure>(presenter.Dispose, "detach remove failure");
        Ops("Camera.Remove");
        Check(
            Field<bool>(presenter, "_isUpscaling") && Field<bool>(presenter, "_isPresenting") && buffer.DisposeCount == 0,
            "detach flags retained until operations succeed"
        );
        Boundary.Reset();
        Fail("Camera.rect.set");
        Throws<Failure>(presenter.Dispose, "detach rect failure");
        Ops("Camera.Remove", "Camera.rect.set");
        Check(Field<bool>(presenter, "_isUpscaling") && Field<bool>(presenter, "_isPresenting"), "rect failure also retains flags");
        Boundary.Reset();
        Fail("Buffer.Dispose");
        Throws<Failure>(presenter.Dispose, "late dispose failure");
        Ops("Camera.Remove", "Camera.rect.set", "Buffer.Dispose");
        Check(
            !Field<bool>(presenter, "_isUpscaling")
                && !Field<bool>(presenter, "_isPresenting")
                && camera.Rectangle.width == 1
                && camera.Rectangle.height == 1,
            "detach completes before buffer dispose"
        );
        Boundary.Reset();
        presenter.Dispose();
        Ops("Buffer.Dispose");
        Boundary.Reset();
    }

    private static void ViewportNumericsAndFailures()
    {
        Camera camera = Camera();
        Upscaler up = new();
        ViewportPresenter presenter = new(camera);
        Boundary.Reset();
        presenter.SetUpscaler(up);
        foreach (
            (int x, int y, int width, int height) in new[]
            {
                (0, 0, 0, 0),
                (1, -1, 0, 0),
                (0, 0, -1, -1),
                (int.MinValue, int.MaxValue, -1, 1),
            }
        )
        {
            up.Low = Target(x, y);
            Set(presenter, "_screenSize", new Vector2Int(width, height));
            camera.Rectangle = new(0, 0, 1, 1);
            Boundary.Reset();
            Call(presenter, "ApplyViewport");
            float expectedWidth = (float)x / width,
                expectedHeight = (float)y / height;
            Check(
                BitConverter.SingleToInt32Bits(camera.Rectangle.width) == BitConverter.SingleToInt32Bits(expectedWidth),
                "IEEE viewport width including NaN/infinity/signed zero"
            );
            Check(
                BitConverter.SingleToInt32Bits(camera.Rectangle.height) == BitConverter.SingleToInt32Bits(expectedHeight),
                "IEEE viewport height including NaN/infinity/signed zero"
            );
            Boundary.Reset();
            Call(presenter, "ApplyViewport");
            Check(
                Boundary.Calls.Any(c => c.Op == "Camera.rect.set") == (float.IsNaN(expectedWidth) || float.IsNaN(expectedHeight)),
                "exact equality repeats NaN viewport, skips exact finite/infinite equal"
            );
        }
        up.Low = Target(320, 180);
        Set(presenter, "_screenSize", new Vector2Int(640, 360));
        camera.Rectangle = new(0, 0, .50000006f, .5f);
        Boundary.Reset();
        Call(presenter, "ApplyViewport");
        Check(Boundary.Calls.Last().Op == "Camera.rect.set", "no approximate rect equality");
        camera.Rectangle = new(float.NaN, 0, .5f, .5f);
        Boundary.Reset();
        Call(presenter, "ApplyViewport");
        Check(Boundary.Calls.Last().Op == "Camera.rect.set", "NaN origin ordered inequality");
        Boundary.Reset();
        Fail("Upscaler.Empty");
        Throws<Failure>(() => presenter.SetUpscaler(new Upscaler()), "empty query after detach");
        Check(
            !Field<bool>(presenter, "_isUpscaling") && !Field<bool>(presenter, "_isPresenting"),
            "failed empty query retains completed detach"
        );
        Check(!ReferenceEquals(Field<IUpscaler>(presenter, "_upscaler"), up), "upscaler published before failing empty query");
        Boundary.Reset();
        Throws<NullReferenceException>(() => presenter.SetUpscaler(null), "null upscaler after detach");
        Check(Field<IUpscaler>(presenter, "_upscaler") == null, "null assignment published");
        Boundary.Reset();
        Fail("Camera.Add");
        Throws<Failure>(() => presenter.SetUpscaler(up), "add failure leaves upscaling state before viewport");
        Check(Field<bool>(presenter, "_isUpscaling") && !Boundary.Calls.Any(c => c.Op == "Upscaler.Low"), "flag before attachment");
        Set(presenter, "_isPresenting", true);
        camera.Destroyed = true;
        Boundary.Reset();
        presenter.Dispose();
        Ops("Buffer.Dispose");
        Check(
            !Field<bool>(presenter, "_isUpscaling") && !Field<bool>(presenter, "_isPresenting"),
            "destroyed camera skips detach calls but resets flags"
        );
        Boundary.Reset();
    }

    private static void Supersampling()
    {
        Camera camera = Camera(100, 200);
        camera.Depth = 9.9f;
        Upscaler up = new() { Low = Target(400, 300), High = Target(100, 200) };
        SupersamplingPresenter presenter = new(camera);
        Boundary.Reset();
        EqSize(presenter.ScreenSize, 100, 200, "sup unscaled source camera");
        Boundary.Reset();
        presenter.SetUpscaler(up);
        PresenterCamera helper = Field<PresenterCamera>(presenter, "_presenterCamera");
        Camera output = Field<Camera>(helper, "_presenterCamera");
        Check(output.Depth == 10 && output.Enabled, "truncate depth then add one");
        Check(ReferenceEquals(camera.Target, up.Low.Texture), "sup low camera target");
        Check(
            Boundary.Calls.FindIndex(c => c.Op == "Camera.enabled") < Boundary.Calls.FindIndex(c => c.Op == "Upscaler.Low"),
            "enable before render"
        );
        CommandBuffer buffer = Field<CommandBuffer>(helper, "_copyOutputBuffer");
        Check(ReferenceEquals(buffer.Commands.Single().Args[0], up.High.Texture), "sup output copied by actual helper");
        output.PixelWidth = 333;
        output.PixelHeight = 777;
        Boundary.Reset();
        EqSize(presenter.ScreenSize, 333, 777, "sup size uses presenter camera");
        Boundary.Reset();
        presenter.SetUpscaler(up);
        Check(ReferenceEquals(Field<PresenterCamera>(presenter, "_presenterCamera"), helper), "sup reuses helper");
        Check(!Boundary.Calls.Any(c => c.Op == "Camera.depth.get" || c.Op == "Buffer.new"), "no recreation on nonempty rebind");
        Check(
            Boundary.Calls.Where(c => c.Op == "Camera.enabled").Select(c => (bool)c.Args[1]).SequenceEqual(new[] { false, true }),
            "deactivate then reactivate"
        );
        Boundary.Reset();
        presenter.SetUpscaler(new EmptyUpscaler());
        Check(
            !output.Enabled && !Field<bool>(presenter, "_isUpscaling") && camera.Target == null,
            "empty sup detaches then retains inactive helper"
        );
        Check(
            ReferenceEquals(Field<PresenterCamera>(presenter, "_presenterCamera"), helper) && buffer.DisposeCount == 0,
            "helper retained until dispose"
        );
        Boundary.Reset();
        presenter.Render();
        presenter.PostRender();
        Ops();
        Boundary.Reset();
        presenter.Dispose();
        Check(
            Field<PresenterCamera>(presenter, "_presenterCamera") == null && buffer.DisposeCount == 1,
            "dispose clears helper after successful dispose"
        );
        Boundary.Reset();
        presenter.Dispose();
        Ops();
        SupersamplingPresenter broken = new(Camera());
        Boundary.Reset();
        Fail("Camera.depth.get");
        Throws<Failure>(() => broken.SetUpscaler(up), "helper creation failure after flag");
        Check(
            Field<bool>(broken, "_isUpscaling") && Field<PresenterCamera>(broken, "_presenterCamera") == null,
            "helper creation failure leaves true/null state"
        );
        Boundary.Reset();
        Throws<NullReferenceException>(broken.Dispose, "detach clears flag before null helper failure");
        Check(!Field<bool>(broken, "_isUpscaling"), "detach false publication before helper call");
        Boundary.Reset();
        broken.Dispose();
        Ops();
        SupersamplingPresenter faulted = new(Camera());
        Boundary.Reset();
        faulted.SetUpscaler(up);
        PresenterCamera retained = Field<PresenterCamera>(faulted, "_presenterCamera");
        Boundary.Reset();
        Fail("Camera.enabled");
        Throws<Failure>(() => faulted.SetUpscaler(new EmptyUpscaler()), "deactivate failure before new upscaler assignment");
        Check(
            !Field<bool>(faulted, "_isUpscaling") && ReferenceEquals(Field<IUpscaler>(faulted, "_upscaler"), up),
            "deactivate failure leaves old upscaler and false flag"
        );
        Boundary.Reset();
        Fail("Buffer.Dispose");
        Throws<Failure>(faulted.Dispose, "sup helper dispose failure prevents clearing field");
        Check(ReferenceEquals(Field<PresenterCamera>(faulted, "_presenterCamera"), retained), "helper retained after dispose failure");
        Boundary.Reset();
    }

    private static void Display()
    {
        Camera camera = Camera();
        DisplayPresenter display = new(camera);
        Check(
            Field<IUpscaler>(display, "_upscaler") is EmptyUpscaler
                && ReferenceEquals(Field<IPresenter>(display, "_presenter"), Field<IPresenter>(display, "_viewport")),
            "display constructor initial selection"
        );
        Presenter viewport = new("Viewport"),
            supersampling = new("Super");
        Set(display, "_viewport", viewport);
        Set(display, "_supersampling", supersampling);
        Set(display, "_presenter", viewport);
        Upscaler low = new();
        Upscaler high = new() { Low = Target(641, 360) };
        Boundary.Reset();
        display.SetUpscaler(low);
        Ops(
            "Upscaler.Empty",
            "Upscaler.Low",
            "Texture.width",
            "Texture.height",
            "Upscaler.High",
            "Texture.width",
            "Texture.height",
            "Viewport.Set"
        );
        Check(ReferenceEquals(Boundary.Calls.Last().Args[0], low), "same presenter always receives upscaler");
        Boundary.Reset();
        display.SetUpscaler(high);
        Check(
            Boundary.Calls.TakeLast(2).Select(c => c.Op).SequenceEqual(new[] { "Viewport.Set", "Super.Set" }),
            "switch deactivates old before new"
        );
        Check(
            Boundary.Calls[^2].Args[0] is EmptyUpscaler && ReferenceEquals(Field<IPresenter>(display, "_presenter"), supersampling),
            "switch sends shared empty and stores selected"
        );
        Boundary.Reset();
        EqSize(display.ScreenSize, 17, 19, "display delegates size");
        display.Render();
        Ops("Super.Size", "Super.Render");
        Boundary.Reset();
        Fail("Super.Set");
        Throws<Failure>(() => display.SetUpscaler(low), "old deactivate failure prevents field publication");
        Check(
            ReferenceEquals(Field<IPresenter>(display, "_presenter"), supersampling)
                && ReferenceEquals(Field<IUpscaler>(display, "_upscaler"), high),
            "old setter failure fields intact"
        );
        Boundary.Reset();
        Fail("Viewport.Set");
        Throws<Failure>(() => display.SetUpscaler(low), "new selected setter failure after assignment");
        Check(
            ReferenceEquals(Field<IPresenter>(display, "_presenter"), viewport)
                && ReferenceEquals(Field<IUpscaler>(display, "_upscaler"), low),
            "new setter failure fields published"
        );
        // Selection changes between PostRender's comparison and its delegated SetUpscaler.
        Upscaler changing = new() { Empty = false, Low = Target(1000, 1000) };
        Set(display, "_upscaler", changing);
        int queries = 0;
        Boundary.Reset();
        Boundary.Hook = call =>
        {
            if (call.Op == "Upscaler.Empty" && ++queries == 2)
                changing.Empty = true;
        };
        display.PostRender();
        Check(queries == 2, "post reselects twice through SetUpscaler");
        Check(ReferenceEquals(Field<IPresenter>(display, "_presenter"), viewport), "second selection may differ from first");
        Check(
            Boundary.Calls.TakeLast(2).Select(c => c.Op).SequenceEqual(new[] { "Viewport.Set", "Viewport.Post" }),
            "post dispatch uses final selection"
        );
        Boundary.Reset();
        display.Dispose();
        Ops("Viewport.Dispose", "Super.Dispose");
        Boundary.Reset();
        Fail("Viewport.Dispose");
        Throws<Failure>(display.Dispose, "first dispose failure prevents second");
        Ops("Viewport.Dispose");
        Boundary.Reset();
        Throws<NullReferenceException>(() => display.SetUpscaler(null), "null display input no publication");
        Check(ReferenceEquals(Field<IUpscaler>(display, "_upscaler"), changing), "null selection leaves old fields");
        Boundary.Reset();
    }

    private static void ActualDisplayIntegration()
    {
        Camera camera = Camera(800, 600);
        DisplayPresenter display = new(camera);
        Upscaler up = new() { Low = Target(400, 300), High = Target(800, 600) };
        Boundary.Reset();
        display.SetUpscaler(up);
        display.Render();
        display.PostRender();
        Check(Field<IPresenter>(display, "_presenter") is ViewportPresenter, "actual display selects actual viewport");
        Check(
            camera.Buffers.Count == 1 && camera.Buffers[0].Event == CameraEvent.AfterImageEffects,
            "actual viewport attached to source camera"
        );
        Check(
            camera.Rectangle.width == (float)400 / Screen.Width && camera.Rectangle.height == (float)300 / Screen.Height,
            "actual display render/post preserves viewport contract"
        );
        up.Low = Target(1600, 1200);
        Boundary.Reset();
        display.PostRender();
        Check(
            Field<IPresenter>(display, "_presenter") is SupersamplingPresenter,
            "actual display post switches to supersampling after dimensions change"
        );
        Check(
            camera.Buffers.Count == 0 && ReferenceEquals(camera.Target, up.Low.Texture),
            "actual switch detaches viewport and assigns supersampling input"
        );
        SupersamplingPresenter super = (SupersamplingPresenter)Field<IPresenter>(display, "_presenter");
        PresenterCamera helper = Field<PresenterCamera>(super, "_presenterCamera");
        CommandBuffer copy = Field<CommandBuffer>(helper, "_copyOutputBuffer");
        Check(ReferenceEquals(copy.Commands.Single().Args[0], up.High.Texture), "actual display-super-helper copy chain");
        // Actual CameraTarget replaces a manual target when Detach requests null
        // and its previous assigned target was the nonnull low-resolution input.
        RenderTexture manual = Texture(1, 2);
        camera.Target = manual;
        Boundary.Reset();
        display.SetUpscaler(new EmptyUpscaler());
        Check(
            Field<IPresenter>(display, "_presenter") is ViewportPresenter && ReferenceEquals(camera.Target, null),
            "actual camera target replaces manual override for distinct requested null"
        );
        Check(!Field<Camera>(helper, "_presenterCamera").Enabled, "actual helper disabled during switch back");
        Boundary.Reset();
        display.Dispose();
        Check(
            copy.DisposeCount == 1 && Field<PresenterCamera>(super, "_presenterCamera") == null,
            "actual display disposes retained helper after viewport"
        );
        Boundary.Reset();
    }

    private static void DepthConversionEdges()
    {
        // Expected final depths follow CVTTSS2SI, wrapping +1, then Int32-to-float.
        var cases = new (float Input, float Expected)[]
        {
            (float.NaN, -2147483648f),
            (BitConverter.Int32BitsToSingle(0x7FC00001), -2147483648f),
            (BitConverter.Int32BitsToSingle(unchecked((int)0xFFC00001)), -2147483648f),
            (float.PositiveInfinity, -2147483648f),
            (float.NegativeInfinity, -2147483648f),
            (2147483648f, -2147483648f),
            (-2147483904f, -2147483648f),
            (2147483520f, 2147483520f),
            (-2147483520f, -2147483520f),
            (-1.9f, 0f),
            (-0f, 1f),
            (0.99f, 1f),
            (1.999f, 2f),
        };
        foreach (var item in cases)
        {
            Camera camera = Camera(100, 200);
            camera.Depth = item.Input;
            var presenter = new SupersamplingPresenter(camera);
            var upscaler = new Upscaler { Low = Target(400, 300), High = Target(100, 200) };
            Boundary.Reset();
            presenter.SetUpscaler(upscaler);
            Camera output = Field<Camera>(Field<PresenterCamera>(presenter, "_presenterCamera"), "_presenterCamera");
            Check(
                BitConverter.SingleToInt32Bits(output.Depth) == BitConverter.SingleToInt32Bits(item.Expected),
                "native depth conversion edge"
            );
            Check(Boundary.Calls.Count(c => c.Op == "Camera.depth.get") == 1, "depth getter read once");
            presenter.Dispose();
        }
        Boundary.Reset();
    }

    private static void Main()
    {
        Check((typeof(DisplayPresenter).Attributes & TypeAttributes.BeforeFieldInit) != 0, "display BeforeFieldInit");
        Check((typeof(ViewportPresenter).Attributes & TypeAttributes.BeforeFieldInit) != 0, "viewport BeforeFieldInit");
        RuntimeHelpers.RunClassConstructor(typeof(DisplayPresenter).TypeHandle);
        RuntimeHelpers.RunClassConstructor(typeof(ViewportPresenter).TypeHandle);
        Check(
            (CameraEvent)
                typeof(ViewportPresenter).GetField("PresentEvent", BindingFlags.NonPublic | BindingFlags.Static).GetRawConstantValue()
                == CameraEvent.AfterImageEffects,
            "native metadata constant19"
        );
        EmptyAndSize();
        Required();
        CameraHelper();
        RenderTexturePresenter();
        Viewport();
        ViewportNumericsAndFailures();
        Supersampling();
        DepthConversionEdges();
        Display();
        ActualDisplayIntegration();
        Console.WriteLine("RENDERSTACK_PRESENTERS_OK checks=" + checks);
    }
}

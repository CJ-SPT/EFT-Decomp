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
    private sealed class Failure : Exception { }

    private static int checks;

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new Exception(label + " calls=" + string.Join(",", Boundary.Calls));
    }

    private static T Throws<T>(Action action, string label)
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
        throw new Exception("missing " + typeof(T).Name + ": " + label);
    }

    private static FieldInfo Find(object target, string name)
    {
        for (Type type = target.GetType(); type != null; type = type.BaseType)
        {
            FieldInfo field = type.GetField(
                name,
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly
            );
            if (field != null)
                return field;
        }
        throw new Exception("missing field " + name);
    }

    private static T Field<T>(object target, string name) => (T)Find(target, name).GetValue(target);

    private static void Set(object target, string name, object value) => Find(target, name).SetValue(target, value);

    private static object Call(object target, string name, params object[] arguments)
    {
        try
        {
            return target.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, arguments);
        }
        catch (TargetInvocationException e) when (e.InnerException != null)
        {
            System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e.InnerException).Throw();
            throw;
        }
    }

    private static void Ops(params string[] expected) => Check(Boundary.Calls.SequenceEqual(expected), "exact operations");

    private static void Fail(string stage) =>
        Boundary.Callback = call =>
        {
            if (call == stage)
                throw new Failure();
        };

    private static bool Same(float a, float b) =>
        float.IsNaN(a) ? float.IsNaN(b) : BitConverter.SingleToInt32Bits(a) == BitConverter.SingleToInt32Bits(b);

    private sealed class Presenter : IPresenter
    {
        public Vector2Int Size = new(640, 480);
        public Vector2Int ScreenSize
        {
            get
            {
                Boundary.Hit("presenter.Size");
                return Size;
            }
        }
        public IUpscaler Last;

        public void SetUpscaler(IUpscaler up)
        {
            Boundary.Hit("presenter.Set");
            Last = up;
        }

        public void Render() => Boundary.Hit("presenter.Render");

        public void PostRender() => Boundary.Hit("presenter.Post");

        public void Dispose() => Boundary.Hit("presenter.Dispose");
    }

    private sealed class Aa : IAntialiasing
    {
        public DepthTextureMode Mode = DepthTextureMode.Depth;
        public FeatureContext Prepared;
        public DepthTextureMode DepthTextureMode
        {
            get
            {
                Boundary.Hit("A.depth");
                return Mode;
            }
        }

        public void PrepareRender(FeatureContext context)
        {
            Boundary.Hit("A.Prepare");
            Prepared = context;
        }

        public void Render(FeatureContext context) => Boundary.Hit("A.Render");

        public void NotifySizeChanged() => Boundary.Hit("A.Size");

        public void Dispose() => Boundary.Hit("A.Dispose");
    }

    private sealed class Up : IUpscaler
    {
        public DepthTextureMode Mode = DepthTextureMode.DepthNormals;
        public FeatureContext Prepared;
        public bool Empty = true;
        public DepthTextureMode DepthTextureMode
        {
            get
            {
                Boundary.Hit("U.depth");
                return Mode;
            }
        }
        public DynamicRenderTarget HighResTarget => null;
        public DynamicRenderTarget LowResTarget => null;
        public InjectionPoint InjectionPoint => null;

        public bool IsEmpty() => Empty;

        public void PrepareRender(FeatureContext context)
        {
            Boundary.Hit("U.Prepare");
            Prepared = context;
        }

        public void Render(FeatureContext context) => Boundary.Hit("U.Render");

        public void NotifySizeChanged(Vector2Int size) => Boundary.Hit("U.Size");

        public void Dispose() => Boundary.Hit("U.Dispose");
    }

    private sealed class AaSettings : AntialiasingSettings
    {
        public IAntialiasing Result;

        public override IAntialiasing Create(FeatureContext context)
        {
            Boundary.Hit("AASettings.Create");
            return Result;
        }
    }

    private sealed class UpSettings : UpscalerSettings
    {
        public IUpscaler Result;
        public bool Supported = true;

        public override bool IsSupported()
        {
            Boundary.Hit("UpSettings.Support");
            return Supported;
        }

        public override IUpscaler Create(FeatureContext context)
        {
            Boundary.Hit("UpSettings.Create");
            return Result;
        }
    }

    private class Feature : IFeatureRenderer
    {
        public readonly string Name;
        public DepthTextureMode Mode;

        public Feature(string name, int mode = 0)
        {
            Name = name;
            Mode = (DepthTextureMode)mode;
        }

        public DepthTextureMode DepthTextureMode
        {
            get
            {
                Boundary.Hit(Name + ".depth");
                return Mode;
            }
        }

        public void Cull() => Boundary.Hit(Name + ".Cull");

        public void Render() => Boundary.Hit(Name + ".Render");

        public void NotifySizeChanged() => Boundary.Hit(Name + ".Size");

        public void Dispose() => Boundary.Hit(Name + ".Dispose");
    }

    private sealed class DefaultCull : IFeatureRenderer
    {
        public DepthTextureMode DepthTextureMode => 0;

        public void Render() { }

        public void NotifySizeChanged() { }

        public void Dispose() { }
    }

    private sealed class Effect : IImageEffect
    {
        public bool Enabled = true;
        public bool IsEnabled
        {
            get
            {
                Boundary.Hit("effect.Enabled");
                return Enabled;
            }
            set { Enabled = value; }
        }

        public RenderResult Render(ImageEffectContext context)
        {
            Boundary.Hit("effect.Render");
            return RenderResult.Skip;
        }

        public void NotifySizeChanged(Vector2Int size) => Boundary.Hit("effect.Size");

        public void Dispose() => Boundary.Hit("effect.Dispose");
    }

    private sealed class Setup
    {
        public readonly Camera Camera = new() { Hdr = true };
        public readonly CameraType Type = new();
        public readonly Presenter Presenter = new();
        public readonly InjectionPoint Point = new();
        public readonly FeatureContext Context;
        public readonly ImageEffects Effects;
        public readonly CameraRenderer Renderer;
        public readonly Aa Aa = new();
        public readonly Up Up = new();

        public Setup(bool custom = true)
        {
            Boundary.Reset();
            Camera.name = "renderer camera";
            RenderOrderProfile profile = RenderOrderProfile.Create<RenderOrderProfile>(
                new[] { new InjectionEventData(CameraEvent.BeforeGBuffer, new[] { Point }) }
            );
            Context = new(
                new CameraInfo(Camera, Type, Presenter),
                profile,
                new CameraOutputSettings(.3f, 500, 60, false, CameraClearFlags.Color, 2),
                Presenter
            );
            Effects = new(Context, Point);
            Renderer = new(Context, Effects, Presenter);
            if (custom)
            {
                Renderer.SetAntialiasing(MakeAa(this, Aa));
                Renderer.SetUpscaler(MakeUp(this, Up));
            }
            Boundary.Reset();
        }
    }

    private static AaSettings MakeAa(Setup setup, IAntialiasing result, bool valid = true)
    {
        AaSettings value = new() { Result = result };
        Set(value, "_cameraPurpose", new CameraPurpose(valid ? new[] { setup.Type } : Array.Empty<CameraType>()));
        return value;
    }

    private static UpSettings MakeUp(Setup setup, IUpscaler result, bool valid = true)
    {
        UpSettings value = new() { Result = result };
        Set(value, "_cameraPurpose", new CameraPurpose(valid ? new[] { setup.Type } : Array.Empty<CameraType>()));
        return value;
    }

    private static List<IFeatureRenderer> Features(Setup setup) => Field<List<IFeatureRenderer>>(setup.Renderer, "_renderers");

    private static void SupportAndDepthConversions()
    {
        Check(
            CameraRenderer.FeatureRenderersName == "_renderers" && CameraRenderer.ImageEffectsName == "_imageEffects",
            "original serialization names"
        );
        Camera camera = new()
        {
            Near = .125f,
            Far = 901,
            FieldOfView = 33,
            Orthographic = true,
            ClearFlags = CameraClearFlags.Depth,
        };
        foreach (
            (float depth, int expected) in new[]
            {
                (0f, 0),
                (-0f, 0),
                (1.9f, 1),
                (-1.9f, -1),
                (2147483520f, 2147483520),
                (2147483648f, int.MinValue),
                (-2147483648f, int.MinValue),
                (-2147483904f, int.MinValue),
                (float.NaN, int.MinValue),
                (float.PositiveInfinity, int.MinValue),
                (float.NegativeInfinity, int.MinValue),
                (float.MaxValue, int.MinValue),
                (-float.MaxValue, int.MinValue),
            }
        )
        {
            camera.Depth = depth;
            Boundary.Reset();
            CameraOutputSettings settings = new(camera);
            Check(settings.Depth == expected, "native CVTTSS2SI depth conversion");
            Ops("camera.near", "camera.far", "camera.fov", "camera.ortho", "camera.clear", "camera.depth");
            CameraOutputSettings clone = new(settings);
            Check(
                clone.NearPlane == .125f
                    && clone.FarPlane == 901
                    && clone.FOV == 33
                    && clone.IsOrthographic
                    && clone.ClearFlags == CameraClearFlags.Depth
                    && clone.Depth == expected,
                "all camera fields copied exactly"
            );
        }
        CameraOutputSettings explicitSettings = new(-2, float.NaN, float.PositiveInfinity, true, (CameraClearFlags)123, int.MinValue);
        Check(
            explicitSettings.NearPlane == -2
                && float.IsNaN(explicitSettings.FarPlane)
                && float.IsPositiveInfinity(explicitSettings.FOV)
                && explicitSettings.Depth == int.MinValue,
            "explicit ctor has no validation/clamp"
        );
        Throws<NullReferenceException>(() => _ = new CameraOutputSettings((Camera)null), "null camera copy");
        Throws<NullReferenceException>(() => _ = new CameraOutputSettings((CameraOutputSettings)null), "null settings copy");
        CameraInfo info = new(null, null, null);
        Check(info.Camera == null && info.CameraType == null && info.Presenter == null, "info ctor null identity");
        CameraType type = new();
        CameraType[] values = { type };
        CameraPurpose purpose = new(values);
        values[0] = null;
        Check(purpose.IsValid(type) && !purpose.IsValid(null), "purpose snapshots enumerable");
        Check(
            !new CameraPurpose().IsValid(type) && new CameraPurpose(new CameraType[] { null }).IsValid(null),
            "purpose null-list versus null element"
        );
        Throws<ArgumentNullException>(() => _ = new CameraPurpose(null), "null purpose sequence");
        EmptyAntialiasingSettings aaSettings = new();
        EmptyUpscalerSettings upSettings = new();
        Check(
            aaSettings.Create(null) is EmptyAntialiasing && !ReferenceEquals(aaSettings.Create(null), aaSettings.Create(null)),
            "empty AA fresh factory instances"
        );
        Check(
            upSettings.IsSupported()
                && upSettings.Create(null) is EmptyUpscaler
                && !ReferenceEquals(upSettings.Create(null), upSettings.Create(null)),
            "empty upscaler support/fresh factory"
        );
        IAntialiasing empty = aaSettings.Create(null);
        Boundary.Reset();
        empty.PrepareRender(null);
        empty.Render(null);
        empty.NotifySizeChanged();
        empty.Dispose();
        Check(empty.DepthTextureMode == DepthTextureMode.None, "empty AA depth");
        Ops();
        ((IFeatureRenderer)new DefaultCull()).Cull();
        Ops();
        Boundary.Reset();
    }

    private static void ConstructorAndDefaults()
    {
        Setup s = new(custom: false);
        Check(
            ReferenceEquals(s.Renderer.Camera, s.Camera)
                && ReferenceEquals(s.Renderer.CameraType, s.Type)
                && ReferenceEquals(s.Renderer.CameraData, s.Context.CameraData),
            "renderer accessors forward exact context objects"
        );
        Check(
            Field<IAntialiasing>(s.Renderer, "_antialiasing") == null && Field<IUpscaler>(s.Renderer, "_upscaler") == null,
            "constructor leaves AA/upscaler unset"
        );
        Boundary.Reset();
        Throws<NullReferenceException>(s.Renderer.Render, "render before selecting AA/upscaler");
        Check(!Boundary.Calls.Contains("presenter.Render"), "missing depth provider fails before presenter");
        int allocated = CommandBuffer.Created.Count;
        Boundary.Reset();
        Throws<NullReferenceException>(() => _ = new CameraRenderer(s.Context, s.Effects, null), "null presenter after scope construction");
        Check(
            CommandBuffer.Created.Count == allocated + 2 && CommandBuffer.Created.TakeLast(2).All(b => !b.Disposed),
            "constructor failure does not clean attached scope buffers"
        );
        Boundary.Reset();
        allocated = CommandBuffer.Created.Count;
        Throws<NullReferenceException>(() => _ = new CameraRenderer(null, null, null), "null context before scope allocation");
        Check(CommandBuffer.Created.Count == allocated, "context getter fails before buffer allocation");
        s.Camera.FieldOfView = 0;
        Boundary.Reset();
        CameraRenderer normalized = new(s.Context, s.Effects, s.Presenter);
        Check(
            normalized.Fov.Baseline == 1 && normalized.Fov.Current == 1 && s.Camera.FieldOfView == 0,
            "constructor normalizes volume before subscribing without applying it to camera"
        );
        float payload = BitConverter.Int32BitsToSingle(unchecked((int)0x7FC12345));
        s.Camera.FieldOfView = payload;
        CameraRenderer nan = new(s.Context, s.Effects, s.Presenter);
        Check(
            BitConverter.SingleToInt32Bits(nan.Fov.Baseline) == BitConverter.SingleToInt32Bits(payload),
            "FOV normalizer preserves NaN payload bits"
        );
        Boundary.Reset();
        s.Renderer.SetTemporalShaderKeywords(true, false);
        CameraScope scope = Field<CameraScope>(s.Renderer, "_scope");
        foreach (string name in new[] { "_beforeGBuffer", "_beforeForwardOpaque" })
        {
            var keywords = Field<CommandBuffer>(scope, name).Keywords;
            Check(
                keywords.Count == 2 && keywords[0].Enabled && !keywords[1].Enabled,
                "renderer forwards temporal flags to actual camera scope"
            );
        }
        Boundary.Reset();
        s.Renderer.SetTemporalShaderKeywords(true, false);
        Ops();
    }

    private static void Fov()
    {
        foreach (
            (float value, float expected) in new[]
            {
                (-1f, 1f),
                (0f, 1f),
                (1f, 1f),
                (33f, 33f),
                (179f, 179f),
                (180f, 179f),
                (float.NegativeInfinity, 1f),
                (float.PositiveInfinity, 179f),
                (float.NaN, float.NaN),
            }
        )
        {
            Setup s = new();
            Boundary.Reset();
            s.Renderer.ApplySettings(new(.5f, 900, value, false, CameraClearFlags.Color, 3));
            Check(
                Same(s.Renderer.Fov.Baseline, expected) && Same(s.Renderer.Fov.Current, expected) && Same(s.Camera.FieldOfView, expected),
                "FOV normalizer and explicit apply"
            );
            Check(
                Boundary.Calls.Count(c => c.StartsWith("camera.fov.set:")) == 3,
                "changed baseline applies via volume event and explicit call after context setter"
            );
            Check(
                Boundary.Calls[0].StartsWith("camera.near.set:") && Boundary.Calls[1].StartsWith("camera.far.set:"),
                "context camera settings before volume FOV"
            );
        }
        Setup equal = new();
        Boundary.Reset();
        equal.Renderer.ApplySettings(new(.3f, 500, 60, false, CameraClearFlags.Color, 2));
        Check(
            Boundary.Calls.Count(c => c.StartsWith("camera.fov.set:")) == 2,
            "unchanged baseline suppresses event but retains explicit apply"
        );
        Setup restoreFailure = new();
        restoreFailure.Renderer.Fov.Bind();
        restoreFailure.Renderer.Fov.Staged = 75;
        restoreFailure.Renderer.Fov.ApplyStaged();
        Boundary.Reset();
        Fail("camera.fov.set:60");
        Throws<Failure>(restoreFailure.Renderer.Dispose, "restore failure precedes volume disposal");
        Check(!Boundary.Calls.Contains("A.Dispose"), "restore failure prevents later cleanup");
        Boundary.Reset();
        restoreFailure.Renderer.Fov.Staged = 85;
        restoreFailure.Renderer.Fov.ApplyStaged();
        Check(restoreFailure.Camera.FieldOfView == 85, "failed restoration retains volume subscription");
        Setup bound = new();
        bound.Renderer.Fov.Bind();
        bound.Renderer.Fov.Staged = 77;
        bound.Renderer.Fov.ApplyStaged();
        Check(bound.Camera.FieldOfView == 77 && bound.Renderer.Fov.Baseline == 60, "actual bound volume drives camera FOV");
        Boundary.Reset();
        bound.Renderer.Dispose();
        Check(
            bound.Camera.FieldOfView == 60 && Boundary.Calls.First() == "camera.fov.set:60",
            "dispose restores differing FOV before lifetime cleanup"
        );
        Boundary.Reset();
        bound.Renderer.Fov.Staged = 88;
        bound.Renderer.Fov.ApplyStaged();
        Check(!Boundary.Calls.Any(c => c.StartsWith("camera.fov.set:")), "Fov.Dispose removes subscription");
        Setup nan = new();
        nan.Renderer.Fov.Baseline = float.NaN;
        Boundary.Reset();
        nan.Renderer.Dispose();
        Check(
            Boundary.Calls.First().StartsWith("camera.fov.set:") && float.IsNaN(nan.Camera.FieldOfView),
            "NaN != NaN restore branch preserved"
        );
        Setup dead = new();
        dead.Camera.Destroyed = true;
        Boundary.Reset();
        dead.Renderer.Fov.Baseline = 90;
        Ops();
        Setup failure = new();
        Boundary.Reset();
        Fail("camera.fov.set:200");
        Throws<Failure>(
            () => failure.Renderer.ApplySettings(new(.8f, 700, 200, true, CameraClearFlags.Depth, 4)),
            "context FOV failure prevents baseline normalization"
        );
        Check(
            failure.Camera.Near == .8f && failure.Camera.Far == 700 && failure.Renderer.Fov.Baseline == 60,
            "partial settings before volume stage"
        );
        Setup other = new();
        Check(
            ReferenceEquals(
                Field<VolumeValue<float>.Normalizer>(other.Renderer.Fov, "_normalize"),
                Field<VolumeValue<float>.Normalizer>(failure.Renderer.Fov, "_normalize")
            ),
            "static normalization delegate cached across renderers"
        );
        Boundary.Reset();
    }

    private static void SettingsAndFailures()
    {
        Setup s = new();
        Aa replacement = new();
        Boundary.Reset();
        s.Renderer.SetAntialiasing(MakeAa(s, replacement));
        Ops("A.Dispose", "AASettings.Create");
        Check(ReferenceEquals(Field<IAntialiasing>(s.Renderer, "_antialiasing"), replacement), "AA selection publication");
        Boundary.Reset();
        s.Renderer.SetAntialiasing(MakeAa(s, new Aa(), false));
        Ops("A.Dispose");
        Check(Field<IAntialiasing>(s.Renderer, "_antialiasing") is EmptyAntialiasing, "invalid purpose skips factory");
        s = new();
        AaSettings destroyed = MakeAa(s, new Aa());
        destroyed.Destroyed = true;
        Boundary.Reset();
        s.Renderer.SetAntialiasing(destroyed);
        Ops("A.Dispose");
        Check(Field<IAntialiasing>(s.Renderer, "_antialiasing") is EmptyAntialiasing, "destroyed settings select default");
        foreach (string stage in new[] { "A.Dispose", "AASettings.Create" })
        {
            s = new();
            AaSettings settings = MakeAa(s, new Aa());
            Boundary.Reset();
            Fail(stage);
            Throws<Failure>(() => s.Renderer.SetAntialiasing(settings), "AA failure " + stage);
            Check(ReferenceEquals(Field<IAntialiasing>(s.Renderer, "_antialiasing"), s.Aa), "AA old field retained on failure");
        }
        s = new();
        AaSettings absent = new();
        Boundary.Reset();
        Throws<NullReferenceException>(() => s.Renderer.SetAntialiasing(absent), "null purpose after old disposal");
        Ops("A.Dispose");
        s = new();
        Boundary.Reset();
        s.Renderer.SetAntialiasing(MakeAa(s, null));
        Check(Field<IAntialiasing>(s.Renderer, "_antialiasing") == null, "null AA factory result retained");
        foreach (string stage in new[] { "U.Dispose", "UpSettings.Support", "UpSettings.Create", "presenter.Set", "R.Size" })
        {
            s = new();
            s.Renderer.AddFeatureRenderer(new Feature("R"));
            Up next = new();
            UpSettings settings = MakeUp(s, next);
            Boundary.Reset();
            Fail(stage);
            Throws<Failure>(() => s.Renderer.SetUpscaler(settings), "upscaler failure " + stage);
            bool published = stage is "presenter.Set" or "R.Size";
            Check(ReferenceEquals(Field<IUpscaler>(s.Renderer, "_upscaler"), published ? next : s.Up), "upscaler field failure stage");
            Check(ReferenceEquals(Field<IUpscaler>(s.Context, "_upscaler"), published ? next : s.Up), "context publication failure stage");
            Check(Boundary.Calls.Last() == stage, "later upscaler operations skipped");
        }
        s = new();
        UpSettings unsupported = MakeUp(s, new Up());
        unsupported.Supported = false;
        Boundary.Reset();
        s.Renderer.SetUpscaler(unsupported);
        Check(
            Field<IUpscaler>(s.Renderer, "_upscaler") is EmptyUpscaler && !Boundary.Calls.Contains("UpSettings.Create"),
            "unsupported skips factory"
        );
        s = new();
        UpSettings invalid = MakeUp(s, new Up(), false);
        Boundary.Reset();
        s.Renderer.SetUpscaler(invalid);
        Check(
            !Boundary.Calls.Contains("UpSettings.Support") && !Boundary.Calls.Contains("UpSettings.Create"),
            "purpose rejection short circuits support"
        );
        s = new();
        Boundary.Reset();
        Throws<NullReferenceException>(
            () => s.Renderer.SetUpscaler(MakeUp(s, null)),
            "null upscaler fails only during descriptor notification"
        );
        Check(
            Field<IUpscaler>(s.Renderer, "_upscaler") == null
                && Field<IUpscaler>(s.Context, "_upscaler") == null
                && s.Presenter.Last == null,
            "null upscaler factory propagates to context/presenter"
        );
        Boundary.Reset();
    }

    private static void DepthAndProjection()
    {
        Setup s = new();
        Feature feature = new("R", 8);
        s.Renderer.AddFeatureRenderer(feature);
        Camera old = s.Camera,
            next = new() { Mode = (DepthTextureMode)16 },
            third = new() { Mode = (DepthTextureMode)32 };
        Up replacement = new() { Mode = (DepthTextureMode)4 };
        Boundary.Callback = call =>
        {
            if (call == "A.depth")
            {
                Set(s.Context, "Camera__BackingField", next);
                Set(s.Renderer, "_upscaler", replacement);
            }
            if (call == "R.depth")
                Set(s.Context, "Camera__BackingField", third);
        };
        Call(s.Renderer, "SetCameraDepthTextureMode");
        Ops("A.depth", "U.depth", "camera.depthMode.set:5", "camera.depthMode.get", "R.depth", "camera.depthMode.set:24");
        Check(
            (int)old.Mode == 5 && (int)next.Mode == 24 && (int)third.Mode == 32,
            "camera receivers captured before depth getters, upscaler reread after AA"
        );
        s = new();
        s.Renderer.AddFeatureRenderer(new Feature("R", 4));
        Boundary.Reset();
        Fail("R.depth");
        Throws<Failure>(() => Call(s.Renderer, "SetCameraDepthTextureMode"), "feature depth failure");
        Check((int)s.Camera.Mode == 3 && Boundary.Calls.Last() == "R.depth", "initial AA/up depth commit before feature failure");
        s = new();
        s.Camera.Projection.m00 = 13;
        s.Camera.NonJittered.m00 = 7;
        s.Camera.UseJittered = true;
        Boundary.Reset();
        Call(s.Renderer, "CaptureNonJitteredProjection");
        Ops("camera.projection", "camera.nonJittered.set", "camera.jitter:False");
        Check(s.Camera.NonJittered.m00 == 13 && !s.Camera.UseJittered, "projection capture values");
        Boundary.Reset();
        Boundary.Callback = call =>
        {
            if (call == "camera.resetProjection")
                s.Camera.Projection.m00 = 31;
        };
        Call(s.Renderer, "RestoreProjection");
        Ops("camera.resetProjection", "camera.projection", "camera.nonJittered.set", "camera.jitter:False");
        Check(s.Camera.NonJittered.m00 == 31, "restore reads projection after reset");
        s.Camera.Destroyed = true;
        Boundary.Reset();
        Call(s.Renderer, "RestoreProjection");
        Ops();
        Boundary.Reset();
        Call(s.Renderer, "CaptureNonJitteredProjection");
        Ops("camera.projection", "camera.nonJittered.set", "camera.jitter:False");
        s = new();
        Camera other = new();
        s.Camera.Projection.m00 = 77;
        Boundary.Reset();
        Boundary.Callback = call =>
        {
            if (call == "camera.projection")
                Set(s.Context, "Camera__BackingField", other);
        };
        Call(s.Renderer, "CaptureNonJitteredProjection");
        Check(s.Camera.NonJittered.m00 == 77 && other.NonJittered.m00 == 0, "projection helper captures camera once across reentrancy");
        Boundary.Reset();
    }

    private static void SizeAndRenderOrder()
    {
        Setup s = new();
        Vector2Int initial = Field<Vector2Int>(s.Renderer, "_outputSize");
        s.Presenter.Size = default;
        Boundary.Reset();
        Check(!(bool)Call(s.Renderer, "OutputSizeChanged"), "zero size suppressed");
        Check(Field<Vector2Int>(s.Renderer, "_outputSize") == initial, "zero does not overwrite cache");
        s.Presenter.Size = new(0, 480);
        Check((bool)Call(s.Renderer, "OutputSizeChanged"), "single zero axis is accepted");
        Check(!(bool)Call(s.Renderer, "OutputSizeChanged"), "identical accepted size cached");
        s = new();
        s.Renderer.AddFeatureRenderer(new Feature("R1", 4));
        s.Renderer.AddFeatureRenderer(new Feature("R2", 8));
        Effect effect = new();
        s.Renderer.AddImageEffect(effect);
        Check(
            ReferenceEquals(s.Renderer.GetFeatureRenderer<Feature>(), Features(s)[0])
                && s.Renderer.GetFeatureRenderer<DefaultCull>() == null,
            "generic feature first assignable/miss"
        );
        Check(
            ReferenceEquals(s.Renderer.GetImageEffect<Effect>(), effect)
                && ReferenceEquals(s.Renderer.GetImageEffect(typeof(IImageEffect)), effect),
            "generic/type image-effect lookup forwards to actual collection"
        );
        Boundary.Reset();
        s.Renderer.Cull();
        Ops("camera.resetProjection", "R1.Cull", "R2.Cull");
        Boundary.Reset();
        s.Renderer.PostRender();
        Ops("camera.resetProjection", "presenter.Post");
        Set(s.Context.TargetPool, "m_Current", 7);
        Boundary.Reset();
        s.Renderer.Render();
        string[] relevant = Boundary
            .Calls.Where(c =>
                c
                    is "A.depth"
                        or "U.depth"
                        or "R1.depth"
                        or "R2.depth"
                        or "presenter.Render"
                        or "A.Prepare"
                        or "U.Prepare"
                        or "buffer.data"
                        or "R1.Render"
                        or "R2.Render"
                        or "A.Render"
                        or "U.Render"
                        or "effect.Render"
            )
            .ToArray();
        Check(
            relevant.SequenceEqual(
                new[]
                {
                    "A.depth",
                    "U.depth",
                    "R1.depth",
                    "R2.depth",
                    "presenter.Render",
                    "A.Prepare",
                    "U.Prepare",
                    "buffer.data",
                    "R1.Render",
                    "R2.Render",
                    "A.Render",
                    "U.Render",
                    "effect.Render",
                }
            ),
            "full actual renderer/context/camera-data/image-effect order"
        );
        Check(ReferenceEquals(s.Aa.Prepared, s.Context) && ReferenceEquals(s.Up.Prepared, s.Context), "prepare context identity");
        Check(Field<int>(s.Context.TargetPool, "m_Current") == 0, "actual pool reset before render");
        Check(
            Boundary.Calls.IndexOf("camera.nonJittered.set") < Boundary.Calls.IndexOf("A.Prepare"),
            "projection capture before antialiasing"
        );
        s.Presenter.Size = new(800, 600);
        Boundary.Reset();
        s.Renderer.Render();
        Check(
            Boundary.Calls.IndexOf("R1.Size") < Boundary.Calls.IndexOf("R2.Size")
                && Boundary.Calls.IndexOf("R2.Size") < Boundary.Calls.IndexOf("effect.Size")
                && Boundary.Calls.IndexOf("effect.Size") < Boundary.Calls.IndexOf("A.depth"),
            "size notification before depth/render"
        );
        Check(!Boundary.Calls.Contains("A.Size") && !Boundary.Calls.Contains("U.Size"), "renderer notification excludes AA/upscaler");
        s.Presenter.Size = new(900, 700);
        Boundary.Reset();
        Fail("R1.Size");
        Throws<Failure>(s.Renderer.Render, "size notification failure");
        Check(Field<Vector2Int>(s.Renderer, "_outputSize") == new Vector2Int(900, 700), "output size cached before failing notification");
        Boundary.Reset();
        s.Renderer.Render();
        Check(!Boundary.Calls.Contains("R1.Size"), "same-size retry does not repeat failed notification");
        foreach (
            string stage in new[]
            {
                "presenter.Render",
                "A.Prepare",
                "U.Prepare",
                "buffer.data",
                "R1.Render",
                "R2.Render",
                "A.Render",
                "U.Render",
                "effect.Render",
            }
        )
        {
            s = new();
            s.Renderer.AddFeatureRenderer(new Feature("R1"));
            s.Renderer.AddFeatureRenderer(new Feature("R2"));
            s.Renderer.AddImageEffect(new Effect());
            Boundary.Reset();
            Fail(stage);
            Throws<Failure>(s.Renderer.Render, "render failure " + stage);
            Check(Boundary.Calls.Last() == stage, "later render stages skipped after failure");
        }
        Boundary.Reset();
    }

    private static void Disposal()
    {
        Setup s = new();
        s.Renderer.AddFeatureRenderer(new Feature("R1"));
        s.Renderer.AddFeatureRenderer(new Feature("R2"));
        s.Renderer.AddImageEffect(new Effect());
        Boundary.Reset();
        s.Renderer.Dispose();
        string[] selected = Boundary
            .Calls.Where(c =>
                c
                    is "R1.Dispose"
                        or "R2.Dispose"
                        or "A.Dispose"
                        or "U.Dispose"
                        or "camera.resetProjection"
                        or "effect.Dispose"
                        or "buffer.dispose"
                        or "presenter.Dispose"
            )
            .ToArray();
        Check(
            selected.SequenceEqual(
                new[]
                {
                    "R1.Dispose",
                    "R2.Dispose",
                    "A.Dispose",
                    "U.Dispose",
                    "camera.resetProjection",
                    "effect.Dispose",
                    "buffer.dispose",
                    "presenter.Dispose",
                }
            ),
            "disposal order across actual dependencies"
        );
        Check(Features(s).Count == 0 && s.Camera.Buffers.Count == 0, "renderers and registered camera buffers cleared");
        foreach (
            string stage in new[]
            {
                "R1.Dispose",
                "R2.Dispose",
                "A.Dispose",
                "U.Dispose",
                "camera.resetProjection",
                "effect.Dispose",
                "buffer.dispose",
                "presenter.Dispose",
            }
        )
        {
            s = new();
            s.Renderer.AddFeatureRenderer(new Feature("R1"));
            s.Renderer.AddFeatureRenderer(new Feature("R2"));
            s.Renderer.AddImageEffect(new Effect());
            Boundary.Reset();
            Fail(stage);
            Throws<Failure>(s.Renderer.Dispose, "dispose failure " + stage);
            Check(Boundary.Calls.Last() == stage, "dispose failure stops remaining phases");
            Check(Features(s).Count == (stage.StartsWith("R") ? 2 : 0), "renderer list clearing occurs only after full renderer loop");
            if (stage != "presenter.Dispose")
                Check(!Boundary.Calls.Contains("presenter.Dispose"), "final presenter cleanup not reached");
        }
        Boundary.Reset();
    }

    private static void Main()
    {
        RuntimeHelpers.RunClassConstructor(typeof(CameraRenderer).TypeHandle);
        Check((typeof(CameraRenderer).Attributes & TypeAttributes.BeforeFieldInit) != 0, "original renderer BeforeFieldInit");
        SupportAndDepthConversions();
        ConstructorAndDefaults();
        Fov();
        SettingsAndFailures();
        DepthAndProjection();
        SizeAndRenderOrder();
        Disposal();
        Console.WriteLine("RENDERSTACK_CAMERA_RENDERER_OK checks=" + checks);
    }
}

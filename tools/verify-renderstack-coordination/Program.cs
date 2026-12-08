// Actual recovered pipeline sources; external callbacks and serialized inputs are controlled here.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using RenderStackStructure;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using RenderStackStructure.Volumes;
using UnityEngine;
using UnityEngine.Rendering;
using CameraType = RenderStackStructure.Data.CameraType;

internal static class Program
{
    private sealed class Failure : Exception { }

    private static int checks;

    private static void Check(bool condition, string label)
    {
        checks++;
        if (!condition)
            throw new Exception(label + " calls=" + string.Join(",", Boundary.Calls));
    }

    private static T Throws<T>(Action action, string label)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T exception)
        {
            checks++;
            return exception;
        }
        throw new Exception("missing " + typeof(T).Name + ": " + label);
    }

    private static FieldInfo Find(object target, string name)
    {
        for (Type type = target.GetType(); type != null; type = type.BaseType)
        {
            FieldInfo field = type.GetField(
                name,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly
            );
            if (field != null)
                return field;
        }
        throw new Exception("missing field " + name);
    }

    private static T Field<T>(object target, string name) => (T)Find(target, name).GetValue(target);

    private static void Set(object target, string name, object value) => Find(target, name).SetValue(target, value);

    private static object Call(object target, string name, Type parameterType, object argument)
    {
        try
        {
            return target
                .GetType()
                .GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic, null, new[] { parameterType }, null)
                .Invoke(target, new[] { argument });
        }
        catch (TargetInvocationException exception) when (exception.InnerException != null)
        {
            ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
            throw;
        }
    }

    private static void Reset()
    {
        Boundary.Reset();
        Camera.onPreCull = null;
        Camera.onPreRender = null;
        Camera.onPostRender = null;
        Application.Playing = true;
    }

    private static void Ops(params string[] expected) => Check(Boundary.Calls.SequenceEqual(expected), "exact operations");

    private static void Selected(Func<string, bool> select, params string[] expected) =>
        Check(Boundary.Calls.Where(select).SequenceEqual(expected), "selected operations");

    private static void Before(string a, string b) =>
        Check(Boundary.Calls.IndexOf(a) >= 0 && Boundary.Calls.IndexOf(a) < Boundary.Calls.IndexOf(b), a + " before " + b);

    private static void Absent(params string[] operations) =>
        Check(operations.All(operation => !Boundary.Calls.Contains(operation)), "absent operations");

    private static void FailAt(string stage) =>
        Boundary.Callback = call =>
        {
            if (call == stage)
                throw new Failure();
        };

    private sealed class Presenter : IPresenter
    {
        public readonly string Name;

        public Presenter(string name)
        {
            Name = name;
        }

        public Vector2Int Size = new(640, 480);
        public Vector2Int ScreenSize
        {
            get
            {
                Boundary.Hit(Name + ".size");
                return Size;
            }
        }
        public IUpscaler Last;

        public void SetUpscaler(IUpscaler value)
        {
            Boundary.Hit(Name + ".upscaler");
            Last = value;
        }

        public void Render() => Boundary.Hit(Name + ".render");

        public void PostRender() => Boundary.Hit(Name + ".post");

        public void Dispose() => Boundary.Hit(Name + ".dispose");
    }

    private sealed class FeatureRenderer : IFeatureRenderer
    {
        public DepthTextureMode DepthTextureMode => DepthTextureMode.None;

        public void Cull() => Boundary.Hit("renderer.cull");

        public void Render() => Boundary.Hit("renderer.render");

        public void NotifySizeChanged() => Boundary.Hit("renderer.size");

        public void Dispose() => Boundary.Hit("renderer.dispose");
    }

    private sealed class Feature : IFeature, IRenderStackObjectHost
    {
        public RenderStack Stack;
        public Action<RenderStack> Initializing;
        public IFeatureRenderer Result = new FeatureRenderer();
        public FeatureContext LastContext;

        public void Initialize(IFeatureSet featureSet, ICameraRegistry registry)
        {
            Stack = (RenderStack)registry;
            Boundary.Hit("feature.initialize");
            Initializing?.Invoke(Stack);
        }

        public IFeatureRenderer CreateRenderer(FeatureContext context)
        {
            LastContext = context;
            Boundary.Hit("feature.renderer");
            return Result;
        }

        public void Collect() => Boundary.Hit("feature.collect");

        public void Flush() => Boundary.Hit("feature.flush");

        public void EarlyUpdate() => Boundary.Hit("feature.early");

        public void LateUpdate() => Boundary.Hit("feature.late");

        public void Dispose() => Boundary.Hit("feature.dispose");
    }

    private sealed class FeatureProfile : FeatureProfileBase
    {
        public IFeature Result;

        public FeatureProfile(IFeature result)
        {
            Result = result;
        }

        public override IFeature Create()
        {
            Boundary.Hit("feature.factory");
            return Result;
        }
    }

    private class Effect : IImageEffect
    {
        public bool IsEnabled { get; set; } = true;

        public RenderResult Render(ImageEffectContext context)
        {
            Boundary.Hit("effect.render");
            return RenderResult.Skip;
        }

        public void NotifySizeChanged(Vector2Int size) => Boundary.Hit("effect.size");

        public void Dispose() => Boundary.Hit("effect.dispose");
    }

    private sealed class EffectProfile : ImageEffectProfileBase
    {
        public IImageEffect Result;
        public ImageEffectContext LastContext;

        public EffectProfile(IImageEffect result)
        {
            Result = result;
        }

        public override Type EffectType => typeof(Effect);

        public override IImageEffect Create(ImageEffectContext context)
        {
            LastContext = context;
            Boundary.Hit("effect.factory");
            return Result;
        }
    }

    private sealed class Aa : IAntialiasing
    {
        public readonly string Name;

        public Aa(string name)
        {
            Name = name;
        }

        public DepthTextureMode DepthTextureMode => DepthTextureMode.None;

        public void PrepareRender(FeatureContext context) { }

        public void Render(FeatureContext context) { }

        public void NotifySizeChanged() => Boundary.Hit(Name + ".size");

        public void Dispose() => Boundary.Hit(Name + ".dispose");
    }

    private sealed class AaSettings : AntialiasingSettings
    {
        public IAntialiasing Result = new Aa("custom.aa");

        public override IAntialiasing Create(FeatureContext context)
        {
            Boundary.Hit("aa.factory");
            return Result;
        }
    }

    private sealed class Up : IUpscaler
    {
        public readonly string Name;

        public Up(string name)
        {
            Name = name;
        }

        public DepthTextureMode DepthTextureMode => DepthTextureMode.None;
        public DynamicRenderTarget HighResTarget => null;
        public DynamicRenderTarget LowResTarget => null;
        public InjectionPoint InjectionPoint => null;

        public bool IsEmpty() => true;

        public void PrepareRender(FeatureContext context) { }

        public void Render(FeatureContext context) { }

        public void NotifySizeChanged(Vector2Int size) => Boundary.Hit(Name + ".size");

        public void Dispose() => Boundary.Hit(Name + ".dispose");
    }

    private sealed class UpSettings : UpscalerSettings
    {
        public IUpscaler Result = new Up("custom.up");

        public override bool IsSupported()
        {
            Boundary.Hit("up.support");
            return true;
        }

        public override IUpscaler Create(FeatureContext context)
        {
            Boundary.Hit("up.factory");
            return Result;
        }
    }

    private sealed class Scene
    {
        public readonly CameraType A = new(),
            B = new();
        public readonly Camera CameraA = new(),
            CameraB = new();
        public readonly Presenter PresenterA = new("a.presenter"),
            PresenterB = new("b.presenter");
        public readonly InjectionPoint Point = new();
        public readonly Feature Feature = new();
        public readonly FeatureProfile FeatureProfile;
        public readonly Effect Effect = new();
        public readonly EffectProfile EffectProfile;
        public readonly Profile Profile = new();
        public CameraInfo InfoA => new(CameraA, A, PresenterA);
        public CameraInfo InfoB => new(CameraB, B, PresenterB);

        public Scene(bool feature = true, bool effect = true)
        {
            Reset();
            CameraA.name = "A";
            CameraB.name = "B";
            FeatureProfile = new(Feature);
            EffectProfile = new(Effect);
            Set(FeatureProfile, "_cameraPurpose", new CameraPurpose(new[] { A, B }));
            Set(EffectProfile, "_cameraPurpose", new CameraPurpose(new[] { A, B }));
            Profile.SetFeatures(feature ? new[] { FeatureProfile } : Array.Empty<FeatureProfileBase>());
            Profile.SetEffects(effect ? new[] { EffectProfile } : Array.Empty<ImageEffectProfileBase>());
            Set(Profile, "_outputSettings", Array.Empty<CameraOutputSettingsPair>());
            Set(Profile, "_imageEffectsPoint", Point);
            Set(
                Profile,
                "_orderProfile",
                RenderOrderProfile.Create<RenderOrderProfile>(new[] { new InjectionEventData(CameraEvent.BeforeGBuffer, new[] { Point }) })
            );
            Boundary.Reset();
        }

        public RenderStack Stack(RenderStackVolumeSystem volume = null) => new(Profile, volume);
    }

    private static CameraOutputSettingsPair Pair(CameraType type, CameraOutputSettings settings)
    {
        CameraOutputSettingsPair pair = new();
        Set(pair, "_cameraType", type);
        Set(pair, "_settings", settings);
        return pair;
    }

    private static AaSettings AaFor(params CameraType[] types)
    {
        AaSettings settings = new();
        Set(settings, "_cameraPurpose", new CameraPurpose(types));
        return settings;
    }

    private static UpSettings UpFor(params CameraType[] types)
    {
        UpSettings settings = new();
        Set(settings, "_cameraPurpose", new CameraPurpose(types));
        return settings;
    }

    private static void Constructors()
    {
        Reset();
        Check(RenderStack.FeatureSetName == "_features" && RenderStack.RenderersName == "_renderers", "original static names");
        Check(
            Throws<ArgumentNullException>(() => new RenderStack(null), "null profile").ParamName == "profile",
            "profile parameter literal"
        );
        Ops();
        Throws<ArgumentNullException>(() => new RenderStack(new Profile { Destroyed = true }), "destroyed profile");
        Ops();
        Throws<NullReferenceException>(() => new RenderStack(new Profile()), "unserialized effects list");
        Ops();
        Scene scene = new();
        Set(scene.Profile, "_imageEffects", new List<ImageEffectProfileBase> { null });
        Check(
            Throws<InvalidOperationException>(() => scene.Stack(), "null effect profile").Message == "Image effect profile is missing",
            "missing effect literal"
        );
        Ops();
        Set(scene.Profile, "_imageEffects", new List<ImageEffectProfileBase> { scene.EffectProfile });
        scene.EffectProfile.Destroyed = true;
        Throws<InvalidOperationException>(() => scene.Stack(), "destroyed effect profile");
        Ops();
        scene.EffectProfile.Destroyed = false;
        Set(scene.EffectProfile, "_isEnabled", false);
        RenderStack stack = scene.Stack();
        Check(
            ReferenceEquals(stack.Profile, scene.Profile) && stack.Renderers.Count == 0 && stack.VolumeSystem == null,
            "constructor stores profile and empty registry"
        );
        Selected(
            call => call.StartsWith("feature.") || call.StartsWith("texture.") || call.StartsWith("shader.texture"),
            "texture.black",
            "shader.texture:_ScopeMask",
            "feature.factory",
            "feature.initialize",
            "feature.collect"
        );
        Check(
            ReferenceEquals(scene.Feature.Stack, stack) && ReferenceEquals(stack.GetFeature<Feature>(), scene.Feature),
            "FeatureSet initialized with published stack"
        );
        Check(ReferenceEquals(stack.GetFeature<Feature>(), stack.GetFeature<Feature>()), "generic feature cache");
        scene = new();
        RenderStackVolumeSystem volume = new();
        RenderStack owner = scene.Stack();
        volume.Attach(owner);
        Boundary.Reset();
        Check(
            Throws<InvalidOperationException>(() => scene.Stack(volume), "already owned volume").Message
                == "Volume system already belongs to a RenderStack",
            "volume owner literal"
        );
        Ops();
        Check(ReferenceEquals(volume.Stack, owner), "existing owner retained");
        foreach (
            string failure in new[]
            {
                "texture.black",
                "shader.texture:_ScopeMask",
                "property.id:_ScopeMask",
                "feature.factory",
                "feature.initialize",
                "feature.collect",
                "volume.attach",
            }
        )
        {
            scene = new();
            volume = new();
            FailAt(failure);
            Throws<Failure>(() => scene.Stack(volume), "constructor boundary " + failure);
            Check(Boundary.Calls.Last() == failure, "constructor stops at failed boundary");
            Absent("feature.dispose", "volume.dispose");
            Check(
                Camera.onPreCull == null && Camera.onPreRender == null && Camera.onPostRender == null,
                "failed constructor does not subscribe later"
            );
            if (failure.StartsWith("feature.") && failure != "feature.factory")
            {
                Check(
                    scene.Feature.Stack != null && ReferenceEquals(scene.Feature.Stack.Profile, scene.Profile),
                    "initialize failure keeps published profile"
                );
                Check(
                    ReferenceEquals(scene.Feature.Stack.VolumeSystem, volume) && volume.Stack == null,
                    "volume unattached before initialization completes"
                );
            }
        }
        scene = new();
        Set(scene.Profile, "_features", null);
        Throws<NullReferenceException>(() => scene.Stack(), "null features checked after shader");
        Ops("texture.black", "shader.texture:_ScopeMask", "property.id:_ScopeMask");
        scene = new(false, false);
        volume = new();
        scene.Profile.SetFeatures(new[] { scene.FeatureProfile });
        scene.Feature.Initializing = initializing =>
        {
            Check(ReferenceEquals(initializing.GetFeature<Feature>(), scene.Feature), "GetFeature during Initialize");
            Check(volume.Stack == null && Camera.onPreCull == null, "Initialize precedes attach/subscription");
            initializing.RegisterCamera(scene.InfoA);
            Check(initializing.Renderers.Count == 1, "camera publishes during Initialize");
        };
        stack = scene.Stack(volume);
        Check(ReferenceEquals(volume.Stack, stack) && stack.Renderers.Count == 1, "constructor preserves reentrant registration");
        Before("feature.collect", "volume.attach");
        scene = new(false, false);
        volume = new();
        Boundary.Callback = call =>
        {
            if (call == "volume.attach")
                volume.RaiseDisposed();
        };
        stack = scene.Stack(volume);
        Check(
            stack.VolumeSystem == null && ReferenceEquals(volume.Stack, stack),
            "attach callback can clear field before external attachment publication"
        );
    }

    private static void DefaultsAndLookup()
    {
        Scene scene = new(false, false);
        RenderStack stack = scene.Stack();
        CameraOutputSettings first = new(.1f, 300, 41, true, CameraClearFlags.Depth, 7);
        Set(scene.Profile, "_outputSettings", new[] { Pair(scene.A, first), Pair(scene.A, new CameraOutputSettings(scene.CameraA)) });
        Boundary.Reset();
        Check(
            ReferenceEquals(Call(stack, "FindDefaultSettings", typeof(CameraInfo), scene.InfoA), first),
            "first matching output pair wins"
        );
        Ops();
        Set(scene.Profile, "_outputSettings", new[] { Pair(scene.A, null) });
        Check(Call(stack, "FindDefaultSettings", typeof(CameraInfo), scene.InfoA) == null, "matched null returned without fallback");
        Ops();
        Throws<NullReferenceException>(() => stack.RegisterCamera(scene.InfoA), "matched null fails in actual context");
        Check(stack.Renderers.Count == 0, "null settings never publish renderer");
        Absent("a.presenter.dispose");
        Set(scene.Profile, "_outputSettings", Array.Empty<CameraOutputSettingsPair>());
        Boundary.Reset();
        CameraOutputSettings fallback = (CameraOutputSettings)Call(stack, "FindDefaultSettings", typeof(CameraInfo), scene.InfoA);
        Ops("camera.near", "camera.far", "camera.fov", "camera.ortho", "camera.clear", "camera.depth");
        Check(fallback.FOV == scene.CameraA.FieldOfView && fallback.NearPlane == scene.CameraA.Near, "fallback reads camera settings");
        Set(scene.Profile, "_outputSettings", null);
        Throws<ArgumentNullException>(() => Call(stack, "FindDefaultSettings", typeof(CameraInfo), scene.InfoA), "null pair collection");
        Set(scene.Profile, "_outputSettings", new CameraOutputSettingsPair[] { null, Pair(scene.A, first) });
        Throws<NullReferenceException>(
            () => Call(stack, "FindDefaultSettings", typeof(CameraInfo), scene.InfoA),
            "null pair stops enumeration"
        );
        Set(scene.Profile, "_outputSettings", new[] { Pair(new CameraType { Destroyed = true }, first) });
        Check(
            ReferenceEquals(
                Call(stack, "FindDefaultSettings", typeof(CameraInfo), new CameraInfo(scene.CameraA, null, scene.PresenterA)),
                first
            ),
            "closure Unity CameraType equality: destroyed versus null"
        );
        Set(scene.Profile, "_outputSettings", Array.Empty<CameraOutputSettingsPair>());
        stack.RegisterCamera(scene.InfoA);
        CameraRenderer renderer = stack.Renderers[0];
        Check(ReferenceEquals(stack.FindRenderer(scene.A), renderer) && stack.FindRenderer(scene.B) == null, "public type lookup");
        Check(stack.TryGetCameraType(scene.CameraA, out CameraType found) && ReferenceEquals(found, scene.A), "camera to type lookup");
        Check(!stack.TryGetCameraType(null, out found) && found == null, "null camera rejects and clears out");
        Check(!stack.TryGetCameraType(scene.CameraB, out found) && found == null, "unregistered camera clears out");
        scene.CameraA.Destroyed = true;
        Check(!stack.TryGetCameraType(scene.CameraA, out found) && found == null, "TryGet rejects destroyed camera");
        Check(
            ReferenceEquals(Call(stack, "FindRenderer", typeof(Camera), scene.CameraA), renderer),
            "private lookup matches exact destroyed reference"
        );
        Check(Call(stack, "FindRenderer", typeof(Camera), null) == null, "private lookup does not equate dead camera with null");
        scene.A.Destroyed = true;
        Check(ReferenceEquals(stack.FindRenderer(null), renderer), "public lookup uses Unity equality");
        Check(
            stack.GetImageEffect<Effect>(scene.B) == null && stack.GetImageEffect(scene.B, typeof(Effect)) == null,
            "missing effect getters"
        );
        Boundary.Reset();
        stack.ApplySettings(scene.B, null);
        stack.SetAntialiasingForTargetCamera(scene.B, null);
        stack.SetUpscalerForTargetCamera(scene.B, null);
        stack.SetTemporalShaderKeywordsForTargetCamera(scene.B, true, true);
        Ops();
        Check(!stack.UnregisterCamera(scene.B), "missing unregister returns false");
    }

    private static void Registration()
    {
        Scene scene = new();
        RenderStack stack = scene.Stack();
        Set(scene.EffectProfile, "_isEnabled", false);
        int events = 0;
        stack.CamerasChanged += () =>
        {
            events++;
            Boundary.Hit("event.changed");
        };
        Boundary.Reset();
        stack.RegisterCamera(scene.InfoA);
        Check(stack.Renderers.Count == 1 && events == 1, "register publishes then raises event");
        Check(ReferenceEquals(scene.Feature.LastContext.Camera, scene.CameraA), "feature renderer actual context");
        Check(
            ReferenceEquals(scene.EffectProfile.LastContext, Field<ImageEffects>(stack.Renderers[0], "_imageEffects").Context),
            "effect factory actual image context"
        );
        Check(
            ReferenceEquals(stack.GetImageEffect<Effect>(scene.A), scene.Effect)
                && ReferenceEquals(stack.GetImageEffect(scene.A, typeof(IImageEffect)), scene.Effect),
            "generic/assignable effect lookup"
        );
        Before("a.presenter.upscaler", "feature.renderer");
        Before("feature.renderer", "effect.factory");
        Before("effect.factory", "event.changed");
        Check(Boundary.Calls.Count(call => call == "effect.factory") == 1, "disabled profile still creates effect");
        Boundary.Reset();
        Check(
            Throws<InvalidOperationException>(() => stack.RegisterCamera(scene.InfoA), "duplicate type")
                .Message.Contains("is already registered"),
            "duplicate literal"
        );
        Ops();
        Check(stack.Renderers.Count == 1 && events == 1, "duplicate has no publication/callback");
        foreach (
            string stage in new[]
            {
                "camera.near.set:0.25",
                "a.presenter.size",
                "a.presenter.upscaler",
                "feature.renderer",
                "effect.factory",
                "event.changed",
            }
        )
        {
            scene = new();
            stack = scene.Stack();
            stack.CamerasChanged += () => Boundary.Hit("event.changed");
            Boundary.Reset();
            FailAt(stage);
            Throws<Failure>(() => stack.RegisterCamera(scene.InfoA), "registration boundary " + stage);
            Check(Boundary.Calls.Last() == stage, "registration stops at failed stage");
            Check(stack.Renderers.Count == (stage == "event.changed" ? 1 : 0), "event failure alone retains publication");
            Absent("a.presenter.dispose", "renderer.dispose", "effect.dispose", "feature.dispose");
            if (stage == "effect.factory")
                Check(scene.CameraA.Buffers.Count == 3, "earlier buffers survive factory failure");
        }
        scene = new();
        scene.Profile.SetAntialiasing(AaFor(scene.A));
        stack = scene.Stack();
        Boundary.Reset();
        FailAt("aa.factory");
        Throws<Failure>(() => stack.RegisterCamera(scene.InfoA), "AA before feature/effect factories");
        Check(stack.Renderers.Count == 0, "AA failure unpublished");
        Absent("feature.renderer", "effect.factory", "a.presenter.dispose");
        scene = new();
        Set(scene.FeatureProfile, "_cameraPurpose", new CameraPurpose(Array.Empty<CameraType>()));
        Set(scene.EffectProfile, "_cameraPurpose", new CameraPurpose(Array.Empty<CameraType>()));
        stack = scene.Stack();
        Boundary.Reset();
        stack.RegisterCamera(scene.InfoA);
        Absent("feature.renderer", "effect.factory");
        Check(stack.GetImageEffect<Effect>(scene.A) == null && stack.Renderers.Count == 1, "purpose filters before factories");
        scene = new(false, false);
        stack = scene.Stack();
        bool removing = false;
        stack.CamerasChanged += () =>
        {
            if (removing)
                return;
            removing = true;
            Check(stack.Renderers.Count == 1, "event observes publication");
            Check(stack.UnregisterCamera(scene.A), "event reenters unregister");
        };
        stack.RegisterCamera(scene.InfoA);
        Check(stack.Renderers.Count == 0, "register does not republish after reentrant removal");
    }

    private static void BulkSettings()
    {
        Scene scene = new(false, false);
        RenderStack stack = scene.Stack();
        stack.SetAntialiasing(null);
        stack.SetUpscaler(null);
        Check(stack.Renderers.Count == 0, "bulk null does not dereference empty registry");
        stack.RegisterCamera(scene.InfoA);
        stack.RegisterCamera(scene.InfoB);
        CameraRenderer a = stack.Renderers[0],
            b = stack.Renderers[1];
        Set(a, "_antialiasing", new Aa("old.a.aa"));
        Set(b, "_antialiasing", new Aa("old.b.aa"));
        Boundary.Reset();
        Throws<NullReferenceException>(() => stack.SetAntialiasing(null), "bulk AA prefilter before renderer");
        Ops();
        AaSettings aa = AaFor(scene.A);
        scene.Profile.SetAntialiasing(AaFor(scene.B));
        AntialiasingSettings storedAa = scene.Profile.Antialiasing;
        stack.SetAntialiasing(aa);
        Selected(call => call.EndsWith(".dispose") || call == "aa.factory", "old.a.aa.dispose", "aa.factory", "old.b.aa.dispose");
        Check(
            ReferenceEquals(Field<IAntialiasing>(a, "_antialiasing"), aa.Result)
                && Field<IAntialiasing>(b, "_antialiasing") is EmptyAntialiasing,
            "bulk AA per purpose"
        );
        Check(ReferenceEquals(scene.Profile.Antialiasing, storedAa), "bulk AA leaves profile");
        aa = AaFor(scene.B);
        Set(aa, "_cameraPurpose", null);
        Boundary.Reset();
        Throws<NullReferenceException>(() => stack.SetAntialiasing(aa), "null purpose precedes existing AA disposal");
        Ops();
        Set(a, "_upscaler", new Up("old.a.up"));
        Set(b, "_upscaler", new Up("old.b.up"));
        Boundary.Reset();
        Throws<NullReferenceException>(() => stack.SetUpscaler(null), "bulk up prefilter before renderer");
        Ops();
        UpSettings up = UpFor(scene.A);
        scene.Profile.SetUpscaler(UpFor(scene.B));
        UpscalerSettings storedUp = scene.Profile.Upscaler;
        stack.SetUpscaler(up);
        Check(
            Boundary.Calls.Count(call => call == "up.support") == 1 && Boundary.Calls.Count(call => call == "up.factory") == 1,
            "invalid purpose skips support/factory"
        );
        Check(
            ReferenceEquals(Field<IUpscaler>(a, "_upscaler"), up.Result) && Field<IUpscaler>(b, "_upscaler") is EmptyUpscaler,
            "bulk up per purpose"
        );
        Check(ReferenceEquals(scene.Profile.Upscaler, storedUp), "bulk up leaves profile");
        Before("old.a.up.dispose", "up.support");
        Before("a.presenter.upscaler", "old.b.up.dispose");
        Boundary.Reset();
        stack.SetAntialiasingForTargetCamera(scene.B, null);
        Check(Field<IAntialiasing>(b, "_antialiasing") is EmptyAntialiasing, "targeted null passes to renderer");
        stack.SetUpscalerForTargetCamera(scene.A, null);
        Check(Field<IUpscaler>(a, "_upscaler") is EmptyUpscaler, "targeted up null passes through");
        stack.ApplySettings(scene.A, new CameraOutputSettings(.5f, 800, 70, true, CameraClearFlags.Nothing, 3));
        Check(
            scene.CameraA.Near == .5f && scene.CameraA.Far == 800 && scene.CameraA.FieldOfView == 70 && scene.CameraA.Depth == 3,
            "targeted settings actual context"
        );
        stack.SetTemporalShaderKeywordsForTargetCamera(scene.B, true, false);
        Check(Field<bool>(Field<CameraScope>(b, "_scope"), "_taaEnabled"), "targeted keywords actual scope");
        aa = AaFor(scene.A, scene.B);
        Boundary.Reset();
        Boundary.Callback = call =>
        {
            if (call == "aa.factory")
            {
                Boundary.Callback = null;
                stack.UnregisterCamera(scene.B);
            }
        };
        Throws<InvalidOperationException>(() => stack.SetAntialiasing(aa), "bulk enumerator detects reentrant removal");
        Check(
            stack.Renderers.Count == 1 && ReferenceEquals(Field<IAntialiasing>(a, "_antialiasing"), aa.Result),
            "bulk callback partial state retained"
        );
    }

    private static void EventsAndFrames()
    {
        Scene scene = new();
        RenderStackVolumeSystem volume = new();
        RenderStack stack = scene.Stack(volume);
        Action handler = () => Boundary.Hit("changed");
        stack.CamerasChanged += handler;
        stack.CamerasChanged += handler;
        stack.CamerasChanged -= handler;
        Check(Field<Action>(stack, "m_CamerasChanged").GetInvocationList().Length == 1, "event removes one duplicate");
        stack.CamerasChanged -= handler;
        Check(Field<Action>(stack, "m_CamerasChanged") == null, "last event removal clears field");
        const int workers = 8,
            repetitions = 80;
        int invoked = 0;
        Action concurrent = () => Interlocked.Increment(ref invoked);
        Parallel.For(0, workers, _ =>
        {
            for (int i = 0; i < repetitions; i++)
                stack.CamerasChanged += concurrent;
        });
        Action collected = Field<Action>(stack, "m_CamerasChanged");
        Check(collected.GetInvocationList().Length == workers * repetitions, "CAS add retains concurrent duplicates");
        collected();
        Check(invoked == workers * repetitions, "all concurrent subscriptions invoke");
        Parallel.For(0, workers, _ =>
        {
            for (int i = 0; i < repetitions; i++)
                stack.CamerasChanged -= concurrent;
        });
        Check(Field<Action>(stack, "m_CamerasChanged") == null, "CAS remove retains concurrent updates");
        Camera.CameraCallback foreign = camera => Boundary.Hit("foreign");
        Camera.onPreCull += foreign;
        Camera.onPreRender += foreign;
        Camera.onPostRender += foreign;
        stack.SubscribeCameraEvents();
        foreach (Camera.CameraCallback callbacks in new[] { Camera.onPreCull, Camera.onPreRender, Camera.onPostRender })
        {
            Delegate[] list = callbacks.GetInvocationList();
            Check(
                list.Length == 2 && ReferenceEquals(list[0], foreign) && ReferenceEquals(list[1].Target, stack),
                "subscribe removes own first then appends after foreign"
            );
        }
        stack.SubscribeCameraEvents();
        Check(Camera.onPreCull.GetInvocationList().Length == 2, "resubscribe no duplicate");
        stack.UnsubscribeCameraEvents();
        Check(
            Camera.onPreCull == foreign && Camera.onPreRender == foreign && Camera.onPostRender == foreign,
            "unsubscribe preserves foreign"
        );
        stack.SubscribeCameraEvents();
        stack.RegisterCamera(scene.InfoA);
        Boundary.Reset();
        Camera.onPreCull(scene.CameraB);
        Ops("foreign");
        Camera.onPreCull(scene.CameraA);
        Ops("foreign", "foreign", "camera.resetProjection", "renderer.cull");
        Boundary.Reset();
        FailAt("a.presenter.render");
        Throws<Failure>(() => Camera.onPreRender(scene.CameraA), "render callback forwards exception");
        Before("foreign", "a.presenter.render");
        Boundary.Reset();
        Camera.onPostRender(scene.CameraA);
        Before("camera.resetProjection", "a.presenter.post");
        Boundary.Reset();
        stack.EarlyUpdate();
        Ops("profiler.begin:[rs] EarlyUpdate", "feature.early", "profiler.end:[rs] EarlyUpdate");
        Boundary.Reset();
        FailAt("feature.early");
        Throws<Failure>(stack.EarlyUpdate, "Early marker finally");
        Ops("profiler.begin:[rs] EarlyUpdate", "feature.early", "profiler.end:[rs] EarlyUpdate");
        Boundary.Reset();
        stack.LateUpdate();
        Ops("profiler.begin:[rs] LateUpdate", "volume.update", "feature.late", "profiler.end:[rs] LateUpdate");
        foreach (string failure in new[] { "volume.update", "feature.late" })
        {
            Boundary.Reset();
            FailAt(failure);
            Throws<Failure>(stack.LateUpdate, "Late marker finally " + failure);
            Check(Boundary.Calls.Last() == "profiler.end:[rs] LateUpdate", "Late marker disposed after failure");
            if (failure == "volume.update")
                Absent("feature.late");
        }
        Boundary.Reset();
        stack.FlushObjects();
        Ops("feature.flush");
        volume.RaiseDisposed();
        Check(stack.VolumeSystem == null, "external volume disposal clears field");
        volume.RaiseDisposed();
        Check(stack.VolumeSystem == null, "disposed callback removes itself");
        Boundary.Reset();
        stack.LateUpdate();
        Ops("profiler.begin:[rs] LateUpdate", "feature.late", "profiler.end:[rs] LateUpdate");
    }

    private static void Disposal()
    {
        Scene scene = new();
        RenderStackVolumeSystem volume = new();
        RenderStack stack = scene.Stack(volume);
        stack.RegisterCamera(scene.InfoA);
        stack.RegisterCamera(scene.InfoB);
        stack.CamerasChanged += () => Boundary.Hit("changed");
        Boundary.Reset();
        FailAt("b.presenter.dispose");
        Throws<Failure>(() => stack.UnregisterCamera(scene.B), "unregister dispose failure");
        Check(
            stack.Renderers.Count == 2 && ReferenceEquals(stack.FindRenderer(scene.B), stack.Renderers[1]),
            "failed unregister retains entry"
        );
        Absent("changed", "volume.dispose", "feature.dispose");
        scene = new();
        volume = new();
        stack = scene.Stack(volume);
        stack.RegisterCamera(scene.InfoA);
        stack.RegisterCamera(scene.InfoB);
        int events = 0;
        stack.CamerasChanged += () =>
        {
            events++;
            throw new Failure();
        };
        Boundary.Reset();
        Throws<Failure>(() => stack.UnregisterCamera(scene.B), "unregister event follows removal");
        Check(stack.Renderers.Count == 1 && stack.FindRenderer(scene.B) == null && events == 1, "unregister event failure retains removal");
        Check(Boundary.Calls.Contains("b.presenter.dispose"), "renderer disposed before event");
        scene = new();
        volume = new();
        stack = scene.Stack(volume);
        stack.RegisterCamera(scene.InfoA);
        stack.RegisterCamera(scene.InfoB);
        Camera.CameraCallback foreign = _ => { };
        Camera.onPreCull += foreign;
        stack.CamerasChanged += () => throw new Failure();
        volume.Disposed += () =>
        {
            Check(stack.VolumeSystem == null && stack.Renderers.Count == 0, "volume callback sees cleared field/registry");
            Check(Field<Action>(stack, "m_CamerasChanged") == null, "event cleared before volume callback");
        };
        Boundary.Reset();
        stack.Dispose();
        Selected(
            call => call is "a.presenter.dispose" or "b.presenter.dispose" or "volume.dispose" or "feature.dispose",
            "b.presenter.dispose",
            "a.presenter.dispose",
            "volume.dispose",
            "feature.dispose"
        );
        Check(stack.Renderers.Count == 0 && stack.VolumeSystem == null, "Dispose final registry");
        Check(
            Camera.onPreCull == foreign && Camera.onPreRender == null && Camera.onPostRender == null,
            "Dispose preserves foreign subscriptions"
        );
        Check(Field<Action>(stack, "m_CamerasChanged") == null && stack.GetFeature<Feature>() == null, "events and FeatureSet cleared");
        foreach (string failure in new[] { "b.presenter.dispose", "volume.dispose", "feature.dispose" })
        {
            scene = new();
            volume = new();
            stack = scene.Stack(volume);
            stack.RegisterCamera(scene.InfoA);
            stack.RegisterCamera(scene.InfoB);
            stack.CamerasChanged += () => throw new Exception("event must be cleared");
            Boundary.Reset();
            FailAt(failure);
            Throws<Failure>(stack.Dispose, "Dispose partial failure " + failure);
            Check(
                Field<Action>(stack, "m_CamerasChanged") == null && Camera.onPreCull == null,
                "Dispose clears event/subscriptions before fallible cleanup"
            );
            if (failure == "b.presenter.dispose")
            {
                Check(
                    stack.Renderers.Count == 2 && ReferenceEquals(stack.VolumeSystem, volume),
                    "renderer failure precedes volume field clear"
                );
                Absent("a.presenter.dispose", "volume.dispose", "feature.dispose");
            }
            else
            {
                Check(stack.Renderers.Count == 0 && stack.VolumeSystem == null, "volume field clear precedes later failure");
                if (failure == "volume.dispose")
                    Absent("feature.dispose");
            }
        }
    }

    private static void CallbackEdges()
    {
        Scene scene = new();
        RenderStack stack = new(scene.Profile);
        Check(
            ReferenceEquals(stack.Profile, scene.Profile) && stack.VolumeSystem == null,
            "one-argument constructor delegates with null volume"
        );
        Boundary.Reset();
        Throws<NullReferenceException>(() => stack.RegisterCamera(null), "null camera-info fails before settings or engine work");
        Ops();
        scene.Feature.Result = null;
        scene.EffectProfile.Result = null;
        stack.RegisterCamera(scene.InfoA);
        Check(stack.Renderers.Count == 1, "null effect factory result still publishes renderer");
        Check(Field<List<IFeatureRenderer>>(stack.Renderers[0], "_renderers").Count == 0, "actual FeatureSet skips null renderer results");
        Check(
            Field<List<IImageEffect>>(Field<ImageEffects>(stack.Renderers[0], "_imageEffects"), "_imageEffects").Count == 1,
            "effect output null retained without validation"
        );
        Throws<NullReferenceException>(() => stack.GetImageEffect<Effect>(scene.A), "null effect fails only at later lookup");

        scene = new(false, false);
        stack = scene.Stack();
        CameraOutputSettings settings = new(.75f, 900, 42, true, CameraClearFlags.Nothing, 5);
        Set(scene.Profile, "_outputSettings", new[] { Pair(scene.A, settings) });
        stack.RegisterCamera(scene.InfoA);
        Check(
            scene.CameraA.Near == .75f && scene.CameraA.Far == 900 && scene.CameraA.FieldOfView == 42 && scene.CameraA.Depth == 5,
            "matched settings flow through actual registration context"
        );
        AaSettings deadAa = AaFor(scene.A);
        deadAa.Destroyed = true;
        Set(deadAa, "_cameraPurpose", null);
        Boundary.Reset();
        Throws<NullReferenceException>(() => stack.SetAntialiasing(deadAa), "bulk AA reads purpose even on destroyed settings");
        Ops();
        UpSettings deadUp = UpFor(scene.A);
        deadUp.Destroyed = true;
        Set(deadUp, "_cameraPurpose", null);
        Throws<NullReferenceException>(() => stack.SetUpscaler(deadUp), "bulk upscaler reads purpose even on destroyed settings");
        Ops();

        Camera.CameraCallback own = (Camera.CameraCallback)
            Camera.onPreCull.GetInvocationList().Single(value => ReferenceEquals(value.Target, stack));
        Camera.onPreCull += own;
        stack.SubscribeCameraEvents();
        Check(Camera.onPreCull.GetInvocationList().Length == 2, "resubscribe removes only one preexisting duplicate before append");
        stack.UnsubscribeCameraEvents();
        Check(Camera.onPreCull.GetInvocationList().Length == 1, "unsubscribe removes one duplicate rather than all matching callbacks");

        scene = new();
        RenderStackVolumeSystem volume = new();
        stack = scene.Stack(volume);
        Boundary.Reset();
        FailAt("profiler.begin:[rs] EarlyUpdate");
        Throws<Failure>(stack.EarlyUpdate, "failed Auto acquisition has no finally scope");
        Ops("profiler.begin:[rs] EarlyUpdate");
        Boundary.Reset();
        Failure body = new(),
            cleanup = new();
        Boundary.Callback = call =>
        {
            if (call == "feature.early")
                throw body;
            if (call == "profiler.end:[rs] EarlyUpdate")
                throw cleanup;
        };
        Check(
            ReferenceEquals(Throws<Failure>(stack.EarlyUpdate, "marker cleanup replaces body exception"), cleanup),
            "finally failure propagates unchanged"
        );
        Ops("profiler.begin:[rs] EarlyUpdate", "feature.early", "profiler.end:[rs] EarlyUpdate");
        Boundary.Reset();
        Boundary.Callback = call =>
        {
            if (call == "volume.update")
                volume.RaiseDisposed();
        };
        stack.LateUpdate();
        Check(stack.VolumeSystem == null, "volume update callback can clear its stack association");
        Ops("profiler.begin:[rs] LateUpdate", "volume.update", "feature.late", "profiler.end:[rs] LateUpdate");
    }

    private static void Main()
    {
        RuntimeHelpers.RunClassConstructor(typeof(RenderStack).TypeHandle);
        RuntimeHelpers.RunClassConstructor(typeof(CameraRenderer).TypeHandle);
        Constructors();
        DefaultsAndLookup();
        Registration();
        BulkSettings();
        EventsAndFrames();
        Disposal();
        CallbackEdges();
        Console.WriteLine("RENDERSTACK_COORDINATION_OK checks=" + checks);
    }
}

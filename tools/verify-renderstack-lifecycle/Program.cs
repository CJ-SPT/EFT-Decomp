using System;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using RenderStackStructure;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using RenderStackStructure.Volumes;
using UnityEngine;
using Stack = RenderStackStructure.Core.RenderStack;

internal static class Program
{
    private static int checks;
    private static readonly FieldInfo InstanceField = typeof(RenderStackInstance).GetField(
        "_instance",
        BindingFlags.Static | BindingFlags.NonPublic
    );
    private static readonly FieldInfo ChangedField = typeof(RenderStackInstance).GetField(
        "m_Changed",
        BindingFlags.Static | BindingFlags.NonPublic
    );
    private static readonly FieldInfo StackField = Field(typeof(RenderStackBehavior), "_renderStack");
    private static readonly FieldInfo CameraField = Field(typeof(RenderStackBehavior), "_camera");
    private static readonly FieldInfo TypeField = Field(typeof(RenderStackBehavior), "_cameraType");
    private static readonly FieldInfo ProfileField = Field(typeof(RenderStackSetup), "_profile");

    private sealed class Feature : IFeature { }

    private sealed class OtherFeature : IFeature { }

    private class Effect : IImageEffect { }

    private sealed class OtherEffect : IImageEffect { }

    private sealed class Marker : Exception { }

    private sealed class DerivedBehavior : RenderStackBehavior
    {
        internal Action Init;
        internal Action Deinit;

        public override void Initialize()
        {
            Boundary.Hit("virtual.initialize");
            Init?.Invoke();
        }

        public override void Deinitialize()
        {
            Boundary.Hit("virtual.deinitialize");
            Deinit?.Invoke();
        }
    }

    private static FieldInfo Field(Type type, string name) => type.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);

    private static void Check(bool condition, string message)
    {
        checks++;
        if (!condition)
            throw new Exception(message + " calls=" + string.Join(",", Boundary.Calls));
    }

    private static void Calls(params string[] expected) =>
        Check(Boundary.Calls.SequenceEqual(expected), "ordered boundary calls: " + string.Join(",", expected));

    private static T Throws<T>(Action action)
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
        throw new Exception("Missing " + typeof(T).Name);
    }

    private static void Reset()
    {
        InstanceField.SetValue(null, null);
        ChangedField.SetValue(null, null);
        Boundary.Reset();
    }

    private static Stack NewStack()
    {
        Stack value = new(new Profile(), new RenderStackVolumeSystem());
        Boundary.Calls.Clear();
        return value;
    }

    private static void Invoke(RenderStackBehavior behavior, string name)
    {
        try
        {
            typeof(RenderStackBehavior).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(behavior, null);
        }
        catch (TargetInvocationException error)
        {
            ExceptionDispatchInfo.Capture(error.InnerException).Throw();
        }
    }

    private static void Main()
    {
        ValidateInitialize();
        ValidateStateAndDispose();
        ValidateEvents();
        ValidateForwarding();
        ValidateBehavior();
        Reset();
        Console.WriteLine("RENDERSTACK_LIFECYCLE_OK checks=" + checks);
    }

    private static void ValidateInitialize()
    {
        Reset();
        Check(
            !RenderStackInstance.IsInitialized && RenderStackInstance.Instance == null && RenderStackInstance.VolumeSystem == null,
            "initial nullable properties"
        );
        Stack old = NewStack();
        InstanceField.SetValue(null, old);
        Check(
            Throws<InvalidOperationException>(() => RenderStackInstance.Initialize(null, null)).Message
                == "RenderStackInstance is already initialized",
            "already initialized precedence"
        );
        Check(ReferenceEquals(RenderStackInstance.Instance, old), "already initialized leaves old");
        Calls();
        Reset();
        foreach (
            Profile profile in new[]
            {
                null,
                new Profile { Alive = false },
            }
        )
        {
            Check(
                Throws<ArgumentNullException>(() => RenderStackInstance.Initialize(profile, null)).ParamName == "profile",
                "profile liveness before volume"
            );
            Calls();
        }
        Profile good = new();
        Check(
            Throws<ArgumentNullException>(() => RenderStackInstance.Initialize(good, null)).ParamName == "volumeSystem",
            "volume null name"
        );
        Calls();
        RenderStackVolumeSystem system = new();
        RenderStackVolume first = new("first"),
            second = new("second") { Alive = false };
        Boundary.Scene = new[] { first, second };
        bool notified = false;
        RenderStackInstance.Changed += () =>
        {
            notified = true;
            Check(RenderStackInstance.IsInitialized, "published before initialization notification");
            Boundary.Hit("changed");
        };
        Boundary.Hook = operation =>
        {
            if (operation is "stack.ctor" or "volume.register:first" or "volume.register:second" or "volume.update")
                Check(!RenderStackInstance.IsInitialized, "not published during preparation");
        };
        RenderStackInstance.Initialize(good, system);
        Calls("scene.find:Exclude:InstanceID", "stack.ctor", "volume.register:first", "volume.register:second", "volume.update", "changed");
        Check(
            notified && ReferenceEquals(RenderStackInstance.Instance, Boundary.LastConstructed),
            "initialization publishes constructed object"
        );
        Check(
            ReferenceEquals(RenderStackInstance.VolumeSystem, system)
                && ReferenceEquals(first.LastSystem, system)
                && ReferenceEquals(second.LastSystem, system),
            "same volume system and dead volume still raw registered"
        );
        Check(Boundary.LastConstructed.Disposals == 0, "no success cleanup");
        foreach (
            string fail in new[]
            {
                "scene.find:Exclude:InstanceID",
                "stack.ctor",
                "volume.register:first",
                "volume.register:second",
                "volume.update",
            }
        )
        {
            Reset();
            Marker marker = new();
            Boundary.Scene = new[] { first, second };
            RenderStackInstance.Changed += () => Boundary.Hit("changed");
            Boundary.Hook = operation =>
            {
                if (operation == fail)
                    throw marker;
            };
            Check(
                ReferenceEquals(Throws<Marker>(() => RenderStackInstance.Initialize(good, system)), marker),
                "preserve initialization exception identity"
            );
            Check(!RenderStackInstance.IsInitialized && !Boundary.Calls.Contains("changed"), "failure never publishes/notifies");
            bool constructed = fail != "scene.find:Exclude:InstanceID";
            bool guarded = fail is not ("scene.find:Exclude:InstanceID" or "stack.ctor");
            Check((Boundary.LastConstructed != null) == constructed, "scene before ctor");
            Check((Boundary.LastConstructed?.Disposals ?? 0) == (guarded ? 1 : 0), "only register/update are guarded");
            if (guarded)
                Check(Boundary.Calls.Last() == "stack.dispose", "cleanup is last");
        }
        foreach (bool nullArray in new[] { false, true })
        {
            Reset();
            Boundary.Scene = nullArray ? null : new RenderStackVolume[] { null };
            Throws<NullReferenceException>(() => RenderStackInstance.Initialize(good, system));
            Check(Boundary.LastConstructed.Disposals == 1 && !RenderStackInstance.IsInitialized, "null array/item inside cleanup region");
        }
        Reset();
        Marker cleanup = new();
        Boundary.Hook = operation =>
        {
            if (operation == "volume.update")
                throw new InvalidOperationException();
            if (operation == "stack.dispose")
                throw cleanup;
        };
        Check(
            ReferenceEquals(Throws<Marker>(() => RenderStackInstance.Initialize(good, system)), cleanup),
            "cleanup failure replaces original"
        );
        Check(!RenderStackInstance.IsInitialized, "cleanup failure leaves global empty");
        Reset();
        Marker logged = new();
        RenderStackInstance.Changed += () => throw logged;
        RenderStackInstance.Initialize(good, system);
        Check(
            RenderStackInstance.IsInitialized && ReferenceEquals(Debug.Errors.Single(), logged),
            "notification exception logged after publication"
        );
        Reset();
        Marker logger = new();
        RenderStackInstance.Changed += () => throw new Exception();
        Boundary.Hook = operation =>
        {
            if (operation == "debug.exception")
                throw logger;
        };
        Check(ReferenceEquals(Throws<Marker>(() => RenderStackInstance.Initialize(good, system)), logger), "logger failure propagates");
        Check(
            RenderStackInstance.IsInitialized && Boundary.LastConstructed.Disposals == 0,
            "postpublication logger failure does not clean new stack"
        );
    }

    private static void ValidateStateAndDispose()
    {
        Reset();
        Check(RenderStackInstance.RecordState() == null, "record null");
        RenderStackInstance.RestoreState(null);
        RenderStackInstance.Dispose();
        Calls();
        Stack old = NewStack();
        RenderStackInstance.Changed += () => Boundary.Hit("changed");
        Boundary.Hook = operation =>
        {
            if (operation == "stack.subscribe")
                Check(ReferenceEquals(RenderStackInstance.Instance, old), "restore publishes before subscribe");
            if (operation == "stack.unsubscribe")
                Check(!RenderStackInstance.IsInitialized, "record clears before unsubscribe");
        };
        RenderStackInstance.RestoreState(old);
        Check(ReferenceEquals(RenderStackInstance.RecordState(), old), "record returns captured stack");
        Calls("stack.subscribe", "stack.unsubscribe");
        Check(old.Disposals == 0, "record never disposes");
        foreach (string fail in new[] { "stack.subscribe", "stack.unsubscribe" })
        {
            Reset();
            old = NewStack();
            Marker marker = new();
            Boundary.Hook = operation =>
            {
                if (operation == fail)
                    throw marker;
            };
            if (fail == "stack.subscribe")
            {
                Check(ReferenceEquals(Throws<Marker>(() => RenderStackInstance.RestoreState(old)), marker), "subscribe exception identity");
                Check(ReferenceEquals(RenderStackInstance.Instance, old), "restore failure retains publication");
            }
            else
            {
                InstanceField.SetValue(null, old);
                Check(ReferenceEquals(Throws<Marker>(() => RenderStackInstance.RecordState()), marker), "unsubscribe exception identity");
                Check(!RenderStackInstance.IsInitialized, "record failure remains empty");
            }
        }
        Reset();
        old = NewStack();
        Stack replacement = NewStack();
        InstanceField.SetValue(null, old);
        RenderStackInstance.Changed += () =>
        {
            Check(!RenderStackInstance.IsInitialized && old.Disposals == 0, "dispose notification after clear and before cleanup");
            Boundary.Hit("changed");
            RenderStackInstance.RestoreState(replacement);
        };
        RenderStackInstance.Dispose();
        Calls("changed", "stack.subscribe", "stack.dispose");
        Check(
            ReferenceEquals(RenderStackInstance.Instance, replacement) && old.Disposals == 1 && replacement.Disposals == 0,
            "dispose captured old after reentrant replacement"
        );
        foreach (bool failLogger in new[] { false, true })
        {
            Reset();
            old = NewStack();
            InstanceField.SetValue(null, old);
            Marker callback = new(),
                logger = new();
            RenderStackInstance.Changed += () => throw callback;
            RenderStackInstance.Changed += () => Boundary.Hit("unreachable.callback");
            Boundary.Hook = operation =>
            {
                if (failLogger && operation == "debug.exception")
                    throw logger;
            };
            if (failLogger)
                Check(ReferenceEquals(Throws<Marker>(RenderStackInstance.Dispose), logger), "dispose logger exception identity");
            else
                RenderStackInstance.Dispose();
            Calls("debug.exception", "stack.dispose");
            Check(
                ReferenceEquals(Debug.Errors.Single(), callback) && old.Disposals == 1 && !RenderStackInstance.IsInitialized,
                "callback failure cleanup/logging"
            );
        }
        Reset();
        old = NewStack();
        InstanceField.SetValue(null, old);
        Marker disposeError = new();
        RenderStackInstance.Changed += () => Boundary.Hit("changed");
        Boundary.Hook = operation =>
        {
            if (operation == "stack.dispose")
                throw disposeError;
        };
        Check(ReferenceEquals(Throws<Marker>(RenderStackInstance.Dispose), disposeError), "dispose failure propagates once");
        Check(old.Disposals == 1 && !RenderStackInstance.IsInitialized, "dispose failure does not retry");
        Calls("changed", "stack.dispose");
        RenderStackInstance.Dispose();
        Check(old.Disposals == 1, "second dispose sees null");
    }

    private static void ValidateEvents()
    {
        Reset();
        Action first = () => Boundary.Hit("first"),
            second = () => Boundary.Hit("second");
        RenderStackInstance.Changed += null;
        RenderStackInstance.Changed -= null;
        RenderStackInstance.Changed += first;
        RenderStackInstance.Changed += second;
        RenderStackInstance.Changed += first;
        RenderStackInstance.Changed -= first;
        Check(((Action)ChangedField.GetValue(null)).GetInvocationList().Length == 2, "remove last duplicate");
        InstanceField.SetValue(null, NewStack());
        RenderStackInstance.Dispose();
        Calls("first", "second", "stack.dispose");
        Boundary.Calls.Clear();
        InstanceField.SetValue(null, NewStack());
        RenderStackInstance.Dispose();
        Calls("first", "second", "stack.dispose");
        RenderStackInstance.Changed -= first;
        RenderStackInstance.Changed -= second;
        Check(ChangedField.GetValue(null) == null, "subscriptions survive dispose and remove to null");
        Reset();
        Action removeSelf = null;
        removeSelf = () =>
        {
            Boundary.Hit("self");
            RenderStackInstance.Changed -= removeSelf;
            RenderStackInstance.Changed += second;
        };
        RenderStackInstance.Changed += removeSelf;
        RenderStackInstance.Changed += first;
        InstanceField.SetValue(null, NewStack());
        RenderStackInstance.Dispose();
        Calls("self", "first", "stack.dispose");
        Boundary.Calls.Clear();
        InstanceField.SetValue(null, NewStack());
        RenderStackInstance.Dispose();
        Calls("first", "second", "stack.dispose");
        Reset();
        Action[] handlers = Enumerable.Range(0, 64).Select(index => (Action)(() => Boundary.Hit("handler:" + index))).ToArray();
        Parallel.For(0, handlers.Length, index => RenderStackInstance.Changed += handlers[index]);
        Delegate[] entries = ((Action)ChangedField.GetValue(null)).GetInvocationList();
        foreach (Action handler in handlers)
            Check(entries.Count(entry => ReferenceEquals(entry, handler)) == 1, "concurrent add preserves distinct delegate identity");
        Parallel.For(0, handlers.Length, index => RenderStackInstance.Changed -= handlers[index]);
        Check(ChangedField.GetValue(null) == null, "concurrent removes clear all");
    }

    private static void ValidateForwarding()
    {
        Reset();
        CameraType type = new() { Alive = false };
        AntialiasingSettings aa = new();
        UpscalerSettings up = new();
        Check(RenderStackInstance.FindRenderer(type) == null && RenderStackInstance.GetFeature<Feature>() == null, "null instance lookups");
        Check(
            RenderStackInstance.GetImageEffect<Effect>(type) == null && RenderStackInstance.GetImageEffect(type, null) == null,
            "null effect lookups"
        );
        RenderStackInstance.EarlyUpdate();
        RenderStackInstance.LateUpdate();
        RenderStackInstance.SetAntialiasing(aa);
        RenderStackInstance.SetUpscaler(up);
        RenderStackInstance.SetAntialiasingForTargetCamera(type, aa);
        RenderStackInstance.SetUpscalerForTargetCamera(type, up);
        RenderStackInstance.SetTemporalShaderKeywordsForTargetCamera(type, true, false);
        RenderStackInstance.RegisterCamera(null);
        RenderStackInstance.UnregisterCamera(type);
        Calls();
        Stack stack = NewStack();
        InstanceField.SetValue(null, stack);
        stack.Renderer = new();
        stack.Feature = new Feature();
        stack.Effect = new Effect();
        Check(
            ReferenceEquals(RenderStackInstance.FindRenderer(type), stack.Renderer) && ReferenceEquals(stack.LastType, type),
            "renderer identity"
        );
        Check(
            ReferenceEquals(RenderStackInstance.GetFeature<Feature>(), stack.Feature)
                && RenderStackInstance.GetFeature<OtherFeature>() == null,
            "generic feature forwarding"
        );
        Check(ReferenceEquals(RenderStackInstance.GetImageEffect<Effect>(type), stack.Effect), "generic effect forwarding");
        Throws<InvalidCastException>(() => RenderStackInstance.GetImageEffect<OtherEffect>(type));
        Check(
            ReferenceEquals(RenderStackInstance.GetImageEffect(type, typeof(Effect)), stack.Effect)
                && stack.LastEffectType == typeof(Effect),
            "runtime type forwarding"
        );
        RenderStackInstance.SetAntialiasing(aa);
        Check(ReferenceEquals(stack.LastAntialiasing, aa), "aa identity");
        RenderStackInstance.SetUpscaler(up);
        Check(ReferenceEquals(stack.LastUpscaler, up), "upscaler identity");
        RenderStackInstance.SetAntialiasingForTargetCamera(type, null);
        Check(stack.LastAntialiasing == null && ReferenceEquals(stack.LastType, type), "target null aa forwarded");
        RenderStackInstance.SetUpscalerForTargetCamera(null, null);
        Check(stack.LastUpscaler == null && stack.LastType == null, "target null up forwarded");
        foreach (bool taa in new[] { false, true })
        foreach (bool dlss in new[] { false, true })
        {
            RenderStackInstance.SetTemporalShaderKeywordsForTargetCamera(type, taa, dlss);
            Check(stack.LastTaa == taa && stack.LastDlss == dlss && ReferenceEquals(stack.LastType, type), "temporal bits forwarded");
        }
        Boundary.Calls.Clear();
        RenderStackInstance.EarlyUpdate();
        RenderStackInstance.LateUpdate();
        Calls("stack.early", "stack.late");
        foreach (bool removed in new[] { false, true })
        {
            Boundary.Calls.Clear();
            stack.UnregisterResult = removed;
            ChangedField.SetValue(null, (Action)(() => Boundary.Hit("changed")));
            RenderStackInstance.UnregisterCamera(type);
            Calls(removed ? new[] { "stack.unregister", "changed" } : new[] { "stack.unregister" });
        }
        Boundary.Calls.Clear();
        Boundary.Hook = operation =>
        {
            if (operation == "stack.register")
                InstanceField.SetValue(null, null);
        };
        RenderStackInstance.RegisterCamera(null);
        Calls("stack.register", "changed");
        Check(stack.LastCameraInfo == null && !RenderStackInstance.IsInitialized, "register snapshot and no postcall global reread");
        foreach (string operation in new[] { "stack.register", "stack.unregister" })
        {
            Boundary.Calls.Clear();
            InstanceField.SetValue(null, stack);
            Marker marker = new();
            Boundary.Hook = call =>
            {
                if (call == operation)
                    throw marker;
            };
            Check(
                ReferenceEquals(
                    Throws<Marker>(() =>
                    {
                        if (operation == "stack.register")
                            RenderStackInstance.RegisterCamera(null);
                        else
                            RenderStackInstance.UnregisterCamera(type);
                    }),
                    marker
                ),
                "forward failure identity"
            );
            Calls(operation);
        }
    }

    private static void ValidateBehavior()
    {
        Reset();
        RenderStackBehavior behavior = new();
        Check(
            behavior.Profile == null && behavior.GetFeature<Feature>() == null && behavior.GetImageEffect<Effect>() == null,
            "setup leaf and default behavior"
        );
        Invoke(behavior, "Update");
        Invoke(behavior, "LateUpdate");
        behavior.Deinitialize();
        Calls();
        Profile profile = new();
        ProfileField.SetValue(behavior, profile);
        behavior.Initialize();
        Stack stack = (Stack)StackField.GetValue(behavior);
        Check(ReferenceEquals(stack.Profile, profile) && stack.VolumeSystem == null, "behavior primary constructor args");
        Check(
            Throws<InvalidOperationException>(behavior.Initialize).Message == "RenderStackBehavior is already initialized",
            "behavior double initialize"
        );
        stack.Feature = new Feature();
        stack.Effect = new Effect();
        CameraType type = new() { Alive = false };
        TypeField.SetValue(behavior, type);
        Check(
            ReferenceEquals(behavior.GetFeature<Feature>(), stack.Feature)
                && ReferenceEquals(behavior.GetImageEffect<Effect>(), stack.Effect)
                && ReferenceEquals(stack.LastType, type),
            "behavior generic getters"
        );
        Boundary.Calls.Clear();
        Invoke(behavior, "Update");
        Invoke(behavior, "LateUpdate");
        Calls("stack.early", "stack.late");
        Boundary.Calls.Clear();
        Boundary.Hook = operation =>
        {
            if (operation == "stack.dispose")
                Check(StackField.GetValue(behavior) == null, "deinitialize clears before dispose");
        };
        behavior.Deinitialize();
        Calls("stack.dispose");
        Check(stack.Disposals == 1 && StackField.GetValue(behavior) == null, "behavior cleanup");
        behavior.Deinitialize();
        Check(stack.Disposals == 1, "behavior repeated cleanup no-op");
        Reset();
        behavior = new();
        Marker ctor = new();
        Boundary.Hook = operation =>
        {
            if (operation == "stack.ctor")
                throw ctor;
        };
        Check(
            ReferenceEquals(Throws<Marker>(behavior.Initialize), ctor) && StackField.GetValue(behavior) == null,
            "failed behavior ctor never publishes"
        );
        Reset();
        behavior = new();
        stack = NewStack();
        StackField.SetValue(behavior, stack);
        Marker dispose = new();
        Boundary.Hook = operation =>
        {
            if (operation == "stack.dispose")
                throw dispose;
        };
        Check(
            ReferenceEquals(Throws<Marker>(behavior.Deinitialize), dispose) && StackField.GetValue(behavior) == null,
            "failed behavior disposal remains cleared"
        );
        Reset();
        DerivedBehavior derived = new();
        Camera original = new(),
            replacement =
                new()
                {
                    Alive = false,
                    pixelWidth = 41,
                    pixelHeight = 13,
                };
        CameraType initialType = new(),
            replacementType = new();
        Stack active = NewStack();
        CameraField.SetValue(derived, original);
        TypeField.SetValue(derived, initialType);
        derived.Init = () =>
        {
            StackField.SetValue(derived, active);
            CameraField.SetValue(derived, replacement);
            TypeField.SetValue(derived, replacementType);
        };
        Invoke(derived, "Awake");
        Calls("virtual.initialize", "stack.register");
        CameraInfo info = active.LastCameraInfo;
        Check(
            ReferenceEquals(info.Camera, replacement)
                && ReferenceEquals(info.CameraType, replacementType)
                && info.Presenter is EmptyPresenter,
            "awake reads camera/type after virtual initialize"
        );
        Check(info.Presenter.ScreenSize.x == 41 && info.Presenter.ScreenSize.y == 13, "actual EmptyPresenter shares captured camera");
        Check(
            ReferenceEquals(Field(typeof(EmptyPresenter), "_camera").GetValue(info.Presenter), replacement),
            "actual presenter raw destroyed camera identity"
        );
        Boundary.Calls.Clear();
        derived.Deinit = () => Boundary.Hit("derived.cleanup");
        Invoke(derived, "OnDestroy");
        Calls("virtual.deinitialize", "derived.cleanup");
        Reset();
        derived = new();
        active = NewStack();
        derived.Init = () => StackField.SetValue(derived, active);
        Invoke(derived, "Awake");
        Check(
            active.LastCameraInfo.Camera == null
                && active.LastCameraInfo.CameraType == null
                && active.LastCameraInfo.Presenter is EmptyPresenter,
            "awake null serialized references retained"
        );
        Throws<NullReferenceException>(() => _ = active.LastCameraInfo.Presenter.ScreenSize);
        Reset();
        derived = new();
        Throws<NullReferenceException>(() => Invoke(derived, "Awake"));
        Calls("virtual.initialize");
        Reset();
        derived = new();
        Marker init = new();
        derived.Init = () => throw init;
        Check(ReferenceEquals(Throws<Marker>(() => Invoke(derived, "Awake")), init), "virtual initialize failure short circuits Awake");
        Calls("virtual.initialize");
    }
}

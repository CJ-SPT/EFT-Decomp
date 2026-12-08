// Connected actual-source startup, camera and object/observer lifecycle checks.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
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

    private static void Check(bool condition, string name)
    {
        checks++;
        if (!condition)
            throw new Exception(name + " calls=" + string.Join(",", Boundary.Calls));
    }

    private static void Throws<T>(Action action, string name)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T)
        {
            checks++;
            return;
        }
        throw new Exception("Missing " + typeof(T).Name + ": " + name);
    }

    private static void Set(object target, string field, object value)
    {
        for (Type type = target.GetType(); type != null; type = type.BaseType)
        {
            FieldInfo info = type.GetField(
                field,
                BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.DeclaredOnly
            );
            if (info != null)
            {
                info.SetValue(target, value);
                return;
            }
        }
        throw new Exception("No field " + field);
    }

    private static void Call(object target, string method)
    {
        try
        {
            target.GetType().GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, null);
        }
        catch (TargetInvocationException e) when (e.InnerException != null)
        {
            ExceptionDispatchInfo.Capture(e.InnerException).Throw();
        }
    }

    private static void Reset()
    {
        Boundary.Callback = null;
        RenderStackInstance.Dispose();
        typeof(RenderStackInstance).GetField("m_Changed", BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, null);
        Camera.onPreCull = null;
        Camera.onPreRender = null;
        Camera.onPostRender = null;
        Boundary.Reset();
        Debug.Errors.Clear();
        Application.Playing = true;
        IntegrationBoundary.Find = type => Array.CreateInstance(type, 0);
    }

    private static void Before(string a, string b) =>
        Check(Boundary.Calls.IndexOf(a) >= 0 && Boundary.Calls.IndexOf(a) < Boundary.Calls.IndexOf(b), a + " before " + b);

    private sealed class Item : RenderStackObject<Item, Host>
    {
        internal readonly string Id;

        internal Item(string id)
        {
            Id = id;
        }

        internal Host CurrentHost => Host;

        internal void Enable() => OnEnable();

        internal void Disable() => OnDisable();
    }

    private sealed class Renderer : IFeatureRenderer
    {
        public DepthTextureMode DepthTextureMode => DepthTextureMode.None;

        public void Cull() => Boundary.Hit("host.cull");

        public void Render() => Boundary.Hit("host.render");

        public void NotifySizeChanged() => Boundary.Hit("host.size");

        public void Dispose() => Boundary.Hit("host.renderer.dispose");
    }

    private sealed class Host : IRenderStackObjectHost<Item>
    {
        internal readonly List<Item> Registered = new();
        internal readonly VolumeValue<int> Value = new(7, (ref int value) => { });
        internal RenderStack Stack;

        public void Initialize(IFeatureSet features, ICameraRegistry registry)
        {
            Stack = (RenderStack)registry;
            Boundary.Hit("host.initialize");
        }

        public void Register(Item item)
        {
            Boundary.Hit("host.register:" + (item?.Id ?? "null"));
            Registered.Add(item);
        }

        public void Unregister(Item item)
        {
            Boundary.Hit("host.unregister:" + item.Id);
            Registered.Remove(item);
        }

        public void Changed(Item item) => Boundary.Hit("host.changed:" + item.Id);

        public void Flush()
        {
            Boundary.Hit("host.flush");
            Registered.Clear();
        }

        public IFeatureRenderer CreateRenderer(FeatureContext context)
        {
            Boundary.Hit("host.renderer");
            return new Renderer();
        }

        public void EarlyUpdate() => Boundary.Hit("host.early");

        public void LateUpdate() => Boundary.Hit("host.late");

        public void Dispose() => Boundary.Hit("host.dispose");
    }

    private sealed class FeatureProfile : FeatureProfileBase
    {
        internal readonly Host Host;

        internal FeatureProfile(Host host)
        {
            Host = host;
        }

        public override IFeature Create()
        {
            Boundary.Hit("host.factory");
            return Host;
        }
    }

    private sealed class Scene
    {
        internal readonly Host Host = new();
        internal readonly Profile Profile = new();
        internal readonly CameraType A = new(),
            B = new();
        internal readonly Camera CameraA = new(),
            CameraB = new();
        internal readonly Item First = new("first"),
            Second = new("second");
        internal readonly RenderStackVolume One = new("one"),
            Two = new("two");
        internal readonly RenderStackVolumeSystem Volume = new();

        internal Scene()
        {
            FeatureProfile feature = new(Host);
            Set(feature, "_cameraPurpose", new CameraPurpose(new[] { A, B }));
            Profile.SetFeatures(new[] { feature });
            Profile.SetEffects(Array.Empty<ImageEffectProfileBase>());
            Set(Profile, "_outputSettings", Array.Empty<CameraOutputSettingsPair>());
            InjectionPoint point = new();
            Set(Profile, "_imageEffectsPoint", point);
            Set(
                Profile,
                "_orderProfile",
                RenderOrderProfile.Create<RenderOrderProfile>(new[] { new InjectionEventData(CameraEvent.BeforeGBuffer, new[] { point }) })
            );
            CameraA.name = "A";
            CameraB.name = "B";
            IntegrationBoundary.Find = type =>
                type == typeof(RenderStackVolume) ? new[] { One, Two }
                : type == typeof(Item) ? new[] { First, Second, null }
                : Array.CreateInstance(type, 0);
            Boundary.Reset();
        }

        internal CameraInfo InfoA => new(CameraA, A, new EmptyPresenter(CameraA));
        internal CameraInfo InfoB => new(CameraB, B, new EmptyPresenter(CameraB));
    }

    private static void StartupObjects()
    {
        Reset();
        Scene scene = new();
        Check(scene.First.CurrentHost == null, "object has no host before publication");
        scene.First.Enable();
        scene.First.Refresh();
        scene.First.Disable();
        Check(!Boundary.Calls.Any(c => c.StartsWith("host.")), "prepublication callbacks no-op");
        List<int> values = new();
        using VolumeValueObserver<int> observer = new(stack =>
        {
            Boundary.Hit("observer.select");
            return stack.GetFeature<Host>().Value;
        });
        observer.CurrentChanged += value =>
        {
            Boundary.Hit("observer.value:" + value);
            values.Add(value);
        };
        Check(observer.Value == null, "observer starts unbound");
        bool unpublished = true;
        Boundary.Callback = operation =>
        {
            if (operation.StartsWith("volume.register:") || operation == "volume.update" || operation == "host.initialize")
                unpublished &= !RenderStackInstance.IsInitialized;
        };
        Action changed = () => Boundary.Hit("global.changed");
        RenderStackInstance.Changed += changed;
        RenderStackInstance.Initialize(scene.Profile, scene.Volume);
        Boundary.Callback = null;
        Check(unpublished, "construction collection and volume update precede static publication");
        Check(RenderStackInstance.IsInitialized, "initialized");
        Check(ReferenceEquals(RenderStackInstance.Instance, scene.Host.Stack), "actual feature registry is actual static stack");
        Check(
            ReferenceEquals(scene.One.LastSystem, scene.Volume) && ReferenceEquals(scene.Two.LastSystem, scene.Volume),
            "scene volumes registered"
        );
        Check(ReferenceEquals(scene.Volume.Stack, RenderStackInstance.Instance), "actual stack attaches volume fixture");
        Check(
            scene.Host.Registered.SequenceEqual(new[] { scene.First, scene.Second, null }),
            "actual default host dispatch collects exact array including null"
        );
        Check(
            ReferenceEquals(observer.Value, scene.Host.Value) && values.SequenceEqual(new[] { 7 }),
            "Initialize Changed selects and forwards actual value"
        );
        Before("host.initialize", "scene.find:Item");
        Before("scene.find:Item", "volume.attach");
        Before("volume.register:one", "volume.register:two");
        Before("volume.register:two", "volume.update");
        Before("volume.update", "observer.select");
        Before("observer.value:7", "global.changed");
        Check(
            ReferenceEquals(scene.First.CurrentHost, scene.Host) && ReferenceEquals(RenderStackInstance.GetFeature<Host>(), scene.Host),
            "actual host lookup through root FeatureSet"
        );
        Boundary.Calls.Clear();
        scene.First.Refresh();
        scene.First.Disable();
        scene.First.Enable();
        Check(
            Boundary.Calls.SequenceEqual(new[] { "host.changed:first", "host.unregister:first", "host.register:first" }),
            "object lifecycle reaches actual host after publication"
        );
        scene.First.enabled = false;
        scene.First.gameObject.activeInHierarchy = false;
        Check(!scene.First.IsEnabled, "actual object enabled gate");
        scene.First.Refresh();
        Check(Boundary.Calls.Last() == "host.changed:first", "Refresh itself has no enabled filter");
        scene.Host.Value.Baseline = 9;
        Check(values.SequenceEqual(new[] { 7, 9 }), "actual VolumeValue forwards changed baseline");
        RenderStackInstance.Instance.FlushObjects();
        Check(scene.Host.Registered.Count == 0 && Boundary.Calls.Last() == "host.flush", "root flush invokes actual host interface");
        RenderStackInstance.EarlyUpdate();
        RenderStackInstance.LateUpdate();
        Check(
            Boundary.Calls.Contains("host.early") && Boundary.Calls.Contains("host.late"),
            "static frame forwarding to actual FeatureSet"
        );
        Boundary.Calls.Clear();
        RenderStackInstance.Dispose();
        Check(!RenderStackInstance.IsInitialized && observer.Value == null, "Dispose notifies observer after clearing instance");
        Check(Boundary.Calls.Contains("volume.dispose") && Boundary.Calls.Contains("host.dispose"), "captured actual stack cleanup");
        Check(Camera.onPreCull == null && Camera.onPreRender == null && Camera.onPostRender == null, "camera callbacks detached");
        scene.Host.Value.Baseline = 10;
        Check(values.Count == 2, "old value detached after disposal");
        scene.First.Enable();
        Check(scene.First.CurrentHost == null, "object lookup after dispose");
        RenderStackInstance.Changed -= changed;
    }

    private static void CamerasAndRecord()
    {
        Reset();
        Scene scene = new();
        List<float> values = new();
        using VolumeValueObserver<float> observer = new(stack => stack.FindRenderer(scene.A)?.Fov);
        observer.CurrentChanged += values.Add;
        RenderStackInstance.Initialize(scene.Profile, scene.Volume);
        Check(observer.Value == null, "camera observer waits for camera");
        RenderStackInstance.RegisterCamera(scene.InfoA);
        CameraRenderer renderer = RenderStackInstance.FindRenderer(scene.A);
        Check(renderer != null && ReferenceEquals(observer.Value, renderer.Fov), "camera registration binds actual renderer Fov");
        Check(values.SequenceEqual(new[] { 90f }), "CamerasChanged and static Changed do not duplicate initial notification");
        renderer.Fov.Baseline = 45f;
        Check(
            scene.CameraA.FieldOfView == 45f && values.SequenceEqual(new[] { 90f, 45f }),
            "actual Fov applies engine setter then observer"
        );
        Boundary.Calls.Clear();
        Camera.onPreCull?.Invoke(scene.CameraA);
        Camera.onPreRender?.Invoke(scene.CameraA);
        Camera.onPostRender?.Invoke(scene.CameraA);
        Check(
            Boundary.Calls.Contains("host.cull") && Boundary.Calls.Contains("host.render"),
            "actual engine callbacks drive renderer and feature"
        );
        Check(Boundary.Calls.Contains("buffer.data"), "actual camera constant buffer reaches controlled GPU boundary");
        RenderStack saved = RenderStackInstance.RecordState();
        Check(
            ReferenceEquals(saved, scene.Host.Stack) && !RenderStackInstance.IsInitialized,
            "Record captures then clears actual instance"
        );
        Check(
            Camera.onPreCull == null && Camera.onPreRender == null && Camera.onPostRender == null,
            "Record detaches actual camera callbacks"
        );
        Check(ReferenceEquals(observer.Value, renderer.Fov), "Record has no Changed notification");
        renderer.Fov.Baseline = 46f;
        Check(observer.Value == null && values.Count == 2, "old-frame current event triggers actual observer refresh and detach");
        RenderStackInstance.RestoreState(saved);
        Check(
            ReferenceEquals(RenderStackInstance.Instance, saved) && Camera.onPreCull != null,
            "Restore publishes and resubscribes actual root"
        );
        Check(observer.Value == null, "Restore has no Changed notification");
        RenderStackInstance.RegisterCamera(scene.InfoB);
        Check(
            ReferenceEquals(observer.Value, renderer.Fov) && values.SequenceEqual(new[] { 90f, 45f, 46f }),
            "next camera change rebinds observer after restore"
        );
        Check(saved.Renderers.Count == 2, "both actual renderers published");
        RenderStackInstance.UnregisterCamera(scene.B);
        Check(saved.Renderers.Count == 1 && values.Count == 3, "unrelated camera removal retains selected value");
        RenderStackInstance.UnregisterCamera(scene.A);
        Check(observer.Value == null && saved.Renderers.Count == 0, "selected camera removal detaches observer");
        RenderStackInstance.Dispose();
        Check(!RenderStackInstance.IsInitialized && Camera.onPreCull == null, "record restore final cleanup");
    }

    private static void Failures()
    {
        Reset();
        Scene scene = new();
        using VolumeValueObserver<int> observer = new(stack => stack.GetFeature<Host>().Value);
        int changed = 0;
        Action notify = () => changed++;
        RenderStackInstance.Changed += notify;
        Boundary.Callback = operation =>
        {
            if (operation == "volume.register:one")
                throw new Failure();
        };
        Throws<Failure>(() => RenderStackInstance.Initialize(scene.Profile, scene.Volume), "volume register failure");
        Boundary.Callback = null;
        Check(!RenderStackInstance.IsInitialized && observer.Value == null && changed == 0, "failed startup never publishes or notifies");
        Check(
            Boundary.Calls.Contains("volume.dispose") && Boundary.Calls.Contains("host.dispose"),
            "actual startup catch disposes actual stack"
        );
        Check(
            !Boundary.Calls.Contains("volume.register:two") && !Boundary.Calls.Contains("volume.update"),
            "failed volume stops registration and update"
        );
        Check(Camera.onPreCull == null, "failed startup cleanup unsubscribes");
        RenderStackInstance.Changed -= notify;
        Reset();
        scene = new();
        bool fail = true;
        int later = 0;
        using VolumeValueObserver<int> failing = new(stack => stack.GetFeature<Host>().Value);
        failing.CurrentChanged += value =>
        {
            if (fail)
                throw new Failure();
        };
        Action after = () => later++;
        RenderStackInstance.Changed += after;
        RenderStackInstance.Initialize(scene.Profile, scene.Volume);
        Check(
            RenderStackInstance.IsInitialized && ReferenceEquals(failing.Value, scene.Host.Value),
            "observer notification failure preserves published instance and binding"
        );
        Check(
            Debug.Errors.Count == 1 && Debug.Errors[0] is Failure && later == 0,
            "actual Instance catches first observer failure and skips later multicast listener"
        );
        fail = false;
        scene.Host.Value.Baseline = 8;
        Check(failing.Value.Current == 8, "subscription survives initial callback failure");
        RenderStackInstance.Dispose();
        Check(later == 1 && failing.Value == null, "later disposal notification proceeds");
        RenderStackInstance.Changed -= after;
        Reset();
        scene = new();
        bool getterFails = true;
        using VolumeValueObserver<int> retry = new(stack => getterFails ? throw new Failure() : stack.GetFeature<Host>().Value);
        RenderStackInstance.Initialize(scene.Profile, scene.Volume);
        Check(retry.Value == null && Debug.Errors.Count == 1, "actual Changed catches getter failure without partial observer binding");
        getterFails = false;
        RenderStackInstance.RegisterCamera(scene.InfoA);
        Check(ReferenceEquals(retry.Value, scene.Host.Value), "subsequent actual camera Changed retries failed getter");
        RenderStackInstance.Dispose();
    }

    private static void BehaviorSetup()
    {
        Reset();
        Scene scene = new();
        RenderStackBehavior behavior = new();
        Set(behavior, "_profile", scene.Profile);
        Set(behavior, "_camera", scene.CameraA);
        Set(behavior, "_cameraType", scene.A);
        Check(ReferenceEquals(behavior.Profile, scene.Profile), "actual setup serialized profile");
        Call(behavior, "Awake");
        Check(ReferenceEquals(behavior.GetFeature<Host>(), scene.Host), "actual behavior initializes root and feature");
        Check(
            scene.Host.Stack.Renderers.Count == 1 && scene.Host.Stack.VolumeSystem == null,
            "actual Awake registers camera with optional volume system null"
        );
        Check(
            !RenderStackInstance.IsInitialized && scene.First.CurrentHost == null,
            "behavior private stack does not publish static instance"
        );
        Throws<InvalidOperationException>(behavior.Initialize, "behavior repeated initialization");
        Call(behavior, "Update");
        Call(behavior, "LateUpdate");
        Check(
            Boundary.Calls.Contains("host.early") && Boundary.Calls.Contains("host.late"),
            "behavior frame callbacks reach actual FeatureSet"
        );
        Call(behavior, "OnDestroy");
        Check(
            behavior.GetFeature<Host>() == null && scene.Host.Stack.Renderers.Count == 0,
            "actual OnDestroy clears behavior before disposing renderer"
        );
        behavior.Deinitialize();
        Check(Camera.onPreCull == null, "repeated behavior cleanup");
        ResolutionSettings settings = new(
            -1,
            int.MinValue,
            (FullScreenMode)123,
            new RefreshRate { numerator = uint.MaxValue, denominator = 0 }
        );
        Check(
            settings.Width == -1 && settings.Heights == int.MinValue && (int)settings.Mode == 123 && settings.RefreshRate.denominator == 0,
            "actual resolution raw values preserved in connected build"
        );
    }

    private static void ConnectedPublicationFailures()
    {
        Reset();
        Scene scene = new();
        using VolumeValueObserver<float> observer = new(stack => stack.FindRenderer(scene.A)?.Fov);
        bool fail = true;
        observer.CurrentChanged += value =>
        {
            if (fail)
                throw new Failure();
        };
        RenderStackInstance.Initialize(scene.Profile, scene.Volume);
        int changed = 0;
        Action after = () => changed++;
        RenderStackInstance.Changed += after;
        Throws<Failure>(() => RenderStackInstance.RegisterCamera(scene.InfoA), "actual CamerasChanged subscriber failure");
        Check(scene.Host.Stack.Renderers.Count == 1, "renderer publication survives observer failure");
        Check(ReferenceEquals(observer.Value, scene.Host.Stack.Renderers[0].Fov), "value binding survives CamerasChanged failure");
        Check(changed == 0 && Debug.Errors.Count == 0, "root camera event failure escapes before static notification catch");
        Throws<InvalidOperationException>(() => RenderStackInstance.RegisterCamera(scene.InfoA), "retry sees published duplicate");
        fail = false;
        scene.Host.Stack.Renderers[0].Fov.Baseline = 36f;
        Check(
            observer.Value.Current == 36f && scene.CameraA.FieldOfView == 36f,
            "failed immediate callback retains future value subscription"
        );
        RenderStackInstance.Changed -= after;
        RenderStackInstance.Dispose();

        Reset();
        Scene first = new();
        using VolumeValueObserver<int> handoff = new(stack => stack.GetFeature<Host>().Value);
        List<int> values = new();
        handoff.CurrentChanged += values.Add;
        first.Host.Value.Baseline = 41;
        RenderStackInstance.Initialize(first.Profile, first.Volume);
        Scene replacement = new();
        replacement.Host.Value.Baseline = 42;
        bool replaced = false;
        Action replace = () =>
        {
            if (!RenderStackInstance.IsInitialized && !replaced)
            {
                replaced = true;
                RenderStackInstance.Initialize(replacement.Profile, replacement.Volume);
            }
        };
        RenderStackInstance.Changed += replace;
        RenderStackInstance.Dispose();
        Check(
            replaced && ReferenceEquals(RenderStackInstance.Instance, replacement.Host.Stack),
            "reentrant actual Dispose preserves replacement instance"
        );
        Check(
            ReferenceEquals(handoff.Value, replacement.Host.Value) && values.SequenceEqual(new[] { 41, 42 }),
            "observer follows nested actual Changed replacement"
        );
        Check(
            first.Host.Stack.VolumeSystem == null && ReferenceEquals(replacement.Host.Stack.VolumeSystem, replacement.Volume),
            "old stack cleanup does not dispose replacement volume"
        );
        Check(ReferenceEquals(replacement.First.CurrentHost, replacement.Host), "object Host resolves reentrant replacement");
        Check(Camera.onPreCull != null, "captured old stack unsubscribe retains replacement callbacks");
        first.Host.Value.Baseline = 43;
        Check(values.Count == 2, "old value remains detached after nested replacement");
        RenderStackInstance.Changed -= replace;
        RenderStackInstance.Dispose();
        Check(handoff.Value == null && Camera.onPreCull == null, "replacement cleanup detaches connected observer and camera events");
    }

    private static void Main()
    {
        StartupObjects();
        CamerasAndRecord();
        Failures();
        BehaviorSetup();
        ConnectedPublicationFailures();
        Reset();
        Console.WriteLine("RENDERSTACK_OBJECT_OBSERVER_INTEGRATION_OK checks=" + checks);
    }
}

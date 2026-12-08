using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using RenderStackStructure.Core;
using RenderStackStructure.Utils;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;

internal sealed class Failure : Exception { }

internal class Effect : IImageEffect
{
    public string Label;
    public bool Enabled = true;
    public RenderResult Result;
    public Action OnQuery,
        OnRender,
        OnDispose,
        OnNotify;
    public readonly List<(RenderTexture Source, RenderTexture Destination)> Inputs = new();
    public readonly List<Vector2Int> Sizes = new();
    public int Disposals,
        Queries;

    public Effect(string label)
    {
        Label = label;
    }

    public bool IsEnabled
    {
        get
        {
            Boundary.Record("Effect.Enabled", Label);
            Queries++;
            OnQuery?.Invoke();
            return Enabled;
        }
        set => Enabled = value;
    }

    public RenderResult Render(ImageEffectContext context)
    {
        Boundary.Record("Effect.Render", Label, context.Source, context.Destination);
        Inputs.Add((context.Source, context.Destination));
        OnRender?.Invoke();
        return Result;
    }

    public void Dispose()
    {
        Boundary.Record("Effect.Dispose", Label);
        OnDispose?.Invoke();
        Disposals++;
    }

    public void NotifySizeChanged(Vector2Int size)
    {
        Boundary.Record("Effect.Notify", Label, size);
        OnNotify?.Invoke();
        Sizes.Add(size);
    }
}

internal sealed class DerivedEffect : Effect
{
    public DerivedEffect(string label)
        : base(label) { }
}

internal sealed class DefaultNotify : IImageEffect
{
    public bool IsEnabled { get; set; }

    public RenderResult Render(ImageEffectContext context) => RenderResult.Execute;

    public void Dispose() { }
}

internal sealed class ProbeType : TypeDelegator
{
    public Action OnName;
    public Func<Type, bool> Match;

    public ProbeType(Type type)
        : base(type) { }

    public override string FullName
    {
        get
        {
            OnName?.Invoke();
            return "Probe";
        }
    }

    public override bool IsAssignableFrom(Type type) => Match == null ? base.IsAssignableFrom(type) : Match(type);
}

internal static class Program
{
    private sealed class NestedMarker { }

    private static int checks;

    private static void Check(bool value, string label)
    {
        checks++;
        if (!value)
            throw new Exception(label);
    }

    private static T Field<T>(object value, string name) =>
        (T)value.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(value);

    private static void Set(object value, string name, object field) =>
        value.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(value, field);

    private static Dictionary<Type, (string Name, ProfilerMarker Marker)> Markers =>
        (Dictionary<Type, (string Name, ProfilerMarker Marker)>)
            typeof(ProfilerMarkers).GetField("Markers", BindingFlags.Static | BindingFlags.NonPublic).GetValue(null);

    private static List<IImageEffect> Effects(ImageEffects effects) => Field<List<IImageEffect>>(effects, "_imageEffects");

    private static Dictionary<Type, IImageEffect> Cache(ImageEffects effects) =>
        Field<Dictionary<Type, IImageEffect>>(effects, "_effectsByType");

    private static CommandBuffer Buffer(ImageEffects effects) => Field<CommandBuffer>(effects, "_commandBuffer");

    private static RenderTexture Tex(ImageEffects effects, int index) => Field<RenderTexture>(effects, "_tex" + index);

    private static void Throws<T>(Action action, string label)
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
        catch (TargetInvocationException e) when (e.InnerException is T)
        {
            checks++;
            return;
        }
        throw new Exception("missing " + typeof(T).Name + ": " + label);
    }

    private static void Ops(params string[] expected) =>
        Check(
            Boundary.Calls.Select(x => x.Op).SequenceEqual(expected),
            "operation order: " + string.Join(",", Boundary.Calls.Select(x => x.Op))
        );

    private static void Fail(string op, int occurrence = 1)
    {
        int count = 0;
        Boundary.Hook = call =>
        {
            if (call.Op == op && ++count == occurrence)
                throw new Failure();
        };
    }

    private static ImageEffects New(FeatureContext context = null) => new(context ?? new FeatureContext(), new InjectionPoint());

    private static bool Has(ImageEffects effects) =>
        (bool)typeof(ImageEffects).GetProperty("HasEnabledEffects", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(effects);

    private static void ContextAndCreation()
    {
        FeatureContext context = new();
        InjectionPoint point = new();
        CommandBuffer buffer = new();
        ImageEffectContext selected = new(context, buffer, point);
        Check(ReferenceEquals(selected.CommandBuffer, buffer), "context buffer identity");
        Boundary.Reset();
        Check(
            ReferenceEquals(selected.Camera, context.CameraValue) && ReferenceEquals(selected.TargetPool, context.PoolValue),
            "nested getter forwarding"
        );
        Ops("Context.Camera", "Context.Pool");
        RenderTexture x = new(default),
            y = new(default);
        selected.Prepare(x, y);
        Check(ReferenceEquals(selected.Source, x) && ReferenceEquals(selected.Destination, y), "source/destination references");
        selected.Prepare(null, null);
        Check(selected.Source == null && selected.Destination == null, "null prepare accepted");
        context.Descriptor.width = -17;
        context.Descriptor.height = int.MaxValue;
        context.Descriptor.enableRandomWrite = true;
        Boundary.Reset();
        Vector2Int size = selected.GetTargetSize();
        Check(size.x == -17 && size.y == int.MaxValue, "target size raw descriptor fields");
        Check(selected.GetActiveTargetDescriptor().enableRandomWrite, "descriptor payload preserved");
        Ops("Context.Descriptor", "Context.Descriptor");
        Check(Boundary.Calls.All(c => ReferenceEquals(c.Args[0], point)), "point forwarded to descriptor query");
        ImageEffectContext absent = new(null, null, null);
        Check(absent.CommandBuffer == null, "context constructor no validation");
        Throws<NullReferenceException>(() => _ = absent.Camera, "null nested camera");
        Throws<NullReferenceException>(() => _ = absent.TargetPool, "null nested pool");
        Throws<NullReferenceException>(() => absent.GetTargetSize(), "null nested size");
        Boundary.Reset();
        ImageEffects effects = new(context, point);
        Ops(
            "Buffer.new",
            "Buffer.name",
            "Utils.Release",
            "Utils.Release",
            "Context.Descriptor",
            "Texture.new",
            "Object.name",
            "Texture.new",
            "Object.name",
            "Texture.Create",
            "Texture.Create",
            "Context.Add"
        );
        Check(
            Buffer(effects).name == "Image Effects" && ImageEffects.ImageEffectsCollectionName == "_imageEffects",
            "original collection literal"
        );
        Check(Tex(effects, 1).name == "ImgEffectsTex1" && Tex(effects, 2).name == "ImgEffectsTex2", "original texture literals");
        Check(Tex(effects, 1).Descriptor.width == -17 && Tex(effects, 2).Descriptor.enableRandomWrite, "descriptor copied to both targets");
        Check(ReferenceEquals(effects.Context.CommandBuffer, Buffer(effects)), "actual context shares buffer");
        Check(
            Boundary.Calls.TakeLast(1).Single().Args.SequenceEqual(new object[] { point, Buffer(effects) }),
            "attachment after allocation and Create"
        );
        Boundary.Reset();
        Fail("Context.Add");
        int before = RenderTexture.All.Count;
        Throws<Failure>(() => _ = new ImageEffects(context, point), "late constructor failure");
        Check(
            RenderTexture.All.Count == before + 2 && RenderTexture.All.TakeLast(2).All(t => t.Created),
            "late failure retains preceding allocations"
        );
        Boundary.Reset();
        Throws<NullReferenceException>(
            () => _ = new ImageEffects(null, point),
            "null context fails during descriptor after buffer construction"
        );
        Ops("Buffer.new", "Buffer.name", "Utils.Release", "Utils.Release");
        Boundary.Reset();
        ((IImageEffect)new DefaultNotify()).NotifySizeChanged(new(int.MinValue, int.MaxValue));
        Ops();
    }

    private static void LookupAndProfiling()
    {
        ImageEffects effects = New();
        Effect plain = new("first");
        DerivedEffect derived = new("derived");
        effects.Add(plain);
        effects.Add(derived);
        Check(ReferenceEquals(effects.Get(typeof(Effect)), plain), "assignable first match");
        Check(ReferenceEquals(effects.Get(typeof(DerivedEffect)), derived), "derived request");
        Check(
            ReferenceEquals(effects.Get(typeof(object)), plain) && ReferenceEquals(effects.Get(typeof(IImageEffect)), plain),
            "base/interface assignability"
        );
        Check(effects.Get(typeof(string)) == null && Cache(effects).ContainsKey(typeof(string)), "null lookup cached");
        effects.Add(new DerivedEffect("later"));
        Check(Cache(effects).Count == 0, "Add invalidates all lookup results");
        Check(ReferenceEquals(effects.Get(typeof(DerivedEffect)), derived), "duplicate type retains first match");
        Throws<ArgumentNullException>(() => effects.Get(null), "null key checked by dictionary");
        effects.Add(null);
        Check(Effects(effects).Last() == null && Cache(effects).Count == 0, "null Add accepted and invalidates cache");
        Throws<NullReferenceException>(() => effects.Get(typeof(string)), "null entry failure skips caching");
        Check(!Cache(effects).ContainsKey(typeof(string)), "failed lookup not published");
        ImageEffects growing = New();
        Effect a = new("a");
        DerivedEffect appended = new("appended");
        growing.Add(a);
        bool added = false;
        ProbeType query = new(typeof(object))
        {
            Match = type =>
            {
                if (!added)
                {
                    added = true;
                    growing.Add(appended);
                    return false;
                }
                return true;
            },
        };
        Check(ReferenceEquals(growing.Get(query), appended), "index traversal rereads Count after callback growth");
        Markers.Clear();
        Boundary.Reset();
        var first = ProfilerMarkers.Get(typeof(Effect));
        var second = ProfilerMarkers.Get(typeof(Effect));
        Check(first.Item1 == "[rs] Effect" && second.Item1 == first.Item1 && first.Item2.Name == first.Item1, "name and marker cache");
        Ops("Profiler.new");
        Throws<ArgumentNullException>(() => ProfilerMarkers.Get(null), "null profiler key");
        ProbeType collision = new(typeof(DerivedEffect));
        collision.OnName = () =>
        {
            collision.OnName = null;
            Markers.Add(collision, ("injected", default));
        };
        Boundary.Reset();
        Throws<ArgumentException>(() => ProfilerMarkers.Get(collision), "cache Add detects reentrant duplicate");
        Check(Markers[collision].Name == "injected", "reentrant entry retained, no overwrite");
        Ops("Profiler.new");
        Markers.Clear();
        Check(ProfilerMarkers.Get(typeof(NestedMarker)).Item1 == "[rs] Program+NestedMarker", "profiler uses full nested type name");
        Markers.Clear();
        Boundary.Reset();
        Fail("Profiler.new");
        Throws<Failure>(() => ProfilerMarkers.Get(typeof(Effect)), "marker construction before cache publication");
        Check(!Markers.ContainsKey(typeof(Effect)), "failed profiler creation leaves cache absent");
        Boundary.Reset();
    }

    private static void Rendering()
    {
        for (int mask = 0; mask < 8; mask++)
        for (int outcomes = 0; outcomes < 27; outcomes++)
        {
            FeatureContext context = new();
            ImageEffects effects = New(context);
            RenderTexture first = Tex(effects, 1),
                second = Tex(effects, 2);
            Effect[] stages = new Effect[3];
            int code = outcomes;
            for (int i = 0; i < 3; i++)
            {
                stages[i] = new(i.ToString()) { Enabled = (mask & (1 << i)) != 0, Result = (RenderResult)(code % 3) };
                code /= 3;
                effects.Add(stages[i]);
            }
            Boundary.Reset();
            effects.Render();
            int enabled = stages.Count(e => e.Enabled);
            Check(Buffer(effects).Commands.Count == (enabled == 0 ? 0 : 2 + enabled * 2), "enabled stages determine command count");
            if (enabled == 0)
            {
                Ops("Buffer.Clear", "Effect.Enabled", "Effect.Enabled", "Effect.Enabled");
                continue;
            }
            var initial = Buffer(effects).Commands.First();
            Check(
                ReferenceEquals(((RenderTargetIdentifier)initial.Args[0]).Target, context.Active)
                    && ReferenceEquals(((RenderTargetIdentifier)initial.Args[1]).Target, first),
                "initial active-to-first copy"
            );
            RenderTexture expected = first,
                other = second;
            foreach (Effect stage in stages)
            {
                Check(stage.Inputs.Count == (stage.Enabled ? 1 : 0), "disabled effects do not render");
                if (!stage.Enabled)
                    continue;
                Check(
                    ReferenceEquals(stage.Inputs[0].Source, expected) && ReferenceEquals(stage.Inputs[0].Destination, other),
                    "stage source/destination ping-pong"
                );
                if ((int)stage.Result != 1)
                {
                    RenderTexture saved = expected;
                    expected = other;
                    other = saved;
                }
            }
            var final = Buffer(effects).Commands.Last();
            Check(
                ReferenceEquals(final.Args[0], expected) && ReferenceEquals(((RenderTargetIdentifier)final.Args[1]).Target, context.Target),
                "final source reflects every result except Skip"
            );
            Check(
                ReferenceEquals(Tex(effects, 1), first) && ReferenceEquals(Tex(effects, 2), second),
                "swaps stay local and do not republish fields"
            );
            int earliest = Array.FindIndex(stages, e => e.Enabled);
            Check(
                stages.Select(e => e.Queries).SequenceEqual(Enumerable.Range(0, 3).Select(i => i <= earliest ? 2 : 1)),
                "separate short-circuit pre-scan and full render scan"
            );
        }
        ImageEffects dynamic = New();
        Effect changing = new("changing");
        dynamic.Add(changing);
        changing.OnQuery = () =>
        {
            if (changing.Queries == 2)
                changing.Enabled = false;
        };
        Boundary.Reset();
        dynamic.Render();
        Check(changing.Inputs.Count == 0 && Buffer(dynamic).Commands.Count == 2, "enabled status reread after initial true result");
        ImageEffects captured = New();
        Effect effect = new("captured");
        captured.Add(effect);
        RenderTexture original = Tex(captured, 1),
            replacement = new(default);
        Boundary.Reset();
        Boundary.Hook = call =>
        {
            if (call.Op == "Buffer.Clear")
                Set(captured, "_tex1", replacement);
        };
        captured.Render();
        Check(ReferenceEquals(effect.Inputs.Single().Source, original), "targets snapshotted before Clear callback");
        ImageEffects throwing = New();
        Effect failure = new("throw") { OnRender = () => throw new Failure() };
        throwing.Add(failure);
        Boundary.Reset();
        Throws<Failure>(throwing.Render, "render callback failure");
        Check(
            Boundary.Calls.Any(c => c.Op == "Buffer.Begin") && !Boundary.Calls.Any(c => c.Op == "Buffer.End" || c.Op == "Context.Target"),
            "exception does not invent sample/final-copy cleanup"
        );
        Check(ReferenceEquals(throwing.Context.Source, Tex(throwing, 1)), "Prepare mutation precedes callback failure");
        ImageEffects mutation = New();
        Effect invalidating = new("mutation");
        mutation.Add(invalidating);
        invalidating.OnRender = () => mutation.Add(new Effect("late"));
        Boundary.Reset();
        Throws<InvalidOperationException>(mutation.Render, "active enumeration detects Add");
        Check(Boundary.Calls.Any(c => c.Op == "Buffer.End"), "sample ends before next enumeration version check");
        ImageEffects preScan = New();
        Effect disabled = new("disabled") { Enabled = false };
        preScan.Add(disabled);
        disabled.OnQuery = () => preScan.Add(new Effect("late"));
        Boundary.Reset();
        Throws<InvalidOperationException>(() => _ = Has(preScan), "pre-scan mutation detects version");
        ImageEffects withNull = New();
        withNull.Add(null);
        Boundary.Reset();
        Throws<NullReferenceException>(withNull.Render, "null effect after buffer clear");
        Ops("Buffer.Clear");
        Boundary.Reset();
    }

    private static void LifetimeFailures()
    {
        foreach (string operation in new[] { "Utils.Release", "Context.Descriptor", "Texture.new", "Object.name", "Texture.Create" })
        foreach (
            int occurrence in operation is "Utils.Release" or "Texture.new" or "Object.name" or "Texture.Create"
                ? new[] { 1, 2 }
                : new[] { 1 }
        )
        {
            ImageEffects effects = New();
            RenderTexture old1 = Tex(effects, 1),
                old2 = Tex(effects, 2);
            Boundary.Reset();
            Fail(operation, occurrence);
            Throws<Failure>(effects.CreateTextures, "texture rebuild failure " + operation + occurrence);
            if (operation == "Utils.Release")
                Check(
                    ReferenceEquals(Tex(effects, occurrence), occurrence == 1 ? old1 : old2),
                    "throwing ref release retains its current target"
                );
            else if (
                operation == "Texture.new" && occurrence == 1
                || operation == "Object.name" && occurrence == 1
                || operation == "Context.Descriptor"
            )
                Check(Tex(effects, 1) == null && Tex(effects, 2) == null, "release completes before descriptor/first publication");
            else if (operation == "Texture.Create")
                Check(Tex(effects, 1) != null && Tex(effects, 2) != null, "both targets published before first Create");
            Check(!Boundary.Calls.Any(c => c.Op == "Context.Add"), "rebuild never attaches buffer again");
        }
        FeatureContext context = new();
        ImageEffects selected = New(context);
        Effect enabled = new("one"),
            disabled = new("two") { Enabled = false };
        selected.Add(enabled);
        selected.Add(disabled);
        int descriptors = 0;
        context.Describe = () => new() { width = ++descriptors * 10, height = descriptors * 20 };
        Boundary.Reset();
        selected.NotifySizeChanged();
        Check(
            Tex(selected, 1).Descriptor.width == 10 && enabled.Sizes.Single().x == 20 && disabled.Sizes.Single().y == 40,
            "notification uses second descriptor after rebuilding and includes disabled effects"
        );
        enabled.OnNotify = () => throw new Failure();
        Boundary.Reset();
        Throws<Failure>(selected.NotifySizeChanged, "notify failure after successful replacement");
        Check(
            enabled.Sizes.Count == 1 && disabled.Sizes.Count == 1 && Tex(selected, 2).Created,
            "failure skips subsequent callbacks and retains new targets"
        );
        enabled.OnNotify = null;
        enabled.OnDispose = () => throw new Failure();
        Cache(selected).Add(typeof(string), null);
        Boundary.Reset();
        Throws<Failure>(selected.Dispose, "effect dispose failure before Clear");
        Check(
            Effects(selected).Count == 2 && Cache(selected).Count == 1 && !Boundary.Calls.Any(c => c.Op == "Utils.Release"),
            "dispose failure retains lists/cache/resources"
        );
        enabled.OnDispose = null;
        Boundary.Reset();
        Fail("Context.Remove");
        Throws<Failure>(selected.Dispose, "removal failure after effects and targets");
        Check(
            Effects(selected).Count == 0
                && Cache(selected).Count == 0
                && Tex(selected, 1) == null
                && Tex(selected, 2) == null
                && Buffer(selected).DisposeCount == 0,
            "partial disposal publication order"
        );
        Boundary.Reset();
        selected.Dispose();
        Ops("Utils.Release", "Utils.Release", "Context.Remove", "Buffer.Dispose");
        Check(Buffer(selected).DisposeCount == 1, "retry disposal after completed clears");
        Boundary.Reset();
        selected.Dispose();
        Check(Buffer(selected).DisposeCount == 2, "no idempotent disposal guard");
        selected.CreateTextures();
        Check(Tex(selected, 1).Created, "resource recreation after Dispose not prohibited");
        ImageEffects mutate = New();
        Effect first = new("first");
        mutate.Add(first);
        first.OnDispose = () => mutate.Add(new Effect("inserted"));
        Boundary.Reset();
        Throws<InvalidOperationException>(mutate.Dispose, "dispose collection mutation");
        Check(
            Effects(mutate).Count == 2 && !Boundary.Calls.Any(c => c.Op == "Utils.Release"),
            "dispose mutation retained before enumeration failure"
        );
        ImageEffects falseCreate = New();
        Boundary.Reset();
        Boundary.Hook = call =>
        {
            if (call.Op == "Texture.Create")
                ((RenderTexture)call.Args[0]).CreateResult = false;
        };
        falseCreate.CreateTextures();
        Check(Tex(falseCreate, 2).Created, "Create false result ignored");
        Boundary.Reset();
    }

    private static void Main()
    {
        Check((typeof(ProfilerMarkers).Attributes & TypeAttributes.BeforeFieldInit) != 0, "native BeforeFieldInit retained");
        Check((int)RenderResult.Execute == 0 && (int)RenderResult.Skip == 1, "native RenderResult values");
        ContextAndCreation();
        LookupAndProfiling();
        Rendering();
        LifetimeFailures();
        Console.WriteLine("RENDERSTACK_IMAGE_EFFECTS_OK checks=" + checks);
    }
}

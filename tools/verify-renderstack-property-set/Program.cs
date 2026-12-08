using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.ExceptionServices;
using RenderStackStructure.Core;
using RenderStackStructure.Volumes;
using Unity.Collections;

internal static class Program
{
    private static int checks;
    private const BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic;

    private sealed class Marker : Exception { }

    private sealed class MissingFeature { }

    private abstract class TestProperty : RenderStackVolumeProperty
    {
        internal readonly VolumeParameter[] Values;
        internal VolumeValue<float> Target;
        internal int Gets,
            Binds,
            Resolves;
        internal Action OnGet,
            OnBind,
            OnResolve;
        internal bool Missing,
            ReturnNull,
            UseSelector;
        internal int Polls;

        internal TestProperty(params VolumeParameter[] values)
        {
            Values = values;
            Target = new VolumeValue<float>(10f, (ref float value) => { });
        }

        protected override VolumeParameter[] GetParameters()
        {
            Gets++;
            OnGet?.Invoke();
            return Values;
        }

        internal override VolumePropertyState Bind(RenderStack stack)
        {
            Binds++;
            OnBind?.Invoke();
            if (Missing)
                throw new MissingDependencyException(typeof(MissingFeature));
            if (ReturnNull)
                return null;
            if (UseSelector)
            {
                var state = new VolumePropertyState(this);
                state.Add<float>(
                    _ =>
                    {
                        Polls++;
                        return Target;
                    },
                    (VolumePropertyState _, ref float value) => { }
                );
                state.Bind(stack);
                return state;
            }
            return BindValue(Target, (VolumePropertyState state, ref float value) =>
            {
                Resolves++;
                OnResolve?.Invoke();
                value = state.Resolve((VolumeParameter<float>)Values[0], value);
            });
        }
    }

    private sealed class A : TestProperty
    {
        internal A(params VolumeParameter[] values)
            : base(values) { }
    }

    private sealed class B : TestProperty
    {
        internal B(params VolumeParameter[] values)
            : base(values) { }
    }

    private sealed class C : TestProperty
    {
        internal C(params VolumeParameter[] values)
            : base(values) { }
    }

    private static void Check(bool condition, string name)
    {
        checks++;
        if (!condition)
            throw new Exception(name);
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
            Check(true, name);
            return;
        }
        throw new Exception(name);
    }

    private static T Field<T>(object value, string name) => (T)value.GetType().GetField(name, Fields).GetValue(value);

    private static void Set(object value, string name, object item) => value.GetType().GetField(name, Fields).SetValue(value, item);

    private static object Invoke(object value, string name, params object[] args)
    {
        try
        {
            return value.GetType().GetMethod(name, Fields).Invoke(value, args);
        }
        catch (TargetInvocationException error)
        {
            ExceptionDispatchInfo.Capture(error.InnerException).Throw();
            return null;
        }
    }

    private static RenderStackVolume Volume(string name, params RenderStackVolumeProperty[] values) =>
        new RenderStackVolume { name = name, Properties = values };

    private static RenderStackPlayerVolume Player(params RenderStackVolumeProperty[] values) =>
        new RenderStackPlayerVolume { name = "player", Properties = values };

    private static A Property(float value, bool enabled = true) => new A(new VolumeFloat(value, enabled));

    private static NativeList<VolumeBlendQuery.BlendData> Blends(params VolumeBlendQuery.BlendData[] values)
    {
        var result = new NativeList<VolumeBlendQuery.BlendData>(Allocator.Persistent);
        foreach (var value in values)
            result.Add(value);
        return result;
    }

    private static VolumeBlendQuery.BlendData Blend(int property, int state, uint set = 1, uint add = 0, float opacity = 1) =>
        new VolumeBlendQuery.BlendData
        {
            PropertyIndex = property,
            StateIndex = state,
            SetMask = set,
            AddMask = add,
            Opacity = opacity,
        };

    private static Dictionary<Type, Type> Errors() => new Dictionary<Type, Type>();

    public static void Main()
    {
        Compilation();
        DynamicRanges();
        MissingAndValidation();
        BlendLifecycle();
        FailureOrdering();
        CacheAndOrderingEdges();
        Console.WriteLine("RENDERSTACK_PROPERTY_SET_OK checks=" + checks);
    }

    private static void Compilation()
    {
        var set = new VolumePropertySet();
        var stack = new RenderStack();
        Check(set.StateCount == 0 && set.IsEmpty && set.Ranges.Length == 0 && set.FieldCount == 0, "constructor collections and defaults");
        var a = new A(new VolumeFloat(20, true), new VolumeFloat(5, true, RenderStackVolumeOperation.Add), new VolumeChoice<int>(7, true));
        var b = new B(new VolumeFloat(40, false));
        var ignored = Player(Property(99));
        set.Build(new[] { Volume("local", a, b), ignored }, stack);
        Check(
            set.Ranges.Length == 2
                && set.Ranges[0].Start == 0
                && set.Ranges[0].Count == 1
                && set.Ranges[1].Start == 1
                && set.Ranges[1].Count == 0,
            "local ranges preserve original volume indices"
        );
        Check(a.Gets == 1 && b.Gets == 1 && a.Binds == 1 && b.Binds == 0, "local compile prepares every property but binds only overrides");
        Check(set.StateCount == 1 && set.IsEmpty && set.FieldCount == 0, "Build defers active list recomputation");
        var data = set.Data;
        Check(
            data.Length == 1 && data[0].StateIndex == 0 && data[0].SetMask == 5 && data[0].AddMask == 2 && data[0].DiscreteMask == 4,
            "native data masks preserve choice and additive fields"
        );
        data[0] = new VolumePropertySet.PropertyData { StateIndex = 0, SetMask = 12 };
        Check(set.Data[0].SetMask == 12, "Data is a shared view rather than copy");
        set.SetVolumes(null, Array.Empty<RenderStackPlayerVolume>(), stack, Errors());
        Check(!set.IsEmpty && set.FieldCount == 3 && set.StateCount == 1, "active field count uses unioned property mask popcount");
        Check(set.GlobalRange.Start == 1 && set.GlobalRange.Count == 0 && set.Players.Count == 0, "empty dynamic ranges");
        set.Dispose();
        Check(
            set.IsEmpty && set.StateCount == 0 && set.Ranges.Length == 0 && set.FieldCount == 0,
            "successful dispose clears maintained collections"
        );
        Check(set.GlobalRange.Start == 1 && Field<int>(set, "_localPropertyCount") == 1, "dispose retains global range and local count");
        set.Dispose();
        Check(set.StateCount == 0, "repeat disposal safe");
        var high = new VolumeParameter[32];
        for (int i = 0; i < high.Length; i++)
            high[i] = new VolumeFloat(i, (i & 1) == 0 || i == 31);
        var full = new VolumePropertySet();
        full.Build(new[] { Volume("32", new A(high)) }, stack);
        full.SetVolumes(null, Array.Empty<RenderStackPlayerVolume>(), stack, Errors());
        Check(full.FieldCount == 17 && full.Data[0].SetMask == 0xD5555555u, "mask bit31 and popcount all high bits");
        full.Dispose();
    }

    private static void DynamicRanges()
    {
        var set = new VolumePropertySet();
        var stack = new RenderStack();
        var local = Property(1);
        set.Build(new[] { Volume("local", local) }, stack);
        var globalA = Property(2);
        var globalB = new B(new VolumeFloat(3, true));
        var playerA = Property(4);
        var playerC = new C(new VolumeFloat(5, true));
        set.SetVolumes(Volume("global", globalA, globalB), new[] { Player(playerA), Player(playerC) }, stack, Errors());
        Check(
            set.StateCount == 3 && set.FieldCount == 3 && set.GlobalRange.Start == 1 && set.GlobalRange.Count == 2,
            "global compilation reuses local state by exact runtime type"
        );
        Check(
            globalA.Binds == 0 && globalB.Binds == 1 && playerA.Binds == 0 && playerC.Binds == 1,
            "first property of each type owns state bindings"
        );
        Check(
            set.Players.Count == 2
                && set.Players[0].Range.Start == 3
                && set.Players[0].Range.Count == 1
                && set.Players[1].Range.Start == 4
                && set.Players[1].Range.Count == 1,
            "player ranges follow global data in source order"
        );
        Check(
            set.Data.Length == 5 && set.Data[3].StateIndex == 0 && set.Data[4].StateIndex == 2,
            "parallel property and native-data indices"
        );
        set.SetVolumes(null, Array.Empty<RenderStackPlayerVolume>(), stack, Errors());
        Check(
            set.Data.Length == 1 && set.StateCount == 3 && set.FieldCount == 1,
            "dynamic removal truncates properties/data but preserves cached states"
        );
        Check(
            Field<int>(globalB.Target, "_bindings") == 0 && Field<int>(local.Target, "_bindings") == 1,
            "unused states disabled, local state kept enabled"
        );
        var destroyed = Volume("destroyed", globalB);
        destroyed.Destroyed = true;
        set.SetVolumes(destroyed, Array.Empty<RenderStackPlayerVolume>(), stack, Errors());
        Check(set.GlobalRange.Count == 0 && set.Data.Length == 1, "destroyed Unity global object treated as absent");
        set.SetVolumes(Volume("again", globalB), Array.Empty<RenderStackPlayerVolume>(), stack, Errors());
        Check(
            globalB.Binds == 1 && Field<int>(globalB.Target, "_bindings") == 1,
            "cached dynamic state reenabled without rebinding property"
        );
        set.Dispose();
    }

    private static void MissingAndValidation()
    {
        var set = new VolumePropertySet();
        var stack = new RenderStack();
        var missing = Property(1);
        missing.Missing = true;
        set.Build(new[] { Volume("local", missing) }, stack);
        Check(
            missing.Binds == 1 && set.StateCount == 0 && set.Ranges[0].Count == 0,
            "missing dependency does not create a state or data row"
        );
        var errors = Errors();
        errors[typeof(string)] = typeof(int);
        set.SetVolumes(Volume("global", Property(2)), Array.Empty<RenderStackPlayerVolume>(), stack, errors);
        Check(errors.Count == 1 && errors[typeof(A)] == typeof(MissingFeature), "local errors copied after clearing caller errors");
        Check(missing.Binds == 1 && set.Data.Length == 0, "negative cached index avoids later bind attempts");
        var fresh = new A(new VolumeFloat(3, true));
        fresh.Missing = true;
        set.Dispose();
        set.Build(new[] { Volume("retry", fresh) }, stack);
        Check(fresh.Binds == 1, "disposal clears failed-state cache");
        set.Dispose();
        var invalid = new VolumePropertySet();
        Throws<InvalidOperationException>(
            () => invalid.Build(new[] { Volume("missing", (RenderStackVolumeProperty)null) }, stack),
            "missing property rejected even before masks"
        );
        try
        {
            invalid.Build(new[] { Volume("named", Property(1), Property(2)) }, stack);
        }
        catch (InvalidOperationException error)
        {
            Check(error.Message == "Volume named contains more than one A", "duplicate error binds volume and simple type name");
        }
        Check(
            Field<IList>(invalid, "_properties").Count == 1 && invalid.StateCount == 1,
            "duplicate failure preserves earlier compiled property"
        );
        invalid.Dispose();
        var zero = Property(1, false);
        var duplicate = new VolumePropertySet();
        Throws<InvalidOperationException>(
            () => duplicate.Build(new[] { Volume("zero", zero, zero) }, stack),
            "duplicate validation applies to nonoverriding properties"
        );
        duplicate.Dispose();
        var namedMissing = new VolumePropertySet();
        try
        {
            namedMissing.Build(new[] { Volume("namedMissing", Property(1), null) }, stack);
        }
        catch (InvalidOperationException error)
        {
            Check(error.Message == "Volume namedMissing contains a missing property at index 1", "missing error index and name");
        }
        namedMissing.Dispose();
        var failure = new VolumePropertySet();
        var broken = Property(1);
        broken.OnBind = () => throw new Marker();
        Throws<Marker>(() => failure.Build(new[] { Volume("broken", broken) }, stack), "unrelated bind exception propagates");
        Check(
            Field<IDictionary>(failure, "_stateIndices").Count == 0 && Field<IDictionary>(failure, "_missingDependencies").Count == 0,
            "unrelated failure is not negatively cached"
        );
        failure.Dispose();
    }

    private static void BlendLifecycle()
    {
        var set = new VolumePropertySet();
        var stack = new RenderStack();
        var local = Property(20);
        set.Build(new[] { Volume("local", local) }, stack);
        var global = Property(40);
        set.SetVolumes(Volume("global", global), Array.Empty<RenderStackPlayerVolume>(), stack, Errors());
        set.Blend(Blends(Blend(0, 0, opacity: 0.5f), Blend(1, 0, opacity: 0.5f)));
        set.Apply();
        Check(
            local.Target.Current == 22.5f && global.Target.Current == 10f && local.Resolves == 1,
            "reverse blend order and shared state resolution"
        );
        set.Blend(Blends());
        set.Apply();
        Check(local.Target.Current == 10f, "empty blend resets prior overrides and evaluates baseline");
        set.Blend(Blends(Blend(1, 0, set: 0, add: 1, opacity: -2)));
        set.Apply();
        Check(local.Target.Current == -70f, "additive negative opacity preserved without clamp");
        local.Target.Baseline = 15;
        Check(set.BaselineChanged(), "active state baseline changes observed");
        var order = new List<string>();
        var a = new A(new VolumeFloat(1, true));
        var b = new B(new VolumeFloat(2, true));
        a.OnResolve = () => order.Add("A");
        b.OnResolve = () => order.Add("B");
        var sequence = new VolumePropertySet();
        sequence.Build(new[] { Volume("sequence", a, b) }, stack);
        sequence.SetVolumes(null, Array.Empty<RenderStackPlayerVolume>(), stack, Errors());
        sequence.Evaluate();
        Check(string.Join(",", order) == "A,B", "all states stage before ordered evaluation");
        object stateA = Field<IList>(sequence, "_activeStates")[0];
        object stateB = Field<IList>(sequence, "_activeStates")[1];
        // BaselineChanged must visit the second state even when the first is dirty.
        b.Target.Baseline = 77;
        a.Target.Baseline = 66;
        Check(sequence.BaselineChanged(), "nonshortcircuit active baseline polling");
        sequence.Bind(stack);
        Check(true, "bind all cached states");
        sequence.Dispose();
        set.Dispose();
    }

    private static void CacheAndOrderingEdges()
    {
        var stack = new RenderStack();
        var cached = Property(5);
        int gets = 0;
        cached.OnGet = () => gets++;
        _ = cached.Parameters;
        var set = new VolumePropertySet();
        set.Build(new[] { Volume("cached", cached) }, stack);
        Check(gets == 2 && cached.Gets == 2, "Build forces fresh preparation despite existing parameter cache");
        set.SetVolumes(Volume("global", cached), Array.Empty<RenderStackPlayerVolume>(), stack, Errors());
        set.SetVolumes(Volume("global", cached), Array.Empty<RenderStackPlayerVolume>(), stack, Errors());
        Check(gets == 2, "dynamic compile uses cached parameters");
        set.Dispose();

        var polledA = Property(1);
        var polledB = new B(new VolumeFloat(2, true));
        polledA.UseSelector = polledB.UseSelector = true;
        var polling = new VolumePropertySet();
        polling.Build(new[] { Volume("poll", polledA, polledB) }, stack);
        polling.SetVolumes(null, Array.Empty<RenderStackPlayerVolume>(), stack, Errors());
        int firstPolls = polledA.Polls,
            secondPolls = polledB.Polls;
        Check(
            polling.BaselineChanged() && polledA.Polls == firstPolls + 1 && polledB.Polls == secondPolls + 1,
            "baseline polling does not short circuit after true"
        );
        polling.Dispose();

        var sharedA = Property(1);
        var sharedB = new B(new VolumeFloat(2, true));
        sharedB.Target = sharedA.Target;
        float observed = 0;
        sharedA.OnResolve = () => sharedA.Target.Staged = 30;
        sharedB.OnResolve = () => observed = sharedB.Target.Staged;
        var staging = new VolumePropertySet();
        staging.Build(new[] { Volume("shared", sharedA, sharedB) }, stack);
        staging.SetVolumes(null, Array.Empty<RenderStackPlayerVolume>(), stack, Errors());
        staging.Evaluate();
        Check(observed == 30 && sharedA.Target.Staged == 30, "all states stage before any shared-value resolver runs");
        staging.Dispose();

        var nullState = Property(1);
        nullState.ReturnNull = true;
        var nullable = new VolumePropertySet();
        nullable.Build(new[] { Volume("nullState", nullState) }, stack);
        Check(nullable.StateCount == 1 && nullable.Data.Length == 1, "null Bind result is cached without added validation");
        Throws<NullReferenceException>(
            () => nullable.SetVolumes(null, Array.Empty<RenderStackPlayerVolume>(), stack, Errors()),
            "null state fails when activation is attempted"
        );

        var partial = new VolumePropertySet();
        var missing = Property(2);
        missing.Missing = true;
        Throws<NullReferenceException>(
            () => Invoke(partial, "GetOrCreateState", missing, stack, null),
            "null errors fails inside missing handler"
        );
        Check(
            Field<IDictionary>(partial, "_missingDependencies").Count == 1 && Field<IDictionary>(partial, "_stateIndices").Count == 0,
            "missing dependency insertion precedes caller error and index insertion"
        );
        Throws<ArgumentException>(
            () => Invoke(partial, "GetOrCreateState", missing, stack, Errors()),
            "retry after partial failure retains duplicate dependency failure"
        );
        partial.Dispose();

        var reentrant = new VolumePropertySet();
        var first = Property(1);
        var nested = new B(new VolumeFloat(2, true));
        first.OnBind = () => Invoke(reentrant, "GetOrCreateState", nested, stack, Errors());
        int firstIndex = (int)Invoke(reentrant, "GetOrCreateState", first, stack, Errors());
        var indices = Field<Dictionary<Type, int>>(reentrant, "_stateIndices");
        Check(
            reentrant.StateCount == 2 && firstIndex == 0 && indices[typeof(B)] == 0 && indices[typeof(A)] == 0,
            "state index is captured before reentrant binding"
        );
        reentrant.Dispose();

        var inactive = new VolumePropertySet();
        var source = Property(2);
        inactive.Build(new[] { Volume("local", source) }, stack);
        inactive.SetVolumes(null, Array.Empty<RenderStackPlayerVolume>(), stack, Errors());
        var active = Field<IList>(inactive, "_activeStates");
        active.Clear();
        source.OnResolve = () => throw new Marker();
        Check(!inactive.BaselineChanged(), "inactive states are not polled");
        inactive.Evaluate();
        inactive.Apply();
        Check(source.Resolves == 0, "inactive states are not evaluated or applied");
        inactive.Dispose();

        var reference = new VolumePropertySet();
        var local = Property(20);
        reference.Build(new[] { Volume("local", local) }, stack);
        reference.SetVolumes(Volume("global", Property(40)), Array.Empty<RenderStackPlayerVolume>(), stack, Errors());
        foreach (float left in new[] { -2f, -0f, 0.25f, 0.5f, 1f, 2f, float.NaN })
        foreach (float right in new[] { -1f, 0f, 0.25f, 0.5f, 1f, 3f, float.NaN })
        {
            reference.Blend(Blends(Blend(0, 0, opacity: left), Blend(1, 0, opacity: right)));
            reference.Apply();
            float scale = (1f - left) * (1f - right);
            float offset = 20f * left + (40f * right) * (1f - left);
            float expected = 10f * scale + offset;
            Check(
                float.IsNaN(expected) ? float.IsNaN(local.Target.Current) : local.Target.Current == expected,
                "reverse blend grid including negative, extrapolation and NaN weights"
            );
        }
        reference.Dispose();
    }

    private static void FailureOrdering()
    {
        var stack = new RenderStack();
        var set = new VolumePropertySet();
        var a = Property(1);
        set.Build(new[] { Volume("local", a) }, stack);
        set.SetVolumes(null, Array.Empty<RenderStackPlayerVolume>(), stack, Errors());
        var cachedRange = set.Ranges;
        Throws<NullReferenceException>(
            () => set.SetVolumes(null, Array.Empty<RenderStackPlayerVolume>(), stack, null),
            "null errors fails after truncation and mask reset"
        );
        Check(set.Data.Length == 1 && ReferenceEquals(set.Ranges, cachedRange), "failed dynamic setup retains local range array");
        Throws<NullReferenceException>(
            () => set.SetVolumes(null, null, stack, Errors()),
            "null player list fails after global range update"
        );
        var bad = Property(5);
        bad.OnBind = () => throw new Marker();
        var another = new B(new VolumeFloat(4, true));
        another.OnBind = () => throw new Marker();
        Throws<Marker>(
            () => set.SetVolumes(Volume("bad", another), Array.Empty<RenderStackPlayerVolume>(), stack, Errors()),
            "global compilation failure"
        );
        Check(set.StateCount == 1 && set.Data.Length == 1, "failed binding creates no new state/data");
        Throws<ArgumentOutOfRangeException>(() => set.Blend(Blends(Blend(0, 99))), "invalid state index checked before property index");
        Check(Field<uint>(Field<IList>(set, "_activeStates")[0], "_mask") == 0, "blend resets before invalid index failure");
        Throws<ArgumentOutOfRangeException>(() => set.Blend(Blends(Blend(99, 0))), "invalid property index retained");
        a.OnResolve = () =>
        {
            Field<IList>(set, "_activeStates").Add(Field<IList>(set, "_activeStates")[0]);
        };
        Throws<InvalidOperationException>(() => set.Evaluate(), "active list mutation invalidates evaluator");
        Field<IList>(set, "_activeStates").RemoveAt(1);
        a.OnResolve = null;
        set.Blend(Blends(Blend(0, 0)));
        set.Apply();
        a.Target.CurrentChanged += () => throw new Marker();
        Throws<Marker>(() => set.Dispose(), "state disposal callback failure propagates");
        Check(set.StateCount == 1 && set.Ranges.Length == 1 && set.Data.Length == 1, "failed dispose skips set cleanup");
    }
}

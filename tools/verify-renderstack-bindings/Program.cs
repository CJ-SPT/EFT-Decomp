using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using RenderStackStructure.Core;
using RenderStackStructure.Volumes;

internal static class Program
{
    private static int checks;
    private const BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic;

    private sealed class Marker : Exception { }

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

    private static T Field<T>(object target, string name) => (T)target.GetType().GetField(name, Fields).GetValue(target);

    private static void Set(object target, string name, object value) => target.GetType().GetField(name, Fields).SetValue(target, value);

    private static VolumePropertyState State(params VolumeParameter[] parameters)
    {
        for (int i = 0; i < parameters.Length; i++)
            parameters[i].Index = i;
        return new VolumePropertyState(new RenderStackVolumeProperty { Values = parameters });
    }

    private static RenderStackVolumeProperty Property(params VolumeParameter[] parameters) =>
        new RenderStackVolumeProperty { Values = parameters };

    private static void Identity<T>(ref T value)
        where T : struct, IEquatable<T> { }

    private static VolumeValue<T> Value<T>(T baseline)
        where T : struct, IEquatable<T> => new VolumeValue<T>(baseline, Identity);

    private static IList Bindings(VolumePropertyState state) => Field<IList>(state, "_bindings");

    private static int Count<T>(VolumeValue<T> value)
        where T : struct, IEquatable<T> => Field<int>(value, "_bindings");

    private static int Subscribers<T>(VolumeValue<T> value)
        where T : struct, IEquatable<T>
    {
        Action handler = Field<Action>(value, "m_BaselineChanged");
        return handler == null ? 0 : handler.GetInvocationList().Length;
    }

    private static object Binding<T>(
        VolumePropertyState owner,
        VolumePropertyState.Resolver<T> resolve,
        Action<RenderStack, List<VolumeValue<T>>> collect = null,
        Func<RenderStack, VolumeValue<T>> select = null
    )
        where T : struct, IEquatable<T>
    {
        Type type = typeof(VolumePropertyState).GetNestedType("Binding`1", BindingFlags.NonPublic).MakeGenericType(typeof(T));
        return Activator.CreateInstance(type, new object[] { owner, resolve, collect, select });
    }

    private static void Call(object binding, string name, params object[] arguments)
    {
        MethodInfo method = Array.Find(
            binding.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic),
            m => m.Name == name || m.Name.EndsWith("." + name, StringComparison.Ordinal)
        );
        try
        {
            method.Invoke(binding, arguments);
        }
        catch (TargetInvocationException error)
        {
            ExceptionDispatchInfo.Capture(error.InnerException).Throw();
        }
    }

    private static void ClearDirty(VolumePropertyState state)
    {
        state.Evaluate();
        state.Apply();
    }

    public static void Main()
    {
        DirectFloat();
        CollectAndSelect();
        FailureOrdering();
        GenericResolution();
        ConstructorDefaults();
        Console.WriteLine("RENDERSTACK_BINDINGS_MANAGED_OK checks=" + checks);
    }

    private static void ConstructorDefaults()
    {
        Type type = typeof(VolumePropertyState).GetNestedType("Binding`1", BindingFlags.NonPublic).MakeGenericType(typeof(int));
        ConstructorInfo constructor = type.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Single();
        ParameterInfo[] parameters = constructor.GetParameters();
        foreach (int index in new[] { 2, 3 })
        {
            Check(
                parameters[index].IsOptional && parameters[index].HasDefaultValue && parameters[index].DefaultValue is null,
                "native explicit callback null reflection default"
            );
        }
        VolumePropertyState owner = State();
        VolumePropertyState.Resolver<int> resolver = (VolumePropertyState _, ref int value) => value++;
        object binding = constructor.Invoke(new object[] { owner, resolver, Type.Missing, Type.Missing });
        Check(
            Field<object>(binding, "_collect") is null && Field<object>(binding, "_select") is null,
            "default binder passes explicit null callbacks"
        );
        Check(ReferenceEquals(Field<VolumePropertyState>(binding, "_owner"), owner), "default binder retains owner");
        Call(binding, "Bind", new RenderStack());
        Call(binding, "Dispose");
    }

    private static void DirectFloat()
    {
        var parameter = new VolumeFloat(20f, true);
        var state = State(parameter);
        var value = Value(10f);
        int resolveCalls = 0;
        state.Add(value, (VolumePropertyState owner, ref float staged) =>
        {
            resolveCalls++;
            staged = owner.Resolve(parameter, staged);
        });
        Check(Bindings(state).Count == 1 && Count(value) == 1 && Subscribers(value) == 1, "direct add binds and subscribes immediately");
        Check(state.BaselineChanged(), "direct new source marks baseline dirty");
        state.Reset();
        state.Blend(Property(parameter), 1, 0, 0.25f);
        state.Stage();
        state.Evaluate();
        state.Apply();
        Check(value.Current == 12.5f && resolveCalls == 1, "actual linear parameter resolves staged value");
        value.Baseline = 30f;
        Check(value.Current == 12.5f && state.BaselineChanged(), "baseline change while applied keeps current and dirties state");
        state.Stage();
        state.Evaluate();
        state.Apply();
        Check(value.Current == 27.5f, "staging refreshes changed baseline");
        state.Enabled = false;
        Check(
            Count(value) == 0 && value.Current == 30f && Subscribers(value) == 1,
            "disable releases current but preserves baseline subscription"
        );
        state.Enabled = true;
        Check(Count(value) == 1 && state.BaselineChanged(), "enable restores binding and dirties owner");
        state.Dispose();
        Check(
            Count(value) == 0 && Subscribers(value) == 0 && Bindings(state).Count == 0 && value.Current == 30f,
            "dispose unsubscribes and unbinds"
        );
        value.Baseline = 40f;
        Check(!state.BaselineChanged(), "disposed source no longer dirties owner");
        var empty = State();
        int calls = 0;
        empty.Add<float>((VolumeValue<float>)null, (VolumePropertyState _, ref float staged) => calls++);
        empty.Stage();
        empty.Evaluate();
        empty.Apply();
        empty.Bind(new RenderStack());
        Check(Bindings(empty).Count == 1 && calls == 0, "null direct source retains empty binding");
        var noResolver = State();
        var bound = Value(1f);
        noResolver.Add(bound, null);
        Throws<NullReferenceException>(() => noResolver.Evaluate(), "null resolver accepted until nonempty evaluation");
        noResolver.Dispose();
        var emptyResolver = State();
        emptyResolver.Add<float>((VolumeValue<float>)null, null);
        emptyResolver.Evaluate();
        Check(true, "null resolver on empty entries is never invoked");
        var disabled = State();
        disabled.Enabled = false;
        var inactive = Value(2f);
        disabled.Add(inactive, (VolumePropertyState _, ref float staged) => { });
        Check(Count(inactive) == 0 && Subscribers(inactive) == 1, "adding to disabled owner only subscribes");
        disabled.Enabled = true;
        Check(Count(inactive) == 1, "enabling previously added source binds once");
        disabled.Dispose();
    }

    private static void CollectAndSelect()
    {
        var state = State();
        var a = Value(1f);
        var b = Value(2f);
        var stack = new RenderStack();
        var selected = new List<VolumeValue<float>> { null, a, a, b, null, b };
        List<VolumeValue<float>> collected = null;
        int collections = 0;
        state.Add<float>(
            (VolumePropertyState _, ref float staged) => staged += 5f,
            (actual, values) =>
            {
                Check(ReferenceEquals(actual, stack), "collector stack identity");
                collections++;
                collected = values;
                values.AddRange(selected);
            }
        );
        Check(collections == 0 && Count(a) == 0, "collector add defers collection");
        state.Bind(stack);
        Check(
            collections == 1 && collected.Count == 2 && ReferenceEquals(collected[0], a) && ReferenceEquals(collected[1], b),
            "collection removes null and duplicate references in order"
        );
        Check(Count(a) == 1 && Count(b) == 1 && Subscribers(a) == 1 && Subscribers(b) == 1, "unique sources bind once");
        ClearDirty(state);
        Check(!state.BaselineChanged(), "refresh does not rerun collector");
        state.Bind(stack);
        Check(!state.BaselineChanged() && Subscribers(a) == 1, "identical ordered entries skip rebind and dirtiness");
        selected.Clear();
        selected.Add(b);
        selected.Add(a);
        state.Bind(stack);
        Check(
            state.BaselineChanged() && Count(a) == 1 && Count(b) == 1 && Subscribers(a) == 1,
            "order change dirties without changing memberships"
        );
        ClearDirty(state);
        selected.Clear();
        selected.Add(b);
        state.Bind(stack);
        Check(Count(a) == 0 && Subscribers(a) == 0 && Count(b) == 1, "removed source is unsubscribed and unbound");
        state.Dispose();
        Check(Count(b) == 0 && Subscribers(b) == 0 && collected.Count == 0, "collector disposal clears cached list");

        var selector = State();
        VolumeValue<int> source = Value(3);
        int selects = 0;
        selector.Add<int>(
            actual =>
            {
                selects++;
                Check(ReferenceEquals(actual, stack), "selector stack identity");
                return source;
            },
            (VolumePropertyState _, ref int staged) => staged += 7
        );
        Check(selects == 0, "selector add is deferred");
        selector.Bind(null);
        Check(selects == 0 && !selector.BaselineChanged(), "null stack avoids invoking selector");
        selector.Bind(stack);
        Check(selects == 1 && Count(source) == 1 && Subscribers(source) == 1, "bind falls through interface refresh to selector");
        ClearDirty(selector);
        int refreshed = selects;
        Check(!selector.BaselineChanged() && selects == refreshed + 1, "baseline polling refreshes selector");
        var old = source;
        source = Value(20);
        Check(selector.BaselineChanged(), "changed selector source dirties owner");
        Check(Count(old) == 0 && Subscribers(old) == 0 && Count(source) == 1, "selector switches subscriptions");
        selector.Bind(null);
        Check(Count(source) == 0 && Subscribers(source) == 0, "null stack clears existing selected source");
        selector.Dispose();
        var both = State();
        var selectedValue = Value(100f);
        var collectedValue = Value(200f);
        object binding = Binding<float>(
            both,
            (VolumePropertyState _, ref float staged) => { },
            (_, values) => values.Add(collectedValue),
            _ => selectedValue
        );
        Call(binding, "Bind", stack);
        Check(Count(collectedValue) == 1 && Count(selectedValue) == 0, "collector takes precedence during bind");
        Call(binding, "Refresh", stack);
        Check(Count(collectedValue) == 0 && Count(selectedValue) == 1, "explicit refresh uses selector even when collector exists");
        Call(binding, "Dispose");
        object noCallbacks = Binding<float>(both, null);
        Call(noCallbacks, "Bind", stack);
        Call(noCallbacks, "Refresh", stack);
        Check(Field<VolumeValue<float>[]>(noCallbacks, "_entries").Length == 0, "absent collector and selector leave entries untouched");
        object direct = Binding<float>(both, null);
        Call(direct, "SetSource", selectedValue);
        ClearDirty(both);
        Call(direct, "SetSource", selectedValue);
        Check(!both.BaselineChanged() && Count(selectedValue) == 1, "same direct source does not rebind");
        Call(direct, "SetSource", new object[] { null });
        Check(Count(selectedValue) == 0 && Subscribers(selectedValue) == 0, "SetSource null clears source");
        Call(direct, "Dispose");
    }

    private static void FailureOrdering()
    {
        var state = State();
        var old = Value(1f);
        var added = Value(2f);
        var stack = new RenderStack();
        bool failCollection = false;
        state.Add<float>(
            (VolumePropertyState _, ref float value) => { },
            (_, values) =>
            {
                values.Add(failCollection ? added : old);
                if (failCollection)
                    throw new Marker();
            }
        );
        state.Bind(stack);
        failCollection = true;
        Throws<Marker>(() => state.Bind(stack), "collector failure propagates");
        object binding = Bindings(state)[0];
        Check(
            Count(old) == 1
                && Count(added) == 0
                && Field<List<VolumeValue<float>>>(binding, "_values")[0] == added
                && Field<VolumeValue<float>[]>(binding, "_entries")[0] == old,
            "failed collector leaves cached entries and partial collection"
        );
        state.Dispose();

        var switching = State();
        VolumeValue<float> current = old = Value(5f);
        added = Value(8f);
        switching.Add<float>(_ => current, (VolumePropertyState _, ref float staged) => staged += 10);
        switching.Bind(stack);
        switching.Stage();
        switching.Evaluate();
        Set(switching, "_mask", 1u);
        switching.Apply();
        old.CurrentChanged += () => throw new Marker();
        current = added;
        Throws<Marker>(() => switching.BaselineChanged(), "release callback failure propagates during switch");
        binding = Bindings(switching)[0];
        Check(
            Count(added) == 1 && Subscribers(added) == 1 && Count(old) == 0 && Subscribers(old) == 0,
            "new source binds before old source release failure"
        );
        Check(ReferenceEquals(Field<VolumeValue<float>[]>(binding, "_entries")[0], old), "failed release skips replacing entries");

        var evaluation = State();
        var x = Value(1);
        var y = Value(2);
        int calls = 0;
        evaluation.Add<int>(
            (VolumePropertyState _, ref int staged) =>
            {
                staged += 10;
                calls++;
                if (calls == 1)
                    throw new Marker();
            },
            (_, values) =>
            {
                values.Add(x);
                values.Add(y);
            }
        );
        evaluation.Bind(stack);
        evaluation.Stage();
        Throws<Marker>(() => evaluation.Evaluate(), "resolver failure propagates");
        Check(x.Staged == 11 && y.Staged == 2 && calls == 1, "resolver ref mutation commits before failure and later entries skipped");
        evaluation.Dispose();

        var applying = State();
        var log = new List<string>();
        var first = new VolumeValue<int>(1, (ref int v) =>
        {
            log.Add("first");
        });
        var second = new VolumeValue<int>(2, (ref int v) =>
        {
            log.Add("second");
        });
        applying.Add<int>(
            (VolumePropertyState _, ref int v) => v += 20,
            (_, values) =>
            {
                values.Add(first);
                values.Add(second);
            }
        );
        applying.Bind(stack);
        applying.Stage();
        applying.Evaluate();
        log.Clear();
        first.CurrentChanged += () => throw new Marker();
        Set(applying, "_mask", 1u);
        Throws<Marker>(() => applying.Apply(), "current callback failure propagates during apply");
        Check(
            first.Current == 21 && second.Current == 2 && string.Join(",", log) == "first",
            "apply commits first current before failure and skips later entries"
        );
        Check(Field<uint>(applying, "_appliedMask") == 0u, "failed apply skips applied mask commit");

        var disabling = State();
        var p = Value(3);
        var q = Value(4);
        disabling.Add<int>(
            (VolumePropertyState _, ref int v) => v += 10,
            (_, values) =>
            {
                values.Add(p);
                values.Add(q);
            }
        );
        disabling.Bind(stack);
        disabling.Stage();
        disabling.Evaluate();
        Set(disabling, "_mask", 7u);
        disabling.Apply();
        p.CurrentChanged += () => throw new Marker();
        Throws<Marker>(() => disabling.Enabled = false, "disable callback failure propagates");
        Check(
            !disabling.Enabled && Count(p) == 0 && Count(q) == 1 && Field<uint>(disabling, "_mask") == 7u,
            "disable commits enabled and partial releases before failure"
        );

        var snapshot = State();
        var firstValue = Value(1);
        var secondValue = Value(2);
        object self = null;
        int visits = 0;
        self = Binding<int>(
            snapshot,
            (VolumePropertyState _, ref int v) =>
            {
                visits++;
                if (visits == 1)
                    Call(self, "SetSource", firstValue);
                v += 1;
            },
            (_, values) =>
            {
                values.Add(firstValue);
                values.Add(secondValue);
            }
        );
        Call(self, "Bind", stack);
        Call(self, "Stage");
        Call(self, "Evaluate", snapshot);
        Check(
            visits == 2 && firstValue.Staged == 2 && secondValue.Staged == 3,
            "evaluation traverses captured entries array across reentrant source replacement"
        );
        Call(self, "Dispose");
    }

    private static void GenericResolution()
    {
        foreach (int baseline in new[] { int.MinValue, -1, 0, int.MaxValue })
        {
            var parameter = new VolumeChoice<int>(17, true);
            var state = State(parameter);
            var value = Value(baseline);
            state.Add(value, (VolumePropertyState owner, ref int v) => v = owner.Resolve(parameter, v));
            Check(state.Resolve(parameter, baseline) == baseline, "unselected choice resolves baseline");
            state.Blend(Property(parameter), 1, 0, 0f);
            state.Stage();
            state.Evaluate();
            state.Apply();
            Check(value.Current == 17 && !state.IsActive(parameter), "choice selection resolves even with zero opacity and inactive state");
            state.Dispose();
            Check(value.Current == baseline, "choice release restores baseline bits");
        }
        var time = new VolumeTime(1f, true);
        var timeState = State(time);
        var clock = Value(23f);
        timeState.Add(clock, (VolumePropertyState owner, ref float v) => v = owner.Resolve(time, v));
        timeState.Blend(Property(time), 1, 0, 0.5f);
        timeState.Stage();
        timeState.Evaluate();
        timeState.Apply();
        Check(clock.Current == 24f, "actual time state preserves unwrapped midnight blend");
        timeState.Dispose();
        var boolState = State();
        var boolean = Value(false);
        boolState.Add(boolean, (VolumePropertyState _, ref bool v) => v = !v);
        boolState.Stage();
        boolState.Evaluate();
        boolState.Apply();
        Check(boolean.Current, "boolean generic binding");
        boolState.Dispose();
        var invalid = State(new VolumeFloat(1));
        Throws<NullReferenceException>(() => invalid.Resolve<float>(null, 0f), "null generic parameter");
        var wrong = new VolumeChoice<int>(1);
        wrong.Index = 0;
        Throws<InvalidCastException>(() => invalid.Resolve(wrong, 0), "generic state cast mismatch");
        wrong.Index = -1;
        Throws<IndexOutOfRangeException>(() => invalid.Resolve(wrong, 0), "generic resolve preserves bounds failure");
    }
}

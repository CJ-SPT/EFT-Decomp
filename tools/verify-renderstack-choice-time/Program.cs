using System;
using System.Collections;
using System.Reflection;
using RenderStackStructure.Volumes;

internal static class Program
{
    private static int _checks;

    private enum Selection
    {
        First = -17,
        Second = 312,
    }

    private readonly record struct Payload(object Reference, int Code);

    private sealed class Foreign<T> : VolumeParameter<T>
    {
        public Foreign(T value)
            : base(value, true, RenderStackVolumeOperation.Set) { }

        internal override VolumeParameter.State CreateState() => throw new InvalidOperationException();

        internal override void LerpInternal(VolumeParameter start, VolumeParameter end, float t) => throw new InvalidOperationException();
    }

    private static void Check(bool condition, string label)
    {
        _checks++;
        if (!condition)
            throw new Exception(label);
    }

    private static void Equal(float actual, float expected, string label)
    {
        Check(float.IsNaN(expected) ? float.IsNaN(actual) : actual == expected, $"{label}: actual={actual}, expected={expected}");
    }

    private static void Throws<TException>(Action action, string label)
        where TException : Exception
    {
        _checks++;
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }
        throw new Exception(label);
    }

    private static VolumeParameter<T>.State State<T>(VolumeParameter<T> parameter) => (VolumeParameter<T>.State)parameter.CreateState();

    private static void Choice<T>(T first, T second, T baseline)
    {
        var a = new VolumeChoice<T>(first, true);
        var b = new VolumeChoice<T>(second, true);
        var result = new VolumeChoice<T>(baseline);
        Check(result.IsChoice && !result.Override && result.Operation == RenderStackVolumeOperation.Set, "choice constructor contract");
        Throws<ArgumentException>(() => result.Operation = RenderStackVolumeOperation.Add, "choice rejects Add operation");
        Check(result.Operation == RenderStackVolumeOperation.Set, "failed choice operation preserves Set");
        foreach (float t in new[] { float.NegativeInfinity, -1f, 0f, 0.49999997f })
        {
            result.LerpInternal(a, new Foreign<T>(baseline), t);
            Check(Equals(result.Value, first), "choice reads start only below threshold");
        }
        foreach (float t in new[] { 0.5f, 1f, 2f, float.PositiveInfinity, float.NaN })
        {
            result.LerpInternal(new Foreign<T>(baseline), b, t);
            Check(Equals(result.Value, second), "choice reads end only at threshold and for NaN");
        }
        Throws<InvalidCastException>(() => result.LerpInternal(new Foreign<T>(first), b, 0f), "choice requires same choice parameter type");
        Throws<NullReferenceException>(() => result.LerpInternal(null, b, 0f), "selected null start throws");
        Throws<NullReferenceException>(() => result.LerpInternal(a, null, 0.5f), "selected null end throws");
        Check(Equals(result.Value, second), "failed Lerp preserves value");

        var state = State(a);
        Check(!state.Active && state.Scale == 1f, "choice state initial status");
        Check(Equals(state.Resolve(baseline), baseline), "unselected state resolves baseline");
        foreach (float opacity in new[] { 0f, -1f, float.NaN, float.NegativeInfinity })
        {
            state.Reset();
            state.Blend(a, opacity, true);
            Check(!state.Active, "nonpositive/NaN opacity leaves state inactive");
            Check(Equals(state.Resolve(baseline), first), "choice still selects at any opacity and ignores add");
            state.Blend(b, 0f, false);
            Check(Equals(state.Resolve(baseline), second), "last choice wins at zero opacity");
        }
        state.Reset();
        state.Blend(a, 0.1f, false);
        state.Blend(b, 0.01f, true);
        Check(state.Active && Equals(state.Resolve(baseline), second), "last choice wins over stronger earlier opacity");
        Throws<InvalidCastException>(
            () => state.Blend(new Foreign<T>(first), 1f, false),
            "choice accumulation requires same concrete choice type"
        );
        Check(Equals(state.Resolve(baseline), second), "failed accumulation preserves prior selection");
        state.Reset();
        Throws<NullReferenceException>(() => state.Blend(null, 1f, false), "null choice accumulation throws");
        Check(state.Active && Equals(state.Resolve(baseline), baseline), "base activation precedes failed accumulation");
        state.Reset();
        Check(!state.Active && Equals(state.Resolve(baseline), baseline), "choice reset clears selection and activity");
        var value = state.GetType().GetProperty("Value", BindingFlags.Public | BindingFlags.Instance).GetValue(state);
        Check(Equals(value, default(T)), "choice reset clears stored generic value");
        var selected = state.GetType().GetProperty("Selected", BindingFlags.Public | BindingFlags.Instance).GetValue(state);
        Check(Equals(selected, false), "choice reset clears Selected");
        a.Index = 0;
        Check(Equals(a.Resolve(new VolumePropertyState(state), baseline), baseline), "generic Resolve integrates choice state");
    }

    private static void TimeInterpolation()
    {
        var result = new VolumeTime(99f, true);
        var start = new VolumeTime(23f);
        var end = new VolumeTime(1f);
        Check(result.Override && !result.IsChoice && result.Operation == RenderStackVolumeOperation.Set, "time constructor contract");
        result.LerpInternal(start, end, 0.5f);
        Equal(result.Value, 0f, "Set crosses midnight through zero");
        result.LerpInternal(end, start, 0.5f);
        Equal(result.Value, 0f, "Set crosses midnight in reverse");
        result.LerpInternal(new VolumeTime(0f), new VolumeTime(12f), 0.5f);
        Equal(result.Value, 6f, "half-day tie takes positive arc");
        result.LerpInternal(new VolumeTime(12f), new VolumeTime(0f), 0.5f);
        Equal(result.Value, 18f, "negative half-day tie also takes positive arc");
        result.LerpInternal(start, end, 2f);
        Equal(result.Value, 3f, "Set extrapolation wraps");
        result.LerpInternal(new VolumeTime(-1f), new VolumeTime(-1f), 0f);
        Equal(result.Value, 23f, "Set normalizes baseline even with zero interpolation");
        result.Operation = RenderStackVolumeOperation.Add;
        result.LerpInternal(start, end, 0.5f);
        Equal(result.Value, 12f, "Add uses linear hours");
        result.LerpInternal(start, end, 2f);
        Equal(result.Value, -21f, "Add extrapolates without wrapping");
        result.Operation = (RenderStackVolumeOperation)127;
        result.LerpInternal(start, end, 0.5f);
        Equal(result.Value, 0f, "only exact Add enum value takes linear path");
        result.LerpInternal(start, end, float.NaN);
        Equal(result.Value, float.NaN, "Set NaN interpolation propagates");
        result.Value = 7f;
        Throws<InvalidCastException>(() => result.LerpInternal(new Foreign<float>(4f), null, 0f), "invalid start cast precedes null end");
        Throws<NullReferenceException>(
            () => result.LerpInternal(null, new Foreign<float>(4f), 0f),
            "null start read precedes invalid end cast"
        );
        Throws<InvalidCastException>(
            () => result.LerpInternal(start, new Foreign<float>(4f), 0f),
            "time interpolation requires VolumeTime end"
        );
        Equal(result.Value, 7f, "failed time interpolation preserves value");
        for (int hour = -48; hour <= 48; hour++)
        {
            result.LerpInternal(new VolumeTime(hour), new VolumeTime(hour + 1f), 0.5f);
            float expected = ((hour % 24) + 24.5f) % 24f;
            Equal(result.Value, expected, "unit-hour circular interpolation grid");
        }
    }

    private static void TimeState()
    {
        var parameter = new VolumeTime(1f);
        var state = State(parameter);
        Equal(state.Resolve(23f), 23f, "empty time state preserves baseline");
        Check(!state.Active && state.Scale == 1f, "time state default status");
        state.Blend(parameter, 0.5f, false);
        Equal(state.Resolve(23f), 24f, "time resolution keeps unwrapped midnight result");
        Equal(state.Resolve(23f), 24f, "time Resolve does not consume steps");
        state.Blend(new VolumeTime(4f), 0.5f, true);
        Equal(state.Resolve(23f), 26f, "time replay preserves Set then Add order");
        parameter.Value = 17f;
        Equal(state.Resolve(23f), 26f, "accumulation snapshots source value");
        state.Reset();
        state.Blend(new VolumeTime(4f), 0.5f, true);
        state.Blend(new VolumeTime(1f), 0.5f, false);
        Equal(state.Resolve(23f), 25f, "Add then Set has different circular result");
        state.Reset();
        Check(!state.Active, "time Reset clears activity");
        Equal(state.Resolve(-19f), -19f, "time Reset clears steps and preserves arbitrary baseline");
        state.Blend(new VolumeTime(5f), 0f, true);
        Check(!state.Active, "zero time opacity stays inactive");
        Equal(state.Resolve(7f), 7f, "zero time step still replays");
        state.Blend(new VolumeTime(2f), -2f, true);
        Check(!state.Active, "negative time opacity stays inactive");
        Equal(state.Resolve(7f), 3f, "negative additive opacity remains effective");
        Throws<InvalidCastException>(() => state.Blend(new Foreign<float>(9f), 1f, false), "time accumulation requires VolumeTime");
        Check(state.Active, "time activation precedes invalid cast");
        Equal(state.Resolve(7f), 3f, "failed time accumulation does not append");
        Throws<NullReferenceException>(() => state.Blend(null, 1f, true), "null time accumulation throws");
        Equal(state.Resolve(7f), 3f, "failed null time accumulation does not append");
        state.Reset();
        for (int i = 0; i < 257; i++)
            state.Blend(new VolumeTime(0.5f), 0.5f, true);
        Equal(state.Resolve(0f), 64.25f, "time step list grows and preserves every additive entry");
        var steps = (IList)state.GetType().GetField("_steps", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(state);
        Check(steps.Count == 257, "all time steps retained");
        object step = steps[256];
        Equal((float)step.GetType().GetField("Value").GetValue(step), 0.5f, "Step constructor stores value");
        Equal((float)step.GetType().GetField("Opacity").GetValue(step), 0.5f, "Step constructor stores opacity");
        Check((bool)step.GetType().GetField("Add").GetValue(step), "Step constructor stores Add");
        state.Reset();
        state.Blend(new VolumeTime(float.PositiveInfinity), 0f, true);
        Equal(state.Resolve(1f), float.NaN, "zero opacity does not skip nonfinite steps");
        state.Reset();
        state.Blend(new VolumeTime(8f), float.NaN, false);
        Check(!state.Active, "NaN time opacity leaves state inactive");
        Equal(state.Resolve(1f), float.NaN, "NaN time opacity still replays");
        parameter.Index = 0;
        Equal(parameter.Resolve(new VolumePropertyState(state), 1f), float.NaN, "generic Resolve integrates time state");
    }

    public static void Main()
    {
        Choice(false, true, false);
        Choice(Selection.First, Selection.Second, (Selection)97);
        Choice("first", "second", "baseline");
        Choice<object>(new object(), null, new object());
        Choice(new Payload(new object(), -1), new Payload(new object(), 42), default);
        TimeInterpolation();
        TimeState();
        Console.WriteLine($"RENDERSTACK_CHOICE_TIME_OK checks={_checks}");
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using RenderStackStructure.Core;
using RenderStackStructure.Volumes;

internal static class Program
{
    private static int checks;
    private static Type bindingType;
    private const BindingFlags Fields = BindingFlags.Instance | BindingFlags.NonPublic;

    private sealed class Marker : Exception { }

    private sealed class ParameterState : VolumeParameter.State
    {
        internal readonly List<string> Log;
        internal readonly string Name;
        internal bool Fail;
        internal Action Action = null;

        internal ParameterState(string name, List<string> log)
        {
            Name = name;
            Log = log;
        }

        public override float Scale
        {
            get
            {
                Log.Add("scale:" + Name);
                return -3.25f;
            }
        }

        public override void Reset()
        {
            Log.Add("reset:" + Name);
            if (Fail)
                throw new Marker();
            base.Reset();
        }

        protected override void Accumulate(VolumeParameter parameter, float opacity, bool add)
        {
            Log.Add("blend:" + Name + ":" + parameter.Index + ":" + opacity + ":" + add);
            Action?.Invoke();
            if (Fail)
                throw new Marker();
        }
    }

    private static void Check(bool value, string name)
    {
        checks++;
        if (!value)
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

    private static T Get<T>(object value, string field) => (T)value.GetType().GetField(field, Fields).GetValue(value);

    private static void Set(object value, string field, object item) => value.GetType().GetField(field, Fields).SetValue(value, item);

    private static RenderStackVolumeProperty Property(params VolumeParameter[] values) =>
        new RenderStackVolumeProperty { Read = () => values };

    private static VolumeParameter Parameter(int index, VolumeParameter.State state) =>
        new VolumeParameter { Index = index, Factory = () => state };

    private static object Binding(Action<string, object> callback)
    {
        if (bindingType == null)
        {
            Type contract = typeof(VolumePropertyState).GetNestedType("IBinding", BindingFlags.NonPublic);
            AssemblyBuilder assembly = AssemblyBuilder.DefineDynamicAssembly(
                new AssemblyName("VolumeStateCallbacks"),
                AssemblyBuilderAccess.Run
            );
            assembly.SetCustomAttribute(
                new CustomAttributeBuilder(
                    typeof(IgnoresAccessChecksToAttribute).GetConstructor(new[] { typeof(string) }),
                    new object[] { typeof(Program).Assembly.GetName().Name }
                )
            );
            TypeBuilder type = assembly
                .DefineDynamicModule("Callbacks")
                .DefineType("Binding", TypeAttributes.Public | TypeAttributes.Sealed);
            type.AddInterfaceImplementation(contract);
            FieldBuilder handler = type.DefineField("Handler", typeof(Action<string, object>), FieldAttributes.Public);
            type.DefineDefaultConstructor(MethodAttributes.Public);
            foreach (MethodInfo method in contract.GetMethods())
            {
                ParameterInfo[] parameters = method.GetParameters();
                Type[] arguments = Array.ConvertAll(parameters, parameter => parameter.ParameterType);
                MethodBuilder implementation = type.DefineMethod(
                    method.Name,
                    MethodAttributes.Public | MethodAttributes.Virtual | MethodAttributes.Final,
                    typeof(void),
                    arguments
                );
                ILGenerator il = implementation.GetILGenerator();
                il.Emit(OpCodes.Ldarg_0);
                il.Emit(OpCodes.Ldfld, handler);
                il.Emit(OpCodes.Ldstr, method.Name);
                if (arguments.Length == 0)
                    il.Emit(OpCodes.Ldnull);
                else
                {
                    il.Emit(OpCodes.Ldarg_1);
                    if (arguments[0].IsValueType)
                        il.Emit(OpCodes.Box, arguments[0]);
                }
                il.Emit(OpCodes.Callvirt, typeof(Action<string, object>).GetMethod("Invoke"));
                il.Emit(OpCodes.Ret);
                type.DefineMethodOverride(implementation, method);
            }
            bindingType = type.CreateType();
        }
        object result = Activator.CreateInstance(bindingType);
        bindingType.GetField("Handler").SetValue(result, callback);
        return result;
    }

    private static IList Bindings(VolumePropertyState state) => (IList)Get<object>(state, "_bindings");

    private static void Dirty(VolumePropertyState state) =>
        typeof(VolumePropertyState).GetMethod("OnBaselineChanged", Fields).Invoke(state, null);

    public static void Main()
    {
        var log = new List<string>();
        var first = new ParameterState("a", log);
        var second = new ParameterState("b", log);
        var a = Parameter(0, first);
        var b = Parameter(1, second);
        var property = Property(a, b);
        var state = new VolumePropertyState(property);
        Check(state.Enabled && !Get<bool>(state, "_applyWithoutOverrides"), "constructor flags");
        Check(ReferenceEquals(state[a], first) && ReferenceEquals(state[b], second), "constructor state factories");
        Check(!state.IsActive(a), "inactive lookup");
        Check(state.Scale(a) == -3.25f && log[0] == "scale:a", "virtual scale");
        Throws<NullReferenceException>(
            () =>
            {
                _ = state[null];
            },
            "null parameter"
        );
        Throws<IndexOutOfRangeException>(
            () =>
            {
                _ = state[Parameter(-1, first)];
            },
            "negative index"
        );
        Throws<IndexOutOfRangeException>(() => state.IsActive(Parameter(2, first)), "large index");
        Throws<NullReferenceException>(() => new VolumePropertyState(null), "null property");
        Throws<NullReferenceException>(() => new VolumePropertyState(Property((VolumeParameter)null)), "null entry");
        int factoryCalls = 0;
        Throws<Marker>(
            () =>
                new VolumePropertyState(
                    Property(
                        new VolumeParameter
                        {
                            Factory = () =>
                            {
                                factoryCalls++;
                                return first;
                            },
                        },
                        new VolumeParameter { Factory = () => throw new Marker() }
                    )
                ),
            "factory failure"
        );
        Check(factoryCalls == 1, "factory order");
        var nullable = new VolumePropertyState(Property(Parameter(0, null)));
        Check(nullable[a] == null, "null state factory retained");
        Throws<NullReferenceException>(() => nullable.IsActive(a), "null active entry");
        Throws<NullReferenceException>(() => nullable.Scale(a), "null scale entry");

        var callbacks = new List<string>();
        var stack = new RenderStack();
        Bindings(state)
            .Add(
                Binding(
                    (name, value) =>
                    {
                        callbacks.Add("one:" + name);
                        if (name == "Bind")
                            Check(ReferenceEquals(value, stack), "bound argument");
                        if (name == "Evaluate")
                            Check(ReferenceEquals(value, state), "evaluation argument");
                    }
                )
            );
        Bindings(state).Add(Binding((name, value) => callbacks.Add("two:" + name)));
        state.Bind(stack);
        Check(ReferenceEquals(Get<RenderStack>(state, "_stack"), stack), "stack stored before callback");
        state.Stage();
        Check(string.Join(",", callbacks) == "one:Bind,two:Bind,one:Stage,two:Stage", "binding and staging order");
        callbacks.Clear();
        Check(!state.BaselineChanged(), "clean refresh");
        Check(string.Join(",", callbacks) == "one:Refresh,two:Refresh", "refresh all bindings");
        Dirty(state);
        Check(state.BaselineChanged(), "dirty refresh result");
        callbacks.Clear();
        state.Evaluate();
        Check(!Get<bool>(state, "_baselineDirty") && Get<bool>(state, "_applyBaseline"), "evaluation consumes dirtiness");
        state.Apply();
        Check(!Get<bool>(state, "_applyBaseline"), "apply consumes baseline request");
        Check(string.Join(",", callbacks) == "one:Evaluate,two:Evaluate,one:Apply,two:Apply", "evaluate apply order");
        callbacks.Clear();
        state.Apply();
        Check(callbacks.Count == 0, "unchanged clean apply skipped");
        Set(state, "_mask", 4u);
        state.Apply();
        Check(Get<uint>(state, "_appliedMask") == 4u && callbacks.Count == 2, "new mask applied");
        callbacks.Clear();
        state.Reset();
        state.Apply();
        Check(Get<uint>(state, "_appliedMask") == 0u && callbacks.Count == 2, "removed overrides applied once");
        callbacks.Clear();
        state.Apply();
        Check(callbacks.Count == 0, "removed overrides stop applying");

        log.Clear();
        state.Blend(property, 1u, 2u, -0.5f);
        Check(Get<uint>(state, "_mask") == 3u, "blend unions masks");
        Check(log.Count == 2 && log[0] == "blend:a:0:-0.5:False" && log[1] == "blend:b:1:-0.5:True", "blend set and add dispatch");
        Check(!state.IsActive(a), "negative blend remains inactive");
        state.Blend(property, 1, 0, float.NaN);
        Check(!state.IsActive(a), "nan remains inactive");
        state.Blend(property, 1, 0, float.Epsilon);
        Check(state.IsActive(a), "positive blend activates");
        state.Blend(property, 1, 0, -1);
        Check(state.IsActive(a), "active remains active");
        log.Clear();
        state.Blend(property, 0, 0, 1);
        Check(log.Count == 0, "unselected parameters skipped");
        Throws<NullReferenceException>(() => state.Blend(null, 8, 16, 1), "null blend property");
        Check(Get<uint>(state, "_mask") == 27u, "mask write precedes property failure");
        var longParameters = new VolumeParameter[34];
        for (int i = 0; i < longParameters.Length; i++)
            longParameters[i] = Parameter(i, new ParameterState(i.ToString(), log));
        var wrapped = new VolumePropertyState(Property(longParameters));
        log.Clear();
        wrapped.Blend(Property(longParameters), 1, 0, 1);
        Check(log.Count == 2 && log[0].StartsWith("blend:0:") && log[1].StartsWith("blend:32:"), "mask shift wraps at thirty two");
        first.Fail = true;
        log.Clear();
        Set(state, "_mask", 7u);
        Set(state, "_appliedMask", 9u);
        Throws<Marker>(() => state.Reset(), "reset callback failure");
        Check(Get<uint>(state, "_mask") == 0u && Get<uint>(state, "_appliedMask") == 9u && log.Count == 1, "reset failure order");
        first.Fail = false;
        state.Reset();
        Check(!first.Active && !second.Active, "reset all states");

        callbacks.Clear();
        Set(state, "_mask", 7u);
        Set(state, "_appliedMask", 9u);
        Set(state, "_applyBaseline", true);
        Dirty(state);
        state.Enabled = false;
        Check(
            !state.Enabled
                && Get<uint>(state, "_mask") == 0u
                && Get<uint>(state, "_appliedMask") == 0u
                && !Get<bool>(state, "_applyBaseline")
                && !Get<bool>(state, "_baselineDirty"),
            "disable clears masks and baseline flags"
        );
        Check(string.Join(",", callbacks) == "one:SetEnabled,two:SetEnabled", "enable callbacks");
        callbacks.Clear();
        state.Enabled = false;
        Check(callbacks.Count == 0, "equal enabled value no op");
        state.Enabled = true;
        Check(Get<bool>(state, "_baselineDirty"), "enable dirties baseline");

        var failure = new VolumePropertyState(Property());
        Bindings(failure).Add(Binding((name, value) => throw new Marker()));
        Set(failure, "_mask", 11u);
        Set(failure, "_appliedMask", 13u);
        Set(failure, "_applyBaseline", true);
        Throws<Marker>(() => failure.Enabled = false, "enable callback failure");
        Check(
            !failure.Enabled
                && Get<uint>(failure, "_mask") == 11u
                && Get<uint>(failure, "_appliedMask") == 13u
                && Get<bool>(failure, "_applyBaseline"),
            "enabled flag commits before callback, trailing resets skipped"
        );
        Throws<Marker>(() => failure.Bind(stack), "bind callback failure");
        Check(ReferenceEquals(Get<RenderStack>(failure, "_stack"), stack), "failed binding retains stack");
        Dirty(failure);
        Throws<Marker>(() => failure.Evaluate(), "evaluation callback failure");
        Check(
            !Get<bool>(failure, "_baselineDirty") && Get<bool>(failure, "_applyBaseline"),
            "evaluation flags commit before callback failure"
        );
        Throws<Marker>(() => failure.Apply(), "apply callback failure");
        Check(
            !Get<bool>(failure, "_applyBaseline") && Get<uint>(failure, "_appliedMask") == 13u,
            "failed apply clears baseline but retains old applied mask"
        );
        Dirty(failure);
        Throws<Marker>(() => failure.Dispose(), "dispose callback failure");
        Check(
            Bindings(failure).Count == 1
                && Get<bool>(failure, "_baselineDirty")
                && ReferenceEquals(Get<RenderStack>(failure, "_stack"), stack),
            "failed dispose preserves trailing fields"
        );
        Bindings(failure).Clear();

        var mutation = new VolumePropertyState(Property());
        Bindings(mutation).Add(Binding((name, value) => Bindings(mutation).Add(Binding((_, _) => { }))));
        Throws<InvalidOperationException>(() => mutation.Stage(), "list enumeration detects callback mutation");
        var nullBinding = new VolumePropertyState(Property());
        Bindings(nullBinding).Add(null);
        Throws<NullReferenceException>(() => nullBinding.Stage(), "null binding failure");
        var unconditional = new VolumePropertyState(Property(), true);
        int applyCalls = 0;
        Bindings(unconditional)
            .Add(
                Binding(
                    (name, value) =>
                    {
                        if (name == "Apply")
                            applyCalls++;
                    }
                )
            );
        unconditional.Apply();
        unconditional.Apply();
        Check(applyCalls == 2, "apply without overrides");
        callbacks.Clear();
        state.Dispose();
        Check(
            string.Join(",", callbacks) == "one:Dispose,two:Dispose"
                && Bindings(state).Count == 0
                && Get<RenderStack>(state, "_stack") == null
                && !Get<bool>(state, "_baselineDirty")
                && !Get<bool>(state, "_applyBaseline"),
            "successful disposal"
        );
        Check(state.Enabled, "disposal preserves enabled");
        state.Dispose();
        Check(Bindings(state).Count == 0, "empty disposal repeat");

        foreach (int start in new[] { int.MinValue, -1, 0, int.MaxValue })
        foreach (int count in new[] { int.MinValue, -1, 0, int.MaxValue })
        {
            var range = new VolumePropertySet.Range(start, count);
            Check(range.Start == start && range.Count == count, "range preserves bits");
            var player = new RenderStackPlayerVolume();
            var playerRange = new VolumePropertySet.PlayerRange(player, range);
            Check(
                ReferenceEquals(playerRange.Volume, player) && playerRange.Range.Start == start && playerRange.Range.Count == count,
                "player range stores reference and value"
            );
        }
        var set = (VolumePropertySet)RuntimeHelpers.GetUninitializedObject(typeof(VolumePropertySet));
        var globalProperty = typeof(VolumePropertySet).GetProperty("GlobalRange");
        globalProperty.SetValue(set, new VolumePropertySet.Range(-7, int.MaxValue));
        Check(set.GlobalRange.Start == -7 && set.GlobalRange.Count == int.MaxValue, "global range value getter setter");
        var ranges = new[] { new VolumePropertySet.Range(4, 2) };
        typeof(VolumePropertySet).GetProperty("Ranges").SetValue(set, ranges);
        Check(ReferenceEquals(set.Ranges, ranges), "range setter retains array");
        typeof(VolumePropertySet).GetProperty("Ranges").SetValue(set, null);
        Check(set.Ranges == null, "ranges accepts null");
        var players = new List<VolumePropertySet.PlayerRange>();
        Set(set, "_players", players);
        Check(ReferenceEquals(set.Players, players), "players exposes existing list");
        Type entry = typeof(VolumePropertySet).GetNestedType("StateEntry", BindingFlags.NonPublic);
        object stateEntry = Activator.CreateInstance(entry, new object[] { state });
        Check(
            ReferenceEquals(entry.GetField("State").GetValue(stateEntry), state)
                && (uint)entry.GetField("Mask").GetValue(stateEntry) == 0
                && (uint)entry.GetField("LocalMask").GetValue(stateEntry) == 0,
            "state entry constructor"
        );
        Console.WriteLine("RENDERSTACK_VOLUME_STATE_MANAGED_OK checks=" + checks);
    }
}

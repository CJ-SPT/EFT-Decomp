using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using RenderStackStructure.Volumes;
using UnityEngine;

internal static class Program
{
    private static int _checks;

    private static void Check(bool condition, string label)
    {
        _checks++;
        if (!condition)
        {
            throw new InvalidOperationException(label);
        }
    }

    private static void Throws<T>(Action action, string label)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T)
        {
            Check(true, label);
            return;
        }
        throw new InvalidOperationException(label);
    }

    private sealed class Probe : VolumeParameter<float>
    {
        public bool Choice;
        public bool Fail;
        public int ChoiceReads;
        public readonly List<(VolumeParameter Start, VolumeParameter End, float T)> Calls = new();

        public Probe(float value, bool enabled = false, RenderStackVolumeOperation operation = RenderStackVolumeOperation.Set)
            : base(value, enabled, operation) { }

        public override bool IsChoice
        {
            get
            {
                ChoiceReads++;
                return Choice;
            }
        }

        internal override VolumeParameter.State CreateState() => new CaptureState();

        internal override void LerpInternal(VolumeParameter start, VolumeParameter end, float t)
        {
            Calls.Add((start, end, t));
            if (Fail)
            {
                throw new ApplicationException();
            }
            Value = ((VolumeParameter<float>)start).Value;
        }
    }

    private sealed class CaptureState : VolumeParameter<float>.State
    {
        public int Calls;
        public bool Fail;
        public VolumeParameter Last;

        protected override void Accumulate(VolumeParameter parameter, float opacity, bool add)
        {
            Calls++;
            Last = parameter;
            if (Fail)
            {
                throw new ApplicationException();
            }
        }

        public override float Resolve(float baseline) => baseline + 3f;
    }

    private sealed class TextParameter : VolumeParameter<string>
    {
        public TextParameter(string value)
            : base(value, false, RenderStackVolumeOperation.Set) { }

        internal override VolumeParameter.State CreateState() => throw new NotSupportedException();

        internal override void LerpInternal(VolumeParameter start, VolumeParameter end, float t) => throw new NotSupportedException();
    }

    // Populate the original Boolean storage with every representative raw byte.
    // Reflection's ordinary Boolean conversion would normalize these test inputs.
    private static Action<object, byte> RawBooleanWriter(FieldInfo field)
    {
        var method = new DynamicMethod("WriteRawBoolean", typeof(void), new[] { typeof(object), typeof(byte) }, field.DeclaringType, true);
        ILGenerator il = method.GetILGenerator();
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Castclass, field.DeclaringType);
        il.Emit(OpCodes.Ldarg_1);
        il.Emit(OpCodes.Stfld, field);
        il.Emit(OpCodes.Ret);
        return (Action<object, byte>)method.CreateDelegate(typeof(Action<object, byte>));
    }

    private static Func<object, byte> RawBooleanReader(FieldInfo field)
    {
        var method = new DynamicMethod("ReadRawBoolean", typeof(byte), new[] { typeof(object) }, field.DeclaringType, true);
        ILGenerator il = method.GetILGenerator();
        il.Emit(OpCodes.Ldarg_0);
        il.Emit(OpCodes.Castclass, field.DeclaringType);
        il.Emit(OpCodes.Ldfld, field);
        il.Emit(OpCodes.Conv_U1);
        il.Emit(OpCodes.Ret);
        return (Func<object, byte>)method.CreateDelegate(typeof(Func<object, byte>));
    }

    private static void RawBooleanNormalization()
    {
        FieldInfo activeField = typeof(VolumeParameter.State).GetField(
            "Active__BackingField",
            BindingFlags.Instance | BindingFlags.NonPublic
        );
        Action<object, byte> writeActive = RawBooleanWriter(activeField);
        Func<object, byte> readActive = RawBooleanReader(activeField);
        byte[] bytes = { 0, 1, 2, 127, 128, 255 };
        foreach (byte bits in bytes)
        foreach (float opacity in new[] { -1f, 0f, float.NaN, 1f, float.PositiveInfinity })
        {
            var state = new CaptureState();
            writeActive(state, bits);
            Check(readActive(state) == bits, "raw activity setup preserves byte");
            byte expected = bits != 0 || opacity > 0f ? (byte)1 : (byte)0;
            state.Blend(null, opacity, false);
            Check(readActive(state) == expected, "native OR/SETNE canonicalizes activity");
            Check(state.Calls == 1, "raw activity never skips accumulation");
            writeActive(state, bits);
            state.Fail = true;
            Throws<ApplicationException>(() => state.Blend(null, opacity, true), "raw activity accumulation failure");
            Check(readActive(state) == expected, "activity normalized before failed accumulation");
        }
        FieldInfo overrideField = typeof(VolumeParameter).GetField("_override", BindingFlags.Instance | BindingFlags.NonPublic);
        Action<object, byte> writeOverride = RawBooleanWriter(overrideField);
        Func<object, byte> readOverride = RawBooleanReader(overrideField);
        foreach (byte previous in bytes)
        foreach (byte selected in bytes)
        {
            var target = new Probe(0f);
            var endpoint = new Probe(1f);
            writeOverride(target, previous);
            writeOverride(endpoint, selected);
            Check(readOverride(target) == previous && readOverride(endpoint) == selected, "raw override setup preserves bytes");
            bool changed = target.Lerp(endpoint, endpoint, 0f);
            byte expected = selected == 0 ? (byte)0 : (byte)1;
            Check(readOverride(target) == expected, "native SETNE canonicalizes selected override");
            Check(changed == (expected != previous), "change return compares original stored override byte");
            Check(target.Calls.Count == (selected == 0 ? 0 : 1), "noncanonical selected override is enabled");
            Check(readOverride(endpoint) == selected, "selection leaves endpoint override byte unchanged");
        }
    }

    private sealed class RecordingLinear : VolumeLinearParameter<float>
    {
        public bool FailPack;
        public bool FailUnpack;
        public readonly List<string> Events = new();
        public readonly List<float> Packed = new();
        public readonly List<Vector4> Unpacked = new();

        public RecordingLinear(float value)
            : base(value, false, RenderStackVolumeOperation.Set) { }

        protected override Vector4 Pack(float value)
        {
            Events.Add("Pack");
            Packed.Add(value);
            if (FailPack)
            {
                throw new ApplicationException("Pack");
            }
            return new Vector4(value, 0f, 0f, 0f);
        }

        protected override float Unpack(Vector4 value)
        {
            Events.Add("Unpack");
            Unpacked.Add(value);
            if (FailUnpack)
            {
                throw new ApplicationException("Unpack");
            }
            return value.x;
        }
    }

    private static void CallbackAndCastOrdering()
    {
        var startFailure = new RecordingLinear(99f);
        Throws<InvalidCastException>(
            () => startFailure.LerpInternal(new VolumeVector4(default), new Probe(20f), 0.25f),
            "start cast precedes Pack"
        );
        Check(startFailure.Events.Count == 0 && startFailure.Value == 99f, "failed start cast leaves callbacks and value untouched");
        Throws<NullReferenceException>(() => startFailure.LerpInternal(null, new Probe(20f), 0.25f), "null start precedes Pack");
        Check(startFailure.Events.Count == 0 && startFailure.Value == 99f, "null start leaves callbacks and value untouched");

        var endFailure = new RecordingLinear(99f);
        Throws<InvalidCastException>(
            () => endFailure.LerpInternal(new Probe(10f), new VolumeVector4(default), 0.25f),
            "Pack start precedes end cast"
        );
        Check(endFailure.Packed.Count == 1 && endFailure.Packed[0] == 10f, "start Pack executes before failed end cast");
        Check(endFailure.Unpacked.Count == 0 && endFailure.Value == 99f, "failed end cast prevents Unpack and value write");

        var packFailure = new RecordingLinear(99f) { FailPack = true };
        Throws<ApplicationException>(
            () => packFailure.LerpInternal(new Probe(10f), new VolumeVector4(default), 0.25f),
            "Pack failure precedes invalid end type"
        );
        Check(
            packFailure.Packed.Count == 1 && packFailure.Unpacked.Count == 0 && packFailure.Value == 99f,
            "Pack failure prevents later calls and value write"
        );
        packFailure.Packed.Clear();
        packFailure.Events.Clear();
        Throws<ApplicationException>(
            () =>
                packFailure.Lerp(
                    new Probe(10f, true, RenderStackVolumeOperation.Add),
                    new Probe(20f, true, RenderStackVolumeOperation.Add),
                    0.75f
                ),
            "Lerp callback failure"
        );
        Check(
            packFailure.Override && packFailure.Operation == RenderStackVolumeOperation.Add,
            "Lerp updates both flags before callback failure"
        );
        Check(
            packFailure.Value == 99f && packFailure.Packed.Count == 1 && packFailure.Unpacked.Count == 0,
            "failed Lerp preserves value after flag updates"
        );

        var unpackFailure = new RecordingLinear(99f) { FailUnpack = true };
        Throws<ApplicationException>(() => unpackFailure.LerpInternal(new Probe(10f), new Probe(20f), 0.25f), "Unpack callback failure");
        Check(
            unpackFailure.Events.Count == 3
                && unpackFailure.Events[0] == "Pack"
                && unpackFailure.Events[1] == "Pack"
                && unpackFailure.Events[2] == "Unpack",
            "ordered Pack/Pack/Unpack callbacks"
        );
        Check(
            unpackFailure.Packed[0] == 10f && unpackFailure.Packed[1] == 20f && unpackFailure.Unpacked[0].x == 12.5f,
            "callbacks receive original endpoints and interpolated vector"
        );
        Check(unpackFailure.Value == 99f, "Unpack failure precedes value write");

        var owner = new RecordingLinear(42f);
        var incoming = new RecordingLinear(20f);
        var state = (VolumeParameter<float>.State)owner.CreateState();
        state.Blend(incoming, 0.25f, false);
        Check(
            owner.Packed.Count == 1 && owner.Packed[0] == 20f && incoming.Events.Count == 0,
            "state uses captured owner's Pack with incoming value"
        );
        Check(state.Resolve(10f) == 12.5f, "captured owner state resolves affine blend");
        Check(
            owner.Packed.Count == 2 && owner.Packed[1] == 10f && owner.Unpacked.Count == 1,
            "state Resolve uses captured owner for both callbacks"
        );
        Check(
            owner.Events.Count == 3 && owner.Events[0] == "Pack" && owner.Events[1] == "Pack" && owner.Events[2] == "Unpack",
            "state callback ordering"
        );
        owner.FailPack = true;
        state.Reset();
        Throws<ApplicationException>(() => state.Blend(incoming, 0.5f, false), "state owner Pack failure");
        Check(state.Active && state.Scale == 1f, "owner Pack failure follows activity update and precedes affine mutation");
    }

    private static void Selection()
    {
        foreach (float t in new[] { -2f, 0f, 0.49999f, 0.5f, 1f, 2f, float.NaN, float.NegativeInfinity, float.PositiveInfinity })
        foreach (bool startExists in new[] { false, true })
        foreach (bool endExists in new[] { false, true })
        foreach (bool startOverride in new[] { false, true })
        foreach (bool endOverride in new[] { false, true })
        foreach (RenderStackVolumeOperation startOperation in new[] { RenderStackVolumeOperation.Set, RenderStackVolumeOperation.Add })
        foreach (RenderStackVolumeOperation endOperation in new[] { RenderStackVolumeOperation.Set, RenderStackVolumeOperation.Add })
        {
            Probe start = startExists ? new Probe(10f, startOverride, startOperation) : null;
            Probe end = endExists ? new Probe(20f, endOverride, endOperation) : null;
            var target = new Probe(99f, true, RenderStackVolumeOperation.Add);
            Probe selected = t < 0.5f ? start : end;
            bool enabled = selected != null && selected.Override;
            RenderStackVolumeOperation operation = enabled ? selected.Operation : RenderStackVolumeOperation.Add;
            bool changed = target.Lerp(start, end, t);
            Check(target.Override == enabled && target.Operation == operation, "selection flags");
            Check(changed == (!enabled || operation != RenderStackVolumeOperation.Add), "change reports only flags");
            Check(target.Calls.Count == (enabled ? 1 : 0), "conditional interpolation");
            if (enabled)
            {
                bool both =
                    start != null
                    && end != null
                    && start.Override
                    && end.Override
                    && start.Operation == operation
                    && end.Operation == operation;
                var call = target.Calls[0];
                Check(
                    ReferenceEquals(call.Start, both ? start : selected) && ReferenceEquals(call.End, both ? end : selected),
                    "selected endpoints"
                );
                Check(both ? (float.IsNaN(t) ? float.IsNaN(call.T) : call.T == t) : call.T == 0f, "unclamped interpolation argument");
            }
        }
        var sameFlags = new VolumeFloat(100f, true);
        Check(
            !sameFlags.Lerp(new VolumeFloat(0f, true), new VolumeFloat(20f, true), 0.25f) && sameFlags.Value == 5f,
            "value change alone returns false"
        );
        sameFlags.Lerp(new VolumeFloat(0f, true), new VolumeFloat(20f, true), -1f);
        Check(sameFlags.Value == -20f, "extrapolate below zero");
        sameFlags.Lerp(new VolumeFloat(0f, true), new VolumeFloat(20f, true), 2f);
        Check(sameFlags.Value == 40f, "extrapolate above one");
        var failure = new Probe(3f) { Fail = true };
        Throws<ApplicationException>(() => failure.Lerp(new Probe(1f, true), new Probe(2f, true), 0.75f), "interpolation failure");
        Check(failure.Override, "flags set before interpolation failure");
    }

    private static void OperationsAndStates()
    {
        var choice = new Probe(1f, true, RenderStackVolumeOperation.Add) { Choice = true };
        Check(choice.Operation == RenderStackVolumeOperation.Add && choice.ChoiceReads == 0, "constructor bypasses choice validation");
        choice.Operation = RenderStackVolumeOperation.Set;
        Check(choice.ChoiceReads == 0, "Set avoids virtual choice query");
        try
        {
            choice.Operation = RenderStackVolumeOperation.Add;
            throw new InvalidOperationException("choice accepted Add");
        }
        catch (ArgumentException error)
        {
            Check(
                error.ParamName == "value" && error.Message.StartsWith("[rs] Choice parameters support only Set"),
                "choice error contract"
            );
        }
        Check(choice.Operation == RenderStackVolumeOperation.Set && choice.ChoiceReads == 1, "failed setter preserves value");
        choice.Operation = (RenderStackVolumeOperation)255;
        Check((byte)choice.Operation == 255 && choice.ChoiceReads == 1, "unknown operation preserved");
        choice.Lerp(new Probe(1f, true, RenderStackVolumeOperation.Add), new Probe(2f, true, RenderStackVolumeOperation.Add), 1f);
        Check(choice.Operation == RenderStackVolumeOperation.Add && choice.ChoiceReads == 1, "Lerp bypasses setter validation");
        foreach (float opacity in new[] { 0f, -1f, float.NaN, float.NegativeInfinity, 0.1f, float.PositiveInfinity })
        {
            var state = new CaptureState();
            Check(!state.Active && state.Scale == 1f, "state defaults");
            state.Blend(null, opacity, true);
            Check(state.Calls == 1 && state.Last == null && state.Active == (opacity > 0f), "unconditional accumulation");
            state.Blend(null, -1f, false);
            Check(state.Active == (opacity > 0f), "activity remains sticky");
            state.Reset();
            Check(!state.Active && state.Calls == 2, "base reset only clears activity");
            state.Fail = true;
            Throws<ApplicationException>(() => state.Blend(null, 1f, false), "accumulation failure");
            Check(state.Active, "activity set before failure");
        }
        var parameter = new Probe(4f) { Index = 1 };
        Check(parameter.Resolve(new VolumePropertyState(null, new CaptureState()), 5f) == 8f, "typed indexed resolution");
        Throws<NullReferenceException>(() => parameter.Resolve(null, 5f), "null property state");
        Throws<IndexOutOfRangeException>(() => parameter.Resolve(new VolumePropertyState(), 5f), "index bounds");
        Throws<NullReferenceException>(() => parameter.Resolve(new VolumePropertyState(null, null), 5f), "null parameter state");
        Throws<InvalidCastException>(
            () => parameter.Resolve(new VolumePropertyState(null, new VolumeVector4(default).CreateState()), 5f),
            "wrong generic parameter state"
        );
        var text = new TextParameter("a");
        text.Value = "b";
        Check(text.Value == "b", "generic reference storage");
        text.Value = null;
        Check(text.Value == null, "generic null storage");
    }

    private static void LinearAndPacking()
    {
        var owner = new VolumeFloat(42f);
        var state = (VolumeParameter<float>.State)owner.CreateState();
        Check(state.Scale == 1f && !state.Active && state.Resolve(10f) == 10f, "linear identity");
        state.Blend(new Probe(20f), 0.25f, false);
        Check(state.Resolve(10f) == 12.5f && state.Scale == 0.75f, "Set affine blend accepts base parameter");
        state.Blend(new Probe(8f), 0.5f, true);
        Check(state.Resolve(10f) == 16.5f && state.Scale == 0.75f, "Add retains scale");
        state.Blend(new Probe(4f), 0.5f, false);
        Check(state.Resolve(10f) == 10.25f && state.Scale == 0.375f, "ordered mixed blending");
        state.Reset();
        Check(!state.Active && state.Scale == 1f && state.Resolve(10f) == 10f, "linear reset");
        state.Blend(new Probe(20f), -1f, false);
        Check(!state.Active && state.Resolve(10f) == 0f && state.Scale == 2f, "negative opacity still accumulates");
        state.Reset();
        state.Blend(new Probe(float.NaN), 0f, false);
        Check(!state.Active && float.IsNaN(state.Resolve(10f)), "zero opacity preserves NaN arithmetic");
        state.Reset();
        Throws<InvalidCastException>(() => state.Blend(new VolumeVector4(default), 1f, false), "wrong generic blend type");
        Check(state.Active, "wrong blend type retains activity side effect");
        Throws<NullReferenceException>(() => state.Blend(null, 0f, false), "null blend input");
        foreach (int bits in new[] { 0, int.MinValue, 1, 0x7f800000, unchecked((int)0xff800000), 0x7fc12345, 0x3f800000 })
        {
            float value = BitConverter.Int32BitsToSingle(bits);
            var scalar = new VolumeFloat(value, true, RenderStackVolumeOperation.Add);
            Check(
                BitConverter.SingleToInt32Bits(scalar.Value) == bits
                    && scalar.Override
                    && scalar.Operation == RenderStackVolumeOperation.Add,
                "float construction bits"
            );
            var color = new VolumeColor(new Color(value, 2f, 3f, 4f));
            var vector2 = new VolumeVector2(new Vector2(value, 2f));
            var vector4 = new VolumeVector4(new Vector4(value, 2f, 3f, 4f));
            foreach (object wrapper in new object[] { scalar, color, vector2, vector4 })
            {
                MethodInfo pack = wrapper.GetType().GetMethod("Pack", BindingFlags.Instance | BindingFlags.NonPublic);
                MethodInfo unpack = wrapper.GetType().GetMethod("Unpack", BindingFlags.Instance | BindingFlags.NonPublic);
                object input = wrapper.GetType().GetProperty("Value").GetValue(wrapper);
                var packed = (Vector4)pack.Invoke(wrapper, new[] { input });
                Check(BitConverter.SingleToInt32Bits(packed.x) == bits, "pack exact first component");
                Check(packed.y == (wrapper is VolumeFloat ? 0f : 2f), "pack second component");
                Check(packed.z == (wrapper is VolumeFloat || wrapper is VolumeVector2 ? 0f : 3f), "pack third component");
                Check(packed.w == (wrapper is VolumeFloat || wrapper is VolumeVector2 ? 0f : 4f), "pack fourth component");
                object roundtrip = unpack.Invoke(wrapper, new object[] { packed });
                if (roundtrip is float scalarValue)
                {
                    Check(BitConverter.SingleToInt32Bits(scalarValue) == bits, "unpack float bits");
                }
                else if (roundtrip is Color colorValue)
                {
                    Check(
                        BitConverter.SingleToInt32Bits(colorValue.r) == bits
                            && colorValue.g == 2f
                            && colorValue.b == 3f
                            && colorValue.a == 4f,
                        "unpack color components"
                    );
                }
                else if (roundtrip is Vector2 vector2Value)
                {
                    Check(BitConverter.SingleToInt32Bits(vector2Value.x) == bits && vector2Value.y == 2f, "unpack vector2 components");
                }
                else if (roundtrip is Vector4 vector4Value)
                {
                    Check(
                        BitConverter.SingleToInt32Bits(vector4Value.x) == bits
                            && vector4Value.y == 2f
                            && vector4Value.z == 3f
                            && vector4Value.w == 4f,
                        "unpack vector4 components"
                    );
                }
                else
                {
                    throw new InvalidOperationException("unknown Unpack type");
                }
            }
        }
        var a = new VolumePropertyMask(0x80000000, 0x12345678, 0x55555555);
        var b = new VolumePropertyMask(1, 0x87654321, 0xaaaaaaaa);
        var combined = a | b;
        Check(
            combined.Override == 0x80000001 && combined.Add == 0x97755779 && combined.Discrete == uint.MaxValue,
            "independent mask union"
        );
        Check(new VolumePropertyMask(1, 2).Discrete == 0, "default discrete mask");
    }

    private static void Main()
    {
        Selection();
        RawBooleanNormalization();
        CallbackAndCastOrdering();
        OperationsAndStates();
        LinearAndPacking();
        Console.WriteLine("RENDERSTACK_VOLUMES_OK checks=" + _checks);
    }
}

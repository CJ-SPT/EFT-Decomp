// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace FastAnimatorSystem.JsonSerialization;

[Token(Token = "0x2001402")]
public static class FastAnimatorControllerJsonSerializator
{
    [Token(Token = "0x2001403")]
    public sealed class FlatFastAnimatorController : ICloneable
    {
        [Token(Token = "0x40079E4")]
        [FieldOffset(Offset = "0x10")]
        public string UnityAnimatorControllerObjectHash;

        [Token(Token = "0x40079E5")]
        [FieldOffset(Offset = "0x18")]
        public List<FlatAnimatorParameter> Parameters;

        [Token(Token = "0x40079E6")]
        [FieldOffset(Offset = "0x20")]
        public List<FlatFastAnimatorControllerEntity> States;

        [Token(Token = "0x40079E7")]
        [FieldOffset(Offset = "0x28")]
        public List<FlatAnimatorControllerTransition> Transitions;

        [Token(Token = "0x6008226")]
        [Address(RVA = "0x2349C80", Offset = "0x2348680", VA = "0x182349C80", Slot = "4")]
        public object Clone()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008226 token=0x6008226 RVA=0x2349C80");
        }

        [Token(Token = "0x6008227")]
        [Address(RVA = "0x234A400", Offset = "0x2348E00", VA = "0x18234A400")]
        public void Serialize(BinaryWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008227 token=0x6008227 RVA=0x234A400");
        }

        [Token(Token = "0x6008228")]
        [Address(RVA = "0x234A780", Offset = "0x2349180", VA = "0x18234A780")]
        public void Deserialize(BinaryReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008228 token=0x6008228 RVA=0x234A780");
        }

        [Token(Token = "0x6008229")]
        [Address(RVA = "0x234ADE0", Offset = "0x23497E0", VA = "0x18234ADE0", Slot = "0")]
        public override bool Equals(object obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008229 token=0x6008229 RVA=0x234ADE0");
        }

        [Token(Token = "0x600822A")]
        [Address(RVA = "0x234AEC0", Offset = "0x23498C0", VA = "0x18234AEC0", Slot = "2")]
        public override int GetHashCode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600822A token=0x600822A RVA=0x234AEC0");
        }

        [Token(Token = "0x600822B")]
        [Address(RVA = "0x234AF90", Offset = "0x2349990", VA = "0x18234AF90")]
        protected bool Equals(FlatFastAnimatorController other)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600822B token=0x600822B RVA=0x234AF90");
        }

        [Token(Token = "0x600822C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public FlatFastAnimatorController()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600822C token=0x600822C RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001404")]
    public sealed class FlatFastAnimatorControllerEntity : ICloneable
    {
        [Token(Token = "0x2001405")]
        private enum BehType
        {
            [Token(Token = "0x40079F3")]
            None,

            [Token(Token = "0x40079F4")]
            EventsState,

            [Token(Token = "0x40079F5")]
            PlayerContainer,
        }

        [Token(Token = "0x40079E8")]
        [FieldOffset(Offset = "0x10")]
        public string TypeName;

        [Token(Token = "0x40079E9")]
        [FieldOffset(Offset = "0x18")]
        public int Hash;

        [Token(Token = "0x40079EA")]
        [FieldOffset(Offset = "0x20")]
        public string Name;

        [Token(Token = "0x40079EB")]
        [FieldOffset(Offset = "0x28")]
        public int ParentStateMachine;

        [Token(Token = "0x40079EC")]
        [FieldOffset(Offset = "0x30")]
        public List<FlatMotion> Motions;

        [Token(Token = "0x40079ED")]
        [FieldOffset(Offset = "0x38")]
        public float SpeedMultiplier;

        [Token(Token = "0x40079EE")]
        [FieldOffset(Offset = "0x3C")]
        public int SpeedMultiplierParameterHash;

        [Token(Token = "0x40079EF")]
        [FieldOffset(Offset = "0x40")]
        public float LayerWeight;

        [Token(Token = "0x40079F0")]
        [FieldOffset(Offset = "0x44")]
        public int DefaultStateHash;

        [Token(Token = "0x40079F1")]
        [FieldOffset(Offset = "0x48")]
        public FastStateBehavior[] Behaviors;

        [Token(Token = "0x600822D")]
        [Address(RVA = "0x234B170", Offset = "0x2349B70", VA = "0x18234B170", Slot = "4")]
        public object Clone()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600822D token=0x600822D RVA=0x234B170");
        }

        [Token(Token = "0x600822E")]
        [Address(RVA = "0x234B6F0", Offset = "0x234A0F0", VA = "0x18234B6F0")]
        public void Serialize(BinaryWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600822E token=0x600822E RVA=0x234B6F0");
        }

        [Token(Token = "0x600822F")]
        [Address(RVA = "0x234BAC0", Offset = "0x234A4C0", VA = "0x18234BAC0")]
        public void Deserialize(BinaryReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600822F token=0x600822F RVA=0x234BAC0");
        }

        [Token(Token = "0x6008230")]
        [Address(RVA = "0x234C1D0", Offset = "0x234ABD0", VA = "0x18234C1D0", Slot = "0")]
        public override bool Equals(object obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008230 token=0x6008230 RVA=0x234C1D0");
        }

        [Token(Token = "0x6008231")]
        [Address(RVA = "0x234C2B0", Offset = "0x234ACB0", VA = "0x18234C2B0", Slot = "2")]
        public override int GetHashCode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008231 token=0x6008231 RVA=0x234C2B0");
        }

        [Token(Token = "0x6008232")]
        [Address(RVA = "0x234C400", Offset = "0x234AE00", VA = "0x18234C400")]
        protected bool Equals(FlatFastAnimatorControllerEntity other)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008232 token=0x6008232 RVA=0x234C400");
        }

        [Token(Token = "0x6008233")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public FlatFastAnimatorControllerEntity()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008233 token=0x6008233 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001406")]
    public sealed class FlatMotion : ICloneable
    {
        [Token(Token = "0x40079F6")]
        [FieldOffset(Offset = "0x10")]
        public float Duration;

        [Token(Token = "0x40079F7")]
        [FieldOffset(Offset = "0x18")]
        public string Name;

        [Token(Token = "0x40079F8")]
        [FieldOffset(Offset = "0x20")]
        public bool IsLooping;

        [Token(Token = "0x40079F9")]
        [FieldOffset(Offset = "0x24")]
        public int ClipInstanceId;

        [Token(Token = "0x6008234")]
        [Address(RVA = "0x234C650", Offset = "0x234B050", VA = "0x18234C650", Slot = "4")]
        public object Clone()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008234 token=0x6008234 RVA=0x234C650");
        }

        [Token(Token = "0x6008235")]
        [Address(RVA = "0x234C700", Offset = "0x234B100", VA = "0x18234C700")]
        public void Serialize(BinaryWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008235 token=0x6008235 RVA=0x234C700");
        }

        [Token(Token = "0x6008236")]
        [Address(RVA = "0x234C790", Offset = "0x234B190", VA = "0x18234C790")]
        public void Deserialize(BinaryReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008236 token=0x6008236 RVA=0x234C790");
        }

        [Token(Token = "0x6008237")]
        [Address(RVA = "0x234C870", Offset = "0x234B270", VA = "0x18234C870", Slot = "0")]
        public override bool Equals(object obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008237 token=0x6008237 RVA=0x234C870");
        }

        [Token(Token = "0x6008238")]
        [Address(RVA = "0x234C9D0", Offset = "0x234B3D0", VA = "0x18234C9D0", Slot = "2")]
        public override int GetHashCode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008238 token=0x6008238 RVA=0x234C9D0");
        }

        [Token(Token = "0x6008239")]
        [Address(RVA = "0x234CA70", Offset = "0x234B470", VA = "0x18234CA70")]
        protected bool Equals(FlatMotion other)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008239 token=0x6008239 RVA=0x234CA70");
        }

        [Token(Token = "0x600823A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public FlatMotion()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600823A token=0x600823A RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001407")]
    public sealed class FlatAnimatorControllerTransition : ICloneable
    {
        [Token(Token = "0x40079FA")]
        [FieldOffset(Offset = "0x10")]
        public string Name;

        [Token(Token = "0x40079FB")]
        [FieldOffset(Offset = "0x18")]
        public int Hash;

        [Token(Token = "0x40079FC")]
        [FieldOffset(Offset = "0x1C")]
        public int SourceStateId;

        [Token(Token = "0x40079FD")]
        [FieldOffset(Offset = "0x20")]
        public int DestinationStateId;

        [Token(Token = "0x40079FE")]
        [FieldOffset(Offset = "0x24")]
        public bool IsMuted;

        [Token(Token = "0x40079FF")]
        [FieldOffset(Offset = "0x25")]
        public bool IsSolo;

        [Token(Token = "0x4007A00")]
        [FieldOffset(Offset = "0x26")]
        public bool IsFixedDuration;

        [Token(Token = "0x4007A01")]
        [FieldOffset(Offset = "0x28")]
        public float ExitTime;

        [Token(Token = "0x4007A02")]
        [FieldOffset(Offset = "0x2C")]
        public float Duration;

        [Token(Token = "0x4007A03")]
        [FieldOffset(Offset = "0x30")]
        public bool HasExitTime;

        [Token(Token = "0x4007A04")]
        [FieldOffset(Offset = "0x38")]
        public List<FlatTransitionCondition> Conditions;

        [Token(Token = "0x4007A05")]
        [FieldOffset(Offset = "0x40")]
        public float DestinationStateOffset;

        [Token(Token = "0x4007A06")]
        [FieldOffset(Offset = "0x44")]
        public ETransitionInterruptionSource InterruptionSource;

        [Token(Token = "0x4007A07")]
        [FieldOffset(Offset = "0x48")]
        public bool IsOrderedInterruption;

        [Token(Token = "0x600823B")]
        [Address(RVA = "0x234CB20", Offset = "0x234B520", VA = "0x18234CB20", Slot = "4")]
        public object Clone()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600823B token=0x600823B RVA=0x234CB20");
        }

        [Token(Token = "0x600823C")]
        [Address(RVA = "0x234CF10", Offset = "0x234B910", VA = "0x18234CF10")]
        public void Serialize(BinaryWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600823C token=0x600823C RVA=0x234CF10");
        }

        [Token(Token = "0x600823D")]
        [Address(RVA = "0x234D1E0", Offset = "0x234BBE0", VA = "0x18234D1E0")]
        public void Deserialize(BinaryReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600823D token=0x600823D RVA=0x234D1E0");
        }

        [Token(Token = "0x600823E")]
        [Address(RVA = "0x234D6B0", Offset = "0x234C0B0", VA = "0x18234D6B0", Slot = "0")]
        public override bool Equals(object obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600823E token=0x600823E RVA=0x234D6B0");
        }

        [Token(Token = "0x600823F")]
        [Address(RVA = "0x234D790", Offset = "0x234C190", VA = "0x18234D790", Slot = "2")]
        public override int GetHashCode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600823F token=0x600823F RVA=0x234D790");
        }

        [Token(Token = "0x6008240")]
        [Address(RVA = "0x234D940", Offset = "0x234C340", VA = "0x18234D940")]
        protected bool Equals(FlatAnimatorControllerTransition other)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008240 token=0x6008240 RVA=0x234D940");
        }

        [Token(Token = "0x6008241")]
        [Address(RVA = "0x234DB40", Offset = "0x234C540", VA = "0x18234DB40")]
        public FlatAnimatorControllerTransition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008241 token=0x6008241 RVA=0x234DB40");
        }
    }

    [Token(Token = "0x2001408")]
    public sealed class FlatTransitionCondition : ICloneable
    {
        [Token(Token = "0x4007A08")]
        [FieldOffset(Offset = "0x10")]
        public string ParameterName;

        [Token(Token = "0x4007A09")]
        [FieldOffset(Offset = "0x18")]
        public int ParameterNameHash;

        [Token(Token = "0x4007A0A")]
        [FieldOffset(Offset = "0x1C")]
        public TransitionCondition.EConditionModes ConditionMode;

        [Token(Token = "0x4007A0B")]
        [FieldOffset(Offset = "0x20")]
        public string ThresholdValue;

        [Token(Token = "0x6008242")]
        [Address(RVA = "0x234DB50", Offset = "0x234C550", VA = "0x18234DB50", Slot = "4")]
        public object Clone()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008242 token=0x6008242 RVA=0x234DB50");
        }

        [Token(Token = "0x6008243")]
        [Address(RVA = "0x234DC60", Offset = "0x234C660", VA = "0x18234DC60")]
        public void Serialize(BinaryWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008243 token=0x6008243 RVA=0x234DC60");
        }

        [Token(Token = "0x6008244")]
        [Address(RVA = "0x234DCF0", Offset = "0x234C6F0", VA = "0x18234DCF0")]
        public void Deserialize(BinaryReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008244 token=0x6008244 RVA=0x234DCF0");
        }

        [Token(Token = "0x6008245")]
        [Address(RVA = "0x234DE40", Offset = "0x234C840", VA = "0x18234DE40", Slot = "0")]
        public override bool Equals(object obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008245 token=0x6008245 RVA=0x234DE40");
        }

        [Token(Token = "0x6008246")]
        [Address(RVA = "0x234DFB0", Offset = "0x234C9B0", VA = "0x18234DFB0", Slot = "2")]
        public override int GetHashCode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008246 token=0x6008246 RVA=0x234DFB0");
        }

        [Token(Token = "0x6008247")]
        [Address(RVA = "0x234E050", Offset = "0x234CA50", VA = "0x18234E050")]
        protected bool Equals(FlatTransitionCondition other)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008247 token=0x6008247 RVA=0x234E050");
        }

        [Token(Token = "0x6008248")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public FlatTransitionCondition()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008248 token=0x6008248 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001409")]
    public sealed class FlatAnimatorParameter : ICloneable
    {
        [Token(Token = "0x4007A0C")]
        [FieldOffset(Offset = "0x10")]
        public string Name;

        [Token(Token = "0x4007A0D")]
        [FieldOffset(Offset = "0x18")]
        public int Hash;

        [Token(Token = "0x4007A0E")]
        [FieldOffset(Offset = "0x1C")]
        public AnimatorValue.EAnimatorValueType Type;

        [Token(Token = "0x4007A0F")]
        [FieldOffset(Offset = "0x20")]
        public string Value;

        [Token(Token = "0x4007A10")]
        [FieldOffset(Offset = "0x28")]
        public bool IsControlledByAnimationCurver;

        [Token(Token = "0x4007A11")]
        [FieldOffset(Offset = "0x29")]
        public bool DefaultBoolValue;

        [Token(Token = "0x4007A12")]
        [FieldOffset(Offset = "0x2C")]
        public float DefaultFloatValue;

        [Token(Token = "0x4007A13")]
        [FieldOffset(Offset = "0x30")]
        public int DefaultIntValue;

        [Token(Token = "0x6008249")]
        [Address(RVA = "0x234E120", Offset = "0x234CB20", VA = "0x18234E120", Slot = "4")]
        public object Clone()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008249 token=0x6008249 RVA=0x234E120");
        }

        [Token(Token = "0x600824A")]
        [Address(RVA = "0x234E250", Offset = "0x234CC50", VA = "0x18234E250")]
        public void Serialize(BinaryWriter writer)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600824A token=0x600824A RVA=0x234E250");
        }

        [Token(Token = "0x600824B")]
        [Address(RVA = "0x234E350", Offset = "0x234CD50", VA = "0x18234E350")]
        public void Deserialize(BinaryReader reader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600824B token=0x600824B RVA=0x234E350");
        }

        [Token(Token = "0x600824C")]
        [Address(RVA = "0x234E500", Offset = "0x234CF00", VA = "0x18234E500")]
        protected bool Equals(FlatAnimatorParameter other)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600824C token=0x600824C RVA=0x234E500");
        }

        [Token(Token = "0x600824D")]
        [Address(RVA = "0x234E620", Offset = "0x234D020", VA = "0x18234E620", Slot = "0")]
        public override bool Equals(object obj)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600824D token=0x600824D RVA=0x234E620");
        }

        [Token(Token = "0x600824E")]
        [Address(RVA = "0x234E800", Offset = "0x234D200", VA = "0x18234E800", Slot = "2")]
        public override int GetHashCode()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600824E token=0x600824E RVA=0x234E800");
        }

        [Token(Token = "0x600824F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public FlatAnimatorParameter()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600824F token=0x600824F RVA=0x6C2000");
        }
    }

    [Token(Token = "0x200140A")]
    private class FlatToRealContext
    {
        [Token(Token = "0x4007A14")]
        [FieldOffset(Offset = "0x10")]
        public int ControllerHashId;

        [Token(Token = "0x4007A15")]
        [FieldOffset(Offset = "0x18")]
        public Dictionary<int, AbstractState> States;

        [Token(Token = "0x4007A16")]
        [FieldOffset(Offset = "0x20")]
        public Dictionary<int, AnimatorParameter> Parameters;

        [Token(Token = "0x4007A17")]
        [FieldOffset(Offset = "0x28")]
        public string AnimatorControllerObjectHash;

        [Token(Token = "0x17001325")]
        public FastAnimatorController FastAnimatorController
        {
            [Token(Token = "0x6008250")]
            [Address(RVA = "0x234E900", Offset = "0x234D300", VA = "0x18234E900")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008250 token=0x6008250 RVA=0x234E900"); }
        }

        [Token(Token = "0x6008251")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public FlatToRealContext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008251 token=0x6008251 RVA=0x6C2000");
        }
    }

    [Serializable]
    [Token(Token = "0x200140B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4007A18")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4007A19")]
        [FieldOffset(Offset = "0x8")]
        public static Func<AnimatorControllerTransition, FlatAnimatorControllerTransition> _003C_003E9__23_1;

        [Token(Token = "0x4007A1A")]
        [FieldOffset(Offset = "0x10")]
        public static Func<AbstractAnimatorControllerState, IEnumerable<FlatAnimatorControllerTransition>> _003C_003E9__23_0;

        [Token(Token = "0x4007A1B")]
        [FieldOffset(Offset = "0x18")]
        public static Func<AnimatorParameter, FlatAnimatorParameter> _003C_003E9__24_0;

        [Token(Token = "0x4007A1C")]
        [FieldOffset(Offset = "0x20")]
        public static Func<AbstractMotion, FlatMotion> _003C_003E9__30_0;

        [Token(Token = "0x4007A1D")]
        [FieldOffset(Offset = "0x28")]
        public static Func<TransitionCondition, FlatTransitionCondition> _003C_003E9__32_0;

        [Token(Token = "0x6008252")]
        [Address(RVA = "0x234E9B0", Offset = "0x234D3B0", VA = "0x18234E9B0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008252 token=0x6008252 RVA=0x234E9B0");
        }

        [Token(Token = "0x6008253")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008253 token=0x6008253 RVA=0x6C2000");
        }

        [Token(Token = "0x6008254")]
        [Address(RVA = "0x234EA50", Offset = "0x234D450", VA = "0x18234EA50")]
        internal IEnumerable<FlatAnimatorControllerTransition> _003CGetAllTransitions_003Eb__23_0(AbstractAnimatorControllerState s)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008254 token=0x6008254 RVA=0x234EA50");
        }

        [Token(Token = "0x6008255")]
        [Address(RVA = "0x234EBD0", Offset = "0x234D5D0", VA = "0x18234EBD0")]
        internal FlatAnimatorControllerTransition _003CGetAllTransitions_003Eb__23_1(AnimatorControllerTransition t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008255 token=0x6008255 RVA=0x234EBD0");
        }

        [Token(Token = "0x6008256")]
        [Address(RVA = "0x234EC20", Offset = "0x234D620", VA = "0x18234EC20")]
        internal FlatAnimatorParameter _003CGetFlatParameters_003Eb__24_0(AnimatorParameter p)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008256 token=0x6008256 RVA=0x234EC20");
        }

        [Token(Token = "0x6008257")]
        [Address(RVA = "0x234EDA0", Offset = "0x234D7A0", VA = "0x18234EDA0")]
        internal FlatMotion _003CToFlatEntity_003Eb__30_0(AbstractMotion x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008257 token=0x6008257 RVA=0x234EDA0");
        }

        [Token(Token = "0x6008258")]
        [Address(RVA = "0x234EDF0", Offset = "0x234D7F0", VA = "0x18234EDF0")]
        internal FlatTransitionCondition _003CToFlatEntity_003Eb__32_0(TransitionCondition c)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008258 token=0x6008258 RVA=0x234EDF0");
        }
    }

    [Token(Token = "0x40079DF")]
    [FieldOffset(Offset = "0x0")]
    private static readonly string _fastAnimatorControllerTypeName;

    [Token(Token = "0x40079E0")]
    [FieldOffset(Offset = "0x8")]
    private static readonly string _layerStateMachineTypeName;

    [Token(Token = "0x40079E1")]
    [FieldOffset(Offset = "0x10")]
    private static readonly string _stateMachineTypeName;

    [Token(Token = "0x40079E2")]
    [FieldOffset(Offset = "0x18")]
    private static readonly string _animatedStateTypeName;

    [Token(Token = "0x40079E3")]
    [FieldOffset(Offset = "0x20")]
    private static readonly string _oneDBlendTreeStateTypeName;

    [Token(Token = "0x600820E")]
    [Address(RVA = "0x2344DB0", Offset = "0x23437B0", VA = "0x182344DB0")]
    public static FlatFastAnimatorController DeserializeToFlat(byte[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600820E token=0x600820E RVA=0x2344DB0");
    }

    [Token(Token = "0x600820F")]
    [Address(RVA = "0x2344E80", Offset = "0x2343880", VA = "0x182344E80")]
    public static FastAnimatorController ConvertFlatToFast(FlatFastAnimatorController flatFastAnimatorController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600820F token=0x600820F RVA=0x2344E80");
    }

    [Token(Token = "0x6008210")]
    [Address(RVA = "0x2345BA0", Offset = "0x23445A0", VA = "0x182345BA0")]
    public static FastAnimatorController Deserialize(byte[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008210 token=0x6008210 RVA=0x2345BA0");
    }

    [Token(Token = "0x6008211")]
    [Address(RVA = "0x2345CA0", Offset = "0x23446A0", VA = "0x182345CA0")]
    private static AnimatorControllerTransition ToAnimatorTransition(
        this FlatAnimatorControllerTransition flatAnimatorControllerTransition,
        FlatToRealContext context
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008211 token=0x6008211 RVA=0x2345CA0");
    }

    [Token(Token = "0x6008212")]
    [Address(RVA = "0x2346370", Offset = "0x2344D70", VA = "0x182346370")]
    private static AbstractState ToAnimatorState(this FlatFastAnimatorControllerEntity controllerEntity, FlatToRealContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008212 token=0x6008212 RVA=0x2346370");
    }

    [Token(Token = "0x6008213")]
    [Address(RVA = "0x2346EF0", Offset = "0x23458F0", VA = "0x182346EF0")]
    private static FastStateBehavior[] CloneBehaviors(FastStateBehavior[] behaviors)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008213 token=0x6008213 RVA=0x2346EF0");
    }

    [Token(Token = "0x6008214")]
    [Address(RVA = "0x2347070", Offset = "0x2345A70", VA = "0x182347070")]
    private static AbstractMotion ToAbstractMotion(this FlatMotion motion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008214 token=0x6008214 RVA=0x2347070");
    }

    [Token(Token = "0x6008215")]
    [Address(RVA = "0x23470B0", Offset = "0x2345AB0", VA = "0x1823470B0")]
    private static TransitionCondition ToTransitionCondition(this FlatTransitionCondition flatTranstionCondition, FlatToRealContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008215 token=0x6008215 RVA=0x23470B0");
    }

    [Token(Token = "0x6008216")]
    [Address(RVA = "0x23472A0", Offset = "0x2345CA0", VA = "0x1823472A0")]
    private static AnimatorParameter ToAnimatorParameter(this FlatAnimatorParameter flatAnimatorParameter, FlatToRealContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008216 token=0x6008216 RVA=0x23472A0");
    }

    [Token(Token = "0x6008217")]
    [Address(RVA = "0x2347590", Offset = "0x2345F90", VA = "0x182347590")]
    public static MemoryStream Serialize(FastAnimatorController fastAnimatorController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008217 token=0x6008217 RVA=0x2347590");
    }

    [Token(Token = "0x6008218")]
    [Address(RVA = "0x2347BD0", Offset = "0x23465D0", VA = "0x182347BD0")]
    private static List<FlatFastAnimatorControllerEntity> GetAllInternalStatesAndStateMachines(
        this FastAnimatorController fastAnimatorController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008218 token=0x6008218 RVA=0x2347BD0");
    }

    [Token(Token = "0x6008219")]
    [Address(RVA = "0x2347D80", Offset = "0x2346780", VA = "0x182347D80")]
    private static List<FlatAnimatorControllerTransition> GetAllTransitions(this FastAnimatorController fastAnimatorController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008219 token=0x6008219 RVA=0x2347D80");
    }

    [Token(Token = "0x600821A")]
    [Address(RVA = "0x23481D0", Offset = "0x2346BD0", VA = "0x1823481D0")]
    private static List<FlatAnimatorParameter> GetFlatParameters(this FastAnimatorController fastAnimatorController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600821A token=0x600821A RVA=0x23481D0");
    }

    [Token(Token = "0x600821B")]
    [Address(RVA = "0x23483C0", Offset = "0x2346DC0", VA = "0x1823483C0")]
    private static FlatAnimatorParameter ToFlatEntity(this AnimatorParameter animatorParameter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600821B token=0x600821B RVA=0x23483C0");
    }

    [Token(Token = "0x600821C")]
    [Address(RVA = "0x2348500", Offset = "0x2346F00", VA = "0x182348500")]
    private static List<FlatFastAnimatorControllerEntity> GetFlatEntities(this LayerStateMachine layerStateMachine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600821C token=0x600821C RVA=0x2348500");
    }

    [Token(Token = "0x600821D")]
    [Address(RVA = "0x2348770", Offset = "0x2347170", VA = "0x182348770")]
    private static FlatFastAnimatorControllerEntity ToFlatEntity(this AbstractInnerStateMachine layerStateMachine)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600821D token=0x600821D RVA=0x2348770");
    }

    [Token(Token = "0x600821E")]
    [Address(RVA = "0x2348960", Offset = "0x2347360", VA = "0x182348960")]
    private static FlatFastAnimatorControllerEntity ToFlatEntity(this AbstractAnimatorControllerState controllerState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600821E token=0x600821E RVA=0x2348960");
    }

    [Token(Token = "0x600821F")]
    [Address(RVA = "0x2348B10", Offset = "0x2347510", VA = "0x182348B10")]
    private static FlatFastAnimatorControllerEntity ToFlatEntity(this AnimatedState controllerState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600821F token=0x600821F RVA=0x2348B10");
    }

    [Token(Token = "0x6008220")]
    [Address(RVA = "0x2348E20", Offset = "0x2347820", VA = "0x182348E20")]
    private static FlatFastAnimatorControllerEntity ToFlatEntity(this OneDBlendTreeState controllerState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008220 token=0x6008220 RVA=0x2348E20");
    }

    [Token(Token = "0x6008221")]
    [Address(RVA = "0x2349210", Offset = "0x2347C10", VA = "0x182349210")]
    private static FlatFastAnimatorControllerEntity ToFlatEntity(this AbstractState fastAnimatorController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008221 token=0x6008221 RVA=0x2349210");
    }

    [Token(Token = "0x6008222")]
    [Address(RVA = "0x23493B0", Offset = "0x2347DB0", VA = "0x1823493B0")]
    private static FlatAnimatorControllerTransition ToFlatEntity(this AnimatorControllerTransition transition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008222 token=0x6008222 RVA=0x23493B0");
    }

    [Token(Token = "0x6008223")]
    [Address(RVA = "0x2349700", Offset = "0x2348100", VA = "0x182349700")]
    private static FlatTransitionCondition ToFlatEntity(this TransitionCondition condition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008223 token=0x6008223 RVA=0x2349700");
    }

    [Token(Token = "0x6008224")]
    [Address(RVA = "0x2349850", Offset = "0x2348250", VA = "0x182349850")]
    private static FlatMotion ToFlatEntity(this AbstractMotion abstractMotion)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008224 token=0x6008224 RVA=0x2349850");
    }

    [Token(Token = "0x6008225")]
    [Address(RVA = "0x23499D0", Offset = "0x23483D0", VA = "0x1823499D0")]
    static FastAnimatorControllerJsonSerializator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008225 token=0x6008225 RVA=0x23499D0");
    }
}

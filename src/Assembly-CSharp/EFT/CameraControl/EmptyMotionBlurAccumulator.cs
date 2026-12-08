// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using Il2CppDummyDll;
using RenderStackStructure.ImageEffects.MotionBlurStructure;

namespace EFT.CameraControl;

[Token(Token = "0x200348E")]
public sealed class EmptyMotionBlurAccumulator : EmptyEffectAccumulator
{
    [Serializable]
    [Token(Token = "0x200348F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010C99")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010C9A")]
        [FieldOffset(Offset = "0x8")]
        public static Func<IStimulatorBuff, float> _003C_003E9__5_0;

        [Token(Token = "0x4010C9B")]
        [FieldOffset(Offset = "0x10")]
        public static Func<IStimulatorBuff, float> _003C_003E9__10_0;

        [Token(Token = "0x6013E94")]
        [Address(RVA = "0x12BB950", Offset = "0x12BA350", VA = "0x1812BB950")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E94 token=0x6013E94 RVA=0x12BB950");
        }

        [Token(Token = "0x6013E95")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E95 token=0x6013E95 RVA=0x6C2000");
        }

        [Token(Token = "0x6013E96")]
        [Address(RVA = "0x12BB9F0", Offset = "0x12BA3F0", VA = "0x1812BB9F0")]
        internal float _003CCurrentAmount_003Eb__5_0(IStimulatorBuff buff)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E96 token=0x6013E96 RVA=0x12BB9F0");
        }

        [Token(Token = "0x6013E97")]
        [Address(RVA = "0x12BBA40", Offset = "0x12BA440", VA = "0x1812BBA40")]
        internal float _003CUpdateGoalValue_003Eb__10_0(IStimulatorBuff b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E97 token=0x6013E97 RVA=0x12BBA40");
        }
    }

    [Token(Token = "0x4010C95")]
    [FieldOffset(Offset = "0x38")]
    private readonly MotionBlur _effect;

    [Token(Token = "0x4010C96")]
    [FieldOffset(Offset = "0x40")]
    private readonly List<IStimulatorBuff> _stimulatorBuffs;

    [Token(Token = "0x4010C97")]
    [FieldOffset(Offset = "0x48")]
    private readonly Dictionary<Type, float> _effectsAmount;

    [Token(Token = "0x4010C98")]
    [FieldOffset(Offset = "0x50")]
    private float _goalMaxValue;

    [Token(Token = "0x6013E8D")]
    [Address(RVA = "0x12BAA40", Offset = "0x12B9440", VA = "0x1812BAA40")]
    public EmptyMotionBlurAccumulator(IEffectsController controller, MotionBlur effect, float maxEffectValue, params Type[] types)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E8D token=0x6013E8D RVA=0x12BAA40");
    }

    [Token(Token = "0x6013E8E")]
    [Address(RVA = "0x12BAE80", Offset = "0x12B9880", VA = "0x1812BAE80", Slot = "7")]
    protected override float CurrentAmount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E8E token=0x6013E8E RVA=0x12BAE80");
    }

    [Token(Token = "0x6013E8F")]
    [Address(RVA = "0x12BB020", Offset = "0x12B9A20", VA = "0x1812BB020", Slot = "10")]
    public override void UpdateAmount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E8F token=0x6013E8F RVA=0x12BB020");
    }

    [Token(Token = "0x6013E90")]
    [Address(RVA = "0x12BB170", Offset = "0x12B9B70", VA = "0x1812BB170", Slot = "4")]
    public override void AddEffect(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E90 token=0x6013E90 RVA=0x12BB170");
    }

    [Token(Token = "0x6013E91")]
    [Address(RVA = "0x12BB240", Offset = "0x12B9C40", VA = "0x1812BB240", Slot = "5")]
    public override void DeleteEffect(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E91 token=0x6013E91 RVA=0x12BB240");
    }

    [Token(Token = "0x6013E92")]
    [Address(RVA = "0x12BB300", Offset = "0x12B9D00", VA = "0x1812BB300", Slot = "6")]
    public override void StimulatorBuff(IStimulatorBuff buff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E92 token=0x6013E92 RVA=0x12BB300");
    }

    [Token(Token = "0x6013E93")]
    [Address(RVA = "0x12BB430", Offset = "0x12B9E30", VA = "0x1812BB430")]
    private void UpdateGoalValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E93 token=0x6013E93 RVA=0x12BB430");
    }
}

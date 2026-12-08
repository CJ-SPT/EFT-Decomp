// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using Il2CppDummyDll;
using RenderStackStructure.ImageEffects.WiggleStructure;

namespace EFT.CameraControl;

[Token(Token = "0x2003493")]
public sealed class EmptyWiggleAccumulator : EmptyEffectAccumulator
{
    [Serializable]
    [Token(Token = "0x2003494")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4010CB2")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4010CB3")]
        [FieldOffset(Offset = "0x8")]
        public static Func<IHealthEffect, bool> _003C_003E9__10_0;

        [Token(Token = "0x4010CB4")]
        [FieldOffset(Offset = "0x10")]
        public static Func<IStimulatorBuff, float> _003C_003E9__10_3;

        [Token(Token = "0x4010CB5")]
        [FieldOffset(Offset = "0x18")]
        public static Func<IStimulatorBuff, float> _003C_003E9__10_4;

        [Token(Token = "0x4010CB6")]
        [FieldOffset(Offset = "0x20")]
        public static Func<IStimulatorBuff, float> _003C_003E9__12_0;

        [Token(Token = "0x6013EB2")]
        [Address(RVA = "0x12BE700", Offset = "0x12BD100", VA = "0x1812BE700")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EB2 token=0x6013EB2 RVA=0x12BE700");
        }

        [Token(Token = "0x6013EB3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EB3 token=0x6013EB3 RVA=0x6C2000");
        }

        [Token(Token = "0x6013EB4")]
        [Address(RVA = "0x12BE7A0", Offset = "0x12BD1A0", VA = "0x1812BE7A0")]
        internal bool _003CUpdateScaleAndSpeed_003Eb__10_0(IHealthEffect e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EB4 token=0x6013EB4 RVA=0x12BE7A0");
        }

        [Token(Token = "0x6013EB5")]
        [Address(RVA = "0x12BE7F0", Offset = "0x12BD1F0", VA = "0x1812BE7F0")]
        internal float _003CUpdateScaleAndSpeed_003Eb__10_3(IStimulatorBuff b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EB5 token=0x6013EB5 RVA=0x12BE7F0");
        }

        [Token(Token = "0x6013EB6")]
        [Address(RVA = "0x12BE840", Offset = "0x12BD240", VA = "0x1812BE840")]
        internal float _003CUpdateScaleAndSpeed_003Eb__10_4(IStimulatorBuff b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EB6 token=0x6013EB6 RVA=0x12BE840");
        }

        [Token(Token = "0x6013EB7")]
        [Address(RVA = "0x12BE890", Offset = "0x12BD290", VA = "0x1812BE890")]
        internal float _003CCurrentAmount_003Eb__12_0(IStimulatorBuff buff)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EB7 token=0x6013EB7 RVA=0x12BE890");
        }
    }

    [Token(Token = "0x4010CAC")]
    [FieldOffset(Offset = "0x38")]
    private readonly Wiggle _effect;

    [Token(Token = "0x4010CAD")]
    [FieldOffset(Offset = "0x40")]
    private readonly List<IStimulatorBuff> _stimulatorBuffs;

    [Token(Token = "0x4010CAE")]
    [FieldOffset(Offset = "0x48")]
    private readonly Dictionary<Type, float> _effectsSpeed;

    [Token(Token = "0x4010CAF")]
    [FieldOffset(Offset = "0x50")]
    private readonly Dictionary<Type, float> _effectsScale;

    [Token(Token = "0x4010CB0")]
    [FieldOffset(Offset = "0x58")]
    private float _maxSpeed;

    [Token(Token = "0x4010CB1")]
    [FieldOffset(Offset = "0x5C")]
    private float _maxScale;

    [Token(Token = "0x6013EA9")]
    [Address(RVA = "0x12BD2C0", Offset = "0x12BBCC0", VA = "0x1812BD2C0")]
    public EmptyWiggleAccumulator(IEffectsController controller, Wiggle effect, float maxEffectValue, params Type[] types)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EA9 token=0x6013EA9 RVA=0x12BD2C0");
    }

    [Token(Token = "0x6013EAA")]
    [Address(RVA = "0x12BD8E0", Offset = "0x12BC2E0", VA = "0x1812BD8E0", Slot = "4")]
    public override void AddEffect(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EAA token=0x6013EAA RVA=0x12BD8E0");
    }

    [Token(Token = "0x6013EAB")]
    [Address(RVA = "0x12BD9D0", Offset = "0x12BC3D0", VA = "0x1812BD9D0", Slot = "5")]
    public override void DeleteEffect(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EAB token=0x6013EAB RVA=0x12BD9D0");
    }

    [Token(Token = "0x6013EAC")]
    [Address(RVA = "0x12BDA90", Offset = "0x12BC490", VA = "0x1812BDA90", Slot = "6")]
    public override void StimulatorBuff(IStimulatorBuff buff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EAC token=0x6013EAC RVA=0x12BDA90");
    }

    [Token(Token = "0x6013EAD")]
    [Address(RVA = "0x12BDBC0", Offset = "0x12BC5C0", VA = "0x1812BDBC0")]
    private void UpdateScaleAndSpeed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EAD token=0x6013EAD RVA=0x12BDBC0");
    }

    [Token(Token = "0x6013EAE")]
    [Address(RVA = "0x12BE290", Offset = "0x12BCC90", VA = "0x1812BE290", Slot = "10")]
    public override void UpdateAmount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EAE token=0x6013EAE RVA=0x12BE290");
    }

    [Token(Token = "0x6013EAF")]
    [Address(RVA = "0x12BE440", Offset = "0x12BCE40", VA = "0x1812BE440", Slot = "7")]
    protected override float CurrentAmount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EAF token=0x6013EAF RVA=0x12BE440");
    }

    [Token(Token = "0x6013EB0")]
    [Address(RVA = "0x12BE5E0", Offset = "0x12BCFE0", VA = "0x1812BE5E0")]
    [CompilerGenerated]
    private float _003CUpdateScaleAndSpeed_003Eb__10_1(IHealthEffect e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EB0 token=0x6013EB0 RVA=0x12BE5E0");
    }

    [Token(Token = "0x6013EB1")]
    [Address(RVA = "0x12BE670", Offset = "0x12BD070", VA = "0x1812BE670")]
    [CompilerGenerated]
    private float _003CUpdateScaleAndSpeed_003Eb__10_2(IHealthEffect e)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EB1 token=0x6013EB1 RVA=0x12BE670");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using Il2CppDummyDll;
using JsonType;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002D81")]
public sealed class HealthEffectsComponent : StimulatorBuffsComponent
{
    [Serializable]
    [Token(Token = "0x2002D82")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400F4FC")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400F4FD")]
        [FieldOffset(Offset = "0x8")]
        public static Func<EItemAttributeDisplayType> _003C_003E9__11_2;

        [Token(Token = "0x6011944")]
        [Address(RVA = "0x106CDB0", Offset = "0x106B7B0", VA = "0x18106CDB0")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011944 token=0x6011944 RVA=0x106CDB0");
        }

        [Token(Token = "0x6011945")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011945 token=0x6011945 RVA=0x6C2000");
        }

        [Token(Token = "0x6011946")]
        [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000")]
        internal EItemAttributeDisplayType _003C_002Ector_003Eb__11_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011946 token=0x6011946 RVA=0xB5B000");
        }
    }

    [Token(Token = "0x400F4FB")]
    [FieldOffset(Offset = "0x20")]
    private readonly IHealthEffectsComponentTemplate _template;

    [Token(Token = "0x17002B6B")]
    public float UseTime
    {
        [Token(Token = "0x6011939")]
        [Address(RVA = "0x106BFC0", Offset = "0x106A9C0", VA = "0x18106BFC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011939 token=0x6011939 RVA=0x106BFC0"); }
    }

    [Token(Token = "0x17002B6C")]
    public KeyValuePair<EBodyPart, float>[] BodyPartTimeMults
    {
        [Token(Token = "0x601193A")]
        [Address(RVA = "0x106C010", Offset = "0x106AA10", VA = "0x18106C010")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601193A token=0x601193A RVA=0x106C010"); }
    }

    [Token(Token = "0x17002B6D")]
    public Dictionary<EHealthFactorType, HealthEffectSpecification> HealthEffects
    {
        [Token(Token = "0x601193B")]
        [Address(RVA = "0x106C0E0", Offset = "0x106AAE0", VA = "0x18106C0E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601193B token=0x601193B RVA=0x106C0E0"); }
    }

    [Token(Token = "0x17002B6E")]
    public Dictionary<EDamageEffectType, DamageEffectSpecification> DamageEffects
    {
        [Token(Token = "0x601193C")]
        [Address(RVA = "0x106C1B0", Offset = "0x106ABB0", VA = "0x18106C1B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601193C token=0x601193C RVA=0x106C1B0"); }
    }

    [Token(Token = "0x17002B6F")]
    private string UseTimeString
    {
        [Token(Token = "0x601193D")]
        [Address(RVA = "0x106C280", Offset = "0x106AC80", VA = "0x18106C280")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601193D token=0x601193D RVA=0x106C280"); }
    }

    [Token(Token = "0x601193E")]
    [Address(RVA = "0x106C360", Offset = "0x106AD60", VA = "0x18106C360")]
    public HealthEffectsComponent(Item item, IHealthEffectsComponentTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601193E token=0x601193E RVA=0x106C360");
    }

    [Token(Token = "0x601193F")]
    [Address(RVA = "0x106C950", Offset = "0x106B350", VA = "0x18106C950")]
    public bool AffectsAny(params EDamageEffectType[] effectTypes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601193F token=0x601193F RVA=0x106C950");
    }

    [Token(Token = "0x6011940")]
    [Address(RVA = "0x106C9F0", Offset = "0x106B3F0", VA = "0x18106C9F0")]
    public float UseTimeFor(EBodyPart bodyPart)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011940 token=0x6011940 RVA=0x106C9F0");
    }

    [Token(Token = "0x6011941")]
    [Address(RVA = "0x106CB40", Offset = "0x106B540", VA = "0x18106CB40")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__11_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011941 token=0x6011941 RVA=0x106CB40");
    }

    [Token(Token = "0x6011942")]
    [Address(RVA = "0x106CC10", Offset = "0x106B610", VA = "0x18106CC10")]
    [CompilerGenerated]
    private string _003C_002Ector_003Eb__11_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011942 token=0x6011942 RVA=0x106CC10");
    }

    [Token(Token = "0x6011943")]
    [Address(RVA = "0x106CD30", Offset = "0x106B730", VA = "0x18106CD30")]
    [CompilerGenerated]
    private bool _003CAffectsAny_003Eb__12_0(EDamageEffectType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011943 token=0x6011943 RVA=0x106CD30");
    }
}

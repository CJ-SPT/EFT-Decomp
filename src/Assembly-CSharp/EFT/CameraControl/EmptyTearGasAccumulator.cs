// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Audio.Effects;
using EFT.HealthSystem;
using Il2CppDummyDll;
using RenderStackStructure.ImageEffects.TearsEffectStructure;

namespace EFT.CameraControl;

[Token(Token = "0x2003492")]
public sealed class EmptyTearGasAccumulator : EmptyEffectAccumulator
{
    [Token(Token = "0x4010CA8")]
    [FieldOffset(Offset = "0x0")]
    private static readonly Dictionary<Type, float> _strengthPerEffect;

    [Token(Token = "0x4010CA9")]
    [FieldOffset(Offset = "0x38")]
    private readonly RenderStackStructure.ImageEffects.TearsEffectStructure.TearsEffect _effect;

    [Token(Token = "0x4010CAA")]
    [FieldOffset(Offset = "0x40")]
    private readonly HearingEffect _hearingDebuff;

    [Token(Token = "0x4010CAB")]
    [FieldOffset(Offset = "0x48")]
    private bool _hasStrongActive;

    [Token(Token = "0x6013EA1")]
    [Address(RVA = "0x12BC6A0", Offset = "0x12BB0A0", VA = "0x1812BC6A0")]
    public EmptyTearGasAccumulator(
        IEffectsController controller,
        HearingEffect hearingEffect,
        RenderStackStructure.ImageEffects.TearsEffectStructure.TearsEffect effect,
        params Type[] types
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EA1 token=0x6013EA1 RVA=0x12BC6A0");
    }

    [Token(Token = "0x6013EA2")]
    [Address(RVA = "0x12BC860", Offset = "0x12BB260", VA = "0x1812BC860", Slot = "4")]
    public override void AddEffect(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EA2 token=0x6013EA2 RVA=0x12BC860");
    }

    [Token(Token = "0x6013EA3")]
    [Address(RVA = "0x12BC950", Offset = "0x12BB350", VA = "0x1812BC950", Slot = "5")]
    public override void DeleteEffect(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EA3 token=0x6013EA3 RVA=0x12BC950");
    }

    [Token(Token = "0x6013EA4")]
    [Address(RVA = "0x12BC9D0", Offset = "0x12BB3D0", VA = "0x1812BC9D0", Slot = "10")]
    public override void UpdateAmount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EA4 token=0x6013EA4 RVA=0x12BC9D0");
    }

    [Token(Token = "0x6013EA5")]
    [Address(RVA = "0x12BCB20", Offset = "0x12BB520", VA = "0x1812BCB20")]
    private void UpdateMaxEffectValue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EA5 token=0x6013EA5 RVA=0x12BCB20");
    }

    [Token(Token = "0x6013EA6")]
    [Address(RVA = "0x12BCE20", Offset = "0x12BB820", VA = "0x1812BCE20")]
    private bool HasStrongEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EA6 token=0x6013EA6 RVA=0x12BCE20");
    }

    [Token(Token = "0x6013EA7")]
    [Address(RVA = "0x12BD030", Offset = "0x12BBA30", VA = "0x1812BD030")]
    private void RefreshHearingDebuff()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EA7 token=0x6013EA7 RVA=0x12BD030");
    }

    [Token(Token = "0x6013EA8")]
    [Address(RVA = "0x12BD0B0", Offset = "0x12BBAB0", VA = "0x1812BD0B0")]
    static EmptyTearGasAccumulator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013EA8 token=0x6013EA8 RVA=0x12BD0B0");
    }
}

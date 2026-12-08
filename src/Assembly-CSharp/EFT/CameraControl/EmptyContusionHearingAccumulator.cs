// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.Effects;
using EFT.HealthSystem;
using Il2CppDummyDll;

namespace EFT.CameraControl;

[Token(Token = "0x2003485")]
public sealed class EmptyContusionHearingAccumulator : EmptyEffectAccumulator
{
    [Token(Token = "0x4010C74")]
    [FieldOffset(Offset = "0x38")]
    private readonly TinnitusHearingEffect _hearingEffect;

    [Token(Token = "0x4010C75")]
    [FieldOffset(Offset = "0x40")]
    private readonly Func<Player> _getPlayer;

    [Token(Token = "0x6013E57")]
    [Address(RVA = "0x12B7BF0", Offset = "0x12B65F0", VA = "0x1812B7BF0")]
    public EmptyContusionHearingAccumulator(
        IEffectsController controller,
        TinnitusHearingEffect hearingEffect,
        Func<Player> getPlayer,
        params Type[] types
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E57 token=0x6013E57 RVA=0x12B7BF0");
    }

    [Token(Token = "0x6013E58")]
    [Address(RVA = "0x12B7D80", Offset = "0x12B6780", VA = "0x1812B7D80", Slot = "4")]
    public override void AddEffect(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E58 token=0x6013E58 RVA=0x12B7D80");
    }

    [Token(Token = "0x6013E59")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public override void DeleteEffect(IHealthEffect effect)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E59 token=0x6013E59 RVA=0x6C2000");
    }

    [Token(Token = "0x6013E5A")]
    [Address(RVA = "0x12B7FC0", Offset = "0x12B69C0", VA = "0x1812B7FC0", Slot = "8")]
    public override void Toggle(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E5A token=0x6013E5A RVA=0x12B7FC0");
    }

    [Token(Token = "0x6013E5B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "10")]
    public override void UpdateAmount()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E5B token=0x6013E5B RVA=0x6C2000");
    }

    [Token(Token = "0x6013E5C")]
    [Address(RVA = "0x12B7FE0", Offset = "0x12B69E0", VA = "0x1812B7FE0")]
    private bool HasHeadphones()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013E5C token=0x6013E5C RVA=0x12B7FE0");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x2000321")]
public class BotDangerPointsData : BotData
{
    [Token(Token = "0x4001013")]
    [FieldOffset(Offset = "0x18")]
    public PlaceForCheck place;

    [Token(Token = "0x4001014")]
    [FieldOffset(Offset = "0x20")]
    public bool realDanger;

    [Token(Token = "0x4001015")]
    [FieldOffset(Offset = "0x24")]
    public float ExpireTime;

    [Token(Token = "0x4001016")]
    [FieldOffset(Offset = "0x28")]
    public PanicType PanicType;

    [Token(Token = "0x4001017")]
    [FieldOffset(Offset = "0x2C")]
    public float PanicPower;

    [Token(Token = "0x170004A8")]
    public bool IsPanic
    {
        [Token(Token = "0x6001416")]
        [Address(RVA = "0x8C2FE0", Offset = "0x8C19E0", VA = "0x1808C2FE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001416 token=0x6001416 RVA=0x8C2FE0"); }
    }

    [Token(Token = "0x170004A9")]
    public bool HaveDangePoints
    {
        [Token(Token = "0x6001417")]
        [Address(RVA = "0x8C30D0", Offset = "0x8C1AD0", VA = "0x1808C30D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001417 token=0x6001417 RVA=0x8C30D0"); }
    }

    [Token(Token = "0x6001418")]
    [Address(RVA = "0x8C30E0", Offset = "0x8C1AE0", VA = "0x1808C30E0")]
    public BotDangerPointsData([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001418 token=0x6001418 RVA=0x8C30E0");
    }

    [Token(Token = "0x6001419")]
    [Address(RVA = "0x8C3140", Offset = "0x8C1B40", VA = "0x1808C3140")]
    public void SetAllDangerNull()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001419 token=0x6001419 RVA=0x8C3140");
    }

    [Token(Token = "0x600141A")]
    [Address(RVA = "0x8C31B0", Offset = "0x8C1BB0", VA = "0x1808C31B0")]
    public void AddPointOfDanger(PlaceForCheck placeForCheck, bool realDanger)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600141A token=0x600141A RVA=0x8C31B0");
    }

    [Token(Token = "0x600141B")]
    [Address(RVA = "0x8C3BA0", Offset = "0x8C25A0", VA = "0x1808C3BA0")]
    public void CheckDangerPoints(float maxLifetime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600141B token=0x600141B RVA=0x8C3BA0");
    }

    [Token(Token = "0x600141C")]
    [Address(RVA = "0x8C3C30", Offset = "0x8C2630", VA = "0x1808C3C30")]
    private void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600141C token=0x600141C RVA=0x8C3C30");
    }
}

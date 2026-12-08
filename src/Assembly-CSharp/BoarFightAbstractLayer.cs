// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003D2")]
public abstract class BoarFightAbstractLayer : BoarAbstractLayer
{
    [Token(Token = "0x40013CD")]
    [FieldOffset(Offset = "0xB0")]
    protected CustomNavigationPoint _coverInMiddle;

    [Token(Token = "0x40013CE")]
    [FieldOffset(Offset = "0xB8")]
    private float _nextCheckCoverInMiddle;

    [Token(Token = "0x6001A5B")]
    [Address(RVA = "0x10A63A0", Offset = "0x10A4DA0", VA = "0x1810A63A0")]
    protected BoarFightAbstractLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A5B token=0x6001A5B RVA=0x10A63A0");
    }

    [Token(Token = "0x6001A5C")]
    [Address(RVA = "0x10A87A0", Offset = "0x10A71A0", VA = "0x1810A87A0", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A5C token=0x6001A5C RVA=0x10A87A0");
    }

    [Token(Token = "0x6001A5D")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "66")]
    protected override AICoreActionEnd EndRunAwayGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A5D token=0x6001A5D RVA=0xF21D40");
    }

    [Token(Token = "0x6001A5E")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "67")]
    protected override AICoreActionEnd EndRunGas()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A5E token=0x6001A5E RVA=0xF21D40");
    }

    [Token(Token = "0x6001A5F")]
    [Address(RVA = "0x10A8BA0", Offset = "0x10A75A0", VA = "0x1810A8BA0")]
    protected void RecheckCoverAtMiddle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A5F token=0x6001A5F RVA=0x10A8BA0");
    }

    [Token(Token = "0x6001A60")]
    [Address(RVA = "0x10A9030", Offset = "0x10A7A30", VA = "0x1810A9030")]
    protected CoverSearchData RecheckCoverData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A60 token=0x6001A60 RVA=0x10A9030");
    }
}

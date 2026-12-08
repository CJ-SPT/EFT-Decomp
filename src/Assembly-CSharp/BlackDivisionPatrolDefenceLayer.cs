// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003C8")]
public class BlackDivisionPatrolDefenceLayer : PatrolStayAtPositionLayer
{
    [Token(Token = "0x40013A8")]
    [FieldOffset(Offset = "0xD0")]
    protected BossFinder<BossBlackDivision> _boss;

    [Token(Token = "0x40013A9")]
    [FieldOffset(Offset = "0xD8")]
    private Vector3 _offset;

    [Token(Token = "0x6001A18")]
    [Address(RVA = "0x10A1910", Offset = "0x10A0310", VA = "0x1810A1910")]
    public BlackDivisionPatrolDefenceLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A18 token=0x6001A18 RVA=0x10A1910");
    }

    [Token(Token = "0x6001A19")]
    [Address(RVA = "0x10A1B50", Offset = "0x10A0550", VA = "0x1810A1B50", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A19 token=0x6001A19 RVA=0x10A1B50");
    }

    [Token(Token = "0x6001A1A")]
    [Address(RVA = "0x10A2070", Offset = "0x10A0A70", VA = "0x1810A2070", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A1A token=0x6001A1A RVA=0x10A2070");
    }

    [Token(Token = "0x6001A1B")]
    [Address(RVA = "0x10A20F0", Offset = "0x10A0AF0", VA = "0x1810A20F0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A1B token=0x6001A1B RVA=0x10A20F0");
    }

    [Token(Token = "0x6001A1C")]
    [Address(RVA = "0x10A2310", Offset = "0x10A0D10", VA = "0x1810A2310", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A1C token=0x6001A1C RVA=0x10A2310");
    }
}

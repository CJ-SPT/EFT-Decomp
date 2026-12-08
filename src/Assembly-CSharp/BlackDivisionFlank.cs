// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003C5")]
public class BlackDivisionFlank : BlackDivisionAbstract
{
    [Token(Token = "0x40013A1")]
    [FieldOffset(Offset = "0x98")]
    private bool _laskIsAttackMoving;

    [Token(Token = "0x40013A2")]
    [FieldOffset(Offset = "0xA0")]
    private PeriodicCheck _checkIsAnyOneHit;

    [Token(Token = "0x40013A3")]
    [FieldOffset(Offset = "0xA8")]
    private Vector3? _flankTarget;

    [Token(Token = "0x60019FD")]
    [Address(RVA = "0x109FB50", Offset = "0x109E550", VA = "0x18109FB50")]
    public BlackDivisionFlank(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019FD token=0x60019FD RVA=0x109FB50");
    }

    [Token(Token = "0x60019FE")]
    [Address(RVA = "0x109FD40", Offset = "0x109E740", VA = "0x18109FD40")]
    private bool IsAnyOneHit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019FE token=0x60019FE RVA=0x109FD40");
    }

    [Token(Token = "0x60019FF")]
    [Address(RVA = "0x109FEE0", Offset = "0x109E8E0", VA = "0x18109FEE0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019FF token=0x60019FF RVA=0x109FEE0");
    }

    [Token(Token = "0x6001A00")]
    [Address(RVA = "0x10A0450", Offset = "0x109EE50", VA = "0x1810A0450", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A00 token=0x6001A00 RVA=0x10A0450");
    }

    [Token(Token = "0x6001A01")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A01 token=0x6001A01 RVA=0xF21D40");
    }

    [Token(Token = "0x6001A02")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A02 token=0x6001A02 RVA=0xF21D40");
    }

    [Token(Token = "0x6001A03")]
    [Address(RVA = "0x10A0720", Offset = "0x109F120", VA = "0x1810A0720", Slot = "36")]
    protected override AICoreActionEnd EndMoveStealthy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A03 token=0x6001A03 RVA=0x10A0720");
    }

    [Token(Token = "0x6001A04")]
    [Address(RVA = "0x10A0720", Offset = "0x109F120", VA = "0x1810A0720", Slot = "37")]
    protected override AICoreActionEnd EndAttackMovingFlank()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A04 token=0x6001A04 RVA=0x10A0720");
    }

    [Token(Token = "0x6001A05")]
    [Address(RVA = "0x10A0750", Offset = "0x109F150", VA = "0x1810A0750")]
    protected AICoreActionEnd EndAttackMovingMy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A05 token=0x6001A05 RVA=0x10A0750");
    }

    [Token(Token = "0x6001A06")]
    [Address(RVA = "0x10A0720", Offset = "0x109F120", VA = "0x1810A0720", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A06 token=0x6001A06 RVA=0x10A0720");
    }

    [Token(Token = "0x6001A07")]
    [Address(RVA = "0x10A09D0", Offset = "0x109F3D0", VA = "0x1810A09D0", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A07 token=0x6001A07 RVA=0x10A09D0");
    }

    [Token(Token = "0x6001A08")]
    [Address(RVA = "0x10A0B00", Offset = "0x109F500", VA = "0x1810A0B00", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A08 token=0x6001A08 RVA=0x10A0B00");
    }

    [Token(Token = "0x6001A09")]
    [Address(RVA = "0x10A0BB0", Offset = "0x109F5B0", VA = "0x1810A0BB0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001A09 token=0x6001A09 RVA=0x10A0BB0");
    }
}

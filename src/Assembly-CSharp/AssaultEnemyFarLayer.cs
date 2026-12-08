// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003B9")]
public class AssaultEnemyFarLayer : BaseLogicLayer
{
    [Token(Token = "0x4001384")]
    [FieldOffset(Offset = "0x90")]
    private float _visibleEndHoldTime;

    [Token(Token = "0x4001385")]
    [FieldOffset(Offset = "0x94")]
    private float _nextUsageTime;

    [Token(Token = "0x6001947")]
    [Address(RVA = "0xF2CE00", Offset = "0xF2B800", VA = "0x180F2CE00")]
    public AssaultEnemyFarLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001947 token=0x6001947 RVA=0xF2CE00");
    }

    [Token(Token = "0x6001948")]
    [Address(RVA = "0xF2CE20", Offset = "0xF2B820", VA = "0x180F2CE20", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001948 token=0x6001948 RVA=0xF2CE20");
    }

    [Token(Token = "0x6001949")]
    [Address(RVA = "0xF2CE80", Offset = "0xF2B880", VA = "0x180F2CE80")]
    private float FightDistanceForCurrentWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001949 token=0x6001949 RVA=0xF2CE80");
    }

    [Token(Token = "0x600194A")]
    [Address(RVA = "0xF2D090", Offset = "0xF2BA90", VA = "0x180F2D090", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600194A token=0x600194A RVA=0xF2D090");
    }

    [Token(Token = "0x600194B")]
    [Address(RVA = "0xF2D100", Offset = "0xF2BB00", VA = "0x180F2D100", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600194B token=0x600194B RVA=0xF2D100");
    }

    [Token(Token = "0x600194C")]
    [Address(RVA = "0xF2D140", Offset = "0xF2BB40", VA = "0x180F2D140", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600194C token=0x600194C RVA=0xF2D140");
    }

    [Token(Token = "0x600194D")]
    [Address(RVA = "0xF2D2A0", Offset = "0xF2BCA0", VA = "0x180F2D2A0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600194D token=0x600194D RVA=0xF2D2A0");
    }

    [Token(Token = "0x600194E")]
    [Address(RVA = "0xF2D5A0", Offset = "0xF2BFA0", VA = "0x180F2D5A0", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600194E token=0x600194E RVA=0xF2D5A0");
    }

    [Token(Token = "0x600194F")]
    [Address(RVA = "0xF2D690", Offset = "0xF2C090", VA = "0x180F2D690", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600194F token=0x600194F RVA=0xF2D690");
    }
}

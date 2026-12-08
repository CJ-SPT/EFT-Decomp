// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003FE")]
public class FollowerGluharFightProtectLayer : PmcLayer
{
    [Token(Token = "0x40014D5")]
    [FieldOffset(Offset = "0xD8")]
    private BossFinder<BossGluhar> _boss;

    [Token(Token = "0x40014D6")]
    [FieldOffset(Offset = "0xE0")]
    private CustomNavigationPoint CoverAtHome;

    [Token(Token = "0x40014D7")]
    [FieldOffset(Offset = "0xE8")]
    private float _nextCheckCover;

    [Token(Token = "0x6001C54")]
    [Address(RVA = "0x13E34F0", Offset = "0x13E1EF0", VA = "0x1813E34F0")]
    public FollowerGluharFightProtectLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C54 token=0x6001C54 RVA=0x13E34F0");
    }

    [Token(Token = "0x6001C55")]
    [Address(RVA = "0x13E36B0", Offset = "0x13E20B0", VA = "0x1813E36B0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C55 token=0x6001C55 RVA=0x13E36B0");
    }

    [Token(Token = "0x6001C56")]
    [Address(RVA = "0x13E36F0", Offset = "0x13E20F0", VA = "0x1813E36F0", Slot = "10")]
    protected override void OnActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C56 token=0x6001C56 RVA=0x13E36F0");
    }

    [Token(Token = "0x6001C57")]
    [Address(RVA = "0x13E3750", Offset = "0x13E2150", VA = "0x1813E3750", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C57 token=0x6001C57 RVA=0x13E3750");
    }

    [Token(Token = "0x6001C58")]
    [Address(RVA = "0x13E3890", Offset = "0x13E2290", VA = "0x1813E3890")]
    public bool FightAtHome()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C58 token=0x6001C58 RVA=0x13E3890");
    }

    [Token(Token = "0x6001C59")]
    [Address(RVA = "0x13E3900", Offset = "0x13E2300", VA = "0x1813E3900")]
    public void CalcInnerCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C59 token=0x6001C59 RVA=0x13E3900");
    }

    [Token(Token = "0x6001C5A")]
    [Address(RVA = "0x13E3F80", Offset = "0x13E2980", VA = "0x1813E3F80", Slot = "117")]
    protected override bool ProtectWantKill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C5A token=0x6001C5A RVA=0x13E3F80");
    }

    [Token(Token = "0x6001C5B")]
    [Address(RVA = "0x13E4000", Offset = "0x13E2A00", VA = "0x1813E4000", Slot = "118")]
    protected override bool ProtectCareKill()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C5B token=0x6001C5B RVA=0x13E4000");
    }

    [Token(Token = "0x6001C5C")]
    [Address(RVA = "0x13E4020", Offset = "0x13E2A20", VA = "0x1813E4020", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C5C token=0x6001C5C RVA=0x13E4020");
    }

    [Token(Token = "0x6001C5D")]
    [Address(RVA = "0x13E40F0", Offset = "0x13E2AF0", VA = "0x1813E40F0", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C5D token=0x6001C5D RVA=0x13E40F0");
    }

    [Token(Token = "0x6001C5E")]
    [Address(RVA = "0x13E4330", Offset = "0x13E2D30", VA = "0x1813E4330")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> FightAtZone()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C5E token=0x6001C5E RVA=0x13E4330");
    }

    [Token(Token = "0x6001C5F")]
    [Address(RVA = "0x13E45A0", Offset = "0x13E2FA0", VA = "0x1813E45A0", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001C5F token=0x6001C5F RVA=0x13E45A0");
    }
}

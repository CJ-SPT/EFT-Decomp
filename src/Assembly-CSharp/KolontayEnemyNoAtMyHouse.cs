// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000425")]
public class KolontayEnemyNoAtMyHouse : KolontayAbstractFightLayer
{
    [Token(Token = "0x400155E")]
    [FieldOffset(Offset = "0xA0")]
    private readonly BossFinder<BossKolontay> _boss;

    [Token(Token = "0x400155F")]
    private const bool MUST_BE_PERIOD_TO_LEAVE_ZONE = true;

    [Token(Token = "0x4001560")]
    private const float PERIOD_TO_LEAVE_ZONE = 6f;

    [Token(Token = "0x6001DA7")]
    [Address(RVA = "0x156DFE0", Offset = "0x156C9E0", VA = "0x18156DFE0")]
    public KolontayEnemyNoAtMyHouse(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DA7 token=0x6001DA7 RVA=0x156DFE0");
    }

    [Token(Token = "0x6001DA8")]
    [Address(RVA = "0x156E150", Offset = "0x156CB50", VA = "0x18156E150", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DA8 token=0x6001DA8 RVA=0x156E150");
    }

    [Token(Token = "0x6001DA9")]
    [Address(RVA = "0x156E3A0", Offset = "0x156CDA0", VA = "0x18156E3A0", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DA9 token=0x6001DA9 RVA=0x156E3A0");
    }

    [Token(Token = "0x6001DAA")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DAA token=0x6001DAA RVA=0xF21D40");
    }

    [Token(Token = "0x6001DAB")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DAB token=0x6001DAB RVA=0xF21D40");
    }

    [Token(Token = "0x6001DAC")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "51")]
    protected override AICoreActionEnd EndOneMeleeAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DAC token=0x6001DAC RVA=0xF21D40");
    }

    [Token(Token = "0x6001DAD")]
    [Address(RVA = "0x156E630", Offset = "0x156D030", VA = "0x18156E630", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DAD token=0x6001DAD RVA=0x156E630");
    }

    [Token(Token = "0x6001DAE")]
    [Address(RVA = "0x156E7C0", Offset = "0x156D1C0", VA = "0x18156E7C0", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DAE token=0x6001DAE RVA=0x156E7C0");
    }

    [Token(Token = "0x6001DAF")]
    [Address(RVA = "0x156E8C0", Offset = "0x156D2C0", VA = "0x18156E8C0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DAF token=0x6001DAF RVA=0x156E8C0");
    }

    [Token(Token = "0x6001DB0")]
    [Address(RVA = "0x156EB70", Offset = "0x156D570", VA = "0x18156EB70", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DB0 token=0x6001DB0 RVA=0x156EB70");
    }

    [Token(Token = "0x6001DB1")]
    [Address(RVA = "0x156EE30", Offset = "0x156D830", VA = "0x18156EE30", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001DB1 token=0x6001DB1 RVA=0x156EE30");
    }
}

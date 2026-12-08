// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000468")]
public class VSRFAssault : BaseLogicLayer
{
    [Token(Token = "0x400176D")]
    public const float PERIOD_TO_HEAL = 20f;

    [Token(Token = "0x400176E")]
    public const float GO_TO_ENEMY_PERIOD = 10f;

    [Token(Token = "0x400176F")]
    public const float GO_TO_ENEMY_REFRESH = 15f;

    [Token(Token = "0x4001770")]
    [FieldOffset(Offset = "0x90")]
    private float _nextCheckCoverInMiddle;

    [Token(Token = "0x4001771")]
    [FieldOffset(Offset = "0x94")]
    private float _coverPeriodEnds;

    [Token(Token = "0x4001772")]
    [FieldOffset(Offset = "0x98")]
    private PeriodicCheck _сanMoveToNextRndPos;

    [Token(Token = "0x4001773")]
    [FieldOffset(Offset = "0xA0")]
    protected CustomNavigationPoint _coverInMiddle;

    [Token(Token = "0x4001774")]
    [FieldOffset(Offset = "0xA8")]
    private float _endGoToEnemy;

    [Token(Token = "0x4001775")]
    [FieldOffset(Offset = "0xAC")]
    private float _canNextGo;

    [Token(Token = "0x4001776")]
    [FieldOffset(Offset = "0xB0")]
    private float _startShootFromPlace;

    [Token(Token = "0x4001777")]
    [FieldOffset(Offset = "0xB4")]
    private float _shootFromPeriod;

    [Token(Token = "0x6002118")]
    [Address(RVA = "0x1A28D80", Offset = "0x1A27780", VA = "0x181A28D80")]
    public VSRFAssault(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002118 token=0x6002118 RVA=0x1A28D80");
    }

    [Token(Token = "0x6002119")]
    [Address(RVA = "0x1A28F50", Offset = "0x1A27950", VA = "0x181A28F50", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002119 token=0x6002119 RVA=0x1A28F50");
    }

    [Token(Token = "0x600211A")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10")]
    private bool CanMoveToNextRndPos()
    {
        // Reimplemented token=0x0600211A nativeRVA=0x746A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return true;
    }

    [Token(Token = "0x600211B")]
    [Address(RVA = "0x1A29510", Offset = "0x1A27F10", VA = "0x181A29510", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600211B token=0x600211B RVA=0x1A29510");
    }

    [Token(Token = "0x600211C")]
    [Address(RVA = "0x1A29610", Offset = "0x1A28010", VA = "0x181A29610")]
    protected void RecheckCoverAtMiddle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600211C token=0x600211C RVA=0x1A29610");
    }

    [Token(Token = "0x600211D")]
    [Address(RVA = "0x1A298F0", Offset = "0x1A282F0", VA = "0x181A298F0")]
    protected CoverSearchData ShootData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600211D token=0x600211D RVA=0x1A298F0");
    }

    [Token(Token = "0x600211E")]
    [Address(RVA = "0x1A29BE0", Offset = "0x1A285E0", VA = "0x181A29BE0", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600211E token=0x600211E RVA=0x1A29BE0");
    }

    [Token(Token = "0x600211F")]
    [Address(RVA = "0x1A29D40", Offset = "0x1A28740", VA = "0x181A29D40")]
    private bool HaveSeenRecently(EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600211F token=0x600211F RVA=0x1A29D40");
    }

    [Token(Token = "0x6002120")]
    [Address(RVA = "0x1A29DC0", Offset = "0x1A287C0", VA = "0x181A29DC0")]
    private bool ShouldHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002120 token=0x6002120 RVA=0x1A29DC0");
    }

    [Token(Token = "0x6002121")]
    [Address(RVA = "0x1A29F80", Offset = "0x1A28980", VA = "0x181A29F80", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002121 token=0x6002121 RVA=0x1A29F80");
    }

    [Token(Token = "0x6002122")]
    [Address(RVA = "0x1A2A290", Offset = "0x1A28C90", VA = "0x181A2A290", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002122 token=0x6002122 RVA=0x1A2A290");
    }

    [Token(Token = "0x6002123")]
    [Address(RVA = "0x1A2A4F0", Offset = "0x1A28EF0", VA = "0x181A2A4F0", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002123 token=0x6002123 RVA=0x1A2A4F0");
    }

    [Token(Token = "0x6002124")]
    [Address(RVA = "0x1A2A610", Offset = "0x1A29010", VA = "0x181A2A610", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002124 token=0x6002124 RVA=0x1A2A610");
    }

    [Token(Token = "0x6002125")]
    [Address(RVA = "0x1A2A690", Offset = "0x1A29090", VA = "0x181A2A690", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002125 token=0x6002125 RVA=0x1A2A690");
    }
}

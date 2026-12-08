// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20003BC")]
public class AvoidDangerLayer : BaseLogicLayer
{
    [Token(Token = "0x400138D")]
    [FieldOffset(Offset = "0x90")]
    private float _lastUseAvoidLayer;

    [Token(Token = "0x17000559")]
    public float LastUseAvoidLayer
    {
        [Token(Token = "0x6001970")]
        [Address(RVA = "0x87D750", Offset = "0x87C150", VA = "0x18087D750")]
        get
        {
            // Reimplemented token=0x06001970 nativeRVA=0x87D750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lastUseAvoidLayer;
        }
    }

    [Token(Token = "0x600196F")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    public AvoidDangerLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600196F token=0x600196F RVA=0xF206C0");
    }

    [Token(Token = "0x6001971")]
    [Address(RVA = "0xF31A00", Offset = "0xF30400", VA = "0x180F31A00", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001971 token=0x6001971 RVA=0xF31A00");
    }

    [Token(Token = "0x6001972")]
    [Address(RVA = "0xF32190", Offset = "0xF30B90", VA = "0x180F32190")]
    private bool HaveEnemyAndCanShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001972 token=0x6001972 RVA=0xF32190");
    }

    [Token(Token = "0x6001973")]
    [Address(RVA = "0xF32220", Offset = "0xF30C20", VA = "0x180F32220", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001973 token=0x6001973 RVA=0xF32220");
    }

    [Token(Token = "0x6001974")]
    [Address(RVA = "0xF326C0", Offset = "0xF310C0", VA = "0x180F326C0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001974 token=0x6001974 RVA=0xF326C0");
    }

    [Token(Token = "0x6001975")]
    [Address(RVA = "0xF32700", Offset = "0xF31100", VA = "0x180F32700", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001975 token=0x6001975 RVA=0xF32700");
    }

    [Token(Token = "0x6001976")]
    [Address(RVA = "0xF328F0", Offset = "0xF312F0", VA = "0x180F328F0", Slot = "112")]
    protected override AICoreActionEnd EndRunAwayArtillery()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001976 token=0x6001976 RVA=0xF328F0");
    }

    [Token(Token = "0x6001977")]
    [Address(RVA = "0xF32970", Offset = "0xF31370", VA = "0x180F32970", Slot = "117")]
    protected virtual bool CanFightUnderArtillery()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001977 token=0x6001977 RVA=0xF32970");
    }

    [Token(Token = "0x6001978")]
    [Address(RVA = "0xF32A40", Offset = "0xF31440", VA = "0x180F32A40")]
    private bool WantKillEnemyNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001978 token=0x6001978 RVA=0xF32A40");
    }

    [Token(Token = "0x6001979")]
    [Address(RVA = "0xF32AE0", Offset = "0xF314E0", VA = "0x180F32AE0", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001979 token=0x6001979 RVA=0xF32AE0");
    }

    [Token(Token = "0x600197A")]
    [Address(RVA = "0xF32BC0", Offset = "0xF315C0", VA = "0x180F32BC0", Slot = "24")]
    protected override AICoreActionEnd EndTurnAway()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600197A token=0x600197A RVA=0xF32BC0");
    }

    [Token(Token = "0x600197B")]
    [Address(RVA = "0xF32D00", Offset = "0xF31700", VA = "0x180F32D00", Slot = "66")]
    protected override AICoreActionEnd EndRunAwayGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600197B token=0x600197B RVA=0xF32D00");
    }

    [Token(Token = "0x600197C")]
    [Address(RVA = "0xF32DE0", Offset = "0xF317E0", VA = "0x180F32DE0", Slot = "67")]
    protected override AICoreActionEnd EndRunGas()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600197C token=0x600197C RVA=0xF32DE0");
    }

    [Token(Token = "0x600197D")]
    [Address(RVA = "0xF32EF0", Offset = "0xF318F0", VA = "0x180F32EF0")]
    protected CustomNavigationPoint DoExtraSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600197D token=0x600197D RVA=0xF32EF0");
    }

    [Token(Token = "0x600197E")]
    [Address(RVA = "0xF33030", Offset = "0xF31A30", VA = "0x180F33030")]
    protected bool PeaceSmokeGrenadeNear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600197E token=0x600197E RVA=0xF33030");
    }

    [Token(Token = "0x600197F")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "17")]
    protected override AICoreActionEnd EndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600197F token=0x600197F RVA=0xF21D40");
    }

    [Token(Token = "0x6001980")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "18")]
    protected override AICoreActionEnd EndStandBy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001980 token=0x6001980 RVA=0xF21D40");
    }

    [Token(Token = "0x6001981")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "21")]
    protected override AICoreActionEnd EndKhorovodChristmasEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001981 token=0x6001981 RVA=0xF21D40");
    }

    [Token(Token = "0x6001982")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "23")]
    protected override AICoreActionEnd EndDoGiftChristmasEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001982 token=0x6001982 RVA=0xF21D40");
    }

    [Token(Token = "0x6001983")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "25")]
    protected override AICoreActionEnd EndDogFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001983 token=0x6001983 RVA=0xF21D40");
    }

    [Token(Token = "0x6001984")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "26")]
    protected override AICoreActionEnd EndRunToStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001984 token=0x6001984 RVA=0xF21D40");
    }

    [Token(Token = "0x6001985")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "27")]
    protected override AICoreActionEnd EndPanicSitting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001985 token=0x6001985 RVA=0xF21D40");
    }

    [Token(Token = "0x6001986")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "28")]
    protected override AICoreActionEnd EndRunToEnemyZigZag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001986 token=0x6001986 RVA=0xF21D40");
    }

    [Token(Token = "0x6001987")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001987 token=0x6001987 RVA=0xF21D40");
    }

    [Token(Token = "0x6001988")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "30")]
    protected override AICoreActionEnd EndSuppressFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001988 token=0x6001988 RVA=0xF21D40");
    }

    [Token(Token = "0x6001989")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "34")]
    protected override AICoreActionEnd EndRepairMalfunction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001989 token=0x6001989 RVA=0xF21D40");
    }

    [Token(Token = "0x600198A")]
    [Address(RVA = "0xF33080", Offset = "0xF31A80", VA = "0x180F33080", Slot = "40")]
    protected override AICoreActionEnd EndLayNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600198A token=0x600198A RVA=0xF33080");
    }

    [Token(Token = "0x600198B")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "41")]
    protected override AICoreActionEnd EndSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600198B token=0x600198B RVA=0xF21D40");
    }

    [Token(Token = "0x600198C")]
    [Address(RVA = "0xF33150", Offset = "0xF31B50", VA = "0x180F33150", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600198C token=0x600198C RVA=0xF33150");
    }

    [Token(Token = "0x600198D")]
    [Address(RVA = "0xF331B0", Offset = "0xF31BB0", VA = "0x180F331B0", Slot = "43")]
    protected override AICoreActionEnd EndHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600198D token=0x600198D RVA=0xF331B0");
    }

    [Token(Token = "0x600198E")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "44")]
    protected override AICoreActionEnd EndSimplePatrol()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600198E token=0x600198E RVA=0xF21D40");
    }

    [Token(Token = "0x600198F")]
    [Address(RVA = "0xF332B0", Offset = "0xF31CB0", VA = "0x180F332B0", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600198F token=0x600198F RVA=0xF332B0");
    }

    [Token(Token = "0x6001990")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001990 token=0x6001990 RVA=0xF21D40");
    }

    [Token(Token = "0x6001991")]
    [Address(RVA = "0xF33390", Offset = "0xF31D90", VA = "0x180F33390", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001991 token=0x6001991 RVA=0xF33390");
    }

    [Token(Token = "0x6001992")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "48")]
    protected override AICoreActionEnd EndSuppressGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001992 token=0x6001992 RVA=0xF21D40");
    }

    [Token(Token = "0x6001993")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "49")]
    protected override AICoreActionEnd EndRunAndThrowGrenadeFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001993 token=0x6001993 RVA=0xF21D40");
    }

    [Token(Token = "0x6001994")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "51")]
    protected override AICoreActionEnd EndOneMeleeAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001994 token=0x6001994 RVA=0xF21D40");
    }

    [Token(Token = "0x6001995")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "52")]
    protected override AICoreActionEnd EndHealAnotherTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001995 token=0x6001995 RVA=0xF21D40");
    }

    [Token(Token = "0x6001996")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "53")]
    protected override AICoreActionEnd EndAxeTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001996 token=0x6001996 RVA=0xF21D40");
    }

    [Token(Token = "0x6001997")]
    [Address(RVA = "0xF33150", Offset = "0xF31B50", VA = "0x180F33150", Slot = "54")]
    protected override AICoreActionEnd EndStimulators()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001997 token=0x6001997 RVA=0xF33150");
    }

    [Token(Token = "0x6001998")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "55")]
    protected override AICoreActionEnd EndShootFromStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001998 token=0x6001998 RVA=0xF21D40");
    }

    [Token(Token = "0x6001999")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "56")]
    protected override AICoreActionEnd EndSuppressStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001999 token=0x6001999 RVA=0xF21D40");
    }

    [Token(Token = "0x600199A")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "57")]
    protected override AICoreActionEnd EndGrenadeSuicide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600199A token=0x600199A RVA=0xF21D40");
    }

    [Token(Token = "0x600199B")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "60")]
    protected override AICoreActionEnd EndLeaveMap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600199B token=0x600199B RVA=0xF21D40");
    }

    [Token(Token = "0x600199C")]
    [Address(RVA = "0xF22230", Offset = "0xF20C30", VA = "0x180F22230", Slot = "61")]
    protected override AICoreActionEnd EndDeadBody()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600199C token=0x600199C RVA=0xF22230");
    }

    [Token(Token = "0x600199D")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "62")]
    protected override AICoreActionEnd EndFriendlyTilt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600199D token=0x600199D RVA=0xF21D40");
    }

    [Token(Token = "0x600199E")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "63")]
    protected override AICoreActionEnd EndEatDrink()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600199E token=0x600199E RVA=0xF21D40");
    }

    [Token(Token = "0x600199F")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "64")]
    protected override AICoreActionEnd EndWatchSecondWeapon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600199F token=0x600199F RVA=0xF21D40");
    }

    [Token(Token = "0x60019A0")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "65")]
    protected override AICoreActionEnd EndRunToCoverZigZag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019A0 token=0x60019A0 RVA=0xF21D40");
    }

    [Token(Token = "0x60019A1")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "70")]
    protected override AICoreActionEnd EndFollowerPatrolItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019A1 token=0x60019A1 RVA=0xF21D40");
    }

    [Token(Token = "0x60019A2")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "71")]
    protected override AICoreActionEnd EndAlternativePatrol()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019A2 token=0x60019A2 RVA=0xF21D40");
    }

    [Token(Token = "0x60019A3")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "72")]
    protected override AICoreActionEnd EndTakeItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019A3 token=0x60019A3 RVA=0xF21D40");
    }

    [Token(Token = "0x60019A4")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "73")]
    protected override AICoreActionEnd EndDropItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019A4 token=0x60019A4 RVA=0xF21D40");
    }

    [Token(Token = "0x60019A5")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "74")]
    protected override AICoreActionEnd EndGestus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019A5 token=0x60019A5 RVA=0xF21D40");
    }

    [Token(Token = "0x60019A6")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "75")]
    protected override AICoreActionEnd EndPeaceful()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019A6 token=0x60019A6 RVA=0xF21D40");
    }

    [Token(Token = "0x60019A7")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "76")]
    protected override AICoreActionEnd EndPeaceHardAim()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019A7 token=0x60019A7 RVA=0xF21D40");
    }

    [Token(Token = "0x60019A8")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "77")]
    protected override AICoreActionEnd EndPeaceLook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019A8 token=0x60019A8 RVA=0xF21D40");
    }

    [Token(Token = "0x60019A9")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019A9 token=0x60019A9 RVA=0xF21D40");
    }

    [Token(Token = "0x60019AA")]
    [Address(RVA = "0xF333E0", Offset = "0xF31DE0", VA = "0x180F333E0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019AA token=0x60019AA RVA=0xF333E0");
    }

    [Token(Token = "0x60019AB")]
    [Address(RVA = "0xF336F0", Offset = "0xF320F0", VA = "0x180F336F0")]
    protected bool IsInGoodCoverForGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019AB token=0x60019AB RVA=0xF336F0");
    }

    [Token(Token = "0x60019AC")]
    [Address(RVA = "0xF337B0", Offset = "0xF321B0", VA = "0x180F337B0")]
    private bool IsInGoodCoverForArtillery()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019AC token=0x60019AC RVA=0xF337B0");
    }

    [Token(Token = "0x60019AD")]
    [Address(RVA = "0xF33840", Offset = "0xF32240", VA = "0x180F33840")]
    private bool IsInGoodCoverForBTR()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019AD token=0x60019AD RVA=0xF33840");
    }

    [Token(Token = "0x60019AE")]
    [Address(RVA = "0xF25780", Offset = "0xF24180", VA = "0x180F25780", Slot = "82")]
    protected override AICoreActionEnd EndFlashed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019AE token=0x60019AE RVA=0xF25780");
    }

    [Token(Token = "0x60019AF")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "83")]
    protected override AICoreActionEnd EndShootToSmoke()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019AF token=0x60019AF RVA=0xF21D40");
    }

    [Token(Token = "0x60019B0")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "84")]
    protected override AICoreActionEnd EndDoorOpenRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019B0 token=0x60019B0 RVA=0xF21D40");
    }

    [Token(Token = "0x60019B1")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "85")]
    protected override AICoreActionEnd EndWarnPlayer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019B1 token=0x60019B1 RVA=0xF21D40");
    }

    [Token(Token = "0x60019B2")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "86")]
    protected override AICoreActionEnd EndFollowMeRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019B2 token=0x60019B2 RVA=0xF21D40");
    }

    [Token(Token = "0x60019B3")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "87")]
    protected override AICoreActionEnd EndDebugMove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019B3 token=0x60019B3 RVA=0xF21D40");
    }

    [Token(Token = "0x60019B4")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "88")]
    protected override AICoreActionEnd EndDebugRun()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019B4 token=0x60019B4 RVA=0xF21D40");
    }

    [Token(Token = "0x60019B5")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "89")]
    protected override AICoreActionEnd EndDebugDrop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019B5 token=0x60019B5 RVA=0xF21D40");
    }

    [Token(Token = "0x60019B6")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "90")]
    protected override AICoreActionEnd EndDebugTake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019B6 token=0x60019B6 RVA=0xF21D40");
    }

    [Token(Token = "0x60019B7")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "91")]
    protected override AICoreActionEnd EndDebugGestus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019B7 token=0x60019B7 RVA=0xF21D40");
    }

    [Token(Token = "0x60019B8")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "92")]
    protected override AICoreActionEnd EndDebugLay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019B8 token=0x60019B8 RVA=0xF21D40");
    }

    [Token(Token = "0x60019B9")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "93")]
    protected override AICoreActionEnd EndDebugGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019B9 token=0x60019B9 RVA=0xF21D40");
    }

    [Token(Token = "0x60019BA")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "94")]
    protected override AICoreActionEnd EndDebugGrenadeHoldPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019BA token=0x60019BA RVA=0xF21D40");
    }

    [Token(Token = "0x60019BB")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "95")]
    protected override AICoreActionEnd EndDebugMelee()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019BB token=0x60019BB RVA=0xF21D40");
    }

    [Token(Token = "0x60019BC")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "100")]
    protected override AICoreActionEnd EndDebugMeleeChange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019BC token=0x60019BC RVA=0xF21D40");
    }

    [Token(Token = "0x60019BD")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "101")]
    protected override AICoreActionEnd EndDebugRotateHead()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019BD token=0x60019BD RVA=0xF21D40");
    }

    [Token(Token = "0x60019BE")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "102")]
    protected override AICoreActionEnd EndDebugRotate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019BE token=0x60019BE RVA=0xF21D40");
    }

    [Token(Token = "0x60019BF")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "104")]
    protected override AICoreActionEnd EndDebugRunToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019BF token=0x60019BF RVA=0xF21D40");
    }

    [Token(Token = "0x60019C0")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "105")]
    protected override AICoreActionEnd EndDebugRunToCloseCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019C0 token=0x60019C0 RVA=0xF21D40");
    }

    [Token(Token = "0x60019C1")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "108")]
    protected override AICoreActionEnd EndDebugShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019C1 token=0x60019C1 RVA=0xF21D40");
    }

    [Token(Token = "0x60019C2")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "109")]
    protected override AICoreActionEnd EndDebugStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019C2 token=0x60019C2 RVA=0xF21D40");
    }

    [Token(Token = "0x60019C3")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "110")]
    protected override AICoreActionEnd EndDebugWeaponChange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019C3 token=0x60019C3 RVA=0xF21D40");
    }

    [Token(Token = "0x60019C4")]
    [Address(RVA = "0xF338A0", Offset = "0xF322A0", VA = "0x180F338A0")]
    [CompilerGenerated]
    private bool _003CDoExtraSearch_003Eb__16_0(GroupPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060019C4 token=0x60019C4 RVA=0xF338A0");
    }
}

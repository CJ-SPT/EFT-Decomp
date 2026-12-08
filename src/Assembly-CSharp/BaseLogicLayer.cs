// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003A5")]
public abstract class BaseLogicLayer : BaseLogicLayerSimple
{
    [Token(Token = "0x4001361")]
    private const float SHOOT_IMMEDIATELY_PERIOD_SEC = 5f;

    [Token(Token = "0x4001362")]
    private const float MAX_PERIOD_SUPPRES_GRENADE = 6f;

    [Token(Token = "0x4001363")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    protected AICoreActionResult<BotLogicDecision, CoreActionResultParams> _stubLogic;

    [Token(Token = "0x4001364")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    protected bool _endHoldEnable;

    [Token(Token = "0x4001365")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    protected float _endHoldTime;

    [Token(Token = "0x4001366")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    protected BotLogicDecision? _nextLogic;

    [Token(Token = "0x4001367")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private bool _lastCanRunToEnemy;

    [Token(Token = "0x6001825")]
    [Address(RVA = "0xF1F9D0", Offset = "0xF1E3D0", VA = "0x180F1F9D0")]
    public static BotLogicDecision TryMoveToEnemy(BotOwner bot, BotLogicDecision runDecision = BotLogicDecision.runToEnemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001825 token=0x6001825 RVA=0xF1F9D0");
    }

    [Token(Token = "0x6001826")]
    [Address(RVA = "0xF203B0", Offset = "0xF1EDB0", VA = "0x180F203B0")]
    public static bool CheckMedsToStop(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001826 token=0x6001826 RVA=0xF203B0");
    }

    [Token(Token = "0x6001827")]
    [Address(RVA = "0xF20490", Offset = "0xF1EE90", VA = "0x180F20490")]
    public static bool IsPointInsideDangerZone(BotOwner bot, Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001827 token=0x6001827 RVA=0xF20490");
    }

    [Token(Token = "0x6001828")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    protected BaseLogicLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001828 token=0x6001828 RVA=0xF206C0");
    }

    [Token(Token = "0x6001829")]
    [Address(RVA = "0xF206D0", Offset = "0xF1F0D0", VA = "0x180F206D0")]
    protected bool ShallStartDogFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001829 token=0x6001829 RVA=0xF206D0");
    }

    [Token(Token = "0x600182A")]
    [Address(RVA = "0xF20700", Offset = "0xF1F100", VA = "0x180F20700", Slot = "114")]
    public virtual CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600182A token=0x600182A RVA=0xF20700");
    }

    [Token(Token = "0x600182B")]
    [Address(RVA = "0xF207A0", Offset = "0xF1F1A0", VA = "0x180F207A0")]
    public AICoreActionResult<BotLogicDecision, CoreActionResultParams>? InFightLogic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600182B token=0x600182B RVA=0xF207A0");
    }

    [Token(Token = "0x600182C")]
    [Address(RVA = "0xF20BE0", Offset = "0xF1F5E0", VA = "0x180F20BE0")]
    public void CalcActionNextFrame([Optional] BotLogicDecision? nextLogic)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600182C token=0x600182C RVA=0xF20BE0");
    }

    [Token(Token = "0x600182D")]
    [Address(RVA = "0xF20BF0", Offset = "0xF1F5F0", VA = "0x180F20BF0")]
    protected bool ShouldShootImmediately()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600182D token=0x600182D RVA=0xF20BF0");
    }

    [Token(Token = "0x600182E")]
    [Address(RVA = "0xF20D90", Offset = "0xF1F790", VA = "0x180F20D90")]
    protected bool CanShootLastPos(EnemyInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600182E token=0x600182E RVA=0xF20D90");
    }

    [Token(Token = "0x600182F")]
    [Address(RVA = "0xF21000", Offset = "0xF1FA00", VA = "0x180F21000")]
    protected bool ShallShootFromCover(out string cause)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600182F token=0x600182F RVA=0xF21000");
    }

    [Token(Token = "0x6001830")]
    [Address(RVA = "0xF212C0", Offset = "0xF1FCC0", VA = "0x180F212C0")]
    protected bool ShallEndHoldPositionCauseTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001830 token=0x6001830 RVA=0xF212C0");
    }

    [Token(Token = "0x6001831")]
    [Address(RVA = "0xF21350", Offset = "0xF1FD50", VA = "0x180F21350", Slot = "115")]
    protected virtual BotLogicDecision HoldFor(float sec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001831 token=0x6001831 RVA=0xF21350");
    }

    [Token(Token = "0x6001832")]
    [Address(RVA = "0xF21530", Offset = "0xF1FF30", VA = "0x180F21530")]
    protected AICoreActionResult<BotLogicDecision, CoreActionResultParams> AttackOrHoldOrShoot(
        [Optional] [DefaultParameterValue(0f)] float holdperiod,
        [Optional] string pref
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001832 token=0x6001832 RVA=0xF21530");
    }

    [Token(Token = "0x6001833")]
    [Address(RVA = "0xF21720", Offset = "0xF20120", VA = "0x180F21720")]
    protected bool HaveEnoughtBullets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001833 token=0x6001833 RVA=0xF21720");
    }

    [Token(Token = "0x6001834")]
    [Address(RVA = "0xF217F0", Offset = "0xF201F0", VA = "0x180F217F0")]
    protected bool HaveDoorBetweenBotAndEnemy(EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001834 token=0x6001834 RVA=0xF217F0");
    }

    [Token(Token = "0x6001835")]
    [Address(RVA = "0xF21CA0", Offset = "0xF206A0", VA = "0x180F21CA0")]
    protected CustomNavigationPoint StandartFindPoint(
        CoverSearchData data,
        Func<CoverSearchData, CustomNavigationPoint> p,
        bool checkCurrent
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001835 token=0x6001835 RVA=0xF21CA0");
    }

    [Token(Token = "0x6001836")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "66")]
    protected override AICoreActionEnd EndRunAwayGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001836 token=0x6001836 RVA=0xF21D40");
    }

    [Token(Token = "0x6001837")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "67")]
    protected override AICoreActionEnd EndRunGas()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001837 token=0x6001837 RVA=0xF21D40");
    }

    [Token(Token = "0x6001838")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "44")]
    protected override AICoreActionEnd EndSimplePatrol()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001838 token=0x6001838 RVA=0xF21D40");
    }

    [Token(Token = "0x6001839")]
    [Address(RVA = "0xF21D50", Offset = "0xF20750", VA = "0x180F21D50", Slot = "17")]
    protected override AICoreActionEnd EndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001839 token=0x6001839 RVA=0xF21D50");
    }

    [Token(Token = "0x600183A")]
    [Address(RVA = "0xF21F40", Offset = "0xF20940", VA = "0x180F21F40", Slot = "40")]
    protected override AICoreActionEnd EndLayNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600183A token=0x600183A RVA=0xF21F40");
    }

    [Token(Token = "0x600183B")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "71")]
    protected override AICoreActionEnd EndAlternativePatrol()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600183B token=0x600183B RVA=0xF21D40");
    }

    [Token(Token = "0x600183C")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "70")]
    protected override AICoreActionEnd EndFollowerPatrolItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600183C token=0x600183C RVA=0xF21D40");
    }

    [Token(Token = "0x600183D")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "72")]
    protected override AICoreActionEnd EndTakeItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600183D token=0x600183D RVA=0xF21D40");
    }

    [Token(Token = "0x600183E")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "73")]
    protected override AICoreActionEnd EndDropItem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600183E token=0x600183E RVA=0xF21D40");
    }

    [Token(Token = "0x600183F")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "74")]
    protected override AICoreActionEnd EndGestus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600183F token=0x600183F RVA=0xF21D40");
    }

    [Token(Token = "0x6001840")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "76")]
    protected override AICoreActionEnd EndPeaceHardAim()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001840 token=0x6001840 RVA=0xF21D40");
    }

    [Token(Token = "0x6001841")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "77")]
    protected override AICoreActionEnd EndPeaceLook()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001841 token=0x6001841 RVA=0xF21D40");
    }

    [Token(Token = "0x6001842")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "63")]
    protected override AICoreActionEnd EndEatDrink()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001842 token=0x6001842 RVA=0xF21D40");
    }

    [Token(Token = "0x6001843")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "62")]
    protected override AICoreActionEnd EndFriendlyTilt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001843 token=0x6001843 RVA=0xF21D40");
    }

    [Token(Token = "0x6001844")]
    [Address(RVA = "0xF22230", Offset = "0xF20C30", VA = "0x180F22230", Slot = "61")]
    protected override AICoreActionEnd EndDeadBody()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001844 token=0x6001844 RVA=0xF22230");
    }

    [Token(Token = "0x6001845")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "60")]
    protected override AICoreActionEnd EndLeaveMap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001845 token=0x6001845 RVA=0xF21D40");
    }

    [Token(Token = "0x6001846")]
    [Address(RVA = "0xF22280", Offset = "0xF20C80", VA = "0x180F22280", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001846 token=0x6001846 RVA=0xF22280");
    }

    [Token(Token = "0x6001847")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "57")]
    protected override AICoreActionEnd EndGrenadeSuicide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001847 token=0x6001847 RVA=0xF21D40");
    }

    [Token(Token = "0x6001848")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "53")]
    protected override AICoreActionEnd EndAxeTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001848 token=0x6001848 RVA=0xF21D40");
    }

    [Token(Token = "0x6001849")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "52")]
    protected override AICoreActionEnd EndHealAnotherTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001849 token=0x6001849 RVA=0xF21D40");
    }

    [Token(Token = "0x600184A")]
    [Address(RVA = "0xF225D0", Offset = "0xF20FD0", VA = "0x180F225D0", Slot = "54")]
    protected override AICoreActionEnd EndStimulators()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600184A token=0x600184A RVA=0xF225D0");
    }

    [Token(Token = "0x600184B")]
    [Address(RVA = "0xF226C0", Offset = "0xF210C0", VA = "0x180F226C0", Slot = "56")]
    protected override AICoreActionEnd EndSuppressStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600184B token=0x600184B RVA=0xF226C0");
    }

    [Token(Token = "0x600184C")]
    [Address(RVA = "0xF22980", Offset = "0xF21380", VA = "0x180F22980", Slot = "26")]
    protected override AICoreActionEnd EndRunToStationary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600184C token=0x600184C RVA=0xF22980");
    }

    [Token(Token = "0x600184D")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "27")]
    protected override AICoreActionEnd EndPanicSitting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600184D token=0x600184D RVA=0xF21D40");
    }

    [Token(Token = "0x600184E")]
    [Address(RVA = "0xF22B60", Offset = "0xF21560", VA = "0x180F22B60", Slot = "28")]
    protected override AICoreActionEnd EndRunToEnemyZigZag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600184E token=0x600184E RVA=0xF22B60");
    }

    [Token(Token = "0x600184F")]
    [Address(RVA = "0xF22B90", Offset = "0xF21590", VA = "0x180F22B90", Slot = "51")]
    protected override AICoreActionEnd EndOneMeleeAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600184F token=0x600184F RVA=0xF22B90");
    }

    [Token(Token = "0x6001850")]
    [Address(RVA = "0xF22E10", Offset = "0xF21810", VA = "0x180F22E10", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001850 token=0x6001850 RVA=0xF22E10");
    }

    [Token(Token = "0x6001851")]
    [Address(RVA = "0xF22F30", Offset = "0xF21930", VA = "0x180F22F30", Slot = "30")]
    protected override AICoreActionEnd EndSuppressFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001851 token=0x6001851 RVA=0xF22F30");
    }

    [Token(Token = "0x6001852")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "18")]
    protected override AICoreActionEnd EndStandBy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001852 token=0x6001852 RVA=0xF21D40");
    }

    [Token(Token = "0x6001853")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "24")]
    protected override AICoreActionEnd EndTurnAway()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001853 token=0x6001853 RVA=0xF21D40");
    }

    [Token(Token = "0x6001854")]
    [Address(RVA = "0xF23070", Offset = "0xF21A70", VA = "0x180F23070", Slot = "25")]
    protected override AICoreActionEnd EndDogFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001854 token=0x6001854 RVA=0xF23070");
    }

    [Token(Token = "0x6001855")]
    [Address(RVA = "0xF23210", Offset = "0xF21C10", VA = "0x180F23210", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001855 token=0x6001855 RVA=0xF23210");
    }

    [Token(Token = "0x6001856")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "41")]
    protected override AICoreActionEnd EndSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001856 token=0x6001856 RVA=0xF21D40");
    }

    [Token(Token = "0x6001857")]
    [Address(RVA = "0xF232C0", Offset = "0xF21CC0", VA = "0x180F232C0", Slot = "48")]
    protected override AICoreActionEnd EndSuppressGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001857 token=0x6001857 RVA=0xF232C0");
    }

    [Token(Token = "0x6001858")]
    [Address(RVA = "0xF233B0", Offset = "0xF21DB0", VA = "0x180F233B0", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001858 token=0x6001858 RVA=0xF233B0");
    }

    [Token(Token = "0x6001859")]
    [Address(RVA = "0xF23530", Offset = "0xF21F30", VA = "0x180F23530", Slot = "116")]
    protected virtual bool CanSearchEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001859 token=0x6001859 RVA=0xF23530");
    }

    [Token(Token = "0x600185A")]
    [Address(RVA = "0xF236D0", Offset = "0xF220D0", VA = "0x180F236D0")]
    protected bool IsHit(float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600185A token=0x600185A RVA=0xF236D0");
    }

    [Token(Token = "0x600185B")]
    [Address(RVA = "0xF23750", Offset = "0xF22150", VA = "0x180F23750", Slot = "43")]
    protected override AICoreActionEnd EndHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600185B token=0x600185B RVA=0xF23750");
    }

    [Token(Token = "0x600185C")]
    [Address(RVA = "0xF23830", Offset = "0xF22230", VA = "0x180F23830", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600185C token=0x600185C RVA=0xF23830");
    }

    [Token(Token = "0x600185D")]
    [Address(RVA = "0xF23970", Offset = "0xF22370", VA = "0x180F23970", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600185D token=0x600185D RVA=0xF23970");
    }

    [Token(Token = "0x600185E")]
    [Address(RVA = "0xF23B70", Offset = "0xF22570", VA = "0x180F23B70", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600185E token=0x600185E RVA=0xF23B70");
    }

    [Token(Token = "0x600185F")]
    [Address(RVA = "0xF23EB0", Offset = "0xF228B0", VA = "0x180F23EB0", Slot = "65")]
    protected override AICoreActionEnd EndRunToCoverZigZag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600185F token=0x600185F RVA=0xF23EB0");
    }

    [Token(Token = "0x6001860")]
    [Address(RVA = "0xF23EE0", Offset = "0xF228E0", VA = "0x180F23EE0", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001860 token=0x6001860 RVA=0xF23EE0");
    }
}

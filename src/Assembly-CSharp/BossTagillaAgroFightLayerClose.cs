// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x200045E")]
public class BossTagillaAgroFightLayerClose : BossTagillaAbstractLayer
{
    [Token(Token = "0x4001710")]
    private const int DANGER_ENEMIES_AMOUNT = 2;

    [Token(Token = "0x4001711")]
    private const float ENEMY_PURSUIT_TIME = 20f;

    [Token(Token = "0x4001712")]
    private const float SUPPRESSED_STATE_DURATION = 7f;

    [Token(Token = "0x4001713")]
    [FieldOffset(Offset = "0xB0")]
    private CustomNavigationPoint _coverInMiddle;

    [Token(Token = "0x4001714")]
    [FieldOffset(Offset = "0xB8")]
    private new readonly List<EnemyInfo> _curentInfos;

    [Token(Token = "0x4001715")]
    [FieldOffset(Offset = "0xC0")]
    private bool _nextFindAnyway;

    [Token(Token = "0x4001716")]
    [FieldOffset(Offset = "0xC8")]
    private readonly BotsConnections _connections;

    [Token(Token = "0x4001717")]
    [FieldOffset(Offset = "0xD0")]
    private float _lastSuppressFireTime;

    [Token(Token = "0x4001718")]
    [FieldOffset(Offset = "0xD4")]
    private float MELEE_ATTACK_DIST;

    [Token(Token = "0x4001719")]
    [FieldOffset(Offset = "0xD8")]
    private float CLOSE_ATTACK_DIST;

    [Token(Token = "0x400171A")]
    [FieldOffset(Offset = "0xDC")]
    private float PERIOD_HELPER_SEEN_TO_MELEE;

    [Token(Token = "0x400171B")]
    [FieldOffset(Offset = "0xE0")]
    private float _nextCheckCoverInMiddle;

    [Token(Token = "0x400171C")]
    [FieldOffset(Offset = "0xE4")]
    private float _nextPossibleHeal;

    [Token(Token = "0x1700057D")]
    private BotGlobalsBossSettings BossSettings
    {
        [Token(Token = "0x6002082")]
        [Address(RVA = "0x18961E0", Offset = "0x1894BE0", VA = "0x1818961E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002082 token=0x6002082 RVA=0x18961E0"); }
    }

    [Token(Token = "0x6002083")]
    [Address(RVA = "0x18A0790", Offset = "0x189F190", VA = "0x1818A0790")]
    public BossTagillaAgroFightLayerClose(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002083 token=0x6002083 RVA=0x18A0790");
    }

    [Token(Token = "0x6002084")]
    [Address(RVA = "0x18A08A0", Offset = "0x189F2A0", VA = "0x1818A08A0", Slot = "43")]
    protected override AICoreActionEnd EndHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002084 token=0x6002084 RVA=0x18A08A0");
    }

    [Token(Token = "0x6002085")]
    [Address(RVA = "0xF23EB0", Offset = "0xF228B0", VA = "0x180F23EB0", Slot = "65")]
    protected override AICoreActionEnd EndRunToCoverZigZag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002085 token=0x6002085 RVA=0xF23EB0");
    }

    [Token(Token = "0x6002086")]
    [Address(RVA = "0xF29F60", Offset = "0xF28960", VA = "0x180F29F60", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002086 token=0x6002086 RVA=0xF29F60");
    }

    [Token(Token = "0x6002087")]
    [Address(RVA = "0x18A0950", Offset = "0x189F350", VA = "0x1818A0950", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002087 token=0x6002087 RVA=0x18A0950");
    }

    [Token(Token = "0x6002088")]
    [Address(RVA = "0x18A0990", Offset = "0x189F390", VA = "0x1818A0990", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002088 token=0x6002088 RVA=0x18A0990");
    }

    [Token(Token = "0x6002089")]
    [Address(RVA = "0x18A15A0", Offset = "0x189FFA0", VA = "0x1818A15A0")]
    private bool IsCoverReliable(CustomNavigationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002089 token=0x6002089 RVA=0x18A15A0");
    }

    [Token(Token = "0x600208A")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
    private bool IsMeleeBcloked()
    {
        // Reimplemented token=0x0600208A nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x600208B")]
    [Address(RVA = "0x18A1650", Offset = "0x18A0050", VA = "0x1818A1650")]
    protected CoverSearchData ShootData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600208B token=0x600208B RVA=0x18A1650");
    }

    [Token(Token = "0x600208C")]
    [Address(RVA = "0x18A1950", Offset = "0x18A0350", VA = "0x1818A1950")]
    protected void RecheckCoverAtMiddle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600208C token=0x600208C RVA=0x18A1950");
    }

    [Token(Token = "0x600208D")]
    [Address(RVA = "0x18A1AD0", Offset = "0x18A04D0", VA = "0x1818A1AD0", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600208D token=0x600208D RVA=0x18A1AD0");
    }

    [Token(Token = "0x600208E")]
    [Address(RVA = "0x18A1E90", Offset = "0x18A0890", VA = "0x1818A1E90", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600208E token=0x600208E RVA=0x18A1E90");
    }

    [Token(Token = "0x600208F")]
    [Address(RVA = "0x18A2070", Offset = "0x18A0A70", VA = "0x1818A2070", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600208F token=0x600208F RVA=0x18A2070");
    }

    [Token(Token = "0x6002090")]
    [Address(RVA = "0x18A2280", Offset = "0x18A0C80", VA = "0x1818A2280", Slot = "25")]
    protected override AICoreActionEnd EndDogFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002090 token=0x6002090 RVA=0x18A2280");
    }

    [Token(Token = "0x6002091")]
    [Address(RVA = "0x18A2510", Offset = "0x18A0F10", VA = "0x1818A2510")]
    private bool WantMeleeAssault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002091 token=0x6002091 RVA=0x18A2510");
    }

    [Token(Token = "0x6002092")]
    [Address(RVA = "0x18A26C0", Offset = "0x18A10C0", VA = "0x1818A26C0", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002092 token=0x6002092 RVA=0x18A26C0");
    }

    [Token(Token = "0x6002093")]
    [Address(RVA = "0x18A27C0", Offset = "0x18A11C0", VA = "0x1818A27C0", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002093 token=0x6002093 RVA=0x18A27C0");
    }

    [Token(Token = "0x6002094")]
    [Address(RVA = "0x18A2890", Offset = "0x18A1290", VA = "0x1818A2890", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002094 token=0x6002094 RVA=0x18A2890");
    }

    [Token(Token = "0x6002095")]
    [Address(RVA = "0x18A2B50", Offset = "0x18A1550", VA = "0x1818A2B50", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002095 token=0x6002095 RVA=0x18A2B50");
    }

    [Token(Token = "0x6002096")]
    [Address(RVA = "0x18984F0", Offset = "0x1896EF0", VA = "0x1818984F0", Slot = "48")]
    protected override AICoreActionEnd EndSuppressGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002096 token=0x6002096 RVA=0x18984F0");
    }

    [Token(Token = "0x6002097")]
    [Address(RVA = "0x18A2DB0", Offset = "0x18A17B0", VA = "0x1818A2DB0", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002097 token=0x6002097 RVA=0x18A2DB0");
    }

    [Token(Token = "0x6002098")]
    [Address(RVA = "0x18A2E80", Offset = "0x18A1880", VA = "0x1818A2E80", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002098 token=0x6002098 RVA=0x18A2E80");
    }

    [Token(Token = "0x6002099")]
    [Address(RVA = "0x18A2F50", Offset = "0x18A1950", VA = "0x1818A2F50", Slot = "51")]
    protected override AICoreActionEnd EndOneMeleeAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002099 token=0x6002099 RVA=0x18A2F50");
    }

    [Token(Token = "0x600209A")]
    [Address(RVA = "0x18A3050", Offset = "0x18A1A50", VA = "0x1818A3050")]
    private bool IsEnemiesSuppressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600209A token=0x600209A RVA=0x18A3050");
    }

    [Token(Token = "0x600209B")]
    [Address(RVA = "0x18A3210", Offset = "0x18A1C10", VA = "0x1818A3210")]
    private bool WantSprintToNextCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600209B token=0x600209B RVA=0x18A3210");
    }

    [Token(Token = "0x600209C")]
    [Address(RVA = "0x18A3490", Offset = "0x18A1E90", VA = "0x1818A3490")]
    private bool IsSuppressed(EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600209C token=0x600209C RVA=0x18A3490");
    }

    [Token(Token = "0x600209D")]
    [Address(RVA = "0x18A3520", Offset = "0x18A1F20", VA = "0x1818A3520")]
    private bool IsBadCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600209D token=0x600209D RVA=0x18A3520");
    }

    [Token(Token = "0x600209E")]
    [Address(RVA = "0x18A37D0", Offset = "0x18A21D0", VA = "0x1818A37D0", Slot = "41")]
    protected override AICoreActionEnd EndSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600209E token=0x600209E RVA=0x18A37D0");
    }

    [Token(Token = "0x600209F")]
    [Address(RVA = "0x18A3900", Offset = "0x18A2300", VA = "0x1818A3900")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> ShootFromPlaceOrGo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600209F token=0x600209F RVA=0x18A3900");
    }

    [Token(Token = "0x60020A0")]
    [Address(RVA = "0x1898DF0", Offset = "0x18977F0", VA = "0x181898DF0")]
    private bool WantFinishPursuit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020A0 token=0x60020A0 RVA=0x1898DF0");
    }

    [Token(Token = "0x60020A1")]
    [Address(RVA = "0x18A3DA0", Offset = "0x18A27A0", VA = "0x1818A3DA0")]
    private bool WantSuppressEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020A1 token=0x60020A1 RVA=0x18A3DA0");
    }
}

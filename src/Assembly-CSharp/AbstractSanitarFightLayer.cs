// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200044D")]
public abstract class AbstractSanitarFightLayer : BaseLogicLayer
{
    [Token(Token = "0x400163B")]
    protected const float CORIDOR_NO_ENEMY = 8f;

    [Token(Token = "0x400163C")]
    protected const int MAX_ITERATIONS_FIGHT_BIG = 14;

    [Token(Token = "0x400163D")]
    protected const int MAX_ITERATIONS_FIGHT_SMALL = 6;

    [Token(Token = "0x400163E")]
    protected const int MAX_ITERATIONS_HEAL_BIG = 15;

    [Token(Token = "0x400163F")]
    protected const int MAX_ITERATIONS_HEAL_SMALL = 8;

    [Token(Token = "0x4001640")]
    protected const float SDIST_COVER_FIGHT_BIG = 900f;

    [Token(Token = "0x4001641")]
    protected const float SDIST_COVER_FIGHT_SMALL = 256f;

    [Token(Token = "0x4001642")]
    protected const float SDIST_COVER_HEAL__START_BIG = 1600f;

    [Token(Token = "0x4001643")]
    protected const float SDIST_COVER_HEAL_BIG = 144f;

    [Token(Token = "0x4001644")]
    protected const float SDIST_COVER_HEAL_SMALL = 100f;

    [Token(Token = "0x4001645")]
    protected const float SHOOT_FROM_COVER_END_PERIOD_BIG = 8f;

    [Token(Token = "0x4001646")]
    protected const float SHOOT_FROM_COVER_END_PERIOD_SMALL = 3f;

    [Token(Token = "0x4001647")]
    protected const int SHOOT_FROM_PLACE_BIG = 8;

    [Token(Token = "0x4001648")]
    protected const int SHOOT_FROM_PLACE_PERIOD = 3;

    [Token(Token = "0x4001649")]
    private const int CAN_SHOOT_PERIOD_MAX_BIG = 30;

    [Token(Token = "0x400164A")]
    private const int CAN_SHOOT_PERIOD_MAX_SMALL = 7;

    [Token(Token = "0x400164B")]
    private const int CAN_SHOOT_PERIOD_MIN_BIG = 8;

    [Token(Token = "0x400164C")]
    private const int CAN_SHOOT_PERIOD_MIN_SMALL = 4;

    [Token(Token = "0x400164D")]
    private const float CHEST_RERCENT_HEALTH = 0.52f;

    [Token(Token = "0x400164E")]
    private const float DIST_TO_ATTACK_IF_NO_COVERS = 15f;

    [Token(Token = "0x400164F")]
    private const float FIRST_TIME_SHOOT_SEC = 2f;

    [Token(Token = "0x4001650")]
    private const float HEAL_PERIODS = 3f;

    [Token(Token = "0x4001651")]
    private const float HIT_UNDER_HEAL_SHOOT_FROM_PLACE = 5f;

    [Token(Token = "0x4001652")]
    private const float HOLD_BEFORE_ATTACK_PERIOD = 2f;

    [Token(Token = "0x4001653")]
    private const int ONE_BOSS_CAN_SHOOT_FROM_PLACE = 20;

    [Token(Token = "0x4001654")]
    private const float PERIOD_CHECK_GOOD_POS_SEC = 0.5f;

    [Token(Token = "0x4001655")]
    private const float PERIOD_SHOOT_FROM_PLACE_LAST_HEAL = 5f;

    [Token(Token = "0x4001656")]
    private const float PERIOD_SHOOT_FROM_PLACE_LEAVE_COVER = 3f;

    [Token(Token = "0x4001657")]
    private const float SEC_PERIOD_TO_HEAL_NEAR_BOSS = 22f;

    [Token(Token = "0x4001658")]
    private const float SHEARCH_COVER_NEAR_PERIOD = 3f;

    [Token(Token = "0x4001659")]
    private const float STAY_IN_COVER_TO_USE_STIMULATORS = 10f;

    [Token(Token = "0x400165A")]
    private const float STAY_POINT_MAX_SDIST = 4f;

    [Token(Token = "0x400165B")]
    private const int TOO_MANY_CLOSE_TIMES = 2;

    [Token(Token = "0x400165C")]
    [FieldOffset(Offset = "0x90")]
    public bool DEBUG_ALWAYS_BAD_HEALTH;

    [Token(Token = "0x400165D")]
    [FieldOffset(Offset = "0x91")]
    public bool DEBUG_ALWAYS_NOASK_HEAL;

    [Token(Token = "0x400165E")]
    [FieldOffset(Offset = "0x94")]
    protected float sDistToCloseToBoss;

    [Token(Token = "0x400165F")]
    [FieldOffset(Offset = "0x98")]
    protected CustomNavigationPoint _pointOfSearch;

    [Token(Token = "0x4001660")]
    [FieldOffset(Offset = "0xA0")]
    protected IBossSanitar _sanitarBoss;

    [Token(Token = "0x4001661")]
    [FieldOffset(Offset = "0xA8")]
    protected bool _lastPointFight;

    [Token(Token = "0x4001662")]
    [FieldOffset(Offset = "0xA9")]
    protected bool _isCoridorZone;

    [Token(Token = "0x4001663")]
    [FieldOffset(Offset = "0xAC")]
    protected float _nextPosibleSearchCloseBossPoint;

    [Token(Token = "0x4001664")]
    [FieldOffset(Offset = "0xB0")]
    private float _shootFromPlacePeriod;

    [Token(Token = "0x4001665")]
    [FieldOffset(Offset = "0xB4")]
    private int _nextPeriodCheckGood;

    [Token(Token = "0x4001666")]
    [FieldOffset(Offset = "0xB8")]
    private readonly float _lastHealUse;

    [Token(Token = "0x4001667")]
    [FieldOffset(Offset = "0xBC")]
    private float _nextCheckParts;

    [Token(Token = "0x4001668")]
    [FieldOffset(Offset = "0xC0")]
    private float _lastEndRunToCover;

    [Token(Token = "0x4001669")]
    [FieldOffset(Offset = "0xC4")]
    private bool _shallUseStimulators;

    [Token(Token = "0x400166A")]
    [FieldOffset(Offset = "0xC5")]
    private bool _shallUseFirstAid;

    [Token(Token = "0x400166B")]
    [FieldOffset(Offset = "0xC6")]
    private bool _shallGoToHeal;

    [Token(Token = "0x400166C")]
    [FieldOffset(Offset = "0xC7")]
    private bool _lastCheckCanShootFromCover;

    [Token(Token = "0x400166D")]
    [FieldOffset(Offset = "0xC8")]
    private float _startShootFromPlace;

    [Token(Token = "0x400166E")]
    [FieldOffset(Offset = "0xCC")]
    private float _nextCheckPointTime;

    [Token(Token = "0x400166F")]
    [FieldOffset(Offset = "0xD0")]
    private readonly float _deltaWannaKill;

    [Token(Token = "0x4001670")]
    [FieldOffset(Offset = "0xD4")]
    private float _nextRefresh;

    [Token(Token = "0x4001671")]
    [FieldOffset(Offset = "0xD8")]
    private float _lastDesicionTime;

    [Token(Token = "0x4001672")]
    [FieldOffset(Offset = "0xDC")]
    private float _lastGoToAskBossHeal;

    [Token(Token = "0x4001673")]
    [FieldOffset(Offset = "0xE0")]
    private float _cantShootStart;

    [Token(Token = "0x4001674")]
    [FieldOffset(Offset = "0xE4")]
    private float _period;

    [Token(Token = "0x4001675")]
    [FieldOffset(Offset = "0xE8")]
    private bool _lastIsGoodForFightPeriod;

    [Token(Token = "0x4001676")]
    [FieldOffset(Offset = "0xEC")]
    private float _periodCheckGoodFight;

    [Token(Token = "0x4001677")]
    [FieldOffset(Offset = "0xF0")]
    private int _timesNotGood;

    [Token(Token = "0x4001678")]
    [FieldOffset(Offset = "0xF4")]
    private float _nextPosibleRunToEnemyRecalc;

    [Token(Token = "0x4001679")]
    [FieldOffset(Offset = "0xF8")]
    private int _findClosePointsTimes;

    [Token(Token = "0x400167A")]
    [FieldOffset(Offset = "0x100")]
    private readonly HashSet<string> _coridorZones;

    [Token(Token = "0x400167B")]
    [FieldOffset(Offset = "0x108")]
    private bool _underHeal;

    [Token(Token = "0x400167C")]
    [FieldOffset(Offset = "0x10C")]
    private float _hitUnderHeal;

    [Token(Token = "0x17000572")]
    protected bool _use2covers
    {
        [Token(Token = "0x6001F94")]
        [Address(RVA = "0x1248810", Offset = "0x1247210", VA = "0x181248810")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F94 token=0x6001F94 RVA=0x1248810"); }
    }

    [Token(Token = "0x6001F95")]
    [Address(RVA = "0x172B810", Offset = "0x172A210", VA = "0x18172B810")]
    protected AbstractSanitarFightLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F95 token=0x6001F95 RVA=0x172B810");
    }

    [Token(Token = "0x6001F96")]
    [Address(RVA = "0xD3EDB0", Offset = "0xD3D7B0", VA = "0x180D3EDB0")]
    private void OnStartApplyFirtsAid(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F96 token=0x6001F96 RVA=0xD3EDB0");
    }

    [Token(Token = "0x6001F97")]
    [Address(RVA = "0x172B9B0", Offset = "0x172A3B0", VA = "0x18172B9B0", Slot = "10")]
    protected override void OnActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F97 token=0x6001F97 RVA=0x172B9B0");
    }

    [Token(Token = "0x6001F98")]
    [Address(RVA = "0x722B00", Offset = "0x721500", VA = "0x180722B00")]
    public void SetBossData(IBossSanitar bossData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F98 token=0x6001F98 RVA=0x722B00");
    }

    [Token(Token = "0x6001F99")]
    [Address(RVA = "0x172BD40", Offset = "0x172A740", VA = "0x18172BD40", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F99 token=0x6001F99 RVA=0x172BD40");
    }

    [Token(Token = "0x6001F9A")]
    [Address(RVA = "0x172CE80", Offset = "0x172B880", VA = "0x18172CE80")]
    public void ForceRecalcShootPos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F9A token=0x6001F9A RVA=0x172CE80");
    }

    [Token(Token = "0x6001F9B")]
    [Address(RVA = "0x172CF70", Offset = "0x172B970", VA = "0x18172CF70")]
    public CustomNavigationPoint FindPointForStay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F9B token=0x6001F9B RVA=0x172CF70");
    }

    [Token(Token = "0x6001F9C")]
    [Address(RVA = "0x172D4A0", Offset = "0x172BEA0", VA = "0x18172D4A0")]
    public CustomNavigationPoint FindPointForHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F9C token=0x6001F9C RVA=0x172D4A0");
    }

    [Token(Token = "0x6001F9D")]
    [Address(RVA = "0x172DA60", Offset = "0x172C460", VA = "0x18172DA60")]
    public CustomNavigationPoint FindPointNearBoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F9D token=0x6001F9D RVA=0x172DA60");
    }

    [Token(Token = "0x6001F9E")]
    public abstract CustomNavigationPoint FindPointForFight(bool checkCurrent);

    [Token(Token = "0x6001F9F")]
    [Address(RVA = "0x172E0C0", Offset = "0x172CAC0", VA = "0x18172E0C0", Slot = "118")]
    public virtual HashSet<Vector3> CarePositions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001F9F token=0x6001F9F RVA=0x172E0C0");
    }

    [Token(Token = "0x6001FA0")]
    [Address(RVA = "0x124DCA0", Offset = "0x124C6A0", VA = "0x18124DCA0")]
    protected bool IsOnlyFightCovers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FA0 token=0x6001FA0 RVA=0x124DCA0");
    }

    [Token(Token = "0x6001FA1")]
    [Address(RVA = "0x172E930", Offset = "0x172D330", VA = "0x18172E930")]
    protected bool CanSearchNextNearBoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FA1 token=0x6001FA1 RVA=0x172E930");
    }

    [Token(Token = "0x6001FA2")]
    [Address(RVA = "0x172E990", Offset = "0x172D390", VA = "0x18172E990")]
    protected Vector3 GetBossPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FA2 token=0x6001FA2 RVA=0x172E990");
    }

    [Token(Token = "0x6001FA3")]
    [Address(RVA = "0x172EA60", Offset = "0x172D460", VA = "0x18172EA60", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FA3 token=0x6001FA3 RVA=0x172EA60");
    }

    [Token(Token = "0x6001FA4")]
    [Address(RVA = "0x172ECD0", Offset = "0x172D6D0", VA = "0x18172ECD0", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FA4 token=0x6001FA4 RVA=0x172ECD0");
    }

    [Token(Token = "0x6001FA5")]
    [Address(RVA = "0x172EF40", Offset = "0x172D940", VA = "0x18172EF40", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FA5 token=0x6001FA5 RVA=0x172EF40");
    }

    [Token(Token = "0x6001FA6")]
    [Address(RVA = "0x172F030", Offset = "0x172DA30", VA = "0x18172F030", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FA6 token=0x6001FA6 RVA=0x172F030");
    }

    [Token(Token = "0x6001FA7")]
    [Address(RVA = "0x172F3E0", Offset = "0x172DDE0", VA = "0x18172F3E0", Slot = "17")]
    protected override AICoreActionEnd EndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FA7 token=0x6001FA7 RVA=0x172F3E0");
    }

    [Token(Token = "0x6001FA8")]
    [Address(RVA = "0x172F4D0", Offset = "0x172DED0", VA = "0x18172F4D0", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FA8 token=0x6001FA8 RVA=0x172F4D0");
    }

    [Token(Token = "0x6001FA9")]
    [Address(RVA = "0x1250480", Offset = "0x124EE80", VA = "0x181250480")]
    protected bool IsEnemyIsFarForCoridors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FA9 token=0x6001FA9 RVA=0x1250480");
    }

    [Token(Token = "0x6001FAA")]
    [Address(RVA = "0x172F840", Offset = "0x172E240", VA = "0x18172F840")]
    private void OnGetHit(DamageInfo arg1, EBodyPart arg2, float arg3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FAA token=0x6001FAA RVA=0x172F840");
    }

    [Token(Token = "0x6001FAB")]
    [Address(RVA = "0x172F8A0", Offset = "0x172E2A0", VA = "0x18172F8A0")]
    private void OnEndApplyFirtsAid(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FAB token=0x6001FAB RVA=0x172F8A0");
    }

    [Token(Token = "0x6001FAC")]
    [Address(RVA = "0x172F8B0", Offset = "0x172E2B0", VA = "0x18172F8B0")]
    private bool HaveCoveToHide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FAC token=0x6001FAC RVA=0x172F8B0");
    }

    [Token(Token = "0x6001FAD")]
    [Address(RVA = "0x1250610", Offset = "0x124F010", VA = "0x181250610")]
    private bool WannaKill(float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FAD token=0x6001FAD RVA=0x1250610");
    }

    [Token(Token = "0x6001FAE")]
    [Address(RVA = "0x172F940", Offset = "0x172E340", VA = "0x18172F940")]
    private bool CanShootToTargetPeriod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FAE token=0x6001FAE RVA=0x172F940");
    }

    [Token(Token = "0x6001FAF")]
    [Address(RVA = "0x172FB30", Offset = "0x172E530", VA = "0x18172FB30")]
    private void DropTimes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FAF token=0x6001FAF RVA=0x172FB30");
    }

    [Token(Token = "0x6001FB0")]
    [Address(RVA = "0x172FBC0", Offset = "0x172E5C0", VA = "0x18172FBC0")]
    private bool WantUseStimulatros()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FB0 token=0x6001FB0 RVA=0x172FBC0");
    }

    [Token(Token = "0x6001FB1")]
    [Address(RVA = "0x172FD40", Offset = "0x172E740", VA = "0x18172FD40")]
    private bool TryGoToBoss(out Vector3 posToGo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FB1 token=0x6001FB1 RVA=0x172FD40");
    }

    [Token(Token = "0x6001FB2")]
    [Address(RVA = "0x1730300", Offset = "0x172ED00", VA = "0x181730300")]
    private bool IsAmNearBoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FB2 token=0x6001FB2 RVA=0x1730300");
    }

    [Token(Token = "0x6001FB3")]
    [Address(RVA = "0x1730440", Offset = "0x172EE40", VA = "0x181730440")]
    private bool IsDamaged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FB3 token=0x6001FB3 RVA=0x1730440");
    }

    [Token(Token = "0x6001FB4")]
    [Address(RVA = "0x1730490", Offset = "0x172EE90", VA = "0x181730490")]
    private bool WannaHeal(out bool healByAnother, out bool isAmNearBoss)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FB4 token=0x6001FB4 RVA=0x1730490");
    }

    [Token(Token = "0x6001FB5")]
    [Address(RVA = "0x1730860", Offset = "0x172F260", VA = "0x181730860")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> GoToPlaceForShoot(bool wannaKill)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FB5 token=0x6001FB5 RVA=0x1730860");
    }

    [Token(Token = "0x6001FB6")]
    [Address(RVA = "0x1730D10", Offset = "0x172F710", VA = "0x181730D10")]
    private void FindCloseToEnemyPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FB6 token=0x6001FB6 RVA=0x1730D10");
    }

    [Token(Token = "0x6001FB7")]
    [Address(RVA = "0x1730D80", Offset = "0x172F780", VA = "0x181730D80")]
    private void ExtraRunToEnemyFindCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FB7 token=0x6001FB7 RVA=0x1730D80");
    }

    [Token(Token = "0x6001FB8")]
    [Address(RVA = "0x1730E40", Offset = "0x172F840", VA = "0x181730E40")]
    private void CheckCurPoint(bool anyway = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FB8 token=0x6001FB8 RVA=0x1730E40");
    }

    [Token(Token = "0x6001FB9")]
    [Address(RVA = "0x1731170", Offset = "0x172FB70", VA = "0x181731170")]
    private bool IsCoridorPointBad()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FB9 token=0x6001FB9 RVA=0x1731170");
    }

    [Token(Token = "0x6001FBA")]
    [Address(RVA = "0x17312D0", Offset = "0x172FCD0", VA = "0x1817312D0")]
    private bool CheckIsGoodForFight(CustomNavigationPoint checkPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FBA token=0x6001FBA RVA=0x17312D0");
    }

    [Token(Token = "0x6001FBB")]
    [Address(RVA = "0x1731510", Offset = "0x172FF10", VA = "0x181731510")]
    private bool CheckIsGoodForHeal(CustomNavigationPoint pointOfSearch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FBB token=0x6001FBB RVA=0x1731510");
    }

    [Token(Token = "0x6001FBC")]
    [Address(RVA = "0x17315A0", Offset = "0x172FFA0", VA = "0x1817315A0")]
    private void FindNewPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FBC token=0x6001FBC RVA=0x17315A0");
    }

    [Token(Token = "0x6001FBD")]
    [Address(RVA = "0x17316D0", Offset = "0x17300D0", VA = "0x1817316D0")]
    private CustomNavigationPoint FightPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FBD token=0x6001FBD RVA=0x17316D0");
    }

    [Token(Token = "0x6001FBE")]
    [Address(RVA = "0x17317E0", Offset = "0x17301E0", VA = "0x1817317E0", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001FBE token=0x6001FBE RVA=0x17317E0");
    }
}

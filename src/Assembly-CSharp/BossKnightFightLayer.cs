// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20003F1")]
public class BossKnightFightLayer : BaseLogicLayer
{
    [Token(Token = "0x4001462")]
    [FieldOffset(Offset = "0x90")]
    private bool _healAsked;

    [Token(Token = "0x4001463")]
    private const float NEVER_SEEN = -1000f;

    [Token(Token = "0x4001464")]
    private const float NOT_IN_FIGHT_LAYER = -1000f;

    [Token(Token = "0x4001465")]
    private const float SPOT_COVER_TIME = 32f;

    [Token(Token = "0x4001466")]
    private const float RUN_TO_GO_DIST = 10f;

    [Token(Token = "0x4001467")]
    private const float SQR_COVER_SAFE_DISTANCE = 2500f;

    [Token(Token = "0x4001468")]
    [FieldOffset(Offset = "0x94")]
    private float _beginRunToCoverTime;

    [Token(Token = "0x4001469")]
    protected const float CORIDOR_NO_ENEMY = 8f;

    [Token(Token = "0x400146A")]
    protected const int MAX_ITERATIONS_FIGHT_BIG = 20;

    [Token(Token = "0x400146B")]
    protected const int MAX_ITERATIONS_FIGHT_SMALL = 6;

    [Token(Token = "0x400146C")]
    protected const int MAX_ITERATIONS_HEAL_BIG = 15;

    [Token(Token = "0x400146D")]
    protected const int MAX_ITERATIONS_HEAL_SMALL = 8;

    [Token(Token = "0x400146E")]
    protected const float SDIST_COVER_FIGHT_BIG = 1600f;

    [Token(Token = "0x400146F")]
    protected const float SDIST_COVER_FIGHT_SMALL = 256f;

    [Token(Token = "0x4001470")]
    protected const float SDIST_COVER_HEAL__START_BIG = 1600f;

    [Token(Token = "0x4001471")]
    protected const float SDIST_COVER_HEAL_BIG = 144f;

    [Token(Token = "0x4001472")]
    protected const float SDIST_COVER_HEAL_SMALL = 100f;

    [Token(Token = "0x4001473")]
    protected const float SHOOT_FROM_COVER_END_PERIOD_BIG = 8f;

    [Token(Token = "0x4001474")]
    protected const float SHOOT_FROM_COVER_END_PERIOD_SMALL = 3f;

    [Token(Token = "0x4001475")]
    protected const int SHOOT_FROM_PLACE_BIG = 8;

    [Token(Token = "0x4001476")]
    protected const int SHOOT_FROM_PLACE_PERIOD = 3;

    [Token(Token = "0x4001477")]
    private const int CAN_SHOOT_PERIOD_MAX_BIG = 30;

    [Token(Token = "0x4001478")]
    private const int CAN_SHOOT_PERIOD_MAX_SMALL = 7;

    [Token(Token = "0x4001479")]
    private const int CAN_SHOOT_PERIOD_MIN_BIG = 8;

    [Token(Token = "0x400147A")]
    private const int CAN_SHOOT_PERIOD_MIN_SMALL = 4;

    [Token(Token = "0x400147B")]
    private const float CHEST_RERCENT_HEALTH = 0.52f;

    [Token(Token = "0x400147C")]
    private const float DIST_TO_ATTACK_IF_NO_COVERS = 15f;

    [Token(Token = "0x400147D")]
    private const float FIRST_TIME_SHOOT_SEC = 2f;

    [Token(Token = "0x400147E")]
    private const float HEAL_PERIODS = 3f;

    [Token(Token = "0x400147F")]
    private const float HIT_UNDER_HEAL_SHOOT_FROM_PLACE = 5f;

    [Token(Token = "0x4001480")]
    private const float HOLD_BEFORE_ATTACK_PERIOD = 2f;

    [Token(Token = "0x4001481")]
    private const int ONE_BOSS_CAN_SHOOT_FROM_PLACE = 20;

    [Token(Token = "0x4001482")]
    private const float PERIOD_CHECK_GOOD_POS_SEC = 0.5f;

    [Token(Token = "0x4001483")]
    private const float PERIOD_SHOOT_FROM_PLACE_LAST_HEAL = 5f;

    [Token(Token = "0x4001484")]
    private const float PERIOD_SHOOT_FROM_PLACE_LEAVE_COVER = 3f;

    [Token(Token = "0x4001485")]
    private const float SEC_PERIOD_TO_HEAL_NEAR_BOSS = 22f;

    [Token(Token = "0x4001486")]
    private const float SHEARCH_COVER_NEAR_PERIOD = 3f;

    [Token(Token = "0x4001487")]
    private const float STAY_IN_COVER_TO_USE_STIMULATORS = 10f;

    [Token(Token = "0x4001488")]
    private const float STAY_POINT_MAX_SDIST = 4f;

    [Token(Token = "0x4001489")]
    private const int TOO_MANY_CLOSE_TIMES = 2;

    [Token(Token = "0x400148A")]
    [FieldOffset(Offset = "0x98")]
    private bool _forcedLay;

    [Token(Token = "0x400148B")]
    [FieldOffset(Offset = "0x9C")]
    private float _suppressStartTime;

    [Token(Token = "0x400148C")]
    [FieldOffset(Offset = "0xA0")]
    private float _beginShootFromCoverSqrDist;

    [Token(Token = "0x400148D")]
    [FieldOffset(Offset = "0xA4")]
    private float _lastLeaveCoverTime;

    [Token(Token = "0x400148E")]
    [FieldOffset(Offset = "0xA8")]
    private float _lastThrowGrenadeTime;

    [Token(Token = "0x400148F")]
    [FieldOffset(Offset = "0xAC")]
    private float _prevHoldTime;

    [Token(Token = "0x4001490")]
    [FieldOffset(Offset = "0xB0")]
    public bool DEBUG_ALWAYS_BAD_HEALTH;

    [Token(Token = "0x4001491")]
    [FieldOffset(Offset = "0xB1")]
    public bool DEBUG_ALWAYS_NOASK_HEAL;

    [Token(Token = "0x4001492")]
    [FieldOffset(Offset = "0xB4")]
    protected float sDistToCloseToBoss;

    [Token(Token = "0x4001493")]
    [FieldOffset(Offset = "0xB8")]
    protected CustomNavigationPoint _pointOfSearch;

    [Token(Token = "0x4001494")]
    [FieldOffset(Offset = "0xC0")]
    protected BossKnight _knightBoss;

    [Token(Token = "0x4001495")]
    [FieldOffset(Offset = "0xC8")]
    protected bool _lastPointFight;

    [Token(Token = "0x4001496")]
    [FieldOffset(Offset = "0xC9")]
    protected bool _isCoridorZone;

    [Token(Token = "0x4001497")]
    [FieldOffset(Offset = "0xCC")]
    protected float _nextPosibleSearchCloseBossPoint;

    [Token(Token = "0x4001498")]
    [FieldOffset(Offset = "0xD0")]
    private float _shootFromPlacePeriod;

    [Token(Token = "0x4001499")]
    [FieldOffset(Offset = "0xD4")]
    private int _nextPeriodCheckGood;

    [Token(Token = "0x400149A")]
    [FieldOffset(Offset = "0xD8")]
    private readonly float _lastHealUse;

    [Token(Token = "0x400149B")]
    [FieldOffset(Offset = "0xDC")]
    private float _nextCheckParts;

    [Token(Token = "0x400149C")]
    [FieldOffset(Offset = "0xE0")]
    private bool _shallUseStimulators;

    [Token(Token = "0x400149D")]
    [FieldOffset(Offset = "0xE1")]
    private bool _shallUseFirstAid;

    [Token(Token = "0x400149E")]
    [FieldOffset(Offset = "0xE2")]
    private bool _shallGoToHeal;

    [Token(Token = "0x400149F")]
    [FieldOffset(Offset = "0xE3")]
    private bool _lastCheckCanShootFromCover;

    [Token(Token = "0x40014A0")]
    [FieldOffset(Offset = "0xE4")]
    private float _startShootFromPlace;

    [Token(Token = "0x40014A1")]
    [FieldOffset(Offset = "0xE8")]
    private float _nextCheckPointTime;

    [Token(Token = "0x40014A2")]
    [FieldOffset(Offset = "0xEC")]
    private readonly float _deltaWannaKill;

    [Token(Token = "0x40014A3")]
    [FieldOffset(Offset = "0xF0")]
    private float _nextRefresh;

    [Token(Token = "0x40014A4")]
    [FieldOffset(Offset = "0xF4")]
    private float _enterFightLayerTime;

    [Token(Token = "0x40014A5")]
    [FieldOffset(Offset = "0xF8")]
    private float _lastDesicionTime;

    [Token(Token = "0x40014A6")]
    [FieldOffset(Offset = "0xFC")]
    private float _lastGoToAskBossHeal;

    [Token(Token = "0x40014A7")]
    [FieldOffset(Offset = "0x100")]
    private float _cantShootStart;

    [Token(Token = "0x40014A8")]
    [FieldOffset(Offset = "0x104")]
    private float _period;

    [Token(Token = "0x40014A9")]
    [FieldOffset(Offset = "0x108")]
    private bool _lastIsGoodForFightPeriod;

    [Token(Token = "0x40014AA")]
    [FieldOffset(Offset = "0x10C")]
    private float _periodCheckGoodFight;

    [Token(Token = "0x40014AB")]
    [FieldOffset(Offset = "0x110")]
    private int _timesNotGood;

    [Token(Token = "0x40014AC")]
    [FieldOffset(Offset = "0x114")]
    private float _nextPosibleRunToEnemyRecalc;

    [Token(Token = "0x40014AD")]
    [FieldOffset(Offset = "0x118")]
    private int _findClosePointsTimes;

    [Token(Token = "0x40014AE")]
    [FieldOffset(Offset = "0x11C")]
    private float _lastHaveEnemySeenTime;

    [Token(Token = "0x40014AF")]
    [FieldOffset(Offset = "0x120")]
    private int _badCovers;

    [Token(Token = "0x40014B0")]
    [FieldOffset(Offset = "0x128")]
    private readonly HashSet<string> _coridorZones;

    [Token(Token = "0x40014B1")]
    [FieldOffset(Offset = "0x130")]
    private bool _underHeal;

    [Token(Token = "0x40014B2")]
    [FieldOffset(Offset = "0x134")]
    private float _hitUnderHeal;

    [Token(Token = "0x40014B3")]
    [FieldOffset(Offset = "0x138")]
    private bool _inited;

    [Token(Token = "0x40014B4")]
    [FieldOffset(Offset = "0x13C")]
    private float _lastCoverTime;

    [Token(Token = "0x40014B5")]
    private const float ATTACK_MOVING_TO_COVER_DIST_GAP = -49f;

    [Token(Token = "0x1700055C")]
    protected bool _use2covers
    {
        [Token(Token = "0x6001B7E")]
        [Address(RVA = "0x1248810", Offset = "0x1247210", VA = "0x181248810")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B7E token=0x6001B7E RVA=0x1248810"); }
    }

    [Token(Token = "0x6001B7F")]
    [Address(RVA = "0x1248850", Offset = "0x1247250", VA = "0x181248850")]
    public BossKnightFightLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B7F token=0x6001B7F RVA=0x1248850");
    }

    [Token(Token = "0x6001B80")]
    [Address(RVA = "0x1248A10", Offset = "0x1247410", VA = "0x181248A10", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B80 token=0x6001B80 RVA=0x1248A10");
    }

    [Token(Token = "0x6001B81")]
    [Address(RVA = "0x1248A50", Offset = "0x1247450", VA = "0x181248A50", Slot = "10")]
    protected override void OnActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B81 token=0x6001B81 RVA=0x1248A50");
    }

    [Token(Token = "0x6001B82")]
    [Address(RVA = "0x1248F90", Offset = "0x1247990", VA = "0x181248F90", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B82 token=0x6001B82 RVA=0x1248F90");
    }

    [Token(Token = "0x6001B83")]
    [Address(RVA = "0x1249160", Offset = "0x1247B60", VA = "0x181249160", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B83 token=0x6001B83 RVA=0x1249160");
    }

    [Token(Token = "0x6001B84")]
    [Address(RVA = "0x124B0A0", Offset = "0x1249AA0", VA = "0x18124B0A0")]
    private bool IsAfterGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B84 token=0x6001B84 RVA=0x124B0A0");
    }

    [Token(Token = "0x6001B85")]
    [Address(RVA = "0x124B160", Offset = "0x1249B60", VA = "0x18124B160", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B85 token=0x6001B85 RVA=0x124B160");
    }

    [Token(Token = "0x6001B86")]
    [Address(RVA = "0x722CB0", Offset = "0x7216B0", VA = "0x180722CB0")]
    public void SetBossData(BossKnight bossData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B86 token=0x6001B86 RVA=0x722CB0");
    }

    [Token(Token = "0x6001B87")]
    [Address(RVA = "0x124B4C0", Offset = "0x1249EC0", VA = "0x18124B4C0")]
    private bool ReadyShootToSmoke()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B87 token=0x6001B87 RVA=0x124B4C0");
    }

    [Token(Token = "0x6001B88")]
    [Address(RVA = "0x124B640", Offset = "0x124A040", VA = "0x18124B640", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B88 token=0x6001B88 RVA=0x124B640");
    }

    [Token(Token = "0x6001B89")]
    [Address(RVA = "0x124BAF0", Offset = "0x124A4F0", VA = "0x18124BAF0")]
    public void OnLayerChanged(AICoreLayer<BotLogicDecision> layer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B89 token=0x6001B89 RVA=0x124BAF0");
    }

    [Token(Token = "0x6001B8A")]
    [Address(RVA = "0xD6E070", Offset = "0xD6CA70", VA = "0x180D6E070")]
    private void OnStartApplyFirtsAid(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B8A token=0x6001B8A RVA=0xD6E070");
    }

    [Token(Token = "0x6001B8B")]
    [Address(RVA = "0x124BB70", Offset = "0x124A570", VA = "0x18124BB70")]
    private void OnHealAsked(IPlayer obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B8B token=0x6001B8B RVA=0x124BB70");
    }

    [Token(Token = "0x6001B8C")]
    [Address(RVA = "0x124BB80", Offset = "0x124A580", VA = "0x18124BB80")]
    private bool GroupHaveEnemy(bool includeSelf = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B8C token=0x6001B8C RVA=0x124BB80");
    }

    [Token(Token = "0x6001B8D")]
    [Address(RVA = "0x124BD10", Offset = "0x124A710", VA = "0x18124BD10")]
    public void ForceRecalcShootPos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B8D token=0x6001B8D RVA=0x124BD10");
    }

    [Token(Token = "0x6001B8E")]
    [Address(RVA = "0x124BDD0", Offset = "0x124A7D0", VA = "0x18124BDD0")]
    public CustomNavigationPoint FindPointForStay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B8E token=0x6001B8E RVA=0x124BDD0");
    }

    [Token(Token = "0x6001B8F")]
    [Address(RVA = "0x124C300", Offset = "0x124AD00", VA = "0x18124C300")]
    public CustomNavigationPoint FindPointForHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B8F token=0x6001B8F RVA=0x124C300");
    }

    [Token(Token = "0x6001B90")]
    [Address(RVA = "0x124C8C0", Offset = "0x124B2C0", VA = "0x18124C8C0")]
    public CustomNavigationPoint FindPointForFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B90 token=0x6001B90 RVA=0x124C8C0");
    }

    [Token(Token = "0x6001B91")]
    [Address(RVA = "0x124C8D0", Offset = "0x124B2D0", VA = "0x18124C8D0")]
    public CustomNavigationPoint FindPointForFight(bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B91 token=0x6001B91 RVA=0x124C8D0");
    }

    [Token(Token = "0x6001B92")]
    [Address(RVA = "0x124CEC0", Offset = "0x124B8C0", VA = "0x18124CEC0")]
    public CustomNavigationPoint FindPointForAssault(bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B92 token=0x6001B92 RVA=0x124CEC0");
    }

    [Token(Token = "0x6001B93")]
    [Address(RVA = "0x124D430", Offset = "0x124BE30", VA = "0x18124D430", Slot = "117")]
    public virtual HashSet<Vector3> CarePositions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B93 token=0x6001B93 RVA=0x124D430");
    }

    [Token(Token = "0x6001B94")]
    [Address(RVA = "0x124DCA0", Offset = "0x124C6A0", VA = "0x18124DCA0")]
    protected bool IsOnlyFightCovers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B94 token=0x6001B94 RVA=0x124DCA0");
    }

    [Token(Token = "0x6001B95")]
    [Address(RVA = "0x124DCE0", Offset = "0x124C6E0", VA = "0x18124DCE0")]
    public CustomNavigationPoint FindPointNearBoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B95 token=0x6001B95 RVA=0x124DCE0");
    }

    [Token(Token = "0x6001B96")]
    [Address(RVA = "0x124E340", Offset = "0x124CD40", VA = "0x18124E340")]
    protected bool CanSearchNextNearBoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B96 token=0x6001B96 RVA=0x124E340");
    }

    [Token(Token = "0x6001B97")]
    [Address(RVA = "0x124E3A0", Offset = "0x124CDA0", VA = "0x18124E3A0")]
    protected Vector3 GetBossPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B97 token=0x6001B97 RVA=0x124E3A0");
    }

    [Token(Token = "0x6001B98")]
    [Address(RVA = "0x124E470", Offset = "0x124CE70", VA = "0x18124E470", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B98 token=0x6001B98 RVA=0x124E470");
    }

    [Token(Token = "0x6001B99")]
    [Address(RVA = "0x124E6A0", Offset = "0x124D0A0", VA = "0x18124E6A0", Slot = "28")]
    protected override AICoreActionEnd EndRunToEnemyZigZag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B99 token=0x6001B99 RVA=0x124E6A0");
    }

    [Token(Token = "0x6001B9A")]
    [Address(RVA = "0x124E830", Offset = "0x124D230", VA = "0x18124E830")]
    private bool NeedToHelpTeam()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B9A token=0x6001B9A RVA=0x124E830");
    }

    [Token(Token = "0x6001B9B")]
    [Address(RVA = "0x124EA20", Offset = "0x124D420", VA = "0x18124EA20", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B9B token=0x6001B9B RVA=0x124EA20");
    }

    [Token(Token = "0x6001B9C")]
    [Address(RVA = "0x124EB60", Offset = "0x124D560", VA = "0x18124EB60")]
    private bool EnemyWaitingTimeExpired()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B9C token=0x6001B9C RVA=0x124EB60");
    }

    [Token(Token = "0x6001B9D")]
    [Address(RVA = "0x124EC70", Offset = "0x124D670", VA = "0x18124EC70", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B9D token=0x6001B9D RVA=0x124EC70");
    }

    [Token(Token = "0x6001B9E")]
    [Address(RVA = "0x124EDD0", Offset = "0x124D7D0", VA = "0x18124EDD0", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B9E token=0x6001B9E RVA=0x124EDD0");
    }

    [Token(Token = "0x6001B9F")]
    [Address(RVA = "0x124F3B0", Offset = "0x124DDB0", VA = "0x18124F3B0")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> RunToEnemy(string label)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001B9F token=0x6001B9F RVA=0x124F3B0");
    }

    [Token(Token = "0x6001BA0")]
    [Address(RVA = "0x124F5D0", Offset = "0x124DFD0", VA = "0x18124F5D0")]
    protected bool EnemyNear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BA0 token=0x6001BA0 RVA=0x124F5D0");
    }

    [Token(Token = "0x6001BA1")]
    [Address(RVA = "0x124F780", Offset = "0x124E180", VA = "0x18124F780", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BA1 token=0x6001BA1 RVA=0x124F780");
    }

    [Token(Token = "0x6001BA2")]
    [Address(RVA = "0x1247020", Offset = "0x1245A20", VA = "0x181247020", Slot = "43")]
    protected override AICoreActionEnd EndHeal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BA2 token=0x6001BA2 RVA=0x1247020");
    }

    [Token(Token = "0x6001BA3")]
    [Address(RVA = "0x124FB20", Offset = "0x124E520", VA = "0x18124FB20", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BA3 token=0x6001BA3 RVA=0x124FB20");
    }

    [Token(Token = "0x6001BA4")]
    [Address(RVA = "0x124FF00", Offset = "0x124E900", VA = "0x18124FF00", Slot = "17")]
    protected override AICoreActionEnd EndGoToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BA4 token=0x6001BA4 RVA=0x124FF00");
    }

    [Token(Token = "0x6001BA5")]
    [Address(RVA = "0x124FFF0", Offset = "0x124E9F0", VA = "0x18124FFF0", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BA5 token=0x6001BA5 RVA=0x124FFF0");
    }

    [Token(Token = "0x6001BA6")]
    [Address(RVA = "0x1250480", Offset = "0x124EE80", VA = "0x181250480")]
    protected bool IsEnemyIsFarForCoridors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BA6 token=0x6001BA6 RVA=0x1250480");
    }

    [Token(Token = "0x6001BA7")]
    [Address(RVA = "0x1250510", Offset = "0x124EF10", VA = "0x181250510")]
    private void OnGetHit(DamageInfo arg1, EBodyPart arg2, float arg3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BA7 token=0x6001BA7 RVA=0x1250510");
    }

    [Token(Token = "0x6001BA8")]
    [Address(RVA = "0x1250570", Offset = "0x124EF70", VA = "0x181250570")]
    private void OnEndApplyFirtsAid(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BA8 token=0x6001BA8 RVA=0x1250570");
    }

    [Token(Token = "0x6001BA9")]
    [Address(RVA = "0x1250580", Offset = "0x124EF80", VA = "0x181250580")]
    private bool HaveCoveToHide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BA9 token=0x6001BA9 RVA=0x1250580");
    }

    [Token(Token = "0x6001BAA")]
    [Address(RVA = "0x1250610", Offset = "0x124F010", VA = "0x181250610")]
    private bool WannaKill(float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BAA token=0x6001BAA RVA=0x1250610");
    }

    [Token(Token = "0x6001BAB")]
    [Address(RVA = "0x12506B0", Offset = "0x124F0B0", VA = "0x1812506B0")]
    private bool CanShootToTargetPeriod()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BAB token=0x6001BAB RVA=0x12506B0");
    }

    [Token(Token = "0x6001BAC")]
    [Address(RVA = "0x12508A0", Offset = "0x124F2A0", VA = "0x1812508A0")]
    private void DropTimes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BAC token=0x6001BAC RVA=0x12508A0");
    }

    [Token(Token = "0x6001BAD")]
    [Address(RVA = "0x1250930", Offset = "0x124F330", VA = "0x181250930")]
    private bool WantUseStimulatros()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BAD token=0x6001BAD RVA=0x1250930");
    }

    [Token(Token = "0x6001BAE")]
    [Address(RVA = "0x1250AE0", Offset = "0x124F4E0", VA = "0x181250AE0")]
    private bool TryGoToBoss(out Vector3 posToGo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BAE token=0x6001BAE RVA=0x1250AE0");
    }

    [Token(Token = "0x6001BAF")]
    [Address(RVA = "0x12510D0", Offset = "0x124FAD0", VA = "0x1812510D0")]
    private bool IsAmNearBoss()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BAF token=0x6001BAF RVA=0x12510D0");
    }

    [Token(Token = "0x6001BB0")]
    [Address(RVA = "0x1251250", Offset = "0x124FC50", VA = "0x181251250")]
    private bool IsDamaged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BB0 token=0x6001BB0 RVA=0x1251250");
    }

    [Token(Token = "0x6001BB1")]
    [Address(RVA = "0x1251290", Offset = "0x124FC90", VA = "0x181251290")]
    private bool WannaHeal(out bool healByAnother, out bool isAmNearBoss)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BB1 token=0x6001BB1 RVA=0x1251290");
    }

    [Token(Token = "0x6001BB2")]
    [Address(RVA = "0x1251690", Offset = "0x1250090", VA = "0x181251690")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> GoToPlaceForShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BB2 token=0x6001BB2 RVA=0x1251690");
    }

    [Token(Token = "0x6001BB3")]
    [Address(RVA = "0x1252580", Offset = "0x1250F80", VA = "0x181252580")]
    private void ExtraRunToEnemyFindCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BB3 token=0x6001BB3 RVA=0x1252580");
    }

    [Token(Token = "0x6001BB4")]
    [Address(RVA = "0x1252640", Offset = "0x1251040", VA = "0x181252640")]
    private void CheckCurPoint(bool anyway = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BB4 token=0x6001BB4 RVA=0x1252640");
    }

    [Token(Token = "0x6001BB5")]
    [Address(RVA = "0x1252940", Offset = "0x1251340", VA = "0x181252940")]
    private bool IsCoridorPointBad()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BB5 token=0x6001BB5 RVA=0x1252940");
    }

    [Token(Token = "0x6001BB6")]
    [Address(RVA = "0x1252AA0", Offset = "0x12514A0", VA = "0x181252AA0")]
    private bool CheckIsGoodForFight(CustomNavigationPoint checkPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BB6 token=0x6001BB6 RVA=0x1252AA0");
    }

    [Token(Token = "0x6001BB7")]
    [Address(RVA = "0x1252CE0", Offset = "0x12516E0", VA = "0x181252CE0")]
    private bool CheckIsGoodForHeal(CustomNavigationPoint pointOfSearch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BB7 token=0x6001BB7 RVA=0x1252CE0");
    }

    [Token(Token = "0x6001BB8")]
    [Address(RVA = "0x1252D70", Offset = "0x1251770", VA = "0x181252D70")]
    private void FindNewPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BB8 token=0x6001BB8 RVA=0x1252D70");
    }

    [Token(Token = "0x6001BB9")]
    [Address(RVA = "0x1252F70", Offset = "0x1251970", VA = "0x181252F70", Slot = "30")]
    protected override AICoreActionEnd EndSuppressFire()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BB9 token=0x6001BB9 RVA=0x1252F70");
    }

    [Token(Token = "0x6001BBA")]
    [Address(RVA = "0x124C8C0", Offset = "0x124B2C0", VA = "0x18124C8C0")]
    private CustomNavigationPoint FightPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BBA token=0x6001BBA RVA=0x124C8C0");
    }

    [Token(Token = "0x6001BBB")]
    [Address(RVA = "0x1253220", Offset = "0x1251C20", VA = "0x181253220", Slot = "14")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001BBB token=0x6001BBB RVA=0x1253220");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000462")]
public class BossTagillaMainLayer : BossTagillaAbstractLayer
{
    [Token(Token = "0x2000463")]
    public enum ETagillaBattleLogic
    {
        [Token(Token = "0x4001761")]
        Ambush = 1,

        [Token(Token = "0x4001762")]
        Default,

        [Token(Token = "0x4001763")]
        MeleeAssault,
    }

    [Token(Token = "0x2000464")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass59_0
    {
        [Token(Token = "0x4001764")]
        [FieldOffset(Offset = "0x10")]
        public BossTagillaMainLayer _003C_003E4__this;

        [Token(Token = "0x4001765")]
        [FieldOffset(Offset = "0x18")]
        public float d;

        [Token(Token = "0x4001766")]
        [FieldOffset(Offset = "0x20")]
        public CustomNavigationPoint p;

        [Token(Token = "0x4001767")]
        [FieldOffset(Offset = "0x28")]
        public bool v;

        [Token(Token = "0x60020FA")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass59_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020FA token=0x60020FA RVA=0x6C2000");
        }

        [Token(Token = "0x60020FB")]
        [Address(RVA = "0x10B4300", Offset = "0x10B2D00", VA = "0x1810B4300")]
        internal void _003CHavePointCloseForSupress_003Eb__0(CustomNavigationPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020FB token=0x60020FB RVA=0x10B4300");
        }
    }

    [Token(Token = "0x4001743")]
    private const float COMPUTE_PATH_LENGTH_PERIOD = 0.35f;

    [Token(Token = "0x4001744")]
    private const int DANGER_ENEMIES_AMOUNT = 3;

    [Token(Token = "0x4001745")]
    private const float ENEMY_PURSUIT_TIME = 20f;

    [Token(Token = "0x4001746")]
    private const float KNIFE_ATTACK_PERIOD = 0.1f;

    [Token(Token = "0x4001747")]
    private const float SAVAGE_CALL_PERIOD = 5f;

    [Token(Token = "0x4001748")]
    private const float SAVAGE_LAST_ENEMY_SEEN_TIME_TO_BE_FREE = 10f;

    [Token(Token = "0x4001749")]
    private const float SUPPRESSED_STATE_DURATION = 7f;

    [Token(Token = "0x400174A")]
    [FieldOffset(Offset = "0xB0")]
    private bool _cachedMeleeAssaultDecision;

    [Token(Token = "0x400174B")]
    [FieldOffset(Offset = "0xB4")]
    private ETagillaBattleLogic _logic;

    [Token(Token = "0x400174C")]
    [FieldOffset(Offset = "0xB8")]
    private int _closeRuns;

    [Token(Token = "0x400174D")]
    [FieldOffset(Offset = "0xC0")]
    private CustomNavigationPoint _coverInMiddle;

    [Token(Token = "0x400174E")]
    [FieldOffset(Offset = "0xC8")]
    private bool _nextFindAnyway;

    [Token(Token = "0x400174F")]
    [FieldOffset(Offset = "0xCC")]
    private float _canRefreshSearchAtMiddle;

    [Token(Token = "0x4001750")]
    [FieldOffset(Offset = "0xD0")]
    private float _runCanCalcWay;

    [Token(Token = "0x4001751")]
    [FieldOffset(Offset = "0xD8")]
    private readonly BotDistCheck _botDistCheck;

    [Token(Token = "0x4001752")]
    [FieldOffset(Offset = "0xE0")]
    private readonly BotsConnections _connections;

    [Token(Token = "0x4001753")]
    [FieldOffset(Offset = "0xE8")]
    private float _lastMeleeAttackEndTime;

    [Token(Token = "0x4001754")]
    [FieldOffset(Offset = "0xEC")]
    private Vector3 _lastRunZigZagPos;

    [Token(Token = "0x4001755")]
    [FieldOffset(Offset = "0xF8")]
    private float _cachedMeleeDistToEnemy;

    [Token(Token = "0x4001756")]
    [FieldOffset(Offset = "0xFC")]
    private bool _meleeAssaultInProgress;

    [Token(Token = "0x4001757")]
    [FieldOffset(Offset = "0x100")]
    private float _pathToEnemyLength;

    [Token(Token = "0x4001758")]
    [FieldOffset(Offset = "0x104")]
    private float _prevComputePathLengthTime;

    [Token(Token = "0x4001759")]
    [FieldOffset(Offset = "0x108")]
    private bool _lastAssaultRollResult;

    [Token(Token = "0x400175A")]
    [FieldOffset(Offset = "0x10C")]
    private float _lastAssaultRollTime;

    [Token(Token = "0x400175B")]
    [FieldOffset(Offset = "0x110")]
    private float _lastSavageCallTime;

    [Token(Token = "0x400175C")]
    [FieldOffset(Offset = "0x114")]
    private bool _savagesCalled;

    [Token(Token = "0x400175D")]
    [FieldOffset(Offset = "0x118")]
    private float _lastSuppressFireTime;

    [Token(Token = "0x400175E")]
    [FieldOffset(Offset = "0x11C")]
    private float _blockZIgZagUntil;

    [Token(Token = "0x400175F")]
    [FieldOffset(Offset = "0x120")]
    private float _nextPossibleThrow;

    [Token(Token = "0x1700057F")]
    private BotGlobalsBossSettings BossSettings
    {
        [Token(Token = "0x60020D4")]
        [Address(RVA = "0x18961E0", Offset = "0x1894BE0", VA = "0x1818961E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020D4 token=0x60020D4 RVA=0x18961E0"); }
    }

    [Token(Token = "0x60020D5")]
    [Address(RVA = "0x1A20250", Offset = "0x1A1EC50", VA = "0x181A20250")]
    public BossTagillaMainLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020D5 token=0x60020D5 RVA=0x1A20250");
    }

    [Token(Token = "0x60020D6")]
    [Address(RVA = "0x1A20340", Offset = "0x1A1ED40", VA = "0x181A20340", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020D6 token=0x60020D6 RVA=0x1A20340");
    }

    [Token(Token = "0x60020D7")]
    [Address(RVA = "0x1A204C0", Offset = "0x1A1EEC0", VA = "0x181A204C0", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020D7 token=0x60020D7 RVA=0x1A204C0");
    }

    [Token(Token = "0x60020D8")]
    [Address(RVA = "0x1A20500", Offset = "0x1A1EF00", VA = "0x181A20500", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020D8 token=0x60020D8 RVA=0x1A20500");
    }

    [Token(Token = "0x60020D9")]
    [Address(RVA = "0x1A211F0", Offset = "0x1A1FBF0", VA = "0x181A211F0")]
    public new AICoreActionResult<BotLogicDecision, CoreActionResultParams>? InFightLogic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020D9 token=0x60020D9 RVA=0x1A211F0");
    }

    [Token(Token = "0x60020DA")]
    [Address(RVA = "0x1A217D0", Offset = "0x1A201D0", VA = "0x181A217D0", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020DA token=0x60020DA RVA=0x1A217D0");
    }

    [Token(Token = "0x60020DB")]
    [Address(RVA = "0x1A220B0", Offset = "0x1A20AB0", VA = "0x181A220B0")]
    private bool TryThrowAmbushGrenade(ThrowWeapType grenadeType, out AICoreActionResult<BotLogicDecision, CoreActionResultParams> decision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020DB token=0x60020DB RVA=0x1A220B0");
    }

    [Token(Token = "0x60020DC")]
    [Address(RVA = "0x1A223D0", Offset = "0x1A20DD0", VA = "0x181A223D0")]
    private bool WantThrowGrenade(int closeEnemies)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020DC token=0x60020DC RVA=0x1A223D0");
    }

    [Token(Token = "0x60020DD")]
    [Address(RVA = "0x1A225D0", Offset = "0x1A20FD0", VA = "0x181A225D0", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020DD token=0x60020DD RVA=0x1A225D0");
    }

    [Token(Token = "0x60020DE")]
    [Address(RVA = "0x1A22780", Offset = "0x1A21180", VA = "0x181A22780", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020DE token=0x60020DE RVA=0x1A22780");
    }

    [Token(Token = "0x60020DF")]
    [Address(RVA = "0x1A22D50", Offset = "0x1A21750", VA = "0x181A22D50", Slot = "25")]
    protected override AICoreActionEnd EndDogFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020DF token=0x60020DF RVA=0x1A22D50");
    }

    [Token(Token = "0x60020E0")]
    [Address(RVA = "0x1A22E40", Offset = "0x1A21840", VA = "0x181A22E40", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020E0 token=0x60020E0 RVA=0x1A22E40");
    }

    [Token(Token = "0x60020E1")]
    [Address(RVA = "0x1A22F40", Offset = "0x1A21940", VA = "0x181A22F40", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020E1 token=0x60020E1 RVA=0x1A22F40");
    }

    [Token(Token = "0x60020E2")]
    [Address(RVA = "0x1A23010", Offset = "0x1A21A10", VA = "0x181A23010", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020E2 token=0x60020E2 RVA=0x1A23010");
    }

    [Token(Token = "0x60020E3")]
    [Address(RVA = "0x1A232E0", Offset = "0x1A21CE0", VA = "0x181A232E0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020E3 token=0x60020E3 RVA=0x1A232E0");
    }

    [Token(Token = "0x60020E4")]
    [Address(RVA = "0x18984F0", Offset = "0x1896EF0", VA = "0x1818984F0", Slot = "48")]
    protected override AICoreActionEnd EndSuppressGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020E4 token=0x60020E4 RVA=0x18984F0");
    }

    [Token(Token = "0x60020E5")]
    [Address(RVA = "0x1A235C0", Offset = "0x1A21FC0", VA = "0x181A235C0", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020E5 token=0x60020E5 RVA=0x1A235C0");
    }

    [Token(Token = "0x60020E6")]
    [Address(RVA = "0x1A236B0", Offset = "0x1A220B0", VA = "0x181A236B0", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020E6 token=0x60020E6 RVA=0x1A236B0");
    }

    [Token(Token = "0x60020E7")]
    [Address(RVA = "0x1A237A0", Offset = "0x1A221A0", VA = "0x181A237A0", Slot = "51")]
    protected override AICoreActionEnd EndOneMeleeAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020E7 token=0x60020E7 RVA=0x1A237A0");
    }

    [Token(Token = "0x60020E8")]
    [Address(RVA = "0x1A238A0", Offset = "0x1A222A0", VA = "0x181A238A0")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> AssaultMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020E8 token=0x60020E8 RVA=0x1A238A0");
    }

    [Token(Token = "0x60020E9")]
    [Address(RVA = "0x1A24130", Offset = "0x1A22B30", VA = "0x181A24130")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> CloseDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020E9 token=0x60020E9 RVA=0x1A24130");
    }

    [Token(Token = "0x60020EA")]
    [Address(RVA = "0x1A24270", Offset = "0x1A22C70", VA = "0x181A24270")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> MidDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020EA token=0x60020EA RVA=0x1A24270");
    }

    [Token(Token = "0x60020EB")]
    [Address(RVA = "0x1A247C0", Offset = "0x1A231C0", VA = "0x181A247C0")]
    private BotLogicDecision RunZigZag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020EB token=0x60020EB RVA=0x1A247C0");
    }

    [Token(Token = "0x60020EC")]
    [Address(RVA = "0x1A249E0", Offset = "0x1A233E0", VA = "0x181A249E0")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> FarDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020EC token=0x60020EC RVA=0x1A249E0");
    }

    [Token(Token = "0x60020ED")]
    [Address(RVA = "0x10B24A0", Offset = "0x10B0EA0", VA = "0x1810B24A0")]
    private BotLogicDecision RunIfCan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020ED token=0x60020ED RVA=0x10B24A0");
    }

    [Token(Token = "0x60020EE")]
    [Address(RVA = "0x1A25010", Offset = "0x1A23A10", VA = "0x181A25010")]
    private bool IsEnemiesSuppressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020EE token=0x60020EE RVA=0x1A25010");
    }

    [Token(Token = "0x60020EF")]
    [Address(RVA = "0x1A251D0", Offset = "0x1A23BD0", VA = "0x181A251D0")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> Suppress(bool grenadePriority, BotLogicDecision doThisIfCant)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020EF token=0x60020EF RVA=0x1A251D0");
    }

    [Token(Token = "0x60020F0")]
    [Address(RVA = "0x1A25E00", Offset = "0x1A24800", VA = "0x181A25E00")]
    private bool HavePointCloseForSupress(ShootToPoint shootPos, float dist, out CustomNavigationPoint pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020F0 token=0x60020F0 RVA=0x1A25E00");
    }

    [Token(Token = "0x60020F1")]
    [Address(RVA = "0x1A260F0", Offset = "0x1A24AF0", VA = "0x181A260F0")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> FarestDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020F1 token=0x60020F1 RVA=0x1A260F0");
    }

    [Token(Token = "0x60020F2")]
    [Address(RVA = "0x1A26430", Offset = "0x1A24E30", VA = "0x181A26430")]
    private bool WantSprintToNextCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020F2 token=0x60020F2 RVA=0x1A26430");
    }

    [Token(Token = "0x60020F3")]
    [Address(RVA = "0x189F430", Offset = "0x189DE30", VA = "0x18189F430")]
    private bool IsSuppressed(EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020F3 token=0x60020F3 RVA=0x189F430");
    }

    [Token(Token = "0x60020F4")]
    [Address(RVA = "0x1A266B0", Offset = "0x1A250B0", VA = "0x181A266B0")]
    private bool IsBadCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020F4 token=0x60020F4 RVA=0x1A266B0");
    }

    [Token(Token = "0x60020F5")]
    [Address(RVA = "0x1A26960", Offset = "0x1A25360", VA = "0x181A26960")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> DefenceMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020F5 token=0x60020F5 RVA=0x1A26960");
    }

    [Token(Token = "0x60020F6")]
    [Address(RVA = "0x1A26EC0", Offset = "0x1A258C0", VA = "0x181A26EC0", Slot = "41")]
    protected override AICoreActionEnd EndSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020F6 token=0x60020F6 RVA=0x1A26EC0");
    }

    [Token(Token = "0x60020F7")]
    [Address(RVA = "0x1A26FF0", Offset = "0x1A259F0", VA = "0x181A26FF0")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> ShootFromPlaceOrGo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020F7 token=0x60020F7 RVA=0x1A26FF0");
    }

    [Token(Token = "0x60020F8")]
    [Address(RVA = "0x1898DF0", Offset = "0x18977F0", VA = "0x181898DF0")]
    private bool WantFinishPursuit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020F8 token=0x60020F8 RVA=0x1898DF0");
    }

    [Token(Token = "0x60020F9")]
    [Address(RVA = "0x1A274B0", Offset = "0x1A25EB0", VA = "0x181A274B0")]
    private bool WantSuppressEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020F9 token=0x60020F9 RVA=0x1A274B0");
    }
}

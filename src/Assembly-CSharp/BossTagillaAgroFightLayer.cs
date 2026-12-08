// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200045B")]
public class BossTagillaAgroFightLayer : BossTagillaAbstractLayer
{
    [Token(Token = "0x200045C")]
    public enum ETagillaBattleLogic
    {
        [Token(Token = "0x4001709")]
        Ambush = 1,

        [Token(Token = "0x400170A")]
        Default,

        [Token(Token = "0x400170B")]
        MeleeAssault,
    }

    [Token(Token = "0x200045D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass67_0
    {
        [Token(Token = "0x400170C")]
        [FieldOffset(Offset = "0x10")]
        public BossTagillaAgroFightLayer _003C_003E4__this;

        [Token(Token = "0x400170D")]
        [FieldOffset(Offset = "0x18")]
        public float d;

        [Token(Token = "0x400170E")]
        [FieldOffset(Offset = "0x20")]
        public CustomNavigationPoint p;

        [Token(Token = "0x400170F")]
        [FieldOffset(Offset = "0x28")]
        public bool v;

        [Token(Token = "0x6002080")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass67_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002080 token=0x6002080 RVA=0x6C2000");
        }

        [Token(Token = "0x6002081")]
        [Address(RVA = "0x10B4300", Offset = "0x10B2D00", VA = "0x1810B4300")]
        internal void _003CHavePointCloseForSupress_003Eb__0(CustomNavigationPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002081 token=0x6002081 RVA=0x10B4300");
        }
    }

    [Token(Token = "0x40016E7")]
    private const float CLOSE_ENEMIES_UPDATE_PERIOD = 3f;

    [Token(Token = "0x40016E8")]
    private const float COMPUTE_PATH_LENGTH_PERIOD = 0.35f;

    [Token(Token = "0x40016E9")]
    private const int DANGER_ENEMIES_AMOUNT = 3;

    [Token(Token = "0x40016EA")]
    private const float ENEMY_PURSUIT_TIME = 20f;

    [Token(Token = "0x40016EB")]
    private const float KNIFE_ATTACK_PERIOD = 0.1f;

    [Token(Token = "0x40016EC")]
    private const float SAVAGE_CALL_PERIOD = 5f;

    [Token(Token = "0x40016ED")]
    private const float SAVAGE_LAST_ENEMY_SEEN_TIME_TO_BE_FREE = 10f;

    [Token(Token = "0x40016EE")]
    private const float SUPPRESSED_STATE_DURATION = 7f;

    [Token(Token = "0x40016EF")]
    [FieldOffset(Offset = "0xB0")]
    private bool _cachedMeleeAssaultDecision;

    [Token(Token = "0x40016F0")]
    [FieldOffset(Offset = "0xB4")]
    private int _closeRuns;

    [Token(Token = "0x40016F1")]
    [FieldOffset(Offset = "0xB8")]
    private CustomNavigationPoint _coverInMiddle;

    [Token(Token = "0x40016F2")]
    [FieldOffset(Offset = "0xC0")]
    private new readonly List<EnemyInfo> _curentInfos;

    [Token(Token = "0x40016F3")]
    [FieldOffset(Offset = "0xC8")]
    private bool _nextFindAnyway;

    [Token(Token = "0x40016F4")]
    [FieldOffset(Offset = "0xCC")]
    private float _canRefreshSearchAtMiddle;

    [Token(Token = "0x40016F5")]
    [FieldOffset(Offset = "0xD0")]
    private float _runCanCalcWay;

    [Token(Token = "0x40016F6")]
    [FieldOffset(Offset = "0xD8")]
    private readonly BotDistCheck _botDistCheck;

    [Token(Token = "0x40016F7")]
    [FieldOffset(Offset = "0xE0")]
    private readonly BotsConnections _connections;

    [Token(Token = "0x40016F8")]
    [FieldOffset(Offset = "0xE8")]
    private float _lastMeleeAttackEndTime;

    [Token(Token = "0x40016F9")]
    [FieldOffset(Offset = "0xEC")]
    private Vector3 _lastRunZigZagPos;

    [Token(Token = "0x40016FA")]
    [FieldOffset(Offset = "0xF8")]
    private float _cachedMeleeDistToEnemy;

    [Token(Token = "0x40016FB")]
    [FieldOffset(Offset = "0xFC")]
    private bool _meleeAssaultInProgress;

    [Token(Token = "0x40016FC")]
    [FieldOffset(Offset = "0x100")]
    private float _pathToEnemyLength;

    [Token(Token = "0x40016FD")]
    [FieldOffset(Offset = "0x104")]
    private float _prevComputePathLengthTime;

    [Token(Token = "0x40016FE")]
    [FieldOffset(Offset = "0x108")]
    private bool _lastAssaultRollResult;

    [Token(Token = "0x40016FF")]
    [FieldOffset(Offset = "0x10C")]
    private float _lastAssaultRollTime;

    [Token(Token = "0x4001700")]
    [FieldOffset(Offset = "0x110")]
    private float _lastSavageCallTime;

    [Token(Token = "0x4001701")]
    [FieldOffset(Offset = "0x114")]
    private bool _savagesCalled;

    [Token(Token = "0x4001702")]
    [FieldOffset(Offset = "0x118")]
    private float _lastSuppressFireTime;

    [Token(Token = "0x4001703")]
    [FieldOffset(Offset = "0x11C")]
    private int _cachedCloseEnemies;

    [Token(Token = "0x4001704")]
    [FieldOffset(Offset = "0x120")]
    private float _prevCloseEnemiesTimeCompute;

    [Token(Token = "0x4001705")]
    [FieldOffset(Offset = "0x124")]
    private float _blockZIgZagUntil;

    [Token(Token = "0x4001706")]
    [FieldOffset(Offset = "0x128")]
    private bool _cachedAnywayAttack;

    [Token(Token = "0x4001707")]
    [FieldOffset(Offset = "0x12C")]
    private float _nextPossibleThrow;

    [Token(Token = "0x1700057A")]
    private BotGlobalsBossSettings BossSettings
    {
        [Token(Token = "0x6002057")]
        [Address(RVA = "0x18961E0", Offset = "0x1894BE0", VA = "0x1818961E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002057 token=0x6002057 RVA=0x18961E0"); }
    }

    [Token(Token = "0x1700057B")]
    private float CLOSE_ATTACK_DIST
    {
        [Token(Token = "0x600205E")]
        [Address(RVA = "0x189ADA0", Offset = "0x18997A0", VA = "0x18189ADA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600205E token=0x600205E RVA=0x189ADA0"); }
    }

    [Token(Token = "0x1700057C")]
    public float MIDDLE_ATTACK_DIST
    {
        [Token(Token = "0x600206D")]
        [Address(RVA = "0x189CDF0", Offset = "0x189B7F0", VA = "0x18189CDF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600206D token=0x600206D RVA=0x189CDF0"); }
    }

    [Token(Token = "0x6002058")]
    [Address(RVA = "0x1899700", Offset = "0x1898100", VA = "0x181899700")]
    public BossTagillaAgroFightLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002058 token=0x6002058 RVA=0x1899700");
    }

    [Token(Token = "0x6002059")]
    [Address(RVA = "0x18998A0", Offset = "0x18982A0", VA = "0x1818998A0", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002059 token=0x6002059 RVA=0x18998A0");
    }

    [Token(Token = "0x600205A")]
    [Address(RVA = "0x1899920", Offset = "0x1898320", VA = "0x181899920", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600205A token=0x600205A RVA=0x1899920");
    }

    [Token(Token = "0x600205B")]
    [Address(RVA = "0x1899960", Offset = "0x1898360", VA = "0x181899960", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600205B token=0x600205B RVA=0x1899960");
    }

    [Token(Token = "0x600205C")]
    [Address(RVA = "0x189A3D0", Offset = "0x1898DD0", VA = "0x18189A3D0")]
    public AICoreActionResult<BotLogicDecision, CoreActionResultParams>? InFightLogicTagilla()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600205C token=0x600205C RVA=0x189A3D0");
    }

    [Token(Token = "0x600205D")]
    [Address(RVA = "0x189A970", Offset = "0x1899370", VA = "0x18189A970", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600205D token=0x600205D RVA=0x189A970");
    }

    [Token(Token = "0x600205F")]
    [Address(RVA = "0x189ADB0", Offset = "0x18997B0", VA = "0x18189ADB0")]
    private bool TryThrowAmbushGrenade(ThrowWeapType grenadeType, out AICoreActionResult<BotLogicDecision, CoreActionResultParams> decision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600205F token=0x600205F RVA=0x189ADB0");
    }

    [Token(Token = "0x6002060")]
    [Address(RVA = "0x189B0D0", Offset = "0x1899AD0", VA = "0x18189B0D0")]
    private bool WantThrowGrenade(int closeEnemies)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002060 token=0x6002060 RVA=0x189B0D0");
    }

    [Token(Token = "0x6002061")]
    [Address(RVA = "0x189B2D0", Offset = "0x1899CD0", VA = "0x18189B2D0", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002061 token=0x6002061 RVA=0x189B2D0");
    }

    [Token(Token = "0x6002062")]
    [Address(RVA = "0x189B480", Offset = "0x1899E80", VA = "0x18189B480", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002062 token=0x6002062 RVA=0x189B480");
    }

    [Token(Token = "0x6002063")]
    [Address(RVA = "0x189BA50", Offset = "0x189A450", VA = "0x18189BA50", Slot = "25")]
    protected override AICoreActionEnd EndDogFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002063 token=0x6002063 RVA=0x189BA50");
    }

    [Token(Token = "0x6002064")]
    [Address(RVA = "0x189BB40", Offset = "0x189A540", VA = "0x18189BB40", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002064 token=0x6002064 RVA=0x189BB40");
    }

    [Token(Token = "0x6002065")]
    [Address(RVA = "0x189BC40", Offset = "0x189A640", VA = "0x18189BC40", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002065 token=0x6002065 RVA=0x189BC40");
    }

    [Token(Token = "0x6002066")]
    [Address(RVA = "0x189BD10", Offset = "0x189A710", VA = "0x18189BD10", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002066 token=0x6002066 RVA=0x189BD10");
    }

    [Token(Token = "0x6002067")]
    [Address(RVA = "0x189BFE0", Offset = "0x189A9E0", VA = "0x18189BFE0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002067 token=0x6002067 RVA=0x189BFE0");
    }

    [Token(Token = "0x6002068")]
    [Address(RVA = "0x18984F0", Offset = "0x1896EF0", VA = "0x1818984F0", Slot = "48")]
    protected override AICoreActionEnd EndSuppressGrenade()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002068 token=0x6002068 RVA=0x18984F0");
    }

    [Token(Token = "0x6002069")]
    [Address(RVA = "0x189C2C0", Offset = "0x189ACC0", VA = "0x18189C2C0", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002069 token=0x6002069 RVA=0x189C2C0");
    }

    [Token(Token = "0x600206A")]
    [Address(RVA = "0x189C3B0", Offset = "0x189ADB0", VA = "0x18189C3B0", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600206A token=0x600206A RVA=0x189C3B0");
    }

    [Token(Token = "0x600206B")]
    [Address(RVA = "0x189C4A0", Offset = "0x189AEA0", VA = "0x18189C4A0", Slot = "51")]
    protected override AICoreActionEnd EndOneMeleeAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600206B token=0x600206B RVA=0x189C4A0");
    }

    [Token(Token = "0x600206C")]
    [Address(RVA = "0x189C5A0", Offset = "0x189AFA0", VA = "0x18189C5A0")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> AssaultMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600206C token=0x600206C RVA=0x189C5A0");
    }

    [Token(Token = "0x600206E")]
    [Address(RVA = "0x189CE30", Offset = "0x189B830", VA = "0x18189CE30")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> CloseDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600206E token=0x600206E RVA=0x189CE30");
    }

    [Token(Token = "0x600206F")]
    [Address(RVA = "0x189CF70", Offset = "0x189B970", VA = "0x18189CF70")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> MidDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600206F token=0x600206F RVA=0x189CF70");
    }

    [Token(Token = "0x6002070")]
    [Address(RVA = "0x189D4C0", Offset = "0x189BEC0", VA = "0x18189D4C0")]
    private BotLogicDecision RunZigZag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002070 token=0x6002070 RVA=0x189D4C0");
    }

    [Token(Token = "0x6002071")]
    [Address(RVA = "0x189D6E0", Offset = "0x189C0E0", VA = "0x18189D6E0")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> FarDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002071 token=0x6002071 RVA=0x189D6E0");
    }

    [Token(Token = "0x6002072")]
    [Address(RVA = "0x10B24A0", Offset = "0x10B0EA0", VA = "0x1810B24A0")]
    private BotLogicDecision RunIfCan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002072 token=0x6002072 RVA=0x10B24A0");
    }

    [Token(Token = "0x6002073")]
    [Address(RVA = "0x189DD90", Offset = "0x189C790", VA = "0x18189DD90")]
    private bool IsEnemiesSuppressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002073 token=0x6002073 RVA=0x189DD90");
    }

    [Token(Token = "0x6002074")]
    [Address(RVA = "0x189DF50", Offset = "0x189C950", VA = "0x18189DF50")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> Suppress(bool grenadePriority, BotLogicDecision doThisIfCant)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002074 token=0x6002074 RVA=0x189DF50");
    }

    [Token(Token = "0x6002075")]
    [Address(RVA = "0x189EB80", Offset = "0x189D580", VA = "0x18189EB80")]
    private bool HavePointCloseForSupress(ShootToPoint shootPos, float dist, out CustomNavigationPoint pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002075 token=0x6002075 RVA=0x189EB80");
    }

    [Token(Token = "0x6002076")]
    [Address(RVA = "0x189EE70", Offset = "0x189D870", VA = "0x18189EE70")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> FarestDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002076 token=0x6002076 RVA=0x189EE70");
    }

    [Token(Token = "0x6002077")]
    [Address(RVA = "0x189F1B0", Offset = "0x189DBB0", VA = "0x18189F1B0")]
    private bool WantSprintToNextCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002077 token=0x6002077 RVA=0x189F1B0");
    }

    [Token(Token = "0x6002078")]
    [Address(RVA = "0x189F430", Offset = "0x189DE30", VA = "0x18189F430")]
    private bool IsSuppressed(EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002078 token=0x6002078 RVA=0x189F430");
    }

    [Token(Token = "0x6002079")]
    [Address(RVA = "0x189F4C0", Offset = "0x189DEC0", VA = "0x18189F4C0")]
    private bool IsBadCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002079 token=0x6002079 RVA=0x189F4C0");
    }

    [Token(Token = "0x600207A")]
    [Address(RVA = "0x189F770", Offset = "0x189E170", VA = "0x18189F770")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> DefenceMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600207A token=0x600207A RVA=0x189F770");
    }

    [Token(Token = "0x600207B")]
    [Address(RVA = "0xF21D40", Offset = "0xF20740", VA = "0x180F21D40", Slot = "41")]
    protected override AICoreActionEnd EndSearch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600207B token=0x600207B RVA=0xF21D40");
    }

    [Token(Token = "0x600207C")]
    [Address(RVA = "0x189FCD0", Offset = "0x189E6D0", VA = "0x18189FCD0")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> ShootFromPlaceOrGo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600207C token=0x600207C RVA=0x189FCD0");
    }

    [Token(Token = "0x600207D")]
    [Address(RVA = "0x18A0170", Offset = "0x189EB70", VA = "0x1818A0170")]
    private new int CloseEnemiesCount(out bool anywayAttack, bool resetCache = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600207D token=0x600207D RVA=0x18A0170");
    }

    [Token(Token = "0x600207E")]
    [Address(RVA = "0x1898DF0", Offset = "0x18977F0", VA = "0x181898DF0")]
    private bool WantFinishPursuit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600207E token=0x600207E RVA=0x1898DF0");
    }

    [Token(Token = "0x600207F")]
    [Address(RVA = "0x18A0680", Offset = "0x189F080", VA = "0x1818A0680")]
    private bool WantSuppressEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600207F token=0x600207F RVA=0x18A0680");
    }
}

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

[Token(Token = "0x2000460")]
public class BossTagillaHelpsKillaLayer : BossTagillaAbstractLayer
{
    [Token(Token = "0x2000461")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass57_0
    {
        [Token(Token = "0x400173F")]
        [FieldOffset(Offset = "0x10")]
        public BossTagillaHelpsKillaLayer _003C_003E4__this;

        [Token(Token = "0x4001740")]
        [FieldOffset(Offset = "0x18")]
        public float d;

        [Token(Token = "0x4001741")]
        [FieldOffset(Offset = "0x20")]
        public CustomNavigationPoint p;

        [Token(Token = "0x4001742")]
        [FieldOffset(Offset = "0x28")]
        public bool v;

        [Token(Token = "0x60020D2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass57_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020D2 token=0x60020D2 RVA=0x6C2000");
        }

        [Token(Token = "0x60020D3")]
        [Address(RVA = "0x10B4300", Offset = "0x10B2D00", VA = "0x1810B4300")]
        internal void _003CHavePointCloseForSupress_003Eb__0(CustomNavigationPoint point)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020D3 token=0x60020D3 RVA=0x10B4300");
        }
    }

    [Token(Token = "0x4001723")]
    [FieldOffset(Offset = "0xB0")]
    private BotOwner _killa;

    [Token(Token = "0x4001724")]
    private const int DANGER_ENEMIES_AMOUNT = 3;

    [Token(Token = "0x4001725")]
    private const float SUPPRESSED_STATE_DURATION = 7f;

    [Token(Token = "0x4001726")]
    private const float ENEMY_PURSUIT_TIME = 20f;

    [Token(Token = "0x4001727")]
    [FieldOffset(Offset = "0xB8")]
    private bool _cachedMeleeAssaultDecision;

    [Token(Token = "0x4001728")]
    [FieldOffset(Offset = "0xBC")]
    private BossTagillaMainLayer.ETagillaBattleLogic _logic;

    [Token(Token = "0x4001729")]
    [FieldOffset(Offset = "0xC0")]
    private int _closeRuns;

    [Token(Token = "0x400172A")]
    [FieldOffset(Offset = "0xC8")]
    private CustomNavigationPoint _coverInMiddle;

    [Token(Token = "0x400172B")]
    [FieldOffset(Offset = "0xD0")]
    private new readonly List<EnemyInfo> _curentInfos;

    [Token(Token = "0x400172C")]
    [FieldOffset(Offset = "0xD8")]
    private bool _nextFindAnyway;

    [Token(Token = "0x400172D")]
    [FieldOffset(Offset = "0xDC")]
    private float _runCanCalcWay;

    [Token(Token = "0x400172E")]
    [FieldOffset(Offset = "0xE0")]
    private readonly BotDistCheck _botDistCheck;

    [Token(Token = "0x400172F")]
    [FieldOffset(Offset = "0xE8")]
    private readonly BotsConnections _connections;

    [Token(Token = "0x4001730")]
    [FieldOffset(Offset = "0xF0")]
    private float _lastMeleeAttackEndTime;

    [Token(Token = "0x4001731")]
    [FieldOffset(Offset = "0xF4")]
    private Vector3 _lastRunZigZagPos;

    [Token(Token = "0x4001732")]
    [FieldOffset(Offset = "0x100")]
    private float _cachedMeleeDistToEnemy;

    [Token(Token = "0x4001733")]
    [FieldOffset(Offset = "0x104")]
    private bool _meleeAssaultInProgress;

    [Token(Token = "0x4001734")]
    [FieldOffset(Offset = "0x108")]
    private float _pathToEnemyLength;

    [Token(Token = "0x4001735")]
    [FieldOffset(Offset = "0x10C")]
    private float _prevComputePathLengthTime;

    [Token(Token = "0x4001736")]
    [FieldOffset(Offset = "0x110")]
    private bool _lastAssaultRollResult;

    [Token(Token = "0x4001737")]
    [FieldOffset(Offset = "0x114")]
    private float _lastAssaultRollTime;

    [Token(Token = "0x4001738")]
    [FieldOffset(Offset = "0x118")]
    private float _lastSavageCallTime;

    [Token(Token = "0x4001739")]
    [FieldOffset(Offset = "0x11C")]
    private bool _savagesCalled;

    [Token(Token = "0x400173A")]
    [FieldOffset(Offset = "0x120")]
    private float _lastSuppressFireTime;

    [Token(Token = "0x400173B")]
    [FieldOffset(Offset = "0x124")]
    private int _cachedCloseEnemies;

    [Token(Token = "0x400173C")]
    [FieldOffset(Offset = "0x128")]
    private float _prevCloseEnemiesTimeCompute;

    [Token(Token = "0x400173D")]
    private const float CLOSE_ENEMIES_UPDATE_PERIOD = 3f;

    [Token(Token = "0x400173E")]
    [FieldOffset(Offset = "0x12C")]
    private bool _cachedAnywayAttack;

    [Token(Token = "0x1700057E")]
    private BotGlobalsBossSettings BossSettings
    {
        [Token(Token = "0x60020AC")]
        [Address(RVA = "0x18961E0", Offset = "0x1894BE0", VA = "0x1818961E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020AC token=0x60020AC RVA=0x18961E0"); }
    }

    [Token(Token = "0x60020AD")]
    [Address(RVA = "0x18A55E0", Offset = "0x18A3FE0", VA = "0x1818A55E0")]
    public BossTagillaHelpsKillaLayer(BotOwner bot, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020AD token=0x60020AD RVA=0x18A55E0");
    }

    [Token(Token = "0x60020AE")]
    [Address(RVA = "0x18A5790", Offset = "0x18A4190", VA = "0x1818A5790", Slot = "12")]
    public override string Name()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020AE token=0x60020AE RVA=0x18A5790");
    }

    [Token(Token = "0x60020AF")]
    [Address(RVA = "0x18A57D0", Offset = "0x18A41D0", VA = "0x1818A57D0")]
    private void CheckKilla()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020AF token=0x60020AF RVA=0x18A57D0");
    }

    [Token(Token = "0x60020B0")]
    [Address(RVA = "0x18A5A10", Offset = "0x18A4410", VA = "0x1818A5A10", Slot = "7")]
    public override bool ShallUseNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020B0 token=0x60020B0 RVA=0x18A5A10");
    }

    [Token(Token = "0x60020B1")]
    [Address(RVA = "0x18A5BD0", Offset = "0x18A45D0", VA = "0x1818A5BD0", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020B1 token=0x60020B1 RVA=0x18A5BD0");
    }

    [Token(Token = "0x60020B2")]
    [Address(RVA = "0x18A6190", Offset = "0x18A4B90", VA = "0x1818A6190")]
    public new AICoreActionResult<BotLogicDecision, CoreActionResultParams>? InFightLogic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020B2 token=0x60020B2 RVA=0x18A6190");
    }

    [Token(Token = "0x60020B3")]
    [Address(RVA = "0x18A67F0", Offset = "0x18A51F0", VA = "0x1818A67F0", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020B3 token=0x60020B3 RVA=0x18A67F0");
    }

    [Token(Token = "0x60020B4")]
    [Address(RVA = "0x18A70B0", Offset = "0x18A5AB0", VA = "0x1818A70B0")]
    private bool TryThrowAmbushGrenade(ThrowWeapType grenadeType, out AICoreActionResult<BotLogicDecision, CoreActionResultParams> decision)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020B4 token=0x60020B4 RVA=0x18A70B0");
    }

    [Token(Token = "0x60020B5")]
    [Address(RVA = "0x18A7370", Offset = "0x18A5D70", VA = "0x1818A7370")]
    private bool WantThrowGrenade(int closeEnemies)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020B5 token=0x60020B5 RVA=0x18A7370");
    }

    [Token(Token = "0x60020B6")]
    [Address(RVA = "0x18A7510", Offset = "0x18A5F10", VA = "0x1818A7510", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020B6 token=0x60020B6 RVA=0x18A7510");
    }

    [Token(Token = "0x60020B7")]
    [Address(RVA = "0x18A7730", Offset = "0x18A6130", VA = "0x1818A7730", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020B7 token=0x60020B7 RVA=0x18A7730");
    }

    [Token(Token = "0x60020B8")]
    [Address(RVA = "0x18A7CF0", Offset = "0x18A66F0", VA = "0x1818A7CF0", Slot = "25")]
    protected override AICoreActionEnd EndDogFight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020B8 token=0x60020B8 RVA=0x18A7CF0");
    }

    [Token(Token = "0x60020B9")]
    [Address(RVA = "0x18A7DE0", Offset = "0x18A67E0", VA = "0x1818A7DE0", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020B9 token=0x60020B9 RVA=0x18A7DE0");
    }

    [Token(Token = "0x60020BA")]
    [Address(RVA = "0x18A7F40", Offset = "0x18A6940", VA = "0x1818A7F40", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020BA token=0x60020BA RVA=0x18A7F40");
    }

    [Token(Token = "0x60020BB")]
    [Address(RVA = "0x18A8010", Offset = "0x18A6A10", VA = "0x1818A8010", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020BB token=0x60020BB RVA=0x18A8010");
    }

    [Token(Token = "0x60020BC")]
    [Address(RVA = "0x18A82E0", Offset = "0x18A6CE0", VA = "0x1818A82E0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020BC token=0x60020BC RVA=0x18A82E0");
    }

    [Token(Token = "0x60020BD")]
    [Address(RVA = "0x18A85A0", Offset = "0x18A6FA0", VA = "0x1818A85A0", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020BD token=0x60020BD RVA=0x18A85A0");
    }

    [Token(Token = "0x60020BE")]
    [Address(RVA = "0x18A8690", Offset = "0x18A7090", VA = "0x1818A8690", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020BE token=0x60020BE RVA=0x18A8690");
    }

    [Token(Token = "0x60020BF")]
    [Address(RVA = "0x18A8780", Offset = "0x18A7180", VA = "0x1818A8780", Slot = "51")]
    protected override AICoreActionEnd EndOneMeleeAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020BF token=0x60020BF RVA=0x18A8780");
    }

    [Token(Token = "0x60020C0")]
    [Address(RVA = "0x18A8880", Offset = "0x18A7280", VA = "0x1818A8880")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> AssaultMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020C0 token=0x60020C0 RVA=0x18A8880");
    }

    [Token(Token = "0x60020C1")]
    [Address(RVA = "0x18A9500", Offset = "0x18A7F00", VA = "0x1818A9500")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> CloseDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020C1 token=0x60020C1 RVA=0x18A9500");
    }

    [Token(Token = "0x60020C2")]
    [Address(RVA = "0x18A9640", Offset = "0x18A8040", VA = "0x1818A9640")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> MidDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020C2 token=0x60020C2 RVA=0x18A9640");
    }

    [Token(Token = "0x60020C3")]
    [Address(RVA = "0x18A9B20", Offset = "0x18A8520", VA = "0x1818A9B20")]
    private BotLogicDecision RunZigZag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020C3 token=0x60020C3 RVA=0x18A9B20");
    }

    [Token(Token = "0x60020C4")]
    [Address(RVA = "0x18A9CF0", Offset = "0x18A86F0", VA = "0x1818A9CF0")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> FarDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020C4 token=0x60020C4 RVA=0x18A9CF0");
    }

    [Token(Token = "0x60020C5")]
    [Address(RVA = "0x10B24A0", Offset = "0x10B0EA0", VA = "0x1810B24A0")]
    private BotLogicDecision RunIfCan()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020C5 token=0x60020C5 RVA=0x10B24A0");
    }

    [Token(Token = "0x60020C6")]
    [Address(RVA = "0x18AA2A0", Offset = "0x18A8CA0", VA = "0x1818AA2A0")]
    private bool IsEnemiesSuppressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020C6 token=0x60020C6 RVA=0x18AA2A0");
    }

    [Token(Token = "0x60020C7")]
    [Address(RVA = "0x18AA460", Offset = "0x18A8E60", VA = "0x1818AA460")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> Suppress(bool grenadePriority, BotLogicDecision doThisIfCant)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020C7 token=0x60020C7 RVA=0x18AA460");
    }

    [Token(Token = "0x60020C8")]
    [Address(RVA = "0x18AB060", Offset = "0x18A9A60", VA = "0x1818AB060")]
    private bool HavePointCloseForSupress(ShootToPoint shootPos, float dist, out CustomNavigationPoint pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020C8 token=0x60020C8 RVA=0x18AB060");
    }

    [Token(Token = "0x60020C9")]
    [Address(RVA = "0x18AB350", Offset = "0x18A9D50", VA = "0x1818AB350")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> FarestDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020C9 token=0x60020C9 RVA=0x18AB350");
    }

    [Token(Token = "0x60020CA")]
    [Address(RVA = "0x18AB5D0", Offset = "0x18A9FD0", VA = "0x1818AB5D0")]
    private bool WantSprintToNextCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020CA token=0x60020CA RVA=0x18AB5D0");
    }

    [Token(Token = "0x60020CB")]
    [Address(RVA = "0x18AB850", Offset = "0x18AA250", VA = "0x1818AB850")]
    private bool IsSuppressed(EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020CB token=0x60020CB RVA=0x18AB850");
    }

    [Token(Token = "0x60020CC")]
    [Address(RVA = "0x18AB8E0", Offset = "0x18AA2E0", VA = "0x1818AB8E0")]
    private bool IsBadCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020CC token=0x60020CC RVA=0x18AB8E0");
    }

    [Token(Token = "0x60020CD")]
    [Address(RVA = "0x18ABB90", Offset = "0x18AA590", VA = "0x1818ABB90")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> DefenceMode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020CD token=0x60020CD RVA=0x18ABB90");
    }

    [Token(Token = "0x60020CE")]
    [Address(RVA = "0x18AC0D0", Offset = "0x18AAAD0", VA = "0x1818AC0D0")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> ShootFromPlaceOrGo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020CE token=0x60020CE RVA=0x18AC0D0");
    }

    [Token(Token = "0x60020CF")]
    [Address(RVA = "0x18AC590", Offset = "0x18AAF90", VA = "0x1818AC590")]
    private new int CloseEnemiesCount(out bool anywayAttack, bool resetCache = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020CF token=0x60020CF RVA=0x18AC590");
    }

    [Token(Token = "0x60020D0")]
    [Address(RVA = "0x1898DF0", Offset = "0x18977F0", VA = "0x181898DF0")]
    private bool WantFinishPursuit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020D0 token=0x60020D0 RVA=0x1898DF0");
    }

    [Token(Token = "0x60020D1")]
    [Address(RVA = "0x18ACAA0", Offset = "0x18AB4A0", VA = "0x1818ACAA0")]
    private bool WantSuppressEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060020D1 token=0x60020D1 RVA=0x18ACAA0");
    }
}

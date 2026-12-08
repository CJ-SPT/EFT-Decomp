// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Token(Token = "0x200041A")]
public abstract class FightKojaniyAbstractLayer : BaseAbstractKojaniyLayer
{
    [Token(Token = "0x400151F")]
    private const float HOLD_IN_COVER_TIME = 6f;

    [Token(Token = "0x4001520")]
    private const float IS_ENEMY_CLOSE_TO_LOOT_SQRT = 10000f;

    [Token(Token = "0x4001521")]
    private const float MAX_ATTACK_MOVING_TIME = 9f;

    [Token(Token = "0x4001522")]
    private const float RUN_TO_ENEMY_DELTA = 10f;

    [Token(Token = "0x4001523")]
    private const float RUN_TO_ENEMY_DELTA_MINOR = 2f;

    [Token(Token = "0x4001524")]
    private const float waitIfHaveNoCover = 2f;

    [Token(Token = "0x4001525")]
    [FieldOffset(Offset = "0xB8")]
    public bool _haveGoodCover;

    [Token(Token = "0x4001526")]
    [FieldOffset(Offset = "0xB9")]
    public bool IAmReady;

    [Token(Token = "0x4001527")]
    [FieldOffset(Offset = "0xBA")]
    public bool IsCurPosGood;

    [Token(Token = "0x4001528")]
    [FieldOffset(Offset = "0xBC")]
    protected float _firstApperaTime;

    [Token(Token = "0x4001529")]
    [FieldOffset(Offset = "0xC0")]
    private Vector3 _corePosition;

    [Token(Token = "0x400152A")]
    [FieldOffset(Offset = "0xCC")]
    private float _lastRecalcOnStrikeCovers;

    [Token(Token = "0x400152B")]
    [FieldOffset(Offset = "0xD0")]
    private float _nextCheckPosIsOk;

    [Token(Token = "0x400152C")]
    [FieldOffset(Offset = "0xD4")]
    private float _nextLayTimeCheck;

    [Token(Token = "0x6001D1F")]
    [Address(RVA = "0xF206C0", Offset = "0xF1F0C0", VA = "0x180F206C0")]
    protected FightKojaniyAbstractLayer([NotNull] BotOwner owner, int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D1F token=0x6001D1F RVA=0xF206C0");
    }

    [Token(Token = "0x6001D20")]
    [Address(RVA = "0x13F0DB0", Offset = "0x13EF7B0", VA = "0x1813F0DB0", Slot = "114")]
    public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D20 token=0x6001D20 RVA=0x13F0DB0");
    }

    [Token(Token = "0x6001D21")]
    [Address(RVA = "0x13F0F00", Offset = "0x13EF900", VA = "0x1813F0F00", Slot = "5")]
    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D21 token=0x6001D21 RVA=0x13F0F00");
    }

    [Token(Token = "0x6001D22")]
    [Address(RVA = "0x13F1550", Offset = "0x13EFF50", VA = "0x1813F1550", Slot = "10")]
    protected override void OnActivate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D22 token=0x6001D22 RVA=0x13F1550");
    }

    [Token(Token = "0x6001D23")]
    [Address(RVA = "0x13F1590", Offset = "0x13EFF90", VA = "0x1813F1590")]
    public bool IsCoverGoodForRun([CanBeNull] CustomNavigationPoint targetCustomNavigPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D23 token=0x6001D23 RVA=0x13F1590");
    }

    [Token(Token = "0x6001D24")]
    [Address(RVA = "0x13F15B0", Offset = "0x13EFFB0", VA = "0x1813F15B0")]
    public void SetCorePosition(Vector3 corePos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D24 token=0x6001D24 RVA=0x13F15B0");
    }

    [Token(Token = "0x6001D25")]
    [Address(RVA = "0x13F15D0", Offset = "0x13EFFD0", VA = "0x1813F15D0", Slot = "42")]
    protected override AICoreActionEnd EndShootFromCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D25 token=0x6001D25 RVA=0x13F15D0");
    }

    [Token(Token = "0x6001D26")]
    protected abstract Vector3 GetTargetToLook();

    [Token(Token = "0x6001D27")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "116")]
    protected override bool CanSearchEnemy()
    {
        // Reimplemented token=0x06001D27 nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x6001D28")]
    [Address(RVA = "0x13F1780", Offset = "0x13F0180", VA = "0x1813F1780", Slot = "45")]
    protected override AICoreActionEnd EndShootFromPlace()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D28 token=0x6001D28 RVA=0x13F1780");
    }

    [Token(Token = "0x6001D29")]
    [Address(RVA = "0x13F1980", Offset = "0x13F0380", VA = "0x1813F1980", Slot = "47")]
    protected override AICoreActionEnd EndRunToCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D29 token=0x6001D29 RVA=0x13F1980");
    }

    [Token(Token = "0x6001D2A")]
    [Address(RVA = "0x13F1BD0", Offset = "0x13F05D0", VA = "0x1813F1BD0", Slot = "81")]
    protected override AICoreActionEnd EndHoldPosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D2A token=0x6001D2A RVA=0x13F1BD0");
    }

    [Token(Token = "0x6001D2B")]
    [Address(RVA = "0x13F1E70", Offset = "0x13F0870", VA = "0x1813F1E70", Slot = "40")]
    protected override AICoreActionEnd EndLayNode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D2B token=0x6001D2B RVA=0x13F1E70");
    }

    [Token(Token = "0x6001D2C")]
    [Address(RVA = "0x13F20A0", Offset = "0x13F0AA0", VA = "0x1813F20A0", Slot = "32")]
    protected override AICoreActionEnd EndGoToCoverPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D2C token=0x6001D2C RVA=0x13F20A0");
    }

    [Token(Token = "0x6001D2D")]
    [Address(RVA = "0x13F21F0", Offset = "0x13F0BF0", VA = "0x1813F21F0", Slot = "29")]
    protected override AICoreActionEnd EndRunToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D2D token=0x6001D2D RVA=0x13F21F0");
    }

    [Token(Token = "0x6001D2E")]
    [Address(RVA = "0x13F2430", Offset = "0x13F0E30", VA = "0x1813F2430", Slot = "79")]
    protected override AICoreActionEnd EndGoToEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D2E token=0x6001D2E RVA=0x13F2430");
    }

    [Token(Token = "0x6001D2F")]
    protected abstract bool IsEverybodyRun();

    [Token(Token = "0x6001D30")]
    [Address(RVA = "0x13F26A0", Offset = "0x13F10A0", VA = "0x1813F26A0", Slot = "46")]
    protected override AICoreActionEnd EndAttackMoving()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D30 token=0x6001D30 RVA=0x13F26A0");
    }

    [Token(Token = "0x6001D31")]
    [Address(RVA = "0x13F28F0", Offset = "0x13F12F0", VA = "0x1813F28F0")]
    private bool WaitInCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D31 token=0x6001D31 RVA=0x13F28F0");
    }

    [Token(Token = "0x6001D32")]
    [Address(RVA = "0x13F2990", Offset = "0x13F1390", VA = "0x1813F2990")]
    private ShootToPoint ShootToPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D32 token=0x6001D32 RVA=0x13F2990");
    }

    [Token(Token = "0x6001D33")]
    [Address(RVA = "0x13F2B70", Offset = "0x13F1570", VA = "0x1813F2B70")]
    private void IsPositionOk()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D33 token=0x6001D33 RVA=0x13F2B70");
    }

    [Token(Token = "0x6001D34")]
    [Address(RVA = "0x13F2DD0", Offset = "0x13F17D0", VA = "0x1813F2DD0")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> FewEnemiesAttackLogic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D34 token=0x6001D34 RVA=0x13F2DD0");
    }

    [Token(Token = "0x6001D35")]
    [Address(RVA = "0x13F3450", Offset = "0x13F1E50", VA = "0x1813F3450")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> ManyEnemiesAttackLogic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D35 token=0x6001D35 RVA=0x13F3450");
    }

    [Token(Token = "0x6001D36")]
    [Address(RVA = "0x13F3680", Offset = "0x13F2080", VA = "0x1813F3680")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> AttackLogic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D36 token=0x6001D36 RVA=0x13F3680");
    }

    [Token(Token = "0x6001D37")]
    [Address(RVA = "0x13F3710", Offset = "0x13F2110", VA = "0x1813F3710")]
    private void CheckCurrentCover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D37 token=0x6001D37 RVA=0x13F3710");
    }

    [Token(Token = "0x6001D38")]
    [Address(RVA = "0x13F3B30", Offset = "0x13F2530", VA = "0x1813F3B30")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> RunIfCantShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D38 token=0x6001D38 RVA=0x13F3B30");
    }

    [Token(Token = "0x6001D39")]
    [Address(RVA = "0x13F4070", Offset = "0x13F2A70", VA = "0x1813F4070")]
    private bool IsEnemyCloseToLoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D39 token=0x6001D39 RVA=0x13F4070");
    }

    [Token(Token = "0x6001D3A")]
    [Address(RVA = "0x13F4170", Offset = "0x13F2B70", VA = "0x1813F4170")]
    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> RunOrStrike(string info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D3A token=0x6001D3A RVA=0x13F4170");
    }

    [Token(Token = "0x6001D3B")]
    [Address(RVA = "0x13F4280", Offset = "0x13F2C80", VA = "0x1813F4280")]
    private BotLogicDecision ShootFromPlaceOrLay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D3B token=0x6001D3B RVA=0x13F4280");
    }

    [Token(Token = "0x6001D3C")]
    [Address(RVA = "0x13F4310", Offset = "0x13F2D10", VA = "0x1813F4310")]
    [CompilerGenerated]
    private void _003CIsPositionOk_003Eb__34_0(CustomNavigationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001D3C token=0x6001D3C RVA=0x13F4310");
    }
}

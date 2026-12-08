// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.Ballistics;
using Il2CppDummyDll;

[Token(Token = "0x20004E7")]
public class ZryachiyEnemyInfo : EnemyInfo
{
    [Token(Token = "0x4001B12")]
    private const float ANY_ATTACK_AFTER_COME_SEC = 12f;

    [Token(Token = "0x4001B13")]
    [FieldOffset(Offset = "0x118")]
    public bool CloseZone;

    [Token(Token = "0x4001B14")]
    [FieldOffset(Offset = "0x120")]
    private readonly HashSet<AIPlaceInfoLogicZryachiy> _current;

    [Token(Token = "0x4001B15")]
    [FieldOffset(Offset = "0x128")]
    private bool _isPermanentVision;

    [Token(Token = "0x4001B16")]
    [FieldOffset(Offset = "0x129")]
    private bool _getHitFromThis;

    [Token(Token = "0x4001B17")]
    [FieldOffset(Offset = "0x12C")]
    private float _firstTimeComeToAttack;

    [Token(Token = "0x4001B18")]
    [FieldOffset(Offset = "0x130")]
    private bool _firstTimeComeToAttackSetted;

    [Token(Token = "0x4001B19")]
    [FieldOffset(Offset = "0x131")]
    private bool _attackPossible;

    [Token(Token = "0x4001B1A")]
    [FieldOffset(Offset = "0x134")]
    private float _comeToAttackPossible;

    [Token(Token = "0x170005C5")]
    public override bool CanShoot
    {
        [Token(Token = "0x600246A")]
        [Address(RVA = "0x1AA5F40", Offset = "0x1AA4940", VA = "0x181AA5F40", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600246A token=0x600246A RVA=0x1AA5F40"); }
    }

    [Token(Token = "0x170005C6")]
    public override bool IsVisible
    {
        [Token(Token = "0x600246B")]
        [Address(RVA = "0x1AA5F60", Offset = "0x1AA4960", VA = "0x181AA5F60", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600246B token=0x600246B RVA=0x1AA5F60"); }
    }

    [Token(Token = "0x170005C7")]
    public override EEnemyPartVisibleType VisibleType
    {
        [Token(Token = "0x600246C")]
        [Address(RVA = "0x1AA5F80", Offset = "0x1AA4980", VA = "0x181AA5F80", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600246C token=0x600246C RVA=0x1AA5F80"); }
    }

    [Token(Token = "0x170005C8")]
    protected override bool CheckPartCanShootOnlyIfVisible
    {
        [Token(Token = "0x600246D")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600246D nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170005C9")]
    private bool IsTraceLog
    {
        [Token(Token = "0x6002476")]
        [Address(RVA = "0x1A92220", Offset = "0x1A90C20", VA = "0x181A92220")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002476 token=0x6002476 RVA=0x1A92220"); }
    }

    [Token(Token = "0x600246E")]
    [Address(RVA = "0x1AA5FA0", Offset = "0x1AA49A0", VA = "0x181AA5FA0")]
    public ZryachiyEnemyInfo(BotsGroup botsGroup, IPlayer enemy, BotOwner owner, BotGroupEnemyInfo groupInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600246E token=0x600246E RVA=0x1AA5FA0");
    }

    [Token(Token = "0x600246F")]
    [Address(RVA = "0x1AA6270", Offset = "0x1AA4C70", VA = "0x181AA6270")]
    private void StartCheckPlaces()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600246F token=0x600246F RVA=0x1AA6270");
    }

    [Token(Token = "0x6002470")]
    [Address(RVA = "0x1AA67C0", Offset = "0x1AA51C0", VA = "0x181AA67C0")]
    public bool CanShootCauseTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002470 token=0x6002470 RVA=0x1AA67C0");
    }

    [Token(Token = "0x6002471")]
    [Address(RVA = "0x1AA6830", Offset = "0x1AA5230", VA = "0x181AA6830")]
    private void OnGetHit(DamageInfo arg1, EBodyPart arg2, float arg3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002471 token=0x6002471 RVA=0x1AA6830");
    }

    [Token(Token = "0x6002472")]
    [Address(RVA = "0x1AA6D40", Offset = "0x1AA5740", VA = "0x181AA6D40")]
    private void MarkEnemy(IBotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002472 token=0x6002472 RVA=0x1AA6D40");
    }

    [Token(Token = "0x6002473")]
    [Address(RVA = "0x1AA6FB0", Offset = "0x1AA59B0", VA = "0x181AA6FB0", Slot = "8")]
    public override string GetDebugInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002473 token=0x6002473 RVA=0x1AA6FB0");
    }

    [Token(Token = "0x6002474")]
    [Address(RVA = "0x1AA73C0", Offset = "0x1AA5DC0", VA = "0x181AA73C0")]
    private void OnLeavePlace(AIPlaceInfo place)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002474 token=0x6002474 RVA=0x1AA73C0");
    }

    [Token(Token = "0x6002475")]
    [Address(RVA = "0x1AA75C0", Offset = "0x1AA5FC0", VA = "0x181AA75C0")]
    private void OnComeToPlace(AIPlaceInfo place)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002475 token=0x6002475 RVA=0x1AA75C0");
    }

    [Token(Token = "0x6002477")]
    [Address(RVA = "0x1AA7800", Offset = "0x1AA6200", VA = "0x181AA7800")]
    private void RecheckSet(HashSet<AIPlaceInfoLogicZryachiy> current)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002477 token=0x6002477 RVA=0x1AA7800");
    }

    [Token(Token = "0x6002478")]
    [Address(RVA = "0x1AA8150", Offset = "0x1AA6B50", VA = "0x181AA8150", Slot = "9")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002478 token=0x6002478 RVA=0x1AA8150");
    }

    [Token(Token = "0x6002479")]
    [Address(RVA = "0x1AA8310", Offset = "0x1AA6D10", VA = "0x181AA8310")]
    public bool SpendedAtAttackZone(float period)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002479 token=0x6002479 RVA=0x1AA8310");
    }

    [Token(Token = "0x600247A")]
    [Address(RVA = "0x1AA8390", Offset = "0x1AA6D90", VA = "0x181AA8390")]
    public void SetGetHitFrom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600247A token=0x600247A RVA=0x1AA8390");
    }
}

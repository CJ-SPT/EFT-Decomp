// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000352")]
public class BotMeleeAssaultData : BotData
{
    [Token(Token = "0x4001162")]
    private const float COMPUTE_PATH_LENGTH_PERIOD = 0.35f;

    [Token(Token = "0x4001163")]
    private const float KNIFE_ATTACK_PERIOD = 0.1f;

    [Token(Token = "0x4001164")]
    [FieldOffset(Offset = "0x18")]
    protected AICoreActionEnd BaseFalseEndLogic;

    [Token(Token = "0x4001165")]
    [FieldOffset(Offset = "0x28")]
    private float _prevComputePathLengthTime;

    [Token(Token = "0x4001166")]
    [FieldOffset(Offset = "0x2C")]
    private float _pathToEnemyLength;

    [Token(Token = "0x4001167")]
    [FieldOffset(Offset = "0x30")]
    private float _lastMeleeAttackCheckTime;

    [Token(Token = "0x4001168")]
    [FieldOffset(Offset = "0x34")]
    private bool _meleeAssaultInProgress;

    [Token(Token = "0x4001169")]
    [FieldOffset(Offset = "0x38")]
    private float _cachedMeleeDistToEnemy;

    [Token(Token = "0x400116A")]
    [FieldOffset(Offset = "0x3C")]
    private bool _cachedMeleeAssaultDecision;

    [Token(Token = "0x400116B")]
    [FieldOffset(Offset = "0x40")]
    private float _lastMeleeAttackEndTime;

    [Token(Token = "0x400116C")]
    [FieldOffset(Offset = "0x44")]
    private float _lastAssaultRollTime;

    [Token(Token = "0x400116D")]
    [FieldOffset(Offset = "0x48")]
    private bool _lastAssaultRollResult;

    [Token(Token = "0x400116E")]
    [FieldOffset(Offset = "0x49")]
    private bool _cachePeriodForceRnd;

    [Token(Token = "0x400116F")]
    [FieldOffset(Offset = "0x50")]
    private AIPeriodAction _forceChecker;

    [Token(Token = "0x170004E1")]
    private BotGlobalsBossSettings BossSettings
    {
        [Token(Token = "0x600158B")]
        [Address(RVA = "0xA6D160", Offset = "0xA6BB60", VA = "0x180A6D160")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600158B token=0x600158B RVA=0xA6D160"); }
    }

    [Token(Token = "0x600158A")]
    [Address(RVA = "0xA6D100", Offset = "0xA6BB00", VA = "0x180A6D100")]
    public static BotMeleeAssaultData Create(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600158A token=0x600158A RVA=0xA6D100");
    }

    [Token(Token = "0x600158C")]
    [Address(RVA = "0xA6D190", Offset = "0xA6BB90", VA = "0x180A6D190")]
    public BotMeleeAssaultData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600158C token=0x600158C RVA=0xA6D190");
    }

    [Token(Token = "0x600158D")]
    [Address(RVA = "0xA6D340", Offset = "0xA6BD40", VA = "0x180A6D340")]
    public BotLogicDecision DoMeleeAssault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600158D token=0x600158D RVA=0xA6D340");
    }

    [Token(Token = "0x600158E")]
    [Address(RVA = "0xA6D390", Offset = "0xA6BD90", VA = "0x180A6D390")]
    public BotLogicDecision DoSimpleAssault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600158E token=0x600158E RVA=0xA6D390");
    }

    [Token(Token = "0x600158F")]
    [Address(RVA = "0xA6D3D0", Offset = "0xA6BDD0", VA = "0x180A6D3D0")]
    public float PathToEnemyLengthByNavMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600158F token=0x600158F RVA=0xA6D3D0");
    }

    [Token(Token = "0x6001590")]
    [Address(RVA = "0xA6D5A0", Offset = "0xA6BFA0", VA = "0x180A6D5A0")]
    public AICoreActionResult<BotLogicDecision, CoreActionResultParams> AttackOrHoldOrShoot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001590 token=0x6001590 RVA=0xA6D5A0");
    }

    [Token(Token = "0x6001591")]
    [Address(RVA = "0xA6D6F0", Offset = "0xA6C0F0", VA = "0x180A6D6F0")]
    public bool WantMeleeAssault(bool cachedDecision = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001591 token=0x6001591 RVA=0xA6D6F0");
    }

    [Token(Token = "0x6001592")]
    [Address(RVA = "0xA6D770", Offset = "0xA6C170", VA = "0x180A6D770")]
    private void PeriodForceRnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001592 token=0x6001592 RVA=0xA6D770");
    }

    [Token(Token = "0x6001593")]
    [Address(RVA = "0xA6D800", Offset = "0xA6C200", VA = "0x180A6D800")]
    private bool WantMeleeAssaultInner(bool cachedDecision = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001593 token=0x6001593 RVA=0xA6D800");
    }

    [Token(Token = "0x6001594")]
    [Address(RVA = "0xA6E080", Offset = "0xA6CA80", VA = "0x180A6E080")]
    private bool IsEnemyLookToAnotherDir(EnemyInfo enemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001594 token=0x6001594 RVA=0xA6E080");
    }

    [Token(Token = "0x6001595")]
    [Address(RVA = "0xA6E120", Offset = "0xA6CB20", VA = "0x180A6E120")]
    private bool LastShootEnemyPeriod(Player enemyPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001595 token=0x6001595 RVA=0xA6E120");
    }

    [Token(Token = "0x6001596")]
    [Address(RVA = "0xA6E240", Offset = "0xA6CC40", VA = "0x180A6E240")]
    public void SetLastStartAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001596 token=0x6001596 RVA=0xA6E240");
    }

    [Token(Token = "0x6001597")]
    [Address(RVA = "0xA6E2A0", Offset = "0xA6CCA0", VA = "0x180A6E2A0")]
    private void ResetStatus()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001597 token=0x6001597 RVA=0xA6E2A0");
    }

    [Token(Token = "0x6001598")]
    [Address(RVA = "0xA6E300", Offset = "0xA6CD00", VA = "0x180A6E300")]
    public AICoreActionEnd EndOneMeleeAttack()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001598 token=0x6001598 RVA=0xA6E300");
    }

    [Token(Token = "0x6001599")]
    [Address(RVA = "0xA6EB00", Offset = "0xA6D500", VA = "0x180A6EB00")]
    private bool MeleeAttackPeriodExpired()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001599 token=0x6001599 RVA=0xA6EB00");
    }

    [Token(Token = "0x600159A")]
    [Address(RVA = "0xA6EB90", Offset = "0xA6D590", VA = "0x180A6EB90")]
    private bool EnemyCloseEnoughToMeleeAssault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600159A token=0x600159A RVA=0xA6EB90");
    }

    [Token(Token = "0x600159B")]
    [Address(RVA = "0xA6EE30", Offset = "0xA6D830", VA = "0x180A6EE30")]
    private bool EnemyCloseEnoughToForcedMeleeAssault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600159B token=0x600159B RVA=0xA6EE30");
    }

    [Token(Token = "0x600159C")]
    [Address(RVA = "0xA6EFE0", Offset = "0xA6D9E0", VA = "0x180A6EFE0")]
    public bool EnemySprintingNow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600159C token=0x600159C RVA=0xA6EFE0");
    }
}

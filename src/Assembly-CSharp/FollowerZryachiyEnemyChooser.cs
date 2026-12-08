// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Text;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x20004E2")]
public class FollowerZryachiyEnemyChooser : BotEnemyChooser
{
    [Token(Token = "0x4001B08")]
    public const float PERIOD_OF_BOSS_ATTACK_TO_START_FIGHT = 15f;

    [Token(Token = "0x4001B09")]
    [FieldOffset(Offset = "0x28")]
    private readonly HashSet<int> _ignoreId;

    [Token(Token = "0x4001B0A")]
    [FieldOffset(Offset = "0x30")]
    private StringBuilder _loggerBuilder;

    [Token(Token = "0x4001B0B")]
    [FieldOffset(Offset = "0x38")]
    private int _oldHash;

    [Token(Token = "0x6002459")]
    [Address(RVA = "0x1AA3520", Offset = "0x1AA1F20", VA = "0x181AA3520")]
    public FollowerZryachiyEnemyChooser([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002459 token=0x6002459 RVA=0x1AA3520");
    }

    [Token(Token = "0x600245A")]
    [Address(RVA = "0x1AA3640", Offset = "0x1AA2040", VA = "0x181AA3640", Slot = "4")]
    public override EnemyInfo FindDangerEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600245A token=0x600245A RVA=0x1AA3640");
    }

    [Token(Token = "0x600245B")]
    [Address(RVA = "0x1AA41F0", Offset = "0x1AA2BF0", VA = "0x181AA41F0", Slot = "6")]
    protected override float CalcWeight(float dist, EnemyInfo enemyInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600245B token=0x600245B RVA=0x1AA41F0");
    }

    [Token(Token = "0x600245C")]
    [Address(RVA = "0x1AA4260", Offset = "0x1AA2C60", VA = "0x181AA4260")]
    private bool SpendEnought(EnemyInfo info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600245C token=0x600245C RVA=0x1AA4260");
    }

    [Token(Token = "0x600245D")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680")]
    private bool EnemiesMoreThan3()
    {
        // Reimplemented token=0x0600245D nativeRVA=0x6C3680.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return false;
    }

    [Token(Token = "0x600245E")]
    [Address(RVA = "0x1AA4410", Offset = "0x1AA2E10", VA = "0x181AA4410")]
    private void TryAddToIgnore(EnemyInfo bossEnemyInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600245E token=0x600245E RVA=0x1AA4410");
    }

    [Token(Token = "0x600245F")]
    [Address(RVA = "0x1AA4680", Offset = "0x1AA3080", VA = "0x181AA4680")]
    private void SubIgnore(EnemyInfo bossEnemyInfo, IPlayer person)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600245F token=0x600245F RVA=0x1AA4680");
    }
}

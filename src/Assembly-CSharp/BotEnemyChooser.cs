// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Text;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x20004DE")]
public class BotEnemyChooser : BotData
{
    [Token(Token = "0x4001AC9")]
    [FieldOffset(Offset = "0x18")]
    private StringBuilder _loggerBuilder;

    [Token(Token = "0x4001ACA")]
    [FieldOffset(Offset = "0x20")]
    private int _oldHashBetterLog;

    [Token(Token = "0x4001ACB")]
    [FieldOffset(Offset = "0x24")]
    private int _oldHashPrepareLog;

    [Token(Token = "0x60023E9")]
    [Address(RVA = "0x1A98A80", Offset = "0x1A97480", VA = "0x181A98A80")]
    public static BotEnemyChooser Create(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023E9 token=0x60023E9 RVA=0x1A98A80");
    }

    [Token(Token = "0x60023EA")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    protected BotEnemyChooser([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023EA token=0x60023EA RVA=0x700780");
    }

    [Token(Token = "0x60023EB")]
    [Address(RVA = "0x1A992F0", Offset = "0x1A97CF0", VA = "0x181A992F0", Slot = "4")]
    [CanBeNull]
    public virtual EnemyInfo FindDangerEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023EB token=0x60023EB RVA=0x1A992F0");
    }

    [Token(Token = "0x60023EC")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
    public virtual void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023EC token=0x60023EC RVA=0x6C2000");
    }

    [Token(Token = "0x60023ED")]
    [Address(RVA = "0x1A99AE0", Offset = "0x1A984E0", VA = "0x181A99AE0")]
    protected EnemyInfo BetterEnemy(List<EnemyInfo> enemiesInfos, bool isLogging)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023ED token=0x60023ED RVA=0x1A99AE0");
    }

    [Token(Token = "0x60023EE")]
    [Address(RVA = "0x1A9A2C0", Offset = "0x1A98CC0", VA = "0x181A9A2C0", Slot = "6")]
    protected virtual float CalcWeight(float dist, EnemyInfo enemyInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023EE token=0x60023EE RVA=0x1A9A2C0");
    }

    [Token(Token = "0x60023EF")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public virtual void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060023EF token=0x60023EF RVA=0x6C2000");
    }
}

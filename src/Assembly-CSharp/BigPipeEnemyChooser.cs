// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x20004E9")]
public class BigPipeEnemyChooser : BotEnemyChooser
{
    [Token(Token = "0x4001B1D")]
    [FieldOffset(Offset = "0x28")]
    private EnemyInfo _lastChoose;

    [Token(Token = "0x4001B1E")]
    [FieldOffset(Offset = "0x30")]
    private BigPipeBotWeaponSelector _bigPipeBotWeaponSelector;

    [Token(Token = "0x4001B1F")]
    [FieldOffset(Offset = "0x38")]
    private bool _isInited;

    [Token(Token = "0x4001B20")]
    [FieldOffset(Offset = "0x3C")]
    private float _nextPeriodRefresh;

    [Token(Token = "0x600247F")]
    [Address(RVA = "0x1AA8C00", Offset = "0x1AA7600", VA = "0x181AA8C00")]
    public BigPipeEnemyChooser([NotNull] BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600247F token=0x600247F RVA=0x1AA8C00");
    }

    [Token(Token = "0x6002480")]
    [Address(RVA = "0x1AA8CF0", Offset = "0x1AA76F0", VA = "0x181AA8CF0", Slot = "4")]
    public override EnemyInfo FindDangerEnemy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002480 token=0x6002480 RVA=0x1AA8CF0");
    }

    [Token(Token = "0x6002481")]
    [Address(RVA = "0x1AA8D60", Offset = "0x1AA7760", VA = "0x181AA8D60", Slot = "6")]
    protected override float CalcWeight(float dist, EnemyInfo enemyInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002481 token=0x6002481 RVA=0x1AA8D60");
    }

    [Token(Token = "0x6002482")]
    [Address(RVA = "0x1AA8DD0", Offset = "0x1AA77D0", VA = "0x181AA8DD0")]
    private void OnBotStateChange(EBotState obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002482 token=0x6002482 RVA=0x1AA8DD0");
    }

    [Token(Token = "0x6002483")]
    [Address(RVA = "0x1AA8F40", Offset = "0x1AA7940", VA = "0x181AA8F40")]
    private void OnTriggerPressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002483 token=0x6002483 RVA=0x1AA8F40");
    }

    [Token(Token = "0x6002484")]
    [Address(RVA = "0x1AA8F40", Offset = "0x1AA7940", VA = "0x181AA8F40")]
    private void PeriodRefresh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002484 token=0x6002484 RVA=0x1AA8F40");
    }

    [Token(Token = "0x6002485")]
    [Address(RVA = "0x1AA9020", Offset = "0x1AA7A20", VA = "0x181AA9020", Slot = "7")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002485 token=0x6002485 RVA=0x1AA9020");
    }
}

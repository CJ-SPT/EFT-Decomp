// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20004B8")]
public class FollowerKolontayAssaultStrategy : BaseBrain
{
    [Token(Token = "0x40019A5")]
    private const int ENEMY_LOGIC_ROLE = 1;

    [Token(Token = "0x40019A6")]
    private const int PATROL_LOGIC = 2;

    [Token(Token = "0x40019A7")]
    private const int TARGET_LOGIC = 3;

    [Token(Token = "0x40019A8")]
    private const int GRENADE_DANGER = 5;

    [Token(Token = "0x40019A9")]
    private const int ENEMY_LOGIC_SIMPLE = 7;

    [Token(Token = "0x40019AA")]
    private const int WARNS_LAYER = 8;

    [Token(Token = "0x40019AB")]
    private const int PATROL_REQUEST = 9;

    [Token(Token = "0x40019AC")]
    private const int FIGHT_REQUEST = 10;

    [Token(Token = "0x40019AD")]
    private const int ENEMY_NOT_MY_HOUSE = 11;

    [Token(Token = "0x40019AE")]
    private const int MALFUNCTION_LAYER = 12;

    [Token(Token = "0x40019AF")]
    private const int ENEMY_LOGIC_ROLE2 = 13;

    [Token(Token = "0x40019B0")]
    private const int PATROL_FOLLOWER_LOGIC = 22;

    [Token(Token = "0x40019B1")]
    private const int TARGET_LOGIC_SIMPLE = 43;

    [Token(Token = "0x40019B2")]
    [FieldOffset(Offset = "0x58")]
    private float _nextPossibleChangeTactics;

    [Token(Token = "0x40019B3")]
    [FieldOffset(Offset = "0x60")]
    private readonly KolontayForceAttackLayer _roleForceAttack;

    [Token(Token = "0x40019B4")]
    [FieldOffset(Offset = "0x68")]
    private readonly KolontayAssaultProtectLayer _roleProtect;

    [Token(Token = "0x40019B5")]
    [FieldOffset(Offset = "0x70")]
    private readonly BossFinder<BossKolontay> _bossLogic;

    [Token(Token = "0x6002303")]
    [Address(RVA = "0x1A81BF0", Offset = "0x1A805F0", VA = "0x181A81BF0")]
    public FollowerKolontayAssaultStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002303 token=0x6002303 RVA=0x1A81BF0");
    }

    [Token(Token = "0x6002304")]
    [Address(RVA = "0x1A82310", Offset = "0x1A80D10", VA = "0x181A82310", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002304 token=0x6002304 RVA=0x1A82310");
    }

    [Token(Token = "0x6002305")]
    [Address(RVA = "0x1A82350", Offset = "0x1A80D50", VA = "0x181A82350", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002305 token=0x6002305 RVA=0x1A82350");
    }

    [Token(Token = "0x6002306")]
    [Address(RVA = "0x1A823C0", Offset = "0x1A80DC0", VA = "0x181A823C0")]
    private void OnGoalEnemyChanged(BotOwner obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002306 token=0x6002306 RVA=0x1A823C0");
    }

    [Token(Token = "0x6002307")]
    [Address(RVA = "0x1A82480", Offset = "0x1A80E80", VA = "0x181A82480")]
    private void CheckDist(EnemyInfo myEnemy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002307 token=0x6002307 RVA=0x1A82480");
    }

    [Token(Token = "0x6002308")]
    [Address(RVA = "0x1A82520", Offset = "0x1A80F20", VA = "0x181A82520")]
    public void SetProtect(bool v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002308 token=0x6002308 RVA=0x1A82520");
    }
}

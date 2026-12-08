// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004AF")]
public class FollowerKojaniyLayersStrategy : StrategyLayersWithCorePositions
{
    [Token(Token = "0x400195F")]
    private const int ENEMY_LOGIC = 1;

    [Token(Token = "0x4001960")]
    private const int PATROL_LOGIC = 2;

    [Token(Token = "0x4001961")]
    private const int TARGET_LOGIC = 3;

    [Token(Token = "0x4001962")]
    private const int GRENADE_DANGER = 5;

    [Token(Token = "0x4001963")]
    private const int ENEMY_LOGIC_FREE = 8;

    [Token(Token = "0x4001964")]
    private const int WARNS_LAYER = 11;

    [Token(Token = "0x4001965")]
    private const int MALFUNCTION_LAYER = 12;

    [Token(Token = "0x4001966")]
    [FieldOffset(Offset = "0x58")]
    private readonly FollowerKojaniyLayer enemyLogic;

    [Token(Token = "0x4001967")]
    [FieldOffset(Offset = "0x60")]
    private readonly KojaniyTargetLogicLayer target;

    [Token(Token = "0x4001968")]
    [FieldOffset(Offset = "0x68")]
    private readonly PatrolStayAtPositionLayer _patrolLogic;

    [Token(Token = "0x1700058E")]
    public bool IAmReady
    {
        [Token(Token = "0x60022DB")]
        [Address(RVA = "0x1A7E760", Offset = "0x1A7D160", VA = "0x181A7E760")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022DB token=0x60022DB RVA=0x1A7E760"); }
    }

    [Token(Token = "0x60022DC")]
    [Address(RVA = "0x1A7E780", Offset = "0x1A7D180", VA = "0x181A7E780")]
    public FollowerKojaniyLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022DC token=0x60022DC RVA=0x1A7E780");
    }

    [Token(Token = "0x60022DD")]
    [Address(RVA = "0x1A7EB00", Offset = "0x1A7D500", VA = "0x181A7EB00", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022DD token=0x60022DD RVA=0x1A7EB00");
    }

    [Token(Token = "0x60022DE")]
    [Address(RVA = "0x1A7EB70", Offset = "0x1A7D570", VA = "0x181A7EB70")]
    public void SetBossKojaniy(IBossKojaniy bossKojaniy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022DE token=0x60022DE RVA=0x1A7EB70");
    }

    [Token(Token = "0x60022DF")]
    [Address(RVA = "0x1A6C980", Offset = "0x1A6B380", VA = "0x181A6C980", Slot = "8")]
    public override void SetCorePosition(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022DF token=0x60022DF RVA=0x1A6C980");
    }

    [Token(Token = "0x60022E0")]
    [Address(RVA = "0x1A7ECA0", Offset = "0x1A7D6A0", VA = "0x181A7ECA0", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060022E0 token=0x60022E0 RVA=0x1A7ECA0");
    }
}

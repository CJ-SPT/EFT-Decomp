// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200048D")]
public class BossKojaniyLayersStrategy : StrategyLayersWithCorePositions
{
    [Token(Token = "0x400183F")]
    private const int ENEMY_LOGIC = 1;

    [Token(Token = "0x4001840")]
    private const int PATROL_LOGIC = 2;

    [Token(Token = "0x4001841")]
    private const int TARGET_LOGIC = 3;

    [Token(Token = "0x4001842")]
    private const int GRENADE_DANGER = 5;

    [Token(Token = "0x4001843")]
    private const int WARNS_LAYER = 11;

    [Token(Token = "0x4001844")]
    private const int MALFUNCTION_LAYER = 12;

    [Token(Token = "0x4001845")]
    [FieldOffset(Offset = "0x58")]
    private readonly BossKojaniyLayer _enemyLayer;

    [Token(Token = "0x4001846")]
    [FieldOffset(Offset = "0x60")]
    private readonly KojaniyTargetLogicLayer _targetLayer;

    [Token(Token = "0x4001847")]
    [FieldOffset(Offset = "0x68")]
    private readonly PatrolStayAtPositionLayer _patrolLogic;

    [Token(Token = "0x600222E")]
    [Address(RVA = "0x1A6C5E0", Offset = "0x1A6AFE0", VA = "0x181A6C5E0")]
    public BossKojaniyLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600222E token=0x600222E RVA=0x1A6C5E0");
    }

    [Token(Token = "0x600222F")]
    [Address(RVA = "0x1A6C910", Offset = "0x1A6B310", VA = "0x181A6C910", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600222F token=0x600222F RVA=0x1A6C910");
    }

    [Token(Token = "0x6002230")]
    [Address(RVA = "0x1A6C980", Offset = "0x1A6B380", VA = "0x181A6C980", Slot = "8")]
    public override void SetCorePosition(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002230 token=0x6002230 RVA=0x1A6C980");
    }

    [Token(Token = "0x6002231")]
    [Address(RVA = "0x1A6C9D0", Offset = "0x1A6B3D0", VA = "0x181A6C9D0", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002231 token=0x6002231 RVA=0x1A6C9D0");
    }
}

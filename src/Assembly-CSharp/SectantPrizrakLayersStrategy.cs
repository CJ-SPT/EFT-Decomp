// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004C8")]
public class SectantPrizrakLayersStrategy : StrategyLayersWithCorePositions
{
    [Token(Token = "0x4001A39")]
    private const int ENEMY_LOGIC = 1;

    [Token(Token = "0x4001A3A")]
    private const int PATROL_LOGIC = 2;

    [Token(Token = "0x4001A3B")]
    private const int TARGET_LOGIC = 3;

    [Token(Token = "0x4001A3C")]
    private const int GRENADE_DANGER = 5;

    [Token(Token = "0x4001A3D")]
    private const int ENEMY_LOGIC_FREE = 8;

    [Token(Token = "0x4001A3E")]
    private const int MALFUNCTION_LAYER = 12;

    [Token(Token = "0x4001A3F")]
    [FieldOffset(Offset = "0x58")]
    private readonly KojaniyTargetLogicLayer target;

    [Token(Token = "0x4001A40")]
    [FieldOffset(Offset = "0x60")]
    private readonly PatrolStayAtPositionLayer _patrolLogic;

    [Token(Token = "0x6002353")]
    [Address(RVA = "0x1A88C60", Offset = "0x1A87660", VA = "0x181A88C60")]
    public SectantPrizrakLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002353 token=0x6002353 RVA=0x1A88C60");
    }

    [Token(Token = "0x6002354")]
    [Address(RVA = "0x1A88EE0", Offset = "0x1A878E0", VA = "0x181A88EE0", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002354 token=0x6002354 RVA=0x1A88EE0");
    }

    [Token(Token = "0x6002355")]
    [Address(RVA = "0x1A876B0", Offset = "0x1A860B0", VA = "0x181A876B0", Slot = "8")]
    public override void SetCorePosition(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002355 token=0x6002355 RVA=0x1A876B0");
    }

    [Token(Token = "0x6002356")]
    [Address(RVA = "0x1A88F40", Offset = "0x1A87940", VA = "0x181A88F40", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002356 token=0x6002356 RVA=0x1A88F40");
    }

    [Token(Token = "0x6002357")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void SetBoss(BossSectantPriestCrossSanitar bossSectantPriestCrossSanitar)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002357 token=0x6002357 RVA=0x6C2000");
    }
}

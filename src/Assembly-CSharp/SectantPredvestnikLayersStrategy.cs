// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20004C5")]
public class SectantPredvestnikLayersStrategy : StrategyLayersWithCorePositions
{
    [Token(Token = "0x4001A19")]
    private const float CHEAT_VISION_DIST = 30f;

    [Token(Token = "0x4001A1A")]
    private const int FIGHT = 1;

    [Token(Token = "0x4001A1B")]
    private const int PATROL_LOGIC = 2;

    [Token(Token = "0x4001A1C")]
    private const int TARGET_LOGIC = 3;

    [Token(Token = "0x4001A1D")]
    private const int RUN_HIDE = 4;

    [Token(Token = "0x4001A1E")]
    private const int GRENADE_DANGER = 5;

    [Token(Token = "0x4001A1F")]
    private const int LEAVE_LAYER = 7;

    [Token(Token = "0x4001A20")]
    private const int MALFUNCTION_LAYER = 12;

    [Token(Token = "0x4001A21")]
    [FieldOffset(Offset = "0x58")]
    private float _nextCheckIsInside;

    [Token(Token = "0x4001A22")]
    [FieldOffset(Offset = "0x5C")]
    private bool _isInside;

    [Token(Token = "0x4001A23")]
    [FieldOffset(Offset = "0x60")]
    private readonly PatrolStayAtPositionLayer _patrolLogic;

    [Token(Token = "0x4001A24")]
    [FieldOffset(Offset = "0x68")]
    private readonly BossSanitarFightLayer fightLayer;

    [Token(Token = "0x4001A25")]
    [FieldOffset(Offset = "0x70")]
    private readonly LeaveMapLayer _leave;

    [Token(Token = "0x4001A26")]
    [FieldOffset(Offset = "0x78")]
    private float _nextCheckTime;

    [Token(Token = "0x600233D")]
    [Address(RVA = "0x1A872D0", Offset = "0x1A85CD0", VA = "0x181A872D0")]
    public SectantPredvestnikLayersStrategy(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600233D token=0x600233D RVA=0x1A872D0");
    }

    [Token(Token = "0x600233E")]
    [Address(RVA = "0x1A87610", Offset = "0x1A86010", VA = "0x181A87610", Slot = "7")]
    protected override BotEventsPriority EventsPriority()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600233E token=0x600233E RVA=0x1A87610");
    }

    [Token(Token = "0x600233F")]
    [Address(RVA = "0x1A87670", Offset = "0x1A86070", VA = "0x181A87670", Slot = "4")]
    public override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600233F token=0x600233F RVA=0x1A87670");
    }

    [Token(Token = "0x6002340")]
    [Address(RVA = "0x1A876B0", Offset = "0x1A860B0", VA = "0x181A876B0", Slot = "8")]
    public override void SetCorePosition(Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002340 token=0x6002340 RVA=0x1A876B0");
    }

    [Token(Token = "0x6002341")]
    [Address(RVA = "0x1A876F0", Offset = "0x1A860F0", VA = "0x181A876F0", Slot = "6")]
    public override string ShortName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002341 token=0x6002341 RVA=0x1A876F0");
    }

    [Token(Token = "0x6002342")]
    [Address(RVA = "0x1A87730", Offset = "0x1A86130", VA = "0x181A87730")]
    private void OnFollowerStatusChange(IBotOwner arg1, FollowerStatusChange arg2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002342 token=0x6002342 RVA=0x1A87730");
    }

    [Token(Token = "0x6002343")]
    [Address(RVA = "0x1A87860", Offset = "0x1A86260", VA = "0x181A87860")]
    private void TryChangeToSuicide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002343 token=0x6002343 RVA=0x1A87860");
    }

    [Token(Token = "0x6002344")]
    [Address(RVA = "0x1A87920", Offset = "0x1A86320", VA = "0x181A87920")]
    private void CheckEnemiesWithCheatVision()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002344 token=0x6002344 RVA=0x1A87920");
    }

    [Token(Token = "0x6002345")]
    [Address(RVA = "0x1A87BA0", Offset = "0x1A865A0", VA = "0x181A87BA0", Slot = "5")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002345 token=0x6002345 RVA=0x1A87BA0");
    }
}

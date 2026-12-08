// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000552")]
public class FollowerCloseCoverBossWide : FollowerCloseCoverBoss
{
    [Token(Token = "0x4001D2D")]
    private const float CHANCE_TO_STAY_100 = 50f;

    [Token(Token = "0x4001D2E")]
    private const float DIST_CLOSE_TO_TAGET = 5f;

    [Token(Token = "0x4001D2F")]
    private const float PERIOD_CHECK_STOP_SEC = 33f;

    [Token(Token = "0x4001D30")]
    private const float PERIOD_STAY = 3f;

    [Token(Token = "0x4001D31")]
    [FieldOffset(Offset = "0x90")]
    private float deltaDistDestBoss;

    [Token(Token = "0x4001D32")]
    [FieldOffset(Offset = "0x94")]
    private float sdistToStartEndend;

    [Token(Token = "0x4001D33")]
    [FieldOffset(Offset = "0x98")]
    private float sdistToStartRun;

    [Token(Token = "0x4001D34")]
    [FieldOffset(Offset = "0x9C")]
    private float _nextChecWannaStop;

    [Token(Token = "0x4001D35")]
    [FieldOffset(Offset = "0xA0")]
    private float _nextChecWannaRun;

    [Token(Token = "0x4001D36")]
    [FieldOffset(Offset = "0xA4")]
    private bool _isStay;

    [Token(Token = "0x4001D37")]
    [FieldOffset(Offset = "0xA5")]
    private bool _shallRun;

    [Token(Token = "0x4001D38")]
    [FieldOffset(Offset = "0xA8")]
    private PatrolMoveSimple _bossPatrolMoveSimple;

    [Token(Token = "0x4001D39")]
    [FieldOffset(Offset = "0xB0")]
    private readonly AllFollowersPatrolInfo _allFollowersPatrolInfo;

    [Token(Token = "0x4001D3A")]
    [FieldOffset(Offset = "0xB8")]
    private float _lastSucsessRebuild;

    [Token(Token = "0x60027B3")]
    [Address(RVA = "0x1AF79B0", Offset = "0x1AF63B0", VA = "0x181AF79B0")]
    public FollowerCloseCoverBossWide(BotOwner owner, PatrolMoveSimple bossPatrolMoveSimple)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027B3 token=0x60027B3 RVA=0x1AF79B0");
    }

    [Token(Token = "0x60027B4")]
    [Address(RVA = "0x1AF7AC0", Offset = "0x1AF64C0", VA = "0x181AF7AC0", Slot = "4")]
    public override void Activate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027B4 token=0x60027B4 RVA=0x1AF7AC0");
    }

    [Token(Token = "0x60027B5")]
    [Address(RVA = "0x1AF7B50", Offset = "0x1AF6550", VA = "0x181AF7B50", Slot = "6")]
    public override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027B5 token=0x60027B5 RVA=0x1AF7B50");
    }

    [Token(Token = "0x60027B6")]
    [Address(RVA = "0x1AF8160", Offset = "0x1AF6B60", VA = "0x181AF8160")]
    private void TryRebuildPath(FollowerPatrolTargetStruct finalPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027B6 token=0x60027B6 RVA=0x1AF8160");
    }

    [Token(Token = "0x60027B7")]
    [Address(RVA = "0x1AF8A20", Offset = "0x1AF7420", VA = "0x181AF8A20")]
    private Vector3[] ConnectCorners(Vector3[] p1, Vector3[] p2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027B7 token=0x60027B7 RVA=0x1AF8A20");
    }

    [Token(Token = "0x60027B8")]
    [Address(RVA = "0x1AF8B40", Offset = "0x1AF7540", VA = "0x181AF8B40")]
    private void RefreshLookDir()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027B8 token=0x60027B8 RVA=0x1AF8B40");
    }

    [Token(Token = "0x60027B9")]
    [Address(RVA = "0x1AF8CE0", Offset = "0x1AF76E0", VA = "0x181AF8CE0")]
    private void LookWhileStop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027B9 token=0x60027B9 RVA=0x1AF8CE0");
    }

    [Token(Token = "0x60027BA")]
    [Address(RVA = "0x1AF8D00", Offset = "0x1AF7700", VA = "0x181AF8D00")]
    private void CheckWannaRun()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027BA token=0x60027BA RVA=0x1AF8D00");
    }
}

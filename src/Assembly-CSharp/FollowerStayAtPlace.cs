// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000557")]
public class FollowerStayAtPlace : PatrolFollowerAIBase
{
    [Token(Token = "0x4001D4D")]
    private const float DIST_TO_SLOW = 4f;

    [Token(Token = "0x4001D4E")]
    [FieldOffset(Offset = "0x80")]
    private float _nextLookTime;

    [Token(Token = "0x4001D4F")]
    [FieldOffset(Offset = "0x84")]
    private Vector3 _targetToLook;

    [Token(Token = "0x4001D50")]
    [FieldOffset(Offset = "0x90")]
    private Vector3 _corePlace;

    [Token(Token = "0x4001D51")]
    [FieldOffset(Offset = "0xA0")]
    private CustomNavigationPoint _point;

    [Token(Token = "0x4001D52")]
    [FieldOffset(Offset = "0xA8")]
    private readonly PatrolMoveBossStayAtPlace _bossStayAtPlace;

    [Token(Token = "0x4001D53")]
    [FieldOffset(Offset = "0xB0")]
    private float _recheckCoverTime;

    [Token(Token = "0x60027D6")]
    [Address(RVA = "0x1AFC1D0", Offset = "0x1AFABD0", VA = "0x181AFC1D0")]
    public FollowerStayAtPlace(BotOwner owner, PatrolMoveBossStayAtPlace bossStayAtPlace)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027D6 token=0x60027D6 RVA=0x1AFC1D0");
    }

    [Token(Token = "0x60027D7")]
    [Address(RVA = "0x1AFC250", Offset = "0x1AFAC50", VA = "0x181AFC250", Slot = "5")]
    public override bool SetTarget(FollowerPatrolTargetStruct trg, Vector3? lookSide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027D7 token=0x60027D7 RVA=0x1AFC250");
    }

    [Token(Token = "0x60027D8")]
    [Address(RVA = "0x1AFC500", Offset = "0x1AFAF00", VA = "0x181AFC500", Slot = "7")]
    public override void OnDrawSelectedGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027D8 token=0x60027D8 RVA=0x1AFC500");
    }

    [Token(Token = "0x60027D9")]
    [Address(RVA = "0x1AFC7E0", Offset = "0x1AFB1E0", VA = "0x181AFC7E0", Slot = "6")]
    public override void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027D9 token=0x60027D9 RVA=0x1AFC7E0");
    }

    [Token(Token = "0x60027DA")]
    [Address(RVA = "0x1AFCD80", Offset = "0x1AFB780", VA = "0x181AFCD80")]
    private bool CheckCoverPoint(bool checkCur)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060027DA token=0x60027DA RVA=0x1AFCD80");
    }
}

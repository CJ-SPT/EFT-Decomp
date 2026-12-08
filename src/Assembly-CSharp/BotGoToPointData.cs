// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.AI;

[Token(Token = "0x2000512")]
public class BotGoToPointData : BotData
{
    [Token(Token = "0x4001BD4")]
    [FieldOffset(Offset = "0x18")]
    private bool _pointhRefreshed;

    [Token(Token = "0x4001BD5")]
    [FieldOffset(Offset = "0x1C")]
    private float _distToPoint;

    [Token(Token = "0x4001BD6")]
    [FieldOffset(Offset = "0x20")]
    private float _lastPosibleRecalc;

    [Token(Token = "0x4001BD7")]
    [FieldOffset(Offset = "0x24")]
    private Vector3 _lastRecalc;

    [Token(Token = "0x4001BD8")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Vector3 Point__BackingField;

    [Token(Token = "0x4001BD9")]
    private const float SDIST_TO_RECALC = 9f;

    [Token(Token = "0x4001BDA")]
    [FieldOffset(Offset = "0x40")]
    private NavMeshPath _path;

    [Token(Token = "0x170005F5")]
    public Vector3 Point
    {
        [Token(Token = "0x600258D")]
        [Address(RVA = "0x1ABE4C0", Offset = "0x1ABCEC0", VA = "0x181ABE4C0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600258D token=0x600258D RVA=0x1ABE4C0"); }
        [Token(Token = "0x600258E")]
        [Address(RVA = "0x1ABE4E0", Offset = "0x1ABCEE0", VA = "0x181ABE4E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600258E token=0x600258E RVA=0x1ABE4E0"); }
    }

    [Token(Token = "0x600258F")]
    [Address(RVA = "0x1ABE4F0", Offset = "0x1ABCEF0", VA = "0x181ABE4F0")]
    public BotGoToPointData(BotOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600258F token=0x600258F RVA=0x1ABE4F0");
    }

    [Token(Token = "0x6002590")]
    [Address(RVA = "0x1ABE630", Offset = "0x1ABD030", VA = "0x181ABE630")]
    public void SetPoint(Vector3 p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002590 token=0x6002590 RVA=0x1ABE630");
    }

    [Token(Token = "0x6002591")]
    [Address(RVA = "0x1ABE8F0", Offset = "0x1ABD2F0", VA = "0x181ABE8F0")]
    public bool HaveTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002591 token=0x6002591 RVA=0x1ABE8F0");
    }

    [Token(Token = "0x6002592")]
    [Address(RVA = "0x1ABE970", Offset = "0x1ABD370", VA = "0x181ABE970")]
    public void UpdateToGo(bool sprint, float speed = 1f, float pose = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002592 token=0x6002592 RVA=0x1ABE970");
    }

    [Token(Token = "0x6002593")]
    [Address(RVA = "0x1ABED30", Offset = "0x1ABD730", VA = "0x181ABED30")]
    public bool IsCome()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06002593 token=0x6002593 RVA=0x1ABED30");
    }
}

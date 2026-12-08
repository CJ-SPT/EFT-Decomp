// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Ballistics;

[Token(Token = "0x200363E")]
public struct VisualAmmoInfo
{
    [Token(Token = "0x4011572")]
    [FieldOffset(Offset = "0x0")]
    private readonly Shot _shot;

    [Token(Token = "0x4011573")]
    [FieldOffset(Offset = "0x8")]
    private readonly Transform _visualAmmoTransform;

    [Token(Token = "0x4011574")]
    [FieldOffset(Offset = "0x10")]
    private readonly GameObject _visualAmmoGameObject;

    [Token(Token = "0x4011575")]
    [FieldOffset(Offset = "0x18")]
    private readonly bool _needReturnToPool;

    [Token(Token = "0x17003675")]
    public bool NeedReturnToPool
    {
        [Token(Token = "0x6014C93")]
        [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C93 token=0x6014C93 RVA=0x8BBC40"); }
    }

    [Token(Token = "0x17003676")]
    public GameObject VisualAmmoGameObject
    {
        [Token(Token = "0x6014C94")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C94 token=0x6014C94 RVA=0x747140"); }
    }

    [Token(Token = "0x6014C92")]
    [Address(RVA = "0x1405B20", Offset = "0x1404520", VA = "0x181405B20")]
    public VisualAmmoInfo(Shot shot, Transform visualAmmoTransform, GameObject visualAmmoGameObject, bool needReturnToPool = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C92 token=0x6014C92 RVA=0x1405B20");
    }

    [Token(Token = "0x6014C95")]
    [Address(RVA = "0x1405C30", Offset = "0x1404630", VA = "0x181405C30")]
    public void UpdatePosition()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C95 token=0x6014C95 RVA=0x1405C30");
    }

    [Token(Token = "0x6014C96")]
    [Address(RVA = "0x1405F50", Offset = "0x1404950", VA = "0x181405F50")]
    public bool ShotIsFinished()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C96 token=0x6014C96 RVA=0x1405F50");
    }
}

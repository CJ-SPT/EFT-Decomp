// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000790")]
[DisallowMultipleComponent]
public abstract class JointSpawner : MonoBehaviour
{
    [Token(Token = "0x4002CB9")]
    [FieldOffset(Offset = "0x20")]
    public RigidbodySpawner connectedBody;

    [Token(Token = "0x4002CBA")]
    [FieldOffset(Offset = "0x28")]
    public Vector3 anchor;

    [Token(Token = "0x4002CBB")]
    [FieldOffset(Offset = "0x34")]
    public Vector3 axis;

    [Token(Token = "0x4002CBC")]
    [FieldOffset(Offset = "0x40")]
    public bool autoConfigureConnectedAnchor;

    [Token(Token = "0x4002CBD")]
    [FieldOffset(Offset = "0x44")]
    public Vector3 connectedAnchor;

    [Token(Token = "0x4002CBE")]
    [FieldOffset(Offset = "0x50")]
    public bool enableCollision;

    [Token(Token = "0x4002CBF")]
    [FieldOffset(Offset = "0x51")]
    public bool enablePreprocessing;

    [Token(Token = "0x4002CC0")]
    [FieldOffset(Offset = "0x58")]
    protected Joint _joint;

    [Token(Token = "0x6003651")]
    [Address(RVA = "0x1C47C50", Offset = "0x1C46650", VA = "0x181C47C50", Slot = "4")]
    public virtual Joint Create()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003651 token=0x6003651 RVA=0x1C47C50");
    }

    [Token(Token = "0x6003652")]
    [Address(RVA = "0x1C480C0", Offset = "0x1C46AC0", VA = "0x181C480C0")]
    public void Remove()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003652 token=0x6003652 RVA=0x1C480C0");
    }

    [Token(Token = "0x6003653")]
    [Address(RVA = "0x1C48280", Offset = "0x1C46C80", VA = "0x181C48280", Slot = "5")]
    protected virtual Joint CreateComponent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003653 token=0x6003653 RVA=0x1C48280");
    }

    [Token(Token = "0x6003654")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    protected JointSpawner()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003654 token=0x6003654 RVA=0x6C3700");
    }
}

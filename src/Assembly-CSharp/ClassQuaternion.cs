// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000786")]
[GenerateBinarySerialization]
public sealed class ClassQuaternion
{
    [Token(Token = "0x4002C7A")]
    [FieldOffset(Offset = "0x10")]
    public float x;

    [Token(Token = "0x4002C7B")]
    [FieldOffset(Offset = "0x14")]
    public float y;

    [Token(Token = "0x4002C7C")]
    [FieldOffset(Offset = "0x18")]
    public float z;

    [Token(Token = "0x4002C7D")]
    [FieldOffset(Offset = "0x1C")]
    public float w;

    [Token(Token = "0x6003631")]
    [Address(RVA = "0xE799C0", Offset = "0xE783C0", VA = "0x180E799C0")]
    public Quaternion ToUnityQuaternion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003631 token=0x6003631 RVA=0xE799C0");
    }

    [Token(Token = "0x6003632")]
    [Address(RVA = "0x1C45870", Offset = "0x1C44270", VA = "0x181C45870")]
    public static ClassQuaternion FromUnityQuaternion(Quaternion q)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003632 token=0x6003632 RVA=0x1C45870");
    }

    [Token(Token = "0x6003633")]
    [Address(RVA = "0x1C458D0", Offset = "0x1C442D0", VA = "0x181C458D0")]
    public static implicit operator Quaternion(ClassQuaternion q)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003633 token=0x6003633 RVA=0x1C458D0");
    }

    [Token(Token = "0x6003634")]
    [Address(RVA = "0x1C45900", Offset = "0x1C44300", VA = "0x181C45900")]
    public static implicit operator ClassQuaternion(Quaternion q)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003634 token=0x6003634 RVA=0x1C45900");
    }

    [Token(Token = "0x6003635")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ClassQuaternion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003635 token=0x6003635 RVA=0x6C2000");
    }
}

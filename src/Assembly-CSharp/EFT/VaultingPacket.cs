// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using EFT.Vaulting;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001B30")]
public struct VaultingPacket
{
    [Token(Token = "0x4009E86")]
    [FieldOffset(Offset = "0x0")]
    public bool HasCriticalData;

    [Token(Token = "0x4009E87")]
    [FieldOffset(Offset = "0x4")]
    public EVaultingStrategy VaultingStrategy;

    [Token(Token = "0x4009E88")]
    [FieldOffset(Offset = "0x8")]
    public Vector3 VaultingPoint;

    [Token(Token = "0x4009E89")]
    [FieldOffset(Offset = "0x14")]
    public float VaultingSpeed;

    [Token(Token = "0x4009E8A")]
    [FieldOffset(Offset = "0x18")]
    public float VaultingHeight;

    [Token(Token = "0x4009E8B")]
    [FieldOffset(Offset = "0x1C")]
    public float VaultingLength;

    [Token(Token = "0x4009E8C")]
    [FieldOffset(Offset = "0x20")]
    public float BehindObstacleHeight;

    [Token(Token = "0x4009E8D")]
    [FieldOffset(Offset = "0x24")]
    public float AbsoluteForwardVelocity;

    [Token(Token = "0x600B238")]
    [Address(RVA = "0x82B7C0", Offset = "0x82A1C0", VA = "0x18082B7C0")]
    public bool Equals(VaultingPacket other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B238 token=0x600B238 RVA=0x82B7C0");
    }

    [Token(Token = "0x600B239")]
    [Address(RVA = "0x82BAD0", Offset = "0x82A4D0", VA = "0x18082BAD0", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B239 token=0x600B239 RVA=0x82BAD0");
    }

    [Token(Token = "0x600B23A")]
    [Address(RVA = "0x82BB80", Offset = "0x82A580", VA = "0x18082BB80", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B23A token=0x600B23A RVA=0x82BB80");
    }

    [Token(Token = "0x600B23B")]
    [Address(RVA = "0x82BC80", Offset = "0x82A680", VA = "0x18082BC80")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B23B token=0x600B23B RVA=0x82BC80");
    }

    [Token(Token = "0x600B23C")]
    [Address(RVA = "0x82BE10", Offset = "0x82A810", VA = "0x18082BE10")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B23C token=0x600B23C RVA=0x82BE10");
    }
}

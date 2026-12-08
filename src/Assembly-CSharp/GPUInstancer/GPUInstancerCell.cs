// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x2001319")]
public abstract class GPUInstancerCell
{
    [Token(Token = "0x400744E")]
    [FieldOffset(Offset = "0x0")]
    internal static readonly int[] _primes;

    [Token(Token = "0x400744F")]
    [FieldOffset(Offset = "0x10")]
    public Bounds cellBounds;

    [Token(Token = "0x4007450")]
    [FieldOffset(Offset = "0x28")]
    public Bounds cellInnerBounds;

    [Token(Token = "0x4007451")]
    [FieldOffset(Offset = "0x40")]
    public int coordX;

    [Token(Token = "0x4007452")]
    [FieldOffset(Offset = "0x44")]
    public int coordY;

    [Token(Token = "0x4007453")]
    [FieldOffset(Offset = "0x48")]
    public int coordZ;

    [Token(Token = "0x4007454")]
    [FieldOffset(Offset = "0x4C")]
    public bool isActive;

    [Token(Token = "0x6007C13")]
    [Address(RVA = "0x228B9B0", Offset = "0x228A3B0", VA = "0x18228B9B0")]
    public int CalculateHash()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C13 token=0x6007C13 RVA=0x228B9B0");
    }

    [Token(Token = "0x6007C14")]
    [Address(RVA = "0x228BA20", Offset = "0x228A420", VA = "0x18228BA20")]
    public static int CalculateHash(int coordX, int coordY, int coordZ)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C14 token=0x6007C14 RVA=0x228BA20");
    }

    [Token(Token = "0x6007C15")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected GPUInstancerCell()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C15 token=0x6007C15 RVA=0x6C2000");
    }

    [Token(Token = "0x6007C16")]
    [Address(RVA = "0x228BAE0", Offset = "0x228A4E0", VA = "0x18228BAE0")]
    static GPUInstancerCell()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C16 token=0x6007C16 RVA=0x228BAE0");
    }
}

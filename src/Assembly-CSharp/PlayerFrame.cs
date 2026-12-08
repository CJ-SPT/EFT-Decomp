// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20008EE")]
public class PlayerFrame
{
    [Token(Token = "0x4003468")]
    [FieldOffset(Offset = "0x10")]
    public int ServerFrameIndex;

    [Token(Token = "0x4003469")]
    [FieldOffset(Offset = "0x14")]
    public Vector3 Position;

    [Token(Token = "0x400346A")]
    [FieldOffset(Offset = "0x20")]
    public Vector2 Rotation;

    [Token(Token = "0x400346B")]
    [FieldOffset(Offset = "0x28")]
    public Vector3 LocalVelocity;

    [Token(Token = "0x400346C")]
    [FieldOffset(Offset = "0x34")]
    public float PoseLevel;

    [Token(Token = "0x400346D")]
    [FieldOffset(Offset = "0x38")]
    public float Speed;

    [Token(Token = "0x400346E")]
    [FieldOffset(Offset = "0x40")]
    public PlayerStateInfo StateInfo;

    [Token(Token = "0x6004084")]
    [Address(RVA = "0x1D3BCF0", Offset = "0x1D3A6F0", VA = "0x181D3BCF0")]
    public static PlayerFrame Lerp(PlayerFrame from, PlayerFrame to, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004084 token=0x6004084 RVA=0x1D3BCF0");
    }

    [Token(Token = "0x6004085")]
    [Address(RVA = "0x1D3BF60", Offset = "0x1D3A960", VA = "0x181D3BF60", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004085 token=0x6004085 RVA=0x1D3BF60");
    }

    [Token(Token = "0x6004086")]
    [Address(RVA = "0x1D3C270", Offset = "0x1D3AC70", VA = "0x181D3C270", Slot = "4")]
    public virtual int WriteToBuffer(byte[] buffer, int offset = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004086 token=0x6004086 RVA=0x1D3C270");
    }

    [Token(Token = "0x6004087")]
    [Address(RVA = "0x1D3C580", Offset = "0x1D3AF80", VA = "0x181D3C580", Slot = "5")]
    public virtual void ReadFromBuffer(byte[] buffer, ref int offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004087 token=0x6004087 RVA=0x1D3C580");
    }

    [Token(Token = "0x6004088")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public PlayerFrame()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004088 token=0x6004088 RVA=0x6C2000");
    }
}

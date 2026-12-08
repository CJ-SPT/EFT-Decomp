// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT.Vehicle;

[Token(Token = "0x200321E")]
public struct ShapshotBTRMessage
{
    [Token(Token = "0x40103C8")]
    [FieldOffset(Offset = "0x0")]
    public Vector3 position;

    [Token(Token = "0x40103C9")]
    [FieldOffset(Offset = "0xC")]
    public Quaternion rotation;

    [Token(Token = "0x40103CA")]
    [FieldOffset(Offset = "0x1C")]
    public float turretRotation;

    [Token(Token = "0x40103CB")]
    [FieldOffset(Offset = "0x20")]
    public float gunsBlockRotation;

    [Token(Token = "0x40103CC")]
    [FieldOffset(Offset = "0x24")]
    public byte State;

    [Token(Token = "0x40103CD")]
    [FieldOffset(Offset = "0x25")]
    public byte RouteState;

    [Token(Token = "0x40103CE")]
    [FieldOffset(Offset = "0x26")]
    public byte LeftSideState;

    [Token(Token = "0x40103CF")]
    [FieldOffset(Offset = "0x27")]
    public byte LeftSlot0State;

    [Token(Token = "0x40103D0")]
    [FieldOffset(Offset = "0x28")]
    public byte LeftSlot1State;

    [Token(Token = "0x40103D1")]
    [FieldOffset(Offset = "0x29")]
    public byte RightSideState;

    [Token(Token = "0x40103D2")]
    [FieldOffset(Offset = "0x2A")]
    public byte RightSlot0State;

    [Token(Token = "0x40103D3")]
    [FieldOffset(Offset = "0x2B")]
    public byte RightSlot1State;

    [Token(Token = "0x40103D4")]
    [FieldOffset(Offset = "0x2C")]
    public float currentSpeed;

    [Token(Token = "0x40103D5")]
    [FieldOffset(Offset = "0x30")]
    public float timeToEndPause;

    [Token(Token = "0x40103D6")]
    [FieldOffset(Offset = "0x34")]
    public byte moveDirection;

    [Token(Token = "0x40103D7")]
    [FieldOffset(Offset = "0x38")]
    public float MoveSpeed;

    [Token(Token = "0x40103D8")]
    [FieldOffset(Offset = "0x3C")]
    public int BtrBotId;

    [Token(Token = "0x6013033")]
    [Address(RVA = "0x11E6AF0", Offset = "0x11E54F0", VA = "0x1811E6AF0")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013033 token=0x6013033 RVA=0x11E6AF0");
    }

    [Token(Token = "0x6013034")]
    [Address(RVA = "0x11E6E70", Offset = "0x11E5870", VA = "0x1811E6E70")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013034 token=0x6013034 RVA=0x11E6E70");
    }
}

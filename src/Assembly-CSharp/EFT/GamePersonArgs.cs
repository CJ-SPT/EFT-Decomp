// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Game.Spawning;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x20016C9")]
public sealed class GamePersonArgs
{
    [Token(Token = "0x4008830")]
    [FieldOffset(Offset = "0x10")]
    public int Id;

    [Token(Token = "0x4008831")]
    [FieldOffset(Offset = "0x18")]
    public string ProfileId;

    [Token(Token = "0x4008832")]
    [FieldOffset(Offset = "0x20")]
    public string Name;

    [Token(Token = "0x4008833")]
    [FieldOffset(Offset = "0x28")]
    public Vector3 Position;

    [Token(Token = "0x4008834")]
    [FieldOffset(Offset = "0x34")]
    public Quaternion Rotation;

    [Token(Token = "0x4008835")]
    [FieldOffset(Offset = "0x44")]
    public ESpawnCategory Category;

    [Token(Token = "0x4008836")]
    [FieldOffset(Offset = "0x48")]
    public EPlayerSide Side;

    [Token(Token = "0x4008837")]
    [FieldOffset(Offset = "0x50")]
    public string GroupId;

    [Token(Token = "0x4008838")]
    [FieldOffset(Offset = "0x58")]
    public string Infiltration;

    [Token(Token = "0x6009463")]
    [Address(RVA = "0x24EDFB0", Offset = "0x24EC9B0", VA = "0x1824EDFB0")]
    public static explicit operator GamePersonArgs(GamePerson person)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009463 token=0x6009463 RVA=0x24EDFB0");
    }

    [Token(Token = "0x6009464")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public GamePersonArgs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009464 token=0x6009464 RVA=0x6C2000");
    }
}

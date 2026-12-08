// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029DB")]
public class MountingCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E798")]
    [FieldOffset(Offset = "0x10")]
    public bool IsMounted;

    [Token(Token = "0x400E799")]
    [FieldOffset(Offset = "0x14")]
    public Vector3 MountingPoint;

    [Token(Token = "0x400E79A")]
    [FieldOffset(Offset = "0x20")]
    public float CurrentMountingPointVerticalOffset;

    [Token(Token = "0x400E79B")]
    [FieldOffset(Offset = "0x24")]
    public int MountingDirection;

    [Token(Token = "0x400E79C")]
    [FieldOffset(Offset = "0x28")]
    public MountingPacket.EMountingCommand Command;

    [Token(Token = "0x400E79D")]
    [FieldOffset(Offset = "0x2C")]
    public float TransitionTime;

    [Token(Token = "0x17002797")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601051E")]
        [Address(RVA = "0xF108C0", Offset = "0xF0F2C0", VA = "0x180F108C0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601051E token=0x601051E RVA=0xF108C0"); }
    }

    [Token(Token = "0x601051D")]
    [Address(RVA = "0xF10880", Offset = "0xF0F280", VA = "0x180F10880")]
    public static MountingCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601051D token=0x601051D RVA=0xF10880");
    }

    [Token(Token = "0x601051F")]
    [Address(RVA = "0xF108D0", Offset = "0xF0F2D0", VA = "0x180F108D0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601051F token=0x601051F RVA=0xF108D0");
    }

    [Token(Token = "0x6010520")]
    [Address(RVA = "0xF10AE0", Offset = "0xF0F4E0", VA = "0x180F10AE0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010520 token=0x6010520 RVA=0xF10AE0");
    }

    [Token(Token = "0x6010521")]
    [Address(RVA = "0xF10C60", Offset = "0xF0F660", VA = "0x180F10C60", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010521 token=0x6010521 RVA=0xF10C60");
    }

    [Token(Token = "0x6010522")]
    [Address(RVA = "0xF10CF0", Offset = "0xF0F6F0", VA = "0x180F10CF0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010522 token=0x6010522 RVA=0xF10CF0");
    }

    [Token(Token = "0x6010523")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MountingCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010523 token=0x6010523 RVA=0x6C2000");
    }
}

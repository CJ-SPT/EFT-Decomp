// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029C8")]
public sealed class DetailTraumaStageCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E744")]
    [FieldOffset(Offset = "0x10")]
    public EDetailTraumaSlot Slot;

    [Token(Token = "0x400E745")]
    [FieldOffset(Offset = "0x11")]
    public byte Stage;

    [Token(Token = "0x400E746")]
    [FieldOffset(Offset = "0x14")]
    public Vector3 HitPoint;

    [Token(Token = "0x400E747")]
    [FieldOffset(Offset = "0x20")]
    public int AggressorRaidId;

    [Token(Token = "0x17002784")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60104A0")]
        [Address(RVA = "0xF0C2D0", Offset = "0xF0ACD0", VA = "0x180F0C2D0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104A0 token=0x60104A0 RVA=0xF0C2D0"); }
    }

    [Token(Token = "0x60104A1")]
    [Address(RVA = "0xF0C2E0", Offset = "0xF0ACE0", VA = "0x180F0C2E0")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104A1 token=0x60104A1 RVA=0xF0C2E0");
    }

    [Token(Token = "0x60104A2")]
    [Address(RVA = "0xF0C320", Offset = "0xF0AD20", VA = "0x180F0C320", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104A2 token=0x60104A2 RVA=0xF0C320");
    }

    [Token(Token = "0x60104A3")]
    [Address(RVA = "0xF0C430", Offset = "0xF0AE30", VA = "0x180F0C430", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104A3 token=0x60104A3 RVA=0xF0C430");
    }

    [Token(Token = "0x60104A4")]
    [Address(RVA = "0xF0C540", Offset = "0xF0AF40", VA = "0x180F0C540", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104A4 token=0x60104A4 RVA=0xF0C540");
    }

    [Token(Token = "0x60104A5")]
    [Address(RVA = "0xF0C560", Offset = "0xF0AF60", VA = "0x180F0C560", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104A5 token=0x60104A5 RVA=0xF0C560");
    }

    [Token(Token = "0x60104A6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public DetailTraumaStageCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104A6 token=0x60104A6 RVA=0x6C2000");
    }
}

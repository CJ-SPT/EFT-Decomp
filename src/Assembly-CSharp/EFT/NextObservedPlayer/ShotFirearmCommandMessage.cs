// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029E8")]
public sealed class ShotFirearmCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E7CF")]
    [FieldOffset(Offset = "0x10")]
    public Vector3 ShotPosition;

    [Token(Token = "0x400E7D0")]
    [FieldOffset(Offset = "0x1C")]
    public Vector3 ShotDirection;

    [Token(Token = "0x400E7D1")]
    [FieldOffset(Offset = "0x28")]
    public MongoID AmmoTemplate;

    [Token(Token = "0x400E7D2")]
    [FieldOffset(Offset = "0x40")]
    public int ChamberIndex;

    [Token(Token = "0x170027A5")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601057B")]
        [Address(RVA = "0xF13900", Offset = "0xF12300", VA = "0x180F13900", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601057B token=0x601057B RVA=0xF13900"); }
    }

    [Token(Token = "0x601057C")]
    [Address(RVA = "0xF13910", Offset = "0xF12310", VA = "0x180F13910")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601057C token=0x601057C RVA=0xF13910");
    }

    [Token(Token = "0x601057D")]
    [Address(RVA = "0xF13950", Offset = "0xF12350", VA = "0x180F13950", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601057D token=0x601057D RVA=0xF13950");
    }

    [Token(Token = "0x601057E")]
    [Address(RVA = "0xF13BA0", Offset = "0xF125A0", VA = "0x180F13BA0", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601057E token=0x601057E RVA=0xF13BA0");
    }

    [Token(Token = "0x601057F")]
    [Address(RVA = "0xF13D50", Offset = "0xF12750", VA = "0x180F13D50", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601057F token=0x601057F RVA=0xF13D50");
    }

    [Token(Token = "0x6010580")]
    [Address(RVA = "0xF13E30", Offset = "0xF12830", VA = "0x180F13E30", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010580 token=0x6010580 RVA=0xF13E30");
    }

    [Token(Token = "0x6010581")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ShotFirearmCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010581 token=0x6010581 RVA=0x6C2000");
    }
}

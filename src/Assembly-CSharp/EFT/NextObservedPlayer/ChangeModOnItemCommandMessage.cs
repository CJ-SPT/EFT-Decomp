// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029C5")]
public sealed class ChangeModOnItemCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E739")]
    [FieldOffset(Offset = "0x10")]
    public bool ModAdded;

    [Token(Token = "0x400E73A")]
    [FieldOffset(Offset = "0x18")]
    public MongoID RootItemId;

    [Token(Token = "0x400E73B")]
    [FieldOffset(Offset = "0x30")]
    public ItemAddressDescriptor Address;

    [Token(Token = "0x400E73C")]
    [FieldOffset(Offset = "0x38")]
    [Nullable]
    public ItemDescriptor ModItem;

    [Token(Token = "0x17002782")]
    public CommandMessageType Type
    {
        [Token(Token = "0x601048E")]
        [Address(RVA = "0xF0AF30", Offset = "0xF09930", VA = "0x180F0AF30", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601048E token=0x601048E RVA=0xF0AF30"); }
    }

    [Token(Token = "0x601048D")]
    [Address(RVA = "0xF0AEF0", Offset = "0xF098F0", VA = "0x180F0AEF0")]
    public static ChangeModOnItemCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601048D token=0x601048D RVA=0xF0AEF0");
    }

    [Token(Token = "0x601048F")]
    [Address(RVA = "0xF0AF40", Offset = "0xF09940", VA = "0x180F0AF40", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601048F token=0x601048F RVA=0xF0AF40");
    }

    [Token(Token = "0x6010490")]
    [Address(RVA = "0xF0B160", Offset = "0xF09B60", VA = "0x180F0B160", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010490 token=0x6010490 RVA=0xF0B160");
    }

    [Token(Token = "0x6010491")]
    [Address(RVA = "0xF0B3A0", Offset = "0xF09DA0", VA = "0x180F0B3A0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010491 token=0x6010491 RVA=0xF0B3A0");
    }

    [Token(Token = "0x6010492")]
    [Address(RVA = "0xF0B590", Offset = "0xF09F90", VA = "0x180F0B590", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010492 token=0x6010492 RVA=0xF0B590");
    }

    [Token(Token = "0x6010493")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ChangeModOnItemCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010493 token=0x6010493 RVA=0x6C2000");
    }
}

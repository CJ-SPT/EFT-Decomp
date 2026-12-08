// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029D7")]
public class InventoryInteractionCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E78F")]
    [FieldOffset(Offset = "0x10")]
    public bool Inventory;

    [Token(Token = "0x400E790")]
    [FieldOffset(Offset = "0x11")]
    public bool IsOperation;

    [Token(Token = "0x17002793")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010501")]
        [Address(RVA = "0xF0FD00", Offset = "0xF0E700", VA = "0x180F0FD00", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010501 token=0x6010501 RVA=0xF0FD00"); }
    }

    [Token(Token = "0x6010502")]
    [Address(RVA = "0xF0FD10", Offset = "0xF0E710", VA = "0x180F0FD10")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010502 token=0x6010502 RVA=0xF0FD10");
    }

    [Token(Token = "0x6010503")]
    [Address(RVA = "0xF0FD50", Offset = "0xF0E750", VA = "0x180F0FD50", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010503 token=0x6010503 RVA=0xF0FD50");
    }

    [Token(Token = "0x6010504")]
    [Address(RVA = "0xF0FE30", Offset = "0xF0E830", VA = "0x180F0FE30", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010504 token=0x6010504 RVA=0xF0FE30");
    }

    [Token(Token = "0x6010505")]
    [Address(RVA = "0xF0FED0", Offset = "0xF0E8D0", VA = "0x180F0FED0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010505 token=0x6010505 RVA=0xF0FED0");
    }

    [Token(Token = "0x6010506")]
    [Address(RVA = "0xF0FCF0", Offset = "0xF0E6F0", VA = "0x180F0FCF0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010506 token=0x6010506 RVA=0xF0FCF0");
    }

    [Token(Token = "0x6010507")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public InventoryInteractionCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010507 token=0x6010507 RVA=0x6C2000");
    }
}

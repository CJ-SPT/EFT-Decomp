// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029F1")]
public sealed class SpectatorInventoryOperationCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E7F2")]
    [FieldOffset(Offset = "0x10")]
    public InventoryOperationDescriptor Descriptor;

    [Token(Token = "0x170027AE")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60105AE")]
        [Address(RVA = "0xF15EE0", Offset = "0xF148E0", VA = "0x180F15EE0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105AE token=0x60105AE RVA=0xF15EE0"); }
    }

    [Token(Token = "0x60105AD")]
    [Address(RVA = "0xF15EA0", Offset = "0xF148A0", VA = "0x180F15EA0")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105AD token=0x60105AD RVA=0xF15EA0");
    }

    [Token(Token = "0x60105AF")]
    [Address(RVA = "0xF15EF0", Offset = "0xF148F0", VA = "0x180F15EF0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105AF token=0x60105AF RVA=0xF15EF0");
    }

    [Token(Token = "0x60105B0")]
    [Address(RVA = "0xF15F70", Offset = "0xF14970", VA = "0x180F15F70", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105B0 token=0x60105B0 RVA=0xF15F70");
    }

    [Token(Token = "0x60105B1")]
    [Address(RVA = "0xF16030", Offset = "0xF14A30", VA = "0x180F16030", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105B1 token=0x60105B1 RVA=0xF16030");
    }

    [Token(Token = "0x60105B2")]
    [Address(RVA = "0xDFA340", Offset = "0xDF8D40", VA = "0x180DFA340", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105B2 token=0x60105B2 RVA=0xDFA340");
    }

    [Token(Token = "0x60105B3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SpectatorInventoryOperationCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060105B3 token=0x60105B3 RVA=0x6C2000");
    }
}

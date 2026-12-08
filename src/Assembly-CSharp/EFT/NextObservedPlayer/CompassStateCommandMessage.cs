// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029C6")]
public class CompassStateCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E73D")]
    [FieldOffset(Offset = "0x10")]
    public bool IsActive;

    [Token(Token = "0x17002783")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010494")]
        [Address(RVA = "0xF0B650", Offset = "0xF0A050", VA = "0x180F0B650", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010494 token=0x6010494 RVA=0xF0B650"); }
    }

    [Token(Token = "0x6010495")]
    [Address(RVA = "0xF0B660", Offset = "0xF0A060", VA = "0x180F0B660")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010495 token=0x6010495 RVA=0xF0B660");
    }

    [Token(Token = "0x6010496")]
    [Address(RVA = "0xF0B6A0", Offset = "0xF0A0A0", VA = "0x180F0B6A0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010496 token=0x6010496 RVA=0xF0B6A0");
    }

    [Token(Token = "0x6010497")]
    [Address(RVA = "0xF0B720", Offset = "0xF0A120", VA = "0x180F0B720", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010497 token=0x6010497 RVA=0xF0B720");
    }

    [Token(Token = "0x6010498")]
    [Address(RVA = "0xF0B780", Offset = "0xF0A180", VA = "0x180F0B780", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010498 token=0x6010498 RVA=0xF0B780");
    }

    [Token(Token = "0x6010499")]
    [Address(RVA = "0xF0B7E0", Offset = "0xF0A1E0", VA = "0x180F0B7E0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010499 token=0x6010499 RVA=0xF0B7E0");
    }

    [Token(Token = "0x601049A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CompassStateCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601049A token=0x601049A RVA=0x6C2000");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A12")]
public class InventoryOpenStatusCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E84B")]
    [FieldOffset(Offset = "0x10")]
    public bool InventoryOpen;

    [Token(Token = "0x170027CE")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010688")]
        [Address(RVA = "0xF1A7C0", Offset = "0xF191C0", VA = "0x180F1A7C0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010688 token=0x6010688 RVA=0xF1A7C0"); }
    }

    [Token(Token = "0x6010689")]
    [Address(RVA = "0xF1A7D0", Offset = "0xF191D0", VA = "0x180F1A7D0")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010689 token=0x6010689 RVA=0xF1A7D0");
    }

    [Token(Token = "0x601068A")]
    [Address(RVA = "0xF0B6A0", Offset = "0xF0A0A0", VA = "0x180F0B6A0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601068A token=0x601068A RVA=0xF0B6A0");
    }

    [Token(Token = "0x601068B")]
    [Address(RVA = "0xF0B720", Offset = "0xF0A120", VA = "0x180F0B720", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601068B token=0x601068B RVA=0xF0B720");
    }

    [Token(Token = "0x601068C")]
    [Address(RVA = "0xF1A810", Offset = "0xF19210", VA = "0x180F1A810", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601068C token=0x601068C RVA=0xF1A810");
    }

    [Token(Token = "0x601068D")]
    [Address(RVA = "0xF0B7E0", Offset = "0xF0A1E0", VA = "0x180F0B7E0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601068D token=0x601068D RVA=0xF0B7E0");
    }

    [Token(Token = "0x601068E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public InventoryOpenStatusCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601068E token=0x601068E RVA=0x6C2000");
    }
}

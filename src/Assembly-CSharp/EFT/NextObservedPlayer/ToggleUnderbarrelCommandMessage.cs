// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A2A")]
public class ToggleUnderbarrelCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E8B8")]
    [FieldOffset(Offset = "0x10")]
    public bool ToggleOn;

    [Token(Token = "0x170027E6")]
    public CommandMessageType Type
    {
        [Token(Token = "0x6010730")]
        [Address(RVA = "0xF39D40", Offset = "0xF38740", VA = "0x180F39D40", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010730 token=0x6010730 RVA=0xF39D40"); }
    }

    [Token(Token = "0x6010731")]
    [Address(RVA = "0xF39D50", Offset = "0xF38750", VA = "0x180F39D50")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010731 token=0x6010731 RVA=0xF39D50");
    }

    [Token(Token = "0x6010732")]
    [Address(RVA = "0xF0B6A0", Offset = "0xF0A0A0", VA = "0x180F0B6A0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010732 token=0x6010732 RVA=0xF0B6A0");
    }

    [Token(Token = "0x6010733")]
    [Address(RVA = "0xF0B720", Offset = "0xF0A120", VA = "0x180F0B720", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010733 token=0x6010733 RVA=0xF0B720");
    }

    [Token(Token = "0x6010734")]
    [Address(RVA = "0xF39D90", Offset = "0xF38790", VA = "0x180F39D90", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010734 token=0x6010734 RVA=0xF39D90");
    }

    [Token(Token = "0x6010735")]
    [Address(RVA = "0xF0B7E0", Offset = "0xF0A1E0", VA = "0x180F0B7E0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010735 token=0x6010735 RVA=0xF0B7E0");
    }

    [Token(Token = "0x6010736")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ToggleUnderbarrelCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010736 token=0x6010736 RVA=0x6C2000");
    }
}

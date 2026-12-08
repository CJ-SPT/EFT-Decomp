// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029D0")]
public class GestureCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E780")]
    [FieldOffset(Offset = "0x10")]
    public EInteraction Gesture;

    [Token(Token = "0x1700278B")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60104D4")]
        [Address(RVA = "0xF0F2D0", Offset = "0xF0DCD0", VA = "0x180F0F2D0", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104D4 token=0x60104D4 RVA=0xF0F2D0"); }
    }

    [Token(Token = "0x60104D3")]
    [Address(RVA = "0xF0F290", Offset = "0xF0DC90", VA = "0x180F0F290")]
    public static GestureCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104D3 token=0x60104D3 RVA=0xF0F290");
    }

    [Token(Token = "0x60104D5")]
    [Address(RVA = "0xF0F2E0", Offset = "0xF0DCE0", VA = "0x180F0F2E0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104D5 token=0x60104D5 RVA=0xF0F2E0");
    }

    [Token(Token = "0x60104D6")]
    [Address(RVA = "0xF0F310", Offset = "0xF0DD10", VA = "0x180F0F310", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104D6 token=0x60104D6 RVA=0xF0F310");
    }

    [Token(Token = "0x60104D7")]
    [Address(RVA = "0xF0F370", Offset = "0xF0DD70", VA = "0x180F0F370", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104D7 token=0x60104D7 RVA=0xF0F370");
    }

    [Token(Token = "0x60104D8")]
    [Address(RVA = "0xF0B7E0", Offset = "0xF0A1E0", VA = "0x180F0B7E0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104D8 token=0x60104D8 RVA=0xF0B7E0");
    }

    [Token(Token = "0x60104D9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public GestureCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104D9 token=0x60104D9 RVA=0x6C2000");
    }
}

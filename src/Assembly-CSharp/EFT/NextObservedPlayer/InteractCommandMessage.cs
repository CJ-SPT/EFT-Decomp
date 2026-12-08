// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029D5")]
public class InteractCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E78B")]
    [FieldOffset(Offset = "0x10")]
    public bool IsInteract;

    [Token(Token = "0x400E78C")]
    [FieldOffset(Offset = "0x14")]
    public int AnimationIndex;

    [Token(Token = "0x1700278F")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60104EF")]
        [Address(RVA = "0xF0FA50", Offset = "0xF0E450", VA = "0x180F0FA50", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104EF token=0x60104EF RVA=0xF0FA50"); }
    }

    [Token(Token = "0x60104F0")]
    [Address(RVA = "0xF0FA60", Offset = "0xF0E460", VA = "0x180F0FA60")]
    public static ICommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104F0 token=0x60104F0 RVA=0xF0FA60");
    }

    [Token(Token = "0x60104F1")]
    [Address(RVA = "0xF0F860", Offset = "0xF0E260", VA = "0x180F0F860", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104F1 token=0x60104F1 RVA=0xF0F860");
    }

    [Token(Token = "0x60104F2")]
    [Address(RVA = "0xF0F940", Offset = "0xF0E340", VA = "0x180F0F940", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104F2 token=0x60104F2 RVA=0xF0F940");
    }

    [Token(Token = "0x60104F3")]
    [Address(RVA = "0xF0FAA0", Offset = "0xF0E4A0", VA = "0x180F0FAA0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104F3 token=0x60104F3 RVA=0xF0FAA0");
    }

    [Token(Token = "0x60104F4")]
    [Address(RVA = "0xF0FA40", Offset = "0xF0E440", VA = "0x180F0FA40", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104F4 token=0x60104F4 RVA=0xF0FA40");
    }

    [Token(Token = "0x60104F5")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public InteractCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104F5 token=0x60104F5 RVA=0x6C2000");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029CF")]
public sealed class FoldCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E77D")]
    [FieldOffset(Offset = "0x10")]
    public MongoID ItemId;

    [Token(Token = "0x400E77E")]
    [FieldOffset(Offset = "0x28")]
    public bool Folded;

    [Token(Token = "0x400E77F")]
    [FieldOffset(Offset = "0x29")]
    public bool IsInInventory;

    [Token(Token = "0x1700278A")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60104CC")]
        [Address(RVA = "0xF0EE30", Offset = "0xF0D830", VA = "0x180F0EE30", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104CC token=0x60104CC RVA=0xF0EE30"); }
    }

    [Token(Token = "0x60104CD")]
    [Address(RVA = "0xF0EE40", Offset = "0xF0D840", VA = "0x180F0EE40")]
    public static FoldCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104CD token=0x60104CD RVA=0xF0EE40");
    }

    [Token(Token = "0x60104CE")]
    [Address(RVA = "0xF0EE80", Offset = "0xF0D880", VA = "0x180F0EE80", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104CE token=0x60104CE RVA=0xF0EE80");
    }

    [Token(Token = "0x60104CF")]
    [Address(RVA = "0xF0F060", Offset = "0xF0DA60", VA = "0x180F0F060", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104CF token=0x60104CF RVA=0xF0F060");
    }

    [Token(Token = "0x60104D0")]
    [Address(RVA = "0xF0F1B0", Offset = "0xF0DBB0", VA = "0x180F0F1B0", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104D0 token=0x60104D0 RVA=0xF0F1B0");
    }

    [Token(Token = "0x60104D1")]
    [Address(RVA = "0xF0F1D0", Offset = "0xF0DBD0", VA = "0x180F0F1D0", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104D1 token=0x60104D1 RVA=0xF0F1D0");
    }

    [Token(Token = "0x60104D2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public FoldCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104D2 token=0x60104D2 RVA=0x6C2000");
    }
}

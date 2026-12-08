// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;
using Mirror;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x20029D3")]
public sealed class HeadGearToggleCommandMessage : ICommandMessage, ISerializableMessage, IDisposable
{
    [Token(Token = "0x400E787")]
    [FieldOffset(Offset = "0x10")]
    public MongoID ItemId;

    [Token(Token = "0x400E788")]
    [FieldOffset(Offset = "0x28")]
    public bool State;

    [Token(Token = "0x1700278D")]
    public CommandMessageType Type
    {
        [Token(Token = "0x60104E1")]
        [Address(RVA = "0xF0F470", Offset = "0xF0DE70", VA = "0x180F0F470", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104E1 token=0x60104E1 RVA=0xF0F470"); }
    }

    [Token(Token = "0x60104E2")]
    [Address(RVA = "0xF0F480", Offset = "0xF0DE80", VA = "0x180F0F480")]
    public static HeadGearToggleCommandMessage CreateInstance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104E2 token=0x60104E2 RVA=0xF0F480");
    }

    [Token(Token = "0x60104E3")]
    [Address(RVA = "0xF0F4C0", Offset = "0xF0DEC0", VA = "0x180F0F4C0", Slot = "6")]
    public void Serialize(NetworkWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104E3 token=0x60104E3 RVA=0xF0F4C0");
    }

    [Token(Token = "0x60104E4")]
    [Address(RVA = "0xF0F630", Offset = "0xF0E030", VA = "0x180F0F630", Slot = "7")]
    public void Deserialize(NetworkReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104E4 token=0x60104E4 RVA=0xF0F630");
    }

    [Token(Token = "0x60104E5")]
    [Address(RVA = "0xF0F740", Offset = "0xF0E140", VA = "0x180F0F740", Slot = "8")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104E5 token=0x60104E5 RVA=0xF0F740");
    }

    [Token(Token = "0x60104E6")]
    [Address(RVA = "0xF0F760", Offset = "0xF0E160", VA = "0x180F0F760", Slot = "5")]
    public ICommandMessage CloneCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104E6 token=0x60104E6 RVA=0xF0F760");
    }

    [Token(Token = "0x60104E7")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public HeadGearToggleCommandMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060104E7 token=0x60104E7 RVA=0x6C2000");
    }
}

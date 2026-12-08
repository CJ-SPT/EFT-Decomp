// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B35")]
public struct LootInteractionPacket
{
    [Token(Token = "0x4009E9A")]
    [FieldOffset(Offset = "0x0")]
    public bool Interact;

    [Token(Token = "0x4009E9B")]
    [FieldOffset(Offset = "0x8")]
    public string LootId;

    [Token(Token = "0x4009E9C")]
    [FieldOffset(Offset = "0x10")]
    public uint CallbackId;

    [Token(Token = "0x600B24E")]
    [Address(RVA = "0x82C9F0", Offset = "0x82B3F0", VA = "0x18082C9F0")]
    public bool Equals(LootInteractionPacket other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B24E token=0x600B24E RVA=0x82C9F0");
    }

    [Token(Token = "0x600B24F")]
    [Address(RVA = "0x82CA80", Offset = "0x82B480", VA = "0x18082CA80", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B24F token=0x600B24F RVA=0x82CA80");
    }

    [Token(Token = "0x600B250")]
    [Address(RVA = "0x82CB60", Offset = "0x82B560", VA = "0x18082CB60", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B250 token=0x600B250 RVA=0x82CB60");
    }

    [Token(Token = "0x600B251")]
    [Address(RVA = "0x82CBD0", Offset = "0x82B5D0", VA = "0x18082CBD0")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B251 token=0x600B251 RVA=0x82CBD0");
    }

    [Token(Token = "0x600B252")]
    [Address(RVA = "0x82CC70", Offset = "0x82B670", VA = "0x18082CC70")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B252 token=0x600B252 RVA=0x82CC70");
    }
}

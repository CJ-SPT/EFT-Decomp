// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B34")]
public struct BreachDoorPacket
{
    [Token(Token = "0x4009E98")]
    [FieldOffset(Offset = "0x0")]
    public bool Breach;

    [Token(Token = "0x4009E99")]
    [FieldOffset(Offset = "0x8")]
    public string Id;

    [Token(Token = "0x600B249")]
    [Address(RVA = "0x82C700", Offset = "0x82B100", VA = "0x18082C700")]
    public bool Equals(BreachDoorPacket other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B249 token=0x600B249 RVA=0x82C700");
    }

    [Token(Token = "0x600B24A")]
    [Address(RVA = "0x82C750", Offset = "0x82B150", VA = "0x18082C750", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B24A token=0x600B24A RVA=0x82C750");
    }

    [Token(Token = "0x600B24B")]
    [Address(RVA = "0x82C820", Offset = "0x82B220", VA = "0x18082C820", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B24B token=0x600B24B RVA=0x82C820");
    }

    [Token(Token = "0x600B24C")]
    [Address(RVA = "0x82C880", Offset = "0x82B280", VA = "0x18082C880")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B24C token=0x600B24C RVA=0x82C880");
    }

    [Token(Token = "0x600B24D")]
    [Address(RVA = "0x82C900", Offset = "0x82B300", VA = "0x18082C900")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B24D token=0x600B24D RVA=0x82C900");
    }
}

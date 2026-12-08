// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B2D")]
public struct PlantItemPacket
{
    [Token(Token = "0x4009E77")]
    [FieldOffset(Offset = "0x0")]
    public bool Successful;

    [Token(Token = "0x4009E78")]
    [FieldOffset(Offset = "0x8")]
    public string ItemId;

    [Token(Token = "0x4009E79")]
    [FieldOffset(Offset = "0x10")]
    public string ZoneId;

    [Token(Token = "0x600B22E")]
    [Address(RVA = "0x82AC50", Offset = "0x829650", VA = "0x18082AC50")]
    public bool Equals(PlantItemPacket other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B22E token=0x600B22E RVA=0x82AC50");
    }

    [Token(Token = "0x600B22F")]
    [Address(RVA = "0x82AD00", Offset = "0x829700", VA = "0x18082AD00", Slot = "0")]
    public override bool Equals(object obj)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B22F token=0x600B22F RVA=0x82AD00");
    }

    [Token(Token = "0x600B230")]
    [Address(RVA = "0x82ADA0", Offset = "0x8297A0", VA = "0x18082ADA0", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B230 token=0x600B230 RVA=0x82ADA0");
    }

    [Token(Token = "0x600B231")]
    [Address(RVA = "0x82AE10", Offset = "0x829810", VA = "0x18082AE10")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B231 token=0x600B231 RVA=0x82AE10");
    }

    [Token(Token = "0x600B232")]
    [Address(RVA = "0x82AEB0", Offset = "0x8298B0", VA = "0x18082AEB0")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B232 token=0x600B232 RVA=0x82AEB0");
    }
}

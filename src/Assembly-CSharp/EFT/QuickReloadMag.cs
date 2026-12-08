// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B56")]
public struct QuickReloadMag
{
    [Token(Token = "0x4009F3D")]
    [FieldOffset(Offset = "0x0")]
    public bool Reload;

    [Token(Token = "0x4009F3E")]
    [FieldOffset(Offset = "0x8")]
    public MongoID MagId;

    [Token(Token = "0x600B2A0")]
    [Address(RVA = "0x836A80", Offset = "0x835480", VA = "0x180836A80")]
    private void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2A0 token=0x600B2A0 RVA=0x836A80");
    }

    [Token(Token = "0x600B2A1")]
    [Address(RVA = "0x836B00", Offset = "0x835500", VA = "0x180836B00")]
    private void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2A1 token=0x600B2A1 RVA=0x836B00");
    }

    [Token(Token = "0x600B2A2")]
    [Address(RVA = "0x836B70", Offset = "0x835570", VA = "0x180836B70")]
    public static void DeserializeDiffUsing(IBitReaderStream reader, ref QuickReloadMag quickReloadMagPacket, QuickReloadMag quickReloadMag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2A2 token=0x600B2A2 RVA=0x836B70");
    }

    [Token(Token = "0x600B2A3")]
    [Address(RVA = "0x836BE0", Offset = "0x8355E0", VA = "0x180836BE0")]
    public static void SerializeDiffUsing(IBitWriterStream writer, QuickReloadMag quickReloadMagPacket, QuickReloadMag quickReloadMag)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2A3 token=0x600B2A3 RVA=0x836BE0");
    }

    [Token(Token = "0x600B2A4")]
    [Address(RVA = "0x836C60", Offset = "0x835660", VA = "0x180836C60", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2A4 token=0x600B2A4 RVA=0x836C60");
    }
}

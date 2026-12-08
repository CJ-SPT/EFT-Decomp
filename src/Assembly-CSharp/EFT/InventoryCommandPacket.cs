// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B5F")]
public struct InventoryCommandPacket
{
    [Token(Token = "0x4009F5C")]
    private const int MAX_CALLBACK_ID = 2047;

    [Token(Token = "0x4009F5D")]
    [FieldOffset(Offset = "0x0")]
    public byte[] CommandBytes;

    [Token(Token = "0x4009F5E")]
    [FieldOffset(Offset = "0x8")]
    public uint CallbackId;

    [Token(Token = "0x4009F5F")]
    [FieldOffset(Offset = "0xC")]
    public int InventoryHashSum;

    [Token(Token = "0x600B2AD")]
    [Address(RVA = "0x837C50", Offset = "0x836650", VA = "0x180837C50")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2AD token=0x600B2AD RVA=0x837C50");
    }

    [Token(Token = "0x600B2AE")]
    [Address(RVA = "0x837D50", Offset = "0x836750", VA = "0x180837D50")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2AE token=0x600B2AE RVA=0x837D50");
    }
}

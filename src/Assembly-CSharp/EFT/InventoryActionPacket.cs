// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using EFT.NetworkPackets;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B5D")]
public struct InventoryActionPacket
{
    [Token(Token = "0x2001B5E")]
    public enum ETag
    {
        [Token(Token = "0x4009F5A")]
        Command = 1,

        [Token(Token = "0x4009F5B")]
        Status,
    }

    [Token(Token = "0x4009F56")]
    [FieldOffset(Offset = "0x0")]
    public ETag Tag;

    [Token(Token = "0x4009F57")]
    [FieldOffset(Offset = "0x8")]
    public InventoryCommandPacket CommandPacket;

    [Token(Token = "0x4009F58")]
    [FieldOffset(Offset = "0x18")]
    public InventoryOperationStatus StatusPacket;

    [Token(Token = "0x600B2AB")]
    [Address(RVA = "0x837AB0", Offset = "0x8364B0", VA = "0x180837AB0")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2AB token=0x600B2AB RVA=0x837AB0");
    }

    [Token(Token = "0x600B2AC")]
    [Address(RVA = "0x837B80", Offset = "0x836580", VA = "0x180837B80")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B2AC token=0x600B2AC RVA=0x837B80");
    }
}

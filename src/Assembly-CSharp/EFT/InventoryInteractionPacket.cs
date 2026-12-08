// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BitPacking;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B33")]
public struct InventoryInteractionPacket
{
    [Token(Token = "0x4009E95")]
    [FieldOffset(Offset = "0x0")]
    public bool HasCriticalData;

    [Token(Token = "0x4009E96")]
    [FieldOffset(Offset = "0x1")]
    public bool Inventory;

    [Token(Token = "0x4009E97")]
    [FieldOffset(Offset = "0x2")]
    public bool IsOperation;

    [Token(Token = "0x600B245")]
    [Address(RVA = "0x82C4A0", Offset = "0x82AEA0", VA = "0x18082C4A0")]
    public bool Equals(InventoryInteractionPacket other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B245 token=0x600B245 RVA=0x82C4A0");
    }

    [Token(Token = "0x600B246")]
    [Address(RVA = "0x82C5C0", Offset = "0x82AFC0", VA = "0x18082C5C0", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B246 token=0x600B246 RVA=0x82C5C0");
    }

    [Token(Token = "0x600B247")]
    [Address(RVA = "0x82C600", Offset = "0x82B000", VA = "0x18082C600")]
    public void Serialize(IBitWriterStream writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B247 token=0x600B247 RVA=0x82C600");
    }

    [Token(Token = "0x600B248")]
    [Address(RVA = "0x82C680", Offset = "0x82B080", VA = "0x18082C680")]
    public void Deserialize(IBitReaderStream reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B248 token=0x600B248 RVA=0x82C680");
    }
}

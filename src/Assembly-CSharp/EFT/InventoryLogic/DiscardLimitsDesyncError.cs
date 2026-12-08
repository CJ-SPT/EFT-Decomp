// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E18")]
public sealed class DiscardLimitsDesyncError : InventoryError
{
    [Token(Token = "0x400F64E")]
    [FieldOffset(Offset = "0x10")]
    private readonly Item _unexpectedItem;

    [Token(Token = "0x400F64F")]
    [FieldOffset(Offset = "0x18")]
    private readonly int _expectedCount;

    [Token(Token = "0x400F650")]
    [FieldOffset(Offset = "0x1C")]
    private readonly int _foundCount;

    [Token(Token = "0x6011BEE")]
    [Address(RVA = "0x1091900", Offset = "0x1090300", VA = "0x181091900")]
    public DiscardLimitsDesyncError(Item unexpectedItem, int expectedCount, int foundCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BEE token=0x6011BEE RVA=0x1091900");
    }

    [Token(Token = "0x6011BEF")]
    [Address(RVA = "0x10919C0", Offset = "0x10903C0", VA = "0x1810919C0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BEF token=0x6011BEF RVA=0x10919C0");
    }
}

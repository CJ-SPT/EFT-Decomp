// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030E8")]
[Flags]
public enum ETargetContainer
{
    [Token(Token = "0x400FF91")]
    None = 1,

    [Token(Token = "0x400FF92")]
    Stash = 2,

    [Token(Token = "0x400FF93")]
    Equipment = 4,

    [Token(Token = "0x400FF94")]
    SortingTable = 8,

    [Token(Token = "0x400FF95")]
    All = Stash | Equipment | SortingTable,
}

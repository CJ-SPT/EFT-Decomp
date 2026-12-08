// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003116")]
public interface IMultipleItemsOperation : IInventoryOperation
{
    [Token(Token = "0x1700301D")]
    IEnumerable<Item> Items
    {
        [Token(Token = "0x6012B8B")]
        get;
    }
}

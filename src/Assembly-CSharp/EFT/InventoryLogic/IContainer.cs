// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DDE")]
public interface IContainer : IItemContainer
{
    [Token(Token = "0x17002C03")]
    string ID
    {
        [Token(Token = "0x6011AEF")]
        get;
    }

    [Token(Token = "0x17002C04")]
    ItemFilter[] Filters
    {
        [Token(Token = "0x6011AF0")]
        get;
    }

    [Token(Token = "0x17002C05")]
    Item ParentItem
    {
        [Token(Token = "0x6011AF1")]
        get;
    }

    [Token(Token = "0x17002C06")]
    EParentMergeType MergeContainerWithChildren
    {
        [Token(Token = "0x6011AF2")]
        get;
    }

    [Token(Token = "0x17002C07")]
    IEnumerable<Item> Items
    {
        [Token(Token = "0x6011AF3")]
        get;
    }

    [Token(Token = "0x6011AF4")]
    ItemAddress CreateItemAddress(ItemAddressDescriptor descriptor);

    [Token(Token = "0x6011AF5")]
    bool CheckCompatibility(Item item);

    [Token(Token = "0x6011AF6")]
    int GetHashSum();

    [Token(Token = "0x6011AF7")]
    bool TryFindLocationForItem(Item item, out ItemAddress location);
}

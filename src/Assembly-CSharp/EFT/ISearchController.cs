// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Runtime.InteropServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C91")]
public interface ISearchController
{
    [Token(Token = "0x600BD06")]
    bool IsSearched(SearchableItem item);

    [Token(Token = "0x600BD07")]
    bool ContainsUnknownItems(SearchableItem item);

    [Token(Token = "0x600BD08")]
    bool IsItemKnown(Item item, [Optional] ItemAddress itemAddress);

    [Token(Token = "0x600BD09")]
    bool TryFindChangedContainer(ItemAddress address, out ItemInfo changedContainer);

    [Token(Token = "0x600BD0A")]
    EObserverItemState GetObserverItemState(Item item, ItemAddress address);
}

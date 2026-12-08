// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002FCD")]
public interface IAntiRMTItemController
{
    [Token(Token = "0x601242E")]
    IEnumerable<ItemsCount> GetItemsOverDiscardLimit(Item item);

    [Token(Token = "0x601242F")]
    bool HasDiscardLimit(Item item, out int limit);

    [Token(Token = "0x6012430")]
    void SubtractFromDiscardLimits(Item rootItem, IEnumerable<ItemsCount> destroyedItems);

    [Token(Token = "0x6012431")]
    void AddDiscardLimits(Item item, IEnumerable<ItemsCount> destroyedItems);

    [Token(Token = "0x6012432")]
    void ResetDiscardLimits();
}

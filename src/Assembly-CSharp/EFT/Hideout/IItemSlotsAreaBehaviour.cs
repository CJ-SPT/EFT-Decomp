// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x20025B2")]
public interface IItemSlotsAreaBehaviour
{
    [Token(Token = "0x17002258")]
    Item[] UsingItems
    {
        [Token(Token = "0x600ED44")]
        get;
    }

    [Token(Token = "0x17002259")]
    bool Changeable
    {
        [Token(Token = "0x600ED45")]
        get;
    }

    [Token(Token = "0x1700225A")]
    AdditionalSlotsBonus Slots
    {
        [Token(Token = "0x600ED46")]
        get;
    }

    [Token(Token = "0x140002CD")]
    event Action<Item, int> OnItemInSlotChanged;

    [Token(Token = "0x600ED47")]
    void InstallConsumableItems(Item[] installedSupplies);

    [Token(Token = "0x600ED48")]
    bool CanAcceptItem(Item item);
}

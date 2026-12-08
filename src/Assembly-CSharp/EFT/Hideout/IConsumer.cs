// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x200254A")]
public interface IConsumer
{
    [Token(Token = "0x170021BA")]
    BarterItem[] UsingItems
    {
        [Token(Token = "0x600EA09")]
        get;
    }

    [Token(Token = "0x170021BB")]
    AdditionalSlotsBonus Slots
    {
        [Token(Token = "0x600EA0A")]
        get;
    }

    [Token(Token = "0x170021BC")]
    bool Changeable
    {
        [Token(Token = "0x600EA0B")]
        get;
    }

    [Token(Token = "0x170021BD")]
    float Consumption
    {
        [Token(Token = "0x600EA0C")]
        get;
    }

    [Token(Token = "0x170021BE")]
    float ConsumptionReduction
    {
        [Token(Token = "0x600EA0D")]
        get;
    }

    [Token(Token = "0x140002B6")]
    event Action<Item, int> OnConsumableItemChanged;

    [Token(Token = "0x600EA0E")]
    void InstallConsumableItems(BarterItem[] installedSupplies);
}

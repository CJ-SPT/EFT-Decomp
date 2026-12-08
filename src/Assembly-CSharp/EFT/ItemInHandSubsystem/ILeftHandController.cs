// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.ItemInHandSubsystem;

[Token(Token = "0x20028D7")]
public interface ILeftHandController
{
    [Token(Token = "0x170026AC")]
    bool IsUsing
    {
        [Token(Token = "0x6010094")]
        get;
    }

    [Token(Token = "0x170026AD")]
    bool InAction
    {
        [Token(Token = "0x6010095")]
        get;
    }

    [Token(Token = "0x14000329")]
    event Action<Item, Transform, bool> OnTakeOrRemoveItem;

    [Token(Token = "0x6010096")]
    void ToggleHand(Item item);

    [Token(Token = "0x6010097")]
    void RemoveItem(float speed = 1f);

    [Token(Token = "0x6010098")]
    void Dispose();
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003A6F")]
public sealed class SelectWeaponBodyWindow : HandoverSelectItemsWindow
{
    [Token(Token = "0x4012DFA")]
    [FieldOffset(Offset = "0x140")]
    private Item _lastSelectedItem;

    [Token(Token = "0x4012DFB")]
    [FieldOffset(Offset = "0x148")]
    private Action<Weapon> _acceptAction;

    [Token(Token = "0x601652B")]
    [Address(RVA = "0x162F250", Offset = "0x162DC50", VA = "0x18162F250")]
    public DialogWindowContext Show(
        Item[] items,
        Item selectedItem,
        Profile profile,
        InventoryController inventoryController,
        Action<Weapon> acceptAction,
        bool canShowCloseButton
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601652B token=0x601652B RVA=0x162F250");
    }

    [Token(Token = "0x601652C")]
    [Address(RVA = "0x162F420", Offset = "0x162DE20", VA = "0x18162F420", Slot = "60")]
    protected override bool IsSelected(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601652C token=0x601652C RVA=0x162F420");
    }

    [Token(Token = "0x601652D")]
    [Address(RVA = "0x1466850", Offset = "0x1465250", VA = "0x181466850", Slot = "61")]
    protected override bool IsActive(Item item, out string tooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601652D token=0x601652D RVA=0x1466850");
    }

    [Token(Token = "0x601652E")]
    [Address(RVA = "0x162F430", Offset = "0x162DE30", VA = "0x18162F430", Slot = "45")]
    protected override void Accept()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601652E token=0x601652E RVA=0x162F430");
    }

    [Token(Token = "0x601652F")]
    [Address(RVA = "0x162F4E0", Offset = "0x162DEE0", VA = "0x18162F4E0", Slot = "59")]
    protected override void TrySelectItemToHandover(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601652F token=0x601652F RVA=0x162F4E0");
    }

    [Token(Token = "0x6016530")]
    [Address(RVA = "0x162F630", Offset = "0x162E030", VA = "0x18162F630")]
    private void DeselectLastSelected()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016530 token=0x6016530 RVA=0x162F630");
    }

    [Token(Token = "0x6016531")]
    [Address(RVA = "0x162F710", Offset = "0x162E110", VA = "0x18162F710", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016531 token=0x6016531 RVA=0x162F710");
    }

    [Token(Token = "0x6016532")]
    [Address(RVA = "0x1467450", Offset = "0x1465E50", VA = "0x181467450")]
    public SelectWeaponBodyWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016532 token=0x6016532 RVA=0x1467450");
    }
}

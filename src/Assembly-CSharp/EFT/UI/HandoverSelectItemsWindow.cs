// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x200387D")]
public abstract class HandoverSelectItemsWindow : HandoverItemsWindow, SelectableItemContext.ISelectionContext
{
    [Token(Token = "0x401230C")]
    [FieldOffset(Offset = "0x128")]
    [SerializeField]
    private Button _autoSelectButton;

    [Token(Token = "0x401230D")]
    [FieldOffset(Offset = "0x130")]
    protected double CurrentValue;

    [Token(Token = "0x401230E")]
    [FieldOffset(Offset = "0x138")]
    [CompilerGenerated]
    private Action<Item, bool> m_OnItemSelected;

    [Token(Token = "0x14000452")]
    public event Action<Item, bool> OnItemSelected
    {
        [Token(Token = "0x60159E6")]
        [Address(RVA = "0x151BA90", Offset = "0x151A490", VA = "0x18151BA90", Slot = "53")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159E6 token=0x60159E6 RVA=0x151BA90"); }
        [Token(Token = "0x60159E7")]
        [Address(RVA = "0x151BBB0", Offset = "0x151A5B0", VA = "0x18151BBB0", Slot = "54")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159E7 token=0x60159E7 RVA=0x151BBB0"); }
    }

    [Token(Token = "0x60159E8")]
    [Address(RVA = "0x151BCD0", Offset = "0x151A6D0", VA = "0x18151BCD0", Slot = "36")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159E8 token=0x60159E8 RVA=0x151BCD0");
    }

    [Token(Token = "0x60159E9")]
    [Address(RVA = "0x151BF00", Offset = "0x151A900", VA = "0x18151BF00")]
    protected DialogWindowContext Show(
        string title,
        string message,
        Profile profile,
        ItemController itemController,
        SelectableItemContext itemContext,
        bool canShowCloseButton
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159E9 token=0x60159E9 RVA=0x151BF00");
    }

    [Token(Token = "0x60159EA")]
    [Address(RVA = "0x151BFC0", Offset = "0x151A9C0", VA = "0x18151BFC0", Slot = "58")]
    protected virtual void AutoSelectButtonPressedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159EA token=0x60159EA RVA=0x151BFC0");
    }

    [Token(Token = "0x60159EB")]
    protected abstract void TrySelectItemToHandover(Item item);

    [Token(Token = "0x60159EC")]
    protected abstract bool IsSelected(Item item);

    [Token(Token = "0x60159ED")]
    [Address(RVA = "0x151C260", Offset = "0x151AC60", VA = "0x18151C260", Slot = "57")]
    private void EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EToggleSelection(SelectableItemContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159ED token=0x60159ED RVA=0x151C260");
    }

    [Token(Token = "0x60159EE")]
    [Address(RVA = "0x151C290", Offset = "0x151AC90", VA = "0x18151C290", Slot = "56")]
    private bool EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EIsSelected(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159EE token=0x60159EE RVA=0x151C290");
    }

    [Token(Token = "0x60159EF")]
    protected abstract bool IsActive(Item item, out string tooltip);

    [Token(Token = "0x60159F0")]
    [Address(RVA = "0x151C2B0", Offset = "0x151ACB0", VA = "0x18151C2B0", Slot = "55")]
    private bool EFT_002EInventoryLogic_002ESelectableItemContext_002EISelectionContext_002EIsActive(
        ItemContext context,
        out string tooltip
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159F0 token=0x60159F0 RVA=0x151C2B0");
    }

    [Token(Token = "0x60159F1")]
    [Address(RVA = "0x151C2E0", Offset = "0x151ACE0", VA = "0x18151C2E0")]
    protected void SelectView(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159F1 token=0x60159F1 RVA=0x151C2E0");
    }

    [Token(Token = "0x60159F2")]
    [Address(RVA = "0x151C300", Offset = "0x151AD00", VA = "0x18151C300")]
    protected void DeselectView(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159F2 token=0x60159F2 RVA=0x151C300");
    }

    [Token(Token = "0x60159F3")]
    [Address(RVA = "0x151C320", Offset = "0x151AD20", VA = "0x18151C320", Slot = "62")]
    protected virtual void ClearSelectedList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159F3 token=0x60159F3 RVA=0x151C320");
    }

    [Token(Token = "0x60159F4")]
    [Address(RVA = "0x151C3A0", Offset = "0x151ADA0", VA = "0x18151C3A0", Slot = "52")]
    protected override void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159F4 token=0x60159F4 RVA=0x151C3A0");
    }

    [Token(Token = "0x60159F5")]
    [Address(RVA = "0x1467450", Offset = "0x1465E50", VA = "0x181467450")]
    protected HandoverSelectItemsWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159F5 token=0x60159F5 RVA=0x1467450");
    }
}

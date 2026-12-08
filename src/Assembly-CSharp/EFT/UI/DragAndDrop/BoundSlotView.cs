// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EB0")]
public sealed class BoundSlotView
    : QuickSlotView,
        IAddHandler,
        IItemRelatedView,
        IRemoveHandler,
        ISetInHandsHandler,
        IRemoveFromHandsHandler
{
    [Token(Token = "0x4014499")]
    [FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private BoundSlotView _subWeaponView;

    [Token(Token = "0x401449A")]
    [FieldOffset(Offset = "0xE8")]
    private Slot _slot;

    [Token(Token = "0x6017DBC")]
    [Address(RVA = "0x722EC0", Offset = "0x7218C0", VA = "0x180722EC0")]
    public Slot GetSlot()
    {
        // Reimplemented token=0x06017DBC nativeRVA=0x722EC0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._slot;
    }

    [Token(Token = "0x6017DBD")]
    [Address(RVA = "0x1837450", Offset = "0x1835E50", VA = "0x181837450", Slot = "31")]
    public override void SetBoundIndex(EBoundItem boundIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DBD token=0x6017DBD RVA=0x1837450");
    }

    [Token(Token = "0x6017DBE")]
    [Address(RVA = "0x1837560", Offset = "0x1835F60", VA = "0x181837560")]
    public void Show(Slot slot, InventoryController inventoryController, ItemUiContext itemUiContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DBE token=0x6017DBE RVA=0x1837560");
    }

    [Token(Token = "0x6017DBF")]
    [Address(RVA = "0x18375C0", Offset = "0x1835FC0", VA = "0x1818375C0")]
    private void ShowMainSlot(Slot slot, InventoryController inventoryController, ItemUiContext itemUiContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DBF token=0x6017DBF RVA=0x18375C0");
    }

    [Token(Token = "0x6017DC0")]
    [Address(RVA = "0x1837940", Offset = "0x1836340", VA = "0x181837940", Slot = "34")]
    protected override void SetIconScale()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DC0 token=0x6017DC0 RVA=0x1837940");
    }

    [Token(Token = "0x6017DC1")]
    [Address(RVA = "0x1837A40", Offset = "0x1836440", VA = "0x181837A40")]
    private void ShowSubItem(Slot slot, InventoryController inventoryController, ItemUiContext itemUiContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DC1 token=0x6017DC1 RVA=0x1837A40");
    }

    [Token(Token = "0x6017DC2")]
    [Address(RVA = "0x1837C20", Offset = "0x1836620", VA = "0x181837C20")]
    public void RefreshSelectView(Item itemInHands)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DC2 token=0x6017DC2 RVA=0x1837C20");
    }

    [Token(Token = "0x6017DC3")]
    [Address(RVA = "0x1836B10", Offset = "0x1835510", VA = "0x181836B10", Slot = "33")]
    public override void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DC3 token=0x6017DC3 RVA=0x1836B10");
    }

    [Token(Token = "0x6017DC4")]
    [Address(RVA = "0x1837E10", Offset = "0x1836810", VA = "0x181837E10", Slot = "41")]
    private void EFT_002EISetInHandsHandler_002EOnSetInHands(SetInHandsEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DC4 token=0x6017DC4 RVA=0x1837E10");
    }

    [Token(Token = "0x6017DC5")]
    [Address(RVA = "0x1837E70", Offset = "0x1836870", VA = "0x181837E70", Slot = "42")]
    private void EFT_002EIRemoveFromHandsHandler_002EOnRemoveFromHands(RemoveFromHandsEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DC5 token=0x6017DC5 RVA=0x1837E70");
    }

    [Token(Token = "0x6017DC6")]
    [Address(RVA = "0x1837ED0", Offset = "0x18368D0", VA = "0x181837ED0", Slot = "40")]
    private void EFT_002EIRemoveHandler_002EOnItemRemoved(RemoveItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DC6 token=0x6017DC6 RVA=0x1837ED0");
    }

    [Token(Token = "0x6017DC7")]
    [Address(RVA = "0x1838050", Offset = "0x1836A50", VA = "0x181838050", Slot = "39")]
    private void EFT_002EIAddHandler_002EOnItemAdded(AddItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DC7 token=0x6017DC7 RVA=0x1838050");
    }

    [Token(Token = "0x6017DC8")]
    [Address(RVA = "0x1838110", Offset = "0x1836B10", VA = "0x181838110", Slot = "35")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DC8 token=0x6017DC8 RVA=0x1838110");
    }

    [Token(Token = "0x6017DC9")]
    [Address(RVA = "0xC091D0", Offset = "0xC07BD0", VA = "0x180C091D0", Slot = "38")]
    public override bool CanAccept(DragItemContext itemContext, ItemContext targetItemContext, out OperationResult operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DC9 token=0x6017DC9 RVA=0xC091D0");
    }

    [Token(Token = "0x6017DCA")]
    [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "37")]
    public override bool CanDrag(ItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DCA token=0x6017DCA RVA=0x6C3680");
    }

    [Token(Token = "0x6017DCB")]
    [Address(RVA = "0xDC8C00", Offset = "0xDC7600", VA = "0x180DC8C00")]
    public BoundSlotView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DCB token=0x6017DCB RVA=0xDC8C00");
    }
}

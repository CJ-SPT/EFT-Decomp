// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003EAF")]
public sealed class BoundItemView
    : QuickSlotView,
        IBindHandler,
        IItemRelatedView,
        IUnbindHandler,
        ISetInHandsHandler,
        IRemoveFromHandsHandler
{
    [Token(Token = "0x6017DB1")]
    [Address(RVA = "0x1836750", Offset = "0x1835150", VA = "0x181836750")]
    public void Show(InventoryController inventoryController, ItemUiContext itemUiContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DB1 token=0x6017DB1 RVA=0x1836750");
    }

    [Token(Token = "0x6017DB2")]
    [Address(RVA = "0x1836B10", Offset = "0x1835510", VA = "0x181836B10", Slot = "33")]
    public override void Hide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DB2 token=0x6017DB2 RVA=0x1836B10");
    }

    [Token(Token = "0x6017DB3")]
    [Address(RVA = "0x1836B80", Offset = "0x1835580", VA = "0x181836B80", Slot = "35")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DB3 token=0x6017DB3 RVA=0x1836B80");
    }

    [Token(Token = "0x6017DB4")]
    [Address(RVA = "0x1836BB0", Offset = "0x18355B0", VA = "0x181836BB0", Slot = "41")]
    private void EFT_002EISetInHandsHandler_002EOnSetInHands(SetInHandsEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DB4 token=0x6017DB4 RVA=0x1836BB0");
    }

    [Token(Token = "0x6017DB5")]
    [Address(RVA = "0x1836CC0", Offset = "0x18356C0", VA = "0x181836CC0", Slot = "42")]
    private void EFT_002EIRemoveFromHandsHandler_002EOnRemoveFromHands(RemoveFromHandsEventArgs args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DB5 token=0x6017DB5 RVA=0x1836CC0");
    }

    [Token(Token = "0x6017DB6")]
    [Address(RVA = "0x1836DE0", Offset = "0x18357E0", VA = "0x181836DE0", Slot = "39")]
    private void EFT_002EIBindHandler_002EOnBindItem(BindItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DB6 token=0x6017DB6 RVA=0x1836DE0");
    }

    [Token(Token = "0x6017DB7")]
    [Address(RVA = "0x1836E60", Offset = "0x1835860", VA = "0x181836E60", Slot = "40")]
    private void EFT_002EIUnbindHandler_002EOnUnbindItem(UnbindItemEventArgs eventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DB7 token=0x6017DB7 RVA=0x1836E60");
    }

    [Token(Token = "0x6017DB8")]
    [Address(RVA = "0x1836FF0", Offset = "0x18359F0", VA = "0x181836FF0", Slot = "36")]
    public override Task AcceptItem(DragItemContext itemContext, ItemContext targetItemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DB8 token=0x6017DB8 RVA=0x1836FF0");
    }

    [Token(Token = "0x6017DB9")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "37")]
    public override bool CanDrag(ItemContext itemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DB9 token=0x6017DB9 RVA=0x746A10");
    }

    [Token(Token = "0x6017DBA")]
    [Address(RVA = "0x18371C0", Offset = "0x1835BC0", VA = "0x1818371C0", Slot = "38")]
    public override bool CanAccept(DragItemContext itemContext, ItemContext targetItemContext, out OperationResult operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DBA token=0x6017DBA RVA=0x18371C0");
    }

    [Token(Token = "0x6017DBB")]
    [Address(RVA = "0xDC8C00", Offset = "0xDC7600", VA = "0x180DC8C00")]
    public BoundItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017DBB token=0x6017DBB RVA=0xDC8C00");
    }
}

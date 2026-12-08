// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.Trading;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003ED7")]
public class TradingTableGridView : GridView
{
    [Token(Token = "0x401456D")]
    [FieldOffset(Offset = "0x108")]
    private Assortment _traderAssortment;

    [Token(Token = "0x6017EE0")]
    [Address(RVA = "0x1853FE0", Offset = "0x18529E0", VA = "0x181853FE0")]
    public void Show(Grid grid, Assortment traderAssortment, InventoryController inventoryController, ItemUiContext itemUiContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EE0 token=0x6017EE0 RVA=0x1853FE0");
    }

    [Token(Token = "0x6017EE1")]
    [Address(RVA = "0x1854160", Offset = "0x1852B60", VA = "0x181854160", Slot = "32")]
    public override Task AcceptItem(DragItemContext itemContext, ItemContext targetItemContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EE1 token=0x6017EE1 RVA=0x1854160");
    }

    [Token(Token = "0x6017EE2")]
    [Address(RVA = "0x1854270", Offset = "0x1852C70", VA = "0x181854270", Slot = "31")]
    public override bool CanAccept(DragItemContext itemContext, ItemContext targetItemContext, out OperationResult operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EE2 token=0x6017EE2 RVA=0x1854270");
    }

    [Token(Token = "0x6017EE3")]
    [Address(RVA = "0x18544B0", Offset = "0x1852EB0", VA = "0x1818544B0", Slot = "30")]
    protected override Color GetHighlightColor(
        DragItemContext itemContext,
        OperationResult possibleOperation,
        ItemContext targetItemContext
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EE3 token=0x6017EE3 RVA=0x18544B0");
    }

    [Token(Token = "0x6017EE4")]
    [Address(RVA = "0x1854590", Offset = "0x1852F90", VA = "0x181854590")]
    public TradingTableGridView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017EE4 token=0x6017EE4 RVA=0x1854590");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.Prestige;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A10")]
public class PrestigeTransferTableWindow : Window<WindowContext>, SelectableItemContext.ISelectionContext
{
    [Token(Token = "0x4012BCB")]
    [FieldOffset(Offset = "0xC0")]
    [CompilerGenerated]
    private Action<Item, bool> m_OnItemSelected;

    [Token(Token = "0x4012BCC")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private GridView _grid;

    [Token(Token = "0x4012BCD")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Vector2Int _gridSize;

    [Token(Token = "0x4012BCE")]
    [FieldOffset(Offset = "0xD8")]
    private Grid _transferGrid;

    [Token(Token = "0x4012BCF")]
    [FieldOffset(Offset = "0xE0")]
    private SelectableItemContext.ISelectionContext _source;

    [Token(Token = "0x4012BD0")]
    [FieldOffset(Offset = "0xE8")]
    private PrestigeTemplate.ItemsTransferConfig.TransferStashConfig _stashConfig;

    [Token(Token = "0x4012BD1")]
    [FieldOffset(Offset = "0xF0")]
    private Action _closeAction;

    [Token(Token = "0x4012BD2")]
    [FieldOffset(Offset = "0xF8")]
    private int _currentSizeY;

    [Token(Token = "0x17003952")]
    public bool IsVisible
    {
        [Token(Token = "0x601634C")]
        [Address(RVA = "0x8C3F10", Offset = "0x8C2910", VA = "0x1808C3F10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601634C token=0x601634C RVA=0x8C3F10"); }
    }

    [Token(Token = "0x14000472")]
    public event Action<Item, bool> OnItemSelected
    {
        [Token(Token = "0x601634A")]
        [Address(RVA = "0x1603E00", Offset = "0x1602800", VA = "0x181603E00", Slot = "41")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601634A token=0x601634A RVA=0x1603E00"); }
        [Token(Token = "0x601634B")]
        [Address(RVA = "0x1603F20", Offset = "0x1602920", VA = "0x181603F20", Slot = "42")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601634B token=0x601634B RVA=0x1603F20"); }
    }

    [Token(Token = "0x601634D")]
    [Address(RVA = "0x1604040", Offset = "0x1602A40", VA = "0x181604040")]
    public void Show(
        ReferenceItemContext itemContext,
        InventoryController inventoryController,
        ItemUiContext uiContext,
        Action closeAction,
        SelectableItemContext.ISelectionContext source,
        PrestigeTemplate.ItemsTransferConfig.TransferStashConfig stashConfig
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601634D token=0x601634D RVA=0x1604040");
    }

    [Token(Token = "0x601634E")]
    [Address(RVA = "0x1604400", Offset = "0x1602E00", VA = "0x181604400")]
    private void CreateTransferGridRecursive(Stash fakeStash, GridItemCollection items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601634E token=0x601634E RVA=0x1604400");
    }

    [Token(Token = "0x601634F")]
    [Address(RVA = "0x1604960", Offset = "0x1603360", VA = "0x181604960", Slot = "43")]
    public bool IsActive(ItemContext context, out string tooltip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601634F token=0x601634F RVA=0x1604960");
    }

    [Token(Token = "0x6016350")]
    [Address(RVA = "0x16049D0", Offset = "0x16033D0", VA = "0x1816049D0", Slot = "44")]
    public bool IsSelected(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016350 token=0x6016350 RVA=0x16049D0");
    }

    [Token(Token = "0x6016351")]
    [Address(RVA = "0x1604A40", Offset = "0x1603440", VA = "0x181604A40", Slot = "45")]
    public void ToggleSelection(SelectableItemContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016351 token=0x6016351 RVA=0x1604A40");
    }

    [Token(Token = "0x6016352")]
    [Address(RVA = "0x1604AA0", Offset = "0x16034A0", VA = "0x181604AA0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016352 token=0x6016352 RVA=0x1604AA0");
    }

    [Token(Token = "0x6016353")]
    [Address(RVA = "0x1604B20", Offset = "0x1603520", VA = "0x181604B20")]
    public PrestigeTransferTableWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016353 token=0x6016353 RVA=0x1604B20");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.Settings.Game;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x20038E1")]
public sealed class GridWindow : Window<GridWindowContext>, IRemoveHandler, IItemRelatedView
{
    [Token(Token = "0x4012468")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private SearchableView _searchableView;

    [Token(Token = "0x4012469")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private ContainedGridsView _containedGridsTemplate;

    [Token(Token = "0x401246A")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x401246B")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Color _iconColorIdle;

    [Token(Token = "0x401246C")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Color _iconColorSelected;

    [Token(Token = "0x401246D")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private Image _selectBorder;

    [Token(Token = "0x401246E")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Color _selectBorderColorIdle;

    [Token(Token = "0x401246F")]
    [FieldOffset(Offset = "0x110")]
    [SerializeField]
    private Color _selectBorderColorSelected;

    [Token(Token = "0x4012470")]
    [FieldOffset(Offset = "0x120")]
    [Space]
    [SerializeField]
    private Image _headerBackground;

    [Token(Token = "0x4012471")]
    [FieldOffset(Offset = "0x128")]
    [SerializeField]
    private Color _headerBackgroundIdle;

    [Token(Token = "0x4012472")]
    [FieldOffset(Offset = "0x138")]
    [SerializeField]
    private Color _headerBackgroundSelected;

    [Token(Token = "0x4012473")]
    [FieldOffset(Offset = "0x148")]
    [SerializeField]
    private ToggleButton _priorityWindowToggle;

    [Token(Token = "0x4012474")]
    [FieldOffset(Offset = "0x150")]
    [SerializeField]
    private TextMeshProUGUI _tagName;

    [Token(Token = "0x4012475")]
    [FieldOffset(Offset = "0x158")]
    [SerializeField]
    private GridSortPanel _sortPanel;

    [Token(Token = "0x4012476")]
    [FieldOffset(Offset = "0x160")]
    private ContainedGridsView _containedGrids;

    [Token(Token = "0x4012477")]
    [FieldOffset(Offset = "0x168")]
    private ItemController _itemController;

    [Token(Token = "0x4012478")]
    [FieldOffset(Offset = "0x170")]
    private ItemContext _itemContext;

    [Token(Token = "0x4012479")]
    [FieldOffset(Offset = "0x178")]
    private CompoundItem _item;

    [Token(Token = "0x401247A")]
    [FieldOffset(Offset = "0x180")]
    private IItemOwner _itemOwner;

    [Token(Token = "0x401247B")]
    [FieldOffset(Offset = "0x188")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x401247C")]
    [FieldOffset(Offset = "0x190")]
    private Item[] _parents;

    [Token(Token = "0x401247D")]
    [FieldOffset(Offset = "0x198")]
    private GameSettingsGroup.EPriorityWindowMode _priorityWindowMode;

    [Token(Token = "0x6015C10")]
    [Address(RVA = "0x1546300", Offset = "0x1544D00", VA = "0x181546300")]
    public GridWindowContext Show(
        CompoundItem compoundItem,
        ItemContext itemContext,
        ItemController itemController,
        ItemUiContext itemUiContext,
        GameSettingsGroup.EPriorityWindowMode priorityWindowMode
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C10 token=0x6015C10 RVA=0x1546300");
    }

    [Token(Token = "0x6015C11")]
    [Address(RVA = "0x1546F40", Offset = "0x1545940", VA = "0x181546F40")]
    private void GridWindowSelectedHandler(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C11 token=0x6015C11 RVA=0x1546F40");
    }

    [Token(Token = "0x6015C12")]
    [Address(RVA = "0x1546FB0", Offset = "0x15459B0", VA = "0x181546FB0")]
    public void SetSelectedAsTargetVisual(bool selected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C12 token=0x6015C12 RVA=0x1546FB0");
    }

    [Token(Token = "0x6015C13")]
    [Address(RVA = "0x15470C0", Offset = "0x1545AC0", VA = "0x1815470C0")]
    private void OnRectTransformDimensionsChange()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C13 token=0x6015C13 RVA=0x15470C0");
    }

    [Token(Token = "0x6015C14")]
    [Address(RVA = "0x15470E0", Offset = "0x1545AE0", VA = "0x1815470E0")]
    private void ShowContents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C14 token=0x6015C14 RVA=0x15470E0");
    }

    [Token(Token = "0x6015C15")]
    [Address(RVA = "0x15472B0", Offset = "0x1545CB0", VA = "0x1815472B0")]
    private void ShowGrids()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C15 token=0x6015C15 RVA=0x15472B0");
    }

    [Token(Token = "0x6015C16")]
    [Address(RVA = "0x15473E0", Offset = "0x1545DE0", VA = "0x1815473E0")]
    private void UpdateTag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C16 token=0x6015C16 RVA=0x15473E0");
    }

    [Token(Token = "0x6015C17")]
    [Address(RVA = "0x1547630", Offset = "0x1546030", VA = "0x181547630", Slot = "41")]
    private void EFT_002EIRemoveHandler_002EOnItemRemoved(RemoveItemEventArgs removeItemEventArgs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C17 token=0x6015C17 RVA=0x1547630");
    }

    [Token(Token = "0x6015C18")]
    [Address(RVA = "0x15476B0", Offset = "0x15460B0", VA = "0x1815476B0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C18 token=0x6015C18 RVA=0x15476B0");
    }

    [Token(Token = "0x6015C19")]
    [Address(RVA = "0x1547B20", Offset = "0x1546520", VA = "0x181547B20")]
    public GridWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C19 token=0x6015C19 RVA=0x1547B20");
    }

    [Token(Token = "0x6015C1A")]
    [Address(RVA = "0x1547BA0", Offset = "0x15465A0", VA = "0x181547BA0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__22_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015C1A token=0x6015C1A RVA=0x1547BA0");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI.DragAndDrop;

[Token(Token = "0x2003ECA")]
[UsedImplicitly]
public sealed class SearchableItemView : UIElement
{
    [Token(Token = "0x2003ECB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x401451D")]
        [FieldOffset(Offset = "0x10")]
        public ContainedGridsView containedGridsView;

        [Token(Token = "0x401451E")]
        [FieldOffset(Offset = "0x18")]
        public SearchableItemView _003C_003E4__this;

        [Token(Token = "0x6017E75")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E75 token=0x6017E75 RVA=0x6C2000");
        }

        [Token(Token = "0x6017E76")]
        [Address(RVA = "0x1849090", Offset = "0x1847A90", VA = "0x181849090")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E76 token=0x6017E76 RVA=0x1849090");
        }
    }

    [Token(Token = "0x4014512")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private SearchableView _searchableView;

    [Token(Token = "0x4014513")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private ContainedGridsView _containedGridsTemplate;

    [Token(Token = "0x4014514")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Transform _gridsContainer;

    [Token(Token = "0x4014515")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private GridViewMagnifier _viewMagnifier;

    [Token(Token = "0x4014516")]
    [FieldOffset(Offset = "0x90")]
    private ContainedGridsView _containedGridsView;

    [Token(Token = "0x4014517")]
    [FieldOffset(Offset = "0x98")]
    private ItemContext _itemContext;

    [Token(Token = "0x4014518")]
    [FieldOffset(Offset = "0xA0")]
    private CompoundItem _item;

    [Token(Token = "0x4014519")]
    [FieldOffset(Offset = "0xA8")]
    private ItemController _itemController;

    [Token(Token = "0x401451A")]
    [FieldOffset(Offset = "0xB0")]
    private FilterPanel _filterPanel;

    [Token(Token = "0x401451B")]
    [FieldOffset(Offset = "0xB8")]
    private ItemUiContext _itemUiContext;

    [Token(Token = "0x401451C")]
    [FieldOffset(Offset = "0xC0")]
    private bool _magnify;

    [Token(Token = "0x6017E6E")]
    [Address(RVA = "0x1848110", Offset = "0x1846B10", VA = "0x181848110")]
    [UsedImplicitly]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E6E token=0x6017E6E RVA=0x1848110");
    }

    [Token(Token = "0x6017E6F")]
    [Address(RVA = "0x1848200", Offset = "0x1846C00", VA = "0x181848200")]
    public void Show(
        CompoundItem compoundItem,
        ItemContext itemContext,
        ItemController itemController,
        [CanBeNull] FilterPanel filterPanel,
        ItemUiContext itemUiContext
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E6F token=0x6017E6F RVA=0x1848200");
    }

    [Token(Token = "0x6017E70")]
    [Address(RVA = "0x1848AB0", Offset = "0x18474B0", VA = "0x181848AB0")]
    public void ShowContents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E70 token=0x6017E70 RVA=0x1848AB0");
    }

    [Token(Token = "0x6017E71")]
    [Address(RVA = "0x1848C60", Offset = "0x1847660", VA = "0x181848C60")]
    private void ShowGrids()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E71 token=0x6017E71 RVA=0x1848C60");
    }

    [Token(Token = "0x6017E72")]
    [Address(RVA = "0x1848D90", Offset = "0x1847790", VA = "0x181848D90")]
    public void HideContents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E72 token=0x6017E72 RVA=0x1848D90");
    }

    [Token(Token = "0x6017E73")]
    [Address(RVA = "0x1848E90", Offset = "0x1847890", VA = "0x181848E90", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E73 token=0x6017E73 RVA=0x1848E90");
    }

    [Token(Token = "0x6017E74")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public SearchableItemView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017E74 token=0x6017E74 RVA=0xBD6320");
    }
}

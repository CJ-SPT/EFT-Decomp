// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.HandBook;

[Token(Token = "0x20031E1")]
public sealed class EntitiesPanel : UIElement
{
    [Token(Token = "0x401023D")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private HandbookItemPreview _itemPreview;

    [Token(Token = "0x401023E")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Transform _entityListContent;

    [Token(Token = "0x401023F")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private EntityListElement _entityListElement;

    [Token(Token = "0x4010240")]
    [FieldOffset(Offset = "0x88")]
    private BindableViewList<HandbookNode, EntityListElement> _viewList;

    [Token(Token = "0x4010241")]
    [FieldOffset(Offset = "0x90")]
    private readonly BindableList<HandbookNode> _filteredList;

    [Token(Token = "0x4010242")]
    [FieldOffset(Offset = "0x98")]
    private BindableViewList<HandbookNode, EntityListElement> _filteredViewList;

    [Token(Token = "0x4010243")]
    [FieldOffset(Offset = "0xA0")]
    private Handbook _handbook;

    [Token(Token = "0x4010244")]
    [FieldOffset(Offset = "0xA8")]
    private EntityListElement _selectedNode;

    [Token(Token = "0x4010245")]
    [FieldOffset(Offset = "0xB0")]
    private ItemUiContext _uiContext;

    [Token(Token = "0x4010246")]
    [FieldOffset(Offset = "0xB8")]
    private Profile _profile;

    [Token(Token = "0x6012E74")]
    [Address(RVA = "0x11BB3E0", Offset = "0x11B9DE0", VA = "0x1811BB3E0")]
    public void Show(Handbook handbook, ItemUiContext itemUiContext, Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E74 token=0x6012E74 RVA=0x11BB3E0");
    }

    [Token(Token = "0x6012E75")]
    [Address(RVA = "0x11BB610", Offset = "0x11BA010", VA = "0x1811BB610")]
    public void ShowEntity(HandbookNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E75 token=0x6012E75 RVA=0x11BB610");
    }

    [Token(Token = "0x6012E76")]
    [Address(RVA = "0x11BB740", Offset = "0x11BA140", VA = "0x1811BB740")]
    private BindableViewList<HandbookNode, EntityListElement> CreateBindableListView(IBindableList<HandbookNode> nodes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E76 token=0x6012E76 RVA=0x11BB740");
    }

    [Token(Token = "0x6012E77")]
    [Address(RVA = "0x11BB8B0", Offset = "0x11BA2B0", VA = "0x1811BB8B0")]
    public void AddToFilteredList(HandbookNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E77 token=0x6012E77 RVA=0x11BB8B0");
    }

    [Token(Token = "0x6012E78")]
    [Address(RVA = "0x11BB8E0", Offset = "0x11BA2E0", VA = "0x1811BB8E0")]
    public void ChooseItem(string templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E78 token=0x6012E78 RVA=0x11BB8E0");
    }

    [Token(Token = "0x6012E79")]
    [Address(RVA = "0x11BBD70", Offset = "0x11BA770", VA = "0x1811BBD70")]
    private void NodeChosen(HandbookNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E79 token=0x6012E79 RVA=0x11BBD70");
    }

    [Token(Token = "0x6012E7A")]
    [Address(RVA = "0x11BC1C0", Offset = "0x11BABC0", VA = "0x1811BC1C0")]
    public void ClearEntity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E7A token=0x6012E7A RVA=0x11BC1C0");
    }

    [Token(Token = "0x6012E7B")]
    [Address(RVA = "0x11BC360", Offset = "0x11BAD60", VA = "0x1811BC360", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E7B token=0x6012E7B RVA=0x11BC360");
    }

    [Token(Token = "0x6012E7C")]
    [Address(RVA = "0x11BC3B0", Offset = "0x11BADB0", VA = "0x1811BC3B0")]
    public EntitiesPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E7C token=0x6012E7C RVA=0x11BC3B0");
    }

    [Token(Token = "0x6012E7D")]
    [Address(RVA = "0x11BC480", Offset = "0x11BAE80", VA = "0x1811BC480")]
    [CompilerGenerated]
    private void _003CCreateBindableListView_003Eb__12_0(HandbookNode item, EntityListElement view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E7D token=0x6012E7D RVA=0x11BC480");
    }
}

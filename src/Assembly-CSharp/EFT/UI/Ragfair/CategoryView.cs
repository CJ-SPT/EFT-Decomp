// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.HandBook;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Ragfair;

[Token(Token = "0x2004049")]
public class CategoryView : NodeBaseView
{
    [Token(Token = "0x4014DE3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    [SerializeField]
    private Toggle _toggle;

    [Token(Token = "0x4014DE4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    [SerializeField]
    private Transform _subcategoryContainer;

    [Token(Token = "0x4014DE5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    [SerializeField]
    private Image _toggleImage;

    [Token(Token = "0x4014DE6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    [SerializeField]
    private Sprite _closeSprite;

    [Token(Token = "0x4014DE7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    [SerializeField]
    private Sprite _openSprite;

    [Token(Token = "0x4014DE8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    [SerializeField]
    private List<NodeBaseView> _views;

    [Token(Token = "0x4014DE9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private bool _categoryOpen;

    [Token(Token = "0x4014DEA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    private BindableOrderedViewList<HandbookNode, NodeBaseView> _categoryViewList;

    [Token(Token = "0x17003D3A")]
    protected GameObject ToggleObject
    {
        [Token(Token = "0x6018817")]
        [Address(RVA = "0x193E520", Offset = "0x193CF20", VA = "0x18193E520")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018817 token=0x6018817 RVA=0x193E520"); }
    }

    [Token(Token = "0x17003D3B")]
    protected override Color DefaultBackgroundColor
    {
        [Token(Token = "0x6018818")]
        [Address(RVA = "0x193E550", Offset = "0x193CF50", VA = "0x18193E550", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018818 token=0x6018818 RVA=0x193E550"); }
    }

    [Token(Token = "0x6018819")]
    [Address(RVA = "0x193E5E0", Offset = "0x193CFE0", VA = "0x18193E5E0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018819 token=0x6018819 RVA=0x193E5E0");
    }

    [Token(Token = "0x601881A")]
    [Address(RVA = "0x193E6A0", Offset = "0x193D0A0", VA = "0x18193E6A0", Slot = "24")]
    public override void Show(
        RagFair ragfair,
        NodeBaseView categoryView,
        NodeBaseView subcategoryView,
        HandbookNode node,
        EViewListType viewListType,
        EWindowType windowType,
        Dictionary<string, NodeBaseView> viewNodes,
        string forbiddenItem,
        Action<NodeBaseView, string> onCategorySelected,
        [Optional] Action<NodeBaseView, string> onCategoryConfirmed
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601881A token=0x601881A RVA=0x193E6A0");
    }

    [Token(Token = "0x601881B")]
    [Address(RVA = "0x193E730", Offset = "0x193D130", VA = "0x18193E730")]
    [CanBeNull]
    public IEnumerable<NodeBaseView> OpenCategory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601881B token=0x601881B RVA=0x193E730");
    }

    [Token(Token = "0x601881C")]
    [Address(RVA = "0x193EB10", Offset = "0x193D510", VA = "0x18193EB10")]
    private NodeBaseView GetNodeView(ENodeType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601881C token=0x601881C RVA=0x193EB10");
    }

    [Token(Token = "0x601881D")]
    [Address(RVA = "0x193EB30", Offset = "0x193D530", VA = "0x18193EB30", Slot = "28")]
    protected virtual RectTransform GetSubcategoryContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601881D token=0x601881D RVA=0x193EB30");
    }

    [Token(Token = "0x601881E")]
    [Address(RVA = "0x193EB90", Offset = "0x193D590", VA = "0x18193EB90")]
    public void CloseCategory()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601881E token=0x601881E RVA=0x193EB90");
    }

    [Token(Token = "0x601881F")]
    [Address(RVA = "0x193EE70", Offset = "0x193D870", VA = "0x18193EE70")]
    private void SetExpanded(bool expanded)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601881F token=0x601881F RVA=0x193EE70");
    }

    [Token(Token = "0x6018820")]
    [Address(RVA = "0x193EEF0", Offset = "0x193D8F0", VA = "0x18193EEF0", Slot = "27")]
    protected override void OffersCountUpdatedHandler(HandbookNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018820 token=0x6018820 RVA=0x193EEF0");
    }

    [Token(Token = "0x6018821")]
    [Address(RVA = "0x193F0E0", Offset = "0x193DAE0", VA = "0x18193F0E0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018821 token=0x6018821 RVA=0x193F0E0");
    }

    [Token(Token = "0x6018822")]
    [Address(RVA = "0x11CD1C0", Offset = "0x11CBBC0", VA = "0x1811CD1C0")]
    public CategoryView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018822 token=0x6018822 RVA=0x11CD1C0");
    }

    [Token(Token = "0x6018823")]
    [Address(RVA = "0x193F130", Offset = "0x193DB30", VA = "0x18193F130")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__12_0(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018823 token=0x6018823 RVA=0x193F130");
    }

    [Token(Token = "0x6018824")]
    [Address(RVA = "0x193F150", Offset = "0x193DB50", VA = "0x18193F150")]
    [CompilerGenerated]
    private NodeBaseView _003COpenCategory_003Eb__14_0(HandbookNode x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018824 token=0x6018824 RVA=0x193F150");
    }

    [Token(Token = "0x6018825")]
    [Address(RVA = "0x193F190", Offset = "0x193DB90", VA = "0x18193F190")]
    [CompilerGenerated]
    private Transform _003COpenCategory_003Eb__14_1(HandbookNode x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018825 token=0x6018825 RVA=0x193F190");
    }

    [Token(Token = "0x6018826")]
    [Address(RVA = "0x193F1B0", Offset = "0x193DBB0", VA = "0x18193F1B0")]
    [CompilerGenerated]
    private void _003COpenCategory_003Eb__14_2(HandbookNode item, NodeBaseView view)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018826 token=0x6018826 RVA=0x193F1B0");
    }
}

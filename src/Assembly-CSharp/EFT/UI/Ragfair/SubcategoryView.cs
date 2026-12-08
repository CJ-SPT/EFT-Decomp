// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT.HandBook;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Ragfair;

[Token(Token = "0x200404F")]
public sealed class SubcategoryView : NodeBaseView
{
    [Token(Token = "0x4014E1D")]
    private const int EXPANDED_HEIGHT = 32;

    [Token(Token = "0x4014E1E")]
    private const int SHRINKED_HEIGHT = 25;

    [Token(Token = "0x4014E1F")]
    private const int EXPANDED_FONT_SIZE = 16;

    [Token(Token = "0x4014E20")]
    private const int SHRINKED_FONT_SIZE = 14;

    [Token(Token = "0x4014E21")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    [SerializeField]
    private LayoutElement _mainLayoutElement;

    [Token(Token = "0x4014E22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    [SerializeField]
    private CanvasGroup _canvasGroup;

    [Token(Token = "0x601885B")]
    [Address(RVA = "0x1943110", Offset = "0x1941B10", VA = "0x181943110", Slot = "24")]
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601885B token=0x601885B RVA=0x1943110");
    }

    [Token(Token = "0x601885C")]
    [Address(RVA = "0x1943410", Offset = "0x1941E10", VA = "0x181943410")]
    private void SetExpandedStatus(HandbookNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601885C token=0x601885C RVA=0x1943410");
    }

    [Token(Token = "0x601885D")]
    [Address(RVA = "0x1943540", Offset = "0x1941F40", VA = "0x181943540", Slot = "27")]
    protected override void OffersCountUpdatedHandler(HandbookNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601885D token=0x601885D RVA=0x1943540");
    }

    [Token(Token = "0x601885E")]
    [Address(RVA = "0x1943730", Offset = "0x1942130", VA = "0x181943730")]
    public SubcategoryView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601885E token=0x601885E RVA=0x1943730");
    }
}

// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT.UI.Ragfair;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.HandBook;

[Token(Token = "0x20031F5")]
public class HandbookCategoryView : CategoryView
{
    [Token(Token = "0x40102C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    [SerializeField]
    private RectTransform _nodesContainer;

    [Token(Token = "0x6012F3D")]
    [Address(RVA = "0x11CD0F0", Offset = "0x11CBAF0", VA = "0x1811CD0F0", Slot = "24")]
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F3D token=0x6012F3D RVA=0x11CD0F0");
    }

    [Token(Token = "0x6012F3E")]
    [Address(RVA = "0x760DA0", Offset = "0x75F7A0", VA = "0x180760DA0", Slot = "28")]
    protected override RectTransform GetSubcategoryContainer()
    {
        // Reimplemented token=0x06012F3E nativeRVA=0x760DA0.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._nodesContainer;
    }

    [Token(Token = "0x6012F3F")]
    [Address(RVA = "0x11CD1C0", Offset = "0x11CBBC0", VA = "0x1811CD1C0")]
    public HandbookCategoryView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012F3F token=0x6012F3F RVA=0x11CD1C0");
    }
}

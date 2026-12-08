// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using EFT.HandBook;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI.Ragfair;

[Token(Token = "0x200404B")]
public sealed class CombinedView : UIElement
{
    [Token(Token = "0x200404C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x4014DF3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public HandbookNode node;

        [Token(Token = "0x4014DF4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public CombinedView _003C_003E4__this;

        [Token(Token = "0x601882F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601882F token=0x601882F RVA=0x6C2000");
        }

        [Token(Token = "0x6018830")]
        [Address(RVA = "0x193FE40", Offset = "0x193E840", VA = "0x18193FE40")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018830 token=0x6018830 RVA=0x193FE40");
        }
    }

    [Token(Token = "0x4014DEF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private CategoryView _categoryView;

    [Token(Token = "0x4014DF0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private NodeBaseView _subcategoryView;

    [Token(Token = "0x4014DF1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private EViewListType _viewListType;

    [Token(Token = "0x4014DF2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private RagFair _ragfair;

    [Token(Token = "0x17003D3C")]
    public NodeBaseView CategoryView
    {
        [Token(Token = "0x6018827")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018827 token=0x6018827 RVA=0x6F3AD0"); }
    }

    [Token(Token = "0x17003D3D")]
    public NodeBaseView SubcategoryView
    {
        [Token(Token = "0x6018828")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900")]
        get
        {
            // Reimplemented token=0x06018828 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._subcategoryView;
        }
    }

    [Token(Token = "0x17003D3E")]
    public NodeBaseView SelectedView
    {
        [Token(Token = "0x6018829")]
        [Address(RVA = "0x193F380", Offset = "0x193DD80", VA = "0x18193F380")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06018829 token=0x6018829 RVA=0x193F380"); }
    }

    [Token(Token = "0x601882A")]
    [Address(RVA = "0x193F4A0", Offset = "0x193DEA0", VA = "0x18193F4A0")]
    public void Show(
        [CanBeNull] RagFair ragfair,
        NodeBaseView categoryView,
        NodeBaseView subcategoryView,
        HandbookNode node,
        EViewListType viewListType,
        EWindowType windowType,
        Dictionary<string, NodeBaseView> viewNodes,
        string forbiddenItem,
        Action<NodeBaseView, string> onSelection,
        [Optional] Action<NodeBaseView, string> onConfirmedSelection
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601882A token=0x601882A RVA=0x193F4A0");
    }

    [Token(Token = "0x601882B")]
    [Address(RVA = "0x193F9A0", Offset = "0x193E3A0", VA = "0x18193F9A0")]
    private void OnOffersCountUpdatedHandler(HandbookNode node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601882B token=0x601882B RVA=0x193F9A0");
    }

    [Token(Token = "0x601882C")]
    [Address(RVA = "0x193FB80", Offset = "0x193E580", VA = "0x18193FB80")]
    private void SetVisibility(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601882C token=0x601882C RVA=0x193FB80");
    }

    [Token(Token = "0x601882D")]
    [Address(RVA = "0x193FC60", Offset = "0x193E660", VA = "0x18193FC60", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601882D token=0x601882D RVA=0x193FC60");
    }

    [Token(Token = "0x601882E")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public CombinedView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601882E token=0x601882E RVA=0xBD6320");
    }
}

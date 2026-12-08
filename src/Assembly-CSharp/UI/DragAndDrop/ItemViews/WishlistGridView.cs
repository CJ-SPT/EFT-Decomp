// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace UI.DragAndDrop.ItemViews;

[Token(Token = "0x2000FF4")]
public sealed class WishlistGridView : UIElement
{
    [Token(Token = "0x2000FF5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass5_0
    {
        [Token(Token = "0x4006358")]
        [FieldOffset(Offset = "0x10")]
        public WishlistManager manager;

        [Token(Token = "0x4006359")]
        [FieldOffset(Offset = "0x18")]
        public WishlistGridView _003C_003E4__this;

        [Token(Token = "0x6006B42")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass5_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B42 token=0x6006B42 RVA=0x6C2000");
        }

        [Token(Token = "0x6006B43")]
        [Address(RVA = "0x2147230", Offset = "0x2145C30", VA = "0x182147230")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B43 token=0x6006B43 RVA=0x2147230");
        }
    }

    [Token(Token = "0x4006353")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private GameObject _glow;

    [Token(Token = "0x4006354")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private GameObject _border;

    [Token(Token = "0x4006355")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private Image _icon;

    [Token(Token = "0x4006356")]
    [FieldOffset(Offset = "0x88")]
    private MongoID _templateId;

    [Token(Token = "0x4006357")]
    [FieldOffset(Offset = "0xA0")]
    private WishlistManager _wishlist;

    [Token(Token = "0x6006B3A")]
    [Address(RVA = "0x2146620", Offset = "0x2145020", VA = "0x182146620")]
    public void Show(WishlistManager manager, MongoID templateId, bool examined)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B3A token=0x6006B3A RVA=0x2146620");
    }

    [Token(Token = "0x6006B3B")]
    [Address(RVA = "0x2146990", Offset = "0x2145390", VA = "0x182146990")]
    public void SetExamined(bool examined)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B3B token=0x6006B3B RVA=0x2146990");
    }

    [Token(Token = "0x6006B3C")]
    [Address(RVA = "0x2146AF0", Offset = "0x21454F0", VA = "0x182146AF0")]
    private void SetElementsActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B3C token=0x6006B3C RVA=0x2146AF0");
    }

    [Token(Token = "0x6006B3D")]
    [Address(RVA = "0x2146D50", Offset = "0x2145750", VA = "0x182146D50")]
    private void SetIcon(EWishlistGroup groupType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B3D token=0x6006B3D RVA=0x2146D50");
    }

    [Token(Token = "0x6006B3E")]
    [Address(RVA = "0x2146E90", Offset = "0x2145890", VA = "0x182146E90")]
    private void OnAddInWishlist(MongoID templateId, EWishlistGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B3E token=0x6006B3E RVA=0x2146E90");
    }

    [Token(Token = "0x6006B3F")]
    [Address(RVA = "0x2146F80", Offset = "0x2145980", VA = "0x182146F80")]
    private void OnRemoveFromWishlist(MongoID templateId, EWishlistGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B3F token=0x6006B3F RVA=0x2146F80");
    }

    [Token(Token = "0x6006B40")]
    [Address(RVA = "0x2147150", Offset = "0x2145B50", VA = "0x182147150")]
    private void OnChangeWishlistGroup(MongoID templateId, EWishlistGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B40 token=0x6006B40 RVA=0x2147150");
    }

    [Token(Token = "0x6006B41")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public WishlistGridView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B41 token=0x6006B41 RVA=0xBD6320");
    }
}

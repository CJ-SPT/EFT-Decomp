// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.UI;
using Il2CppDummyDll;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.HandBook;

[Token(Token = "0x20031E3")]
public sealed class EntityListElement : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
    [Token(Token = "0x20031E4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass24_0
    {
        [Token(Token = "0x401025F")]
        [FieldOffset(Offset = "0x10")]
        public EntityListElement _003C_003E4__this;

        [Token(Token = "0x4010260")]
        [FieldOffset(Offset = "0x18")]
        public Profile profile;

        [Token(Token = "0x4010261")]
        [FieldOffset(Offset = "0x20")]
        public WishlistManager wishlist;

        [Token(Token = "0x6012E96")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass24_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E96 token=0x6012E96 RVA=0x6C2000");
        }

        [Token(Token = "0x6012E97")]
        [Address(RVA = "0x11BEB30", Offset = "0x11BD530", VA = "0x1811BEB30")]
        internal void _003CShow_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E97 token=0x6012E97 RVA=0x11BEB30");
        }

        [Token(Token = "0x6012E98")]
        [Address(RVA = "0x11BEBE0", Offset = "0x11BD5E0", VA = "0x1811BEBE0")]
        internal void _003CShow_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E98 token=0x6012E98 RVA=0x11BEBE0");
        }

        [Token(Token = "0x6012E99")]
        [Address(RVA = "0x11BEC80", Offset = "0x11BD680", VA = "0x1811BEC80")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E99 token=0x6012E99 RVA=0x11BEC80");
        }
    }

    [Token(Token = "0x401024E")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private EntityIcon _icon;

    [Token(Token = "0x401024F")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Image _background;

    [Token(Token = "0x4010250")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private GameObject _newNodeObject;

    [Token(Token = "0x4010251")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private TextMeshProUGUI _name;

    [Token(Token = "0x4010252")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private TextMeshProUGUI _itemCategory;

    [Token(Token = "0x4010253")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Color32 _defaultTextColor;

    [Token(Token = "0x4010254")]
    [FieldOffset(Offset = "0x9C")]
    [SerializeField]
    private Color32 _defaultCategoryColor;

    [Token(Token = "0x4010255")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Color32 _hoverTextColor;

    [Token(Token = "0x4010256")]
    [FieldOffset(Offset = "0xA4")]
    [SerializeField]
    private Color _selectedBackgroundColor;

    [Token(Token = "0x4010257")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private GameObject _wishlistPanel;

    [Token(Token = "0x4010258")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Image _wishlistIcon;

    [Token(Token = "0x4010259")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Image _completableIcon;

    [Token(Token = "0x401025A")]
    [FieldOffset(Offset = "0xD0")]
    private HandbookNode _node;

    [Token(Token = "0x401025B")]
    [FieldOffset(Offset = "0xD8")]
    private Action<HandbookNode> _onChosen;

    [Token(Token = "0x401025C")]
    [FieldOffset(Offset = "0xE0")]
    private ItemIcon _itemIcon;

    [Token(Token = "0x401025D")]
    [FieldOffset(Offset = "0xE8")]
    private WishlistManager _wishlist;

    [Token(Token = "0x401025E")]
    [FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private bool Selected__BackingField;

    [Token(Token = "0x170030A7")]
    private bool Selected
    {
        [Token(Token = "0x6012E85")]
        [Address(RVA = "0xCAB080", Offset = "0xCA9A80", VA = "0x180CAB080")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012E85 nativeRVA=0xCAB080.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Selected__BackingField;
        }
        [Token(Token = "0x6012E86")]
        [Address(RVA = "0xFAF380", Offset = "0xFADD80", VA = "0x180FAF380")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06012E86 nativeRVA=0xFAF380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Selected__BackingField = value;
        }
    }

    [Token(Token = "0x170030A8")]
    private Color BackgroundColor
    {
        [Token(Token = "0x6012E87")]
        [Address(RVA = "0x11BD130", Offset = "0x11BBB30", VA = "0x1811BD130")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E87 token=0x6012E87 RVA=0x11BD130"); }
    }

    [Token(Token = "0x170030A9")]
    private Color HoverBackgroundColor
    {
        [Token(Token = "0x6012E88")]
        [Address(RVA = "0x11BD150", Offset = "0x11BBB50", VA = "0x1811BD150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E88 token=0x6012E88 RVA=0x11BD150"); }
    }

    [Token(Token = "0x6012E89")]
    [Address(RVA = "0x11BD170", Offset = "0x11BBB70", VA = "0x1811BD170")]
    public void Show(HandbookNode node, Action<HandbookNode> onChosen, WishlistManager wishlist, Profile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E89 token=0x6012E89 RVA=0x11BD170");
    }

    [Token(Token = "0x6012E8A")]
    [Address(RVA = "0x11BDD70", Offset = "0x11BC770", VA = "0x1811BDD70", Slot = "19")]
    public void OnPointerEnter([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E8A token=0x6012E8A RVA=0x11BDD70");
    }

    [Token(Token = "0x6012E8B")]
    [Address(RVA = "0x11BDDC0", Offset = "0x11BC7C0", VA = "0x1811BDDC0", Slot = "20")]
    public void OnPointerExit([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E8B token=0x6012E8B RVA=0x11BDDC0");
    }

    [Token(Token = "0x6012E8C")]
    [Address(RVA = "0x11BDDE0", Offset = "0x11BC7E0", VA = "0x1811BDDE0", Slot = "21")]
    public void OnPointerClick([NotNull] PointerEventData eventData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E8C token=0x6012E8C RVA=0x11BDDE0");
    }

    [Token(Token = "0x6012E8D")]
    [Address(RVA = "0x11BDE30", Offset = "0x11BC830", VA = "0x1811BDE30")]
    private void OnNewStatusUpdated(bool isNew)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E8D token=0x6012E8D RVA=0x11BDE30");
    }

    [Token(Token = "0x6012E8E")]
    [Address(RVA = "0x11BDFC0", Offset = "0x11BC9C0", VA = "0x1811BDFC0")]
    private void SelectView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E8E token=0x6012E8E RVA=0x11BDFC0");
    }

    [Token(Token = "0x6012E8F")]
    [Address(RVA = "0x11BE150", Offset = "0x11BCB50", VA = "0x1811BE150")]
    public void DeselectView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E8F token=0x6012E8F RVA=0x11BE150");
    }

    [Token(Token = "0x6012E90")]
    [Address(RVA = "0x11BE2F0", Offset = "0x11BCCF0", VA = "0x1811BE2F0")]
    private void OnAddInWishlist(MongoID templateId, EWishlistGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E90 token=0x6012E90 RVA=0x11BE2F0");
    }

    [Token(Token = "0x6012E91")]
    [Address(RVA = "0x11BE4B0", Offset = "0x11BCEB0", VA = "0x1811BE4B0")]
    private void OnCompletableItemStatusChange(MongoID itemTemplateId, bool completed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E91 token=0x6012E91 RVA=0x11BE4B0");
    }

    [Token(Token = "0x6012E92")]
    [Address(RVA = "0x11BE620", Offset = "0x11BD020", VA = "0x1811BE620")]
    private void OnRemoveFromWishlist(MongoID templateId, EWishlistGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E92 token=0x6012E92 RVA=0x11BE620");
    }

    [Token(Token = "0x6012E93")]
    [Address(RVA = "0x11BE8D0", Offset = "0x11BD2D0", VA = "0x1811BE8D0")]
    private void OnChangeWishlistGroup(MongoID templateId, EWishlistGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E93 token=0x6012E93 RVA=0x11BE8D0");
    }

    [Token(Token = "0x6012E94")]
    [Address(RVA = "0xD7C950", Offset = "0xD7B350", VA = "0x180D7C950", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E94 token=0x6012E94 RVA=0xD7C950");
    }

    [Token(Token = "0x6012E95")]
    [Address(RVA = "0x11BEA50", Offset = "0x11BD450", VA = "0x1811BEA50")]
    public EntityListElement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012E95 token=0x6012E95 RVA=0x11BEA50");
    }
}

// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x200387A")]
public abstract class HandoverItemsWindow : BaseMessageWindow
{
    [Token(Token = "0x40122FF")]
    [FieldOffset(Offset = "0xF8")]
    [SerializeField]
    protected GridView _itemsToHandover;

    [Token(Token = "0x4012300")]
    [FieldOffset(Offset = "0x100")]
    protected Stash _stashUpdate;

    [Token(Token = "0x4012301")]
    [FieldOffset(Offset = "0x108")]
    protected ItemController _itemController;

    [Token(Token = "0x4012302")]
    [FieldOffset(Offset = "0x110")]
    [CompilerGenerated]
    private ItemContext ItemContext__BackingField;

    [Token(Token = "0x4012303")]
    [FieldOffset(Offset = "0x118")]
    [CompilerGenerated]
    private ItemUiContext ItemUiContext__BackingField;

    [Token(Token = "0x4012304")]
    [FieldOffset(Offset = "0x120")]
    protected readonly List<Item> ItemsList;

    [Token(Token = "0x1700381E")]
    protected ItemContext ItemContext
    {
        [Token(Token = "0x60159CB")]
        [Address(RVA = "0x702DA0", Offset = "0x7017A0", VA = "0x180702DA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060159CB nativeRVA=0x702DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemContext__BackingField;
        }
        [Token(Token = "0x60159CC")]
        [Address(RVA = "0x7230F0", Offset = "0x721AF0", VA = "0x1807230F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159CC token=0x60159CC RVA=0x7230F0"); }
    }

    [Token(Token = "0x1700381F")]
    protected ItemUiContext ItemUiContext
    {
        [Token(Token = "0x60159CD")]
        [Address(RVA = "0x702DB0", Offset = "0x7017B0", VA = "0x180702DB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060159CD nativeRVA=0x702DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemUiContext__BackingField;
        }
        [Token(Token = "0x60159CE")]
        [Address(RVA = "0x723150", Offset = "0x721B50", VA = "0x180723150")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159CE token=0x60159CE RVA=0x723150"); }
    }

    [Token(Token = "0x17003820")]
    protected Item[] ItemsToHandover
    {
        [Token(Token = "0x60159CF")]
        [Address(RVA = "0x1519E80", Offset = "0x1518880", VA = "0x181519E80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159CF token=0x60159CF RVA=0x1519E80"); }
    }

    [Token(Token = "0x17003821")]
    protected GridView GridView
    {
        [Token(Token = "0x60159D0")]
        [Address(RVA = "0x722FA0", Offset = "0x7219A0", VA = "0x180722FA0")]
        get
        {
            // Reimplemented token=0x060159D0 nativeRVA=0x722FA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._itemsToHandover;
        }
    }

    [Token(Token = "0x17003822")]
    protected virtual int GridWidth
    {
        [Token(Token = "0x60159D1")]
        [Address(RVA = "0xDBF4E0", Offset = "0xDBDEE0", VA = "0x180DBF4E0", Slot = "47")]
        get
        {
            // Reimplemented token=0x060159D1 nativeRVA=0xDBF4E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 10;
        }
    }

    [Token(Token = "0x17003823")]
    protected virtual int GridHeight
    {
        [Token(Token = "0x60159D2")]
        [Address(RVA = "0xDBF4E0", Offset = "0xDBDEE0", VA = "0x180DBF4E0", Slot = "48")]
        get
        {
            // Reimplemented token=0x060159D2 nativeRVA=0xDBF4E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 10;
        }
    }

    [Token(Token = "0x17003824")]
    protected virtual bool CanStretchVertically
    {
        [Token(Token = "0x60159D3")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "49")]
        get
        {
            // Reimplemented token=0x060159D3 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x17003825")]
    protected virtual bool CanStretchHorizontally
    {
        [Token(Token = "0x60159D4")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "50")]
        get
        {
            // Reimplemented token=0x060159D4 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x17003826")]
    protected override bool IsModal
    {
        [Token(Token = "0x60159D5")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "28")]
        get
        {
            // Reimplemented token=0x060159D5 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x60159D6")]
    [Address(RVA = "0x1519ED0", Offset = "0x15188D0", VA = "0x181519ED0", Slot = "36")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159D6 token=0x60159D6 RVA=0x1519ED0");
    }

    [Token(Token = "0x60159D7")]
    [Address(RVA = "0x1519FD0", Offset = "0x15189D0", VA = "0x181519FD0")]
    protected DialogWindowContext Show(
        string title,
        string message,
        IInventoryProfileInfo profile,
        ItemController itemController,
        ItemContext itemContext,
        bool canShowCloseButton
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159D7 token=0x60159D7 RVA=0x1519FD0");
    }

    [Token(Token = "0x60159D8")]
    [Address(RVA = "0x151A2F0", Offset = "0x1518CF0", VA = "0x18151A2F0", Slot = "51")]
    protected virtual void UpdateItems(IEnumerable<Item> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159D8 token=0x60159D8 RVA=0x151A2F0");
    }

    [Token(Token = "0x60159D9")]
    [Address(RVA = "0x151A920", Offset = "0x1519320", VA = "0x18151A920", Slot = "52")]
    protected virtual void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159D9 token=0x60159D9 RVA=0x151A920");
    }

    [Token(Token = "0x60159DA")]
    [Address(RVA = "0x151AAC0", Offset = "0x15194C0", VA = "0x18151AAC0")]
    protected HandoverItemsWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159DA token=0x60159DA RVA=0x151AAC0");
    }
}

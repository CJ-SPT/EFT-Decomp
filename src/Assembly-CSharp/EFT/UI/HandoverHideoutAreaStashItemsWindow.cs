// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003878")]
public sealed class HandoverHideoutAreaStashItemsWindow : PaginationWindow
{
    [Token(Token = "0x2003879")]
    [CompilerGenerated]
    private sealed class _003CGetItemsToHandover_003Ed__12 : IEnumerable<Item>, IEnumerable, IEnumerator<Item>, IEnumerator, IDisposable
    {
        [Token(Token = "0x40122FA")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40122FB")]
        [FieldOffset(Offset = "0x18")]
        private Item _003C_003E2__current;

        [Token(Token = "0x40122FC")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40122FD")]
        [FieldOffset(Offset = "0x28")]
        public HandoverHideoutAreaStashItemsWindow _003C_003E4__this;

        [Token(Token = "0x40122FE")]
        [FieldOffset(Offset = "0x30")]
        private IEnumerator<Item> _003C_003E7__wrap1;

        [Token(Token = "0x1700381C")]
        private Item System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EItem_003E_002ECurrent
        {
            [Token(Token = "0x60159C6")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159C6 token=0x60159C6 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700381D")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60159C8")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159C8 token=0x60159C8 RVA=0x765DD0"); }
        }

        [Token(Token = "0x60159C2")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetItemsToHandover_003Ed__12(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159C2 token=0x60159C2 RVA=0x76B320");
        }

        [Token(Token = "0x60159C3")]
        [Address(RVA = "0x15198F0", Offset = "0x15182F0", VA = "0x1815198F0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159C3 token=0x60159C3 RVA=0x15198F0");
        }

        [Token(Token = "0x60159C4")]
        [Address(RVA = "0x15199C0", Offset = "0x15183C0", VA = "0x1815199C0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159C4 token=0x60159C4 RVA=0x15199C0");
        }

        [Token(Token = "0x60159C5")]
        [Address(RVA = "0x1519D10", Offset = "0x1518710", VA = "0x181519D10")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159C5 token=0x60159C5 RVA=0x1519D10");
        }

        [Token(Token = "0x60159C7")]
        [Address(RVA = "0x1519D70", Offset = "0x1518770", VA = "0x181519D70", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159C7 token=0x60159C7 RVA=0x1519D70");
        }

        [Token(Token = "0x60159C9")]
        [Address(RVA = "0x1519DB0", Offset = "0x15187B0", VA = "0x181519DB0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<Item> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EItem_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159C9 token=0x60159C9 RVA=0x1519DB0");
        }

        [Token(Token = "0x60159CA")]
        [Address(RVA = "0x1519DB0", Offset = "0x15187B0", VA = "0x181519DB0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159CA token=0x60159CA RVA=0x1519DB0");
        }
    }

    [Token(Token = "0x40122F6")]
    [FieldOffset(Offset = "0x150")]
    [SerializeField]
    private Vector3 _showPosition;

    [Token(Token = "0x40122F7")]
    [FieldOffset(Offset = "0x160")]
    private InventoryController _inventoryController;

    [Token(Token = "0x40122F8")]
    [FieldOffset(Offset = "0x168")]
    private IContainer _container;

    [Token(Token = "0x40122F9")]
    [FieldOffset(Offset = "0x170")]
    private ItemContext _itemContext;

    [Token(Token = "0x17003819")]
    public IContainer Container
    {
        [Token(Token = "0x60159B8")]
        [Address(RVA = "0x809770", Offset = "0x808170", VA = "0x180809770")]
        get
        {
            // Reimplemented token=0x060159B8 nativeRVA=0x809770.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._container;
        }
    }

    [Token(Token = "0x1700381A")]
    protected override int GridWidth
    {
        [Token(Token = "0x60159B9")]
        [Address(RVA = "0xDBAAC0", Offset = "0xDB94C0", VA = "0x180DBAAC0", Slot = "47")]
        get
        {
            // Reimplemented token=0x060159B9 nativeRVA=0xDBAAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 11;
        }
    }

    [Token(Token = "0x1700381B")]
    protected override int GridHeight
    {
        [Token(Token = "0x60159BA")]
        [Address(RVA = "0xF11F40", Offset = "0xF10940", VA = "0x180F11F40", Slot = "48")]
        get
        {
            // Reimplemented token=0x060159BA nativeRVA=0xF11F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return 13;
        }
    }

    [Token(Token = "0x60159BB")]
    [Address(RVA = "0x1519090", Offset = "0x1517A90", VA = "0x181519090")]
    public WindowContext Show(IContainer container, InventoryController controller, string localizationKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159BB token=0x60159BB RVA=0x1519090");
    }

    [Token(Token = "0x60159BC")]
    [Address(RVA = "0x15194C0", Offset = "0x1517EC0", VA = "0x1815194C0", Slot = "56")]
    protected override bool CheckForUpdateItemsRequirement(Item item, ItemAddress itemAddress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159BC token=0x60159BC RVA=0x15194C0");
    }

    [Token(Token = "0x60159BD")]
    [Address(RVA = "0x15195C0", Offset = "0x1517FC0", VA = "0x1815195C0", Slot = "55")]
    [IteratorStateMachine(typeof(_003CGetItemsToHandover_003Ed__12))]
    protected override IEnumerable<Item> GetItemsToHandover()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159BD token=0x60159BD RVA=0x15195C0");
    }

    [Token(Token = "0x60159BE")]
    [Address(RVA = "0x1519670", Offset = "0x1518070", VA = "0x181519670", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159BE token=0x60159BE RVA=0x1519670");
    }

    [Token(Token = "0x60159BF")]
    [Address(RVA = "0x1519760", Offset = "0x1518160", VA = "0x181519760")]
    public HandoverHideoutAreaStashItemsWindow()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159BF token=0x60159BF RVA=0x1519760");
    }

    [Token(Token = "0x60159C0")]
    [Address(RVA = "0x1519770", Offset = "0x1518170", VA = "0x181519770")]
    [CompilerGenerated]
    private void _003CShow_003Eb__10_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159C0 token=0x60159C0 RVA=0x1519770");
    }

    [Token(Token = "0x60159C1")]
    [Address(RVA = "0x1519890", Offset = "0x1518290", VA = "0x181519890")]
    [CompilerGenerated]
    private bool _003CCheckForUpdateItemsRequirement_003Eb__11_0(ItemAddress location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060159C1 token=0x60159C1 RVA=0x1519890");
    }
}

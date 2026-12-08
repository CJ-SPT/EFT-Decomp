// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace UI.Hideout;

[Token(Token = "0x2000FEA")]
public sealed class HideoutCustomizationSlotsGroupView : UIElement
{
    [Token(Token = "0x2000FEB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass5_0
    {
        [Token(Token = "0x4006333")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public HideoutCustomizationSlotsGroupView _003C_003E4__this;

        [Token(Token = "0x4006334")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Action<HideoutCustomizationOffer> slotClickHandler;

        [Token(Token = "0x4006335")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Func<Item, bool> _003C_003E9__0;

        [Token(Token = "0x6006B2B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass5_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B2B token=0x6006B2B RVA=0x6C2000");
        }

        [Token(Token = "0x6006B2C")]
        [Address(RVA = "0x2144D30", Offset = "0x2143730", VA = "0x182144D30")]
        internal bool _003CShow_003Eb__0(Item itemToTest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B2C token=0x6006B2C RVA=0x2144D30");
        }
    }

    [Token(Token = "0x2000FEC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass5_1
    {
        [Token(Token = "0x4006336")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Slot slot;

        [Token(Token = "0x4006337")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public HideoutCustomizationOffer offer;

        [Token(Token = "0x4006338")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public _003C_003Ec__DisplayClass5_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x6006B2D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass5_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B2D token=0x6006B2D RVA=0x6C2000");
        }

        [Token(Token = "0x6006B2E")]
        [Address(RVA = "0x2144DE0", Offset = "0x21437E0", VA = "0x182144DE0")]
        internal void _003CShow_003Eb__1(Item selectedItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B2E token=0x6006B2E RVA=0x2144DE0");
        }

        [Token(Token = "0x6006B2F")]
        [Address(RVA = "0x2144E50", Offset = "0x2143850", VA = "0x182144E50")]
        internal void _003CShow_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B2F token=0x6006B2F RVA=0x2144E50");
        }
    }

    [Token(Token = "0x2000FED")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass5_2
    {
        [Token(Token = "0x4006339")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public HideoutCustomizationSlotItemSelectionCell selector;

        [Token(Token = "0x6006B30")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass5_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B30 token=0x6006B30 RVA=0x6C2000");
        }

        [Token(Token = "0x6006B31")]
        [Address(RVA = "0x2144E90", Offset = "0x2143890", VA = "0x182144E90")]
        internal void _003CShow_003Eb__3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B31 token=0x6006B31 RVA=0x2144E90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000FEE")]
    [CompilerGenerated]
    private struct _003CShow_003Ed__5 : IAsyncStateMachine
    {
        [Token(Token = "0x400633A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400633B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400633C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public HideoutCustomizationSlotsGroupView _003C_003E4__this;

        [Token(Token = "0x400633D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Action<HideoutCustomizationOffer> slotClickHandler;

        [Token(Token = "0x400633E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Dictionary<HideoutCustomizationOffer, Slot> offerSlotAssociation;

        [Token(Token = "0x400633F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Action<ItemAddress, Item> onSlotItemSelectionChangedAction;

        [Token(Token = "0x4006340")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Func<Item, bool> canSelect;

        [Token(Token = "0x4006341")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private _003C_003Ec__DisplayClass5_0 _003C_003E8__1;

        [Token(Token = "0x4006342")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private Dictionary<HideoutCustomizationOffer, Slot>.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x4006343")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6006B32")]
        [Address(RVA = "0x2144F60", Offset = "0x2143960", VA = "0x182144F60", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B32 token=0x6006B32 RVA=0x2144F60");
        }

        [Token(Token = "0x6006B33")]
        [Address(RVA = "0x2145DA0", Offset = "0x21447A0", VA = "0x182145DA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B33 token=0x6006B33 RVA=0x2145DA0");
        }
    }

    [Token(Token = "0x400632E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private HideoutCustomizationSlotItemSelectionCell _itemSelectionCellTemplate;

    [Token(Token = "0x400632F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private Transform _cellsContainer;

    [Token(Token = "0x4006330")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private List<ItemSelectionCell> _selectionCells;

    [Token(Token = "0x4006331")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private Action<ItemAddress, Item> _onSlotItemSelectionChangedAction;

    [Token(Token = "0x4006332")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private Func<Item, bool> _canSelect;

    [Token(Token = "0x6006B26")]
    [Address(RVA = "0x21447D0", Offset = "0x21431D0", VA = "0x1821447D0")]
    [AsyncStateMachine(typeof(_003CShow_003Ed__5))]
    public Task Show(
        Dictionary<HideoutCustomizationOffer, Slot> offerSlotAssociation,
        Action<ItemAddress, Item> onSlotItemSelectionChangedAction,
        Func<Item, bool> canSelect,
        Action<HideoutCustomizationOffer> slotClickHandler
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B26 token=0x6006B26 RVA=0x21447D0");
    }

    [Token(Token = "0x6006B27")]
    [Address(RVA = "0x2144AF0", Offset = "0x21434F0", VA = "0x182144AF0")]
    public void SetInteractable(bool interactable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B27 token=0x6006B27 RVA=0x2144AF0");
    }

    [Token(Token = "0x6006B28")]
    [Address(RVA = "0x2144C70", Offset = "0x2143670", VA = "0x182144C70")]
    private void OnItemSelectionChanged(ItemAddress address, Item selectedItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B28 token=0x6006B28 RVA=0x2144C70");
    }

    [Token(Token = "0x6006B29")]
    [Address(RVA = "0x2144C90", Offset = "0x2143690", VA = "0x182144C90")]
    private bool CanSelect(Item itemToTest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B29 token=0x6006B29 RVA=0x2144C90");
    }

    [Token(Token = "0x6006B2A")]
    [Address(RVA = "0xBD6320", Offset = "0xBD4D20", VA = "0x180BD6320")]
    public HideoutCustomizationSlotsGroupView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B2A token=0x6006B2A RVA=0xBD6320");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x200260F")]
[UsedImplicitly]
public sealed class FuelSupplyPanel : AbstractPanel<List<FuelConsumption>>
{
    [Token(Token = "0x2002610")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x400D5C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public FuelSelectionCell selector;

        [Token(Token = "0x400D5C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public FuelSupplyPanel _003C_003E4__this;

        [Token(Token = "0x600EF16")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF16 token=0x600EF16 RVA=0x6C2000");
        }

        [Token(Token = "0x600EF17")]
        [Address(RVA = "0xD7B120", Offset = "0xD79B20", VA = "0x180D7B120")]
        internal bool _003CCreateViews_003Eb__0(Item itemToTest)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF17 token=0x600EF17 RVA=0xD7B120");
        }

        [Token(Token = "0x600EF18")]
        [Address(RVA = "0xD7B150", Offset = "0xD79B50", VA = "0x180D7B150")]
        internal void _003CCreateViews_003Eb__1(Item selectedItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF18 token=0x600EF18 RVA=0xD7B150");
        }

        [Token(Token = "0x600EF19")]
        [Address(RVA = "0xD7B180", Offset = "0xD79B80", VA = "0x180D7B180")]
        internal void _003CCreateViews_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF19 token=0x600EF19 RVA=0xD7B180");
        }
    }

    [Token(Token = "0x2002611")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x400D5C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public FuelSupplyPanel _003C_003E4__this;

        [Token(Token = "0x400D5C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ItemSelectionCell itemView;

        [Token(Token = "0x400D5C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BarterItem oldItem;

        [Token(Token = "0x600EF1A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF1A token=0x600EF1A RVA=0x6C2000");
        }

        [Token(Token = "0x600EF1B")]
        [Address(RVA = "0xD7B290", Offset = "0xD79C90", VA = "0x180D7B290")]
        internal void _003CCanSelect_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF1B token=0x600EF1B RVA=0xD7B290");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002612")]
    [CompilerGenerated]
    private struct _003CCreateViews_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x400D5C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D5C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D5CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IConsumer consumer;

        [Token(Token = "0x400D5CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public FuelSupplyPanel _003C_003E4__this;

        [Token(Token = "0x400D5CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003CnumberOfSlots_003E5__2;

        [Token(Token = "0x400D5CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        private int _003CslotIndex_003E5__3;

        [Token(Token = "0x400D5CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600EF1C")]
        [Address(RVA = "0xD7B4B0", Offset = "0xD79EB0", VA = "0x180D7B4B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF1C token=0x600EF1C RVA=0xD7B4B0");
        }

        [Token(Token = "0x600EF1D")]
        [Address(RVA = "0xD7BBC0", Offset = "0xD7A5C0", VA = "0x180D7BBC0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF1D token=0x600EF1D RVA=0xD7BBC0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002613")]
    [CompilerGenerated]
    private struct _003CShowContents_003Ed__9 : IAsyncStateMachine
    {
        [Token(Token = "0x400D5CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D5D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D5D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public FuelSupplyPanel _003C_003E4__this;

        [Token(Token = "0x400D5D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400D5D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

        [Token(Token = "0x600EF1E")]
        [Address(RVA = "0xD7BC20", Offset = "0xD7A620", VA = "0x180D7BC20", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF1E token=0x600EF1E RVA=0xD7BC20");
        }

        [Token(Token = "0x600EF1F")]
        [Address(RVA = "0xD7C110", Offset = "0xD7AB10", VA = "0x180D7C110", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF1F token=0x600EF1F RVA=0xD7C110");
        }
    }

    [Token(Token = "0x400D5BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private GameObject _header;

    [Token(Token = "0x400D5BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Transform _fuelTankListContainer;

    [Token(Token = "0x400D5BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private FuelSelectionCell _fuelTankTemplate;

    [Token(Token = "0x400D5BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private AreaBehaviour _behaviour;

    [Token(Token = "0x400D5C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private bool _isGeneratorOn;

    [Token(Token = "0x400D5C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private readonly Dictionary<ItemSelectionCell, BarterItem> _selectedItems;

    [Token(Token = "0x400D5C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private ItemSelectionCell[] _selectionCells;

    [Token(Token = "0x17002297")]
    private IConsumer Consumer
    {
        [Token(Token = "0x600EF0D")]
        [Address(RVA = "0xD7A1C0", Offset = "0xD78BC0", VA = "0x180D7A1C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF0D token=0x600EF0D RVA=0xD7A1C0"); }
    }

    [Token(Token = "0x600EF0E")]
    [Address(RVA = "0xD7A210", Offset = "0xD78C10", VA = "0x180D7A210", Slot = "21")]
    [AsyncStateMachine(typeof(_003CShowContents_003Ed__9))]
    public override Task ShowContents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF0E token=0x600EF0E RVA=0xD7A210");
    }

    [Token(Token = "0x600EF0F")]
    [Address(RVA = "0xD7A3C0", Offset = "0xD78DC0", VA = "0x180D7A3C0")]
    [AsyncStateMachine(typeof(_003CCreateViews_003Ed__10))]
    private Task CreateViews(IConsumer consumer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF0F token=0x600EF0F RVA=0xD7A3C0");
    }

    [Token(Token = "0x600EF10")]
    [Address(RVA = "0xD7A5D0", Offset = "0xD78FD0", VA = "0x180D7A5D0")]
    private bool CanSelect(ItemSelectionCell itemView, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF10 token=0x600EF10 RVA=0xD7A5D0");
    }

    [Token(Token = "0x600EF11")]
    [Address(RVA = "0xD7AA40", Offset = "0xD79440", VA = "0x180D7AA40")]
    private void OnItemSelectionChanged(ItemSelectionCell sender, Item selectedItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF11 token=0x600EF11 RVA=0xD7AA40");
    }

    [Token(Token = "0x600EF12")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    public override void SetInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF12 token=0x600EF12 RVA=0x6C2000");
    }

    [Token(Token = "0x600EF13")]
    [Address(RVA = "0xD7ADF0", Offset = "0xD797F0", VA = "0x180D7ADF0")]
    private void OnConsumableItemChangedHandler(Item item, int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF13 token=0x600EF13 RVA=0xD7ADF0");
    }

    [Token(Token = "0x600EF14")]
    [Address(RVA = "0xD7AF10", Offset = "0xD79910", VA = "0x180D7AF10", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF14 token=0x600EF14 RVA=0xD7AF10");
    }

    [Token(Token = "0x600EF15")]
    [Address(RVA = "0xD7B040", Offset = "0xD79A40", VA = "0x180D7B040")]
    public FuelSupplyPanel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EF15 token=0x600EF15 RVA=0xD7B040");
    }
}

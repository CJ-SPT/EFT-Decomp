// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Trading;

[Token(Token = "0x2002437")]
public sealed class FenceTrader
{
    [Serializable]
    [Token(Token = "0x2002438")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400CD6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400CD6B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<Trader, bool> _003C_003E9__11_0;

        [Token(Token = "0x400CD6C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Item, TradingItemReference> _003C_003E9__12_0;

        [Token(Token = "0x600E4AB")]
        [Address(RVA = "0xCB2690", Offset = "0xCB1090", VA = "0x180CB2690")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4AB token=0x600E4AB RVA=0xCB2690");
        }

        [Token(Token = "0x600E4AC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4AC token=0x600E4AC RVA=0x6C2000");
        }

        [Token(Token = "0x600E4AD")]
        [Address(RVA = "0xCB2730", Offset = "0xCB1130", VA = "0x180CB2730")]
        internal bool _003CInit_003Eb__11_0(Trader trader)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4AD token=0x600E4AD RVA=0xCB2730");
        }

        [Token(Token = "0x600E4AE")]
        [Address(RVA = "0xCAF370", Offset = "0xCADD70", VA = "0x180CAF370")]
        internal TradingItemReference _003CSellItems_003Eb__12_0(Item x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4AE token=0x600E4AE RVA=0xCAF370");
        }
    }

    [Token(Token = "0x2002439")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass12_0
    {
        [Token(Token = "0x400CD6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<bool> source;

        [Token(Token = "0x600E4AF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass12_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4AF token=0x600E4AF RVA=0x6C2000");
        }

        [Token(Token = "0x600E4B0")]
        [Address(RVA = "0xCB2760", Offset = "0xCB1160", VA = "0x180CB2760")]
        internal void _003CSellItems_003Eb__1(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4B0 token=0x600E4B0 RVA=0xCB2760");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200243A")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x400CD6E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CD6F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CD70")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public FenceTrader _003C_003E4__this;

        [Token(Token = "0x400CD71")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600E4B1")]
        [Address(RVA = "0xCB2800", Offset = "0xCB1200", VA = "0x180CB2800", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4B1 token=0x600E4B1 RVA=0xCB2800");
        }

        [Token(Token = "0x600E4B2")]
        [Address(RVA = "0xCB2D20", Offset = "0xCB1720", VA = "0x180CB2D20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4B2 token=0x600E4B2 RVA=0xCB2D20");
        }
    }

    [Token(Token = "0x400CD65")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action m_OnReadyStatusChanged;

    [Token(Token = "0x400CD66")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly ITradingSession _tradingSession;

    [Token(Token = "0x400CD67")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private Trader _fence;

    [Token(Token = "0x400CD68")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Assortment _fenceAssortment;

    [Token(Token = "0x400CD69")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private bool _ready;

    [Token(Token = "0x170020FD")]
    public bool Ready
    {
        [Token(Token = "0x600E4A6")]
        [Address(RVA = "0x70EAC0", Offset = "0x70D4C0", VA = "0x18070EAC0")]
        get
        {
            // Reimplemented token=0x0600E4A6 nativeRVA=0x70EAC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._ready;
        }
        [Token(Token = "0x600E4A7")]
        [Address(RVA = "0xCB1E40", Offset = "0xCB0840", VA = "0x180CB1E40")]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4A7 token=0x600E4A7 RVA=0xCB1E40"); }
    }

    [Token(Token = "0x14000290")]
    public event Action OnReadyStatusChanged
    {
        [Token(Token = "0x600E4A4")]
        [Address(RVA = "0xCB1C60", Offset = "0xCB0660", VA = "0x180CB1C60")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4A4 token=0x600E4A4 RVA=0xCB1C60"); }
        [Token(Token = "0x600E4A5")]
        [Address(RVA = "0xCB1D50", Offset = "0xCB0750", VA = "0x180CB1D50")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4A5 token=0x600E4A5 RVA=0xCB1D50"); }
    }

    [Token(Token = "0x600E4A8")]
    [Address(RVA = "0xCB1E70", Offset = "0xCB0870", VA = "0x180CB1E70")]
    public FenceTrader(ITradingSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4A8 token=0x600E4A8 RVA=0xCB1E70");
    }

    [Token(Token = "0x600E4A9")]
    [Address(RVA = "0xCB2110", Offset = "0xCB0B10", VA = "0x180CB2110")]
    [AsyncStateMachine(typeof(_003CInit_003Ed__11))]
    private Task Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4A9 token=0x600E4A9 RVA=0xCB2110");
    }

    [Token(Token = "0x600E4AA")]
    [Address(RVA = "0xCB22C0", Offset = "0xCB0CC0", VA = "0x180CB22C0")]
    public Task<bool> SellItems(IEnumerable<Item> items, int price)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E4AA token=0x600E4AA RVA=0xCB22C0");
    }
}

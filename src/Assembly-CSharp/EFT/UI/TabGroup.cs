// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.UI;

[Token(Token = "0x2003B45")]
public class TabGroup
{
    [Token(Token = "0x2003B46")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x2003B47")]
        private struct _003C_003CSelectionChangedHandler_003Eg__ChangeSelectionAsync_007C0_003Ed : IAsyncStateMachine
        {
            [Token(Token = "0x40131DE")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x40131DF")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncTaskMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x40131E0")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
            public _003C_003Ec__DisplayClass11_0 _003C_003E4__this;

            [Token(Token = "0x40131E1")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            private TaskAwaiter<bool> _003C_003Eu__1;

            [Token(Token = "0x60168C2")]
            [Address(RVA = "0x1680D60", Offset = "0x167F760", VA = "0x181680D60", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168C2 token=0x60168C2 RVA=0x1680D60");
            }

            [Token(Token = "0x60168C3")]
            [Address(RVA = "0x16810B0", Offset = "0x167FAB0", VA = "0x1816810B0", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168C3 token=0x60168C3 RVA=0x16810B0");
            }
        }

        [Token(Token = "0x40131DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TabGroup _003C_003E4__this;

        [Token(Token = "0x40131DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Tab tab;

        [Token(Token = "0x60168C0")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168C0 token=0x60168C0 RVA=0x6C2000");
        }

        [Token(Token = "0x60168C1")]
        [Address(RVA = "0x1680BB0", Offset = "0x167F5B0", VA = "0x181680BB0")]
        [AsyncStateMachine(typeof(_003C_003CSelectionChangedHandler_003Eg__ChangeSelectionAsync_007C0_003Ed))]
        internal Task _003CSelectionChangedHandler_003Eg__ChangeSelectionAsync_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168C1 token=0x60168C1 RVA=0x1680BB0");
        }
    }

    [Token(Token = "0x40131D7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    protected readonly Tab[] _tabs;

    [Token(Token = "0x40131D8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly bool _setAsLastSibling;

    [Token(Token = "0x40131D9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private Tab _initialTab;

    [Token(Token = "0x40131DA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Tab _selectedTab;

    [Token(Token = "0x40131DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private bool _isChangingSelection;

    [Token(Token = "0x170039B5")]
    public Tab SelectedTab
    {
        [Token(Token = "0x60168B6")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060168B6 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._selectedTab;
        }
    }

    [Token(Token = "0x170039B6")]
    public int SelectedTabIndex
    {
        [Token(Token = "0x60168B7")]
        [Address(RVA = "0x167FEE0", Offset = "0x167E8E0", VA = "0x18167FEE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168B7 token=0x60168B7 RVA=0x167FEE0"); }
    }

    [Token(Token = "0x60168B8")]
    [Address(RVA = "0x167FF30", Offset = "0x167E930", VA = "0x18167FF30")]
    public TabGroup(Tab[] tabs, Tab initialTab, bool setAsLastSibling = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168B8 token=0x60168B8 RVA=0x167FF30");
    }

    [Token(Token = "0x60168B9")]
    [Address(RVA = "0x1680110", Offset = "0x167EB10", VA = "0x181680110")]
    public void SelectTab(Tab tab)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168B9 token=0x60168B9 RVA=0x1680110");
    }

    [Token(Token = "0x60168BA")]
    [Address(RVA = "0x1680120", Offset = "0x167EB20", VA = "0x181680120")]
    private void SelectionChangedHandler(Tab tab, bool isSelected)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168BA token=0x60168BA RVA=0x1680120");
    }

    [Token(Token = "0x60168BB")]
    [Address(RVA = "0x1680470", Offset = "0x167EE70", VA = "0x181680470")]
    public void Show([CanBeNull] Tab tab, bool sendCallback = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168BB token=0x60168BB RVA=0x1680470");
    }

    [Token(Token = "0x60168BC")]
    [Address(RVA = "0x1680580", Offset = "0x167EF80", VA = "0x181680580", Slot = "4")]
    protected virtual void SelectTabInternal(Tab tab, bool sendCallback = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168BC token=0x60168BC RVA=0x1680580");
    }

    [Token(Token = "0x60168BD")]
    [Address(RVA = "0x1680940", Offset = "0x167F340", VA = "0x181680940", Slot = "5")]
    public virtual void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168BD token=0x60168BD RVA=0x1680940");
    }

    [Token(Token = "0x60168BE")]
    [Address(RVA = "0x14200A0", Offset = "0x141EAA0", VA = "0x1814200A0")]
    public Task<bool> TryHide()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168BE token=0x60168BE RVA=0x14200A0");
    }

    [Token(Token = "0x60168BF")]
    [Address(RVA = "0x1680A60", Offset = "0x167F460", VA = "0x181680A60")]
    public void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060168BF token=0x60168BF RVA=0x1680A60");
    }
}

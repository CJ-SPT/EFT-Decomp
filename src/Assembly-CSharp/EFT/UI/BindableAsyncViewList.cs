// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.Binding;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003C50")]
public sealed class BindableAsyncViewList<TItem, TView> : AsyncViewList<TItem, TView>
    where TView : IUIView
{
    [Serializable]
    [Token(Token = "0x2003C51")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4013802")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4013803")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<TItem, TItem> _003C_003E9__14_0;

        [Token(Token = "0x6016EF3")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EF3 token=0x6016EF3 RVA=unavailable");
        }

        [Token(Token = "0x6016EF4")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EF4 token=0x6016EF4 RVA=unavailable");
        }

        [Token(Token = "0x6016EF5")]
        internal TItem _003COrderViewList_003Eb__14_0(TItem x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EF5 token=0x6016EF5 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003C52")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x4013804")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BindableAsyncViewList<TItem, TView> _003C_003E4__this;

        [Token(Token = "0x4013805")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Func<TItem, TView> template;

        [Token(Token = "0x6016EF6")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EF6 token=0x6016EF6 RVA=unavailable");
        }

        [Token(Token = "0x6016EF7")]
        internal TView _003CInitImmediate_003Eg__ViewFactory_007C0(TItem item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EF7 token=0x6016EF7 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003C53")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__5 : IAsyncStateMachine
    {
        [Token(Token = "0x4013806")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4013807")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013808")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BindableAsyncViewList<TItem, TView> _003C_003E4__this;

        [Token(Token = "0x4013809")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IBindableList<TItem> items;

        [Token(Token = "0x401380A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Func<TItem, TView> template;

        [Token(Token = "0x401380B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Func<TItem, Transform> container;

        [Token(Token = "0x401380C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action<TItem, TView> showAction;

        [Token(Token = "0x401380D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6016EF8")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EF8 token=0x6016EF8 RVA=unavailable");
        }

        [Token(Token = "0x6016EF9")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EF9 token=0x6016EF9 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003C54")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x401380E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401380F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4013810")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public BindableAsyncViewList<TItem, TView> _003C_003E4__this;

        [Token(Token = "0x4013811")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IBindableList<TItem> items;

        [Token(Token = "0x4013812")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IComparer<TItem> comparer;

        [Token(Token = "0x4013813")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Func<TItem, TView> template;

        [Token(Token = "0x4013814")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Func<TItem, Transform> container;

        [Token(Token = "0x4013815")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action<TItem, TView> showAction;

        [Token(Token = "0x4013816")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6016EFA")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EFA token=0x6016EFA RVA=unavailable");
        }

        [Token(Token = "0x6016EFB")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EFB token=0x6016EFB RVA=unavailable");
        }
    }

    [Token(Token = "0x40137FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private IBindableList<TItem> _items;

    [Token(Token = "0x4013800")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private IComparer<TItem> _comparer;

    [Token(Token = "0x4013801")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<TItem> m_OnRemove;

    [Token(Token = "0x14000494")]
    public event Action<TItem> OnRemove
    {
        [Token(Token = "0x6016EE5")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EE5 token=0x6016EE5 RVA=unavailable"); }
        [Token(Token = "0x6016EE6")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EE6 token=0x6016EE6 RVA=unavailable"); }
    }

    [Token(Token = "0x6016EE7")]
    [AsyncStateMachine(typeof(BindableAsyncViewList<,>._003CInit_003Ed__5))]
    public Task Init(
        IBindableList<TItem> items,
        Func<TItem, TView> template,
        Func<TItem, Transform> container,
        Action<TItem, TView> showAction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EE7 token=0x6016EE7 RVA=unavailable");
    }

    [Token(Token = "0x6016EE8")]
    [AsyncStateMachine(typeof(BindableAsyncViewList<,>._003CInit_003Ed__6))]
    public Task Init(
        IBindableList<TItem> items,
        IComparer<TItem> comparer,
        Func<TItem, TView> template,
        Func<TItem, Transform> container,
        Action<TItem, TView> showAction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EE8 token=0x6016EE8 RVA=unavailable");
    }

    [Token(Token = "0x6016EE9")]
    public void InitImmediate(
        IBindableList<TItem> items,
        IComparer<TItem> comparer,
        Func<TItem, TView> template,
        Func<TItem, Transform> container,
        Action<TItem, TView> showAction
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EE9 token=0x6016EE9 RVA=unavailable");
    }

    [Token(Token = "0x6016EEA")]
    private void Initialize(IBindableList<TItem> items, IComparer<TItem> comparer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EEA token=0x6016EEA RVA=unavailable");
    }

    [Token(Token = "0x6016EEB")]
    private List<TItem> GetOrderedItems(IEnumerable<TItem> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EEB token=0x6016EEB RVA=unavailable");
    }

    [Token(Token = "0x6016EEC")]
    private void ItemAddedHandler(TItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EEC token=0x6016EEC RVA=unavailable");
    }

    [Token(Token = "0x6016EED")]
    private void ItemRemovedHandler(TItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EED token=0x6016EED RVA=unavailable");
    }

    [Token(Token = "0x6016EEE")]
    private void ItemsAddedHandler(IEnumerable<TItem> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EEE token=0x6016EEE RVA=unavailable");
    }

    [Token(Token = "0x6016EEF")]
    private void ItemsRemovedHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EEF token=0x6016EEF RVA=unavailable");
    }

    [Token(Token = "0x6016EF0")]
    public void OrderViewList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EF0 token=0x6016EF0 RVA=unavailable");
    }

    [Token(Token = "0x6016EF1")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EF1 token=0x6016EF1 RVA=unavailable");
    }

    [Token(Token = "0x6016EF2")]
    public BindableAsyncViewList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EF2 token=0x6016EF2 RVA=unavailable");
    }
}

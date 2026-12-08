// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003C46")]
public static class AsyncViewList
{
    [Token(Token = "0x40137CC")]
    public const float DEFAULT_FRAME_BUDGET_SHARE = 0.25f;

    [Token(Token = "0x40137CD")]
    private const double FALLBACK_FRAME_RATE = 60.0;

    [Token(Token = "0x6016EB2")]
    [Address(RVA = "0x1743050", Offset = "0x1741A50", VA = "0x181743050")]
    public static long GetFrameBudgetTicks(float frameShare)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EB2 token=0x6016EB2 RVA=0x1743050");
    }
}

[Token(Token = "0x2003C47")]
public class AsyncViewList<TItem, TView> : TemplateList<TItem, TView>
    where TView : IUIView
{
    [Token(Token = "0x2003C48")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x40137D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Func<TItem, TView> templateFactory;

        [Token(Token = "0x40137D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncViewList<TItem, TView> _003C_003E4__this;

        [Token(Token = "0x6016EBB")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EBB token=0x6016EBB RVA=unavailable");
        }

        [Token(Token = "0x6016EBC")]
        internal TView _003CInitAsync_003Eg__ViewFactory_007C0(TItem item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EBC token=0x6016EBC RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003C49")]
    [CompilerGenerated]
    private struct _003CCreateViews_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x40137D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40137D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40137D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncViewList<TItem, TView> _003C_003E4__this;

        [Token(Token = "0x40137D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6016EBD")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EBD token=0x6016EBD RVA=unavailable");
        }

        [Token(Token = "0x6016EBE")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EBE token=0x6016EBE RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003C4A")]
    [CompilerGenerated]
    private struct _003CInitAsync_003Ed__8 : IAsyncStateMachine
    {
        [Token(Token = "0x40137D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40137DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40137DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Func<TItem, TView> templateFactory;

        [Token(Token = "0x40137DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncViewList<TItem, TView> _003C_003E4__this;

        [Token(Token = "0x40137DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IEnumerable<TItem> items;

        [Token(Token = "0x40137DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Func<TItem, Transform> container;

        [Token(Token = "0x40137DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action<TItem, TView> showAction;

        [Token(Token = "0x40137E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float frameBudgetShare;

        [Token(Token = "0x40137E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6016EBF")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EBF token=0x6016EBF RVA=unavailable");
        }

        [Token(Token = "0x6016EC0")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EC0 token=0x6016EC0 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003C4B")]
    [CompilerGenerated]
    private struct _003CInitAsync_003Ed__9 : IAsyncStateMachine
    {
        [Token(Token = "0x40137E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40137E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40137E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncViewList<TItem, TView> _003C_003E4__this;

        [Token(Token = "0x40137E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public float frameBudgetShare;

        [Token(Token = "0x40137E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IEnumerable<TItem> items;

        [Token(Token = "0x40137E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Func<TItem, TView> viewProvider;

        [Token(Token = "0x40137E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Func<TItem, Transform> container;

        [Token(Token = "0x40137E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action<TItem, TView> showAction;

        [Token(Token = "0x40137EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action<TView> releaseView;

        [Token(Token = "0x40137EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6016EC1")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EC1 token=0x6016EC1 RVA=unavailable");
        }

        [Token(Token = "0x6016EC2")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EC2 token=0x6016EC2 RVA=unavailable");
        }
    }

    [Token(Token = "0x40137CE")]
    private const long VIEW_COST_SMOOTHING = 4L;

    [Token(Token = "0x40137CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private int _creationIndex;

    [Token(Token = "0x40137D0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private float _frameBudgetShare;

    [Token(Token = "0x40137D1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private long _averageViewCostTicks;

    [Token(Token = "0x40137D2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Task InitTask__BackingField;

    [Token(Token = "0x17003A49")]
    public Task InitTask
    {
        [Token(Token = "0x6016EB3")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EB3 token=0x6016EB3 RVA=unavailable"); }
        [Token(Token = "0x6016EB4")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EB4 token=0x6016EB4 RVA=unavailable"); }
    }

    [Token(Token = "0x6016EB5")]
    [AsyncStateMachine(typeof(AsyncViewList<,>._003CInitAsync_003Ed__8))]
    public Task InitAsync(
        IEnumerable<TItem> items,
        Func<TItem, TView> templateFactory,
        Func<TItem, Transform> container,
        Action<TItem, TView> showAction,
        float frameBudgetShare = 0f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EB5 token=0x6016EB5 RVA=unavailable");
    }

    [Token(Token = "0x6016EB6")]
    [AsyncStateMachine(typeof(AsyncViewList<,>._003CInitAsync_003Ed__9))]
    public Task InitAsync(
        IEnumerable<TItem> items,
        Func<TItem, TView> viewProvider,
        Func<TItem, Transform> container,
        Action<TItem, TView> showAction,
        Action<TView> releaseView,
        float frameBudgetShare
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EB6 token=0x6016EB6 RVA=unavailable");
    }

    [Token(Token = "0x6016EB7")]
    private void ItemsOrderChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EB7 token=0x6016EB7 RVA=unavailable");
    }

    [Token(Token = "0x6016EB8")]
    [AsyncStateMachine(typeof(AsyncViewList<,>._003CCreateViews_003Ed__11))]
    private Task CreateViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EB8 token=0x6016EB8 RVA=unavailable");
    }

    [Token(Token = "0x6016EB9")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EB9 token=0x6016EB9 RVA=unavailable");
    }

    [Token(Token = "0x6016EBA")]
    public AsyncViewList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016EBA token=0x6016EBA RVA=unavailable");
    }
}

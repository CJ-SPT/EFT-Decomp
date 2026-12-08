// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using DG.Tweening;
using Diz.Binding;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI;

[Token(Token = "0x20037A1")]
public abstract class EftScreenState : UIElement
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037A2")]
    [CompilerGenerated]
    private struct _003CChangeState_003Ed__23 : IAsyncStateMachine
    {
        [Token(Token = "0x4011E48")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011E49")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011E4A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftScreenState _003C_003E4__this;

        [Token(Token = "0x4011E4B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool enabled;

        [Token(Token = "0x4011E4C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Tween> _003C_003Eu__1;

        [Token(Token = "0x6015583")]
        [Address(RVA = "0x14B9AF0", Offset = "0x14B84F0", VA = "0x1814B9AF0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015583 token=0x6015583 RVA=0x14B9AF0");
        }

        [Token(Token = "0x6015584")]
        [Address(RVA = "0x14B9F30", Offset = "0x14B8930", VA = "0x1814B9F30", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015584 token=0x6015584 RVA=0x14B9F30");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037A3")]
    [CompilerGenerated]
    private struct _003CHideState_003Ed__22 : IAsyncStateMachine
    {
        [Token(Token = "0x4011E4D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011E4E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011E4F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftScreenState _003C_003E4__this;

        [Token(Token = "0x4011E50")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015585")]
        [Address(RVA = "0x14B9F90", Offset = "0x14B8990", VA = "0x1814B9F90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015585 token=0x6015585 RVA=0x14B9F90");
        }

        [Token(Token = "0x6015586")]
        [Address(RVA = "0x14BA290", Offset = "0x14B8C90", VA = "0x1814BA290", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015586 token=0x6015586 RVA=0x14BA290");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20037A4")]
    [CompilerGenerated]
    private struct _003CShowState_003Ed__21 : IAsyncStateMachine
    {
        [Token(Token = "0x4011E51")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4011E52")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4011E53")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftScreenState _003C_003E4__this;

        [Token(Token = "0x4011E54")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6015587")]
        [Address(RVA = "0x14BA2F0", Offset = "0x14B8CF0", VA = "0x1814BA2F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015587 token=0x6015587 RVA=0x14BA2F0");
        }

        [Token(Token = "0x6015588")]
        [Address(RVA = "0x14BA5D0", Offset = "0x14B8FD0", VA = "0x1814BA5D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015588 token=0x6015588 RVA=0x14BA5D0");
        }
    }

    [Token(Token = "0x4011E44")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    protected CanvasGroup _stateCanvasGroup;

    [Token(Token = "0x4011E45")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private bool _stateReady;

    [Token(Token = "0x4011E46")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    protected readonly CompositeDisposable _compositeDisposable;

    [Token(Token = "0x4011E47")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private Action<bool> m_OnStateReady;

    [Token(Token = "0x170037B8")]
    public virtual bool StateReady
    {
        [Token(Token = "0x6015571")]
        [Address(RVA = "0xA8CCC0", Offset = "0xA8B6C0", VA = "0x180A8CCC0", Slot = "19")]
        get
        {
            // Reimplemented token=0x06015571 nativeRVA=0xA8CCC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._stateReady;
        }
        [Token(Token = "0x6015572")]
        [Address(RVA = "0x14B8F90", Offset = "0x14B7990", VA = "0x1814B8F90", Slot = "20")]
        protected set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015572 token=0x6015572 RVA=0x14B8F90"); }
    }

    [Token(Token = "0x170037B9")]
    public virtual bool ShowNextButtonWhenNotReady
    {
        [Token(Token = "0x6015576")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "21")]
        get
        {
            // Reimplemented token=0x06015576 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x170037BA")]
    public virtual string NextButtonDisabledTooltip
    {
        [Token(Token = "0x6015577")]
        [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015577 token=0x6015577 RVA=0xA8D1C0"); }
    }

    [Token(Token = "0x170037BB")]
    protected virtual float TransitionDuration
    {
        [Token(Token = "0x6015578")]
        [Address(RVA = "0x14B9230", Offset = "0x14B7C30", VA = "0x1814B9230", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015578 token=0x6015578 RVA=0x14B9230"); }
    }

    [Token(Token = "0x170037BC")]
    protected virtual float PreviewAnimationDuration
    {
        [Token(Token = "0x6015579")]
        [Address(RVA = "0x6C37D0", Offset = "0x6C21D0", VA = "0x1806C37D0", Slot = "24")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015579 token=0x6015579 RVA=0x6C37D0"); }
    }

    [Token(Token = "0x170037BD")]
    protected CanvasGroup StateCanvasGroup
    {
        [Token(Token = "0x601557A")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        get
        {
            // Reimplemented token=0x0601557A nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._stateCanvasGroup;
        }
    }

    [Token(Token = "0x1400043C")]
    public event Action<bool> OnStateReady
    {
        [Token(Token = "0x6015573")]
        [Address(RVA = "0x14B8FC0", Offset = "0x14B79C0", VA = "0x1814B8FC0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015573 token=0x6015573 RVA=0x14B8FC0"); }
        [Token(Token = "0x6015574")]
        [Address(RVA = "0x14B90E0", Offset = "0x14B7AE0", VA = "0x1814B90E0")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015574 token=0x6015574 RVA=0x14B90E0"); }
    }

    [Token(Token = "0x6015575")]
    [Address(RVA = "0x14B9200", Offset = "0x14B7C00", VA = "0x1814B9200")]
    protected void NotifyStateChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015575 token=0x6015575 RVA=0x14B9200");
    }

    [Token(Token = "0x601557B")]
    [Address(RVA = "0x14B9240", Offset = "0x14B7C40", VA = "0x1814B9240", Slot = "25")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601557B token=0x601557B RVA=0x14B9240");
    }

    [Token(Token = "0x601557C")]
    [Address(RVA = "0x14B9330", Offset = "0x14B7D30", VA = "0x1814B9330", Slot = "26")]
    [AsyncStateMachine(typeof(_003CShowState_003Ed__21))]
    public virtual Task ShowState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601557C token=0x601557C RVA=0x14B9330");
    }

    [Token(Token = "0x601557D")]
    [Address(RVA = "0x14B94E0", Offset = "0x14B7EE0", VA = "0x1814B94E0", Slot = "27")]
    [AsyncStateMachine(typeof(_003CHideState_003Ed__22))]
    public virtual Task HideState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601557D token=0x601557D RVA=0x14B94E0");
    }

    [Token(Token = "0x601557E")]
    [Address(RVA = "0x14B9690", Offset = "0x14B8090", VA = "0x1814B9690", Slot = "28")]
    [AsyncStateMachine(typeof(_003CChangeState_003Ed__23))]
    protected virtual Task ChangeState(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601557E token=0x601557E RVA=0x14B9690");
    }

    [Token(Token = "0x601557F")]
    [Address(RVA = "0x14B9850", Offset = "0x14B8250", VA = "0x1814B9850")]
    protected void SubscribeVisibleEvent(UnityEvent unityEvent, UnityAction handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601557F token=0x601557F RVA=0x14B9850");
    }

    [Token(Token = "0x6015580")]
    protected void SubscribeVisibleEvent<T>(IBindableEvent<T> bindableEvent, Action<T> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015580 token=0x6015580 RVA=unavailable");
    }

    [Token(Token = "0x6015581")]
    [Address(RVA = "0x14B9880", Offset = "0x14B8280", VA = "0x1814B9880", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015581 token=0x6015581 RVA=0x14B9880");
    }

    [Token(Token = "0x6015582")]
    [Address(RVA = "0x14B99F0", Offset = "0x14B83F0", VA = "0x1814B99F0")]
    protected EftScreenState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015582 token=0x6015582 RVA=0x14B99F0");
    }
}

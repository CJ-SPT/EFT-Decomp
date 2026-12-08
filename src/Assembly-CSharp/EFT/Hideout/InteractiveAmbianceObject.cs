// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.Hideout;

[Token(Token = "0x20024B6")]
public class InteractiveAmbianceObject<T> : AmbianceObject<T>, IInteractiveAmbianceObject
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024B7")]
    [CompilerGenerated]
    private struct _003CInteract_003Ed__23 : IAsyncStateMachine
    {
        [Token(Token = "0x400CF6D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CF6E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CF6F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public InteractiveAmbianceObject<T> _003C_003E4__this;

        [Token(Token = "0x400CF70")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600E72D")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E72D token=0x600E72D RVA=unavailable");
        }

        [Token(Token = "0x600E72E")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E72E token=0x600E72E RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20024B8")]
    [CompilerGenerated]
    private struct _003CPerformInteraction_003Ed__24 : IAsyncStateMachine
    {
        [Token(Token = "0x400CF71")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CF72")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400CF73")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ELightStatus status;

        [Token(Token = "0x400CF74")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public InteractiveAmbianceObject<T> _003C_003E4__this;

        [Token(Token = "0x400CF75")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600E72F")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E72F token=0x600E72F RVA=unavailable");
        }

        [Token(Token = "0x600E730")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E730 token=0x600E730 RVA=unavailable");
        }
    }

    [Token(Token = "0x400CF67")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _immediateInteraction;

    [Token(Token = "0x400CF68")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private bool _firstCall;

    [Token(Token = "0x400CF69")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private ELightStatus PreviousStatus__BackingField;

    [Token(Token = "0x400CF6A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private ELightStatus CurrentStatus__BackingField;

    [Token(Token = "0x400CF6B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private bool Enabled__BackingField;

    [Token(Token = "0x400CF6C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private bool Active__BackingField;

    [Token(Token = "0x17002163")]
    protected ELightStatus PreviousStatus
    {
        [Token(Token = "0x600E71D")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E71D token=0x600E71D RVA=unavailable"); }
        [Token(Token = "0x600E71E")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E71E token=0x600E71E RVA=unavailable"); }
    }

    [Token(Token = "0x17002164")]
    protected ELightStatus CurrentStatus
    {
        [Token(Token = "0x600E71F")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E71F token=0x600E71F RVA=unavailable"); }
        [Token(Token = "0x600E720")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E720 token=0x600E720 RVA=unavailable"); }
    }

    [Token(Token = "0x17002165")]
    public ELightStatus CombinedStatus
    {
        [Token(Token = "0x600E721")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E721 token=0x600E721 RVA=unavailable"); }
    }

    [Token(Token = "0x17002166")]
    public bool Enabled
    {
        [Token(Token = "0x600E722")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E722 token=0x600E722 RVA=unavailable"); }
        [Token(Token = "0x600E723")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E723 token=0x600E723 RVA=unavailable"); }
    }

    [Token(Token = "0x17002167")]
    public bool Active
    {
        [Token(Token = "0x600E724")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E724 token=0x600E724 RVA=unavailable"); }
        [Token(Token = "0x600E725")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E725 token=0x600E725 RVA=unavailable"); }
    }

    [Token(Token = "0x600E726")]
    public void SetEnable(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E726 token=0x600E726 RVA=unavailable");
    }

    [Token(Token = "0x600E727")]
    protected virtual void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E727 token=0x600E727 RVA=unavailable");
    }

    [Token(Token = "0x600E728")]
    protected virtual void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E728 token=0x600E728 RVA=unavailable");
    }

    [Token(Token = "0x600E729")]
    [AsyncStateMachine(typeof(InteractiveAmbianceObject<>._003CInteract_003Ed__23))]
    protected void Interact()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E729 token=0x600E729 RVA=unavailable");
    }

    [Token(Token = "0x600E72A")]
    [AsyncStateMachine(typeof(InteractiveAmbianceObject<>._003CPerformInteraction_003Ed__24))]
    public override Task<bool> PerformInteraction(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E72A token=0x600E72A RVA=unavailable");
    }

    [Token(Token = "0x600E72B")]
    public InteractiveAmbianceObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E72B token=0x600E72B RVA=unavailable");
    }

    [Token(Token = "0x600E72C")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task<bool> _003C_003En__0(ELightStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E72C token=0x600E72C RVA=unavailable");
    }
}

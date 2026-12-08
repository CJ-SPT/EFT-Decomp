// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.UI;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001E71")]
public sealed class AFKMonitor
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E72")]
    [CompilerGenerated]
    private struct _003CAwaitInput_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x400B272")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B273")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<bool> _003C_003Et__builder;

        [Token(Token = "0x400B274")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B275")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public AFKMonitor _003C_003E4__this;

        [Token(Token = "0x400B276")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private double _003ClastInputTime_003E5__2;

        [Token(Token = "0x400B277")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600C581")]
        [Address(RVA = "0xA17230", Offset = "0xA15C30", VA = "0x180A17230", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C581 token=0x600C581 RVA=0xA17230");
        }

        [Token(Token = "0x600C582")]
        [Address(RVA = "0xA176C0", Offset = "0xA160C0", VA = "0x180A176C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C582 token=0x600C582 RVA=0xA176C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001E73")]
    [CompilerGenerated]
    private struct _003CStartWaiting_003Ed__8 : IAsyncStateMachine
    {
        [Token(Token = "0x400B278")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B279")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B27A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AFKMonitor _003C_003E4__this;

        [Token(Token = "0x400B27B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600C583")]
        [Address(RVA = "0xA17730", Offset = "0xA16130", VA = "0x180A17730", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C583 token=0x600C583 RVA=0xA17730");
        }

        [Token(Token = "0x600C584")]
        [Address(RVA = "0xA17B60", Offset = "0xA16560", VA = "0x180A17B60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C584 token=0x600C584 RVA=0xA17B60");
        }
    }

    [Token(Token = "0x400B26C")]
    private const int TIME_TO_CANCEL_SECONDS = 30;

    [Token(Token = "0x400B26D")]
    private const string AFK_ERROR_HEADER = "Errors/AFKQuitHeader";

    [Token(Token = "0x400B26E")]
    private const string AFK_ERROR_TEXT = "Errors/AFKQuitText";

    [Token(Token = "0x400B26F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private float _afkTimeout;

    [Token(Token = "0x400B270")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private CancellationTokenSource _cancellationSource;

    [Token(Token = "0x400B271")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private ErrorWindowContext _errorWindowContext;

    [Token(Token = "0x600C577")]
    [Address(RVA = "0xA164D0", Offset = "0xA14ED0", VA = "0x180A164D0")]
    public void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C577 token=0x600C577 RVA=0xA164D0");
    }

    [Token(Token = "0x600C578")]
    [Address(RVA = "0xA16850", Offset = "0xA15250", VA = "0x180A16850")]
    public void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C578 token=0x600C578 RVA=0xA16850");
    }

    [Token(Token = "0x600C579")]
    [Address(RVA = "0xA169C0", Offset = "0xA153C0", VA = "0x180A169C0")]
    [AsyncStateMachine(typeof(_003CStartWaiting_003Ed__8))]
    private Task StartWaiting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C579 token=0x600C579 RVA=0xA169C0");
    }

    [Token(Token = "0x600C57A")]
    [Address(RVA = "0xA16B70", Offset = "0xA15570", VA = "0x180A16B70")]
    private void TryQuitApplication()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C57A token=0x600C57A RVA=0xA16B70");
    }

    [Token(Token = "0x600C57B")]
    [Address(RVA = "0xA16E30", Offset = "0xA15830", VA = "0x180A16E30")]
    private void QuitApplication()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C57B token=0x600C57B RVA=0xA16E30");
    }

    [Token(Token = "0x600C57C")]
    [Address(RVA = "0xA16E80", Offset = "0xA15880", VA = "0x180A16E80")]
    [AsyncStateMachine(typeof(_003CAwaitInput_003Ed__11))]
    private Task<bool> AwaitInput(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C57C token=0x600C57C RVA=0xA16E80");
    }

    [Token(Token = "0x600C57D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public AFKMonitor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C57D token=0x600C57D RVA=0x6C2000");
    }

    [Token(Token = "0x600C57E")]
    [Address(RVA = "0xA17070", Offset = "0xA15A70", VA = "0x180A17070")]
    [CompilerGenerated]
    private void _003CTryQuitApplication_003Eg__AcceptHandler_007C9_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C57E token=0x600C57E RVA=0xA17070");
    }

    [Token(Token = "0x600C57F")]
    [Address(RVA = "0xA170C0", Offset = "0xA15AC0", VA = "0x180A170C0")]
    [CompilerGenerated]
    private void _003CTryQuitApplication_003Eg__DeclineHandler_007C9_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C57F token=0x600C57F RVA=0xA170C0");
    }

    [Token(Token = "0x600C580")]
    [Address(RVA = "0xA170E0", Offset = "0xA15AE0", VA = "0x180A170E0")]
    [CompilerGenerated]
    private void _003CTryQuitApplication_003Eg__CloseHandler_007C9_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C580 token=0x600C580 RVA=0xA170E0");
    }
}

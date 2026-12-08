// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.Hideout.ShootingRange;

[Token(Token = "0x20026E2")]
public class PopperTargetUnfoldScenario : TargetScenario
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026E3")]
    [CompilerGenerated]
    private struct _003CStart_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x400D9BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D9C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D9C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PopperTargetUnfoldScenario _003C_003E4__this;

        [Token(Token = "0x400D9C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400D9C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F355")]
        [Address(RVA = "0xDEDE80", Offset = "0xDEC880", VA = "0x180DEDE80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F355 token=0x600F355 RVA=0xDEDE80");
        }

        [Token(Token = "0x600F356")]
        [Address(RVA = "0xDEE290", Offset = "0xDECC90", VA = "0x180DEE290", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F356 token=0x600F356 RVA=0xDEE290");
        }
    }

    [Token(Token = "0x400D9BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private PopperTargets _targets;

    [Token(Token = "0x600F352")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
    public PopperTargetUnfoldScenario(PopperTargets targets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F352 token=0x600F352 RVA=0x7D5EE0");
    }

    [Token(Token = "0x600F353")]
    [Address(RVA = "0xDEDC80", Offset = "0xDEC680", VA = "0x180DEDC80", Slot = "4")]
    [AsyncStateMachine(typeof(_003CStart_003Ed__2))]
    public override Task Start(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F353 token=0x600F353 RVA=0xDEDC80");
    }

    [Token(Token = "0x600F354")]
    [Address(RVA = "0xDE9710", Offset = "0xDE8110", VA = "0x180DE9710")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F354 token=0x600F354 RVA=0xDE9710");
    }
}

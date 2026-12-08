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

[Token(Token = "0x20026F2")]
public class RailTargetFoldScenario : TargetScenario
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026F3")]
    [CompilerGenerated]
    private struct _003CStart_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x400DA11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DA12")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DA13")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RailTargetFoldScenario _003C_003E4__this;

        [Token(Token = "0x400DA14")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400DA15")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F386")]
        [Address(RVA = "0xDF3080", Offset = "0xDF1A80", VA = "0x180DF3080", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F386 token=0x600F386 RVA=0xDF3080");
        }

        [Token(Token = "0x600F387")]
        [Address(RVA = "0xDF3660", Offset = "0xDF2060", VA = "0x180DF3660", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F387 token=0x600F387 RVA=0xDF3660");
        }
    }

    [Token(Token = "0x400DA10")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private RailTargets _targets;

    [Token(Token = "0x600F383")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
    public RailTargetFoldScenario(RailTargets targets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F383 token=0x600F383 RVA=0x7D5EE0");
    }

    [Token(Token = "0x600F384")]
    [Address(RVA = "0xDF2E80", Offset = "0xDF1880", VA = "0x180DF2E80", Slot = "4")]
    [AsyncStateMachine(typeof(_003CStart_003Ed__2))]
    public override Task Start(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F384 token=0x600F384 RVA=0xDF2E80");
    }

    [Token(Token = "0x600F385")]
    [Address(RVA = "0xDE9710", Offset = "0xDE8110", VA = "0x180DE9710")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F385 token=0x600F385 RVA=0xDE9710");
    }
}

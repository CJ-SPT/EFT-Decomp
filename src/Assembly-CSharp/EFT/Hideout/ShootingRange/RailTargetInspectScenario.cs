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

[Token(Token = "0x20026F4")]
public class RailTargetInspectScenario : TargetScenario
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026F5")]
    [CompilerGenerated]
    private struct _003CStart_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x400DA17")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DA18")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DA19")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RailTargetInspectScenario _003C_003E4__this;

        [Token(Token = "0x400DA1A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400DA1B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F38B")]
        [Address(RVA = "0xDF38C0", Offset = "0xDF22C0", VA = "0x180DF38C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F38B token=0x600F38B RVA=0xDF38C0");
        }

        [Token(Token = "0x600F38C")]
        [Address(RVA = "0xDF3FF0", Offset = "0xDF29F0", VA = "0x180DF3FF0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F38C token=0x600F38C RVA=0xDF3FF0");
        }
    }

    [Token(Token = "0x400DA16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private RailTargets _targets;

    [Token(Token = "0x600F388")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
    public RailTargetInspectScenario(RailTargets targets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F388 token=0x600F388 RVA=0x7D5EE0");
    }

    [Token(Token = "0x600F389")]
    [Address(RVA = "0xDF36C0", Offset = "0xDF20C0", VA = "0x180DF36C0", Slot = "4")]
    [AsyncStateMachine(typeof(_003CStart_003Ed__2))]
    public override Task Start(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F389 token=0x600F389 RVA=0xDF36C0");
    }

    [Token(Token = "0x600F38A")]
    [Address(RVA = "0xDE9710", Offset = "0xDE8110", VA = "0x180DE9710")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F38A token=0x600F38A RVA=0xDE9710");
    }
}

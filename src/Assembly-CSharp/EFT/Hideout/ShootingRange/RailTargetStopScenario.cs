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

[Token(Token = "0x20026F8")]
public class RailTargetStopScenario : TargetScenario
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026F9")]
    [CompilerGenerated]
    private struct _003CStart_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x400DA23")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DA24")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DA25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RailTargetStopScenario _003C_003E4__this;

        [Token(Token = "0x400DA26")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400DA27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F395")]
        [Address(RVA = "0xDF4BE0", Offset = "0xDF35E0", VA = "0x180DF4BE0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F395 token=0x600F395 RVA=0xDF4BE0");
        }

        [Token(Token = "0x600F396")]
        [Address(RVA = "0xDF4FF0", Offset = "0xDF39F0", VA = "0x180DF4FF0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F396 token=0x600F396 RVA=0xDF4FF0");
        }
    }

    [Token(Token = "0x400DA22")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private RailTargets _targets;

    [Token(Token = "0x600F392")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
    public RailTargetStopScenario(RailTargets targets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F392 token=0x600F392 RVA=0x7D5EE0");
    }

    [Token(Token = "0x600F393")]
    [Address(RVA = "0xDF49E0", Offset = "0xDF33E0", VA = "0x180DF49E0", Slot = "4")]
    [AsyncStateMachine(typeof(_003CStart_003Ed__2))]
    public override Task Start(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F393 token=0x600F393 RVA=0xDF49E0");
    }

    [Token(Token = "0x600F394")]
    [Address(RVA = "0xDE9710", Offset = "0xDE8110", VA = "0x180DE9710")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F394 token=0x600F394 RVA=0xDE9710");
    }
}

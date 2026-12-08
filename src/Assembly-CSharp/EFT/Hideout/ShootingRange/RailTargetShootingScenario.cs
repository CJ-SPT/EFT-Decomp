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

[Token(Token = "0x20026F6")]
public class RailTargetShootingScenario : TargetScenario
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026F7")]
    [CompilerGenerated]
    private struct _003CStart_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x400DA1D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400DA1E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400DA1F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RailTargetShootingScenario _003C_003E4__this;

        [Token(Token = "0x400DA20")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400DA21")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F390")]
        [Address(RVA = "0xDF4250", Offset = "0xDF2C50", VA = "0x180DF4250", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F390 token=0x600F390 RVA=0xDF4250");
        }

        [Token(Token = "0x600F391")]
        [Address(RVA = "0xDF4980", Offset = "0xDF3380", VA = "0x180DF4980", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F391 token=0x600F391 RVA=0xDF4980");
        }
    }

    [Token(Token = "0x400DA1C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private RailTargets _targets;

    [Token(Token = "0x600F38D")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
    public RailTargetShootingScenario(RailTargets targets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F38D token=0x600F38D RVA=0x7D5EE0");
    }

    [Token(Token = "0x600F38E")]
    [Address(RVA = "0xDF4050", Offset = "0xDF2A50", VA = "0x180DF4050", Slot = "4")]
    [AsyncStateMachine(typeof(_003CStart_003Ed__2))]
    public override Task Start(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F38E token=0x600F38E RVA=0xDF4050");
    }

    [Token(Token = "0x600F38F")]
    [Address(RVA = "0xDE9710", Offset = "0xDE8110", VA = "0x180DE9710")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F38F token=0x600F38F RVA=0xDE9710");
    }
}

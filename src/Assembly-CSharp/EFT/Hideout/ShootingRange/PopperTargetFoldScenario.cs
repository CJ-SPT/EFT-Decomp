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

[Token(Token = "0x20026DB")]
public class PopperTargetFoldScenario : TargetScenario
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20026DC")]
    [CompilerGenerated]
    private struct _003CStart_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x400D9A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400D9A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400D9A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PopperTargetFoldScenario _003C_003E4__this;

        [Token(Token = "0x400D9A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x400D9A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600F342")]
        [Address(RVA = "0xDEBF50", Offset = "0xDEA950", VA = "0x180DEBF50", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F342 token=0x600F342 RVA=0xDEBF50");
        }

        [Token(Token = "0x600F343")]
        [Address(RVA = "0xDEC360", Offset = "0xDEAD60", VA = "0x180DEC360", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F343 token=0x600F343 RVA=0xDEC360");
        }
    }

    [Token(Token = "0x400D9A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private PopperTargets _targets;

    [Token(Token = "0x600F33F")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0")]
    public PopperTargetFoldScenario(PopperTargets targets)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F33F token=0x600F33F RVA=0x7D5EE0");
    }

    [Token(Token = "0x600F340")]
    [Address(RVA = "0xDEBD50", Offset = "0xDEA750", VA = "0x180DEBD50", Slot = "4")]
    [AsyncStateMachine(typeof(_003CStart_003Ed__2))]
    public override Task Start(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F340 token=0x600F340 RVA=0xDEBD50");
    }

    [Token(Token = "0x600F341")]
    [Address(RVA = "0xDE9710", Offset = "0xDE8110", VA = "0x180DE9710")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0(CancellationToken token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F341 token=0x600F341 RVA=0xDE9710");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x20001E3")]
public class DebugLootingNode : BaseNode<CoreActionResultParams>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20001E4")]
    [CompilerGenerated]
    private struct _003CInternalPhase_003Ed__7 : IAsyncStateMachine
    {
        [Token(Token = "0x400094D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400094E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400094F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int number;

        [Token(Token = "0x4000950")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6000AE2")]
        [Address(RVA = "0x1E6E2C0", Offset = "0x1E6CCC0", VA = "0x181E6E2C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AE2 token=0x6000AE2 RVA=0x1E6E2C0");
        }

        [Token(Token = "0x6000AE3")]
        [Address(RVA = "0x1E6E7C0", Offset = "0x1E6D1C0", VA = "0x181E6E7C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AE3 token=0x6000AE3 RVA=0x1E6E7C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20001E5")]
    [CompilerGenerated]
    private struct _003CLootingProcess_003Ed__5 : IAsyncStateMachine
    {
        [Token(Token = "0x4000951")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000952")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4000953")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public DebugLootingNode _003C_003E4__this;

        [Token(Token = "0x4000954")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6000AE4")]
        [Address(RVA = "0x1E6E820", Offset = "0x1E6D220", VA = "0x181E6E820", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AE4 token=0x6000AE4 RVA=0x1E6E820");
        }

        [Token(Token = "0x6000AE5")]
        [Address(RVA = "0x1E6F110", Offset = "0x1E6DB10", VA = "0x181E6F110", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AE5 token=0x6000AE5 RVA=0x1E6F110");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20001E6")]
    [CompilerGenerated]
    private struct _003CPhase_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x4000955")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000956")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4000957")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int number;

        [Token(Token = "0x4000958")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public DebugLootingNode _003C_003E4__this;

        [Token(Token = "0x4000959")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6000AE6")]
        [Address(RVA = "0x1E6F170", Offset = "0x1E6DB70", VA = "0x181E6F170", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AE6 token=0x6000AE6 RVA=0x1E6F170");
        }

        [Token(Token = "0x6000AE7")]
        [Address(RVA = "0x1E6F740", Offset = "0x1E6E140", VA = "0x181E6F740", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AE7 token=0x6000AE7 RVA=0x1E6F740");
        }
    }

    [Token(Token = "0x400094A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private CancellationTokenSource _tokenSource;

    [Token(Token = "0x400094B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private int _index;

    [Token(Token = "0x400094C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private Task _task;

    [Token(Token = "0x6000ADD")]
    [Address(RVA = "0x1E6D9A0", Offset = "0x1E6C3A0", VA = "0x181E6D9A0")]
    public DebugLootingNode(BotOwner bot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ADD token=0x6000ADD RVA=0x1E6D9A0");
    }

    [Token(Token = "0x6000ADE")]
    [Address(RVA = "0x1E6DA30", Offset = "0x1E6C430", VA = "0x181E6DA30", Slot = "7")]
    public override void UpdateNodeByBrain(CoreActionResultParams data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ADE token=0x6000ADE RVA=0x1E6DA30");
    }

    [Token(Token = "0x6000ADF")]
    [Address(RVA = "0x1E6DE00", Offset = "0x1E6C800", VA = "0x181E6DE00")]
    [AsyncStateMachine(typeof(_003CLootingProcess_003Ed__5))]
    public Task LootingProcess()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000ADF token=0x6000ADF RVA=0x1E6DE00");
    }

    [Token(Token = "0x6000AE0")]
    [Address(RVA = "0x1E6DFB0", Offset = "0x1E6C9B0", VA = "0x181E6DFB0")]
    [AsyncStateMachine(typeof(_003CPhase_003Ed__6))]
    private Task Phase(int number)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AE0 token=0x6000AE0 RVA=0x1E6DFB0");
    }

    [Token(Token = "0x6000AE1")]
    [Address(RVA = "0x1E6E170", Offset = "0x1E6CB70", VA = "0x181E6E170")]
    [AsyncStateMachine(typeof(_003CInternalPhase_003Ed__7))]
    private Task InternalPhase(int number)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000AE1 token=0x6000AE1 RVA=0x1E6E170");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B16")]
public sealed class LastFoundCompletableStorage : IDisposable
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001B17")]
    [CompilerGenerated]
    private struct _003C_003CSetLastFoundCompletable_003Eg__ClearLastFoundTape_007C3_0_003Ed : IAsyncStateMachine
    {
        [Token(Token = "0x4009DD5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4009DD6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4009DD7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public LastFoundCompletableStorage _003C_003E4__this;

        [Token(Token = "0x4009DD8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationToken _003Ctoken_003E5__2;

        [Token(Token = "0x4009DD9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600B1D7")]
        [Address(RVA = "0x823D20", Offset = "0x822720", VA = "0x180823D20", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1D7 token=0x600B1D7 RVA=0x823D20");
        }

        [Token(Token = "0x600B1D8")]
        [Address(RVA = "0x824140", Offset = "0x822B40", VA = "0x180824140", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1D8 token=0x600B1D8 RVA=0x824140");
        }
    }

    [Token(Token = "0x4009DD2")]
    private const int DELAY = 10000;

    [Token(Token = "0x4009DD3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly CancellationTokenSource _cancellationTokenSource;

    [Token(Token = "0x4009DD4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private CompletableItem _lastCompletable;

    [Token(Token = "0x600B1D2")]
    [Address(RVA = "0x8236F0", Offset = "0x8220F0", VA = "0x1808236F0")]
    public void SetLastFoundCompletable(CompletableItem completable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1D2 token=0x600B1D2 RVA=0x8236F0");
    }

    [Token(Token = "0x600B1D3")]
    [Address(RVA = "0x8239F0", Offset = "0x8223F0", VA = "0x1808239F0")]
    public bool TryGetLastFoundCompletable(out CompletableItem completable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1D3 token=0x600B1D3 RVA=0x8239F0");
    }

    [Token(Token = "0x600B1D4")]
    [Address(RVA = "0x823A50", Offset = "0x822450", VA = "0x180823A50", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1D4 token=0x600B1D4 RVA=0x823A50");
    }

    [Token(Token = "0x600B1D5")]
    [Address(RVA = "0x823AC0", Offset = "0x8224C0", VA = "0x180823AC0")]
    public LastFoundCompletableStorage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1D5 token=0x600B1D5 RVA=0x823AC0");
    }

    [Token(Token = "0x600B1D6")]
    [Address(RVA = "0x823B70", Offset = "0x822570", VA = "0x180823B70")]
    [AsyncStateMachine(typeof(_003C_003CSetLastFoundCompletable_003Eg__ClearLastFoundTape_007C3_0_003Ed))]
    [CompilerGenerated]
    private Task _003CSetLastFoundCompletable_003Eg__ClearLastFoundTape_007C3_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B1D6 token=0x600B1D6 RVA=0x823B70");
    }
}

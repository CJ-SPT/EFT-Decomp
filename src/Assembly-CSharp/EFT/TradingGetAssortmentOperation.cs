// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Trading;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001FED")]
public sealed class TradingGetAssortmentOperation : TradingAbstractOperation<TraderAssortment>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FEE")]
    [CompilerGenerated]
    private struct _003CExecuteOnce_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x400B9E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B9E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<TraderAssortment>> _003C_003Et__builder;

        [Token(Token = "0x400B9E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TradingGetAssortmentOperation _003C_003E4__this;

        [Token(Token = "0x400B9EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskCompletionSource<Result<TraderAssortment>> _003Csource_003E5__2;

        [Token(Token = "0x400B9EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Result<TraderAssortment>> _003C_003Eu__1;

        [Token(Token = "0x600CE9C")]
        [Address(RVA = "0xAEF3E0", Offset = "0xAEDDE0", VA = "0x180AEF3E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CE9C token=0x600CE9C RVA=0xAEF3E0");
        }

        [Token(Token = "0x600CE9D")]
        [Address(RVA = "0xAEFA10", Offset = "0xAEE410", VA = "0x180AEFA10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CE9D token=0x600CE9D RVA=0xAEFA10");
        }
    }

    [Token(Token = "0x600CE9A")]
    [Address(RVA = "0xAEF200", Offset = "0xAEDC00", VA = "0x180AEF200")]
    public TradingGetAssortmentOperation(ITradingSession trading, string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CE9A token=0x600CE9A RVA=0xAEF200");
    }

    [Token(Token = "0x600CE9B")]
    [Address(RVA = "0xAEF260", Offset = "0xAEDC60", VA = "0x180AEF260", Slot = "4")]
    [AsyncStateMachine(typeof(_003CExecuteOnce_003Ed__1))]
    protected override Task<Result<TraderAssortment>> ExecuteOnce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CE9B token=0x600CE9B RVA=0xAEF260");
    }
}

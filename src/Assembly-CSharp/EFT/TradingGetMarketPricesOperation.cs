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

[Token(Token = "0x2001FEF")]
public sealed class TradingGetMarketPricesOperation : TradingAbstractOperation<SupplyData>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FF0")]
    [CompilerGenerated]
    private struct _003CExecuteOnce_003Ed__1 : IAsyncStateMachine
    {
        [Token(Token = "0x400B9EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B9ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<SupplyData>> _003C_003Et__builder;

        [Token(Token = "0x400B9EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TradingGetMarketPricesOperation _003C_003E4__this;

        [Token(Token = "0x400B9EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<Result<SupplyData>> _003C_003Eu__1;

        [Token(Token = "0x600CEA0")]
        [Address(RVA = "0xAEFC60", Offset = "0xAEE660", VA = "0x180AEFC60", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEA0 token=0x600CEA0 RVA=0xAEFC60");
        }

        [Token(Token = "0x600CEA1")]
        [Address(RVA = "0xAEFFE0", Offset = "0xAEE9E0", VA = "0x180AEFFE0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CEA1 token=0x600CEA1 RVA=0xAEFFE0");
        }
    }

    [Token(Token = "0x600CE9E")]
    [Address(RVA = "0xAEFA80", Offset = "0xAEE480", VA = "0x180AEFA80")]
    public TradingGetMarketPricesOperation(ITradingSession trading, string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CE9E token=0x600CE9E RVA=0xAEFA80");
    }

    [Token(Token = "0x600CE9F")]
    [Address(RVA = "0xAEFAE0", Offset = "0xAEE4E0", VA = "0x180AEFAE0", Slot = "4")]
    [AsyncStateMachine(typeof(_003CExecuteOnce_003Ed__1))]
    protected override Task<Result<SupplyData>> ExecuteOnce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CE9F token=0x600CE9F RVA=0xAEFAE0");
    }
}

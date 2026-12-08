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

[Token(Token = "0x2001FE9")]
public abstract class AbstractSessionOperation<T>
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FEA")]
    [CompilerGenerated]
    private struct _003CExecute_003Ed__3 : IAsyncStateMachine
    {
        [Token(Token = "0x400B9DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B9DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<Result<T>> _003C_003Et__builder;

        [Token(Token = "0x400B9DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AbstractSessionOperation<T> _003C_003E4__this;

        [Token(Token = "0x400B9DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private Result<T> _003Cresult_003E5__2;

        [Token(Token = "0x400B9E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<Result<T>> _003C_003Eu__1;

        [Token(Token = "0x400B9E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<Result<ECaptchaResult>> _003C_003Eu__2;

        [Token(Token = "0x600CE97")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CE97 token=0x600CE97 RVA=unavailable");
        }

        [Token(Token = "0x600CE98")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CE98 token=0x600CE98 RVA=unavailable");
        }
    }

    [Token(Token = "0x400B9DB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    protected readonly ITradingSession Trading;

    [Token(Token = "0x600CE94")]
    protected AbstractSessionOperation(ITradingSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CE94 token=0x600CE94 RVA=unavailable");
    }

    [Token(Token = "0x600CE95")]
    protected abstract Task<Result<T>> ExecuteOnce();

    [Token(Token = "0x600CE96")]
    [AsyncStateMachine(typeof(AbstractSessionOperation<>._003CExecute_003Ed__3))]
    public Task<Result<T>> Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CE96 token=0x600CE96 RVA=unavailable");
    }
}

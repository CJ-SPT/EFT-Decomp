// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003122")]
public abstract class AbstractAsyncOperation<TResult> : AbstractOperation
    where TResult : class, ISyncOperation, IOperationResult
{
    [Token(Token = "0x2003123")]
    protected sealed class ExecutionException : Exception
    {
        [Token(Token = "0x401002C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public readonly Error Error;

        [Token(Token = "0x6012BC6")]
        public ExecutionException(Error error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BC6 token=0x6012BC6 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003124")]
    private sealed class InProcessException : Exception
    {
        [Token(Token = "0x6012BC7")]
        public InProcessException(string error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BC7 token=0x6012BC7 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003125")]
    private sealed class OutProcessException : Exception
    {
        [Token(Token = "0x6012BC8")]
        public OutProcessException(string error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BC8 token=0x6012BC8 RVA=unavailable");
        }
    }

    [Token(Token = "0x2003126")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x401002D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Callback callback;

        [Token(Token = "0x6012BC9")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BC9 token=0x6012BC9 RVA=unavailable");
        }

        [Token(Token = "0x6012BCA")]
        internal void _003CExecuteInternal_003Eg__CheckException_007C0(Task<IResult> finishedTask)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BCA token=0x6012BCA RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003127")]
    [CompilerGenerated]
    private struct _003CInProcess_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x401002E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401002F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010030")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AbstractAsyncOperation<TResult> _003C_003E4__this;

        [Token(Token = "0x4010031")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Item item;

        [Token(Token = "0x4010032")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ItemAddress to;

        [Token(Token = "0x4010033")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IInventoryOperation operation;

        [Token(Token = "0x4010034")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6012BCB")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BCB token=0x6012BCB RVA=unavailable");
        }

        [Token(Token = "0x6012BCC")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BCC token=0x6012BCC RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003128")]
    [CompilerGenerated]
    private struct _003COutProcess_003Ed__12 : IAsyncStateMachine
    {
        [Token(Token = "0x4010035")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010036")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010037")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AbstractAsyncOperation<TResult> _003C_003E4__this;

        [Token(Token = "0x4010038")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Item item;

        [Token(Token = "0x4010039")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ItemAddress from;

        [Token(Token = "0x401003A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ItemAddress to;

        [Token(Token = "0x401003B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public IInventoryOperation operation;

        [Token(Token = "0x401003C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x6012BCD")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BCD token=0x6012BCD RVA=unavailable");
        }

        [Token(Token = "0x6012BCE")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BCE token=0x6012BCE RVA=unavailable");
        }
    }

    [Token(Token = "0x4010029")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly TResult _simulatedResult;

    [Token(Token = "0x401002A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private OperationResult<TResult> _executedResult;

    [Token(Token = "0x401002B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly Option<TResult> _executableResult;

    [Token(Token = "0x1700302A")]
    protected bool ExecutedSuccessfully
    {
        [Token(Token = "0x6012BBA")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BBA token=0x6012BBA RVA=unavailable"); }
    }

    [Token(Token = "0x6012BBB")]
    protected AbstractAsyncOperation(ushort id, ItemController controller, TResult simulatedResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BBB token=0x6012BBB RVA=unavailable");
    }

    [Token(Token = "0x6012BBC")]
    protected abstract Task<IResult> ExecuteInternal();

    [Token(Token = "0x6012BBD")]
    public override IResult CanExecute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BBD token=0x6012BBD RVA=unavailable");
    }

    [Token(Token = "0x6012BBE")]
    protected sealed override void ExecuteInternal(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BBE token=0x6012BBE RVA=unavailable");
    }

    [Token(Token = "0x6012BBF")]
    [AsyncStateMachine(typeof(AbstractAsyncOperation<>._003COutProcess_003Ed__12))]
    protected Task OutProcess(Item item, ItemAddress from, ItemAddress to, [Optional] IInventoryOperation operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BBF token=0x6012BBF RVA=unavailable");
    }

    [Token(Token = "0x6012BC0")]
    [AsyncStateMachine(typeof(AbstractAsyncOperation<>._003CInProcess_003Ed__13))]
    protected Task InProcess(Item item, ItemAddress to, [Optional] IInventoryOperation operation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BC0 token=0x6012BC0 RVA=unavailable");
    }

    [Token(Token = "0x6012BC1")]
    protected virtual OperationResult<TResult> Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BC1 token=0x6012BC1 RVA=unavailable");
    }

    [Token(Token = "0x6012BC2")]
    protected IResult FinishExecution()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BC2 token=0x6012BC2 RVA=unavailable");
    }

    [Token(Token = "0x6012BC3")]
    protected IResult ExecuteAndFinish()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BC3 token=0x6012BC3 RVA=unavailable");
    }

    [Token(Token = "0x6012BC4")]
    private void FinalizeOperation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BC4 token=0x6012BC4 RVA=unavailable");
    }

    [Token(Token = "0x6012BC5")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012BC5 token=0x6012BC5 RVA=unavailable");
    }
}

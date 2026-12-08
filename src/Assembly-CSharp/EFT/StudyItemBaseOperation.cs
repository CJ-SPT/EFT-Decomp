// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001AA9")]
public abstract class StudyItemBaseOperation : EFT.InventoryLogic.Operations.AbstractOperation
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001AAA")]
    [CompilerGenerated]
    private struct _003CExecuteAsync_003Ed__16 : IAsyncStateMachine
    {
        [Token(Token = "0x4009C02")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4009C03")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4009C04")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public StudyItemBaseOperation _003C_003E4__this;

        [Token(Token = "0x4009C05")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Callback callback;

        [Token(Token = "0x4009C06")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600AEE2")]
        [Address(RVA = "0x7FA890", Offset = "0x7F9290", VA = "0x1807FA890", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEE2 token=0x600AEE2 RVA=0x7FA890");
        }

        [Token(Token = "0x600AEE3")]
        [Address(RVA = "0x7FAC50", Offset = "0x7F9650", VA = "0x1807FAC50", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEE3 token=0x600AEE3 RVA=0x7FAC50");
        }
    }

    [Token(Token = "0x4009BFD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private EStudyState CurrentState__BackingField;

    [Token(Token = "0x4009BFE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly CancellationTokenSource _cancellationTokenSource;

    [Token(Token = "0x4009BFF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly TaskCompletionSource _executeCompletionSource;

    [Token(Token = "0x4009C00")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    protected readonly CompletableItem Item;

    [Token(Token = "0x4009C01")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    protected readonly InventoryController InventoryController;

    [Token(Token = "0x170019D3")]
    public EStudyState CurrentState
    {
        [Token(Token = "0x600AED6")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600AED6 nativeRVA=0x759E00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentState__BackingField;
        }
        [Token(Token = "0x600AED7")]
        [Address(RVA = "0x759E10", Offset = "0x758810", VA = "0x180759E10")]
        [CompilerGenerated]
        protected set
        {
            // Reimplemented token=0x0600AED7 nativeRVA=0x759E10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentState__BackingField = value;
        }
    }

    [Token(Token = "0x170019D4")]
    protected CancellationToken CancellationToken
    {
        [Token(Token = "0x600AED8")]
        [Address(RVA = "0x7FA200", Offset = "0x7F8C00", VA = "0x1807FA200")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AED8 token=0x600AED8 RVA=0x7FA200"); }
    }

    [Token(Token = "0x170019D5")]
    public Task ExecuteCompletionTask
    {
        [Token(Token = "0x600AED9")]
        [Address(RVA = "0x7FA220", Offset = "0x7F8C20", VA = "0x1807FA220")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AED9 token=0x600AED9 RVA=0x7FA220"); }
    }

    [Token(Token = "0x600AEDA")]
    [Address(RVA = "0x7FA270", Offset = "0x7F8C70", VA = "0x1807FA270")]
    protected StudyItemBaseOperation(ushort id, InventoryController controller, CompletableItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEDA token=0x600AEDA RVA=0x7FA270");
    }

    [Token(Token = "0x600AEDB")]
    public abstract void Pause();

    [Token(Token = "0x600AEDC")]
    public abstract void Resume();

    [Token(Token = "0x600AEDD")]
    [Address(RVA = "0x7FA4B0", Offset = "0x7F8EB0", VA = "0x1807FA4B0", Slot = "8")]
    protected sealed override void ExecuteInternal(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEDD token=0x600AEDD RVA=0x7FA4B0");
    }

    [Token(Token = "0x600AEDE")]
    [Address(RVA = "0x7FA570", Offset = "0x7F8F70", VA = "0x1807FA570")]
    [AsyncStateMachine(typeof(_003CExecuteAsync_003Ed__16))]
    private Task ExecuteAsync(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEDE token=0x600AEDE RVA=0x7FA570");
    }

    [Token(Token = "0x600AEDF")]
    protected abstract Task ProcessAudio();

    [Token(Token = "0x600AEE0")]
    [Address(RVA = "0x7FA770", Offset = "0x7F9170", VA = "0x1807FA770", Slot = "16")]
    public virtual void Terminate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEE0 token=0x600AEE0 RVA=0x7FA770");
    }

    [Token(Token = "0x600AEE1")]
    [Address(RVA = "0x7FA7F0", Offset = "0x7F91F0", VA = "0x1807FA7F0", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEE1 token=0x600AEE1 RVA=0x7FA7F0");
    }
}

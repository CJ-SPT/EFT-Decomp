// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001AAF")]
public sealed class StudyItemOperation : StudyItemBaseOperation
{
    [Serializable]
    [Token(Token = "0x2001AB0")]
    public sealed class CompleteProgressItemCommand : CommandWithOwner
    {
        [Token(Token = "0x4009C19")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x4009C1A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [JsonProperty("completableItemId")]
        public MongoID CompletableItemTemplateID;

        [Token(Token = "0x170019D8")]
        public override bool Queued
        {
            [Token(Token = "0x600AEFB")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
            get
            {
                // Reimplemented token=0x0600AEFB nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x600AEFC")]
        [Address(RVA = "0x7FD090", Offset = "0x7FBA90", VA = "0x1807FD090")]
        public CompleteProgressItemCommand(MongoID completableItemTemplateID)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEFC token=0x600AEFC RVA=0x7FD090");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001AB1")]
    [CompilerGenerated]
    private struct _003CProcessAudio_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x4009C1B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4009C1C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4009C1D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public StudyItemOperation _003C_003E4__this;

        [Token(Token = "0x4009C1E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TapeItem _003CtapeItem_003E5__2;

        [Token(Token = "0x4009C1F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private float _003CstudyTime_003E5__3;

        [Token(Token = "0x4009C20")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x600AEFD")]
        [Address(RVA = "0x7FD190", Offset = "0x7FBB90", VA = "0x1807FD190", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEFD token=0x600AEFD RVA=0x7FD190");
        }

        [Token(Token = "0x600AEFE")]
        [Address(RVA = "0x7FD7B0", Offset = "0x7FC1B0", VA = "0x1807FD7B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEFE token=0x600AEFE RVA=0x7FD7B0");
        }
    }

    [Token(Token = "0x4009C16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private float _studyProgress;

    [Token(Token = "0x4009C17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private double _pauseTime;

    [Token(Token = "0x4009C18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private double _startTime;

    [Token(Token = "0x600AEF5")]
    [Address(RVA = "0x7FCAE0", Offset = "0x7FB4E0", VA = "0x1807FCAE0")]
    public StudyItemOperation(ushort id, InventoryController inventoryController, CompletableItem item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEF5 token=0x600AEF5 RVA=0x7FCAE0");
    }

    [Token(Token = "0x600AEF6")]
    [Address(RVA = "0x7FCAF0", Offset = "0x7FB4F0", VA = "0x1807FCAF0", Slot = "13")]
    public override void Pause()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEF6 token=0x600AEF6 RVA=0x7FCAF0");
    }

    [Token(Token = "0x600AEF7")]
    [Address(RVA = "0x7FCBD0", Offset = "0x7FB5D0", VA = "0x1807FCBD0", Slot = "14")]
    public override void Resume()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEF7 token=0x600AEF7 RVA=0x7FCBD0");
    }

    [Token(Token = "0x600AEF8")]
    [Address(RVA = "0x7FCC90", Offset = "0x7FB690", VA = "0x1807FCC90", Slot = "15")]
    [AsyncStateMachine(typeof(_003CProcessAudio_003Ed__6))]
    protected override Task ProcessAudio()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEF8 token=0x600AEF8 RVA=0x7FCC90");
    }

    [Token(Token = "0x600AEF9")]
    [Address(RVA = "0x7FCE40", Offset = "0x7FB840", VA = "0x1807FCE40", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEF9 token=0x600AEF9 RVA=0x7FCE40");
    }

    [Token(Token = "0x600AEFA")]
    [Address(RVA = "0x7FCE90", Offset = "0x7FB890", VA = "0x1807FCE90", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600AEFA token=0x600AEFA RVA=0x7FCE90");
    }
}

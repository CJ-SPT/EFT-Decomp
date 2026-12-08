// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x200344D")]
public sealed class DialogPreLoader
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200344E")]
    [CompilerGenerated]
    private struct _003CDownloadDialog_003Ed__10 : IAsyncStateMachine
    {
        [Token(Token = "0x4010BA4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010BA5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<TraderDialogTemplate>> _003C_003Et__builder;

        [Token(Token = "0x4010BA6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public DialogPreLoader _003C_003E4__this;

        [Token(Token = "0x4010BA7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MongoID dialogId;

        [Token(Token = "0x4010BA8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<Result<TraderDialogTemplate>> _003C_003Eu__1;

        [Token(Token = "0x6013D61")]
        [Address(RVA = "0x12AC170", Offset = "0x12AAB70", VA = "0x1812AC170", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D61 token=0x6013D61 RVA=0x12AC170");
        }

        [Token(Token = "0x6013D62")]
        [Address(RVA = "0x12ACB10", Offset = "0x12AB510", VA = "0x1812ACB10", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D62 token=0x6013D62 RVA=0x12ACB10");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200344F")]
    [CompilerGenerated]
    private struct _003CDownloadDialogsBatch_003Ed__7 : IAsyncStateMachine
    {
        [Token(Token = "0x4010BA9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010BAA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010BAB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public List<MongoID> dialogIds;

        [Token(Token = "0x4010BAC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public DialogPreLoader _003C_003E4__this;

        [Token(Token = "0x4010BAD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private List<MongoID> _003CbatchDialogIds_003E5__2;

        [Token(Token = "0x4010BAE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<Result<TraderDialogTemplate>[]> _003C_003Eu__1;

        [Token(Token = "0x6013D63")]
        [Address(RVA = "0x12ACB80", Offset = "0x12AB580", VA = "0x1812ACB80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D63 token=0x6013D63 RVA=0x12ACB80");
        }

        [Token(Token = "0x6013D64")]
        [Address(RVA = "0x12AD460", Offset = "0x12ABE60", VA = "0x1812AD460", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D64 token=0x6013D64 RVA=0x12AD460");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003450")]
    [CompilerGenerated]
    private struct _003CEnsureDialogAndEmbedsLoaded_003Ed__5 : IAsyncStateMachine
    {
        [Token(Token = "0x4010BAF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010BB0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010BB1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MongoID dialogId;

        [Token(Token = "0x4010BB2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public DialogPreLoader _003C_003E4__this;

        [Token(Token = "0x4010BB3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6013D65")]
        [Address(RVA = "0x12AD4C0", Offset = "0x12ABEC0", VA = "0x1812AD4C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D65 token=0x6013D65 RVA=0x12AD4C0");
        }

        [Token(Token = "0x6013D66")]
        [Address(RVA = "0x12AD860", Offset = "0x12AC260", VA = "0x1812AD860", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D66 token=0x6013D66 RVA=0x12AD860");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003451")]
    [CompilerGenerated]
    private struct _003CEnsureDialogAndEmbedsLoadedBatched_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x4010BB4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010BB5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010BB6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MongoID dialogId;

        [Token(Token = "0x4010BB7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public DialogPreLoader _003C_003E4__this;

        [Token(Token = "0x4010BB8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public HashSet<MongoID> visitedDialogs;

        [Token(Token = "0x4010BB9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private List<MongoID> _003CdialogsToProcess_003E5__2;

        [Token(Token = "0x4010BBA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private List<MongoID> _003CcurrentBatch_003E5__3;

        [Token(Token = "0x4010BBB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6013D67")]
        [Address(RVA = "0x12AD8C0", Offset = "0x12AC2C0", VA = "0x1812AD8C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D67 token=0x6013D67 RVA=0x12AD8C0");
        }

        [Token(Token = "0x6013D68")]
        [Address(RVA = "0x12AE120", Offset = "0x12ACB20", VA = "0x1812AE120", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D68 token=0x6013D68 RVA=0x12AE120");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003452")]
    [CompilerGenerated]
    private struct _003CEnsureStartDialogLoaded_003Ed__4 : IAsyncStateMachine
    {
        [Token(Token = "0x4010BBC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010BBD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010BBE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MongoID traderId;

        [Token(Token = "0x4010BBF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public MongoID? entryDialogId;

        [Token(Token = "0x4010BC0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public DialogPreLoader _003C_003E4__this;

        [Token(Token = "0x4010BC1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6013D69")]
        [Address(RVA = "0x12AE180", Offset = "0x12ACB80", VA = "0x1812AE180", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D69 token=0x6013D69 RVA=0x12AE180");
        }

        [Token(Token = "0x6013D6A")]
        [Address(RVA = "0x12AE630", Offset = "0x12AD030", VA = "0x1812AE630", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D6A token=0x6013D6A RVA=0x12AE630");
        }
    }

    [Token(Token = "0x4010BA1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly IEftSession _session;

    [Token(Token = "0x4010BA2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly QuestController _questController;

    [Token(Token = "0x4010BA3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private readonly Dictionary<MongoID, Task<Result<TraderDialogTemplate>>> _currentDownloadingDialogs;

    [Token(Token = "0x6013D59")]
    [Address(RVA = "0x12AAD70", Offset = "0x12A9770", VA = "0x1812AAD70")]
    public DialogPreLoader(IEftSession session, QuestController questController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D59 token=0x6013D59 RVA=0x12AAD70");
    }

    [Token(Token = "0x6013D5A")]
    [Address(RVA = "0x12AAEF0", Offset = "0x12A98F0", VA = "0x1812AAEF0")]
    [AsyncStateMachine(typeof(_003CEnsureStartDialogLoaded_003Ed__4))]
    public Task EnsureStartDialogLoaded(MongoID traderId, [Optional] MongoID? entryDialogId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D5A token=0x6013D5A RVA=0x12AAEF0");
    }

    [Token(Token = "0x6013D5B")]
    [Address(RVA = "0x12AB190", Offset = "0x12A9B90", VA = "0x1812AB190")]
    [AsyncStateMachine(typeof(_003CEnsureDialogAndEmbedsLoaded_003Ed__5))]
    public Task EnsureDialogAndEmbedsLoaded(MongoID dialogId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D5B token=0x6013D5B RVA=0x12AB190");
    }

    [Token(Token = "0x6013D5C")]
    [Address(RVA = "0x12AB3B0", Offset = "0x12A9DB0", VA = "0x1812AB3B0")]
    [AsyncStateMachine(typeof(_003CEnsureDialogAndEmbedsLoadedBatched_003Ed__6))]
    private Task EnsureDialogAndEmbedsLoadedBatched(MongoID dialogId, HashSet<MongoID> visitedDialogs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D5C token=0x6013D5C RVA=0x12AB3B0");
    }

    [Token(Token = "0x6013D5D")]
    [Address(RVA = "0x12AB650", Offset = "0x12AA050", VA = "0x1812AB650")]
    [AsyncStateMachine(typeof(_003CDownloadDialogsBatch_003Ed__7))]
    private Task DownloadDialogsBatch(List<MongoID> dialogIds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D5D token=0x6013D5D RVA=0x12AB650");
    }

    [Token(Token = "0x6013D5E")]
    [Address(RVA = "0x12AB860", Offset = "0x12AA260", VA = "0x1812AB860")]
    private void CollectEmbeddedDialogsFromTemplate(
        TraderDialogTemplate template,
        List<MongoID> dialogsToProcess,
        HashSet<MongoID> visitedDialogs
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D5E token=0x6013D5E RVA=0x12AB860");
    }

    [Token(Token = "0x6013D5F")]
    [Address(RVA = "0x12ABB50", Offset = "0x12AA550", VA = "0x1812ABB50")]
    private void CollectEmbeddedDialogsFromAction(
        DialogEmbedQuestDialogAction embed,
        List<MongoID> dialogsToProcess,
        HashSet<MongoID> visitedDialogs
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D5F token=0x6013D5F RVA=0x12ABB50");
    }

    [Token(Token = "0x6013D60")]
    [Address(RVA = "0x12ABF70", Offset = "0x12AA970", VA = "0x1812ABF70")]
    [AsyncStateMachine(typeof(_003CDownloadDialog_003Ed__10))]
    private Task<Result<TraderDialogTemplate>> DownloadDialog(MongoID dialogId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D60 token=0x6013D60 RVA=0x12ABF70");
    }
}

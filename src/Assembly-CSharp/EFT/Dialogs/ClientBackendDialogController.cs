// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.Dialogs;

[Token(Token = "0x2003440")]
public sealed class ClientBackendDialogController : ClientDialogController
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003441")]
    [CompilerGenerated]
    private struct _003CExecuteLineAsync_003Ed__7 : IAsyncStateMachine
    {
        [Token(Token = "0x4010B5D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010B5E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010B5F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ClientBackendDialogController _003C_003E4__this;

        [Token(Token = "0x4010B60")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BaseTraderDialogLine line;

        [Token(Token = "0x4010B61")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private IEnumerator<DialogSwitchDialogAction> _003C_003E7__wrap1;

        [Token(Token = "0x4010B62")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6013D1C")]
        [Address(RVA = "0x12A2E30", Offset = "0x12A1830", VA = "0x1812A2E30", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D1C token=0x6013D1C RVA=0x12A2E30");
        }

        [Token(Token = "0x6013D1D")]
        [Address(RVA = "0x12A35E0", Offset = "0x12A1FE0", VA = "0x1812A35E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D1D token=0x6013D1D RVA=0x12A35E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003442")]
    [CompilerGenerated]
    private struct _003CStartDialogAsync_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x4010B63")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010B64")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4010B65")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MongoID traderId;

        [Token(Token = "0x4010B66")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public ClientBackendDialogController _003C_003E4__this;

        [Token(Token = "0x4010B67")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public MongoID? entryDialogId;

        [Token(Token = "0x4010B68")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public ITraderAnimationController animationController;

        [Token(Token = "0x4010B69")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        private MongoID? _003CtargetDialogId_003E5__2;

        [Token(Token = "0x4010B6A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6013D1E")]
        [Address(RVA = "0x12A3640", Offset = "0x12A2040", VA = "0x1812A3640", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D1E token=0x6013D1E RVA=0x12A3640");
        }

        [Token(Token = "0x6013D1F")]
        [Address(RVA = "0x12A3ED0", Offset = "0x12A28D0", VA = "0x1812A3ED0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D1F token=0x6013D1F RVA=0x12A3ED0");
        }
    }

    [Token(Token = "0x4010B5C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [CompilerGenerated]
    private readonly DialogPreLoader DialogPreLoader__BackingField;

    [Token(Token = "0x170033EF")]
    public DialogPreLoader DialogPreLoader
    {
        [Token(Token = "0x6013D15")]
        [Address(RVA = "0x722F30", Offset = "0x721930", VA = "0x180722F30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06013D15 nativeRVA=0x722F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DialogPreLoader__BackingField;
        }
    }

    [Token(Token = "0x6013D14")]
    [Address(RVA = "0x12A2420", Offset = "0x12A0E20", VA = "0x1812A2420")]
    public ClientBackendDialogController(
        Profile profile,
        QuestController questController,
        InventoryController inventoryController,
        IEftSession session
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D14 token=0x6013D14 RVA=0x12A2420");
    }

    [Token(Token = "0x6013D16")]
    [Address(RVA = "0x12A2640", Offset = "0x12A1040", VA = "0x1812A2640", Slot = "31")]
    public override void StartDialog(
        MongoID traderId,
        [Optional] MongoID? entryDialogId,
        [Optional] ITraderAnimationController animationController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D16 token=0x6013D16 RVA=0x12A2640");
    }

    [Token(Token = "0x6013D17")]
    [Address(RVA = "0x12A2750", Offset = "0x12A1150", VA = "0x1812A2750", Slot = "28")]
    protected override void OnExecuteLineHandler(BaseTraderDialogLine line)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D17 token=0x6013D17 RVA=0x12A2750");
    }

    [Token(Token = "0x6013D18")]
    [Address(RVA = "0x12A2810", Offset = "0x12A1210", VA = "0x1812A2810")]
    [AsyncStateMachine(typeof(_003CStartDialogAsync_003Ed__6))]
    private Task StartDialogAsync(MongoID traderId, MongoID? entryDialogId, ITraderAnimationController animationController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D18 token=0x6013D18 RVA=0x12A2810");
    }

    [Token(Token = "0x6013D19")]
    [Address(RVA = "0x12A2B10", Offset = "0x12A1510", VA = "0x1812A2B10")]
    [AsyncStateMachine(typeof(_003CExecuteLineAsync_003Ed__7))]
    private Task ExecuteLineAsync(BaseTraderDialogLine line)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D19 token=0x6013D19 RVA=0x12A2B10");
    }

    [Token(Token = "0x6013D1A")]
    [Address(RVA = "0x12A2D20", Offset = "0x12A1720", VA = "0x1812A2D20")]
    [CompilerGenerated]
    [DebuggerHidden]
    private void _003C_003En__0(
        MongoID traderId,
        [Optional] MongoID? entryDialogId,
        [Optional] ITraderAnimationController animationController
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D1A token=0x6013D1A RVA=0x12A2D20");
    }

    [Token(Token = "0x6013D1B")]
    [Address(RVA = "0x12A2D70", Offset = "0x12A1770", VA = "0x1812A2D70")]
    [CompilerGenerated]
    [DebuggerHidden]
    private void _003C_003En__1(BaseTraderDialogLine line)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013D1B token=0x6013D1B RVA=0x12A2D70");
    }
}

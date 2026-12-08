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
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x20031B0")]
public sealed class QuestFinishOperation : BaseQuestOperation
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20031B1")]
    [CompilerGenerated]
    private struct _003CExecuteAsync_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x40101BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40101C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x40101C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestFinishOperation _003C_003E4__this;

        [Token(Token = "0x40101C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private OperationResult<ConditionalFinishResult<Quest>> _003CfinishQuestResult_003E5__2;

        [Token(Token = "0x40101C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<OperationResult<ConditionalFinishResult<Quest>>> _003C_003Eu__1;

        [Token(Token = "0x40101C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x6012DCF")]
        [Address(RVA = "0x11AE780", Offset = "0x11AD180", VA = "0x1811AE780", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DCF token=0x6012DCF RVA=0x11AE780");
        }

        [Token(Token = "0x6012DD0")]
        [Address(RVA = "0x11AEC80", Offset = "0x11AD680", VA = "0x1811AEC80", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DD0 token=0x6012DD0 RVA=0x11AEC80");
        }
    }

    [Token(Token = "0x40101BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly ConditionalFinishResult<Quest> _finishResult;

    [Token(Token = "0x6012DCA")]
    [Address(RVA = "0x11AE2F0", Offset = "0x11ACCF0", VA = "0x1811AE2F0")]
    internal QuestFinishOperation(ushort id, ConditionalFinishResult<Quest> finishResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DCA token=0x6012DCA RVA=0x11AE2F0");
    }

    [Token(Token = "0x6012DCB")]
    [Address(RVA = "0x11AE400", Offset = "0x11ACE00", VA = "0x1811AE400", Slot = "13")]
    [AsyncStateMachine(typeof(_003CExecuteAsync_003Ed__2))]
    protected override Task<IResult> ExecuteAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DCB token=0x6012DCB RVA=0x11AE400");
    }

    [Token(Token = "0x6012DCC")]
    [Address(RVA = "0x11AE5A0", Offset = "0x11ACFA0", VA = "0x1811AE5A0", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DCC token=0x6012DCC RVA=0x11AE5A0");
    }

    [Token(Token = "0x6012DCD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DCD token=0x6012DCD RVA=0x6C2000");
    }

    [Token(Token = "0x6012DCE")]
    [Address(RVA = "0x11AE6A0", Offset = "0x11AD0A0", VA = "0x1811AE6A0", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DCE token=0x6012DCE RVA=0x11AE6A0");
    }
}

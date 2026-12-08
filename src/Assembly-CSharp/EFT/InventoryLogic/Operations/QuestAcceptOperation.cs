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

[Token(Token = "0x20031AE")]
public sealed class QuestAcceptOperation : BaseQuestOperation
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20031AF")]
    [CompilerGenerated]
    private struct _003CExecuteAsync_003Ed__2 : IAsyncStateMachine
    {
        [Token(Token = "0x40101BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40101BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x40101BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public QuestAcceptOperation _003C_003E4__this;

        [Token(Token = "0x40101BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<OperationResult<QuestAcceptResult>> _003C_003Eu__1;

        [Token(Token = "0x6012DC8")]
        [Address(RVA = "0x11ADED0", Offset = "0x11AC8D0", VA = "0x1811ADED0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DC8 token=0x6012DC8 RVA=0x11ADED0");
        }

        [Token(Token = "0x6012DC9")]
        [Address(RVA = "0x11AE280", Offset = "0x11ACC80", VA = "0x1811AE280", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DC9 token=0x6012DC9 RVA=0x11AE280");
        }
    }

    [Token(Token = "0x40101B9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private QuestAcceptResult _acceptResult;

    [Token(Token = "0x6012DC3")]
    [Address(RVA = "0x11ADB00", Offset = "0x11AC500", VA = "0x1811ADB00")]
    public QuestAcceptOperation(ushort id, ItemController controller, QuestAcceptResult acceptResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DC3 token=0x6012DC3 RVA=0x11ADB00");
    }

    [Token(Token = "0x6012DC4")]
    [Address(RVA = "0x11ADBA0", Offset = "0x11AC5A0", VA = "0x1811ADBA0", Slot = "13")]
    [AsyncStateMachine(typeof(_003CExecuteAsync_003Ed__2))]
    protected override Task<IResult> ExecuteAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DC4 token=0x6012DC4 RVA=0x11ADBA0");
    }

    [Token(Token = "0x6012DC5")]
    [Address(RVA = "0x11ADD20", Offset = "0x11AC720", VA = "0x1811ADD20", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DC5 token=0x6012DC5 RVA=0x11ADD20");
    }

    [Token(Token = "0x6012DC6")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DC6 token=0x6012DC6 RVA=0x6C2000");
    }

    [Token(Token = "0x6012DC7")]
    [Address(RVA = "0x11ADE10", Offset = "0x11AC810", VA = "0x1811ADE10", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DC7 token=0x6012DC7 RVA=0x11ADE10");
    }
}

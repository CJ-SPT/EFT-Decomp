// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003187")]
public sealed class SetDialogProgressOperation : AbstractAsyncOperation<SetDialogProgressResult>
{
    [Serializable]
    [Token(Token = "0x2003188")]
    public sealed class DialogProgressInventoryCommand : BaseInventoryCommand
    {
        [Token(Token = "0x2003189")]
        public readonly struct DialogProgressBackendData
        {
            [Token(Token = "0x401012A")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            [JsonProperty("traderId")]
            public readonly MongoID TraderId;

            [Token(Token = "0x401012B")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
            [JsonProperty("dialogueId")]
            public readonly MongoID DialogId;

            [Token(Token = "0x401012C")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            [JsonProperty("nodeId")]
            public readonly MongoID NodeId;

            [Token(Token = "0x6012D27")]
            [Address(RVA = "0x11A20E0", Offset = "0x11A0AE0", VA = "0x1811A20E0")]
            public DialogProgressBackendData(MongoID traderId, MongoID dialogId, MongoID nodeId)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D27 token=0x6012D27 RVA=0x11A20E0");
            }
        }

        [Token(Token = "0x4010127")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x4010128")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [CompilerGenerated]
        private readonly bool Queued__BackingField;

        [Token(Token = "0x4010129")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private readonly List<DialogProgressBackendData> _dialogProgress;

        [Token(Token = "0x1700306B")]
        [JsonProperty("nodePathTraveled")]
        private IReadOnlyList<DialogProgressBackendData> DialogProgress
        {
            [Token(Token = "0x6012D22")]
            [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D22 token=0x6012D22 RVA=0x710A10"); }
        }

        [Token(Token = "0x1700306C")]
        public override bool Queued
        {
            [Token(Token = "0x6012D23")]
            [Address(RVA = "0x8BBC40", Offset = "0x8BA640", VA = "0x1808BBC40", Slot = "4")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06012D23 nativeRVA=0x8BBC40.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Queued__BackingField;
            }
        }

        [Token(Token = "0x6012D24")]
        [Address(RVA = "0x11A1BD0", Offset = "0x11A05D0", VA = "0x1811A1BD0")]
        public DialogProgressInventoryCommand(MongoID traderId, MongoID dialogId, MongoID nodeId, bool queued)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D24 token=0x6012D24 RVA=0x11A1BD0");
        }

        [Token(Token = "0x6012D25")]
        [Address(RVA = "0x11A1F20", Offset = "0x11A0920", VA = "0x1811A1F20")]
        public DialogProgressInventoryCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D25 token=0x6012D25 RVA=0x11A1F20");
        }

        [Token(Token = "0x6012D26")]
        [Address(RVA = "0x11A2060", Offset = "0x11A0A60", VA = "0x1811A2060")]
        public void Append(DialogProgressInventoryCommand command)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D26 token=0x6012D26 RVA=0x11A2060");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200318A")]
    [CompilerGenerated]
    private struct _003CExecuteInternal_003Ed__19 : IAsyncStateMachine
    {
        [Token(Token = "0x401012D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401012E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x401012F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SetDialogProgressOperation _003C_003E4__this;

        [Token(Token = "0x4010130")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private IResult _003Cresult_003E5__2;

        [Token(Token = "0x4010131")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4010132")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x6012D28")]
        [Address(RVA = "0x11A2210", Offset = "0x11A0C10", VA = "0x1811A2210", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D28 token=0x6012D28 RVA=0x11A2210");
        }

        [Token(Token = "0x6012D29")]
        [Address(RVA = "0x11A28A0", Offset = "0x11A12A0", VA = "0x1811A28A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D29 token=0x6012D29 RVA=0x11A28A0");
        }
    }

    [Token(Token = "0x200318B")]
    [CompilerGenerated]
    private sealed class _003CToBaseInventoryCommands_003Ed__24
        : IEnumerable<BaseInventoryCommand>,
            IEnumerable,
            IEnumerator<BaseInventoryCommand>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4010133")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4010134")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private BaseInventoryCommand _003C_003E2__current;

        [Token(Token = "0x4010135")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4010136")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SetDialogProgressOperation _003C_003E4__this;

        [Token(Token = "0x4010137")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private string ownerId;

        [Token(Token = "0x4010138")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public string _003C_003E3__ownerId;

        [Token(Token = "0x1700306D")]
        private BaseInventoryCommand System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EInventoryLogic_002EOperations_002EBaseInventoryCommand_003E_002ECurrent
        {
            [Token(Token = "0x6012D2D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D2D token=0x6012D2D RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700306E")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6012D2F")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D2F token=0x6012D2F RVA=0x765DD0"); }
        }

        [Token(Token = "0x6012D2A")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CToBaseInventoryCommands_003Ed__24(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D2A token=0x6012D2A RVA=0x76B320");
        }

        [Token(Token = "0x6012D2B")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D2B token=0x6012D2B RVA=0x6C2000");
        }

        [Token(Token = "0x6012D2C")]
        [Address(RVA = "0x11A2910", Offset = "0x11A1310", VA = "0x1811A2910", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D2C token=0x6012D2C RVA=0x11A2910");
        }

        [Token(Token = "0x6012D2E")]
        [Address(RVA = "0x11A2A40", Offset = "0x11A1440", VA = "0x1811A2A40", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D2E token=0x6012D2E RVA=0x11A2A40");
        }

        [Token(Token = "0x6012D30")]
        [Address(RVA = "0x11A2A80", Offset = "0x11A1480", VA = "0x1811A2A80", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<BaseInventoryCommand> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EInventoryLogic_002EOperations_002EBaseInventoryCommand_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D30 token=0x6012D30 RVA=0x11A2A80");
        }

        [Token(Token = "0x6012D31")]
        [Address(RVA = "0x11A2A80", Offset = "0x11A1480", VA = "0x1811A2A80", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D31 token=0x6012D31 RVA=0x11A2A80");
        }
    }

    [Token(Token = "0x4010121")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private readonly MongoID TraderId__BackingField;

    [Token(Token = "0x4010122")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private readonly MongoID DialogId__BackingField;

    [Token(Token = "0x4010123")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private readonly MongoID LineId__BackingField;

    [Token(Token = "0x4010124")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [CompilerGenerated]
    private readonly MongoID? EmbeddedDialogId__BackingField;

    [Token(Token = "0x4010125")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [CompilerGenerated]
    private readonly bool Queued__BackingField;

    [Token(Token = "0x4010126")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [CompilerGenerated]
    private readonly IDialogLineActionResult DialogLineActionResult__BackingField;

    [Token(Token = "0x17003065")]
    public MongoID TraderId
    {
        [Token(Token = "0x6012D16")]
        [Address(RVA = "0x11A10A0", Offset = "0x119FAA0", VA = "0x1811A10A0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D16 token=0x6012D16 RVA=0x11A10A0"); }
    }

    [Token(Token = "0x17003066")]
    public MongoID DialogId
    {
        [Token(Token = "0x6012D17")]
        [Address(RVA = "0xE7C1A0", Offset = "0xE7ABA0", VA = "0x180E7C1A0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D17 token=0x6012D17 RVA=0xE7C1A0"); }
    }

    [Token(Token = "0x17003067")]
    public MongoID LineId
    {
        [Token(Token = "0x6012D18")]
        [Address(RVA = "0x11A10C0", Offset = "0x119FAC0", VA = "0x1811A10C0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D18 token=0x6012D18 RVA=0x11A10C0"); }
    }

    [Token(Token = "0x17003068")]
    private MongoID? EmbeddedDialogId
    {
        [Token(Token = "0x6012D19")]
        [Address(RVA = "0x11A10E0", Offset = "0x119FAE0", VA = "0x1811A10E0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D19 token=0x6012D19 RVA=0x11A10E0"); }
    }

    [Token(Token = "0x17003069")]
    private bool Queued
    {
        [Token(Token = "0x6012D1A")]
        [Address(RVA = "0x7D23B0", Offset = "0x7D0DB0", VA = "0x1807D23B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012D1A nativeRVA=0x7D23B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Queued__BackingField;
        }
    }

    [Token(Token = "0x1700306A")]
    public IDialogLineActionResult DialogLineActionResult
    {
        [Token(Token = "0x6012D1B")]
        [Address(RVA = "0x722DE0", Offset = "0x7217E0", VA = "0x180722DE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012D1B nativeRVA=0x722DE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.DialogLineActionResult__BackingField;
        }
    }

    [Token(Token = "0x6012D1C")]
    [Address(RVA = "0x11A1100", Offset = "0x119FB00", VA = "0x1811A1100")]
    internal SetDialogProgressOperation(ushort id, ItemController controller, SetDialogProgressResult setDialogProgressResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D1C token=0x6012D1C RVA=0x11A1100");
    }

    [Token(Token = "0x6012D1D")]
    [Address(RVA = "0x11A13A0", Offset = "0x119FDA0", VA = "0x1811A13A0", Slot = "13")]
    [AsyncStateMachine(typeof(_003CExecuteInternal_003Ed__19))]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D1D token=0x6012D1D RVA=0x11A13A0");
    }

    [Token(Token = "0x6012D1E")]
    [Address(RVA = "0x11A1530", Offset = "0x119FF30", VA = "0x1811A1530", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D1E token=0x6012D1E RVA=0x11A1530");
    }

    [Token(Token = "0x6012D1F")]
    [Address(RVA = "0x11A1590", Offset = "0x119FF90", VA = "0x1811A1590", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D1F token=0x6012D1F RVA=0x11A1590");
    }

    [Token(Token = "0x6012D20")]
    [Address(RVA = "0x11A1910", Offset = "0x11A0310", VA = "0x1811A1910", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D20 token=0x6012D20 RVA=0x11A1910");
    }

    [Token(Token = "0x6012D21")]
    [Address(RVA = "0x11A1AC0", Offset = "0x11A04C0", VA = "0x1811A1AC0", Slot = "11")]
    [IteratorStateMachine(typeof(_003CToBaseInventoryCommands_003Ed__24))]
    public override IEnumerable<BaseInventoryCommand> ToBaseInventoryCommands(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D21 token=0x6012D21 RVA=0x11A1AC0");
    }
}

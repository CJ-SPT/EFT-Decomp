// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003161")]
public sealed class MergeOperation
    : AbstractAsyncOperation<MergeResult>,
        ITwoItemOperation,
        IOneItemOperation,
        IInventoryOperation,
        IObservedOperation,
        IOperationInfo
{
    [Serializable]
    [Token(Token = "0x2003162")]
    public sealed class MergeCommand : CommandWithOwners
    {
        [Token(Token = "0x40100BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x40100C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [JsonProperty("item")]
        public string Item;

        [Token(Token = "0x40100C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [JsonProperty("with")]
        public string With;

        [Token(Token = "0x6012C8A")]
        [Address(RVA = "0x1196050", Offset = "0x1194A50", VA = "0x181196050")]
        public MergeCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C8A token=0x6012C8A RVA=0x1196050");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003163")]
    [CompilerGenerated]
    private struct _003CExecuteInternal_003Ed__18 : IAsyncStateMachine
    {
        [Token(Token = "0x40100C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40100C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x40100C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MergeOperation _003C_003E4__this;

        [Token(Token = "0x40100C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012C8B")]
        [Address(RVA = "0x11960E0", Offset = "0x1194AE0", VA = "0x1811960E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C8B token=0x6012C8B RVA=0x11960E0");
        }

        [Token(Token = "0x6012C8C")]
        [Address(RVA = "0x1196600", Offset = "0x1195000", VA = "0x181196600", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C8C token=0x6012C8C RVA=0x1196600");
        }
    }

    [Token(Token = "0x40100BA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly Item _item;

    [Token(Token = "0x40100BB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly ItemAddress _from;

    [Token(Token = "0x40100BC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private readonly Item _targetItem;

    [Token(Token = "0x40100BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly ItemAddress _to;

    [Token(Token = "0x40100BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private readonly int _count;

    [Token(Token = "0x17003048")]
    private Item EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EItem1
    {
        [Token(Token = "0x6012C7F")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "18")]
        get
        {
            // Reimplemented token=0x06012C7F nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._item;
        }
    }

    [Token(Token = "0x17003049")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EFrom1
    {
        [Token(Token = "0x6012C80")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "19")]
        get
        {
            // Reimplemented token=0x06012C80 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._from;
        }
    }

    [Token(Token = "0x1700304A")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002ETo1
    {
        [Token(Token = "0x6012C81")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "20")]
        get
        {
            // Reimplemented token=0x06012C81 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._to;
        }
    }

    [Token(Token = "0x1700304B")]
    private Item EFT_002EInventoryLogic_002EOperations_002EITwoItemOperation_002EItem2
    {
        [Token(Token = "0x6012C82")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "15")]
        get
        {
            // Reimplemented token=0x06012C82 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._targetItem;
        }
    }

    [Token(Token = "0x1700304C")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EITwoItemOperation_002EFrom2
    {
        [Token(Token = "0x6012C83")]
        [Address(RVA = "0x11956E0", Offset = "0x11940E0", VA = "0x1811956E0", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C83 token=0x6012C83 RVA=0x11956E0"); }
    }

    [Token(Token = "0x1700304D")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EITwoItemOperation_002ETo2
    {
        [Token(Token = "0x6012C84")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "17")]
        get
        {
            // Reimplemented token=0x06012C84 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._to;
        }
    }

    [Token(Token = "0x6012C85")]
    [Address(RVA = "0x1195700", Offset = "0x1194100", VA = "0x181195700")]
    internal MergeOperation(ushort id, ItemController controller, MergeResult mergeResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C85 token=0x6012C85 RVA=0x1195700");
    }

    [Token(Token = "0x6012C86")]
    [Address(RVA = "0x1195910", Offset = "0x1194310", VA = "0x181195910", Slot = "13")]
    [AsyncStateMachine(typeof(_003CExecuteInternal_003Ed__18))]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C86 token=0x6012C86 RVA=0x1195910");
    }

    [Token(Token = "0x6012C87")]
    [Address(RVA = "0x1195A90", Offset = "0x1194490", VA = "0x181195A90", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C87 token=0x6012C87 RVA=0x1195A90");
    }

    [Token(Token = "0x6012C88")]
    [Address(RVA = "0x1195BC0", Offset = "0x11945C0", VA = "0x181195BC0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C88 token=0x6012C88 RVA=0x1195BC0");
    }

    [Token(Token = "0x6012C89")]
    [Address(RVA = "0x1195CD0", Offset = "0x11946D0", VA = "0x181195CD0", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C89 token=0x6012C89 RVA=0x1195CD0");
    }
}

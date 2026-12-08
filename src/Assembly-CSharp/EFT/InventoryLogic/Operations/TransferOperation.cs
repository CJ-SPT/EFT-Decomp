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

[Token(Token = "0x20031A4")]
public sealed class TransferOperation
    : AbstractAsyncOperation<TransferResult>,
        ITwoItemOperation,
        IOneItemOperation,
        IInventoryOperation,
        IObservedOperation,
        IOperationInfo
{
    [Serializable]
    [Token(Token = "0x20031A5")]
    public sealed class TransferCommand : CommandWithOwners
    {
        [Token(Token = "0x4010199")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x401019A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [JsonProperty("item")]
        public string Item;

        [Token(Token = "0x401019B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [JsonProperty("with")]
        public string With;

        [Token(Token = "0x401019C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [JsonProperty("count")]
        public int Count;

        [Token(Token = "0x6012DAA")]
        [Address(RVA = "0x11AB880", Offset = "0x11AA280", VA = "0x1811AB880")]
        public TransferCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DAA token=0x6012DAA RVA=0x11AB880");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x20031A6")]
    [CompilerGenerated]
    private struct _003CExecuteInternal_003Ed__18 : IAsyncStateMachine
    {
        [Token(Token = "0x401019D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401019E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x401019F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TransferOperation _003C_003E4__this;

        [Token(Token = "0x40101A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012DAB")]
        [Address(RVA = "0x11AB910", Offset = "0x11AA310", VA = "0x1811AB910", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DAB token=0x6012DAB RVA=0x11AB910");
        }

        [Token(Token = "0x6012DAC")]
        [Address(RVA = "0x11AC060", Offset = "0x11AAA60", VA = "0x1811AC060", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DAC token=0x6012DAC RVA=0x11AC060");
        }
    }

    [Token(Token = "0x4010194")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly Item _item;

    [Token(Token = "0x4010195")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly ItemAddress _from;

    [Token(Token = "0x4010196")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private readonly Item _targetItem;

    [Token(Token = "0x4010197")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly ItemAddress _to;

    [Token(Token = "0x4010198")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private readonly int _count;

    [Token(Token = "0x1700308B")]
    private Item EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EItem1
    {
        [Token(Token = "0x6012D9F")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "18")]
        get
        {
            // Reimplemented token=0x06012D9F nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._item;
        }
    }

    [Token(Token = "0x1700308C")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EFrom1
    {
        [Token(Token = "0x6012DA0")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "19")]
        get
        {
            // Reimplemented token=0x06012DA0 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._from;
        }
    }

    [Token(Token = "0x1700308D")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002ETo1
    {
        [Token(Token = "0x6012DA1")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "20")]
        get
        {
            // Reimplemented token=0x06012DA1 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._from;
        }
    }

    [Token(Token = "0x1700308E")]
    private Item EFT_002EInventoryLogic_002EOperations_002EITwoItemOperation_002EItem2
    {
        [Token(Token = "0x6012DA2")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "15")]
        get
        {
            // Reimplemented token=0x06012DA2 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._targetItem;
        }
    }

    [Token(Token = "0x1700308F")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EITwoItemOperation_002EFrom2
    {
        [Token(Token = "0x6012DA3")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "16")]
        get
        {
            // Reimplemented token=0x06012DA3 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._to;
        }
    }

    [Token(Token = "0x17003090")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EITwoItemOperation_002ETo2
    {
        [Token(Token = "0x6012DA4")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "17")]
        get
        {
            // Reimplemented token=0x06012DA4 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._to;
        }
    }

    [Token(Token = "0x6012DA5")]
    [Address(RVA = "0x11AAE10", Offset = "0x11A9810", VA = "0x1811AAE10")]
    internal TransferOperation(ushort id, ItemController controller, TransferResult transferResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DA5 token=0x6012DA5 RVA=0x11AAE10");
    }

    [Token(Token = "0x6012DA6")]
    [Address(RVA = "0x11AB010", Offset = "0x11A9A10", VA = "0x1811AB010", Slot = "13")]
    [AsyncStateMachine(typeof(_003CExecuteInternal_003Ed__18))]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DA6 token=0x6012DA6 RVA=0x11AB010");
    }

    [Token(Token = "0x6012DA7")]
    [Address(RVA = "0x11AB190", Offset = "0x11A9B90", VA = "0x1811AB190", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DA7 token=0x6012DA7 RVA=0x11AB190");
    }

    [Token(Token = "0x6012DA8")]
    [Address(RVA = "0x11AB2D0", Offset = "0x11A9CD0", VA = "0x1811AB2D0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DA8 token=0x6012DA8 RVA=0x11AB2D0");
    }

    [Token(Token = "0x6012DA9")]
    [Address(RVA = "0x11AB4F0", Offset = "0x11A9EF0", VA = "0x1811AB4F0", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DA9 token=0x6012DA9 RVA=0x11AB4F0");
    }
}

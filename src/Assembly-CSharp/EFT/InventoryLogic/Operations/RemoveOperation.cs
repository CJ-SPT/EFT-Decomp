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

[Token(Token = "0x200317C")]
public sealed class RemoveOperation
    : AbstractAsyncOperation<DiscardResult>,
        IOneItemOperation,
        IInventoryOperation,
        IObservedOperation,
        IOperationInfo
{
    [Serializable]
    [Token(Token = "0x200317D")]
    public sealed class RemoveCommand : CommandWithOwner
    {
        [Token(Token = "0x4010101")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x4010102")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [JsonProperty("item")]
        public string Item;

        [Token(Token = "0x6012CF3")]
        [Address(RVA = "0x119DAC0", Offset = "0x119C4C0", VA = "0x18119DAC0")]
        public RemoveCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CF3 token=0x6012CF3 RVA=0x119DAC0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200317E")]
    [CompilerGenerated]
    private struct _003CExecuteInternal_003Ed__11 : IAsyncStateMachine
    {
        [Token(Token = "0x4010103")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4010104")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x4010105")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public RemoveOperation _003C_003E4__this;

        [Token(Token = "0x4010106")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012CF4")]
        [Address(RVA = "0x119DB50", Offset = "0x119C550", VA = "0x18119DB50", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CF4 token=0x6012CF4 RVA=0x119DB50");
        }

        [Token(Token = "0x6012CF5")]
        [Address(RVA = "0x119DEB0", Offset = "0x119C8B0", VA = "0x18119DEB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CF5 token=0x6012CF5 RVA=0x119DEB0");
        }
    }

    [Token(Token = "0x40100FF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly Item _item;

    [Token(Token = "0x4010100")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly ItemAddress _from;

    [Token(Token = "0x1700305F")]
    public Item Item
    {
        [Token(Token = "0x6012CEA")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        get
        {
            // Reimplemented token=0x06012CEA nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._item;
        }
    }

    [Token(Token = "0x17003060")]
    private Item EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EItem1
    {
        [Token(Token = "0x6012CEB")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "15")]
        get
        {
            // Reimplemented token=0x06012CEB nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._item;
        }
    }

    [Token(Token = "0x17003061")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EFrom1
    {
        [Token(Token = "0x6012CEC")]
        [Address(RVA = "0x119D390", Offset = "0x119BD90", VA = "0x18119D390", Slot = "16")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CEC token=0x6012CEC RVA=0x119D390"); }
    }

    [Token(Token = "0x17003062")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002ETo1
    {
        [Token(Token = "0x6012CED")]
        [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "17")]
        get
        {
            // Reimplemented token=0x06012CED nativeRVA=0x6C36F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return null;
        }
    }

    [Token(Token = "0x6012CEE")]
    [Address(RVA = "0x119D3B0", Offset = "0x119BDB0", VA = "0x18119D3B0")]
    internal RemoveOperation(ushort id, ItemController controller, DiscardResult discardResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CEE token=0x6012CEE RVA=0x119D3B0");
    }

    [Token(Token = "0x6012CEF")]
    [Address(RVA = "0x119D500", Offset = "0x119BF00", VA = "0x18119D500", Slot = "13")]
    [AsyncStateMachine(typeof(_003CExecuteInternal_003Ed__11))]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CEF token=0x6012CEF RVA=0x119D500");
    }

    [Token(Token = "0x6012CF0")]
    [Address(RVA = "0x119D680", Offset = "0x119C080", VA = "0x18119D680", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CF0 token=0x6012CF0 RVA=0x119D680");
    }

    [Token(Token = "0x6012CF1")]
    [Address(RVA = "0x119D7B0", Offset = "0x119C1B0", VA = "0x18119D7B0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CF1 token=0x6012CF1 RVA=0x119D7B0");
    }

    [Token(Token = "0x6012CF2")]
    [Address(RVA = "0x119D880", Offset = "0x119C280", VA = "0x18119D880", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012CF2 token=0x6012CF2 RVA=0x119D880");
    }
}

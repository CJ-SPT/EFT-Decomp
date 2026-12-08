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

[Token(Token = "0x2003191")]
public sealed class SplitOperation
    : AbstractAsyncOperation<SplitResult>,
        IOneItemOperation,
        IInventoryOperation,
        IObservedOperation,
        IOperationInfo
{
    [Serializable]
    [Token(Token = "0x2003192")]
    public sealed class SplitCommand : CommandWithOwners
    {
        [Token(Token = "0x4010154")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x4010155")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [JsonProperty("splitItem")]
        public string Item;

        [Token(Token = "0x4010156")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [JsonProperty("newItem")]
        public string NewItem;

        [Token(Token = "0x4010157")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [JsonProperty("container")]
        public BackEndInventoryController.FullItemLocation Container;

        [Token(Token = "0x4010158")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        [JsonProperty("count")]
        public int Count;

        [Token(Token = "0x6012D55")]
        [Address(RVA = "0x11A5540", Offset = "0x11A3F40", VA = "0x1811A5540")]
        public SplitCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D55 token=0x6012D55 RVA=0x11A5540");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003193")]
    [CompilerGenerated]
    private struct _003CExecuteInternal_003Ed__13 : IAsyncStateMachine
    {
        [Token(Token = "0x4010159")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401015A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x401015B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SplitOperation _003C_003E4__this;

        [Token(Token = "0x401015C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012D56")]
        [Address(RVA = "0x11A55D0", Offset = "0x11A3FD0", VA = "0x1811A55D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D56 token=0x6012D56 RVA=0x11A55D0");
        }

        [Token(Token = "0x6012D57")]
        [Address(RVA = "0x11A5BA0", Offset = "0x11A45A0", VA = "0x1811A5BA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D57 token=0x6012D57 RVA=0x11A5BA0");
        }
    }

    [Token(Token = "0x401014E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly Item _item;

    [Token(Token = "0x401014F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly ItemAddress _from;

    [Token(Token = "0x4010150")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private readonly ItemAddress _to;

    [Token(Token = "0x4010151")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly int _count;

    [Token(Token = "0x4010152")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private readonly string _cloneId;

    [Token(Token = "0x4010153")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private Item _splitItem;

    [Token(Token = "0x17003076")]
    private Item EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EItem1
    {
        [Token(Token = "0x6012D4D")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830", Slot = "15")]
        get
        {
            // Reimplemented token=0x06012D4D nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._item;
        }
    }

    [Token(Token = "0x17003077")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EFrom1
    {
        [Token(Token = "0x6012D4E")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "16")]
        get
        {
            // Reimplemented token=0x06012D4E nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._from;
        }
    }

    [Token(Token = "0x17003078")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002ETo1
    {
        [Token(Token = "0x6012D4F")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "17")]
        get
        {
            // Reimplemented token=0x06012D4F nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._to;
        }
    }

    [Token(Token = "0x6012D50")]
    [Address(RVA = "0x11A4930", Offset = "0x11A3330", VA = "0x1811A4930")]
    internal SplitOperation(ushort id, ItemController controller, SplitResult splitResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D50 token=0x6012D50 RVA=0x11A4930");
    }

    [Token(Token = "0x6012D51")]
    [Address(RVA = "0x11A4B50", Offset = "0x11A3550", VA = "0x1811A4B50", Slot = "13")]
    [AsyncStateMachine(typeof(_003CExecuteInternal_003Ed__13))]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D51 token=0x6012D51 RVA=0x11A4B50");
    }

    [Token(Token = "0x6012D52")]
    [Address(RVA = "0x11A4CD0", Offset = "0x11A36D0", VA = "0x1811A4CD0", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D52 token=0x6012D52 RVA=0x11A4CD0");
    }

    [Token(Token = "0x6012D53")]
    [Address(RVA = "0x11A4F00", Offset = "0x11A3900", VA = "0x1811A4F00", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D53 token=0x6012D53 RVA=0x11A4F00");
    }

    [Token(Token = "0x6012D54")]
    [Address(RVA = "0x11A5150", Offset = "0x11A3B50", VA = "0x1811A5150", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D54 token=0x6012D54 RVA=0x11A5150");
    }
}

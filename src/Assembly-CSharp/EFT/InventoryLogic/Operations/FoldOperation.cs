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

[Token(Token = "0x200315A")]
public sealed class FoldOperation
    : AbstractAsyncOperation<FoldResult>,
        IOneItemOperation,
        IInventoryOperation,
        IObservedOperation,
        IOperationInfo
{
    [Serializable]
    [Token(Token = "0x200315B")]
    public sealed class FoldCommand : CommandWithOwner
    {
        [Token(Token = "0x40100B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x40100B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [JsonProperty("item")]
        public string Item;

        [Token(Token = "0x40100B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [JsonProperty("value")]
        public bool Value;

        [Token(Token = "0x6012C6E")]
        [Address(RVA = "0x1195140", Offset = "0x1193B40", VA = "0x181195140")]
        public FoldCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C6E token=0x6012C6E RVA=0x1195140");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200315C")]
    [CompilerGenerated]
    private struct _003CExecuteInternal_003Ed__15 : IAsyncStateMachine
    {
        [Token(Token = "0x40100B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40100B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x40100B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public FoldOperation _003C_003E4__this;

        [Token(Token = "0x40100B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012C6F")]
        [Address(RVA = "0x11951D0", Offset = "0x1193BD0", VA = "0x1811951D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C6F token=0x6012C6F RVA=0x11951D0");
        }

        [Token(Token = "0x6012C70")]
        [Address(RVA = "0x1195510", Offset = "0x1193F10", VA = "0x181195510", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C70 token=0x6012C70 RVA=0x1195510");
        }
    }

    [Token(Token = "0x40100AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private readonly FoldableComponent Foldable__BackingField;

    [Token(Token = "0x40100AD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private readonly bool NewValue__BackingField;

    [Token(Token = "0x40100AE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private readonly ItemAddress _from;

    [Token(Token = "0x40100AF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly Item _item;

    [Token(Token = "0x17003042")]
    public FoldableComponent Foldable
    {
        [Token(Token = "0x6012C64")]
        [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012C64 nativeRVA=0x722830.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Foldable__BackingField;
        }
    }

    [Token(Token = "0x17003043")]
    public bool NewValue
    {
        [Token(Token = "0x6012C65")]
        [Address(RVA = "0x1194870", Offset = "0x1193270", VA = "0x181194870")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012C65 nativeRVA=0x1194870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.NewValue__BackingField;
        }
    }

    [Token(Token = "0x17003044")]
    private Item EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EItem1
    {
        [Token(Token = "0x6012C66")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "15")]
        get
        {
            // Reimplemented token=0x06012C66 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._item;
        }
    }

    [Token(Token = "0x17003045")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EFrom1
    {
        [Token(Token = "0x6012C67")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "16")]
        get
        {
            // Reimplemented token=0x06012C67 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._from;
        }
    }

    [Token(Token = "0x17003046")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002ETo1
    {
        [Token(Token = "0x6012C68")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "17")]
        get
        {
            // Reimplemented token=0x06012C68 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._from;
        }
    }

    [Token(Token = "0x6012C69")]
    [Address(RVA = "0x1194880", Offset = "0x1193280", VA = "0x181194880")]
    internal FoldOperation(ushort id, ItemController controller, FoldResult foldResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C69 token=0x6012C69 RVA=0x1194880");
    }

    [Token(Token = "0x6012C6A")]
    [Address(RVA = "0x1194A70", Offset = "0x1193470", VA = "0x181194A70", Slot = "13")]
    [AsyncStateMachine(typeof(_003CExecuteInternal_003Ed__15))]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C6A token=0x6012C6A RVA=0x1194A70");
    }

    [Token(Token = "0x6012C6B")]
    [Address(RVA = "0x1194BF0", Offset = "0x11935F0", VA = "0x181194BF0", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C6B token=0x6012C6B RVA=0x1194BF0");
    }

    [Token(Token = "0x6012C6C")]
    [Address(RVA = "0x1194CC0", Offset = "0x11936C0", VA = "0x181194CC0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C6C token=0x6012C6C RVA=0x1194CC0");
    }

    [Token(Token = "0x6012C6D")]
    [Address(RVA = "0x1194EE0", Offset = "0x11938E0", VA = "0x181194EE0", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012C6D token=0x6012C6D RVA=0x1194EE0");
    }
}

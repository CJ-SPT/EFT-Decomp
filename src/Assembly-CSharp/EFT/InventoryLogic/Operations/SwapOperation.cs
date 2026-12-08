// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x2003195")]
public sealed class SwapOperation : PossibleDestroyOperation<SwapResult>, ITwoItemOperation, IOneItemOperation, IInventoryOperation
{
    [Serializable]
    [Token(Token = "0x2003196")]
    public sealed class SwapCommand : CommandWithOwners
    {
        [Token(Token = "0x4010164")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x4010165")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        [JsonProperty("item")]
        public string Item;

        [Token(Token = "0x4010166")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        [JsonProperty("to")]
        public BackEndInventoryController.FullItemLocation To;

        [Token(Token = "0x4010167")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        [JsonProperty("item2")]
        public string Item2;

        [Token(Token = "0x4010168")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        [JsonProperty("to2")]
        public BackEndInventoryController.FullItemLocation To2;

        [Token(Token = "0x4010169")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        [JsonProperty("fromOwner2", NullValueHandling = NullValueHandling.Ignore)]
        public OwnerInfo FromOwner2;

        [Token(Token = "0x401016A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        [JsonProperty("toOwner2", NullValueHandling = NullValueHandling.Ignore)]
        public OwnerInfo ToOwner2;

        [Token(Token = "0x6012D6B")]
        [Address(RVA = "0x11A70A0", Offset = "0x11A5AA0", VA = "0x1811A70A0")]
        public SwapCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D6B token=0x6012D6B RVA=0x11A70A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003197")]
    [CompilerGenerated]
    private struct _003CExecuteInternal_003Ed__25 : IAsyncStateMachine
    {
        [Token(Token = "0x401016B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x401016C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x401016D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SwapOperation _003C_003E4__this;

        [Token(Token = "0x401016E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6012D6C")]
        [Address(RVA = "0x11A7130", Offset = "0x11A5B30", VA = "0x1811A7130", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D6C token=0x6012D6C RVA=0x11A7130");
        }

        [Token(Token = "0x6012D6D")]
        [Address(RVA = "0x11A79D0", Offset = "0x11A63D0", VA = "0x1811A79D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D6D token=0x6012D6D RVA=0x11A79D0");
        }
    }

    [Token(Token = "0x401015E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private readonly ItemAddress _to;

    [Token(Token = "0x401015F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly Item _item2;

    [Token(Token = "0x4010160")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private readonly ItemAddress _from2;

    [Token(Token = "0x4010161")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private readonly ItemAddress _to2;

    [Token(Token = "0x4010162")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private readonly Item Item__BackingField;

    [Token(Token = "0x4010163")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private readonly ItemAddress From__BackingField;

    [Token(Token = "0x17003079")]
    public override Item Item
    {
        [Token(Token = "0x6012D5D")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40", Slot = "16")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012D5D nativeRVA=0x702D40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Item__BackingField;
        }
    }

    [Token(Token = "0x1700307A")]
    protected override ItemAddress From
    {
        [Token(Token = "0x6012D5E")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50", Slot = "17")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012D5E nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.From__BackingField;
        }
    }

    [Token(Token = "0x1700307B")]
    private Item EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EItem1
    {
        [Token(Token = "0x6012D5F")]
        [Address(RVA = "0x1196670", Offset = "0x1195070", VA = "0x181196670", Slot = "22")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D5F token=0x6012D5F RVA=0x1196670"); }
    }

    [Token(Token = "0x1700307C")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EFrom1
    {
        [Token(Token = "0x6012D60")]
        [Address(RVA = "0x1196690", Offset = "0x1195090", VA = "0x181196690", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D60 token=0x6012D60 RVA=0x1196690"); }
    }

    [Token(Token = "0x1700307D")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002ETo1
    {
        [Token(Token = "0x6012D61")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "24")]
        get
        {
            // Reimplemented token=0x06012D61 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._to;
        }
    }

    [Token(Token = "0x1700307E")]
    private Item EFT_002EInventoryLogic_002EOperations_002EITwoItemOperation_002EItem2
    {
        [Token(Token = "0x6012D62")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "19")]
        get
        {
            // Reimplemented token=0x06012D62 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._item2;
        }
    }

    [Token(Token = "0x1700307F")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EITwoItemOperation_002EFrom2
    {
        [Token(Token = "0x6012D63")]
        [Address(RVA = "0x7229D0", Offset = "0x7213D0", VA = "0x1807229D0", Slot = "20")]
        get
        {
            // Reimplemented token=0x06012D63 nativeRVA=0x7229D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._from2;
        }
    }

    [Token(Token = "0x17003080")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EITwoItemOperation_002ETo2
    {
        [Token(Token = "0x6012D64")]
        [Address(RVA = "0x702D30", Offset = "0x701730", VA = "0x180702D30", Slot = "21")]
        get
        {
            // Reimplemented token=0x06012D64 nativeRVA=0x702D30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._to2;
        }
    }

    [Token(Token = "0x17003081")]
    protected override bool DestroysMainItem
    {
        [Token(Token = "0x6012D65")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "18")]
        get
        {
            // Reimplemented token=0x06012D65 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6012D66")]
    [Address(RVA = "0x11A60E0", Offset = "0x11A4AE0", VA = "0x1811A60E0")]
    internal SwapOperation(ushort id, ItemController controller, SwapResult swapResult, [CanBeNull] IEnumerable<ItemsCount> itemsToDestroy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D66 token=0x6012D66 RVA=0x11A60E0");
    }

    [Token(Token = "0x6012D67")]
    [Address(RVA = "0x11A63E0", Offset = "0x11A4DE0", VA = "0x1811A63E0", Slot = "13")]
    [AsyncStateMachine(typeof(_003CExecuteInternal_003Ed__25))]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D67 token=0x6012D67 RVA=0x11A63E0");
    }

    [Token(Token = "0x6012D68")]
    [Address(RVA = "0x11A6560", Offset = "0x11A4F60", VA = "0x1811A6560", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D68 token=0x6012D68 RVA=0x11A6560");
    }

    [Token(Token = "0x6012D69")]
    [Address(RVA = "0x11A6810", Offset = "0x11A5210", VA = "0x1811A6810", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D69 token=0x6012D69 RVA=0x11A6810");
    }

    [Token(Token = "0x6012D6A")]
    [Address(RVA = "0x11A6A60", Offset = "0x11A5460", VA = "0x1811A6A60", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D6A token=0x6012D6A RVA=0x11A6A60");
    }
}

// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Comfort.Common;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x200319C")]
public class ToggleOperation
    : AbstractAsyncOperation<ToggleResult>,
        IOneItemOperation,
        IInventoryOperation,
        IObservedOperation,
        IOperationInfo
{
    [Serializable]
    [Token(Token = "0x200319D")]
    public sealed class ToggleCommand : CommandWithOwner
    {
        [Token(Token = "0x4010184")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x4010185")]
        [FieldOffset(Offset = "0x20")]
        [JsonProperty("item")]
        public string Item;

        [Token(Token = "0x4010186")]
        [FieldOffset(Offset = "0x28")]
        [JsonProperty("value")]
        public bool Value;

        [Token(Token = "0x6012D89")]
        [Address(RVA = "0x11A9670", Offset = "0x11A8070", VA = "0x1811A9670")]
        public ToggleCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D89 token=0x6012D89 RVA=0x11A9670");
        }
    }

    [Token(Token = "0x401017E")]
    protected const int NVG_ON_ID = 20;

    [Token(Token = "0x401017F")]
    protected const int FACESHIELD_ON_ID = 400;

    [Token(Token = "0x4010180")]
    [FieldOffset(Offset = "0x68")]
    protected readonly TogglableComponent Togglable;

    [Token(Token = "0x4010181")]
    [FieldOffset(Offset = "0x70")]
    private readonly ItemAddress _from;

    [Token(Token = "0x4010182")]
    [FieldOffset(Offset = "0x78")]
    private readonly Item _item;

    [Token(Token = "0x4010183")]
    [FieldOffset(Offset = "0x80")]
    private readonly bool _newValue;

    [Token(Token = "0x17003088")]
    private Item EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EItem1
    {
        [Token(Token = "0x6012D81")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "15")]
        get
        {
            // Reimplemented token=0x06012D81 nativeRVA=0x722900.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._item;
        }
    }

    [Token(Token = "0x17003089")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002EFrom1
    {
        [Token(Token = "0x6012D82")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "16")]
        get
        {
            // Reimplemented token=0x06012D82 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._from;
        }
    }

    [Token(Token = "0x1700308A")]
    private ItemAddress EFT_002EInventoryLogic_002EOperations_002EIOneItemOperation_002ETo1
    {
        [Token(Token = "0x6012D83")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "17")]
        get
        {
            // Reimplemented token=0x06012D83 nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._from;
        }
    }

    [Token(Token = "0x6012D84")]
    [Address(RVA = "0x11A8E80", Offset = "0x11A7880", VA = "0x1811A8E80")]
    internal ToggleOperation(ushort id, ItemController controller, ToggleResult toggleResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D84 token=0x6012D84 RVA=0x11A8E80");
    }

    [Token(Token = "0x6012D85")]
    [Address(RVA = "0x11A9050", Offset = "0x11A7A50", VA = "0x1811A9050", Slot = "13")]
    protected override Task<IResult> ExecuteInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D85 token=0x6012D85 RVA=0x11A9050");
    }

    [Token(Token = "0x6012D86")]
    [Address(RVA = "0x11A9140", Offset = "0x11A7B40", VA = "0x1811A9140", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D86 token=0x6012D86 RVA=0x11A9140");
    }

    [Token(Token = "0x6012D87")]
    [Address(RVA = "0x11A9210", Offset = "0x11A7C10", VA = "0x1811A9210", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D87 token=0x6012D87 RVA=0x11A9210");
    }

    [Token(Token = "0x6012D88")]
    [Address(RVA = "0x11A9410", Offset = "0x11A7E10", VA = "0x1811A9410", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012D88 token=0x6012D88 RVA=0x11A9410");
    }
}

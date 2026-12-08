// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Il2CppDummyDll;
using JsonType;
using Newtonsoft.Json;

namespace EFT.InventoryLogic.Operations;

[Token(Token = "0x20031B4")]
public sealed class ApplyInventoryChangesOperation : AbstractOperation
{
    [Serializable]
    [Token(Token = "0x20031B5")]
    public sealed class ApplyInventoryChangesCommand : BaseInventoryCommand
    {
        [Token(Token = "0x40101CB")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("Action")]
        public string Action;

        [Token(Token = "0x40101CC")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("changedItems")]
        public IEnumerable<FlatItem> ChangedItems;

        [Token(Token = "0x17003094")]
        public override bool Queued
        {
            [Token(Token = "0x6012DDF")]
            [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "4")]
            get
            {
                // Reimplemented token=0x06012DDF nativeRVA=0x6C3680.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return false;
            }
        }

        [Token(Token = "0x6012DE0")]
        [Address(RVA = "0x11B0070", Offset = "0x11AEA70", VA = "0x1811B0070")]
        public ApplyInventoryChangesCommand()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DE0 token=0x6012DE0 RVA=0x11B0070");
        }
    }

    [Token(Token = "0x20031B6")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40101CD")]
        [FieldOffset(Offset = "0x0")]
        public static Func<GridAddResult, FlatItem> _003C0_003E__FlatItemSelector;
    }

    [Token(Token = "0x40101C9")]
    [FieldOffset(Offset = "0x40")]
    private readonly InventoryController _inventoryController;

    [Token(Token = "0x40101CA")]
    [FieldOffset(Offset = "0x48")]
    private readonly ApplySortItemsPositionResult _sortResult;

    [Token(Token = "0x6012DD9")]
    [Address(RVA = "0x11AF2C0", Offset = "0x11ADCC0", VA = "0x1811AF2C0")]
    public ApplyInventoryChangesOperation(ushort id, InventoryController controller, ApplySortItemsPositionResult sortResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DD9 token=0x6012DD9 RVA=0x11AF2C0");
    }

    [Token(Token = "0x6012DDA")]
    [Address(RVA = "0x11AF3A0", Offset = "0x11ADDA0", VA = "0x1811AF3A0", Slot = "8")]
    protected override void ExecuteInternal(Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DDA token=0x6012DDA RVA=0x11AF3A0");
    }

    [Token(Token = "0x6012DDB")]
    [Address(RVA = "0x11AFA40", Offset = "0x11AE440", VA = "0x1811AFA40")]
    private static FlatItem FlatItemSelector(GridAddResult itemResult)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DDB token=0x6012DDB RVA=0x11AFA40");
    }

    [Token(Token = "0x6012DDC")]
    [Address(RVA = "0x11AFD80", Offset = "0x11AE780", VA = "0x1811AFD80", Slot = "9")]
    public override InventoryOperationDescriptor ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DDC token=0x6012DDC RVA=0x11AFD80");
    }

    [Token(Token = "0x6012DDD")]
    [Address(RVA = "0x11AFDD0", Offset = "0x11AE7D0", VA = "0x1811AFDD0", Slot = "12")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DDD token=0x6012DDD RVA=0x11AFDD0");
    }

    [Token(Token = "0x6012DDE")]
    [Address(RVA = "0x11AFE10", Offset = "0x11AE810", VA = "0x1811AFE10", Slot = "10")]
    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012DDE token=0x6012DDE RVA=0x11AFE10");
    }
}

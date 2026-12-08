// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using Il2CppDummyDll;

namespace EFT.Interactive;

[Token(Token = "0x20034F8")]
public sealed class TransferItemRequirement : ExfiltrationRequirement
{
    [Token(Token = "0x20034F9")]
    public sealed class PreparedTransferResult : IOperationResult, IRollable
    {
        [Token(Token = "0x20034FA")]
        [CompilerGenerated]
        private sealed class _003C_003Ec__DisplayClass4_0
        {
            [Token(Token = "0x4010F73")]
            [FieldOffset(Offset = "0x10")]
            public ItemController itemController;

            [Token(Token = "0x60144F4")]
            [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
            public _003C_003Ec__DisplayClass4_0()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144F4 token=0x60144F4 RVA=0x6C2000");
            }

            [Token(Token = "0x60144F5")]
            [Address(RVA = "0x1359230", Offset = "0x1357C30", VA = "0x181359230")]
            internal bool _003CCanExecute_003Eb__0(IOperationResult operationResult)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144F5 token=0x60144F5 RVA=0x1359230");
            }
        }

        [Token(Token = "0x4010F72")]
        [FieldOffset(Offset = "0x10")]
        public readonly IReadOnlyList<IOperationResult> OperationResults;

        [Token(Token = "0x60144F0")]
        [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
        public PreparedTransferResult(IReadOnlyList<IOperationResult> operationResults)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144F0 token=0x60144F0 RVA=0x700780");
        }

        [Token(Token = "0x60144F1")]
        [Address(RVA = "0x1358E50", Offset = "0x1357850", VA = "0x181358E50", Slot = "6")]
        public void RollBack()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144F1 token=0x60144F1 RVA=0x1358E50");
        }

        [Token(Token = "0x60144F2")]
        [Address(RVA = "0x1358E90", Offset = "0x1357890", VA = "0x181358E90", Slot = "4")]
        public void RaiseEvents(IItemOwner controller, CommandStatus status)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144F2 token=0x60144F2 RVA=0x1358E90");
        }

        [Token(Token = "0x60144F3")]
        [Address(RVA = "0x1359110", Offset = "0x1357B10", VA = "0x181359110", Slot = "5")]
        public bool CanExecute(ItemController itemController)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144F3 token=0x60144F3 RVA=0x1359110");
        }
    }

    [Token(Token = "0x20034FB")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass11_0
    {
        [Token(Token = "0x4010F74")]
        [FieldOffset(Offset = "0x10")]
        public TransferItemRequirement _003C_003E4__this;

        [Token(Token = "0x4010F75")]
        [FieldOffset(Offset = "0x18")]
        public Player player;

        [Token(Token = "0x60144F6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144F6 token=0x60144F6 RVA=0x6C2000");
        }

        [Token(Token = "0x60144F7")]
        [Address(RVA = "0x1359290", Offset = "0x1357C90", VA = "0x181359290")]
        internal bool _003CTransferExitItems_003Eb__0(ExfiltrationPoint x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144F7 token=0x60144F7 RVA=0x1359290");
        }

        [Token(Token = "0x60144F8")]
        [Address(RVA = "0x1359320", Offset = "0x1357D20", VA = "0x181359320")]
        internal void _003CTransferExitItems_003Eb__1(IResult error)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144F8 token=0x60144F8 RVA=0x1359320");
        }
    }

    [Token(Token = "0x20034FC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x4010F76")]
        [FieldOffset(Offset = "0x10")]
        public TransferItemRequirement _003C_003E4__this;

        [Token(Token = "0x4010F77")]
        [FieldOffset(Offset = "0x18")]
        public ExfiltrationPoint point;

        [Token(Token = "0x60144F9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144F9 token=0x60144F9 RVA=0x6C2000");
        }

        [Token(Token = "0x60144FA")]
        [Address(RVA = "0x1359360", Offset = "0x1357D60", VA = "0x181359360")]
        internal void _003CStart_003Eb__0(AddItemEventArgs addItemEventArgs)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144FA token=0x60144FA RVA=0x1359360");
        }
    }

    [Token(Token = "0x20034FD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass7_0
    {
        [Token(Token = "0x4010F78")]
        [FieldOffset(Offset = "0x10")]
        public string profileId;

        [Token(Token = "0x60144FB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass7_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144FB token=0x60144FB RVA=0x6C2000");
        }

        [Token(Token = "0x60144FC")]
        [Address(RVA = "0x1359520", Offset = "0x1357F20", VA = "0x181359520")]
        internal bool _003CGetLocalizedTip_003Eb__0(IPlayer x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144FC token=0x60144FC RVA=0x1359520");
        }
    }

    [Token(Token = "0x4010F71")]
    [FieldOffset(Offset = "0x30")]
    private ItemController _itemController;

    [Token(Token = "0x1700350F")]
    public ItemController ItemController
    {
        [Token(Token = "0x60144E3")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x060144E3 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._itemController;
        }
    }

    [Token(Token = "0x60144E4")]
    [Address(RVA = "0x1356070", Offset = "0x1354A70", VA = "0x181356070")]
    private ExfiltrationPoint TryGetOwnerExfilPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144E4 token=0x60144E4 RVA=0x1356070");
    }

    [Token(Token = "0x60144E5")]
    [Address(RVA = "0x1356130", Offset = "0x1354B30", VA = "0x181356130", Slot = "10")]
    public override bool Met(Player player, ExfiltrationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144E5 token=0x60144E5 RVA=0x1356130");
    }

    [Token(Token = "0x60144E6")]
    [Address(RVA = "0x13561F0", Offset = "0x1354BF0", VA = "0x1813561F0", Slot = "13")]
    public override void Start(ExfiltrationPoint point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144E6 token=0x60144E6 RVA=0x13561F0");
    }

    [Token(Token = "0x60144E7")]
    [Address(RVA = "0x13566B0", Offset = "0x13550B0", VA = "0x1813566B0", Slot = "9")]
    public override string GetLocalizedTip(string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144E7 token=0x60144E7 RVA=0x13566B0");
    }

    [Token(Token = "0x60144E8")]
    [Address(RVA = "0x1356BD0", Offset = "0x13555D0", VA = "0x181356BD0")]
    public bool TransferExitItem(Player player, Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144E8 token=0x60144E8 RVA=0x1356BD0");
    }

    [Token(Token = "0x60144E9")]
    [Address(RVA = "0x1356E50", Offset = "0x1355850", VA = "0x181356E50")]
    public bool CanTransferItems(Player player, out int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144E9 token=0x60144E9 RVA=0x1356E50");
    }

    [Token(Token = "0x60144EA")]
    [Address(RVA = "0x1357260", Offset = "0x1355C60", VA = "0x181357260")]
    public bool TryGetTransferItems(Player player, out ItemsCount[] items, out int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144EA token=0x60144EA RVA=0x1357260");
    }

    [Token(Token = "0x60144EB")]
    [Address(RVA = "0x1357AD0", Offset = "0x13564D0", VA = "0x181357AD0")]
    public bool TransferExitItems(Player player, IReadOnlyCollection<ItemsCount> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144EB token=0x60144EB RVA=0x1357AD0");
    }

    [Token(Token = "0x60144EC")]
    [Address(RVA = "0x1358120", Offset = "0x1356B20", VA = "0x181358120")]
    public OperationResult<PreparedTransferResult> TransferExitItems(
        Player player,
        ExfiltrationPoint point,
        IReadOnlyCollection<ItemsCount> items,
        bool simulate
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144EC token=0x60144EC RVA=0x1358120");
    }

    [Token(Token = "0x60144ED")]
    [Address(RVA = "0x1358CE0", Offset = "0x13576E0", VA = "0x181358CE0", Slot = "14")]
    public override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144ED token=0x60144ED RVA=0x1358CE0");
    }

    [Token(Token = "0x60144EE")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public TransferItemRequirement()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144EE token=0x60144EE RVA=0x6C2000");
    }

    [Token(Token = "0x60144EF")]
    [Address(RVA = "0x1358DD0", Offset = "0x13577D0", VA = "0x181358DD0")]
    [CompilerGenerated]
    private bool _003CTryGetOwnerExfilPoint_003Eb__3_0(ExfiltrationPoint x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060144EF token=0x60144EF RVA=0x1358DD0");
    }
}

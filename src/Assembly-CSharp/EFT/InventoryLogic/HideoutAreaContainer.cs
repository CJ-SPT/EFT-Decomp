// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002EAE")]
public sealed class HideoutAreaContainer : CompoundItem
{
    [Token(Token = "0x2002EAF")]
    private sealed class HideoutAreaGrid : Grid
    {
        [Token(Token = "0x6011E03")]
        [Address(RVA = "0x10C29C0", Offset = "0x10C13C0", VA = "0x1810C29C0")]
        public HideoutAreaGrid(Grid grid, CompoundItem parentItem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E03 token=0x6011E03 RVA=0x10C29C0");
        }

        [Token(Token = "0x6011E04")]
        [Address(RVA = "0x10C2AF0", Offset = "0x10C14F0", VA = "0x1810C2AF0", Slot = "18")]
        protected override OperationResult<GridAddResult> AddInternal(
            Item item,
            LocationInGrid location,
            bool simulate,
            bool ignoreRestrictions
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E04 token=0x6011E04 RVA=0x10C2AF0");
        }

        [Token(Token = "0x6011E05")]
        [Address(RVA = "0x10C2D70", Offset = "0x10C1770", VA = "0x1810C2D70", Slot = "17")]
        public override bool CheckCompatibility(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E05 token=0x6011E05 RVA=0x10C2D70");
        }

        [Token(Token = "0x6011E06")]
        [Address(RVA = "0x10C2D80", Offset = "0x10C1780", VA = "0x1810C2D80", Slot = "20")]
        public override LocationInGrid FindFreeSpace(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E06 token=0x6011E06 RVA=0x10C2D80");
        }
    }

    [Token(Token = "0x17002CE2")]
    public override bool CanBePickedUp
    {
        [Token(Token = "0x6011E00")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "17")]
        get
        {
            // Reimplemented token=0x06011E00 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6011E01")]
    [Address(RVA = "0x10C26B0", Offset = "0x10C10B0", VA = "0x1810C26B0")]
    public HideoutAreaContainer(string id, HideoutAreaContainerTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E01 token=0x6011E01 RVA=0x10C26B0");
    }

    [Token(Token = "0x6011E02")]
    [Address(RVA = "0x10C2860", Offset = "0x10C1260", VA = "0x1810C2860")]
    [CompilerGenerated]
    private Grid _003C_002Ector_003Eb__3_0(Grid x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011E02 token=0x6011E02 RVA=0x10C2860");
    }
}

// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DD7")]
public sealed class ReferenceGrid : Grid
{
    [Token(Token = "0x2002DD8")]
    private sealed class ReferenceItemAddress : GridItemAddress
    {
        [Token(Token = "0x400F5BB")]
        [FieldOffset(Offset = "0x30")]
        private readonly bool _canAcceptItems;

        [Token(Token = "0x6011AE7")]
        [Address(RVA = "0x1084580", Offset = "0x1082F80", VA = "0x181084580")]
        public ReferenceItemAddress(Grid grid, LocationInGrid locationInGrid, bool canAcceptItems)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AE7 token=0x6011AE7 RVA=0x1084580");
        }

        [Token(Token = "0x6011AE8")]
        [Address(RVA = "0x10845B0", Offset = "0x1082FB0", VA = "0x1810845B0", Slot = "12")]
        public override Option CanAccept(Item item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AE8 token=0x6011AE8 RVA=0x10845B0");
        }
    }

    [Token(Token = "0x2002DD9")]
    private sealed class GridItemReferenceCollection : GridItemCollection
    {
        [Token(Token = "0x6011AE9")]
        [Address(RVA = "0x10846A0", Offset = "0x10830A0", VA = "0x1810846A0", Slot = "6")]
        public override void Add(Item item, Grid grid, LocationInGrid location)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AE9 token=0x6011AE9 RVA=0x10846A0");
        }

        [Token(Token = "0x6011AEA")]
        [Address(RVA = "0x1084750", Offset = "0x1083150", VA = "0x181084750", Slot = "7")]
        public override void Remove(Item item, Grid grid)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AEA token=0x6011AEA RVA=0x1084750");
        }

        [Token(Token = "0x6011AEB")]
        [Address(RVA = "0x10847E0", Offset = "0x10831E0", VA = "0x1810847E0")]
        public GridItemReferenceCollection()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AEB token=0x6011AEB RVA=0x10847E0");
        }
    }

    [Token(Token = "0x400F5B9")]
    [FieldOffset(Offset = "0x78")]
    private readonly bool _canAcceptItems;

    [Token(Token = "0x400F5BA")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private readonly GridItemCollection ItemCollection__BackingField;

    [Token(Token = "0x17002C02")]
    public override GridItemCollection ItemCollection
    {
        [Token(Token = "0x6011AE3")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60", Slot = "15")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06011AE3 nativeRVA=0x702D60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ItemCollection__BackingField;
        }
    }

    [Token(Token = "0x6011AE4")]
    [Address(RVA = "0x10840C0", Offset = "0x1082AC0", VA = "0x1810840C0")]
    public ReferenceGrid(
        string id,
        int gridWidth,
        int gridHeight,
        bool canStretchVertically,
        bool canStretchHorizontally,
        ItemFilter[] filters,
        CompoundItem parentItem,
        bool canAcceptItems = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AE4 token=0x6011AE4 RVA=0x10840C0");
    }

    [Token(Token = "0x6011AE5")]
    [Address(RVA = "0x10841F0", Offset = "0x1082BF0", VA = "0x1810841F0", Slot = "19")]
    protected override OperationResult<ContainerRemoveResult> RemoveInternal(Item item, bool simulate, bool ignoreRestrictions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AE5 token=0x6011AE5 RVA=0x10841F0");
    }

    [Token(Token = "0x6011AE6")]
    [Address(RVA = "0x1084500", Offset = "0x1082F00", VA = "0x181084500", Slot = "16")]
    public override GridItemAddress CreateItemAddress(LocationInGrid location)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011AE6 token=0x6011AE6 RVA=0x1084500");
    }
}

// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.UI;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030EF")]
public sealed class AreaStashItemContext : InventorySelectableItemContext, IFavoriteContextComponent
{
    [Token(Token = "0x20030F0")]
    public enum EItemType
    {
        [Token(Token = "0x400FFA6")]
        Inventory,

        [Token(Token = "0x400FFA7")]
        AreaStash,

        [Token(Token = "0x400FFA8")]
        HandoverWindow,
    }

    [Token(Token = "0x400FFA0")]
    [FieldOffset(Offset = "0x90")]
    private readonly EItemViewComponent[] _areaStashViewComponents;

    [Token(Token = "0x400FFA1")]
    [FieldOffset(Offset = "0x98")]
    private readonly EItemType _itemType;

    [Token(Token = "0x400FFA2")]
    [FieldOffset(Offset = "0xA0")]
    private readonly FavoriteItemsStorage _favoriteItems;

    [Token(Token = "0x400FFA3")]
    [FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private readonly bool ModificationAvailable__BackingField;

    [Token(Token = "0x400FFA4")]
    [FieldOffset(Offset = "0xA9")]
    [CompilerGenerated]
    private readonly bool AddingToFavoriteAvailable__BackingField;

    [Token(Token = "0x17002FFA")]
    public override ItemRotation? RotationLock
    {
        [Token(Token = "0x6012AA3")]
        [Address(RVA = "0x117BDD0", Offset = "0x117A7D0", VA = "0x18117BDD0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AA3 token=0x6012AA3 RVA=0x117BDD0"); }
    }

    [Token(Token = "0x17002FFB")]
    private bool IsPlayerStash
    {
        [Token(Token = "0x6012AA4")]
        [Address(RVA = "0x117BE30", Offset = "0x117A830", VA = "0x18117BE30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AA4 token=0x6012AA4 RVA=0x117BE30"); }
    }

    [Token(Token = "0x17002FFC")]
    public override bool ModificationAvailable
    {
        [Token(Token = "0x6012AA5")]
        [Address(RVA = "0x8C3F10", Offset = "0x8C2910", VA = "0x1808C3F10", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012AA5 nativeRVA=0x8C3F10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ModificationAvailable__BackingField;
        }
    }

    [Token(Token = "0x17002FFD")]
    public bool AddingToFavoriteAvailable
    {
        [Token(Token = "0x6012AA6")]
        [Address(RVA = "0x8D4310", Offset = "0x8D2D10", VA = "0x1808D4310", Slot = "30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06012AA6 nativeRVA=0x8D4310.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AddingToFavoriteAvailable__BackingField;
        }
    }

    [Token(Token = "0x17002FFE")]
    private FavoriteItemsStorage EFT_002EInventoryLogic_002EIFavoriteContextComponent_002EFavoriteItems
    {
        [Token(Token = "0x6012AA7")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50", Slot = "29")]
        get
        {
            // Reimplemented token=0x06012AA7 nativeRVA=0x702D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._favoriteItems;
        }
    }

    [Token(Token = "0x17002FFF")]
    public override bool DragAvailable
    {
        [Token(Token = "0x6012AA9")]
        [Address(RVA = "0x117BF40", Offset = "0x117A940", VA = "0x18117BF40", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AA9 token=0x6012AA9 RVA=0x117BF40"); }
    }

    [Token(Token = "0x17003000")]
    protected override IEnumerable<EItemViewComponent> ViewComponents
    {
        [Token(Token = "0x6012AAA")]
        [Address(RVA = "0x117C100", Offset = "0x117AB00", VA = "0x18117C100", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AAA token=0x6012AAA RVA=0x117C100"); }
    }

    [Token(Token = "0x6012AA8")]
    [Address(RVA = "0x117BE40", Offset = "0x117A840", VA = "0x18117BE40", Slot = "31")]
    private bool EFT_002EInventoryLogic_002EIFavoriteContextComponent_002EShouldSetFavoriteIcon(Item item, out bool isFavorite)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AA8 token=0x6012AA8 RVA=0x117BE40");
    }

    [Token(Token = "0x6012AAB")]
    [Address(RVA = "0x117C170", Offset = "0x117AB70", VA = "0x18117C170", Slot = "15")]
    public override ContextInteractions<EItemInfoButton> GetItemContextInteractions(Action closeAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AAB token=0x6012AAB RVA=0x117C170");
    }

    [Token(Token = "0x6012AAC")]
    [Address(RVA = "0x117C250", Offset = "0x117AC50", VA = "0x18117C250", Slot = "19")]
    public override bool CanQuickMoveTo(ETargetContainer targetContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AAC token=0x6012AAC RVA=0x117C250");
    }

    [Token(Token = "0x6012AAD")]
    [Address(RVA = "0x117C270", Offset = "0x117AC70", VA = "0x18117C270")]
    public AreaStashItemContext(Item item, EItemType itemType, FavoriteItemsStorage favoriteItems, bool addingToFavoriteAvailable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AAD token=0x6012AAD RVA=0x117C270");
    }

    [Token(Token = "0x6012AAE")]
    [Address(RVA = "0x117C400", Offset = "0x117AE00", VA = "0x18117C400")]
    private AreaStashItemContext(
        Item item,
        bool modificationAvailable,
        EItemType itemType,
        FavoriteItemsStorage favoriteItems,
        bool addingToFavoriteAvailable,
        AreaStashItemContext source
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AAE token=0x6012AAE RVA=0x117C400");
    }

    [Token(Token = "0x6012AAF")]
    [Address(RVA = "0x117C610", Offset = "0x117B010", VA = "0x18117C610", Slot = "13")]
    public override ItemContext CreateChild(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012AAF token=0x6012AAF RVA=0x117C610");
    }
}

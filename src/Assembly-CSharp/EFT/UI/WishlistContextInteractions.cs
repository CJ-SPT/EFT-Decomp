// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20038D7")]
public class WishlistContextInteractions : ContextInteractions<WishlistContextInteractions.EWishlistInteractions>
{
    [Token(Token = "0x20038D8")]
    public enum EWishlistInteractions
    {
        [Token(Token = "0x4012445")]
        Quests,

        [Token(Token = "0x4012446")]
        Equipment,

        [Token(Token = "0x4012447")]
        Hideout,

        [Token(Token = "0x4012448")]
        Other,

        [Token(Token = "0x4012449")]
        Trading,

        [Token(Token = "0x401244A")]
        RemoveFromWishlist,
    }

    [Token(Token = "0x4012442")]
    [FieldOffset(Offset = "0x38")]
    private readonly Dictionary<EWishlistInteractions, string> _customNames;

    [Token(Token = "0x4012443")]
    [FieldOffset(Offset = "0x40")]
    private readonly ItemContext _itemContext;

    [Token(Token = "0x17003880")]
    public override Dictionary<EWishlistInteractions, string> CustomNames
    {
        [Token(Token = "0x6015BE3")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "7")]
        get
        {
            // Reimplemented token=0x06015BE3 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._customNames;
        }
    }

    [Token(Token = "0x17003881")]
    public override bool HasIcons
    {
        [Token(Token = "0x6015BE4")]
        [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "8")]
        get
        {
            // Reimplemented token=0x06015BE4 nativeRVA=0x746A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return true;
        }
    }

    [Token(Token = "0x6015BE5")]
    [Address(RVA = "0x1542CE0", Offset = "0x15416E0", VA = "0x181542CE0")]
    public WishlistContextInteractions(ItemContext itemContext, ItemUiContext uiContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BE5 token=0x6015BE5 RVA=0x1542CE0");
    }

    [Token(Token = "0x6015BE6")]
    [Address(RVA = "0x1543020", Offset = "0x1541A20", VA = "0x181543020", Slot = "10")]
    protected override void ExecuteInteractionInternal(EWishlistInteractions interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BE6 token=0x6015BE6 RVA=0x1543020");
    }

    [Token(Token = "0x6015BE7")]
    [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "11")]
    public override bool IsActive(EWishlistInteractions button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BE7 token=0x6015BE7 RVA=0x746A10");
    }

    [Token(Token = "0x6015BE8")]
    [Address(RVA = "0x1543140", Offset = "0x1541B40", VA = "0x181543140", Slot = "12")]
    public override IResult IsInteractive(EWishlistInteractions button)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BE8 token=0x6015BE8 RVA=0x1543140");
    }

    [Token(Token = "0x6015BE9")]
    [Address(RVA = "0x15434B0", Offset = "0x1541EB0", VA = "0x1815434B0", Slot = "14")]
    public override bool TryGetCustomIcon(EWishlistInteractions key, out Sprite icon)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BE9 token=0x6015BE9 RVA=0x15434B0");
    }

    [Token(Token = "0x6015BEA")]
    [Address(RVA = "0x1543590", Offset = "0x1541F90", VA = "0x181543590")]
    private static EWishlistGroup InteractionToWishlistGroup(EWishlistInteractions interaction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06015BEA token=0x6015BEA RVA=0x1543590");
    }
}

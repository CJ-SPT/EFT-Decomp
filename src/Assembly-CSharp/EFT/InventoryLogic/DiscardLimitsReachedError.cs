// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002E19")]
public sealed class DiscardLimitsReachedError : InventoryError
{
    [Token(Token = "0x400F651")]
    public const string SHORT_WARNING = "InventoryWarning/ItemsToBeDestroyed";

    [Token(Token = "0x400F652")]
    private const string LIMIT_REACHED_FOR_ITEM = "InventoryError/DiscardLimitReached{0}";

    [Token(Token = "0x400F653")]
    private const string LIMIT_REACHED_FOR_CONTAINED_ITEM = "InventoryError/DiscardLimitForContentReached{0}";

    [Token(Token = "0x400F654")]
    private const string LIMIT_REACHED_FOR_STACK = "InventoryError/DiscardLimitForStackReached";

    [Token(Token = "0x400F655")]
    private const string FULL_DESCRIPTION = "InventoryWarning/ItemsWillBeDestroyed";

    [Token(Token = "0x400F656")]
    [FieldOffset(Offset = "0x10")]
    private readonly Item _item;

    [Token(Token = "0x400F657")]
    [FieldOffset(Offset = "0x18")]
    public readonly IEnumerable<ItemsCount> LimitedItems;

    [Token(Token = "0x6011BF0")]
    [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
    public DiscardLimitsReachedError(Item item, IEnumerable<ItemsCount> limitedItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BF0 token=0x6011BF0 RVA=0x106FBB0");
    }

    [Token(Token = "0x6011BF1")]
    [Address(RVA = "0xB5A720", Offset = "0xB59120", VA = "0x180B5A720", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BF1 token=0x6011BF1 RVA=0xB5A720");
    }

    [Token(Token = "0x6011BF2")]
    [Address(RVA = "0x1091AA0", Offset = "0x10904A0", VA = "0x181091AA0", Slot = "4")]
    public override string GetLocalizedDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BF2 token=0x6011BF2 RVA=0x1091AA0");
    }

    [Token(Token = "0x6011BF3")]
    [Address(RVA = "0x1091C50", Offset = "0x1090650", VA = "0x181091C50")]
    public static string GetFullLocalizedDescription(IEnumerable<ItemsCount> limitedItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011BF3 token=0x6011BF3 RVA=0x1091C50");
    }
}

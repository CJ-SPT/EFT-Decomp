// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.InventoryLogic;

[Token(Token = "0x20030E5")]
public sealed class MissingItemsError : LocalizedError
{
    [Token(Token = "0x400FF6C")]
    [FieldOffset(Offset = "0x10")]
    private readonly Item _missingItem;

    [Token(Token = "0x400FF6D")]
    [FieldOffset(Offset = "0x18")]
    private readonly IReadOnlyDictionary<Item, int> _missingChildren;

    [Token(Token = "0x400FF6E")]
    [FieldOffset(Offset = "0x20")]
    private string _localizedDescription;

    [Token(Token = "0x6012A83")]
    [Address(RVA = "0x106FBB0", Offset = "0x106E5B0", VA = "0x18106FBB0")]
    public MissingItemsError([CanBeNull] Item missingItem, IReadOnlyDictionary<Item, int> missingChildren)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A83 token=0x6012A83 RVA=0x106FBB0");
    }

    [Token(Token = "0x6012A84")]
    [Address(RVA = "0x117AE90", Offset = "0x1179890", VA = "0x18117AE90", Slot = "4")]
    public override string GetLocalizedDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A84 token=0x6012A84 RVA=0x117AE90");
    }

    [Token(Token = "0x6012A85")]
    [Address(RVA = "0x117AF00", Offset = "0x1179900", VA = "0x18117AF00")]
    private string CreateLocalizedDescription()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06012A85 token=0x6012A85 RVA=0x117AF00");
    }
}

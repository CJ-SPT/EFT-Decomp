// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Token(Token = "0x2002DFB")]
public sealed class ItemFilter
{
    [Token(Token = "0x400F5E6")]
    [FieldOffset(Offset = "0x10")]
    public bool bluntDamageReduceFromSoftArmor;

    [Token(Token = "0x400F5E7")]
    [FieldOffset(Offset = "0x11")]
    public bool locked;

    [Token(Token = "0x400F5E8")]
    [FieldOffset(Offset = "0x18")]
    public MongoID[] Filter;

    [Token(Token = "0x400F5E9")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("Plate")]
    public MongoID? Plate;

    [Token(Token = "0x400F5EA")]
    [FieldOffset(Offset = "0x40")]
    [CanBeNull]
    public EBodyPartColliderType[] armorColliders;

    [Token(Token = "0x400F5EB")]
    [FieldOffset(Offset = "0x48")]
    [CanBeNull]
    public EArmorPlateCollider[] armorPlateColliders;

    [Token(Token = "0x400F5EC")]
    [FieldOffset(Offset = "0x50")]
    [CanBeNull]
    public MongoID[] ExcludedFilter;

    [Token(Token = "0x6011B43")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ItemFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B43 token=0x6011B43 RVA=0x6C2000");
    }

    [Token(Token = "0x6011B44")]
    [Address(RVA = "0x1086180", Offset = "0x1084B80", VA = "0x181086180")]
    public ItemFilter(IEnumerable<ItemFilter> itemFilters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B44 token=0x6011B44 RVA=0x1086180");
    }

    [Token(Token = "0x6011B45")]
    [Address(RVA = "0x1086190", Offset = "0x1084B90", VA = "0x181086190")]
    public bool CheckItemFilter(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B45 token=0x6011B45 RVA=0x1086190");
    }

    [Token(Token = "0x6011B46")]
    [Address(RVA = "0x10861B0", Offset = "0x1084BB0", VA = "0x1810861B0")]
    public bool CheckItemExcludedFilter(Item item)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B46 token=0x6011B46 RVA=0x10861B0");
    }

    [Token(Token = "0x6011B47")]
    [Address(RVA = "0x10861F0", Offset = "0x1084BF0", VA = "0x1810861F0")]
    public static bool CheckItem(Item item, MongoID[] acceptableNodes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B47 token=0x6011B47 RVA=0x10861F0");
    }

    [Token(Token = "0x6011B48")]
    [Address(RVA = "0x1086590", Offset = "0x1084F90", VA = "0x181086590")]
    private void CopyFrom(IEnumerable<ItemFilter> filters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011B48 token=0x6011B48 RVA=0x1086590");
    }
}

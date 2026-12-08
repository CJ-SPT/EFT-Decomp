// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x20018F8")]
[JsonObject(MemberSerialization.OptIn)]
[BinaryReaderCompatible("ReadDestroyedItem", "WriteDestroyedItem")]
public readonly struct DestroyedItem
{
    [Token(Token = "0x4009400")]
    [FieldOffset(Offset = "0x0")]
    [JsonProperty("id")]
    public readonly MongoID ItemId;

    [Token(Token = "0x4009401")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("count")]
    public readonly int NumberToDestroy;

    [Token(Token = "0x4009402")]
    [FieldOffset(Offset = "0x1C")]
    public readonly int NumberToPreserve;

    [Token(Token = "0x6009ED7")]
    [Address(RVA = "0x2596CF0", Offset = "0x25956F0", VA = "0x182596CF0")]
    public DestroyedItem(MongoID itemId, int numberToDestroy, int numberToPreserve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ED7 token=0x6009ED7 RVA=0x2596CF0");
    }

    [Token(Token = "0x6009ED8")]
    [Address(RVA = "0x2596D70", Offset = "0x2595770", VA = "0x182596D70")]
    public DestroyedItem(ItemsCount itemsCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ED8 token=0x6009ED8 RVA=0x2596D70");
    }

    [Token(Token = "0x6009ED9")]
    [Address(RVA = "0x2596E70", Offset = "0x2595870", VA = "0x182596E70")]
    [JsonConstructor]
    private DestroyedItem([JsonProperty("id")] MongoID itemId, [JsonProperty("count")] int numberToDestroy)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009ED9 token=0x6009ED9 RVA=0x2596E70");
    }

    [Token(Token = "0x6009EDA")]
    [Address(RVA = "0x2596EF0", Offset = "0x25958F0", VA = "0x182596EF0")]
    public void Deconstruct(out string itemId, out int numberToDestroy, out int numberToPreserve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EDA token=0x6009EDA RVA=0x2596EF0");
    }
}

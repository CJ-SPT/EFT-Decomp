// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.Serialization;
using EFT.BinarySerialization;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JsonType;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001C5E")]
[GenerateBinarySerialization]
public sealed class InventoryEquipmentDescriptor
{
    [Token(Token = "0x400A5FE")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("Id")]
    private MongoID _id;

    [Token(Token = "0x400A5FF")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("Items")]
    private FlatItem[] _items;

    [Token(Token = "0x400A600")]
    [FieldOffset(Offset = "0x30")]
    [JsonIgnore]
    public ItemDescriptor Items;

    [Token(Token = "0x600BC2E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public InventoryEquipmentDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC2E token=0x600BC2E RVA=0x6C2000");
    }

    [Token(Token = "0x600BC2F")]
    [Address(RVA = "0x8F6800", Offset = "0x8F5200", VA = "0x1808F6800")]
    public InventoryEquipmentDescriptor(InventoryEquipment equipment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC2F token=0x600BC2F RVA=0x8F6800");
    }

    [Token(Token = "0x600BC30")]
    [Address(RVA = "0x8F68C0", Offset = "0x8F52C0", VA = "0x1808F68C0")]
    public InventoryEquipment ToEquipment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC30 token=0x600BC30 RVA=0x8F68C0");
    }

    [Token(Token = "0x600BC31")]
    [Address(RVA = "0x8F6910", Offset = "0x8F5310", VA = "0x1808F6910")]
    [OnDeserialized]
    private void OnJSONDeserialized(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC31 token=0x600BC31 RVA=0x8F6910");
    }

    [Token(Token = "0x600BC32")]
    [Address(RVA = "0x8F6AF0", Offset = "0x8F54F0", VA = "0x1808F6AF0")]
    [OnSerializing]
    private void OnJSONSerialize(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BC32 token=0x600BC32 RVA=0x8F6AF0");
    }
}

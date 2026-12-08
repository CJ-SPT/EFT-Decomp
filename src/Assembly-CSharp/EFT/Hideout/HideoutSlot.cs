// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.Serialization;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JsonType;
using Newtonsoft.Json;

namespace EFT.Hideout;

[Token(Token = "0x2002549")]
public sealed class HideoutSlot
{
    [Token(Token = "0x400D203")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("item")]
    private FlatItem[] _flatItems;

    [Token(Token = "0x400D204")]
    [FieldOffset(Offset = "0x18")]
    [JsonIgnore]
    public Item Item;

    [Token(Token = "0x600EA05")]
    [Address(RVA = "0xD1F8E0", Offset = "0xD1E2E0", VA = "0x180D1F8E0")]
    [OnDeserialized]
    private void OnJSONDeserialize(StreamingContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA05 token=0x600EA05 RVA=0xD1F8E0");
    }

    [Token(Token = "0x600EA06")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public HideoutSlot()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600EA06 token=0x600EA06 RVA=0x6C2000");
    }
}

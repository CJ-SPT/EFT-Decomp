// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x2001F8B")]
public sealed class OwnerInfo
{
    [Token(Token = "0x400B85F")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("id")]
    public readonly string Id;

    [Token(Token = "0x400B860")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("type")]
    public readonly EOwnerType Type;

    [Token(Token = "0x600CC0F")]
    [Address(RVA = "0xAC5950", Offset = "0xAC4350", VA = "0x180AC5950")]
    public OwnerInfo(string id, EOwnerType type)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC0F token=0x600CC0F RVA=0xAC5950");
    }
}

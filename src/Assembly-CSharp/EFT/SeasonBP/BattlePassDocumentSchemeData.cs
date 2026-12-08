// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonBP;

[Token(Token = "0x2002422")]
public sealed class BattlePassDocumentSchemeData
{
    [Token(Token = "0x400CCF6")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("id")]
    public readonly MongoID Id;

    [Token(Token = "0x400CCF7")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("itemId")]
    public readonly MongoID TemplateId;

    [Token(Token = "0x400CCF8")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("imageUrl")]
    public readonly string ImageUrl;

    [Token(Token = "0x400CCF9")]
    [FieldOffset(Offset = "0x48")]
    [JsonProperty("unavailableImageUrl")]
    public readonly string InactiveImageUrl;

    [Token(Token = "0x600E438")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BattlePassDocumentSchemeData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E438 token=0x600E438 RVA=0x6C2000");
    }
}

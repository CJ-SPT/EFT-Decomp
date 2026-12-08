// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x20017DB")]
public sealed class BattlePassUniversalDocumentData
{
    [Token(Token = "0x4008EF8")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("Id")]
    public readonly MongoID Id;

    [Token(Token = "0x4008EF9")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("Image")]
    public readonly string ImageUrl;

    [Token(Token = "0x4008EFA")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("UnavailableImage")]
    public readonly string InactiveImageUrl;

    [Token(Token = "0x600995C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BattlePassUniversalDocumentData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600995C token=0x600995C RVA=0x6C2000");
    }
}

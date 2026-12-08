// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.AnimationSequencePlayer;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.InventoryLogic;

[Serializable]
[Token(Token = "0x2002F63")]
public sealed class SubtitleDTO
{
    [Token(Token = "0x400F984")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("id")]
    public string SubtitleId;

    [Token(Token = "0x400F985")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("subtitles")]
    public SubtitleParams[] Subtitles;

    [Token(Token = "0x60121E2")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SubtitleDTO()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060121E2 token=0x60121E2 RVA=0x6C2000");
    }
}

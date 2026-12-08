// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x2001F3F")]
public sealed class Consequence
{
    [Token(Token = "0x400B6E4")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("index")]
    public int Index;

    [Token(Token = "0x400B6E5")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("viewId")]
    public string ViewId;

    [Token(Token = "0x400B6E6")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("localizationKeyCaptionPVP")]
    public string LocalizationKeyCaptionPVP;

    [Token(Token = "0x400B6E7")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("localizationKeyCaptionPVE")]
    public string LocalizationKeyCaptionPVE;

    [Token(Token = "0x600CA5A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public Consequence()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA5A token=0x600CA5A RVA=0x6C2000");
    }
}

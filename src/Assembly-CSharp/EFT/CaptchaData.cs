// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x2002021")]
public sealed class CaptchaData
{
    [Token(Token = "0x400BAB5")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("code")]
    public string Code;

    [Token(Token = "0x400BAB6")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("items")]
    public string[] Items;

    [Token(Token = "0x400BAB7")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("title")]
    public string Title;

    [Token(Token = "0x400BAB8")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("description")]
    public string Description;

    [Token(Token = "0x400BAB9")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("type")]
    public string Type;

    [Token(Token = "0x600CF9C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CaptchaData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CF9C token=0x600CF9C RVA=0x6C2000");
    }
}

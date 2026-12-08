// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.AnimationSequencePlayer;

[Token(Token = "0x20042DE")]
public sealed class MediaData
{
    [Token(Token = "0x4015923")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("image")]
    public string imagePath;

    [Token(Token = "0x4015924")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("sound")]
    public string soundPath;

    [Token(Token = "0x4015925")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("music")]
    public string musicPath;

    [Token(Token = "0x601959D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public MediaData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601959D token=0x601959D RVA=0x6C2000");
    }
}

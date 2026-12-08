// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001F0F")]
public readonly struct CCLine
{
    [Token(Token = "0x400B606")]
    [FieldOffset(Offset = "0x0")]
    [JsonProperty("t")]
    public readonly string Text;

    [Token(Token = "0x400B607")]
    [FieldOffset(Offset = "0x8")]
    [JsonProperty("s")]
    public readonly double StartTime;

    [Token(Token = "0x400B608")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("e")]
    public readonly double EndTime;

    [Token(Token = "0x600C85F")]
    [Address(RVA = "0xA855E0", Offset = "0xA83FE0", VA = "0x180A855E0")]
    public CCLine(string text, double startTime, double endTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C85F token=0x600C85F RVA=0xA855E0");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001F1F")]
public sealed class CheckVersionData
{
    [Token(Token = "0x400B651")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("isvalid")]
    public bool IsValid;

    [Token(Token = "0x400B652")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("latestVersion")]
    public string ActualVersion;

    [Token(Token = "0x600C89E")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CheckVersionData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C89E token=0x600C89E RVA=0x6C2000");
    }
}

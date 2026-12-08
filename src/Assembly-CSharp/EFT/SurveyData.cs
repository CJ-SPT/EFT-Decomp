// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x20021ED")]
public sealed class SurveyData
{
    [Token(Token = "0x400C357")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("locale")]
    public Dictionary<string, Dictionary<string, string>> localization;

    [Token(Token = "0x400C358")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("survey")]
    public SurveyTemplate template;

    [Token(Token = "0x600DAD8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SurveyData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAD8 token=0x600DAD8 RVA=0x6C2000");
    }
}

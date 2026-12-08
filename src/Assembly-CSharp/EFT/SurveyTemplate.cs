// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x20021EE")]
public sealed class SurveyTemplate
{
    [Token(Token = "0x400C359")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("id")]
    public int id;

    [Token(Token = "0x400C35A")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("isNew")]
    public bool isNew;

    [Token(Token = "0x400C35B")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("welcomePageData")]
    public WelcomePageData welcomePageData;

    [Token(Token = "0x400C35C")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("farewellPageData")]
    public FarewellPageData farewellPageData;

    [Token(Token = "0x400C35D")]
    [FieldOffset(Offset = "0x38")]
    [JsonProperty("pages")]
    public List<int[]> pageQuestionsPresenceData;

    [Token(Token = "0x400C35E")]
    [FieldOffset(Offset = "0x40")]
    [JsonProperty("questions")]
    public QuestionTemplate[] questions;

    [Token(Token = "0x600DAD9")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SurveyTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAD9 token=0x600DAD9 RVA=0x6C2000");
    }
}

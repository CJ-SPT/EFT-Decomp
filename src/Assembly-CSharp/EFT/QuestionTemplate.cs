// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x20021F2")]
public sealed class QuestionTemplate
{
    [Token(Token = "0x20021F3")]
    public enum EAnswerType
    {
        [Token(Token = "0x400C36E")]
        SingleOption,

        [Token(Token = "0x400C36F")]
        MultiOption,

        [Token(Token = "0x400C370")]
        Text,
    }

    [Token(Token = "0x400C366")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("id")]
    public int id;

    [Token(Token = "0x400C367")]
    [FieldOffset(Offset = "0x14")]
    [JsonProperty("sort")]
    public int sortIndex;

    [Token(Token = "0x400C368")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("titleLocaleKey")]
    public string titleLocaleKey;

    [Token(Token = "0x400C369")]
    [FieldOffset(Offset = "0x20")]
    [JsonProperty("hintLocaleKey")]
    public string hintLocaleKey;

    [Token(Token = "0x400C36A")]
    [FieldOffset(Offset = "0x28")]
    [JsonProperty("answerLimit")]
    public int answersLimit;

    [Token(Token = "0x400C36B")]
    [FieldOffset(Offset = "0x2C")]
    [JsonProperty("answerType")]
    public EAnswerType answerType;

    [Token(Token = "0x400C36C")]
    [FieldOffset(Offset = "0x30")]
    [JsonProperty("answers")]
    public AnswerTemplate[] answers;

    [Token(Token = "0x600DADB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public QuestionTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DADB token=0x600DADB RVA=0x6C2000");
    }
}

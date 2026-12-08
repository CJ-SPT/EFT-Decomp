// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x20021F6")]
public struct QuestionAnswer
{
    [Token(Token = "0x400C377")]
    [FieldOffset(Offset = "0x0")]
    [JsonProperty("questionId")]
    private int _questionId;

    [Token(Token = "0x400C378")]
    [FieldOffset(Offset = "0x4")]
    [JsonProperty("answerType")]
    private QuestionTemplate.EAnswerType _answerType;

    [Token(Token = "0x400C379")]
    [FieldOffset(Offset = "0x8")]
    [JsonProperty("answers")]
    private ISurveyAnswer _answer;

    [Token(Token = "0x600DADE")]
    [Address(RVA = "0xBD8C40", Offset = "0xBD7640", VA = "0x180BD8C40")]
    public QuestionAnswer(int questionId, QuestionTemplate.EAnswerType answerType, ISurveyAnswer answer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DADE token=0x600DADE RVA=0xBD8C40");
    }
}

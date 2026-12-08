// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x20021F5")]
public struct SurveyAnswersData
{
    [Token(Token = "0x400C375")]
    [FieldOffset(Offset = "0x0")]
    [JsonProperty("surveyId")]
    private int _surveyId;

    [Token(Token = "0x400C376")]
    [FieldOffset(Offset = "0x8")]
    [JsonProperty("answers")]
    private List<QuestionAnswer> _answers;

    [Token(Token = "0x600DADD")]
    [Address(RVA = "0xBD8BE0", Offset = "0xBD75E0", VA = "0x180BD8BE0")]
    public SurveyAnswersData(int surveyId, List<QuestionAnswer> answers)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DADD token=0x600DADD RVA=0xBD8BE0");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20021FB")]
public abstract class BaseSurveyQuestion
{
    [Token(Token = "0x400C37D")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action m_answerChanged;

    [Token(Token = "0x400C37E")]
    [FieldOffset(Offset = "0x18")]
    public readonly QuestionTemplate template;

    [Token(Token = "0x17001F30")]
    public abstract ISurveyAnswer SurveyAnswer
    {
        [Token(Token = "0x600DAE8")]
        get;
    }

    [Token(Token = "0x14000283")]
    public event Action answerChanged
    {
        [Token(Token = "0x600DAE6")]
        [Address(RVA = "0xBD8EA0", Offset = "0xBD78A0", VA = "0x180BD8EA0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAE6 token=0x600DAE6 RVA=0xBD8EA0"); }
        [Token(Token = "0x600DAE7")]
        [Address(RVA = "0xBD8F90", Offset = "0xBD7990", VA = "0x180BD8F90")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAE7 token=0x600DAE7 RVA=0xBD8F90"); }
    }

    [Token(Token = "0x600DAE9")]
    [Address(RVA = "0x759C30", Offset = "0x758630", VA = "0x180759C30")]
    protected BaseSurveyQuestion(QuestionTemplate questionTemplate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAE9 token=0x600DAE9 RVA=0x759C30");
    }

    [Token(Token = "0x600DAEA")]
    [Address(RVA = "0xBD9080", Offset = "0xBD7A80", VA = "0x180BD9080")]
    public bool HasAnswer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAEA token=0x600DAEA RVA=0xBD9080");
    }

    [Token(Token = "0x600DAEB")]
    [Address(RVA = "0x8F63A0", Offset = "0x8F4DA0", VA = "0x1808F63A0")]
    protected void CallAnswerChangedEvent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DAEB token=0x600DAEB RVA=0x8F63A0");
    }
}

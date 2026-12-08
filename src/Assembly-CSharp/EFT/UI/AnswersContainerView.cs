// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI;

[Token(Token = "0x20036C2")]
public abstract class AnswersContainerView<TBaseSurveyQuestion> : UIElement
    where TBaseSurveyQuestion : BaseSurveyQuestion
{
    [Token(Token = "0x20036C3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass3_0
    {
        [Token(Token = "0x4011861")]
        [FieldOffset(Offset = "0x0")]
        public AnswerRawView answerView;

        [Token(Token = "0x4011862")]
        [FieldOffset(Offset = "0x0")]
        public AnswersContainerView<TBaseSurveyQuestion> _003C_003E4__this;

        [Token(Token = "0x4011863")]
        [FieldOffset(Offset = "0x0")]
        public UnityAction<bool> _003C_003E9__2;

        [Token(Token = "0x6014F69")]
        public _003C_003Ec__DisplayClass3_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F69 token=0x6014F69 RVA=unavailable");
        }

        [Token(Token = "0x6014F6A")]
        internal void _003CShow_003Eb__0(bool isOn)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F6A token=0x6014F6A RVA=unavailable");
        }

        [Token(Token = "0x6014F6B")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F6B token=0x6014F6B RVA=unavailable");
        }

        [Token(Token = "0x6014F6C")]
        internal void _003CShow_003Eb__2(bool isOn)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F6C token=0x6014F6C RVA=unavailable");
        }
    }

    [Token(Token = "0x401185E")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected AnswerRawView _answerRawTemplate;

    [Token(Token = "0x401185F")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    protected List<AnswerRawView> _answerViews;

    [Token(Token = "0x4011860")]
    [FieldOffset(Offset = "0x0")]
    protected TBaseSurveyQuestion _question;

    [Token(Token = "0x6014F63")]
    public virtual void Show(TBaseSurveyQuestion question)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F63 token=0x6014F63 RVA=unavailable");
    }

    [Token(Token = "0x6014F64")]
    protected virtual void OnAnswerToggleValueChanged(AnswerRawView answerView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F64 token=0x6014F64 RVA=unavailable");
    }

    [Token(Token = "0x6014F65")]
    private void DisableAnswerRaws()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F65 token=0x6014F65 RVA=unavailable");
    }

    [Token(Token = "0x6014F66")]
    protected abstract void CollectAnswer();

    [Token(Token = "0x6014F67")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F67 token=0x6014F67 RVA=unavailable");
    }

    [Token(Token = "0x6014F68")]
    protected AnswersContainerView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014F68 token=0x6014F68 RVA=unavailable");
    }
}

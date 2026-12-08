// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003ABB")]
public sealed class SurveyQuestionsPage : SurveyPage<QuestionsPageData>
{
    [Serializable]
    [Token(Token = "0x2003ABC")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4012F43")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4012F44")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BaseSurveyQuestion, bool> _003C_003E9__9_0;

        [Token(Token = "0x601669C")]
        [Address(RVA = "0x1651D20", Offset = "0x1650720", VA = "0x181651D20")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601669C token=0x601669C RVA=0x1651D20");
        }

        [Token(Token = "0x601669D")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601669D token=0x601669D RVA=0x6C2000");
        }

        [Token(Token = "0x601669E")]
        [Address(RVA = "0x1651DC0", Offset = "0x16507C0", VA = "0x181651DC0")]
        internal bool _003CSetSendButtonBlocker_003Eb__9_0(BaseSurveyQuestion q)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601669E token=0x601669E RVA=0x1651DC0");
        }
    }

    [Token(Token = "0x2003ABD")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass8_0
    {
        [Token(Token = "0x4012F45")]
        [FieldOffset(Offset = "0x10")]
        public BaseSurveyQuestion question;

        [Token(Token = "0x4012F46")]
        [FieldOffset(Offset = "0x18")]
        public SurveyQuestionsPage _003C_003E4__this;

        [Token(Token = "0x601669F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass8_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601669F token=0x601669F RVA=0x6C2000");
        }

        [Token(Token = "0x60166A0")]
        [Address(RVA = "0x1651DF0", Offset = "0x16507F0", VA = "0x181651DF0")]
        internal void _003CShow_003Eb__1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166A0 token=0x60166A0 RVA=0x1651DF0");
        }
    }

    [Token(Token = "0x4012F3B")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private QuestionView _questionViewTemplate;

    [Token(Token = "0x4012F3C")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private Transform _questionsRoot;

    [Token(Token = "0x4012F3D")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private RectTransform _questionsViewport;

    [Token(Token = "0x4012F3E")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private LayoutElement _questionsContent;

    [Token(Token = "0x4012F3F")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private Scrollbar _scrollbar;

    [Token(Token = "0x4012F40")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private UiElementBlocker _sendButtonBlocker;

    [Token(Token = "0x4012F41")]
    [FieldOffset(Offset = "0xC0")]
    private readonly List<QuestionView> _questionViews;

    [Token(Token = "0x4012F42")]
    [FieldOffset(Offset = "0xC8")]
    private List<BaseSurveyQuestion> _questions;

    [Token(Token = "0x6016696")]
    [Address(RVA = "0x1650E90", Offset = "0x164F890", VA = "0x181650E90", Slot = "24")]
    public override void Show(QuestionsPageData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016696 token=0x6016696 RVA=0x1650E90");
    }

    [Token(Token = "0x6016697")]
    [Address(RVA = "0x1651580", Offset = "0x164FF80", VA = "0x181651580")]
    private void SetSendButtonBlocker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016697 token=0x6016697 RVA=0x1651580");
    }

    [Token(Token = "0x6016698")]
    [Address(RVA = "0x1651790", Offset = "0x1650190", VA = "0x181651790")]
    private void ScreenSizeUpdateHandler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016698 token=0x6016698 RVA=0x1651790");
    }

    [Token(Token = "0x6016699")]
    [Address(RVA = "0x1651A00", Offset = "0x1650400", VA = "0x181651A00", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016699 token=0x6016699 RVA=0x1651A00");
    }

    [Token(Token = "0x601669A")]
    [Address(RVA = "0x1651BA0", Offset = "0x16505A0", VA = "0x181651BA0")]
    public SurveyQuestionsPage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601669A token=0x601669A RVA=0x1651BA0");
    }

    [Token(Token = "0x601669B")]
    [Address(RVA = "0x1651C80", Offset = "0x1650680", VA = "0x181651C80")]
    [CompilerGenerated]
    private void _003CShow_003Eb__8_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601669B token=0x601669B RVA=0x1651C80");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003ABE")]
public sealed class SurveyScreen : UIElement
{
    [Token(Token = "0x2003ABF")]
    public sealed class SurveyTabController : UIElementTabController<SurveyScreen>
    {
        [Token(Token = "0x4012F52")]
        [FieldOffset(Offset = "0x18")]
        private readonly IEftSession _session;

        [Token(Token = "0x4012F53")]
        [FieldOffset(Offset = "0x20")]
        private readonly SurveyTemplate _survey;

        [Token(Token = "0x4012F54")]
        [FieldOffset(Offset = "0x28")]
        private Action _completeAction;

        [Token(Token = "0x4012F55")]
        [FieldOffset(Offset = "0x30")]
        private Action _showAction;

        [Token(Token = "0x60166B2")]
        [Address(RVA = "0x1653B00", Offset = "0x1652500", VA = "0x181653B00")]
        public SurveyTabController(
            SurveyScreen surveyScreen,
            SurveyTemplate survey,
            IEftSession session,
            Action showAction,
            Action completeAction
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166B2 token=0x60166B2 RVA=0x1653B00");
        }

        [Token(Token = "0x60166B3")]
        [Address(RVA = "0x1653CF0", Offset = "0x16526F0", VA = "0x181653CF0", Slot = "6")]
        public override void Show()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166B3 token=0x60166B3 RVA=0x1653CF0");
        }
    }

    [Serializable]
    [Token(Token = "0x2003AC0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4012F56")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4012F57")]
        [FieldOffset(Offset = "0x8")]
        public static Func<BaseSurveyQuestion, int> _003C_003E9__17_1;

        [Token(Token = "0x60166B4")]
        [Address(RVA = "0x1653D30", Offset = "0x1652730", VA = "0x181653D30")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166B4 token=0x60166B4 RVA=0x1653D30");
        }

        [Token(Token = "0x60166B5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166B5 token=0x60166B5 RVA=0x6C2000");
        }

        [Token(Token = "0x60166B6")]
        [Address(RVA = "0x1653DD0", Offset = "0x16527D0", VA = "0x181653DD0")]
        internal int _003CShowQuestionsPage_003Eb__17_1(BaseSurveyQuestion question)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166B6 token=0x60166B6 RVA=0x1653DD0");
        }
    }

    [Token(Token = "0x4012F47")]
    [FieldOffset(Offset = "0x70")]
    private IEftSession _session;

    [Token(Token = "0x4012F48")]
    [FieldOffset(Offset = "0x78")]
    private SurveyTemplate _survey;

    [Token(Token = "0x4012F49")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private UIElement _noAvailableSurveyPage;

    [Token(Token = "0x4012F4A")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private SurveyWelcomePage _welcomePage;

    [Token(Token = "0x4012F4B")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private SurveyQuestionsPage _questionsPage;

    [Token(Token = "0x4012F4C")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private SurveyFarewellPage _farewellPage;

    [Token(Token = "0x4012F4D")]
    [FieldOffset(Offset = "0xA0")]
    private int _currentPageIndex;

    [Token(Token = "0x4012F4E")]
    [FieldOffset(Offset = "0xA4")]
    private int _pagesCount;

    [Token(Token = "0x4012F4F")]
    [FieldOffset(Offset = "0xA8")]
    private IPage _currentPage;

    [Token(Token = "0x4012F50")]
    [FieldOffset(Offset = "0xB0")]
    private Action _completeAction;

    [Token(Token = "0x4012F51")]
    [FieldOffset(Offset = "0xB8")]
    private readonly Dictionary<int, BaseSurveyQuestion> _surveyQuestions;

    [Token(Token = "0x60166A1")]
    [Address(RVA = "0x1651F50", Offset = "0x1650950", VA = "0x181651F50")]
    private void Show(SurveyTemplate surveyTemplate, IEftSession session, Action completeAction, Action showAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166A1 token=0x60166A1 RVA=0x1651F50");
    }

    [Token(Token = "0x60166A2")]
    [Address(RVA = "0x1652160", Offset = "0x1650B60", VA = "0x181652160")]
    private void CreateQuestions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166A2 token=0x60166A2 RVA=0x1652160");
    }

    [Token(Token = "0x60166A3")]
    [Address(RVA = "0x16523A0", Offset = "0x1650DA0", VA = "0x1816523A0")]
    private void ShowPage(int pageIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166A3 token=0x60166A3 RVA=0x16523A0");
    }

    [Token(Token = "0x60166A4")]
    [Address(RVA = "0x16525E0", Offset = "0x1650FE0", VA = "0x1816525E0")]
    private void SubscribeCurrentPage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166A4 token=0x60166A4 RVA=0x16525E0");
    }

    [Token(Token = "0x60166A5")]
    [Address(RVA = "0x1652740", Offset = "0x1651140", VA = "0x181652740")]
    private void ShowFarewellPage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166A5 token=0x60166A5 RVA=0x1652740");
    }

    [Token(Token = "0x60166A6")]
    [Address(RVA = "0x1652990", Offset = "0x1651390", VA = "0x181652990")]
    private void ShowQuestionsPage(int pageIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166A6 token=0x60166A6 RVA=0x1652990");
    }

    [Token(Token = "0x60166A7")]
    [Address(RVA = "0x1652DE0", Offset = "0x16517E0", VA = "0x181652DE0")]
    private void ShowWelcomePage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166A7 token=0x60166A7 RVA=0x1652DE0");
    }

    [Token(Token = "0x60166A8")]
    [Address(RVA = "0x1652EA0", Offset = "0x16518A0", VA = "0x181652EA0")]
    private void OnBackwardPageButtonPressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166A8 token=0x60166A8 RVA=0x1652EA0");
    }

    [Token(Token = "0x60166A9")]
    [Address(RVA = "0x1652EB0", Offset = "0x16518B0", VA = "0x181652EB0")]
    private void OnForwardPageButtonPressed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166A9 token=0x60166A9 RVA=0x1652EB0");
    }

    [Token(Token = "0x60166AA")]
    [Address(RVA = "0x1652EC0", Offset = "0x16518C0", VA = "0x181652EC0")]
    private void SendAnswersToBackend()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166AA token=0x60166AA RVA=0x1652EC0");
    }

    [Token(Token = "0x60166AB")]
    [Address(RVA = "0x16534A0", Offset = "0x1651EA0", VA = "0x1816534A0")]
    private void ClearCurrentPage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166AB token=0x60166AB RVA=0x16534A0");
    }

    [Token(Token = "0x60166AC")]
    [Address(RVA = "0x1653630", Offset = "0x1652030", VA = "0x181653630")]
    private void HideAllPages()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166AC token=0x60166AC RVA=0x1653630");
    }

    [Token(Token = "0x60166AD")]
    [Address(RVA = "0x16536D0", Offset = "0x16520D0", VA = "0x1816536D0", Slot = "18")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166AD token=0x60166AD RVA=0x16536D0");
    }

    [Token(Token = "0x60166AE")]
    [Address(RVA = "0x1653780", Offset = "0x1652180", VA = "0x181653780")]
    public SurveyScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166AE token=0x60166AE RVA=0x1653780");
    }

    [Token(Token = "0x60166AF")]
    [Address(RVA = "0x1653850", Offset = "0x1652250", VA = "0x181653850")]
    [CompilerGenerated]
    private void _003CSubscribeCurrentPage_003Eb__15_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166AF token=0x60166AF RVA=0x1653850");
    }

    [Token(Token = "0x60166B0")]
    [Address(RVA = "0x1653970", Offset = "0x1652370", VA = "0x181653970")]
    [CompilerGenerated]
    private void _003CShowFarewellPage_003Eb__16_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166B0 token=0x60166B0 RVA=0x1653970");
    }

    [Token(Token = "0x60166B1")]
    [Address(RVA = "0x1653AA0", Offset = "0x16524A0", VA = "0x181653AA0")]
    [CompilerGenerated]
    private BaseSurveyQuestion _003CShowQuestionsPage_003Eb__17_0(int questionId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060166B1 token=0x60166B1 RVA=0x1653AA0");
    }
}

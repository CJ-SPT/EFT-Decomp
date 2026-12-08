// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x20039BF")]
[UsedImplicitly]
public sealed class NewsHubScreen : EftScreen<NewsHubScreen.NewsHubScreenController, NewsHubScreen>
{
    [Token(Token = "0x20039C0")]
    private enum ENewsHubTab
    {
        [Token(Token = "0x4012A0D")]
        Questionnaire,

        [Token(Token = "0x4012A0E")]
        News,

        [Token(Token = "0x4012A0F")]
        Events,
    }

    [Token(Token = "0x20039C1")]
    public sealed class NewsHubScreenController : EftScreenManager.EftScreenController<NewsHubScreenController, NewsHubScreen>
    {
        [Token(Token = "0x4012A10")]
        [FieldOffset(Offset = "0x58")]
        public readonly IEftSession session;

        [Token(Token = "0x4012A11")]
        [FieldOffset(Offset = "0x60")]
        public NewsHub newsHub;

        [Token(Token = "0x17003925")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6016189")]
            [Address(RVA = "0xF18F80", Offset = "0xF17980", VA = "0x180F18F80", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016189 token=0x6016189 RVA=0xF18F80"); }
        }

        [Token(Token = "0x17003926")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x601618A")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601618A token=0x601618A RVA=0xB5B000"); }
        }

        [Token(Token = "0x17003927")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x601618B")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601618B token=0x601618B RVA=0xB5B000"); }
        }

        [Token(Token = "0x601618C")]
        [Address(RVA = "0x15E1010", Offset = "0x15DFA10", VA = "0x1815E1010")]
        public NewsHubScreenController(NewsHub newsHub, IEftSession session)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601618C token=0x601618C RVA=0x15E1010");
        }
    }

    [Token(Token = "0x4012A04")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private Tab _surveyTab;

    [Token(Token = "0x4012A05")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Tab _newsTab;

    [Token(Token = "0x4012A06")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private SurveyScreen SurveyScreen;

    [Token(Token = "0x4012A07")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x4012A08")]
    [FieldOffset(Offset = "0xC0")]
    private TabGroup _tabs;

    [Token(Token = "0x4012A09")]
    [FieldOffset(Offset = "0xC8")]
    private Dictionary<ENewsHubTab, Tab> _tabDictionary;

    [Token(Token = "0x4012A0A")]
    [FieldOffset(Offset = "0xD0")]
    private NewsHub _newsHub;

    [Token(Token = "0x4012A0B")]
    [FieldOffset(Offset = "0xD8")]
    private IEftSession _session;

    [Token(Token = "0x6016180")]
    [Address(RVA = "0x15E05E0", Offset = "0x15DEFE0", VA = "0x1815E05E0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016180 token=0x6016180 RVA=0x15E05E0");
    }

    [Token(Token = "0x6016181")]
    [Address(RVA = "0x15E0910", Offset = "0x15DF310", VA = "0x1815E0910", Slot = "25")]
    public override void Show(NewsHubScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016181 token=0x6016181 RVA=0x15E0910");
    }

    [Token(Token = "0x6016182")]
    [Address(RVA = "0x15E0940", Offset = "0x15DF340", VA = "0x1815E0940")]
    private void Show(NewsHub newsHub, IEftSession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016182 token=0x6016182 RVA=0x15E0940");
    }

    [Token(Token = "0x6016183")]
    [Address(RVA = "0x15E0BE0", Offset = "0x15DF5E0", VA = "0x1815E0BE0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016183 token=0x6016183 RVA=0x15E0BE0");
    }

    [Token(Token = "0x6016184")]
    [Address(RVA = "0x15E0CC0", Offset = "0x15DF6C0", VA = "0x1815E0CC0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016184 token=0x6016184 RVA=0x15E0CC0");
    }

    [Token(Token = "0x6016185")]
    [Address(RVA = "0x15E0E20", Offset = "0x15DF820", VA = "0x1815E0E20")]
    public NewsHubScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016185 token=0x6016185 RVA=0x15E0E20");
    }

    [Token(Token = "0x6016186")]
    [Address(RVA = "0x15E0E60", Offset = "0x15DF860", VA = "0x1815E0E60")]
    [CompilerGenerated]
    private void _003CAwake_003Eg__CloseScreen_007C10_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016186 token=0x6016186 RVA=0x15E0E60");
    }

    [Token(Token = "0x6016187")]
    [Address(RVA = "0x15E0EB0", Offset = "0x15DF8B0", VA = "0x1815E0EB0")]
    [CompilerGenerated]
    private void _003CShow_003Eb__12_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016187 token=0x6016187 RVA=0x15E0EB0");
    }

    [Token(Token = "0x6016188")]
    [Address(RVA = "0x15E0F60", Offset = "0x15DF960", VA = "0x1815E0F60")]
    [CompilerGenerated]
    private void _003CShow_003Eb__12_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016188 token=0x6016188 RVA=0x15E0F60");
    }
}

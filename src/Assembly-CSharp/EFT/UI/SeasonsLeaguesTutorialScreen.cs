// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x2003A3B")]
public class SeasonsLeaguesTutorialScreen
    : EftScreen<SeasonsLeaguesTutorialScreen.SeasonsLeaguesTutorialScreenController, SeasonsLeaguesTutorialScreen>
{
    [Token(Token = "0x2003A3C")]
    public sealed class SeasonsLeaguesTutorialScreenController
        : EftScreenManager.EftScreenController<SeasonsLeaguesTutorialScreenController, SeasonsLeaguesTutorialScreen>
    {
        [Token(Token = "0x17003970")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6016452")]
            [Address(RVA = "0xF0A8D0", Offset = "0xF092D0", VA = "0x180F0A8D0", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016452 token=0x6016452 RVA=0xF0A8D0"); }
        }

        [Token(Token = "0x17003971")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x6016453")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016453 token=0x6016453 RVA=0x90B070"); }
        }

        [Token(Token = "0x17003972")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6016454")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016454 token=0x6016454 RVA=0x90B070"); }
        }

        [Token(Token = "0x6016455")]
        [Address(RVA = "0x161A2B0", Offset = "0x1618CB0", VA = "0x18161A2B0")]
        public SeasonsLeaguesTutorialScreenController()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016455 token=0x6016455 RVA=0x161A2B0");
        }
    }

    [Token(Token = "0x4012CDC")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private DefaultUIButton _backButton;

    [Token(Token = "0x4012CDD")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private TMP_Text _title;

    [Token(Token = "0x4012CDE")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private TMP_Text _description;

    [Token(Token = "0x4012CDF")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private TMP_Text _counter;

    [Token(Token = "0x4012CE0")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private Button _prevButton;

    [Token(Token = "0x4012CE1")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private Button _nextButton;

    [Token(Token = "0x4012CE2")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private ButtonShortcutInputNode _prevShortcut;

    [Token(Token = "0x4012CE3")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private ButtonShortcutInputNode _nextShortcut;

    [Token(Token = "0x4012CE4")]
    [FieldOffset(Offset = "0xE0")]
    private int _currentStep;

    [Token(Token = "0x4012CE5")]
    private const string TITLE_FORMAT = "Seasons/Leagues/Tutorial/Title{0}";

    [Token(Token = "0x4012CE6")]
    private const string DESCRIPTION_FORMAT = "Seasons/Leagues/Tutorial/Description{0}";

    [Token(Token = "0x4012CE7")]
    private const int STEPS_COUNT = 6;

    [Token(Token = "0x601644A")]
    [Address(RVA = "0x16198E0", Offset = "0x16182E0", VA = "0x1816198E0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601644A token=0x601644A RVA=0x16198E0");
    }

    [Token(Token = "0x601644B")]
    [Address(RVA = "0x1619990", Offset = "0x1618390", VA = "0x181619990", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601644B token=0x601644B RVA=0x1619990");
    }

    [Token(Token = "0x601644C")]
    [Address(RVA = "0x1619A20", Offset = "0x1618420", VA = "0x181619A20", Slot = "25")]
    public override void Show(SeasonsLeaguesTutorialScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601644C token=0x601644C RVA=0x1619A20");
    }

    [Token(Token = "0x601644D")]
    [Address(RVA = "0x1619F20", Offset = "0x1618920", VA = "0x181619F20")]
    private void NextStep()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601644D token=0x601644D RVA=0x1619F20");
    }

    [Token(Token = "0x601644E")]
    [Address(RVA = "0x1619F30", Offset = "0x1618930", VA = "0x181619F30")]
    private void PrevStep()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601644E token=0x601644E RVA=0x1619F30");
    }

    [Token(Token = "0x601644F")]
    [Address(RVA = "0x1619F40", Offset = "0x1618940", VA = "0x181619F40")]
    private void SetStep(int step)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601644F token=0x601644F RVA=0x1619F40");
    }

    [Token(Token = "0x6016450")]
    [Address(RVA = "0x161A220", Offset = "0x1618C20", VA = "0x18161A220")]
    public SeasonsLeaguesTutorialScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016450 token=0x6016450 RVA=0x161A220");
    }

    [Token(Token = "0x6016451")]
    [Address(RVA = "0x161A260", Offset = "0x1618C60", VA = "0x18161A260")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__13_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016451 token=0x6016451 RVA=0x161A260");
    }
}

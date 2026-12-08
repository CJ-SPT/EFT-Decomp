// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using EFT.AnimationSequencePlayer;
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x20037E7")]
public sealed class CutsceneScreen : EftScreen<CutsceneScreen.CutsceneScreenController, CutsceneScreen>
{
    [Token(Token = "0x20037E8")]
    public sealed class CutsceneScreenController : EftScreenManager.EftScreenController<CutsceneScreenController, CutsceneScreen>
    {
        [Token(Token = "0x170037D3")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x60156C2")]
            [Address(RVA = "0xF193D0", Offset = "0xF17DD0", VA = "0x180F193D0", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156C2 token=0x60156C2 RVA=0xF193D0"); }
        }

        [Token(Token = "0x170037D4")]
        protected override EStateSwitcher UnrestrictedFrameRate
        {
            [Token(Token = "0x60156C3")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "50")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156C3 token=0x60156C3 RVA=0xB5B000"); }
        }

        [Token(Token = "0x170037D5")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x60156C4")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156C4 token=0x60156C4 RVA=0x90B070"); }
        }

        [Token(Token = "0x170037D6")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x60156C5")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156C5 token=0x60156C5 RVA=0x90B070"); }
        }

        [Token(Token = "0x170037D7")]
        protected override EStateSwitcher IgnorePlayerInput
        {
            [Token(Token = "0x60156C6")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "45")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156C6 token=0x60156C6 RVA=0x90B070"); }
        }

        [Token(Token = "0x170037D8")]
        protected override EStateSwitcher ShowEnvironment
        {
            [Token(Token = "0x60156C7")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "47")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156C7 token=0x60156C7 RVA=0x90B070"); }
        }

        [Token(Token = "0x170037D9")]
        protected override EStateSwitcher EnvironmentOverlay
        {
            [Token(Token = "0x60156C8")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "48")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156C8 token=0x60156C8 RVA=0x90B070"); }
        }

        [Token(Token = "0x170037DA")]
        protected override EStateSwitcher ShowEnvironmentCamera
        {
            [Token(Token = "0x60156C9")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "49")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156C9 token=0x60156C9 RVA=0x90B070"); }
        }

        [Token(Token = "0x170037DB")]
        protected override EStateSwitcher CameraBlur
        {
            [Token(Token = "0x60156CA")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "46")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156CA token=0x60156CA RVA=0x90B070"); }
        }

        [Token(Token = "0x60156CB")]
        [Address(RVA = "0x14D5A30", Offset = "0x14D4430", VA = "0x1814D5A30")]
        public void StopSubtitles()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156CB token=0x60156CB RVA=0x14D5A30");
        }

        [Token(Token = "0x60156CC")]
        [Address(RVA = "0x14D5BA0", Offset = "0x14D45A0", VA = "0x1814D5BA0")]
        public void PlaySubtitles(IEnumerable<SubtitleParams> ccData, [Optional] Func<double> passedTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156CC token=0x60156CC RVA=0x14D5BA0");
        }

        [Token(Token = "0x60156CD")]
        [Address(RVA = "0x14D5D00", Offset = "0x14D4700", VA = "0x1814D5D00")]
        public CutsceneScreenController()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156CD token=0x60156CD RVA=0x14D5D00");
        }
    }

    [Token(Token = "0x60156BC")]
    [Address(RVA = "0x14D5870", Offset = "0x14D4270", VA = "0x1814D5870", Slot = "25")]
    public override void Show(CutsceneScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156BC token=0x60156BC RVA=0x14D5870");
    }

    [Token(Token = "0x60156BD")]
    [Address(RVA = "0x14D5890", Offset = "0x14D4290", VA = "0x1814D5890")]
    private void PlaySubtitles(IEnumerable<SubtitleParams> data, [Optional] Func<double> passedTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156BD token=0x60156BD RVA=0x14D5890");
    }

    [Token(Token = "0x60156BE")]
    [Address(RVA = "0x14D5920", Offset = "0x14D4320", VA = "0x1814D5920")]
    private void StopSubtitles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156BE token=0x60156BE RVA=0x14D5920");
    }

    [Token(Token = "0x60156BF")]
    [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156BF token=0x60156BF RVA=0xB5B000");
    }

    [Token(Token = "0x60156C0")]
    [Address(RVA = "0x14D59D0", Offset = "0x14D43D0", VA = "0x1814D59D0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156C0 token=0x60156C0 RVA=0x14D59D0");
    }

    [Token(Token = "0x60156C1")]
    [Address(RVA = "0x14D59F0", Offset = "0x14D43F0", VA = "0x1814D59F0")]
    public CutsceneScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060156C1 token=0x60156C1 RVA=0x14D59F0");
    }
}

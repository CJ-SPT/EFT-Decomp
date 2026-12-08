// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A67")]
public sealed class SeasonsIntroScreen : EftScreen<SeasonsIntroScreen.SeasonsIntroScreenController, SeasonsIntroScreen>
{
    [Token(Token = "0x2003A68")]
    public sealed class SeasonsIntroScreenController
        : EftScreenManager.EftScreenController<SeasonsIntroScreenController, SeasonsIntroScreen>
    {
        [Token(Token = "0x4012DE7")]
        [FieldOffset(Offset = "0x58")]
        [CompilerGenerated]
        private readonly IReadOnlyList<CarouselView.PageData> Pages__BackingField;

        [Token(Token = "0x1700398D")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6016513")]
            [Address(RVA = "0xF0C5E0", Offset = "0xF0AFE0", VA = "0x180F0C5E0", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016513 token=0x6016513 RVA=0xF0C5E0"); }
        }

        [Token(Token = "0x1700398E")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6016514")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016514 token=0x6016514 RVA=0x90B070"); }
        }

        [Token(Token = "0x1700398F")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x6016515")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016515 token=0x6016515 RVA=0x90B070"); }
        }

        [Token(Token = "0x17003990")]
        protected override bool MainEnvironment
        {
            [Token(Token = "0x6016516")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "40")]
            get
            {
                // Reimplemented token=0x06016516 nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003991")]
        public IReadOnlyList<CarouselView.PageData> Pages
        {
            [Token(Token = "0x6016517")]
            [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06016517 nativeRVA=0x722750.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Pages__BackingField;
            }
        }

        [Token(Token = "0x6016518")]
        [Address(RVA = "0x162DCA0", Offset = "0x162C6A0", VA = "0x18162DCA0")]
        public SeasonsIntroScreenController(IReadOnlyList<CarouselView.PageData> pages)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016518 token=0x6016518 RVA=0x162DCA0");
        }
    }

    [Token(Token = "0x4012DE2")]
    [FieldOffset(Offset = "0xA0")]
    private SeasonsIntroScreenController _controller;

    [Token(Token = "0x4012DE3")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private CarouselView _carousel;

    [Token(Token = "0x4012DE4")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private SeasonCarouselData _carouselData;

    [Token(Token = "0x4012DE5")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private DefaultUIButton _closeButton;

    [Token(Token = "0x4012DE6")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private EUISoundType _showSound;

    [Token(Token = "0x601650D")]
    [Address(RVA = "0x162D830", Offset = "0x162C230", VA = "0x18162D830", Slot = "25")]
    public override void Show(SeasonsIntroScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601650D token=0x601650D RVA=0x162D830");
    }

    [Token(Token = "0x601650E")]
    [Address(RVA = "0x162DA70", Offset = "0x162C470", VA = "0x18162DA70", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601650E token=0x601650E RVA=0x162DA70");
    }

    [Token(Token = "0x601650F")]
    [Address(RVA = "0x162DB40", Offset = "0x162C540", VA = "0x18162DB40")]
    private void PlayShowSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601650F token=0x601650F RVA=0x162DB40");
    }

    [Token(Token = "0x6016510")]
    [Address(RVA = "0x162DB90", Offset = "0x162C590", VA = "0x18162DB90")]
    private void CloseScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016510 token=0x6016510 RVA=0x162DB90");
    }

    [Token(Token = "0x6016511")]
    [Address(RVA = "0x162DBE0", Offset = "0x162C5E0", VA = "0x18162DBE0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016511 token=0x6016511 RVA=0x162DBE0");
    }

    [Token(Token = "0x6016512")]
    [Address(RVA = "0x162DC50", Offset = "0x162C650", VA = "0x18162DC50")]
    public SeasonsIntroScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016512 token=0x6016512 RVA=0x162DC50");
    }
}

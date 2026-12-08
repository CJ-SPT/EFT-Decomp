// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Audio.ConfiguredAudioPlayer;
using Comfort.Common;
using DialogSystem.Sound;
using EFT.Dialogs;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

[Token(Token = "0x200369D")]
public sealed class EventDialogScreen : BaseDialogScreen<EventDialogScreen.EventDialogScreenController, EventDialogScreen>
{
    [Token(Token = "0x200369E")]
    public sealed class EventDialogScreenController : EftDialogScreenController<EventDialogScreenController, EventDialogScreen>
    {
        [StructLayout(LayoutKind.Auto)]
        [Token(Token = "0x200369F")]
        [CompilerGenerated]
        private struct _003CCloseAction_003Ed__8 : IAsyncStateMachine
        {
            [Token(Token = "0x40117D3")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
            public int _003C_003E1__state;

            [Token(Token = "0x40117D4")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
            public AsyncVoidMethodBuilder _003C_003Et__builder;

            [Token(Token = "0x40117D5")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
            public EventDialogScreenController _003C_003E4__this;

            [Token(Token = "0x40117D6")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
            public bool moveForward;

            [Token(Token = "0x40117D7")]
            [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
            private TaskAwaiter<IResult> _003C_003Eu__1;

            [Token(Token = "0x6014EBC")]
            [Address(RVA = "0x143BB10", Offset = "0x143A510", VA = "0x18143BB10", Slot = "4")]
            private void MoveNext()
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EBC token=0x6014EBC RVA=0x143BB10");
            }

            [Token(Token = "0x6014EBD")]
            [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
            [DebuggerHidden]
            private void SetStateMachine(IAsyncStateMachine stateMachine)
            {
                throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EBD token=0x6014EBD RVA=0x9C8840");
            }
        }

        [Token(Token = "0x40117D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public readonly Profile Profile;

        [Token(Token = "0x40117D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public readonly MongoID DialogId;

        [Token(Token = "0x40117D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public readonly IEftSession Session;

        [Token(Token = "0x170036D8")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6014EB8")]
            [Address(RVA = "0xF39D40", Offset = "0xF38740", VA = "0x180F39D40", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EB8 token=0x6014EB8 RVA=0xF39D40"); }
        }

        [Token(Token = "0x170036D9")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6014EB9")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EB9 token=0x6014EB9 RVA=0x90B070"); }
        }

        [Token(Token = "0x6014EB7")]
        [Address(RVA = "0x143B6F0", Offset = "0x143A0F0", VA = "0x18143B6F0")]
        public EventDialogScreenController(
            Profile profile,
            IEftSession session,
            BaseTraderDialogController dialogController,
            MongoID dialogId
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EB7 token=0x6014EB7 RVA=0x143B6F0");
        }

        [Token(Token = "0x6014EBA")]
        [Address(RVA = "0x143B900", Offset = "0x143A300", VA = "0x18143B900", Slot = "32")]
        [AsyncStateMachine(typeof(_003CCloseAction_003Ed__8))]
        protected override void CloseAction(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EBA token=0x6014EBA RVA=0x143B900");
        }

        [Token(Token = "0x6014EBB")]
        [Address(RVA = "0x143BAE0", Offset = "0x143A4E0", VA = "0x18143BAE0")]
        [CompilerGenerated]
        [DebuggerHidden]
        private void _003C_003En__0(bool moveForward)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EBB token=0x6014EBB RVA=0x143BAE0");
        }
    }

    [Token(Token = "0x40117C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private EventDialogWindow _dialogWindow;

    [Token(Token = "0x40117C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private DialogImagePanel _dialogImage;

    [Token(Token = "0x40117C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private TextGameStatsPanel _statsPanel;

    [Token(Token = "0x40117C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private Button _mapButton;

    [Token(Token = "0x40117C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Button _quitButton;

    [Token(Token = "0x40117C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private TextGameMapPanel _mapPanel;

    [Token(Token = "0x40117CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private AudioClipConfigDictionary _audioClipData;

    [Token(Token = "0x40117CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private Profile _profile;

    [Token(Token = "0x40117CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private IEftSession _session;

    [Token(Token = "0x40117CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private MongoID _initialDialogId;

    [Token(Token = "0x40117CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private MediaAnimationController _animationController;

    [Token(Token = "0x40117CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private IDialogSoundscapeManager _audioController;

    [Token(Token = "0x170036D7")]
    protected override bool CanHandleInput
    {
        [Token(Token = "0x6014EA9")]
        [Address(RVA = "0x143A120", Offset = "0x1438B20", VA = "0x18143A120", Slot = "26")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EA9 token=0x6014EA9 RVA=0x143A120"); }
    }

    [Token(Token = "0x6014EAA")]
    [Address(RVA = "0x143A1A0", Offset = "0x1438BA0", VA = "0x18143A1A0", Slot = "25")]
    public override void Show(EventDialogScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EAA token=0x6014EAA RVA=0x143A1A0");
    }

    [Token(Token = "0x6014EAB")]
    [Address(RVA = "0x143A7A0", Offset = "0x14391A0", VA = "0x18143A7A0")]
    private void ToggleMap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EAB token=0x6014EAB RVA=0x143A7A0");
    }

    [Token(Token = "0x6014EAC")]
    [Address(RVA = "0x143A8B0", Offset = "0x14392B0", VA = "0x18143A8B0")]
    private void InitDialog()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EAC token=0x6014EAC RVA=0x143A8B0");
    }

    [Token(Token = "0x6014EAD")]
    [Address(RVA = "0x143ADF0", Offset = "0x14397F0", VA = "0x18143ADF0")]
    private void DialogChangedHandler(BaseTraderDialog dialog)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EAD token=0x6014EAD RVA=0x143ADF0");
    }

    [Token(Token = "0x6014EAE")]
    [Address(RVA = "0x143B0A0", Offset = "0x1439AA0", VA = "0x18143B0A0")]
    private void InitAudio()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EAE token=0x6014EAE RVA=0x143B0A0");
    }

    [Token(Token = "0x6014EAF")]
    [Address(RVA = "0x143B260", Offset = "0x1439C60", VA = "0x18143B260")]
    private void ActionFinishedHandler(DialogAction action)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EAF token=0x6014EAF RVA=0x143B260");
    }

    [Token(Token = "0x6014EB0")]
    [Address(RVA = "0x143B2E0", Offset = "0x1439CE0", VA = "0x18143B2E0")]
    private void HandleQuitAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EB0 token=0x6014EB0 RVA=0x143B2E0");
    }

    [Token(Token = "0x6014EB1")]
    [Address(RVA = "0x143B330", Offset = "0x1439D30", VA = "0x18143B330", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EB1 token=0x6014EB1 RVA=0x143B330");
    }

    [Token(Token = "0x6014EB2")]
    [Address(RVA = "0x143B430", Offset = "0x1439E30", VA = "0x18143B430")]
    public EventDialogScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EB2 token=0x6014EB2 RVA=0x143B430");
    }

    [Token(Token = "0x6014EB3")]
    [Address(RVA = "0x143B470", Offset = "0x1439E70", VA = "0x18143B470")]
    [CompilerGenerated]
    private void _003CInitDialog_003Eb__17_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EB3 token=0x6014EB3 RVA=0x143B470");
    }

    [Token(Token = "0x6014EB4")]
    [Address(RVA = "0x143B510", Offset = "0x1439F10", VA = "0x18143B510")]
    [CompilerGenerated]
    private void _003CInitDialog_003Eb__17_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EB4 token=0x6014EB4 RVA=0x143B510");
    }

    [Token(Token = "0x6014EB5")]
    [Address(RVA = "0x143B5B0", Offset = "0x1439FB0", VA = "0x18143B5B0")]
    [CompilerGenerated]
    private void _003CInitDialog_003Eb__17_2()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EB5 token=0x6014EB5 RVA=0x143B5B0");
    }

    [Token(Token = "0x6014EB6")]
    [Address(RVA = "0x143B650", Offset = "0x143A050", VA = "0x18143B650")]
    [CompilerGenerated]
    private void _003CInitDialog_003Eb__17_3()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014EB6 token=0x6014EB6 RVA=0x143B650");
    }
}

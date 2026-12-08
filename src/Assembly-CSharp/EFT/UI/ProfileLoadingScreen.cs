// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003A15")]
public sealed class ProfileLoadingScreen : EftScreen<ProfileLoadingScreen.ProfileLoadingScreenController, ProfileLoadingScreen>
{
    [Token(Token = "0x2003A16")]
    public sealed class ProfileLoadingScreenController
        : EftScreenManager.EftScreenController<ProfileLoadingScreenController, ProfileLoadingScreen>
    {
        [Token(Token = "0x17003954")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x601637A")]
            [Address(RVA = "0xC9E750", Offset = "0xC9D150", VA = "0x180C9E750", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601637A token=0x601637A RVA=0xC9E750"); }
        }

        [Token(Token = "0x17003955")]
        protected override bool MainEnvironment
        {
            [Token(Token = "0x601637B")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "40")]
            get
            {
                // Reimplemented token=0x0601637B nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003956")]
        protected override EShadingStateSwitcher ShadingType
        {
            [Token(Token = "0x601637C")]
            [Address(RVA = "0x6C36F0", Offset = "0x6C20F0", VA = "0x1806C36F0", Slot = "41")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601637C token=0x601637C RVA=0x6C36F0"); }
        }

        [Token(Token = "0x17003957")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x601637D")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601637D token=0x601637D RVA=0x90B070"); }
        }

        [Token(Token = "0x17003958")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x601637E")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601637E token=0x601637E RVA=0x90B070"); }
        }

        [Token(Token = "0x17003959")]
        protected override EStateSwitcher ShowEnvironment
        {
            [Token(Token = "0x601637F")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "47")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601637F token=0x601637F RVA=0xB5B000"); }
        }

        [Token(Token = "0x1700395A")]
        protected override EStateSwitcher EnvironmentOverlay
        {
            [Token(Token = "0x6016380")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "48")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016380 token=0x6016380 RVA=0x90B070"); }
        }

        [Token(Token = "0x1700395B")]
        protected override EStateSwitcher ShowEnvironmentCamera
        {
            [Token(Token = "0x6016381")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "49")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016381 token=0x6016381 RVA=0xB5B000"); }
        }

        [Token(Token = "0x6016382")]
        [Address(RVA = "0x1607E60", Offset = "0x1606860", VA = "0x181607E60")]
        public void SetLivingStatus(bool isLiving)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016382 token=0x6016382 RVA=0x1607E60");
        }

        [Token(Token = "0x6016383")]
        [Address(RVA = "0x1607E80", Offset = "0x1606880", VA = "0x181607E80")]
        public ProfileLoadingScreenController()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016383 token=0x6016383 RVA=0x1607E80");
        }
    }

    [Token(Token = "0x2003A17")]
    [CompilerGenerated]
    private sealed class _003CAutoHide_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4012BF8")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4012BF9")]
        [FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4012BFA")]
        [FieldOffset(Offset = "0x20")]
        public Action autoHideAction;

        [Token(Token = "0x1700395C")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6016387")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016387 token=0x6016387 RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700395D")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6016389")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016389 token=0x6016389 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6016384")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CAutoHide_003Ed__9(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016384 token=0x6016384 RVA=0x6C2010");
        }

        [Token(Token = "0x6016385")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016385 token=0x6016385 RVA=0x6C2000");
        }

        [Token(Token = "0x6016386")]
        [Address(RVA = "0x1607EC0", Offset = "0x16068C0", VA = "0x181607EC0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016386 token=0x6016386 RVA=0x1607EC0");
        }

        [Token(Token = "0x6016388")]
        [Address(RVA = "0x1607FA0", Offset = "0x16069A0", VA = "0x181607FA0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016388 token=0x6016388 RVA=0x1607FA0");
        }
    }

    [Token(Token = "0x4012BF3")]
    private const string PROFILE_LOADING_TEXT = "Profile data loading...";

    [Token(Token = "0x4012BF4")]
    private const string PROFILE_LEAVING_TEXT = "Leaving the game...";

    [Token(Token = "0x4012BF5")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private RectTransform _loadingPanel;

    [Token(Token = "0x4012BF6")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private RectTransform _errorPanel;

    [Token(Token = "0x4012BF7")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CustomTextMeshProUGUI _statusField;

    [Token(Token = "0x6016374")]
    [Address(RVA = "0x1607B10", Offset = "0x1606510", VA = "0x181607B10", Slot = "25")]
    public override void Show(ProfileLoadingScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016374 token=0x6016374 RVA=0x1607B10");
    }

    [Token(Token = "0x6016375")]
    [Address(RVA = "0x1607B90", Offset = "0x1606590", VA = "0x181607B90")]
    private void Show(bool loading)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016375 token=0x6016375 RVA=0x1607B90");
    }

    [Token(Token = "0x6016376")]
    [Address(RVA = "0x1607C30", Offset = "0x1606630", VA = "0x181607C30")]
    private void SetLivingStatus(bool isLiving)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016376 token=0x6016376 RVA=0x1607C30");
    }

    [Token(Token = "0x6016377")]
    [Address(RVA = "0x1607D30", Offset = "0x1606730", VA = "0x181607D30")]
    [IteratorStateMachine(typeof(_003CAutoHide_003Ed__9))]
    private static IEnumerator AutoHide(Action autoHideAction)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016377 token=0x6016377 RVA=0x1607D30");
    }

    [Token(Token = "0x6016378")]
    [Address(RVA = "0x1607DD0", Offset = "0x16067D0", VA = "0x181607DD0", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016378 token=0x6016378 RVA=0x1607DD0");
    }

    [Token(Token = "0x6016379")]
    [Address(RVA = "0x1607E20", Offset = "0x1606820", VA = "0x181607E20")]
    public ProfileLoadingScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016379 token=0x6016379 RVA=0x1607E20");
    }
}

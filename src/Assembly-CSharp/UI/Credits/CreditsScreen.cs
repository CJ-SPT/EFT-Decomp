// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Audio.ConfiguredAudioPlayer;
using DG.Tweening;
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Credits;

[Token(Token = "0x2000FFB")]
public sealed class CreditsScreen : EftScreen<CreditsScreen.CreditsScreenController, CreditsScreen>
{
    [Token(Token = "0x2000FFC")]
    public sealed class CreditsScreenController : EftScreenManager.EftScreenController<CreditsScreenController, CreditsScreen>
    {
        [Token(Token = "0x4006393")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public readonly Action CompleteCallback;

        [Token(Token = "0x4006394")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private bool IsCreditsCompleted__BackingField;

        [Token(Token = "0x4006395")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
        [CompilerGenerated]
        private readonly float AddDelayAfterComplete__BackingField;

        [Token(Token = "0x1700106B")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6006B65")]
            [Address(RVA = "0xF18AD0", Offset = "0xF174D0", VA = "0x180F18AD0", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B65 token=0x6006B65 RVA=0xF18AD0"); }
        }

        [Token(Token = "0x1700106C")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6006B66")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B66 token=0x6006B66 RVA=0x90B070"); }
        }

        [Token(Token = "0x1700106D")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x6006B67")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B67 token=0x6006B67 RVA=0x90B070"); }
        }

        [Token(Token = "0x1700106E")]
        protected override EStateSwitcher IgnorePlayerInput
        {
            [Token(Token = "0x6006B68")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "45")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B68 token=0x6006B68 RVA=0xB5B000"); }
        }

        [Token(Token = "0x1700106F")]
        protected override EStateSwitcher ShowEnvironment
        {
            [Token(Token = "0x6006B69")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "47")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B69 token=0x6006B69 RVA=0xB5B000"); }
        }

        [Token(Token = "0x17001070")]
        protected override EStateSwitcher EnvironmentOverlay
        {
            [Token(Token = "0x6006B6A")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "48")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B6A token=0x6006B6A RVA=0xB5B000"); }
        }

        [Token(Token = "0x17001071")]
        protected override EStateSwitcher ShowEnvironmentCamera
        {
            [Token(Token = "0x6006B6B")]
            [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "49")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B6B token=0x6006B6B RVA=0xB5B000"); }
        }

        [Token(Token = "0x17001072")]
        protected override EStateSwitcher CameraBlur
        {
            [Token(Token = "0x6006B6C")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "46")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B6C token=0x6006B6C RVA=0x90B070"); }
        }

        [Token(Token = "0x17001073")]
        public bool IsCreditsCompleted
        {
            [Token(Token = "0x6006B6D")]
            [Address(RVA = "0x8C8230", Offset = "0x8C6C30", VA = "0x1808C8230")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06006B6D nativeRVA=0x8C8230.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.IsCreditsCompleted__BackingField;
            }
            [Token(Token = "0x6006B6E")]
            [Address(RVA = "0x7A4C60", Offset = "0x7A3660", VA = "0x1807A4C60")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x06006B6E nativeRVA=0x7A4C60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.IsCreditsCompleted__BackingField = value;
            }
        }

        [Token(Token = "0x17001074")]
        public float AddDelayAfterComplete
        {
            [Token(Token = "0x6006B6F")]
            [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06006B6F nativeRVA=0x78D420.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.AddDelayAfterComplete__BackingField;
            }
        }

        [Token(Token = "0x6006B70")]
        [Address(RVA = "0x216E9C0", Offset = "0x216D3C0", VA = "0x18216E9C0")]
        public CreditsScreenController(
            [Optional] [DefaultParameterValue(0f)] float addDelayAfterComplete,
            [Optional] Action completeCallback
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B70 token=0x6006B70 RVA=0x216E9C0");
        }

        [Token(Token = "0x6006B71")]
        [Address(RVA = "0x1826B90", Offset = "0x1825590", VA = "0x181826B90")]
        [CompilerGenerated]
        private void _003C_002Ector_003Eb__24_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B71 token=0x6006B71 RVA=0x1826B90");
        }
    }

    [Token(Token = "0x2000FFD")]
    [CompilerGenerated]
    private sealed class _003CAutoScrollCoroutine_003Ed__50 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4006396")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4006397")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4006398")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CreditsScreen _003C_003E4__this;

        [Token(Token = "0x17001075")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6006B75")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B75 token=0x6006B75 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001076")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6006B77")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B77 token=0x6006B77 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6006B72")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CAutoScrollCoroutine_003Ed__50(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B72 token=0x6006B72 RVA=0x6C2010");
        }

        [Token(Token = "0x6006B73")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B73 token=0x6006B73 RVA=0x6C2000");
        }

        [Token(Token = "0x6006B74")]
        [Address(RVA = "0x216EAB0", Offset = "0x216D4B0", VA = "0x18216EAB0", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B74 token=0x6006B74 RVA=0x216EAB0");
        }

        [Token(Token = "0x6006B76")]
        [Address(RVA = "0x216EFC0", Offset = "0x216D9C0", VA = "0x18216EFC0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B76 token=0x6006B76 RVA=0x216EFC0");
        }
    }

    [Token(Token = "0x2000FFE")]
    [CompilerGenerated]
    private sealed class _003CDoFadeOutComplete_003Ed__51 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4006399")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400639A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400639B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CreditsScreen _003C_003E4__this;

        [Token(Token = "0x17001077")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6006B7B")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B7B token=0x6006B7B RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001078")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6006B7D")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B7D token=0x6006B7D RVA=0x765DD0"); }
        }

        [Token(Token = "0x6006B78")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CDoFadeOutComplete_003Ed__51(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B78 token=0x6006B78 RVA=0x6C2010");
        }

        [Token(Token = "0x6006B79")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B79 token=0x6006B79 RVA=0x6C2000");
        }

        [Token(Token = "0x6006B7A")]
        [Address(RVA = "0x216F000", Offset = "0x216DA00", VA = "0x18216F000", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B7A token=0x6006B7A RVA=0x216F000");
        }

        [Token(Token = "0x6006B7C")]
        [Address(RVA = "0x216F2E0", Offset = "0x216DCE0", VA = "0x18216F2E0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B7C token=0x6006B7C RVA=0x216F2E0");
        }
    }

    [Token(Token = "0x4006368")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private ScrollRect _scrollRect;

    [Token(Token = "0x4006369")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Image _skipProgressFill;

    [Token(Token = "0x400636A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CanvasGroup _skipCanvas;

    [Token(Token = "0x400636B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private CanvasGroup _skipButtonCanvas;

    [Token(Token = "0x400636C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private CanvasGroup _fadeCanvas;

    [Token(Token = "0x400636D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private RectTransform _contentContainer;

    [Token(Token = "0x400636E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private GameObject _creditsSectionHolder;

    [Token(Token = "0x400636F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private CreditsEntryView _h1Prefab;

    [Token(Token = "0x4006370")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private CreditsEntryView _h2Prefab;

    [Token(Token = "0x4006371")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private CreditsEntryView _h3Prefab;

    [Token(Token = "0x4006372")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private CreditsEntryView _personRolePrefab;

    [Token(Token = "0x4006373")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private CreditsEntryView _personNamePrefab;

    [Token(Token = "0x4006374")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private TextAsset _creditsCSV;

    [Token(Token = "0x4006375")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    [SerializeField]
    private float _baseScrollSpeed;

    [Token(Token = "0x4006376")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10C")]
    [SerializeField]
    private float _speedModifierUp;

    [Token(Token = "0x4006377")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private float _speedModifierDown;

    [Token(Token = "0x4006378")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x114")]
    [SerializeField]
    private float _timeToSkip;

    [Token(Token = "0x4006379")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    [SerializeField]
    private float _skipShowTime;

    [Token(Token = "0x400637A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x11C")]
    [SerializeField]
    private float _backwardTimeMul;

    [Token(Token = "0x400637B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [SerializeField]
    private float _startCreditsDelay;

    [Token(Token = "0x400637C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x124")]
    [SerializeField]
    private float _minViewTime;

    [Token(Token = "0x400637D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [SerializeField]
    private float _fadeOutDelay;

    [Token(Token = "0x400637E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x12C")]
    [SerializeField]
    private float _fadeOutDuration;

    [Token(Token = "0x400637F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [SerializeField]
    private float _fadeInDuration;

    [Token(Token = "0x4006380")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x134")]
    [SerializeField]
    private float _startDelay;

    [Token(Token = "0x4006381")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    [SerializeField]
    private float _skipButtonShowDuration;

    [Token(Token = "0x4006382")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    [SerializeField]
    private AudioClipConfig _backgroundMusicConfig;

    [Token(Token = "0x4006383")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    [SerializeField]
    private int _backgroundMusicMinVolumeIndex;

    [Token(Token = "0x4006384")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x14C")]
    private float _currentSkipTime;

    [Token(Token = "0x4006385")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    private float _currentScrollSpeed;

    [Token(Token = "0x4006386")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x154")]
    private float _calculatedScrollSpeed;

    [Token(Token = "0x4006387")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    private float _startTime;

    [Token(Token = "0x4006388")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x15C")]
    private bool _skipActive;

    [Token(Token = "0x4006389")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x15D")]
    private bool _canSkip;

    [Token(Token = "0x400638A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x15E")]
    private bool _fadeOutStarted;

    [Token(Token = "0x400638B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    private Tween _skipShowTween;

    [Token(Token = "0x400638C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    private Tween _skipHideTween;

    [Token(Token = "0x400638D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    private Action _completeCallback;

    [Token(Token = "0x400638E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    private Coroutine _autoScrollCoroutine;

    [Token(Token = "0x400638F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    private Coroutine _fadeOutCoroutine;

    [Token(Token = "0x4006390")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    private bool _isContentGenerated;

    [Token(Token = "0x4006391")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    private readonly List<GameObject> _creditsObjects;

    [Token(Token = "0x4006392")]
    private const float BASE_AFTER_FADE_DELAY = 1f;

    [Token(Token = "0x6006B56")]
    [Address(RVA = "0x216D050", Offset = "0x216BA50", VA = "0x18216D050", Slot = "25")]
    public override void Show(CreditsScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B56 token=0x6006B56 RVA=0x216D050");
    }

    [Token(Token = "0x6006B57")]
    [Address(RVA = "0x216D070", Offset = "0x216BA70", VA = "0x18216D070")]
    private void Show(Action completeCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B57 token=0x6006B57 RVA=0x216D070");
    }

    [Token(Token = "0x6006B58")]
    [Address(RVA = "0x216D590", Offset = "0x216BF90", VA = "0x18216D590")]
    private void GenerateCreditsContent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B58 token=0x6006B58 RVA=0x216D590");
    }

    [Token(Token = "0x6006B59")]
    [Address(RVA = "0x216DA30", Offset = "0x216C430", VA = "0x18216DA30")]
    private void CreateCreditsEntry(CreditsEntry entry, Transform currentSectionHolder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B59 token=0x6006B59 RVA=0x216DA30");
    }

    [Token(Token = "0x6006B5A")]
    [Address(RVA = "0x216DDA0", Offset = "0x216C7A0", VA = "0x18216DDA0")]
    private CreditsEntryView CreateViewInstance(CreditsEntryView prefab, Transform currentSectionHolder)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B5A token=0x6006B5A RVA=0x216DDA0");
    }

    [Token(Token = "0x6006B5B")]
    [Address(RVA = "0x216DEB0", Offset = "0x216C8B0", VA = "0x18216DEB0")]
    private void SetDefaultSkipState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B5B token=0x6006B5B RVA=0x216DEB0");
    }

    [Token(Token = "0x6006B5C")]
    [Address(RVA = "0x216E050", Offset = "0x216CA50", VA = "0x18216E050")]
    [IteratorStateMachine(typeof(_003CAutoScrollCoroutine_003Ed__50))]
    private IEnumerator AutoScrollCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B5C token=0x6006B5C RVA=0x216E050");
    }

    [Token(Token = "0x6006B5D")]
    [Address(RVA = "0x216E0F0", Offset = "0x216CAF0", VA = "0x18216E0F0")]
    [IteratorStateMachine(typeof(_003CDoFadeOutComplete_003Ed__51))]
    private IEnumerator DoFadeOutComplete()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B5D token=0x6006B5D RVA=0x216E0F0");
    }

    [Token(Token = "0x6006B5E")]
    [Address(RVA = "0x216E190", Offset = "0x216CB90", VA = "0x18216E190")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B5E token=0x6006B5E RVA=0x216E190");
    }

    [Token(Token = "0x6006B5F")]
    [Address(RVA = "0x216E530", Offset = "0x216CF30", VA = "0x18216E530", Slot = "12")]
    protected override void TranslateAxes(ref float[] axes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B5F token=0x6006B5F RVA=0x216E530");
    }

    [Token(Token = "0x6006B60")]
    [Address(RVA = "0x216E5A0", Offset = "0x216CFA0", VA = "0x18216E5A0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B60 token=0x6006B60 RVA=0x216E5A0");
    }

    [Token(Token = "0x6006B61")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B61 token=0x6006B61 RVA=0x90B070");
    }

    [Token(Token = "0x6006B62")]
    [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B62 token=0x6006B62 RVA=0xB5B000");
    }

    [Token(Token = "0x6006B63")]
    [Address(RVA = "0x216E700", Offset = "0x216D100", VA = "0x18216E700")]
    private void PlayMusic()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B63 token=0x6006B63 RVA=0x216E700");
    }

    [Token(Token = "0x6006B64")]
    [Address(RVA = "0x216E860", Offset = "0x216D260", VA = "0x18216E860")]
    public CreditsScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006B64 token=0x6006B64 RVA=0x216E860");
    }
}

// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using DG.Tweening;
using Diz.DependencyManager;
using Diz.Resources;
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E8F")]
public sealed class MatchmakerIntroVideoScreen
    : EftScreen<MatchmakerIntroVideoScreen.MatchmakerIntroVideoScreenController, MatchmakerIntroVideoScreen>
{
    [Token(Token = "0x2003E90")]
    public sealed class MatchmakerIntroVideoScreenController
        : EftScreenManager.EftScreenController<MatchmakerIntroVideoScreenController, MatchmakerIntroVideoScreen>
    {
        [Token(Token = "0x40143D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public readonly Action CompleteCallback;

        [Token(Token = "0x40143D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private bool IsVideoCompleted__BackingField;

        [Token(Token = "0x17003C14")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x6017CFA")]
            [Address(RVA = "0xF1AE60", Offset = "0xF19860", VA = "0x180F1AE60", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CFA token=0x6017CFA RVA=0xF1AE60"); }
        }

        [Token(Token = "0x17003C15")]
        public override bool KeyScreen
        {
            [Token(Token = "0x6017CFB")]
            [Address(RVA = "0x746A10", Offset = "0x745410", VA = "0x180746A10", Slot = "25")]
            get
            {
                // Reimplemented token=0x06017CFB nativeRVA=0x746A10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return true;
            }
        }

        [Token(Token = "0x17003C16")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6017CFC")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CFC token=0x6017CFC RVA=0x90B070"); }
        }

        [Token(Token = "0x17003C17")]
        public bool IsVideoCompleted
        {
            [Token(Token = "0x6017CFD")]
            [Address(RVA = "0x8C8230", Offset = "0x8C6C30", VA = "0x1808C8230")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06017CFD nativeRVA=0x8C8230.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.IsVideoCompleted__BackingField;
            }
            [Token(Token = "0x6017CFE")]
            [Address(RVA = "0x7A4C60", Offset = "0x7A3660", VA = "0x1807A4C60")]
            [CompilerGenerated]
            private set
            {
                // Reimplemented token=0x06017CFE nativeRVA=0x7A4C60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.IsVideoCompleted__BackingField = value;
            }
        }

        [Token(Token = "0x6017CFF")]
        [Address(RVA = "0x1826AC0", Offset = "0x18254C0", VA = "0x181826AC0")]
        public MatchmakerIntroVideoScreenController()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CFF token=0x6017CFF RVA=0x1826AC0");
        }

        [Token(Token = "0x6017D00")]
        [Address(RVA = "0x1826B90", Offset = "0x1825590", VA = "0x181826B90")]
        [CompilerGenerated]
        private void _003C_002Ector_003Eb__11_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D00 token=0x6017D00 RVA=0x1826B90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E91")]
    [CompilerGenerated]
    private struct _003CLoadAssets_003Ed__35 : IAsyncStateMachine
    {
        [Token(Token = "0x40143D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40143DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x40143DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchmakerIntroVideoScreen _003C_003E4__this;

        [Token(Token = "0x40143DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationTokenSource _003CcancelTimeout_003E5__2;

        [Token(Token = "0x40143DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private Task<IResult>[] _003CloadTasks_003E5__3;

        [Token(Token = "0x40143DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult[]> _003C_003Eu__1;

        [Token(Token = "0x6017D01")]
        [Address(RVA = "0x1826BA0", Offset = "0x18255A0", VA = "0x181826BA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D01 token=0x6017D01 RVA=0x1826BA0");
        }

        [Token(Token = "0x6017D02")]
        [Address(RVA = "0x1827A20", Offset = "0x1826420", VA = "0x181827A20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D02 token=0x6017D02 RVA=0x1827A20");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E92")]
    [CompilerGenerated]
    private struct _003CLoadAudio_003Ed__36 : IAsyncStateMachine
    {
        [Token(Token = "0x40143DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40143E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x40143E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchmakerIntroVideoScreen _003C_003E4__this;

        [Token(Token = "0x40143E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationToken _003Ctoken_003E5__2;

        [Token(Token = "0x40143E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private string _003CbundleName_003E5__3;

        [Token(Token = "0x40143E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private IEasyAssets _003CeasyAssets_003E5__4;

        [Token(Token = "0x40143E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private AudioClip _003CaudioClip_003E5__5;

        [Token(Token = "0x40143E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x40143E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

        [Token(Token = "0x6017D03")]
        [Address(RVA = "0x1827A90", Offset = "0x1826490", VA = "0x181827A90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D03 token=0x6017D03 RVA=0x1827A90");
        }

        [Token(Token = "0x6017D04")]
        [Address(RVA = "0x1828810", Offset = "0x1827210", VA = "0x181828810", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D04 token=0x6017D04 RVA=0x1828810");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E93")]
    [CompilerGenerated]
    private struct _003CLoadVideo_003Ed__37 : IAsyncStateMachine
    {
        [Token(Token = "0x40143E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40143E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x40143EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public MatchmakerIntroVideoScreen _003C_003E4__this;

        [Token(Token = "0x40143EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CancellationToken _003Ctoken_003E5__2;

        [Token(Token = "0x40143EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6017D05")]
        [Address(RVA = "0x1828880", Offset = "0x1827280", VA = "0x181828880", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D05 token=0x6017D05 RVA=0x1828880");
        }

        [Token(Token = "0x6017D06")]
        [Address(RVA = "0x1828F20", Offset = "0x1827920", VA = "0x181828F20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D06 token=0x6017D06 RVA=0x1828F20");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003E94")]
    [CompilerGenerated]
    private struct _003CLoadingTimeout_003Ed__38 : IAsyncStateMachine
    {
        [Token(Token = "0x40143ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40143EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40143EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CancellationToken cancelTimeout;

        [Token(Token = "0x40143F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationTokenSource source;

        [Token(Token = "0x40143F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6017D07")]
        [Address(RVA = "0x1828F90", Offset = "0x1827990", VA = "0x181828F90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D07 token=0x6017D07 RVA=0x1828F90");
        }

        [Token(Token = "0x6017D08")]
        [Address(RVA = "0x1829320", Offset = "0x1827D20", VA = "0x181829320", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017D08 token=0x6017D08 RVA=0x1829320");
        }
    }

    [Token(Token = "0x40143B9")]
    private const string VIDEO_ASSET_PATH = "Intro/IntroVideo.mp4";

    [Token(Token = "0x40143BA")]
    private const string AUDIO_CLIP_KEY = "intro";

    [Token(Token = "0x40143BB")]
    private const string SUBTITLES_KEY = "68d6c08ac4b4997eeb79db5c";

    [Token(Token = "0x40143BC")]
    private const string LOADING_TIMEOUT_ERROR = "Screen closed or loading timeout";

    [Token(Token = "0x40143BD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private VideoPlayer _videoPlayer;

    [Token(Token = "0x40143BE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private AudioSource _audioSource;

    [Token(Token = "0x40143BF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private CanvasGroup _videoCanvas;

    [Token(Token = "0x40143C0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private Image _skipProgressFill;

    [Token(Token = "0x40143C1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private CanvasGroup _skipCanvas;

    [Token(Token = "0x40143C2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private CanvasGroup _subtitlesToggleCanvas;

    [Token(Token = "0x40143C3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private CanvasGroup _subtitlesCanvas;

    [Token(Token = "0x40143C4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private SubtitlesView _subtitlesView;

    [Token(Token = "0x40143C5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private TMP_Text _subtitlesToggleLabel;

    [Token(Token = "0x40143C6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private float _timeToSkip;

    [Token(Token = "0x40143C7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xEC")]
    [SerializeField]
    private float _skipShowTime;

    [Token(Token = "0x40143C8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private float _backwardTimeMul;

    [Token(Token = "0x40143C9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF4")]
    [SerializeField]
    private float _subtitlesToggleStartTime;

    [Token(Token = "0x40143CA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    [SerializeField]
    private float _subtitlesToggleReopenTime;

    [Token(Token = "0x40143CB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xFC")]
    [SerializeField]
    private float _subtitlesToggleFadeTime;

    [Token(Token = "0x40143CC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private float _currentSkipTime;

    [Token(Token = "0x40143CD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x104")]
    private bool _skipActive;

    [Token(Token = "0x40143CE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x105")]
    private bool _isSubtitlesVisible;

    [Token(Token = "0x40143CF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private Tween _skipShowTween;

    [Token(Token = "0x40143D0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private Tween _skipHideTween;

    [Token(Token = "0x40143D1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private Tween _hideSubtitlesToggleTween;

    [Token(Token = "0x40143D2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private DateTime _subtitleToggleReopenEnableTime;

    [Token(Token = "0x40143D3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private bool _isCancelled;

    [Token(Token = "0x40143D4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private Action _completeCallback;

    [Token(Token = "0x40143D5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private CancellationTokenSource _loadingAssetsCancellation;

    [Token(Token = "0x40143D6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private DependencyGraph<IEasyBundle>.Token _audioBundleToken;

    [Token(Token = "0x17003C13")]
    private string AudioBundleName
    {
        [Token(Token = "0x6017CE5")]
        [Address(RVA = "0x1824B60", Offset = "0x1823560", VA = "0x181824B60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CE5 token=0x6017CE5 RVA=0x1824B60"); }
    }

    [Token(Token = "0x6017CE6")]
    [Address(RVA = "0x1824C40", Offset = "0x1823640", VA = "0x181824C40", Slot = "25")]
    public override void Show(MatchmakerIntroVideoScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CE6 token=0x6017CE6 RVA=0x1824C40");
    }

    [Token(Token = "0x6017CE7")]
    [Address(RVA = "0x1824C60", Offset = "0x1823660", VA = "0x181824C60")]
    private void Show(Action completeCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CE7 token=0x6017CE7 RVA=0x1824C60");
    }

    [Token(Token = "0x6017CE8")]
    [Address(RVA = "0x18252A0", Offset = "0x1823CA0", VA = "0x1818252A0")]
    [AsyncStateMachine(typeof(_003CLoadAssets_003Ed__35))]
    private Task<IResult> LoadAssets()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CE8 token=0x6017CE8 RVA=0x18252A0");
    }

    [Token(Token = "0x6017CE9")]
    [Address(RVA = "0x1825430", Offset = "0x1823E30", VA = "0x181825430")]
    [AsyncStateMachine(typeof(_003CLoadAudio_003Ed__36))]
    private Task<IResult> LoadAudio()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CE9 token=0x6017CE9 RVA=0x1825430");
    }

    [Token(Token = "0x6017CEA")]
    [Address(RVA = "0x18255D0", Offset = "0x1823FD0", VA = "0x1818255D0")]
    [AsyncStateMachine(typeof(_003CLoadVideo_003Ed__37))]
    private Task<IResult> LoadVideo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CEA token=0x6017CEA RVA=0x18255D0");
    }

    [Token(Token = "0x6017CEB")]
    [Address(RVA = "0x1825750", Offset = "0x1824150", VA = "0x181825750")]
    [AsyncStateMachine(typeof(_003CLoadingTimeout_003Ed__38))]
    private Task LoadingTimeout(CancellationTokenSource source, CancellationToken cancelTimeout)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CEB token=0x6017CEB RVA=0x1825750");
    }

    [Token(Token = "0x6017CEC")]
    [Address(RVA = "0x1825950", Offset = "0x1824350", VA = "0x181825950")]
    private void UnsubscribeFromVideoEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CEC token=0x6017CEC RVA=0x1825950");
    }

    [Token(Token = "0x6017CED")]
    [Address(RVA = "0x1825B00", Offset = "0x1824500", VA = "0x181825B00")]
    private void OnVideoError(VideoPlayer source, string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CED token=0x6017CED RVA=0x1825B00");
    }

    [Token(Token = "0x6017CEE")]
    [Address(RVA = "0x1825BC0", Offset = "0x18245C0", VA = "0x181825BC0")]
    private void VideoCompletedHandler(VideoPlayer source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CEE token=0x6017CEE RVA=0x1825BC0");
    }

    [Token(Token = "0x6017CEF")]
    [Address(RVA = "0x1825BF0", Offset = "0x18245F0", VA = "0x181825BF0", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CEF token=0x6017CEF RVA=0x1825BF0");
    }

    [Token(Token = "0x6017CF0")]
    [Address(RVA = "0x1826090", Offset = "0x1824A90", VA = "0x181826090")]
    private void SetDefaultSkipState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CF0 token=0x6017CF0 RVA=0x1826090");
    }

    [Token(Token = "0x6017CF1")]
    [Address(RVA = "0x1826100", Offset = "0x1824B00", VA = "0x181826100")]
    private void BuildSubtitlesToggleTween(float lifeTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CF1 token=0x6017CF1 RVA=0x1826100");
    }

    [Token(Token = "0x6017CF2")]
    [Address(RVA = "0x1826290", Offset = "0x1824C90", VA = "0x181826290")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CF2 token=0x6017CF2 RVA=0x1826290");
    }

    [Token(Token = "0x6017CF3")]
    [Address(RVA = "0x1826660", Offset = "0x1825060", VA = "0x181826660")]
    private void SetSubtitlesVisible(bool visible)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CF3 token=0x6017CF3 RVA=0x1826660");
    }

    [Token(Token = "0x6017CF4")]
    [Address(RVA = "0x1826810", Offset = "0x1825210", VA = "0x181826810")]
    private void ValidateSubtitlesToggleLabel()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CF4 token=0x6017CF4 RVA=0x1826810");
    }

    [Token(Token = "0x6017CF5")]
    [Address(RVA = "0x1826910", Offset = "0x1825310", VA = "0x181826910")]
    private void ToggleSubtitlesVisible()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CF5 token=0x6017CF5 RVA=0x1826910");
    }

    [Token(Token = "0x6017CF6")]
    [Address(RVA = "0x1826930", Offset = "0x1825330", VA = "0x181826930")]
    private bool IsSubtitlesVisibleByDefault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CF6 token=0x6017CF6 RVA=0x1826930");
    }

    [Token(Token = "0x6017CF7")]
    [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CF7 token=0x6017CF7 RVA=0x90B070");
    }

    [Token(Token = "0x6017CF8")]
    [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "13")]
    protected override ECursorResult ShouldLockCursor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CF8 token=0x6017CF8 RVA=0xB5B000");
    }

    [Token(Token = "0x6017CF9")]
    [Address(RVA = "0x1826A40", Offset = "0x1825440", VA = "0x181826A40")]
    public MatchmakerIntroVideoScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06017CF9 token=0x6017CF9 RVA=0x1826A40");
    }
}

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
using EFT.InputSystem;
using EFT.UI.Screens;
using Il2CppDummyDll;
using TMPro;
using UI.Seasons;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace EFT.UI;

[Token(Token = "0x2003A44")]
public class SeasonsChangeRankScreen : EftScreen<SeasonsChangeRankScreen.SeasonsChangeRankScreenController, SeasonsChangeRankScreen>
{
    [Token(Token = "0x2003A45")]
    public sealed class SeasonsChangeRankScreenController
        : EftScreenManager.EftScreenController<SeasonsChangeRankScreenController, SeasonsChangeRankScreen>
    {
        [Token(Token = "0x4012D1A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        [CompilerGenerated]
        private int OldRank__BackingField;

        [Token(Token = "0x4012D1B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
        [CompilerGenerated]
        private int NewRank__BackingField;

        [Token(Token = "0x4012D1C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        [CompilerGenerated]
        private bool HasRewards__BackingField;

        [Token(Token = "0x4012D1D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        [CompilerGenerated]
        private readonly IEftSession Session__BackingField;

        [Token(Token = "0x1700397E")]
        public override EEftScreenType ScreenType
        {
            [Token(Token = "0x601648F")]
            [Address(RVA = "0xF1A7C0", Offset = "0xF191C0", VA = "0x180F1A7C0", Slot = "26")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601648F token=0x601648F RVA=0xF1A7C0"); }
        }

        [Token(Token = "0x1700397F")]
        protected override EStateSwitcher TaskBarButtonsAvailability
        {
            [Token(Token = "0x6016490")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "43")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016490 token=0x6016490 RVA=0x90B070"); }
        }

        [Token(Token = "0x17003980")]
        protected override EStateSwitcher MenuChatBarVisibility
        {
            [Token(Token = "0x6016491")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070", Slot = "42")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016491 token=0x6016491 RVA=0x90B070"); }
        }

        [Token(Token = "0x17003981")]
        public int OldRank
        {
            [Token(Token = "0x6016492")]
            [Address(RVA = "0xCB3470", Offset = "0xCB1E70", VA = "0x180CB3470")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06016492 nativeRVA=0xCB3470.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.OldRank__BackingField;
            }
            [Token(Token = "0x6016493")]
            [Address(RVA = "0xCC40B0", Offset = "0xCC2AB0", VA = "0x180CC40B0")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x06016493 nativeRVA=0xCC40B0.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.OldRank__BackingField = value;
            }
        }

        [Token(Token = "0x17003982")]
        public int NewRank
        {
            [Token(Token = "0x6016494")]
            [Address(RVA = "0x702D00", Offset = "0x701700", VA = "0x180702D00")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06016494 nativeRVA=0x702D00.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.NewRank__BackingField;
            }
            [Token(Token = "0x6016495")]
            [Address(RVA = "0x702D10", Offset = "0x701710", VA = "0x180702D10")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x06016495 nativeRVA=0x702D10.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.NewRank__BackingField = value;
            }
        }

        [Token(Token = "0x17003983")]
        public bool HasRewards
        {
            [Token(Token = "0x6016496")]
            [Address(RVA = "0x8C8230", Offset = "0x8C6C30", VA = "0x1808C8230")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06016496 nativeRVA=0x8C8230.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.HasRewards__BackingField;
            }
            [Token(Token = "0x6016497")]
            [Address(RVA = "0x7A4C60", Offset = "0x7A3660", VA = "0x1807A4C60")]
            [CompilerGenerated]
            set
            {
                // Reimplemented token=0x06016497 nativeRVA=0x7A4C60.
                // Evidence: evidence/leaf-accessors-recovery.json.
                this.HasRewards__BackingField = value;
            }
        }

        [Token(Token = "0x17003984")]
        public IEftSession Session
        {
            [Token(Token = "0x6016498")]
            [Address(RVA = "0x722830", Offset = "0x721230", VA = "0x180722830")]
            [CompilerGenerated]
            get
            {
                // Reimplemented token=0x06016498 nativeRVA=0x722830.
                // Evidence: evidence/leaf-accessors-recovery.json.
                return this.Session__BackingField;
            }
        }

        [Token(Token = "0x6016499")]
        [Address(RVA = "0x161F1E0", Offset = "0x161DBE0", VA = "0x18161F1E0")]
        public SeasonsChangeRankScreenController(int oldRank, int newRank, bool hasRewards, IEftSession session, bool debug = false)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016499 token=0x6016499 RVA=0x161F1E0");
        }
    }

    [Serializable]
    [Token(Token = "0x2003A46")]
    public class TweenConfig
    {
        [Token(Token = "0x4012D1E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public float InitialDelay;

        [Token(Token = "0x4012D1F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x14")]
        public float GlobalFadeTime;

        [Token(Token = "0x4012D20")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public float TitleFadeTime;

        [Token(Token = "0x4012D21")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public float OldRankFadeTime;

        [Token(Token = "0x4012D22")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float OldRankMoveTime;

        [Token(Token = "0x4012D23")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public float NewRankMoveTime;

        [Token(Token = "0x4012D24")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public float RewardsStartTime;

        [Token(Token = "0x4012D25")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public float IconMoveTime;

        [Token(Token = "0x4012D26")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public float RewardsMoveTime;

        [Token(Token = "0x4012D27")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public RectTransform IconTarget;

        [Token(Token = "0x4012D28")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public float ClaimButtonY;

        [Token(Token = "0x4012D29")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        public float RewardsPosX;

        [Token(Token = "0x601649A")]
        [Address(RVA = "0x161F2A0", Offset = "0x161DCA0", VA = "0x18161F2A0")]
        public TweenConfig()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601649A token=0x601649A RVA=0x161F2A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A47")]
    [CompilerGenerated]
    private struct _003CClaim_003Ed__30 : IAsyncStateMachine
    {
        [Token(Token = "0x4012D2A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012D2B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012D2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SeasonsChangeRankScreen _003C_003E4__this;

        [Token(Token = "0x4012D2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private SeasonsChangeRankScreenController _003Ccontroller_003E5__2;

        [Token(Token = "0x4012D2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x4012D2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<SeasonsRanksPlayerState> _003C_003Eu__2;

        [Token(Token = "0x601649B")]
        [Address(RVA = "0x161F2F0", Offset = "0x161DCF0", VA = "0x18161F2F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601649B token=0x601649B RVA=0x161F2F0");
        }

        [Token(Token = "0x601649C")]
        [Address(RVA = "0x161FAE0", Offset = "0x161E4E0", VA = "0x18161FAE0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601649C token=0x601649C RVA=0x161FAE0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A48")]
    [CompilerGenerated]
    private struct _003CConfirm_003Ed__31 : IAsyncStateMachine
    {
        [Token(Token = "0x4012D30")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012D31")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012D32")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SeasonsChangeRankScreen _003C_003E4__this;

        [Token(Token = "0x4012D33")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x601649D")]
        [Address(RVA = "0x161FB40", Offset = "0x161E540", VA = "0x18161FB40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601649D token=0x601649D RVA=0x161FB40");
        }

        [Token(Token = "0x601649E")]
        [Address(RVA = "0x161FD40", Offset = "0x161E740", VA = "0x18161FD40", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601649E token=0x601649E RVA=0x161FD40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A49")]
    [CompilerGenerated]
    private struct _003CConfirmRankEnd_003Ed__32 : IAsyncStateMachine
    {
        [Token(Token = "0x4012D34")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012D35")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012D36")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SeasonsChangeRankScreenController controller;

        [Token(Token = "0x4012D37")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SeasonsChangeRankScreen _003C_003E4__this;

        [Token(Token = "0x4012D38")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x601649F")]
        [Address(RVA = "0x161FDA0", Offset = "0x161E7A0", VA = "0x18161FDA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601649F token=0x601649F RVA=0x161FDA0");
        }

        [Token(Token = "0x60164A0")]
        [Address(RVA = "0x1620310", Offset = "0x161ED10", VA = "0x181620310", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164A0 token=0x60164A0 RVA=0x1620310");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A4A")]
    [CompilerGenerated]
    private struct _003CLoadVideo_003Ed__37 : IAsyncStateMachine
    {
        [Token(Token = "0x4012D39")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012D3A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x4012D3B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SeasonsChangeRankScreen _003C_003E4__this;

        [Token(Token = "0x4012D3C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SeasonsChangeRankScreenController controller;

        [Token(Token = "0x4012D3D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private CancellationTokenSource _003CloadingCancellation_003E5__2;

        [Token(Token = "0x4012D3E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private CancellationToken _003Ctoken_003E5__3;

        [Token(Token = "0x4012D3F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private float _003CtimeoutAt_003E5__4;

        [Token(Token = "0x4012D40")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x60164A1")]
        [Address(RVA = "0x1620370", Offset = "0x161ED70", VA = "0x181620370", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164A1 token=0x60164A1 RVA=0x1620370");
        }

        [Token(Token = "0x60164A2")]
        [Address(RVA = "0x1620E90", Offset = "0x161F890", VA = "0x181620E90", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164A2 token=0x60164A2 RVA=0x1620E90");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2003A4B")]
    [CompilerGenerated]
    private struct _003CShowWithVideo_003Ed__34 : IAsyncStateMachine
    {
        [Token(Token = "0x4012D41")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4012D42")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4012D43")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SeasonsChangeRankScreen _003C_003E4__this;

        [Token(Token = "0x4012D44")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SeasonsChangeRankScreenController controller;

        [Token(Token = "0x4012D45")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private IResult _003Cresult_003E5__2;

        [Token(Token = "0x4012D46")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x4012D47")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

        [Token(Token = "0x60164A3")]
        [Address(RVA = "0x1620F00", Offset = "0x161F900", VA = "0x181620F00", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164A3 token=0x60164A3 RVA=0x1620F00");
        }

        [Token(Token = "0x60164A4")]
        [Address(RVA = "0x16214A0", Offset = "0x161FEA0", VA = "0x1816214A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060164A4 token=0x60164A4 RVA=0x16214A0");
        }
    }

    [Token(Token = "0x4012D00")]
    private const string RANK_UP_KEY = "Seasons/Ranks/RankUp";

    [Token(Token = "0x4012D01")]
    private const string RANK_STAY_KEY = "Seasons/Ranks/RankStay";

    [Token(Token = "0x4012D02")]
    private const string RANK_DOWN_KEY = "Seasons/Ranks/RankDown";

    [Token(Token = "0x4012D03")]
    private const string VIDEO_ASSET_PATH = "Ranks/Rank_{0}-{1}.webm";

    [Token(Token = "0x4012D04")]
    private const string LOADING_TIMEOUT_ERROR = "Screen closed or loading timeout";

    [Token(Token = "0x4012D05")]
    private const float VIDEO_LOAD_TIMEOUT_SECONDS = 10f;

    [Token(Token = "0x4012D06")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private VideoPlayer _videoPlayer;

    [Token(Token = "0x4012D07")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Image _rankIcon;

    [Token(Token = "0x4012D08")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private DefaultUIButton _claimButton;

    [Token(Token = "0x4012D09")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private DefaultUIButton _confirmButton;

    [Token(Token = "0x4012D0A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private SeasonRankRewardPageView _rewards;

    [Token(Token = "0x4012D0B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private RectTransform _rewardsRoot;

    [Token(Token = "0x4012D0C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private TMP_Text _titleLabel;

    [Token(Token = "0x4012D0D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private TMP_Text _oldRankLabel;

    [Token(Token = "0x4012D0E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    [SerializeField]
    private TMP_Text _newRankLabel;

    [Token(Token = "0x4012D0F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private TMP_Text _stayRankLabel;

    [Token(Token = "0x4012D10")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    [SerializeField]
    private Color _rankUpColor;

    [Token(Token = "0x4012D11")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    [SerializeField]
    private Color _rankDownColor;

    [Token(Token = "0x4012D12")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    [SerializeField]
    private Color _rankStayColor;

    [Token(Token = "0x4012D13")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    [SerializeField]
    private TweenConfig _tweenConfig;

    [Token(Token = "0x4012D14")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    [SerializeField]
    private CanvasGroup _contentCanvas;

    [Token(Token = "0x4012D15")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    private CancellationTokenSource _loadingAssetsCancellation;

    [Token(Token = "0x4012D16")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    private RectTransform _iconRt;

    [Token(Token = "0x4012D17")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    private bool _showRewards;

    [Token(Token = "0x4012D18")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x141")]
    private bool _busy;

    [Token(Token = "0x4012D19")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    private Sequence _showSequence;

    [Token(Token = "0x6016476")]
    [Address(RVA = "0xB5B000", Offset = "0xB59A00", VA = "0x180B5B000", Slot = "11")]
    protected override ETranslateResult TranslateCommand(ECommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016476 token=0x6016476 RVA=0xB5B000");
    }

    [Token(Token = "0x6016477")]
    [Address(RVA = "0x161BF50", Offset = "0x161A950", VA = "0x18161BF50")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016477 token=0x6016477 RVA=0x161BF50");
    }

    [Token(Token = "0x6016478")]
    [Address(RVA = "0x161C060", Offset = "0x161AA60", VA = "0x18161C060")]
    [AsyncStateMachine(typeof(_003CClaim_003Ed__30))]
    private Task Claim()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016478 token=0x6016478 RVA=0x161C060");
    }

    [Token(Token = "0x6016479")]
    [Address(RVA = "0x161C210", Offset = "0x161AC10", VA = "0x18161C210")]
    [AsyncStateMachine(typeof(_003CConfirm_003Ed__31))]
    private Task Confirm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016479 token=0x6016479 RVA=0x161C210");
    }

    [Token(Token = "0x601647A")]
    [Address(RVA = "0x161C3C0", Offset = "0x161ADC0", VA = "0x18161C3C0")]
    [AsyncStateMachine(typeof(_003CConfirmRankEnd_003Ed__32))]
    private Task ConfirmRankEnd(SeasonsChangeRankScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601647A token=0x601647A RVA=0x161C3C0");
    }

    [Token(Token = "0x601647B")]
    [Address(RVA = "0x161C5C0", Offset = "0x161AFC0", VA = "0x18161C5C0", Slot = "25")]
    public override void Show(SeasonsChangeRankScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601647B token=0x601647B RVA=0x161C5C0");
    }

    [Token(Token = "0x601647C")]
    [Address(RVA = "0x161CB90", Offset = "0x161B590", VA = "0x18161CB90")]
    [AsyncStateMachine(typeof(_003CShowWithVideo_003Ed__34))]
    private Task ShowWithVideo(SeasonsChangeRankScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601647C token=0x601647C RVA=0x161CB90");
    }

    [Token(Token = "0x601647D")]
    [Address(RVA = "0x161CDA0", Offset = "0x161B7A0", VA = "0x18161CDA0")]
    private void ShowWithIcon()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601647D token=0x601647D RVA=0x161CDA0");
    }

    [Token(Token = "0x601647E")]
    [Address(RVA = "0x161CF50", Offset = "0x161B950", VA = "0x18161CF50")]
    private void StartTween(bool useVideo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601647E token=0x601647E RVA=0x161CF50");
    }

    [Token(Token = "0x601647F")]
    [Address(RVA = "0x161D230", Offset = "0x161BC30", VA = "0x18161D230")]
    [AsyncStateMachine(typeof(_003CLoadVideo_003Ed__37))]
    private Task<IResult> LoadVideo(SeasonsChangeRankScreenController controller)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601647F token=0x601647F RVA=0x161D230");
    }

    [Token(Token = "0x6016480")]
    [Address(RVA = "0x161D420", Offset = "0x161BE20", VA = "0x18161D420")]
    private void UnsubscribeFromVideoEvents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016480 token=0x6016480 RVA=0x161D420");
    }

    [Token(Token = "0x6016481")]
    [Address(RVA = "0x161D560", Offset = "0x161BF60", VA = "0x18161D560")]
    private void OnVideoError(VideoPlayer source, string message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016481 token=0x6016481 RVA=0x161D560");
    }

    [Token(Token = "0x6016482")]
    [Address(RVA = "0x161D5D0", Offset = "0x161BFD0", VA = "0x18161D5D0")]
    private void PrepareTween()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016482 token=0x6016482 RVA=0x161D5D0");
    }

    [Token(Token = "0x6016483")]
    [Address(RVA = "0x161DBB0", Offset = "0x161C5B0", VA = "0x18161DBB0")]
    private Tween BuildShowTween(bool useVideo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016483 token=0x6016483 RVA=0x161DBB0");
    }

    [Token(Token = "0x6016484")]
    [Address(RVA = "0x161E190", Offset = "0x161CB90", VA = "0x18161E190")]
    private Tween BuildRewardsTween()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016484 token=0x6016484 RVA=0x161E190");
    }

    [Token(Token = "0x6016485")]
    [Address(RVA = "0x161E500", Offset = "0x161CF00", VA = "0x18161E500")]
    private Color GetRankChangeColor(int oldRank, int newRank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016485 token=0x6016485 RVA=0x161E500");
    }

    [Token(Token = "0x6016486")]
    [Address(RVA = "0x161E540", Offset = "0x161CF40", VA = "0x18161E540")]
    private string GetRankChangeTitle(int oldRank, int newRank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016486 token=0x6016486 RVA=0x161E540");
    }

    [Token(Token = "0x6016487")]
    [Address(RVA = "0x161E5D0", Offset = "0x161CFD0", VA = "0x18161E5D0")]
    private EUISoundType GetRankChangeSoundType(int oldRank, int newRank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016487 token=0x6016487 RVA=0x161E5D0");
    }

    [Token(Token = "0x6016488")]
    [Address(RVA = "0x161E5F0", Offset = "0x161CFF0", VA = "0x18161E5F0")]
    private bool TryApplyRewards()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016488 token=0x6016488 RVA=0x161E5F0");
    }

    [Token(Token = "0x6016489")]
    [Address(RVA = "0x161EA00", Offset = "0x161D400", VA = "0x18161EA00", Slot = "21")]
    public override void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06016489 token=0x6016489 RVA=0x161EA00");
    }

    [Token(Token = "0x601648A")]
    [Address(RVA = "0x161EBC0", Offset = "0x161D5C0", VA = "0x18161EBC0")]
    private void KillTweens()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601648A token=0x601648A RVA=0x161EBC0");
    }

    [Token(Token = "0x601648B")]
    [Address(RVA = "0x161ECF0", Offset = "0x161D6F0", VA = "0x18161ECF0")]
    public SeasonsChangeRankScreen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601648B token=0x601648B RVA=0x161ECF0");
    }

    [Token(Token = "0x601648C")]
    [Address(RVA = "0x161ED30", Offset = "0x161D730", VA = "0x18161ED30")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__29_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601648C token=0x601648C RVA=0x161ED30");
    }

    [Token(Token = "0x601648D")]
    [Address(RVA = "0x161EF70", Offset = "0x161D970", VA = "0x18161EF70")]
    [CompilerGenerated]
    private void _003CAwake_003Eb__29_1()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601648D token=0x601648D RVA=0x161EF70");
    }

    [Token(Token = "0x601648E")]
    [Address(RVA = "0x161F1B0", Offset = "0x161DBB0", VA = "0x18161F1B0")]
    [CompilerGenerated]
    private void _003CBuildRewardsTween_003Eb__42_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601648E token=0x601648E RVA=0x161F1B0");
    }
}

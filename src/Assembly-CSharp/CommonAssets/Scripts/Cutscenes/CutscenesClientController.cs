// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using CommonAssets.Scripts.Cutscenes.Client.Audio;
using EFT;
using EFT.AnimationSequencePlayer;
using EFT.NextObservedPlayer;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace CommonAssets.Scripts.Cutscenes;

[Serializable]
[Token(Token = "0x2001594")]
public class CutscenesClientController : IDisposable
{
    [Token(Token = "0x2001595")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass51_0
    {
        [Token(Token = "0x40082AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CutscenesClientController _003C_003E4__this;

        [Token(Token = "0x40082AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool skip;

        [Token(Token = "0x40082AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public PreloaderUI preloader;

        [Token(Token = "0x6008BD1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass51_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BD1 token=0x6008BD1 RVA=0x6C2000");
        }

        [Token(Token = "0x6008BD2")]
        [Address(RVA = "0x2430B20", Offset = "0x242F520", VA = "0x182430B20")]
        internal void _003CStopCutsceneWithBlackFade_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BD2 token=0x6008BD2 RVA=0x2430B20");
        }
    }

    [Token(Token = "0x2001596")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass53_0
    {
        [Token(Token = "0x40082AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int localPlayerId;

        [Token(Token = "0x6008BD3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass53_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BD3 token=0x6008BD3 RVA=0x6C2000");
        }

        [Token(Token = "0x6008BD4")]
        [Address(RVA = "0xC85410", Offset = "0xC83E10", VA = "0x180C85410")]
        internal bool _003COnSkipIntentionEvent_003Eb__0(int playerId)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BD4 token=0x6008BD4 RVA=0xC85410");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001597")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass55_0
    {
        [Token(Token = "0x40082AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int showVersion;

        [Token(Token = "0x40082AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public CutscenesClientController _003C_003E4__this;
    }

    [Token(Token = "0x2001598")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass55_1
    {
        [Token(Token = "0x40082B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public KeyValuePair<string, PlayableDirector> playableDirectorByScene;

        [Token(Token = "0x6008BD5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass55_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BD5 token=0x6008BD5 RVA=0x6C2000");
        }

        [Token(Token = "0x6008BD6")]
        [Address(RVA = "0x2430C00", Offset = "0x242F600", VA = "0x182430C00")]
        internal double _003CStartShowTimeline_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BD6 token=0x6008BD6 RVA=0x2430C00");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001599")]
    [CompilerGenerated]
    private struct _003CInit_003Ed__43 : IAsyncStateMachine
    {
        [Token(Token = "0x40082B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40082B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40082B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CutscenesClientController _003C_003E4__this;

        [Token(Token = "0x40082B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x40082B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6008BD7")]
        [Address(RVA = "0x2430CC0", Offset = "0x242F6C0", VA = "0x182430CC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BD7 token=0x6008BD7 RVA=0x2430CC0");
        }

        [Token(Token = "0x6008BD8")]
        [Address(RVA = "0x2431270", Offset = "0x242FC70", VA = "0x182431270", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BD8 token=0x6008BD8 RVA=0x2431270");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200159A")]
    [CompilerGenerated]
    private struct _003CStartShowTimeline_003Ed__55 : IAsyncStateMachine
    {
        [Token(Token = "0x40082B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40082B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40082B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CutscenesClientController _003C_003E4__this;

        [Token(Token = "0x40082B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string timelineId;

        [Token(Token = "0x40082BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass55_0 _003C_003E8__1;

        [Token(Token = "0x40082BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public float initTime;

        [Token(Token = "0x40082BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private Player _003Cplayer_003E5__2;

        [Token(Token = "0x40082BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private float _003CserverEndTime_003E5__3;

        [Token(Token = "0x40082BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private PlayableDirector _003CcurrentDirector_003E5__4;

        [Token(Token = "0x40082BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        private int _003Ci_003E5__5;

        [Token(Token = "0x40082C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x64")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6008BD9")]
        [Address(RVA = "0x24312D0", Offset = "0x242FCD0", VA = "0x1824312D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BD9 token=0x6008BD9 RVA=0x24312D0");
        }

        [Token(Token = "0x6008BDA")]
        [Address(RVA = "0x2432BA0", Offset = "0x24315A0", VA = "0x182432BA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BDA token=0x6008BDA RVA=0x2432BA0");
        }
    }

    [Token(Token = "0x200159B")]
    [CompilerGenerated]
    private sealed class _003CTrimForOffset_003Ed__56
        : IEnumerable<SubtitleParams>,
            IEnumerable,
            IEnumerator<SubtitleParams>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x40082C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x40082C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private SubtitleParams _003C_003E2__current;

        [Token(Token = "0x40082C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x40082C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private IEnumerable<SubtitleParams> data;

        [Token(Token = "0x40082C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IEnumerable<SubtitleParams> _003C_003E3__data;

        [Token(Token = "0x40082C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private float offset;

        [Token(Token = "0x40082C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
        public float _003C_003E3__offset;

        [Token(Token = "0x40082C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private IEnumerator<SubtitleParams> _003C_003E7__wrap1;

        [Token(Token = "0x1700146B")]
        private SubtitleParams System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EAnimationSequencePlayer_002ESubtitleParams_003E_002ECurrent
        {
            [Token(Token = "0x6008BDF")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BDF token=0x6008BDF RVA=0x765DD0"); }
        }

        [Token(Token = "0x1700146C")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6008BE1")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BE1 token=0x6008BE1 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6008BDB")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CTrimForOffset_003Ed__56(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BDB token=0x6008BDB RVA=0x76B320");
        }

        [Token(Token = "0x6008BDC")]
        [Address(RVA = "0x2432C00", Offset = "0x2431600", VA = "0x182432C00", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BDC token=0x6008BDC RVA=0x2432C00");
        }

        [Token(Token = "0x6008BDD")]
        [Address(RVA = "0x2432CD0", Offset = "0x24316D0", VA = "0x182432CD0", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BDD token=0x6008BDD RVA=0x2432CD0");
        }

        [Token(Token = "0x6008BDE")]
        [Address(RVA = "0x2433030", Offset = "0x2431A30", VA = "0x182433030")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BDE token=0x6008BDE RVA=0x2433030");
        }

        [Token(Token = "0x6008BE0")]
        [Address(RVA = "0x2433090", Offset = "0x2431A90", VA = "0x182433090", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BE0 token=0x6008BE0 RVA=0x2433090");
        }

        [Token(Token = "0x6008BE2")]
        [Address(RVA = "0x24330D0", Offset = "0x2431AD0", VA = "0x1824330D0", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<SubtitleParams> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EAnimationSequencePlayer_002ESubtitleParams_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BE2 token=0x6008BE2 RVA=0x24330D0");
        }

        [Token(Token = "0x6008BE3")]
        [Address(RVA = "0x24330D0", Offset = "0x2431AD0", VA = "0x1824330D0", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BE3 token=0x6008BE3 RVA=0x24330D0");
        }
    }

    [Token(Token = "0x4008287")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private Dictionary<string, PlayableDirector> _directorsByScene;

    [Token(Token = "0x4008288")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private Dictionary<string, CutscenePlayableDirector> _cutscenePlayableDirectorByScene;

    [Token(Token = "0x4008289")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    private MapTimelinesBank _timelinesMapBank;

    [Token(Token = "0x400828A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private MapTimelineData _currentTimelineData;

    [Token(Token = "0x400828B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private CutsceneAudioConfigurator _cutsceneAudioConfigurator;

    [Token(Token = "0x400828C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x400828D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private bool _offlineMode;

    [Token(Token = "0x400828E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x91")]
    private bool _needStartTimeline;

    [Token(Token = "0x400828F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x94")]
    private float _timelineTimeStart;

    [Token(Token = "0x4008290")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private string _cutsceneId;

    [Token(Token = "0x4008291")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private int _cutsceneProcessId;

    [Token(Token = "0x4008292")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    private bool _clientOnlyCutscenePlay;

    [Token(Token = "0x4008293")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA5")]
    private bool _currentCutsceneClientOnly;

    [Token(Token = "0x4008294")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA6")]
    private bool _currentCutsceneViewerOnly;

    [Token(Token = "0x4008295")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA7")]
    private bool _skipUiActive;

    [Token(Token = "0x4008296")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private bool _skipIntentionSent;

    [Token(Token = "0x4008297")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA9")]
    private bool _playerStateLockedByCutscene;

    [Token(Token = "0x4008298")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAA")]
    private bool _cutsceneViewsHidden;

    [Token(Token = "0x4008299")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAB")]
    private bool _disposed;

    [Token(Token = "0x400829A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
    private int _showTimelineVersion;

    [Token(Token = "0x400829B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private GameWorld _lateUpdateGameWorld;

    [Token(Token = "0x400829C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private int _currentCutscenePlayersCount;

    [Token(Token = "0x400829D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xBC")]
    private int _waitFramesLeft;

    [Token(Token = "0x400829E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private CutsceneSkipUI _cutsceneSkipUI;

    [Token(Token = "0x400829F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private readonly Dictionary<GameObject, bool> _gameUIChildrenActiveStates;

    [Token(Token = "0x40082A0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private Dictionary<string, CutsceneBaseAction> _actions;

    [Token(Token = "0x40082A1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private List<int> _playersIDs;

    [Token(Token = "0x40082A2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private CancellationTokenSource _initializeCancellationTokenSource;

    [Token(Token = "0x40082A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private CutsceneScreen.CutsceneScreenController _cutsceneScreenController;

    [Token(Token = "0x40082A4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private float _syncTimeTriggerTime;

    [Token(Token = "0x40082A5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private List<TacticalComboVisualController> _myPlayerchangedTacticalLights;

    [Token(Token = "0x40082A6")]
    private const string SEATS_SHIP_MESSAGE_KEY = "FinalSeatsOnTheShip";

    [Token(Token = "0x40082A7")]
    private const float CUTSCENE_SKIP_BLACK_FADE_SPEED = 2f;

    [Token(Token = "0x40082A8")]
    private const float CUTSCENE_SKIP_BLACK_FADE_OUT_PAUSE = 0.05f;

    [Token(Token = "0x40082A9")]
    private const float CUTSCENE_SERVER_END_WAIT_MARGIN = 1f;

    [Token(Token = "0x1700146A")]
    public bool IsClientOnlyCutscenesPlay
    {
        [Token(Token = "0x6008B9E")]
        [Address(RVA = "0xA8CCF0", Offset = "0xA8B6F0", VA = "0x180A8CCF0")]
        get
        {
            // Reimplemented token=0x06008B9E nativeRVA=0xA8CCF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._clientOnlyCutscenePlay;
        }
        [Token(Token = "0x6008B9F")]
        [Address(RVA = "0xA8CD00", Offset = "0xA8B700", VA = "0x180A8CD00")]
        set
        {
            // Reimplemented token=0x06008B9F nativeRVA=0xA8CD00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._clientOnlyCutscenePlay = value;
        }
    }

    [Token(Token = "0x6008BA0")]
    [Address(RVA = "0x2427A90", Offset = "0x2426490", VA = "0x182427A90")]
    public CutscenesClientController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BA0 token=0x6008BA0 RVA=0x2427A90");
    }

    [Token(Token = "0x6008BA1")]
    [Address(RVA = "0x2428020", Offset = "0x2426A20", VA = "0x182428020")]
    public void RegisterCutSceneAction(CutsceneBaseAction action, bool isSignalAction = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BA1 token=0x6008BA1 RVA=0x2428020");
    }

    [Token(Token = "0x6008BA2")]
    [Address(RVA = "0x24280F0", Offset = "0x2426AF0", VA = "0x1824280F0")]
    public void RegisterPlayableDirector(string sceneId, PlayableDirector director)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BA2 token=0x6008BA2 RVA=0x24280F0");
    }

    [Token(Token = "0x6008BA3")]
    [Address(RVA = "0x24282B0", Offset = "0x2426CB0", VA = "0x1824282B0")]
    public void RegisterCutscenePlayableDirector(string sceneId, CutscenePlayableDirector director)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BA3 token=0x6008BA3 RVA=0x24282B0");
    }

    [Token(Token = "0x6008BA4")]
    [Address(RVA = "0x2428540", Offset = "0x2426F40", VA = "0x182428540")]
    private void OnUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BA4 token=0x6008BA4 RVA=0x2428540");
    }

    [Token(Token = "0x6008BA5")]
    [Address(RVA = "0x2428620", Offset = "0x2427020", VA = "0x182428620")]
    [AsyncStateMachine(typeof(_003CInit_003Ed__43))]
    private Task Init(CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BA5 token=0x6008BA5 RVA=0x2428620");
    }

    [Token(Token = "0x6008BA6")]
    [Address(RVA = "0x2428820", Offset = "0x2427220", VA = "0x182428820")]
    private void FindMapTimelinesBank()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BA6 token=0x6008BA6 RVA=0x2428820");
    }

    [Token(Token = "0x6008BA7")]
    [Address(RVA = "0x2428C20", Offset = "0x2427620", VA = "0x182428C20")]
    private void TimelineSignalHandler(string eventId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BA7 token=0x6008BA7 RVA=0x2428C20");
    }

    [Token(Token = "0x6008BA8")]
    [Address(RVA = "0x2428EC0", Offset = "0x24278C0", VA = "0x182428EC0")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BA8 token=0x6008BA8 RVA=0x2428EC0");
    }

    [Token(Token = "0x6008BA9")]
    [Address(RVA = "0x24296A0", Offset = "0x24280A0", VA = "0x1824296A0")]
    private void StartCutsceneGroupEventHandler(CutSceneStartEvent startCutsceneEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BA9 token=0x6008BA9 RVA=0x24296A0");
    }

    [Token(Token = "0x6008BAA")]
    [Address(RVA = "0x2429AB0", Offset = "0x24284B0", VA = "0x182429AB0")]
    private void ReconnectCutsceneEventHandler(CutSceneReconnectEvent reconnectCutsceneEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BAA token=0x6008BAA RVA=0x2429AB0");
    }

    [Token(Token = "0x6008BAB")]
    [Address(RVA = "0x2429D80", Offset = "0x2428780", VA = "0x182429D80")]
    private void OnFinalExitZoneInitEvent(FinalExitZoneInitEvent finalExitZoneEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BAB token=0x6008BAB RVA=0x2429D80");
    }

    [Token(Token = "0x6008BAC")]
    [Address(RVA = "0x2429E50", Offset = "0x2428850", VA = "0x182429E50")]
    private void OnSkipEvent(CutsceneSkipEventFromServer skipEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BAC token=0x6008BAC RVA=0x2429E50");
    }

    [Token(Token = "0x6008BAD")]
    [Address(RVA = "0x2429EA0", Offset = "0x24288A0", VA = "0x182429EA0")]
    private void StopCutsceneWithBlackFade(bool skip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BAD token=0x6008BAD RVA=0x2429EA0");
    }

    [Token(Token = "0x6008BAE")]
    [Address(RVA = "0x242A160", Offset = "0x2428B60", VA = "0x18242A160")]
    private void OnSyncCutsceneEvent(CorrectCutsceneTimerEvent syncEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BAE token=0x6008BAE RVA=0x242A160");
    }

    [Token(Token = "0x6008BAF")]
    [Address(RVA = "0x242A400", Offset = "0x2428E00", VA = "0x18242A400")]
    private void OnSkipIntentionEvent(CutsceneSkipIntentionEventFromServer skipIntentionEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BAF token=0x6008BAF RVA=0x242A400");
    }

    [Token(Token = "0x6008BB0")]
    [Address(RVA = "0x242A680", Offset = "0x2429080", VA = "0x18242A680")]
    private void TrySetGameUICanvasState(bool state)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BB0 token=0x6008BB0 RVA=0x242A680");
    }

    [Token(Token = "0x6008BB1")]
    [Address(RVA = "0x242AC80", Offset = "0x2429680", VA = "0x18242AC80")]
    [AsyncStateMachine(typeof(_003CStartShowTimeline_003Ed__55))]
    private Task StartShowTimeline(string timelineId, float initTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BB1 token=0x6008BB1 RVA=0x242AC80");
    }

    [Token(Token = "0x6008BB2")]
    [Address(RVA = "0x242AEC0", Offset = "0x24298C0", VA = "0x18242AEC0")]
    [IteratorStateMachine(typeof(_003CTrimForOffset_003Ed__56))]
    private IEnumerable<SubtitleParams> TrimForOffset(IEnumerable<SubtitleParams> data, float offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BB2 token=0x6008BB2 RVA=0x242AEC0");
    }

    [Token(Token = "0x6008BB3")]
    [Address(RVA = "0x242AF80", Offset = "0x2429980", VA = "0x18242AF80")]
    private void InitAction(string actionId, [Optional] List<int> playersId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BB3 token=0x6008BB3 RVA=0x242AF80");
    }

    [Token(Token = "0x6008BB4")]
    [Address(RVA = "0x242B160", Offset = "0x2429B60", VA = "0x18242B160")]
    private void DeinitAllActions()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BB4 token=0x6008BB4 RVA=0x242B160");
    }

    [Token(Token = "0x6008BB5")]
    [Address(RVA = "0x242B300", Offset = "0x2429D00", VA = "0x18242B300")]
    private void OnPlayableDirectorStopped(PlayableDirector director)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BB5 token=0x6008BB5 RVA=0x242B300");
    }

    [Token(Token = "0x6008BB6")]
    [Address(RVA = "0x242B310", Offset = "0x2429D10", VA = "0x18242B310")]
    private void StopCutscene(PlayableDirector director, bool skip = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BB6 token=0x6008BB6 RVA=0x242B310");
    }

    [Token(Token = "0x6008BB7")]
    [Address(RVA = "0x242BB00", Offset = "0x242A500", VA = "0x18242BB00")]
    private void ResetCurrentCutsceneState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BB7 token=0x6008BB7 RVA=0x242BB00");
    }

    [Token(Token = "0x6008BB8")]
    [Address(RVA = "0x242BBB0", Offset = "0x242A5B0", VA = "0x18242BBB0")]
    private void DeactivateTimelineObjects()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BB8 token=0x6008BB8 RVA=0x242BBB0");
    }

    [Token(Token = "0x6008BB9")]
    [Address(RVA = "0x242BDD0", Offset = "0x242A7D0", VA = "0x18242BDD0")]
    private bool CanShowCutsceneSkipUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BB9 token=0x6008BB9 RVA=0x242BDD0");
    }

    [Token(Token = "0x6008BBA")]
    [Address(RVA = "0x242BFB0", Offset = "0x242A9B0", VA = "0x18242BFB0")]
    private void ShowCutsceneSkipUI()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BBA token=0x6008BBA RVA=0x242BFB0");
    }

    [Token(Token = "0x6008BBB")]
    [Address(RVA = "0x242C360", Offset = "0x242AD60", VA = "0x18242C360")]
    private void HideCutsceneSkipUI(bool notifyServer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BBB token=0x6008BBB RVA=0x242C360");
    }

    [Token(Token = "0x6008BBC")]
    [Address(RVA = "0x242C730", Offset = "0x242B130", VA = "0x18242C730")]
    private void OnLocalSkipHoldCompleted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BBC token=0x6008BBC RVA=0x242C730");
    }

    [Token(Token = "0x6008BBD")]
    [Address(RVA = "0x242C740", Offset = "0x242B140", VA = "0x18242C740")]
    private void OnLocalSkipRequested()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BBD token=0x6008BBD RVA=0x242C740");
    }

    [Token(Token = "0x6008BBE")]
    [Address(RVA = "0x242C760", Offset = "0x242B160", VA = "0x18242C760")]
    private void SendSkipIntention(bool wantsToSkip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BBE token=0x6008BBE RVA=0x242C760");
    }

    [Token(Token = "0x6008BBF")]
    [Address(RVA = "0x242C890", Offset = "0x242B290", VA = "0x18242C890")]
    private void TimelineShowed(string timelineId, bool skip = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BBF token=0x6008BBF RVA=0x242C890");
    }

    [Token(Token = "0x6008BC0")]
    [Address(RVA = "0x242CD80", Offset = "0x242B780", VA = "0x18242CD80")]
    private void RestorePlayerStateAfterCutscene()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BC0 token=0x6008BC0 RVA=0x242CD80");
    }

    [Token(Token = "0x6008BC1")]
    [Address(RVA = "0x242CE60", Offset = "0x242B860", VA = "0x18242CE60")]
    private bool ShouldShowForSpectatingTarget(int[] playerIds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BC1 token=0x6008BC1 RVA=0x242CE60");
    }

    [Token(Token = "0x6008BC2")]
    [Address(RVA = "0x242CF80", Offset = "0x242B980", VA = "0x18242CF80")]
    private bool ShouldShowForSpectatingTarget(int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BC2 token=0x6008BC2 RVA=0x242CF80");
    }

    [Token(Token = "0x6008BC3")]
    [Address(RVA = "0x242D070", Offset = "0x242BA70", VA = "0x18242D070")]
    private ObservedPlayerView GetSpectatingTarget()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BC3 token=0x6008BC3 RVA=0x242D070");
    }

    [Token(Token = "0x6008BC4")]
    [Address(RVA = "0x242D4E0", Offset = "0x242BEE0", VA = "0x18242D4E0", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BC4 token=0x6008BC4 RVA=0x242D4E0");
    }

    [Token(Token = "0x6008BC5")]
    [Address(RVA = "0x242D8E0", Offset = "0x242C2E0", VA = "0x18242D8E0")]
    private void ReleaseActiveCutscene()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BC5 token=0x6008BC5 RVA=0x242D8E0");
    }

    [Token(Token = "0x6008BC6")]
    [Address(RVA = "0x242DEA0", Offset = "0x242C8A0", VA = "0x18242DEA0")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BC6 token=0x6008BC6 RVA=0x242DEA0");
    }

    [Token(Token = "0x6008BC7")]
    [Address(RVA = "0x242E260", Offset = "0x242CC60", VA = "0x18242E260")]
    private void DisableNoCutsceneObjectsViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BC7 token=0x6008BC7 RVA=0x242E260");
    }

    [Token(Token = "0x6008BC8")]
    [Address(RVA = "0x242EBB0", Offset = "0x242D5B0", VA = "0x18242EBB0")]
    private void EnableNoCutsceneObjectsViews()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BC8 token=0x6008BC8 RVA=0x242EBB0");
    }

    [Token(Token = "0x6008BC9")]
    [Address(RVA = "0x242F590", Offset = "0x242DF90", VA = "0x18242F590")]
    private void OnPlayerHandsControllerChanged(Player.AbstractHandsController oldHC, Player.AbstractHandsController newHC)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BC9 token=0x6008BC9 RVA=0x242F590");
    }

    [Token(Token = "0x6008BCA")]
    [Address(RVA = "0x242F9B0", Offset = "0x242E3B0", VA = "0x18242F9B0")]
    private void DisableRenderOnObject(GameObject gameObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BCA token=0x6008BCA RVA=0x242F9B0");
    }

    [Token(Token = "0x6008BCB")]
    [Address(RVA = "0x242FC10", Offset = "0x242E610", VA = "0x18242FC10")]
    private void ToggleMyLights(bool toggle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BCB token=0x6008BCB RVA=0x242FC10");
    }

    [Token(Token = "0x6008BCC")]
    [Address(RVA = "0x2430250", Offset = "0x242EC50", VA = "0x182430250")]
    private void EnableRenderOnObject(GameObject gameObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BCC token=0x6008BCC RVA=0x2430250");
    }

    [Token(Token = "0x6008BCD")]
    [Address(RVA = "0x24304B0", Offset = "0x242EEB0", VA = "0x1824304B0")]
    private void SetupSignalTracks(TimelineAsset timelineAsset, PlayableDirector director)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BCD token=0x6008BCD RVA=0x24304B0");
    }

    [Token(Token = "0x6008BCE")]
    [Address(RVA = "0x722760", Offset = "0x721160", VA = "0x180722760")]
    public void SetSubtitlesToCurrentTimelineData(string subtitleId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BCE token=0x6008BCE RVA=0x722760");
    }

    [Token(Token = "0x6008BCF")]
    [Address(RVA = "0x2430810", Offset = "0x242F210", VA = "0x182430810")]
    [CompilerGenerated]
    private bool _003CStartShowTimeline_003Eg__IsShowCancelled_007C55_0(ref _003C_003Ec__DisplayClass55_0 P_0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BCF token=0x6008BCF RVA=0x2430810");
    }

    [Token(Token = "0x6008BD0")]
    [Address(RVA = "0x2430820", Offset = "0x242F220", VA = "0x182430820")]
    [CompilerGenerated]
    private bool _003CStartShowTimeline_003Eg__IsAnyPlaying_007C55_1(ref _003C_003Ec__DisplayClass55_0 P_0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008BD0 token=0x6008BD0 RVA=0x2430820");
    }
}

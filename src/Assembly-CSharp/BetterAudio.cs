// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Audio;
using Audio.AudioCulling;
using Audio.BackendSettings;
using Audio.Data;
using Audio.Effects;
using EFT;
using EFT.ActiveHeadphones;
using EFT.GlobalEvents.AudioEvents;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.ItemGameSounds;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Audio;

[Token(Token = "0x2000ACD")]
public sealed class BetterAudio : MonoBehaviourSingleton<BetterAudio>
{
    [Token(Token = "0x2000ACE")]
    public enum AudioSourceGroupType
    {
        [Token(Token = "0x4004164")]
        None = -1,

        [Token(Token = "0x4004165")]
        Gunshots,

        [Token(Token = "0x4004166")]
        Weaponry,

        [Token(Token = "0x4004167")]
        Impacts,

        [Token(Token = "0x4004168")]
        Character,

        [Token(Token = "0x4004169")]
        Environment,

        [Token(Token = "0x400416A")]
        Collisions,

        [Token(Token = "0x400416B")]
        Speech,

        [Token(Token = "0x400416C")]
        Distant,

        [Token(Token = "0x400416D")]
        NonspatialBypass,

        [Token(Token = "0x400416E")]
        Nonspatial,

        [Token(Token = "0x400416F")]
        Voip,

        [Token(Token = "0x4004170")]
        Grenades,

        [Token(Token = "0x4004171")]
        Windows,

        [Token(Token = "0x4004172")]
        VehicleInSpeech,

        [Token(Token = "0x4004173")]
        Lamp,

        [Token(Token = "0x4004174")]
        InteractiveObjects,

        [Token(Token = "0x4004175")]
        OutEnvironment,

        [Token(Token = "0x4004176")]
        PropagatedExclusive,

        [Token(Token = "0x4004177")]
        LightOcclusion,

        [Token(Token = "0x4004178")]
        NonSpatialReverbBypass,

        [Token(Token = "0x4004179")]
        ItemDrop,

        [Token(Token = "0x400417A")]
        NonSpatialReverb,

        [Token(Token = "0x400417B")]
        GrenadeEmission,
    }

    [Token(Token = "0x2000ACF")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass191_0
    {
        [Token(Token = "0x400417C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public BetterAudio _003C_003E4__this;

        [Token(Token = "0x400417D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string mixerKey;

        [Token(Token = "0x6004C3F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass191_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C3F token=0x6004C3F RVA=0x6C2000");
        }

        [Token(Token = "0x6004C40")]
        [Address(RVA = "0x1E2B3D0", Offset = "0x1E29DD0", VA = "0x181E2B3D0")]
        internal float _003CFadeMixerVolume_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C40 token=0x6004C40 RVA=0x1E2B3D0");
        }

        [Token(Token = "0x6004C41")]
        [Address(RVA = "0x1E2B420", Offset = "0x1E29E20", VA = "0x181E2B420")]
        internal void _003CFadeMixerVolume_003Eb__1(float x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C41 token=0x6004C41 RVA=0x1E2B420");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000AD0")]
    [CompilerGenerated]
    private struct _003CLoadObjectAsync_003Ed__127<T> : IAsyncStateMachine
        where T : UnityEngine.Object
    {
        [Token(Token = "0x400417E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400417F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder<T> _003C_003Et__builder;

        [Token(Token = "0x4004180")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string path;

        [Token(Token = "0x4004181")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public CancellationTokenSource tokenSource;

        [Token(Token = "0x4004182")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private AudioLogger _003Clogger_003E5__2;

        [Token(Token = "0x4004183")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private ResourceRequest _003CloadOperation_003E5__3;

        [Token(Token = "0x4004184")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6004C42")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C42 token=0x6004C42 RVA=unavailable");
        }

        [Token(Token = "0x6004C43")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C43 token=0x6004C43 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000AD1")]
    [CompilerGenerated]
    private struct _003CPreload_003Ed__125 : IAsyncStateMachine
    {
        [Token(Token = "0x4004185")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4004186")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncVoidMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4004187")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BetterAudio _003C_003E4__this;

        [Token(Token = "0x4004188")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x6004C44")]
        [Address(RVA = "0x1E2B520", Offset = "0x1E29F20", VA = "0x181E2B520", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C44 token=0x6004C44 RVA=0x1E2B520");
        }

        [Token(Token = "0x6004C45")]
        [Address(RVA = "0x9C8840", Offset = "0x9C7240", VA = "0x1809C8840", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C45 token=0x6004C45 RVA=0x9C8840");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000AD2")]
    [CompilerGenerated]
    private struct _003CPreloadCoroutine_003Ed__126 : IAsyncStateMachine
    {
        [Token(Token = "0x4004189")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400418A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400418B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public BetterAudio _003C_003E4__this;

        [Token(Token = "0x400418C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private AudioLogger _003Clogger_003E5__2;

        [Token(Token = "0x400418D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<AudioMixer> _003C_003Eu__1;

        [Token(Token = "0x400418E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<GameObject> _003C_003Eu__2;

        [Token(Token = "0x6004C46")]
        [Address(RVA = "0x1E2B760", Offset = "0x1E2A160", VA = "0x181E2B760", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C46 token=0x6004C46 RVA=0x1E2B760");
        }

        [Token(Token = "0x6004C47")]
        [Address(RVA = "0x1E2D400", Offset = "0x1E2BE00", VA = "0x181E2D400", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C47 token=0x6004C47 RVA=0x1E2D400");
        }
    }

    [Token(Token = "0x400410F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public static bool IsInHideout;

    [Token(Token = "0x4004110")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1")]
    [CompilerGenerated]
    private static bool IsQuitting__BackingField;

    [Token(Token = "0x4004111")]
    public const float FROM_OUT_TO_IN_TRANSITION_TIME = 0.1f;

    [Token(Token = "0x4004112")]
    public const float FROM_IN_TO_OUT_TRANSITION_TIME = 0.5f;

    [Token(Token = "0x4004113")]
    public const float SOUND_SPEED = 340f;

    [Token(Token = "0x4004114")]
    public const float MIN_RELEASE_TIME = 1f;

    [Token(Token = "0x4004115")]
    public const float MIN_FADE_TIME = 1f;

    [Token(Token = "0x4004116")]
    private const string MIXER_TWEEN_ID_PREFIX = "MixerFade_";

    [Token(Token = "0x4004117")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public WeaponSounds MiscCollisionSounds;

    [Token(Token = "0x4004118")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public ItemDropSounds ItemDropSounds;

    [Token(Token = "0x4004119")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private SkillManager.FloatBuff _protagonistBuff;

    [Token(Token = "0x400411A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action m_ProtagonistHearingChanged;

    [Token(Token = "0x400411B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private Skill _hearingSkill;

    [Token(Token = "0x400411C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private float _gunsVolume;

    [Token(Token = "0x400411D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private GameObject _audioSourcePrefab;

    [Token(Token = "0x400411E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private GameObject _audioSourceBypassPrefab;

    [Token(Token = "0x400411F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private GameObject _audioSourceSpatialBuiltinEQPrefab;

    [Token(Token = "0x4004120")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private GameObject _audioSourceSpatialBuiltinEQReverbPrefab;

    [Token(Token = "0x4004121")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private GameObject _audioSourceSuperPrefab;

    [Token(Token = "0x4004122")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private GameObject _audioSourceSuperSpatialBuiltinEQPrefab;

    [Token(Token = "0x4004123")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private GameObject _audioSourceSuperSpatialBuiltinEQReverbPrefab;

    [Token(Token = "0x4004124")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private GameObject _audioSourceSuperCustomSpatialBuiltinEQReverbPrefab;

    [Token(Token = "0x4004125")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private GameObject _audioSourceNonSpatialReverbPrefab;

    [Token(Token = "0x4004126")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private readonly TimeQueue _audioSourceQueue;

    [Token(Token = "0x4004127")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    public ISourceGroup[] SourceGroups;

    [Token(Token = "0x4004128")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    public AudioMixer Master;

    [Token(Token = "0x4004129")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    public AudioMixerSnapshot[] Snapshots;

    [Token(Token = "0x400412A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    public AudioMixerGroup MasterMixerGroup;

    [Token(Token = "0x400412B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    public AudioMixerGroup GunshotOccludedMixerGroup;

    [Token(Token = "0x400412C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    public AudioMixerGroup SimpleOccludedMixerGroup;

    [Token(Token = "0x400412D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    public AudioMixerGroup MutedGroup;

    [Token(Token = "0x400412E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    public AudioMixerGroup UpperOccluded;

    [Token(Token = "0x400412F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    public AudioMixerGroup LowerOccluded;

    [Token(Token = "0x4004130")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    public AudioMixerGroup GunshotMixerGroup;

    [Token(Token = "0x4004131")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    public AudioMixerGroup GunsInstrumentalMixer;

    [Token(Token = "0x4004132")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    public AudioMixerGroup ImpactsMixerGroup;

    [Token(Token = "0x4004133")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    public AudioMixerGroup VeryStandartMixerGroup;

    [Token(Token = "0x4004134")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    public AudioMixerGroup SelfSpeechReverb;

    [Token(Token = "0x4004135")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    public AudioMixerGroup OutEnvironment;

    [Token(Token = "0x4004136")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    public AudioMixerGroup VoipMixer;

    [Token(Token = "0x4004137")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    public AudioMixerGroup BypassMixer;

    [Token(Token = "0x4004138")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    public AudioMixerGroup VehicleInSpeechMixer;

    [Token(Token = "0x4004139")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    public AudioMixerGroup AmbientInMixer;

    [Token(Token = "0x400413A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x138")]
    public AudioMixerGroup AmbientInRoomToneMixer;

    [Token(Token = "0x400413B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x140")]
    public AudioMixerGroup AmbientOutMixer;

    [Token(Token = "0x400413C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x148")]
    public AudioMixerGroup CommonAmbientInEffectsMixer;

    [Token(Token = "0x400413D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x150")]
    public AudioMixerGroup CommonAmbientOutEffectsMixer;

    [Token(Token = "0x400413E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x158")]
    public AudioMixerGroup CommonAmbientEffectsMixer;

    [Token(Token = "0x400413F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x160")]
    public AudioMixerGroup ClientPlayerMixerGroup;

    [Token(Token = "0x4004140")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x168")]
    public AudioMixerGroup ClientPlayerMovementMixer;

    [Token(Token = "0x4004141")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x170")]
    public AudioMixerGroup ClientPlayerSpeechMixer;

    [Token(Token = "0x4004142")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x178")]
    public AudioMixerGroup ObservedPlayerMovementMixer;

    [Token(Token = "0x4004143")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x180")]
    public AudioMixerGroup ObservedPlayerSpeechMixer;

    [Token(Token = "0x4004144")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x188")]
    public AudioMixerGroup EnvNatureSoundsGroup;

    [Token(Token = "0x4004145")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x190")]
    public AudioMixerGroup EnvTechnicalSoundsGroup;

    [Token(Token = "0x4004146")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x198")]
    public AudioMixerGroup VehicleInMixer;

    [Token(Token = "0x4004147")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A0")]
    public AudioMixerGroup VehicleOutMixer;

    [Token(Token = "0x4004148")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1A8")]
    public AudioMixerGroup WorldMixer;

    [Token(Token = "0x4004149")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B0")]
    public AudioMixerGroup AmbientFirefightMixer;

    [Token(Token = "0x400414A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1B8")]
    public AudioMixerGroup GunshotsVehicleInMixer;

    [Token(Token = "0x400414B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C0")]
    private float _nextPitchUpdate;

    [Token(Token = "0x400414C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C4")]
    public int OcclusionMask;

    [Token(Token = "0x400414D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C8")]
    private CancellationTokenSource _cancellationTokenSource;

    [Token(Token = "0x400414E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D0")]
    private readonly List<BetterAudioQueue> _audioQueues;

    [Token(Token = "0x400414F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1D8")]
    private readonly PoolWithoutAlloc<SuperBetterAudioQueue> _superQueuesPool;

    [Token(Token = "0x4004150")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private static readonly Dictionary<AudioSourceGroupType, AudioGroupPreset> _groupPresets;

    [Token(Token = "0x4004151")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E0")]
    private Action _skillLevelSubscription;

    [Token(Token = "0x4004152")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1E8")]
    private RaycastHit _lastHit;

    [Token(Token = "0x4004153")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x218")]
    private ActiveHeadphonesController _headphonesController;

    [Token(Token = "0x4004154")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x220")]
    private GagSoundLimiter _gagSoundLimiter;

    [Token(Token = "0x4004155")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x228")]
    private MetaXRPluginErrorChecker _errorChecker;

    [Token(Token = "0x4004156")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x230")]
    private readonly StandaloneSourceRegistry _standaloneSources;

    [Token(Token = "0x4004157")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x238")]
    private Action _unsubOnDestroy;

    [Token(Token = "0x4004158")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x240")]
    private readonly AudioPoolBudgetScheduler _poolScheduler;

    [Token(Token = "0x4004159")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x248")]
    private BetterAudioSettings.PoolSettings _poolSettings;

    [Token(Token = "0x400415A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x250")]
    private bool _isInitialized;

    [Token(Token = "0x400415B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x258")]
    private BetterSourceCulling _betterSourceCulling;

    [Token(Token = "0x400415C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x260")]
    private ClientAudioSettings.MixerExposedParameters _masterMixerSettings;

    [Token(Token = "0x400415D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x268")]
    [CompilerGenerated]
    private AudioMixerDataContainer AudioMixerData__BackingField;

    [Token(Token = "0x400415E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x270")]
    [CompilerGenerated]
    private HearingEffectsController HearingEffectsController__BackingField;

    [Token(Token = "0x400415F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x278")]
    [CompilerGenerated]
    private Player ListenerPlayer__BackingField;

    [Token(Token = "0x4004160")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x280")]
    [CompilerGenerated]
    private Transform ListenerTransform__BackingField;

    [Token(Token = "0x4004161")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x288")]
    [CompilerGenerated]
    private IBetterSourceUpdater UpdateSystem__BackingField;

    [Token(Token = "0x4004162")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x290")]
    [CompilerGenerated]
    private IAudioGroupResourceMonitor ResourceMonitor__BackingField;

    [Token(Token = "0x17000BDB")]
    public static bool IsQuitting
    {
        [Token(Token = "0x6004BD8")]
        [Address(RVA = "0x1E1F840", Offset = "0x1E1E240", VA = "0x181E1F840")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BD8 token=0x6004BD8 RVA=0x1E1F840"); }
        [Token(Token = "0x6004BD9")]
        [Address(RVA = "0x1E1F8A0", Offset = "0x1E1E2A0", VA = "0x181E1F8A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BD9 token=0x6004BD9 RVA=0x1E1F8A0"); }
    }

    [Token(Token = "0x17000BDC")]
    public float ProtagonistHearing
    {
        [Token(Token = "0x6004BDA")]
        [Address(RVA = "0x1E1F900", Offset = "0x1E1E300", VA = "0x181E1F900")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BDA token=0x6004BDA RVA=0x1E1F900"); }
    }

    [Token(Token = "0x17000BDD")]
    public AudioMixerDataContainer AudioMixerData
    {
        [Token(Token = "0x6004BDD")]
        [Address(RVA = "0x80A460", Offset = "0x808E60", VA = "0x18080A460")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004BDD nativeRVA=0x80A460.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.AudioMixerData__BackingField;
        }
        [Token(Token = "0x6004BDE")]
        [Address(RVA = "0x80A470", Offset = "0x808E70", VA = "0x18080A470")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BDE token=0x6004BDE RVA=0x80A470"); }
    }

    [Token(Token = "0x17000BDE")]
    public HearingEffectsController HearingEffectsController
    {
        [Token(Token = "0x6004BDF")]
        [Address(RVA = "0x80A4D0", Offset = "0x808ED0", VA = "0x18080A4D0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004BDF nativeRVA=0x80A4D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HearingEffectsController__BackingField;
        }
        [Token(Token = "0x6004BE0")]
        [Address(RVA = "0x80A4E0", Offset = "0x808EE0", VA = "0x18080A4E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BE0 token=0x6004BE0 RVA=0x80A4E0"); }
    }

    [Token(Token = "0x17000BDF")]
    public Player ListenerPlayer
    {
        [Token(Token = "0x6004BE1")]
        [Address(RVA = "0x80A540", Offset = "0x808F40", VA = "0x18080A540")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004BE1 nativeRVA=0x80A540.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ListenerPlayer__BackingField;
        }
        [Token(Token = "0x6004BE2")]
        [Address(RVA = "0x80A550", Offset = "0x808F50", VA = "0x18080A550")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BE2 token=0x6004BE2 RVA=0x80A550"); }
    }

    [Token(Token = "0x17000BE0")]
    public Transform ListenerTransform
    {
        [Token(Token = "0x6004BE3")]
        [Address(RVA = "0x80A5B0", Offset = "0x808FB0", VA = "0x18080A5B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004BE3 nativeRVA=0x80A5B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ListenerTransform__BackingField;
        }
        [Token(Token = "0x6004BE4")]
        [Address(RVA = "0x80A5C0", Offset = "0x808FC0", VA = "0x18080A5C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BE4 token=0x6004BE4 RVA=0x80A5C0"); }
    }

    [Token(Token = "0x17000BE1")]
    public HeadphonesApplyContext CurrentHeadphonesApplyContext
    {
        [Token(Token = "0x6004BE5")]
        [Address(RVA = "0x1E1FB00", Offset = "0x1E1E500", VA = "0x181E1FB00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BE5 token=0x6004BE5 RVA=0x1E1FB00"); }
    }

    [Token(Token = "0x17000BE2")]
    public HeadphonesTemplate CurrentHeadphonesTemplate
    {
        [Token(Token = "0x6004BE6")]
        [Address(RVA = "0x1E1FB30", Offset = "0x1E1E530", VA = "0x181E1FB30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BE6 token=0x6004BE6 RVA=0x1E1FB30"); }
    }

    [Token(Token = "0x17000BE3")]
    public IBetterSourceUpdater UpdateSystem
    {
        [Token(Token = "0x6004BE7")]
        [Address(RVA = "0x80A620", Offset = "0x809020", VA = "0x18080A620")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004BE7 nativeRVA=0x80A620.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.UpdateSystem__BackingField;
        }
        [Token(Token = "0x6004BE8")]
        [Address(RVA = "0x80A630", Offset = "0x809030", VA = "0x18080A630")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BE8 token=0x6004BE8 RVA=0x80A630"); }
    }

    [Token(Token = "0x17000BE4")]
    public IAudioGroupResourceMonitor ResourceMonitor
    {
        [Token(Token = "0x6004BE9")]
        [Address(RVA = "0x80A690", Offset = "0x809090", VA = "0x18080A690")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004BE9 nativeRVA=0x80A690.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ResourceMonitor__BackingField;
        }
        [Token(Token = "0x6004BEA")]
        [Address(RVA = "0x80A6A0", Offset = "0x8090A0", VA = "0x18080A6A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BEA token=0x6004BEA RVA=0x80A6A0"); }
    }

    [Token(Token = "0x17000BE5")]
    public float StopFadeSeconds
    {
        [Token(Token = "0x6004BEB")]
        [Address(RVA = "0x1E1FBA0", Offset = "0x1E1E5A0", VA = "0x181E1FBA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BEB token=0x6004BEB RVA=0x1E1FBA0"); }
    }

    [Token(Token = "0x140000DE")]
    public event Action ProtagonistHearingChanged
    {
        [Token(Token = "0x6004BDB")]
        [Address(RVA = "0x1E1F920", Offset = "0x1E1E320", VA = "0x181E1F920")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BDB token=0x6004BDB RVA=0x1E1F920"); }
        [Token(Token = "0x6004BDC")]
        [Address(RVA = "0x1E1FA10", Offset = "0x1E1E410", VA = "0x181E1FA10")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BDC token=0x6004BDC RVA=0x1E1FA10"); }
    }

    [Token(Token = "0x6004BD4")]
    [Address(RVA = "0x1E1F590", Offset = "0x1E1DF90", VA = "0x181E1F590")]
    public void ApplyHeadphonesTemplate(HeadphonesApplyContext context, bool doFade = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BD4 token=0x6004BD4 RVA=0x1E1F590");
    }

    [Token(Token = "0x6004BD5")]
    [Address(RVA = "0x1E1F620", Offset = "0x1E1E020", VA = "0x181E1F620")]
    public void ApplyHeadphonesTemplate(HeadphonesTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BD5 token=0x6004BD5 RVA=0x1E1F620");
    }

    [Token(Token = "0x6004BD6")]
    [Address(RVA = "0x1E1F760", Offset = "0x1E1E160", VA = "0x181E1F760")]
    public void ApplyCurrentHeadphonesTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BD6 token=0x6004BD6 RVA=0x1E1F760");
    }

    [Token(Token = "0x6004BD7")]
    [Address(RVA = "0x1E1F7F0", Offset = "0x1E1E1F0", VA = "0x181E1F7F0")]
    public void EnabledHeadphones(bool enabled, bool doFade = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BD7 token=0x6004BD7 RVA=0x1E1F7F0");
    }

    [Token(Token = "0x6004BEC")]
    [Address(RVA = "0x1E1FBC0", Offset = "0x1E1E5C0", VA = "0x181E1FBC0")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BEC token=0x6004BEC RVA=0x1E1FBC0");
    }

    [Token(Token = "0x6004BED")]
    [Address(RVA = "0x1E1FDA0", Offset = "0x1E1E7A0", VA = "0x181E1FDA0")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BED token=0x6004BED RVA=0x1E1FDA0");
    }

    [Token(Token = "0x6004BEE")]
    [Address(RVA = "0x1E1FF60", Offset = "0x1E1E960", VA = "0x181E1FF60")]
    public void EnqueueStop(PooledBetterSourceHandle agent, uint generation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BEE token=0x6004BEE RVA=0x1E1FF60");
    }

    [Token(Token = "0x6004BEF")]
    [Address(RVA = "0x1E200F0", Offset = "0x1E1EAF0", VA = "0x181E200F0", Slot = "5")]
    public override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BEF token=0x6004BEF RVA=0x1E200F0");
    }

    [Token(Token = "0x6004BF0")]
    [Address(RVA = "0x1E201A0", Offset = "0x1E1EBA0", VA = "0x181E201A0")]
    public void OnApplicationQuit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BF0 token=0x6004BF0 RVA=0x1E201A0");
    }

    [Token(Token = "0x6004BF1")]
    [Address(RVA = "0x1E20240", Offset = "0x1E1EC40", VA = "0x181E20240")]
    [AsyncStateMachine(typeof(_003CPreload_003Ed__125))]
    public void Preload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BF1 token=0x6004BF1 RVA=0x1E20240");
    }

    [Token(Token = "0x6004BF2")]
    [Address(RVA = "0x1E20400", Offset = "0x1E1EE00", VA = "0x181E20400")]
    [AsyncStateMachine(typeof(_003CPreloadCoroutine_003Ed__126))]
    public Task PreloadCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BF2 token=0x6004BF2 RVA=0x1E20400");
    }

    [Token(Token = "0x6004BF3")]
    [AsyncStateMachine(typeof(_003CLoadObjectAsync_003Ed__127<>))]
    private Task<T> LoadObjectAsync<T>(string path, CancellationTokenSource tokenSource)
        where T : UnityEngine.Object
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BF3 token=0x6004BF3 RVA=unavailable");
    }

    [Token(Token = "0x6004BF4")]
    [Address(RVA = "0x1E205B0", Offset = "0x1E1EFB0", VA = "0x181E205B0")]
    public void ResetWorldMixerValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BF4 token=0x6004BF4 RVA=0x1E205B0");
    }

    [Token(Token = "0x6004BF5")]
    [Address(RVA = "0x1E20950", Offset = "0x1E1F350", VA = "0x181E20950")]
    public void ApplySpatialSettingsFromBackend(ClientAudioOcclusionSettings audioOcclusionSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BF5 token=0x6004BF5 RVA=0x1E20950");
    }

    [Token(Token = "0x6004BF6")]
    [Address(RVA = "0x1E20D60", Offset = "0x1E1F760", VA = "0x181E20D60")]
    private void InitBetterSourceCulling()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BF6 token=0x6004BF6 RVA=0x1E20D60");
    }

    [Token(Token = "0x6004BF7")]
    [Address(RVA = "0x1E20EE0", Offset = "0x1E1F8E0", VA = "0x181E20EE0")]
    private void InitHeadphonesSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BF7 token=0x6004BF7 RVA=0x1E20EE0");
    }

    [Token(Token = "0x6004BF8")]
    [Address(RVA = "0x1E21450", Offset = "0x1E1FE50", VA = "0x181E21450")]
    private void AmbientSystemInitHandler(AmbientAudioSystemInitializedEvent initializedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BF8 token=0x6004BF8 RVA=0x1E21450");
    }

    [Token(Token = "0x6004BF9")]
    [Address(RVA = "0x1E215E0", Offset = "0x1E1FFE0", VA = "0x181E215E0")]
    private void CreateSoundManagers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BF9 token=0x6004BF9 RVA=0x1E215E0");
    }

    [Token(Token = "0x6004BFA")]
    [Address(RVA = "0x1E216A0", Offset = "0x1E200A0", VA = "0x181E216A0")]
    public void ResetMasterValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BFA token=0x6004BFA RVA=0x1E216A0");
    }

    [Token(Token = "0x6004BFB")]
    [Address(RVA = "0x1E21A70", Offset = "0x1E20470", VA = "0x181E21A70")]
    public void ApplyAcousticsFallbackSends()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BFB token=0x6004BFB RVA=0x1E21A70");
    }

    [Token(Token = "0x6004BFC")]
    [Address(RVA = "0x1E21B80", Offset = "0x1E20580", VA = "0x181E21B80")]
    private void FindAudioMixers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BFC token=0x6004BFC RVA=0x1E21B80");
    }

    [Token(Token = "0x6004BFD")]
    [Address(RVA = "0x1E22C50", Offset = "0x1E21650", VA = "0x181E22C50")]
    private void InitializeSourceGroupsByType()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BFD token=0x6004BFD RVA=0x1E22C50");
    }

    [Token(Token = "0x6004BFE")]
    [Address(RVA = "0x1E23BF0", Offset = "0x1E225F0", VA = "0x181E23BF0")]
    private static AudioGroupPreset LoadGroupPreset(string groupName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BFE token=0x6004BFE RVA=0x1E23BF0");
    }

    [Token(Token = "0x6004BFF")]
    private ISourceGroup InstSourceGroup<T>(
        AudioMixerGroup mixerGroup,
        GameObject sourcePrefab,
        AudioGroupPreset preset,
        bool spatialize = true
    )
        where T : BetterSource
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004BFF token=0x6004BFF RVA=unavailable");
    }

    [Token(Token = "0x6004C00")]
    [Address(RVA = "0x1E24060", Offset = "0x1E22A60", VA = "0x181E24060")]
    public AudioMixerGroup FindMixerGroup(string groupName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C00 token=0x6004C00 RVA=0x1E24060");
    }

    [Token(Token = "0x6004C01")]
    [Address(RVA = "0x1E240D0", Offset = "0x1E22AD0", VA = "0x181E240D0")]
    public void LoadSoundBundles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C01 token=0x6004C01 RVA=0x1E240D0");
    }

    [Token(Token = "0x6004C02")]
    [Address(RVA = "0x1E24280", Offset = "0x1E22C80", VA = "0x181E24280")]
    public void SetProtagonist(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C02 token=0x6004C02 RVA=0x1E24280");
    }

    [Token(Token = "0x6004C03")]
    [Address(RVA = "0x1E24680", Offset = "0x1E23080", VA = "0x181E24680")]
    public void UnsubscribeProtagonist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C03 token=0x6004C03 RVA=0x1E24680");
    }

    [Token(Token = "0x6004C04")]
    [Address(RVA = "0xC9E640", Offset = "0xC9D040", VA = "0x180C9E640")]
    public void InvokeProtagonistAction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C04 token=0x6004C04 RVA=0xC9E640");
    }

    [Token(Token = "0x6004C05")]
    [Address(RVA = "0x1E248B0", Offset = "0x1E232B0", VA = "0x181E248B0")]
    public void TransitToEnvironment(EnvironmentType environment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C05 token=0x6004C05 RVA=0x1E248B0");
    }

    [Token(Token = "0x6004C06")]
    [Address(RVA = "0x1E24960", Offset = "0x1E23360", VA = "0x181E24960")]
    public void TransitToEnvironment(EnvironmentType environment, float transitionTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C06 token=0x6004C06 RVA=0x1E24960");
    }

    [Token(Token = "0x6004C07")]
    [Address(RVA = "0x1E24A00", Offset = "0x1E23400", VA = "0x181E24A00")]
    private void SetEnvironmentReverbLevel(EnvironmentType environment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C07 token=0x6004C07 RVA=0x1E24A00");
    }

    [Token(Token = "0x6004C08")]
    [Address(RVA = "0x1E24AA0", Offset = "0x1E234A0", VA = "0x181E24AA0")]
    public void RegisterVolume(BetterPropagationVolume volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C08 token=0x6004C08 RVA=0x1E24AA0");
    }

    [Token(Token = "0x6004C09")]
    [Address(RVA = "0x1E24B70", Offset = "0x1E23570", VA = "0x181E24B70")]
    public void RemoveVolume(BetterPropagationVolume volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C09 token=0x6004C09 RVA=0x1E24B70");
    }

    [Token(Token = "0x6004C0A")]
    [Address(RVA = "0x1E24C50", Offset = "0x1E23650", VA = "0x181E24C50")]
    public bool IsSourcesInDifferentVolume(Vector3 firstSourcePos, Vector3 secondSourcePos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C0A token=0x6004C0A RVA=0x1E24C50");
    }

    [Token(Token = "0x6004C0B")]
    [Address(RVA = "0x1E24DA0", Offset = "0x1E237A0", VA = "0x181E24DA0")]
    public SpatialAudioBuilder Play(AudioClip clip, int rolloff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C0B token=0x6004C0B RVA=0x1E24DA0");
    }

    [Token(Token = "0x6004C0C")]
    [Address(RVA = "0x1E24E00", Offset = "0x1E23800", VA = "0x181E24E00")]
    public SpatialAudioBuilder Play(SoundBank soundBank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C0C token=0x6004C0C RVA=0x1E24E00");
    }

    [Token(Token = "0x6004C0D")]
    [Address(RVA = "0x1E24E50", Offset = "0x1E23850", VA = "0x181E24E50")]
    public SpatialAudioBuilder Play(IAudioClipContainer clipContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C0D token=0x6004C0D RVA=0x1E24E50");
    }

    [Token(Token = "0x6004C0E")]
    [Address(RVA = "0x1E24F10", Offset = "0x1E23910", VA = "0x181E24F10")]
    public NonspatialAudioBuilder PlayNonspatial(AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C0E token=0x6004C0E RVA=0x1E24F10");
    }

    [Token(Token = "0x6004C0F")]
    [Address(RVA = "0x1E24F40", Offset = "0x1E23940", VA = "0x181E24F40")]
    public BetterSource PlayNonspatial(
        AudioClip clip,
        AudioSourceGroupType sourceGroup,
        [Optional] [DefaultParameterValue(0f)] float panStereo,
        [Optional] [DefaultParameterValue(1f)] float volume,
        [Optional] AudioMixerGroup forcedGroup,
        bool reverbEnabled = true,
        bool loop = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C0F token=0x6004C0F RVA=0x1E24F40");
    }

    [Token(Token = "0x6004C10")]
    [Address(RVA = "0x1E253A0", Offset = "0x1E23DA0", VA = "0x181E253A0")]
    public BetterSource PlayAtPointForPlayer(
        IPlayer player,
        Vector3 position,
        AudioClip clip,
        AudioSourceGroupType sourceGroup,
        int rolloff,
        in PlayOptions options
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C10 token=0x6004C10 RVA=0x1E253A0");
    }

    [Token(Token = "0x6004C11")]
    [Address(RVA = "0x1E257B0", Offset = "0x1E241B0", VA = "0x181E257B0")]
    public BetterSource PlayAtPointForPlayer(IPlayer player, Vector3 position, SoundBank bank, in PlayOptions options)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C11 token=0x6004C11 RVA=0x1E257B0");
    }

    [Token(Token = "0x6004C12")]
    [Address(RVA = "0x1E25A70", Offset = "0x1E24470", VA = "0x181E25A70")]
    public BetterSource PlayAtPointForGameObject(
        GameObject sourceObject,
        Vector3 position,
        AudioClip clip,
        AudioSourceGroupType sourceGroup,
        int rolloff,
        in PlayOptions options
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C12 token=0x6004C12 RVA=0x1E25A70");
    }

    [Token(Token = "0x6004C13")]
    [Address(RVA = "0x1E25D20", Offset = "0x1E24720", VA = "0x181E25D20")]
    public BetterSource PlayAtPoint(
        Vector3 position,
        AudioClip clip,
        AudioSourceGroupType sourceGroup,
        int rolloff,
        in PlayOptions options,
        float precomputedSqrDistanceToListener = -1f
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C13 token=0x6004C13 RVA=0x1E25D20");
    }

    [Token(Token = "0x6004C14")]
    [Address(RVA = "0x1E260A0", Offset = "0x1E24AA0", VA = "0x181E260A0")]
    public BetterSource PlayAtPoint(Vector3 position, SoundBank bank, in PlayOptions options)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C14 token=0x6004C14 RVA=0x1E260A0");
    }

    [Token(Token = "0x6004C15")]
    [Address(RVA = "0x1E26190", Offset = "0x1E24B90", VA = "0x181E26190")]
    private BetterSource TryPlayAtPointBankCore(
        Vector3 position,
        SoundBank bank,
        float sqrDistanceToListener,
        in PlayOptions options,
        float scheduleDelay,
        float precomputedLinearDistance,
        bool useSqrForPriorityWhenScheduled
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C15 token=0x6004C15 RVA=0x1E26190");
    }

    [Token(Token = "0x6004C16")]
    [Address(RVA = "0x1E26860", Offset = "0x1E25260", VA = "0x181E26860")]
    public BetterSource PlayAtPointWithPhysicalDelay(Vector3 position, SoundBank bank, in PlayOptions options)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C16 token=0x6004C16 RVA=0x1E26860");
    }

    [Token(Token = "0x6004C17")]
    [Address(RVA = "0x1E26990", Offset = "0x1E25390", VA = "0x181E26990")]
    public BetterSource PlayAtPointDelayed(
        Vector3 position,
        AudioClip clip,
        AudioSourceGroupType sourceGroupType,
        int rolloff,
        float delay,
        in PlayOptions options
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C17 token=0x6004C17 RVA=0x1E26990");
    }

    [Token(Token = "0x6004C18")]
    [Address(RVA = "0x1E26A80", Offset = "0x1E25480", VA = "0x181E26A80")]
    public BetterSource PlayAtPointDelayed(Vector3 position, SoundBank bank, float delay, in PlayOptions options)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C18 token=0x6004C18 RVA=0x1E26A80");
    }

    [Token(Token = "0x6004C19")]
    [Address(RVA = "0x1E26BF0", Offset = "0x1E255F0", VA = "0x181E26BF0")]
    public BetterSource LimitedPlay(
        Vector3 position,
        SoundBank bank,
        Vector2 gagRadius,
        float chokeTime,
        string key,
        in PlayOptions options
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C19 token=0x6004C19 RVA=0x1E26BF0");
    }

    [Token(Token = "0x6004C1A")]
    [Address(RVA = "0x1E26EA0", Offset = "0x1E258A0", VA = "0x181E26EA0")]
    public BetterSource LimitedPlay(
        Vector3 position,
        AudioClip clip,
        AudioSourceGroupType groupType,
        int rolloff,
        float distance,
        string key,
        Vector2 gagRadius,
        float chokeTime,
        in PlayOptions options
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C1A token=0x6004C1A RVA=0x1E26EA0");
    }

    [Token(Token = "0x6004C1B")]
    [Address(RVA = "0x1E27100", Offset = "0x1E25B00", VA = "0x181E27100")]
    public void PlayDropItem(BaseBallistic.ESurfaceSound surfaceSound, string itemSoundID, Vector3 position, float impactValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C1B token=0x6004C1B RVA=0x1E27100");
    }

    [Token(Token = "0x6004C1C")]
    [Address(RVA = "0x1E27480", Offset = "0x1E25E80", VA = "0x181E27480")]
    public void PlayDropItem(SoundBank bank, Vector3 position, float impactValue = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C1C token=0x6004C1C RVA=0x1E27480");
    }

    [Token(Token = "0x6004C1D")]
    [Address(RVA = "0x1E27790", Offset = "0x1E26190", VA = "0x181E27790")]
    private void SetDefaultSourceParameters(
        BetterSource source,
        Vector3 position,
        float rolloff,
        AudioMixerGroup targetMixerGroup,
        int priority,
        float pitch = 1f,
        bool loop = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C1D token=0x6004C1D RVA=0x1E27790");
    }

    [Token(Token = "0x6004C1E")]
    [Address(RVA = "0x1E278A0", Offset = "0x1E262A0", VA = "0x181E278A0")]
    private void PlayAtPointHelper(
        BetterSource source,
        AudioClip clipA,
        AudioClip clipB,
        float volume,
        bool oneShot,
        float balance,
        in PlayOptions opts
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C1E token=0x6004C1E RVA=0x1E278A0");
    }

    [Token(Token = "0x6004C1F")]
    [Address(RVA = "0x1E27A60", Offset = "0x1E26460", VA = "0x181E27A60")]
    private BetterSource PlayAtPointScheduledHelper(
        Vector3 position,
        float rolloff,
        float sqrDistanceToListener,
        AudioClip clipA,
        AudioClip clipB,
        float pitch,
        float delay,
        float balance,
        AudioSourceGroupType targetGroupType,
        in PlayOptions opts
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C1F token=0x6004C1F RVA=0x1E27A60");
    }

    [Token(Token = "0x6004C20")]
    [Address(RVA = "0x1E27F10", Offset = "0x1E26910", VA = "0x181E27F10")]
    private void ApplyClipStartOffsetIfNeeded(BetterSource source, float startOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C20 token=0x6004C20 RVA=0x1E27F10");
    }

    [Token(Token = "0x6004C21")]
    [Address(RVA = "0x1E27F50", Offset = "0x1E26950", VA = "0x181E27F50")]
    private void TryAddToAudioQueue(BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C21 token=0x6004C21 RVA=0x1E27F50");
    }

    [Token(Token = "0x6004C22")]
    [Address(RVA = "0x1E28090", Offset = "0x1E26A90", VA = "0x181E28090")]
    public void PrecacheGag(string chokeKey)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C22 token=0x6004C22 RVA=0x1E28090");
    }

    [Token(Token = "0x6004C23")]
    [Address(RVA = "0x1E28210", Offset = "0x1E26C10", VA = "0x181E28210")]
    public void ClearRuntimeData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C23 token=0x6004C23 RVA=0x1E28210");
    }

    [Token(Token = "0x6004C24")]
    [Address(RVA = "0x1E28760", Offset = "0x1E27160", VA = "0x181E28760")]
    private void AudioEngineResetHandler(AudioEngineResetEvent audioEngineResetEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C24 token=0x6004C24 RVA=0x1E28760");
    }

    [Token(Token = "0x6004C25")]
    [Address(RVA = "0x1E289F0", Offset = "0x1E273F0", VA = "0x181E289F0")]
    public void ResetReverbChecker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C25 token=0x6004C25 RVA=0x1E289F0");
    }

    [Token(Token = "0x6004C26")]
    [Address(RVA = "0x1E28BE0", Offset = "0x1E275E0", VA = "0x181E28BE0")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C26 token=0x6004C26 RVA=0x1E28BE0");
    }

    [Token(Token = "0x6004C27")]
    [Address(RVA = "0x1E29320", Offset = "0x1E27D20", VA = "0x181E29320")]
    public bool TryGetGroupPreset(AudioSourceGroupType groupType, out AudioGroupPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C27 token=0x6004C27 RVA=0x1E29320");
    }

    [Token(Token = "0x6004C28")]
    public T CreateBetterSource<T>(
        AudioSource parentSource,
        AudioSourceGroupType groupType,
        [Optional] [DefaultParameterValue(true)] bool active,
        [Optional] [DefaultParameterValue(false)] bool update,
        [Optional] [MetadataOffset(Offset = "0x10616B")] EAudioCullingMode cullingMode
    )
        where T : BetterSource
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C28 token=0x6004C28 RVA=unavailable");
    }

    [Token(Token = "0x6004C29")]
    public T CreateBetterSourceWithParentSettings<T>(
        AudioSource parentSource,
        AudioSourceGroupType groupType,
        [Optional] [DefaultParameterValue(true)] bool active,
        [Optional] [DefaultParameterValue(false)] bool update,
        [Optional] [MetadataOffset(Offset = "0x10616E")] EAudioCullingMode cullingMode
    )
        where T : BetterSource
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C29 token=0x6004C29 RVA=unavailable");
    }

    [Token(Token = "0x6004C2A")]
    [Address(RVA = "0x1E293C0", Offset = "0x1E27DC0", VA = "0x181E293C0")]
    public BetterSource GetSource(
        SoundBank bank,
        [Optional] [DefaultParameterValue(true)] bool activateSource,
        [Optional] [DefaultParameterValue(true)] bool needUpdate,
        [Optional] [DefaultParameterValue(true)] bool useHotPool,
        [Optional] [MetadataOffset(Offset = "0x106172")] EAudioCullingMode cullingMode
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C2A token=0x6004C2A RVA=0x1E293C0");
    }

    [Token(Token = "0x6004C2B")]
    [Address(RVA = "0x1E293F0", Offset = "0x1E27DF0", VA = "0x181E293F0")]
    public void AddToAudioSourceQueue(TimeQueue.ITimeQueueItem queueItem, double endTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C2B token=0x6004C2B RVA=0x1E293F0");
    }

    [Token(Token = "0x6004C2C")]
    [Address(RVA = "0x1E29480", Offset = "0x1E27E80", VA = "0x181E29480")]
    public void RemoveFromAudioSourceQueue(TimeQueue.ITimeQueueItem queueItem)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C2C token=0x6004C2C RVA=0x1E29480");
    }

    [Token(Token = "0x6004C2D")]
    [Address(RVA = "0x1E294B0", Offset = "0x1E27EB0", VA = "0x181E294B0")]
    public void StartResourceMonitoring(float interval = 0.5f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C2D token=0x6004C2D RVA=0x1E294B0");
    }

    [Token(Token = "0x6004C2E")]
    [Address(RVA = "0x1E29520", Offset = "0x1E27F20", VA = "0x181E29520")]
    public void StopResourceMonitoring()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C2E token=0x6004C2E RVA=0x1E29520");
    }

    [Token(Token = "0x6004C2F")]
    [Address(RVA = "0x1E29580", Offset = "0x1E27F80", VA = "0x181E29580")]
    public float GetPoolUsagePercent(AudioSourceGroupType groupType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C2F token=0x6004C2F RVA=0x1E29580");
    }

    [Token(Token = "0x6004C30")]
    [Address(RVA = "0x1E29610", Offset = "0x1E28010", VA = "0x181E29610")]
    public void SetResourceThreshold(AudioSourceGroupType groupType, float lowThreshold, float highThreshold, float criticalThreshold)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C30 token=0x6004C30 RVA=0x1E29610");
    }

    [Token(Token = "0x6004C31")]
    [Address(RVA = "0x1E29700", Offset = "0x1E28100", VA = "0x181E29700")]
    public void SetMonitoringInterval(float interval)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C31 token=0x6004C31 RVA=0x1E29700");
    }

    [Token(Token = "0x6004C32")]
    [Address(RVA = "0x1E29770", Offset = "0x1E28170", VA = "0x181E29770")]
    [CanBeNull]
    public BetterSource GetSource(
        AudioSourceGroupType sourceType,
        [Optional] [DefaultParameterValue(true)] bool activateSource,
        [Optional] [DefaultParameterValue(true)] bool needUpdate,
        [Optional] [DefaultParameterValue(true)] bool useHotPool,
        [Optional] [MetadataOffset(Offset = "0x10617A")] EAudioCullingMode cullingMode
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C32 token=0x6004C32 RVA=0x1E29770");
    }

    [Token(Token = "0x6004C33")]
    [Address(RVA = "0x1E29A30", Offset = "0x1E28430", VA = "0x181E29A30")]
    public void FadeMixerVolume(string mixerKey, float endValDb, float seconds, bool force = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C33 token=0x6004C33 RVA=0x1E29A30");
    }

    [Token(Token = "0x6004C34")]
    [Address(RVA = "0x1E29E70", Offset = "0x1E28870", VA = "0x181E29E70")]
    public void FadeInVolumeBeforeRaid(float seconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C34 token=0x6004C34 RVA=0x1E29E70");
    }

    [Token(Token = "0x6004C35")]
    [Address(RVA = "0x1E29F20", Offset = "0x1E28920", VA = "0x181E29F20")]
    public void FadeOutVolumeAfterRaid(float seconds = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C35 token=0x6004C35 RVA=0x1E29F20");
    }

    [Token(Token = "0x6004C36")]
    [Address(RVA = "0x1E2A080", Offset = "0x1E28A80", VA = "0x181E2A080")]
    public void ToggleNarrate(bool inScene, float seconds = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C36 token=0x6004C36 RVA=0x1E2A080");
    }

    [Token(Token = "0x6004C37")]
    [Address(RVA = "0x1E2A310", Offset = "0x1E28D10", VA = "0x181E2A310")]
    public void SetHideoutVolumeState(bool active, float transitionDuration = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C37 token=0x6004C37 RVA=0x1E2A310");
    }

    [Token(Token = "0x6004C38")]
    [Address(RVA = "0x1E2A520", Offset = "0x1E28F20", VA = "0x181E2A520")]
    public void SetHideoutLowPassFilter(float freq, float transitionDuration = 1f, bool forced = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C38 token=0x6004C38 RVA=0x1E2A520");
    }

    [Token(Token = "0x6004C39")]
    [Address(RVA = "0x1E2A580", Offset = "0x1E28F80", VA = "0x181E2A580")]
    public void ApplyHideoutAudioFilter(float targetVolume, float targetFreq, float duration, bool compete = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C39 token=0x6004C39 RVA=0x1E2A580");
    }

    [Token(Token = "0x6004C3A")]
    [Address(RVA = "0x1E2A610", Offset = "0x1E29010", VA = "0x181E2A610")]
    public void ResetHideoutAudioFilter(float transitionDuration = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C3A token=0x6004C3A RVA=0x1E2A610");
    }

    [Token(Token = "0x6004C3B")]
    [Address(RVA = "0x1E2A6D0", Offset = "0x1E290D0", VA = "0x181E2A6D0")]
    public void ForceSetCommonVolume(float valDb)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C3B token=0x6004C3B RVA=0x1E2A6D0");
    }

    [Token(Token = "0x6004C3C")]
    [Address(RVA = "0x1E2A8A0", Offset = "0x1E292A0", VA = "0x181E2A8A0")]
    public BetterAudio()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C3C token=0x6004C3C RVA=0x1E2A8A0");
    }

    [Token(Token = "0x6004C3D")]
    [Address(RVA = "0x1E2B270", Offset = "0x1E29C70", VA = "0x181E2B270")]
    static BetterAudio()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C3D token=0x6004C3D RVA=0x1E2B270");
    }

    [Token(Token = "0x6004C3E")]
    [Address(RVA = "0x1E2B3A0", Offset = "0x1E29DA0", VA = "0x181E2B3A0")]
    [CompilerGenerated]
    private AudioMixerSnapshot _003CPreloadCoroutine_003Eb__126_0(string x)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004C3E token=0x6004C3E RVA=0x1E2B3A0");
    }
}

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
using Audio.AuxiliaryAudioUtils;
using Audio.SpatialSystem.AudioSourceContainers;
using Audio.SpatialSystem.Data;
using Audio.SpatialSystem.Utils;
using EFT;
using EFT.Character;
using EFT.GlobalEvents.AudioEvents;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001188")]
public sealed class SpatialAudioSystem : MonoBehaviourSingleton<SpatialAudioSystem>, IDisposable
{
    [Token(Token = "0x2001189")]
    private readonly struct PausedContainerState
    {
        [Token(Token = "0x4006BBB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public readonly AudioSourceContainer container;

        [Token(Token = "0x4006BBC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public readonly bool wasTracked;

        [Token(Token = "0x6007462")]
        [Address(RVA = "0x819810", Offset = "0x818210", VA = "0x180819810")]
        public PausedContainerState(AudioSourceContainer container, bool wasTracked)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007462 token=0x6007462 RVA=0x819810");
        }
    }

    [Token(Token = "0x200118A")]
    [CompilerGenerated]
    private sealed class _003CCalculateProgressCoroutine_003Ed__63 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4006BBD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4006BBE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4006BBF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Task loadTask;

        [Token(Token = "0x4006BC0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IProgress<float> progress;

        [Token(Token = "0x4006BC1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public SpatialAudioSystem _003C_003E4__this;

        [Token(Token = "0x170011AE")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6007466")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007466 token=0x6007466 RVA=0x765DD0"); }
        }

        [Token(Token = "0x170011AF")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6007468")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007468 token=0x6007468 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6007463")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCalculateProgressCoroutine_003Ed__63(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007463 token=0x6007463 RVA=0x6C2010");
        }

        [Token(Token = "0x6007464")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007464 token=0x6007464 RVA=0x6C2000");
        }

        [Token(Token = "0x6007465")]
        [Address(RVA = "0x220AE60", Offset = "0x2209860", VA = "0x18220AE60", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007465 token=0x6007465 RVA=0x220AE60");
        }

        [Token(Token = "0x6007467")]
        [Address(RVA = "0x220AFE0", Offset = "0x22099E0", VA = "0x18220AFE0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007467 token=0x6007467 RVA=0x220AFE0");
        }
    }

    [Token(Token = "0x200118B")]
    [CompilerGenerated]
    private sealed class _003CClearPlayerOcclusionWithDelay_003Ed__84 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4006BC2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4006BC3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4006BC4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public IPlayer player;

        [Token(Token = "0x4006BC5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public SpatialAudioSystem _003C_003E4__this;

        [Token(Token = "0x4006BC6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003CplayerID_003E5__2;

        [Token(Token = "0x4006BC7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private SoundOcclusionProcessor _003Cprocessor_003E5__3;

        [Token(Token = "0x4006BC8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private AudioSourceContainer _003Ccontainer_003E5__4;

        [Token(Token = "0x170011B0")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600746C")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600746C token=0x600746C RVA=0x765DD0"); }
        }

        [Token(Token = "0x170011B1")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600746E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600746E token=0x600746E RVA=0x765DD0"); }
        }

        [Token(Token = "0x6007469")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CClearPlayerOcclusionWithDelay_003Ed__84(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007469 token=0x6007469 RVA=0x6C2010");
        }

        [Token(Token = "0x600746A")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600746A token=0x600746A RVA=0x6C2000");
        }

        [Token(Token = "0x600746B")]
        [Address(RVA = "0x220B020", Offset = "0x2209A20", VA = "0x18220B020", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600746B token=0x600746B RVA=0x220B020");
        }

        [Token(Token = "0x600746D")]
        [Address(RVA = "0x220B440", Offset = "0x2209E40", VA = "0x18220B440", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600746D token=0x600746D RVA=0x220B440");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200118C")]
    [CompilerGenerated]
    private struct _003CInitialize_003Ed__54 : IAsyncStateMachine
    {
        [Token(Token = "0x4006BC9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4006BCA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4006BCB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SpatialAudioSystem _003C_003E4__this;

        [Token(Token = "0x4006BCC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken token;

        [Token(Token = "0x4006BCD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public IProgress<float> progress;

        [Token(Token = "0x4006BCE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x4006BCF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__2;

        [Token(Token = "0x600746F")]
        [Address(RVA = "0x220B480", Offset = "0x2209E80", VA = "0x18220B480", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600746F token=0x600746F RVA=0x220B480");
        }

        [Token(Token = "0x6007470")]
        [Address(RVA = "0x220C670", Offset = "0x220B070", VA = "0x18220C670", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007470 token=0x6007470 RVA=0x220C670");
        }
    }

    [Token(Token = "0x4006B95")]
    private const uint AVERAGE_PROPAGATION_DEPTH = 4u;

    [Token(Token = "0x4006B96")]
    private const byte MAX_UPDATED_PROCESSORS_PER_FRAME = 1;

    [Token(Token = "0x4006B97")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public SpatialAudioPoolsConfig poolsConfig;

    [Token(Token = "0x4006B98")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public AudioOcclusionSettings OcclusionSettings;

    [Token(Token = "0x4006B99")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private SpatialAudioLocationInfo _locationInfo;

    [Token(Token = "0x4006B9A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly List<AudioSourceContainer> _activeSoundContainers;

    [Token(Token = "0x4006B9B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly Dictionary<int, AudioSourceContainer> _allRegisteredSoundContainers;

    [Token(Token = "0x4006B9C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly List<SoundOcclusionProcessor> _activeProcessors;

    [Token(Token = "0x4006B9D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private readonly Dictionary<int, SoundOcclusionProcessor> _allRegisteredProcessorsByContainerID;

    [Token(Token = "0x4006B9E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private readonly List<SoundOcclusionProcessor> _outOfRangeProcessors;

    [Token(Token = "0x4006B9F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private SoundOcclusionProcessor _scheduledProcessor;

    [Token(Token = "0x4006BA0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private readonly Dictionary<int, IPlayer> _registeredPlayers;

    [Token(Token = "0x4006BA1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    private readonly Dictionary<int, AudioSourceContainer> _registeredPlayerContainers;

    [Token(Token = "0x4006BA2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private readonly Dictionary<int, SoundOcclusionProcessor> _registeredPlayerProcessors;

    [Token(Token = "0x4006BA3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private readonly Dictionary<EntityId, SoundOcclusionProcessor> _registeredGameObjectsProcessors;

    [Token(Token = "0x4006BA4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private readonly Dictionary<EntityId, AudioSourceContainer> _registeredGameObjectContainers;

    [Token(Token = "0x4006BA5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private readonly Dictionary<int, EntityId> _goEntityIdByContainerID;

    [Token(Token = "0x4006BA6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private readonly Dictionary<int, Coroutine> _deadPlayersCoroutines;

    [Token(Token = "0x4006BA7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private readonly HashSet<int> _pausedPlayerIds;

    [Token(Token = "0x4006BA8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private readonly List<ISpatialAudioRoom> _playerRoomsBuffer;

    [Token(Token = "0x4006BA9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private readonly Dictionary<int, SoundOcclusionProcessor> _pausedProcessorsByContainerID;

    [Token(Token = "0x4006BAA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private readonly Dictionary<int, PausedContainerState> _pausedContainers;

    [Token(Token = "0x4006BAB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private SpatialAudioSystemPoolService _poolService;

    [Token(Token = "0x4006BAC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private Transform _listenerTransform;

    [Token(Token = "0x4006BAD")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private AudioRoomStorage _audioRoomStorage;

    [Token(Token = "0x4006BAE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD8")]
    private ISpatialAudioOccluder _fastOccluder;

    [Token(Token = "0x4006BAF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE0")]
    private int _currentFrameProcessorIndex;

    [Token(Token = "0x4006BB0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE4")]
    private int _nextProcessorIndexToUpdate;

    [Token(Token = "0x4006BB1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xE8")]
    private AudioSourceContainerData _containerData;

    [Token(Token = "0x4006BB2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF0")]
    private bool _disposed;

    [Token(Token = "0x4006BB3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xF8")]
    private SpatialAudioDataLoader _dataLoader;

    [Token(Token = "0x4006BB4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x100")]
    private SpatialAudioOccluder _multiSourceOccluder;

    [Token(Token = "0x4006BB5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x108")]
    private InteractiveObjectOccluder _interactiveObjectOccluder;

    [Token(Token = "0x4006BB6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x110")]
    private readonly AudioSourcePriorityCalculator priorityCalculator;

    [Token(Token = "0x4006BB7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x118")]
    private ObservedPlayerAudioSourceLimiter _observedPlayerAudioSourceLimiter;

    [Token(Token = "0x4006BB8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x120")]
    private Coroutine _progressCoroutine;

    [Token(Token = "0x4006BB9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x128")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x4006BBA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x130")]
    [CompilerGenerated]
    private bool Initialized__BackingField;

    [Token(Token = "0x170011A6")]
    private Transform ListenerTransform
    {
        [Token(Token = "0x6007408")]
        [Address(RVA = "0x2200330", Offset = "0x21FED30", VA = "0x182200330")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007408 token=0x6007408 RVA=0x2200330"); }
    }

    [Token(Token = "0x170011A7")]
    private bool CanUpdate
    {
        [Token(Token = "0x6007409")]
        [Address(RVA = "0x2200470", Offset = "0x21FEE70", VA = "0x182200470")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007409 token=0x6007409 RVA=0x2200470"); }
    }

    [Token(Token = "0x170011A8")]
    public ISpatialAudioRoom ListenerCurrentRoom
    {
        [Token(Token = "0x600740A")]
        [Address(RVA = "0x2200680", Offset = "0x21FF080", VA = "0x182200680")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600740A token=0x600740A RVA=0x2200680"); }
    }

    [Token(Token = "0x170011A9")]
    public int ListenerCurrentOutdoorRoomID
    {
        [Token(Token = "0x600740B")]
        [Address(RVA = "0x22006A0", Offset = "0x21FF0A0", VA = "0x1822006A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600740B token=0x600740B RVA=0x22006A0"); }
    }

    [Token(Token = "0x170011AA")]
    public uint PropagationDepth
    {
        [Token(Token = "0x600740C")]
        [Address(RVA = "0x22006D0", Offset = "0x21FF0D0", VA = "0x1822006D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600740C token=0x600740C RVA=0x22006D0"); }
    }

    [Token(Token = "0x170011AB")]
    public SpatialAudioLocationInfo LocationInfo
    {
        [Token(Token = "0x600740D")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600740D nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._locationInfo;
        }
    }

    [Token(Token = "0x170011AC")]
    public bool Initialized
    {
        [Token(Token = "0x600740E")]
        [Address(RVA = "0x776F50", Offset = "0x775950", VA = "0x180776F50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600740E nativeRVA=0x776F50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Initialized__BackingField;
        }
        [Token(Token = "0x600740F")]
        [Address(RVA = "0xA924F0", Offset = "0xA90EF0", VA = "0x180A924F0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600740F nativeRVA=0xA924F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Initialized__BackingField = value;
        }
    }

    [Token(Token = "0x170011AD")]
    public bool IsTemporaryListenerOverrideActive
    {
        [Token(Token = "0x6007437")]
        [Address(RVA = "0x2204BB0", Offset = "0x22035B0", VA = "0x182204BB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007437 token=0x6007437 RVA=0x2204BB0"); }
    }

    [Token(Token = "0x6007410")]
    [Address(RVA = "0x22007E0", Offset = "0x21FF1E0", VA = "0x1822007E0")]
    [AsyncStateMachine(typeof(_003CInitialize_003Ed__54))]
    public Task Initialize(CancellationToken token, [Optional] IProgress<float> progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007410 token=0x6007410 RVA=0x22007E0");
    }

    [Token(Token = "0x6007411")]
    [Address(RVA = "0x2200A60", Offset = "0x21FF460", VA = "0x182200A60")]
    private void ApplySettingsFromBackend()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007411 token=0x6007411 RVA=0x2200A60");
    }

    [Token(Token = "0x6007412")]
    [Address(RVA = "0x2200B90", Offset = "0x21FF590", VA = "0x182200B90")]
    private void WarmUpCalculators()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007412 token=0x6007412 RVA=0x2200B90");
    }

    [Token(Token = "0x6007413")]
    private void WarmUpCalculator<T>()
        where T : AbstractSpatialAudioCalculator
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007413 token=0x6007413 RVA=unavailable");
    }

    [Token(Token = "0x6007414")]
    [Address(RVA = "0x2200BF0", Offset = "0x21FF5F0", VA = "0x182200BF0")]
    private string GetTargetQuality()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007414 token=0x6007414 RVA=0x2200BF0");
    }

    [Token(Token = "0x6007415")]
    public TCalculator WithdrawCalculator<TCalculator>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007415 token=0x6007415 RVA=unavailable");
    }

    [Token(Token = "0x6007416")]
    public void ReturnCalculator<TCalculator>(TCalculator calculator)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007416 token=0x6007416 RVA=unavailable");
    }

    [Token(Token = "0x6007417")]
    [Address(RVA = "0x2200D50", Offset = "0x21FF750", VA = "0x182200D50")]
    public void Sync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007417 token=0x6007417 RVA=0x2200D50");
    }

    [Token(Token = "0x6007418")]
    [Address(RVA = "0x2201100", Offset = "0x21FFB00", VA = "0x182201100")]
    private void StartProgressCalculation(Task loadTask, IProgress<float> progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007418 token=0x6007418 RVA=0x2201100");
    }

    [Token(Token = "0x6007419")]
    [Address(RVA = "0x2201300", Offset = "0x21FFD00", VA = "0x182201300")]
    [IteratorStateMachine(typeof(_003CCalculateProgressCoroutine_003Ed__63))]
    private IEnumerator CalculateProgressCoroutine(Task loadTask, IProgress<float> progress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007419 token=0x6007419 RVA=0x2201300");
    }

    [Token(Token = "0x600741A")]
    [Address(RVA = "0x2201460", Offset = "0x21FFE60", VA = "0x182201460")]
    private float GetLoadProgress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600741A token=0x600741A RVA=0x2201460");
    }

    [Token(Token = "0x600741B")]
    [Address(RVA = "0x2201610", Offset = "0x2200010", VA = "0x182201610")]
    private void StopProgressCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600741B token=0x600741B RVA=0x2201610");
    }

    [Token(Token = "0x600741C")]
    [Address(RVA = "0x2201690", Offset = "0x2200090", VA = "0x182201690")]
    private void CreateDataContainers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600741C token=0x600741C RVA=0x2201690");
    }

    [Token(Token = "0x600741D")]
    [Address(RVA = "0x22016F0", Offset = "0x22000F0", VA = "0x1822016F0")]
    private void OnPortalStatusChanged(AudioPortalStateChangedEvent stateChangedEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600741D token=0x600741D RVA=0x22016F0");
    }

    [Token(Token = "0x600741E")]
    [Address(RVA = "0x22017B0", Offset = "0x22001B0", VA = "0x1822017B0")]
    public static SpatialAudioSystem CreateSpatialAudioSystem([Optional] Transform parentTransform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600741E token=0x600741E RVA=0x22017B0");
    }

    [Token(Token = "0x600741F")]
    [Address(RVA = "0x2201A00", Offset = "0x2200400", VA = "0x182201A00")]
    private static void SetGunshotsLowPassFilterFrequency(bool newSystemEnabled = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600741F token=0x600741F RVA=0x2201A00");
    }

    [Token(Token = "0x6007420")]
    [Address(RVA = "0x2201B30", Offset = "0x2200530", VA = "0x182201B30")]
    public bool TryGetPlayerAudioContainer(int playerID, out AudioSourceContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007420 token=0x6007420 RVA=0x2201B30");
    }

    [Token(Token = "0x6007421")]
    [Address(RVA = "0x2201BA0", Offset = "0x22005A0", VA = "0x182201BA0")]
    public int ProcessSourceOcclusion(
        [NotNull] IPlayer player,
        [NotNull] BetterSource source,
        bool allowedLimiter = false,
        EOcclusionTest occlusionTest = EOcclusionTest.Combined
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007421 token=0x6007421 RVA=0x2201BA0");
    }

    [Token(Token = "0x6007422")]
    [Address(RVA = "0x2202170", Offset = "0x2200B70", VA = "0x182202170")]
    private Transform GetPlayerTransform(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007422 token=0x6007422 RVA=0x2202170");
    }

    [Token(Token = "0x6007423")]
    [Address(RVA = "0x2202340", Offset = "0x2200D40", VA = "0x182202340")]
    public void ProcessWeaponSourceOcclusion(
        [NotNull] IPlayer player,
        [NotNull] SuperBetterAudioQueue weaponQueue,
        bool allowedLimiter = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007423 token=0x6007423 RVA=0x2202340");
    }

    [Token(Token = "0x6007424")]
    [Address(RVA = "0x22023F0", Offset = "0x2200DF0", VA = "0x1822023F0")]
    public int ProcessSourceOcclusion(
        [NotNull] GameObject go,
        [NotNull] BetterSource source,
        [Optional] [DefaultParameterValue(2)] EOcclusionTest occlusionTest,
        [Optional] Vector3 positionOffset,
        bool staticPosition = false
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007424 token=0x6007424 RVA=0x22023F0");
    }

    [Token(Token = "0x6007425")]
    [Address(RVA = "0x2202C10", Offset = "0x2201610", VA = "0x182202C10")]
    public int RegisterPersistentGameObjectOcclusion(GameObject go, EOcclusionTest occlusionTest, float hearDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007425 token=0x6007425 RVA=0x2202C10");
    }

    [Token(Token = "0x6007426")]
    [Address(RVA = "0x2202E80", Offset = "0x2201880", VA = "0x182202E80")]
    private SoundOcclusionProcessor TrackGameObjectProcessor(GameObject go, AudioSourceContainer container, bool staticPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007426 token=0x6007426 RVA=0x2202E80");
    }

    [Token(Token = "0x6007427")]
    [Address(RVA = "0x2203140", Offset = "0x2201B40", VA = "0x182203140")]
    public void UnregisterContainer(int containerID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007427 token=0x6007427 RVA=0x2203140");
    }

    [Token(Token = "0x6007428")]
    [Address(RVA = "0x2203150", Offset = "0x2201B50", VA = "0x182203150")]
    private void UpdateContainer(AudioSourceContainer container, BetterSource newSource, Vector3 posOffset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007428 token=0x6007428 RVA=0x2203150");
    }

    [Token(Token = "0x6007429")]
    [Address(RVA = "0x22031B0", Offset = "0x2201BB0", VA = "0x1822031B0")]
    private int GetNextProcessorToUpdateIndex()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007429 token=0x6007429 RVA=0x22031B0");
    }

    [Token(Token = "0x600742A")]
    [Address(RVA = "0x2203220", Offset = "0x2201C20", VA = "0x182203220")]
    private void ClearGoComponents(int containerID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600742A token=0x600742A RVA=0x2203220");
    }

    [Token(Token = "0x600742B")]
    [Address(RVA = "0x2203610", Offset = "0x2202010", VA = "0x182203610")]
    public void PauseContainerUpdate(int containerID, bool flushProcessorBeforePause = true, bool unregisterFromDebug = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600742B token=0x600742B RVA=0x2203610");
    }

    [Token(Token = "0x600742C")]
    [Address(RVA = "0x2203940", Offset = "0x2202340", VA = "0x182203940")]
    public void ResumeContainerUpdate(int containerID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600742C token=0x600742C RVA=0x2203940");
    }

    [Token(Token = "0x600742D")]
    [Address(RVA = "0x2203B60", Offset = "0x2202560", VA = "0x182203B60")]
    private void OnPlayerDeadOrUnspawn(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600742D token=0x600742D RVA=0x2203B60");
    }

    [Token(Token = "0x600742E")]
    [Address(RVA = "0x2203DB0", Offset = "0x22027B0", VA = "0x182203DB0")]
    [IteratorStateMachine(typeof(_003CClearPlayerOcclusionWithDelay_003Ed__84))]
    private IEnumerator ClearPlayerOcclusionWithDelay(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600742E token=0x600742E RVA=0x2203DB0");
    }

    [Token(Token = "0x600742F")]
    [Address(RVA = "0x2203EB0", Offset = "0x22028B0", VA = "0x182203EB0")]
    private void TryStopDeadPlayerCoroutine(int playerID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600742F token=0x600742F RVA=0x2203EB0");
    }

    [Token(Token = "0x6007430")]
    [Address(RVA = "0x2204010", Offset = "0x2202A10", VA = "0x182204010")]
    public int ProcessSourceOcclusion([NotNull] BetterSource source, EOcclusionTest test, [Optional] Vector3 positionShift)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007430 token=0x6007430 RVA=0x2204010");
    }

    [Token(Token = "0x6007431")]
    [Address(RVA = "0x2204230", Offset = "0x2202C30", VA = "0x182204230")]
    public void ProcessInteractiveObjectOcclusion(string targetID, BetterSource source, Vector3 position, EOcclusionTest test)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007431 token=0x6007431 RVA=0x2204230");
    }

    [Token(Token = "0x6007432")]
    [Address(RVA = "0x2204280", Offset = "0x2202C80", VA = "0x182204280")]
    private int RunFastOcclusionTest(
        [NotNull] BetterSource source,
        [Optional] [DefaultParameterValue(1)] EOcclusionTest test,
        [Optional] Vector3 positionShift
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007432 token=0x6007432 RVA=0x2204280");
    }

    [Token(Token = "0x6007433")]
    [Address(RVA = "0x22044F0", Offset = "0x2202EF0", VA = "0x1822044F0")]
    private void InitFastAsyncOccluder()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007433 token=0x6007433 RVA=0x22044F0");
    }

    [Token(Token = "0x6007434")]
    [Address(RVA = "0x2204580", Offset = "0x2202F80", VA = "0x182204580")]
    private int RunOneShotPropagationOcclusionTest(
        [NotNull] BetterSource source,
        [Optional] [DefaultParameterValue(1)] EOcclusionTest test,
        [Optional] Vector3 positionShift
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007434 token=0x6007434 RVA=0x2204580");
    }

    [Token(Token = "0x6007435")]
    [Address(RVA = "0x2204750", Offset = "0x2203150", VA = "0x182204750")]
    private int RunContinuousOcclusionTest([NotNull] BetterSource source, EOcclusionTest test, [Optional] Vector3 positionShift)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007435 token=0x6007435 RVA=0x2204750");
    }

    [Token(Token = "0x6007436")]
    [Address(RVA = "0x2204990", Offset = "0x2203390", VA = "0x182204990")]
    public void AddPlayerCurrentRoom(SpatialAudioRoom room, IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007436 token=0x6007436 RVA=0x2204990");
    }

    [Token(Token = "0x6007438")]
    [Address(RVA = "0x2204BD0", Offset = "0x22035D0", VA = "0x182204BD0")]
    public void SetTemporaryListenerRoom(ISpatialAudioRoom room)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007438 token=0x6007438 RVA=0x2204BD0");
    }

    [Token(Token = "0x6007439")]
    [Address(RVA = "0x2204D90", Offset = "0x2203790", VA = "0x182204D90")]
    public void ClearTemporaryListenerRoom()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007439 token=0x6007439 RVA=0x2204D90");
    }

    [Token(Token = "0x600743A")]
    [Address(RVA = "0x2204F60", Offset = "0x2203960", VA = "0x182204F60")]
    public ISpatialAudioRoom GetOtherPlayerCurrentRoom(int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600743A token=0x600743A RVA=0x2204F60");
    }

    [Token(Token = "0x600743B")]
    [Address(RVA = "0x2204F80", Offset = "0x2203980", VA = "0x182204F80")]
    public void PausePlayerOcclusion(int playerId, bool paused)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600743B token=0x600743B RVA=0x2204F80");
    }

    [Token(Token = "0x600743C")]
    [Address(RVA = "0x22050E0", Offset = "0x2203AE0", VA = "0x1822050E0")]
    private void ApplyPausedOcclusion(int playerId, AudioSourceContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600743C token=0x600743C RVA=0x22050E0");
    }

    [Token(Token = "0x600743D")]
    [Address(RVA = "0x2205180", Offset = "0x2203B80", VA = "0x182205180")]
    private static void ClearContainerOcclusionState(AudioSourceContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600743D token=0x600743D RVA=0x2205180");
    }

    [Token(Token = "0x600743E")]
    [Address(RVA = "0x22053F0", Offset = "0x2203DF0", VA = "0x1822053F0")]
    private bool IsPlayerOcclusionPaused(int containerID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600743E token=0x600743E RVA=0x22053F0");
    }

    [Token(Token = "0x600743F")]
    [Address(RVA = "0x22055F0", Offset = "0x2203FF0", VA = "0x1822055F0")]
    private void UpdatePlayerContainerOcclusion(SpatialAudioRoom newRoom, int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600743F token=0x600743F RVA=0x22055F0");
    }

    [Token(Token = "0x6007440")]
    [Address(RVA = "0x2205760", Offset = "0x2204160", VA = "0x182205760")]
    public void RemovePlayerCurrentRoom(SpatialAudioRoom room, IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007440 token=0x6007440 RVA=0x2205760");
    }

    [Token(Token = "0x6007441")]
    [Address(RVA = "0x2205810", Offset = "0x2204210", VA = "0x182205810")]
    private void RaiseOtherPlayerSpatialRoomChanged(int playerId, EPlayerRoomInteractionState interactionState)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007441 token=0x6007441 RVA=0x2205810");
    }

    [Token(Token = "0x6007442")]
    [Address(RVA = "0x2205900", Offset = "0x2204300", VA = "0x182205900")]
    public bool IsSourceInListenerRoom(AudioSourceContainer sourceContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007442 token=0x6007442 RVA=0x2205900");
    }

    [Token(Token = "0x6007443")]
    [Address(RVA = "0x22059A0", Offset = "0x22043A0", VA = "0x1822059A0")]
    public bool IsSourceAndListenerOutdoor(ISpatialAudioRoom sourceRoom)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007443 token=0x6007443 RVA=0x22059A0");
    }

    [Token(Token = "0x6007444")]
    [Address(RVA = "0x2205A40", Offset = "0x2204440", VA = "0x182205A40")]
    public bool IsSourceAndListenerInCommonOutdoor(ISpatialAudioRoom sourceRoom)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007444 token=0x6007444 RVA=0x2205A40");
    }

    [Token(Token = "0x6007445")]
    [Address(RVA = "0x2205AE0", Offset = "0x22044E0", VA = "0x182205AE0")]
    public bool IsSourceAndListenerInDiffEnvironment(ISpatialAudioRoom sourceRoom)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007445 token=0x6007445 RVA=0x2205AE0");
    }

    [Token(Token = "0x6007446")]
    [Address(RVA = "0x2205B70", Offset = "0x2204570", VA = "0x182205B70")]
    public bool IsOutdoor(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007446 token=0x6007446 RVA=0x2205B70");
    }

    [Token(Token = "0x6007447")]
    [Address(RVA = "0x2205C10", Offset = "0x2204610", VA = "0x182205C10")]
    public float GetEnvironmentFactor(ISpatialAudioRoom sourceRoom, AudioGroupOcclusionSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007447 token=0x6007447 RVA=0x2205C10");
    }

    [Token(Token = "0x6007448")]
    [Address(RVA = "0x2205D30", Offset = "0x2204730", VA = "0x182205D30")]
    public float GetIsolationFactor(ISpatialAudioRoom sourceRoom)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007448 token=0x6007448 RVA=0x2205D30");
    }

    [Token(Token = "0x6007449")]
    [Address(RVA = "0x2206030", Offset = "0x2204A30", VA = "0x182206030")]
    public bool IsListenerAndSourceInSameRoom(ISpatialAudioRoom sourceRoom, EAudioRoomTypeMask roomMask)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007449 token=0x6007449 RVA=0x2206030");
    }

    [Token(Token = "0x600744A")]
    [Address(RVA = "0x2206140", Offset = "0x2204B40", VA = "0x182206140")]
    public bool TryGetMatchingRoomPair(ISpatialAudioRoom emitterRoom, out RoomPair roomPair, out bool isReversed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600744A token=0x600744A RVA=0x2206140");
    }

    [Token(Token = "0x600744B")]
    [Address(RVA = "0x22061B0", Offset = "0x2204BB0", VA = "0x1822061B0")]
    public bool TryGetMatchingRoomPair(ISpatialAudioRoom emitterRoom, out RoomPair roomPair)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600744B token=0x600744B RVA=0x22061B0");
    }

    [Token(Token = "0x600744C")]
    [Address(RVA = "0x2206220", Offset = "0x2204C20", VA = "0x182206220")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600744C token=0x600744C RVA=0x2206220");
    }

    [Token(Token = "0x600744D")]
    [Address(RVA = "0x22063C0", Offset = "0x2204DC0", VA = "0x1822063C0")]
    private int GetLastProcessorIndex()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600744D token=0x600744D RVA=0x22063C0");
    }

    [Token(Token = "0x600744E")]
    [Address(RVA = "0x2206410", Offset = "0x2204E10", VA = "0x182206410")]
    private void UpdateNextProcessorIndex()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600744E token=0x600744E RVA=0x2206410");
    }

    [Token(Token = "0x600744F")]
    [Address(RVA = "0x2206470", Offset = "0x2204E70", VA = "0x182206470")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600744F token=0x600744F RVA=0x2206470");
    }

    [Token(Token = "0x6007450")]
    [Address(RVA = "0x2206830", Offset = "0x2205230", VA = "0x182206830")]
    private void ValidateProcessors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007450 token=0x6007450 RVA=0x2206830");
    }

    [Token(Token = "0x6007451")]
    [Address(RVA = "0x2206A90", Offset = "0x2205490", VA = "0x182206A90")]
    private void ScheduleNextProcessorForManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007451 token=0x6007451 RVA=0x2206A90");
    }

    [Token(Token = "0x6007452")]
    [Address(RVA = "0x2206C30", Offset = "0x2205630", VA = "0x182206C30")]
    private void UpdateRegisteredSourceValidity()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007452 token=0x6007452 RVA=0x2206C30");
    }

    [Token(Token = "0x6007453")]
    [Address(RVA = "0x2206D70", Offset = "0x2205770", VA = "0x182206D70")]
    private void UnregisterSourceContainer(AudioSourceContainer sourceContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007453 token=0x6007453 RVA=0x2206D70");
    }

    [Token(Token = "0x6007454")]
    [Address(RVA = "0x2206E50", Offset = "0x2205850", VA = "0x182206E50")]
    private void UnregisterPlayerContainers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007454 token=0x6007454 RVA=0x2206E50");
    }

    [Token(Token = "0x6007455")]
    [Address(RVA = "0x2207160", Offset = "0x2205B60", VA = "0x182207160")]
    private void UpdateRegisteredAudioContainers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007455 token=0x6007455 RVA=0x2207160");
    }

    [Token(Token = "0x6007456")]
    [Address(RVA = "0x22075A0", Offset = "0x2205FA0", VA = "0x1822075A0")]
    private void ActualizeContainerRoom(AudioSourceContainer sourceContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007456 token=0x6007456 RVA=0x22075A0");
    }

    [Token(Token = "0x6007457")]
    [Address(RVA = "0x22079A0", Offset = "0x22063A0", VA = "0x1822079A0")]
    private Transform TryGetListenerTransform()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007457 token=0x6007457 RVA=0x22079A0");
    }

    [Token(Token = "0x6007458")]
    [Address(RVA = "0x2207A60", Offset = "0x2206460", VA = "0x182207A60", Slot = "5")]
    public override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007458 token=0x6007458 RVA=0x2207A60");
    }

    [Token(Token = "0x6007459")]
    [Address(RVA = "0x2207B10", Offset = "0x2206510", VA = "0x182207B10")]
    public void Restart()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007459 token=0x6007459 RVA=0x2207B10");
    }

    [Token(Token = "0x600745A")]
    [Address(RVA = "0x2208900", Offset = "0x2207300", VA = "0x182208900", Slot = "6")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600745A token=0x600745A RVA=0x2208900");
    }

    [Token(Token = "0x600745B")]
    [Address(RVA = "0x2209400", Offset = "0x2207E00", VA = "0x182209400")]
    private void StopDeadPlayersCoroutines()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600745B token=0x600745B RVA=0x2209400");
    }

    [Token(Token = "0x600745C")]
    [Address(RVA = "0x2209690", Offset = "0x2208090", VA = "0x182209690")]
    private void ClearPlayerPresence(int playerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600745C token=0x600745C RVA=0x2209690");
    }

    [Token(Token = "0x600745D")]
    [Address(RVA = "0x2209A40", Offset = "0x2208440", VA = "0x182209A40")]
    private void ClearPlayerPresence()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600745D token=0x600745D RVA=0x2209A40");
    }

    [Token(Token = "0x600745E")]
    [Address(RVA = "0x2209CE0", Offset = "0x22086E0", VA = "0x182209CE0")]
    private void DisposeProcessors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600745E token=0x600745E RVA=0x2209CE0");
    }

    [Token(Token = "0x600745F")]
    [Address(RVA = "0x2209FE0", Offset = "0x22089E0", VA = "0x182209FE0")]
    private void CleanOutOfRangeProcessors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600745F token=0x600745F RVA=0x2209FE0");
    }

    [Token(Token = "0x6007460")]
    [Address(RVA = "0x220A150", Offset = "0x2208B50", VA = "0x18220A150")]
    private void ReactivateOutOfRangeProcessors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007460 token=0x6007460 RVA=0x220A150");
    }

    [Token(Token = "0x6007461")]
    [Address(RVA = "0x220A3D0", Offset = "0x2208DD0", VA = "0x18220A3D0")]
    public SpatialAudioSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007461 token=0x6007461 RVA=0x220A3D0");
    }
}

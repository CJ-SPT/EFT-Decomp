// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Audio.Data;
using Audio.NPC.BtrDriver;
using Audio.RadioSystem;
using EFT;
using EFT.GlobalEvents;
using EFT.NextObservedPlayer;
using EFT.Vehicle;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.Vehicles.BTR;

[Serializable]
[Token(Token = "0x20010FC")]
public class BtrSoundController : MonoBehaviour
{
    [Token(Token = "0x20010FD")]
    [CompilerGenerated]
    private sealed class _003CTransitionCoroutine_003Ed__45 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x4006864")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4006865")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x4006866")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public float transitionTime;

        [Token(Token = "0x4006867")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public BtrSoundController _003C_003E4__this;

        [Token(Token = "0x4006868")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public EnvironmentType environment;

        [Token(Token = "0x4006869")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public Action callback;

        [Token(Token = "0x400686A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private float _003CstartTime_003E5__2;

        [Token(Token = "0x400686B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
        private float _003CelapsedTime_003E5__3;

        [Token(Token = "0x170010FE")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x6006FEA")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FEA token=0x6006FEA RVA=0x765DD0"); }
        }

        [Token(Token = "0x170010FF")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6006FEC")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FEC token=0x6006FEC RVA=0x765DD0"); }
        }

        [Token(Token = "0x6006FE7")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CTransitionCoroutine_003Ed__45(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FE7 token=0x6006FE7 RVA=0x6C2010");
        }

        [Token(Token = "0x6006FE8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FE8 token=0x6006FE8 RVA=0x6C2000");
        }

        [Token(Token = "0x6006FE9")]
        [Address(RVA = "0x21BBF50", Offset = "0x21BA950", VA = "0x1821BBF50", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FE9 token=0x6006FE9 RVA=0x21BBF50");
        }

        [Token(Token = "0x6006FEB")]
        [Address(RVA = "0x21BC170", Offset = "0x21BAB70", VA = "0x1821BC170", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FEB token=0x6006FEB RVA=0x21BC170");
        }
    }

    [Token(Token = "0x400684A")]
    private const float MIN_TRANSITION_TIME = 0.1f;

    [Token(Token = "0x400684B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [SerializeField]
    private SoundSuspensionController _suspensionController;

    [Token(Token = "0x400684C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [SerializeField]
    private VehicleMovementSoundContext _indoorSoundContext;

    [Token(Token = "0x400684D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [SerializeField]
    private VehicleMovementSoundContext _outdoorSoundContext;

    [Token(Token = "0x400684E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [SerializeField]
    private SpatialAudioRoom _btrIndoorRoom;

    [Token(Token = "0x400684F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [SerializeField]
    private VehicleRotationSoundPlayer _indoorTurret;

    [Token(Token = "0x4006850")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [SerializeField]
    private VehicleRotationSoundPlayer _outdoorTurret;

    [Token(Token = "0x4006851")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    [SerializeField]
    private BtrDriverSoundBankContainer _btrDriverSoundContainer;

    [Token(Token = "0x4006852")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    [SerializeField]
    private Transform _driverTransform;

    [Token(Token = "0x4006853")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    [SerializeField]
    private List<AudioClip> _readyToDepartureClips;

    [Token(Token = "0x4006854")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    [SerializeField]
    private float _readyToDepartureBTRSignalDelay;

    [Token(Token = "0x4006855")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    [SerializeField]
    private BtrDoorSoundHandler[] _doorSoundHandlers;

    [Token(Token = "0x4006856")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    [SerializeField]
    private ClientBroadcastPlayer _broadcastPlayer;

    [Token(Token = "0x4006857")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    [SerializeField]
    private float _airHornVolume;

    [Token(Token = "0x4006858")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private BetterSource _airHornSource;

    [Token(Token = "0x4006859")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private readonly Dictionary<EnvironmentType, VehicleMovementSoundContext> _contextByEnvironment;

    [Token(Token = "0x400685A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private IPhraseController _phraseController;

    [Token(Token = "0x400685B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private Coroutine _transitionCoroutine;

    [Token(Token = "0x400685C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    private BTRView _btrView;

    [Token(Token = "0x400685D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private bool _initialized;

    [Token(Token = "0x400685E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB4")]
    private float _currentNormalizedSpeed;

    [Token(Token = "0x400685F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    private float _goInDurationSeconds;

    [Token(Token = "0x4006860")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xBC")]
    private float _goOutDurationSeconds;

    [Token(Token = "0x4006861")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
    private bool _soundStarted;

    [Token(Token = "0x4006862")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xC8")]
    private SpectatorBtrEnvironmentSync _spectatorBtrEnvironmentSync;

    [Token(Token = "0x4006863")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xD0")]
    private Action _unsubscribeOnDestroy;

    [Token(Token = "0x170010FD")]
    public bool IsInitialized
    {
        [Token(Token = "0x6006FCC")]
        [Address(RVA = "0xBD0070", Offset = "0xBCEA70", VA = "0x180BD0070")]
        get
        {
            // Reimplemented token=0x06006FCC nativeRVA=0xBD0070.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._initialized;
        }
    }

    [Token(Token = "0x6006FCD")]
    [Address(RVA = "0x21B8C70", Offset = "0x21B7670", VA = "0x1821B8C70")]
    public void Initialize(BTRView btrView, float goInDurationMs, float goOutDurationMs)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FCD token=0x6006FCD RVA=0x21B8C70");
    }

    [Token(Token = "0x6006FCE")]
    [Address(RVA = "0x21B97B0", Offset = "0x21B81B0", VA = "0x1821B97B0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FCE token=0x6006FCE RVA=0x21B97B0");
    }

    [Token(Token = "0x6006FCF")]
    [Address(RVA = "0x21B97D0", Offset = "0x21B81D0", VA = "0x1821B97D0")]
    private void StartSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FCF token=0x6006FCF RVA=0x21B97D0");
    }

    [Token(Token = "0x6006FD0")]
    [Address(RVA = "0x21B9860", Offset = "0x21B8260", VA = "0x1821B9860")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FD0 token=0x6006FD0 RVA=0x21B9860");
    }

    [Token(Token = "0x6006FD1")]
    [Address(RVA = "0x21B9E80", Offset = "0x21B8880", VA = "0x1821B9E80")]
    private void OnReadyToDeparture(BtrReadyToDepartureEvent readyToDepartureEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FD1 token=0x6006FD1 RVA=0x21B9E80");
    }

    [Token(Token = "0x6006FD2")]
    [Address(RVA = "0x21BA130", Offset = "0x21B8B30", VA = "0x1821BA130")]
    private void SetAirHornSourceEnvironment(EnvironmentType environment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FD2 token=0x6006FD2 RVA=0x21BA130");
    }

    [Token(Token = "0x6006FD3")]
    [Address(RVA = "0x21BA290", Offset = "0x21B8C90", VA = "0x1821BA290")]
    private void SetDoorsEnvironment(EnvironmentType environment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FD3 token=0x6006FD3 RVA=0x21BA290");
    }

    [Token(Token = "0x6006FD4")]
    [Address(RVA = "0x21BA3A0", Offset = "0x21B8DA0", VA = "0x1821BA3A0")]
    private void SetRadioMuteState(EnvironmentType environment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FD4 token=0x6006FD4 RVA=0x21BA3A0");
    }

    [Token(Token = "0x6006FD5")]
    [Address(RVA = "0x21BA400", Offset = "0x21B8E00", VA = "0x1821BA400")]
    private float CalculateNormalizedSpeed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FD5 token=0x6006FD5 RVA=0x21BA400");
    }

    [Token(Token = "0x6006FD6")]
    [Address(RVA = "0x21BA430", Offset = "0x21B8E30", VA = "0x1821BA430")]
    private void Subscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FD6 token=0x6006FD6 RVA=0x21BA430");
    }

    [Token(Token = "0x6006FD7")]
    [Address(RVA = "0x21BA710", Offset = "0x21B9110", VA = "0x1821BA710")]
    private void Unsubscribe()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FD7 token=0x6006FD7 RVA=0x21BA710");
    }

    [Token(Token = "0x6006FD8")]
    [Address(RVA = "0x21BA7A0", Offset = "0x21B91A0", VA = "0x1821BA7A0")]
    private void OnBtrPauseMoveChanged(BtrPauseMoveEvent moveEvent)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FD8 token=0x6006FD8 RVA=0x21BA7A0");
    }

    [Token(Token = "0x6006FD9")]
    [Address(RVA = "0x21BAA20", Offset = "0x21B9420", VA = "0x1821BAA20")]
    public void TransitToEnvironment(
        EnvironmentType environment,
        [Optional] [DefaultParameterValue(false)] bool fast,
        [Optional] Action callback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FD9 token=0x6006FD9 RVA=0x21BAA20");
    }

    [Token(Token = "0x6006FDA")]
    [Address(RVA = "0x21BAA80", Offset = "0x21B9480", VA = "0x1821BAA80")]
    private float GetEnvironmentTransitionDuration(EnvironmentType environment, bool fast)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FDA token=0x6006FDA RVA=0x21BAA80");
    }

    [Token(Token = "0x6006FDB")]
    [Address(RVA = "0x21BAAB0", Offset = "0x21B94B0", VA = "0x1821BAAB0")]
    public void NotifyTargetBtrTransition(ObservedPlayerView player, bool fast)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FDB token=0x6006FDB RVA=0x21BAAB0");
    }

    [Token(Token = "0x6006FDC")]
    [Address(RVA = "0x21BABE0", Offset = "0x21B95E0", VA = "0x1821BABE0")]
    public void EndObservedPassengerTransition(ObservedPlayerView player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FDC token=0x6006FDC RVA=0x21BABE0");
    }

    [Token(Token = "0x6006FDD")]
    [Address(RVA = "0x21BAD10", Offset = "0x21B9710", VA = "0x1821BAD10")]
    private void TransitToEnvironmentInternal(EnvironmentType environment, float time, [Optional] Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FDD token=0x6006FDD RVA=0x21BAD10");
    }

    [Token(Token = "0x6006FDE")]
    [Address(RVA = "0x21BB210", Offset = "0x21B9C10", VA = "0x1821BB210")]
    [IteratorStateMachine(typeof(_003CTransitionCoroutine_003Ed__45))]
    private IEnumerator TransitionCoroutine(EnvironmentType environment, float transitionTime, [Optional] Action callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FDE token=0x6006FDE RVA=0x21BB210");
    }

    [Token(Token = "0x6006FDF")]
    [Address(RVA = "0x21BB340", Offset = "0x21B9D40", VA = "0x1821BB340")]
    private void UpdateParams(IVolumeControl inControl, IVolumeControl outControl, EnvironmentType environment, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FDF token=0x6006FDF RVA=0x21BB340");
    }

    [Token(Token = "0x6006FE0")]
    [Address(RVA = "0x21BB3F0", Offset = "0x21B9DF0", VA = "0x1821BB3F0")]
    private void StopTransitionCoroutine()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FE0 token=0x6006FE0 RVA=0x21BB3F0");
    }

    [Token(Token = "0x6006FE1")]
    [Address(RVA = "0x21BB470", Offset = "0x21B9E70", VA = "0x1821BB470")]
    public void UpdateBtrAudioRoom(EnvironmentType environment, IPlayer player, int? btrBotID)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FE1 token=0x6006FE1 RVA=0x21BB470");
    }

    [Token(Token = "0x6006FE2")]
    [Address(RVA = "0x21BB620", Offset = "0x21BA020", VA = "0x1821BB620")]
    private void UpdateBtrAudioRoom(EnvironmentType environment, IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FE2 token=0x6006FE2 RVA=0x21BB620");
    }

    [Token(Token = "0x6006FE3")]
    [Address(RVA = "0x21BB7F0", Offset = "0x21BA1F0", VA = "0x1821BB7F0")]
    public void SyncSpectatorListenerRoom(EnvironmentType environment, IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FE3 token=0x6006FE3 RVA=0x21BB7F0");
    }

    [Token(Token = "0x6006FE4")]
    [Address(RVA = "0x21BB9F0", Offset = "0x21BA3F0", VA = "0x1821BB9F0")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FE4 token=0x6006FE4 RVA=0x21BB9F0");
    }

    [Token(Token = "0x6006FE5")]
    [Address(RVA = "0x21BBCA0", Offset = "0x21BA6A0", VA = "0x1821BBCA0")]
    public BtrSoundController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FE5 token=0x6006FE5 RVA=0x21BBCA0");
    }

    [Token(Token = "0x6006FE6")]
    [Address(RVA = "0xDE4C20", Offset = "0xDE3620", VA = "0x180DE4C20")]
    [CompilerGenerated]
    private void _003CStartSound_003Eb__30_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FE6 token=0x6006FE6 RVA=0xDE4C20");
    }
}

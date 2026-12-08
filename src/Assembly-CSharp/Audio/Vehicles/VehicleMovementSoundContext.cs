// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.Vehicles.BTR;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.Vehicles;

[Token(Token = "0x20010F5")]
public class VehicleMovementSoundContext : MonoBehaviour, IVehicleSoundContext, IDisposable, IVolumeControl, IRotationTracker
{
    [Token(Token = "0x4006808")]
    private const float ACCELERATION_MIN_THRESHOLD = 0.2f;

    [Token(Token = "0x4006809")]
    private const float ACCELERATION_MAX_THRESHOLD = 0.7f;

    [Token(Token = "0x400680A")]
    private const float ACCEL_CLIP_COOLDOWN = 1f;

    [Token(Token = "0x400680B")]
    private const float CHANGE_SPEED_ACCUMULATION_TIME = 0.1f;

    [Token(Token = "0x400680C")]
    [FieldOffset(Offset = "0x20")]
    [Header("Audio Settings")]
    [Range(0f, 1f)]
    public float OverallVolume;

    [Token(Token = "0x400680D")]
    [FieldOffset(Offset = "0x24")]
    [Range(0f, 1f)]
    public float EngineVolume;

    [Token(Token = "0x400680E")]
    [FieldOffset(Offset = "0x28")]
    [Range(0f, 1f)]
    public float MovementVolume;

    [Token(Token = "0x400680F")]
    [FieldOffset(Offset = "0x2C")]
    [Range(0f, 1f)]
    public float AccelerationVolume;

    [Token(Token = "0x4006810")]
    [FieldOffset(Offset = "0x30")]
    [Range(0f, 1f)]
    public float ImpactVolume;

    [Token(Token = "0x4006811")]
    [FieldOffset(Offset = "0x34")]
    [Range(256f, 64f)]
    [SerializeField]
    private int _priority;

    [Token(Token = "0x4006812")]
    [FieldOffset(Offset = "0x38")]
    [Space]
    [SerializeField]
    private float _pitchMultiplier;

    [Token(Token = "0x4006813")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _lowPitchMax;

    [Token(Token = "0x4006814")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _highPitchMultiplier;

    [Token(Token = "0x4006815")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    private float _minRolloffDistance;

    [Token(Token = "0x4006816")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private float _maxRolloffDistance;

    [Token(Token = "0x4006817")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private float _dopplerLevel;

    [Token(Token = "0x4006818")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private float _slopeMultiplier;

    [Token(Token = "0x4006819")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    private float _maxUphillPitchFactor;

    [Token(Token = "0x400681A")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private float _maxDownhillPitchFactor;

    [Token(Token = "0x400681B")]
    [FieldOffset(Offset = "0x60")]
    [Space]
    [SerializeField]
    private AudioMixerGroup _mixerGroup;

    [Token(Token = "0x400681C")]
    [FieldOffset(Offset = "0x68")]
    [Space]
    [SerializeField]
    private AnimationCurve _enginePitchCurve;

    [Token(Token = "0x400681D")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private AnimationCurve _movementVolumeCurve;

    [Token(Token = "0x400681E")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    private AnimationCurve _accelPitchCurve;

    [Token(Token = "0x400681F")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    private AnimationCurve _rolloffCurve;

    [Token(Token = "0x4006820")]
    [FieldOffset(Offset = "0x88")]
    [Space]
    [SerializeField]
    private VehicleMovementSoundContainer _soundContainer;

    [Token(Token = "0x4006821")]
    [FieldOffset(Offset = "0x90")]
    [Space]
    [Header("Vehicle Audio Source")]
    [SerializeField]
    private AudioSource _lowEngineRpmLoopSource;

    [Token(Token = "0x4006822")]
    [FieldOffset(Offset = "0x98")]
    [SerializeField]
    private AudioSource _highEngineRpmLoopSource;

    [Token(Token = "0x4006823")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private AudioSource _lowSpeedMovementLoopSource;

    [Token(Token = "0x4006824")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private AudioSource _highSpeedMovementLoopSource;

    [Token(Token = "0x4006825")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private AudioSource _accelerationSoundsSource;

    [Token(Token = "0x4006826")]
    [FieldOffset(Offset = "0xB8")]
    [SerializeField]
    private AudioSource _oneShotSoundsSource;

    [Token(Token = "0x4006827")]
    [FieldOffset(Offset = "0xC0")]
    private VehicleSoundAbstractState _stopState;

    [Token(Token = "0x4006828")]
    [FieldOffset(Offset = "0xC8")]
    private VehicleSoundAbstractState _startState;

    [Token(Token = "0x4006829")]
    [FieldOffset(Offset = "0xD0")]
    private VehicleSoundAbstractState _idleState;

    [Token(Token = "0x400682A")]
    [FieldOffset(Offset = "0xD8")]
    private VehicleSoundAbstractState _runningState;

    [Token(Token = "0x400682B")]
    [FieldOffset(Offset = "0xE0")]
    private VehicleSoundAbstractState _currentState;

    [Token(Token = "0x400682C")]
    [FieldOffset(Offset = "0xE8")]
    private readonly Dictionary<EVehicleMovementStatus, VehicleSoundAbstractState> _states;

    [Token(Token = "0x400682D")]
    [FieldOffset(Offset = "0xF0")]
    private float _baseVolume;

    [Token(Token = "0x400682E")]
    [FieldOffset(Offset = "0xF4")]
    private float _currentNormalizedSpeed;

    [Token(Token = "0x400682F")]
    [FieldOffset(Offset = "0xF8")]
    private float _prevNormalizedSpeed;

    [Token(Token = "0x4006830")]
    [FieldOffset(Offset = "0xFC")]
    private float _normalizedAcceleration;

    [Token(Token = "0x4006831")]
    [FieldOffset(Offset = "0x100")]
    private float _maxSpeed;

    [Token(Token = "0x4006832")]
    [FieldOffset(Offset = "0x104")]
    private float _elapsedTime;

    [Token(Token = "0x4006833")]
    [FieldOffset(Offset = "0x108")]
    private float _accumulatedSpeedChange;

    [Token(Token = "0x4006834")]
    [FieldOffset(Offset = "0x10C")]
    private float _nextAccelPlayingTime;

    [Token(Token = "0x4006835")]
    [FieldOffset(Offset = "0x110")]
    private float _nextImpactSoundPlayingTime;

    [Token(Token = "0x4006836")]
    [FieldOffset(Offset = "0x114")]
    private readonly Vector2 _highSpeedFadeVolumeRange;

    [Token(Token = "0x4006837")]
    [FieldOffset(Offset = "0x11C")]
    private readonly Vector2 _randomPitchRange;

    [Token(Token = "0x4006838")]
    [FieldOffset(Offset = "0x124")]
    private readonly Vector2 _randomImpactsCooldownRange;

    [Token(Token = "0x4006839")]
    [FieldOffset(Offset = "0x12C")]
    private readonly Vector2 _impactsVolumeRange;

    [Token(Token = "0x400683A")]
    [FieldOffset(Offset = "0x134")]
    private readonly Vector2 _breakVolumeRange;

    [Token(Token = "0x400683B")]
    [FieldOffset(Offset = "0x13C")]
    private float _targetRotationX;

    [Token(Token = "0x400683C")]
    [FieldOffset(Offset = "0x140")]
    private float _initialRotationY;

    [Token(Token = "0x400683D")]
    [FieldOffset(Offset = "0x144")]
    private float _slopeFactor;

    [Token(Token = "0x400683E")]
    [FieldOffset(Offset = "0x148")]
    private List<AudioSource> _loopSources;

    [Token(Token = "0x400683F")]
    [FieldOffset(Offset = "0x150")]
    [CompilerGenerated]
    private EVehicleMovementStatus CurrentStatus__BackingField;

    [Token(Token = "0x170010F5")]
    public EVehicleMovementStatus CurrentStatus
    {
        [Token(Token = "0x6006F92")]
        [Address(RVA = "0x10E6770", Offset = "0x10E5170", VA = "0x1810E6770")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006F92 nativeRVA=0x10E6770.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CurrentStatus__BackingField;
        }
        [Token(Token = "0x6006F93")]
        [Address(RVA = "0x21B5730", Offset = "0x21B4130", VA = "0x1821B5730")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006F93 nativeRVA=0x21B5730.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CurrentStatus__BackingField = value;
        }
    }

    [Token(Token = "0x170010F6")]
    public float MaxAllowedVolume
    {
        [Token(Token = "0x6006F94")]
        [Address(RVA = "0x21B5740", Offset = "0x21B4140", VA = "0x1821B5740")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F94 token=0x6006F94 RVA=0x21B5740"); }
    }

    [Token(Token = "0x6006F95")]
    [Address(RVA = "0x21B5750", Offset = "0x21B4150", VA = "0x1821B5750")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F95 token=0x6006F95 RVA=0x21B5750");
    }

    [Token(Token = "0x6006F96")]
    [Address(RVA = "0x21B5910", Offset = "0x21B4310", VA = "0x1821B5910", Slot = "4")]
    public void SetSpatialBlend(float spatialBlend)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F96 token=0x6006F96 RVA=0x21B5910");
    }

    [Token(Token = "0x6006F97")]
    [Address(RVA = "0x21B59C0", Offset = "0x21B43C0", VA = "0x1821B59C0")]
    private void CollectLoopSources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F97 token=0x6006F97 RVA=0x21B59C0");
    }

    [Token(Token = "0x6006F98")]
    [Address(RVA = "0x21B5AA0", Offset = "0x21B44A0", VA = "0x1821B5AA0", Slot = "10")]
    public void SetBaseVolume(float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F98 token=0x6006F98 RVA=0x21B5AA0");
    }

    [Token(Token = "0x6006F99")]
    [Address(RVA = "0x16FE9D0", Offset = "0x16FD3D0", VA = "0x1816FE9D0", Slot = "6")]
    public void SetMaxSpeed(float speed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F99 token=0x6006F99 RVA=0x16FE9D0");
    }

    [Token(Token = "0x6006F9A")]
    [Address(RVA = "0x21B5AC0", Offset = "0x21B44C0", VA = "0x1821B5AC0", Slot = "7")]
    public void UpdateSpeed(float speed, float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F9A token=0x6006F9A RVA=0x21B5AC0");
    }

    [Token(Token = "0x6006F9B")]
    [Address(RVA = "0x21B5B60", Offset = "0x21B4560", VA = "0x1821B5B60", Slot = "8")]
    public void SetPriority(int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F9B token=0x6006F9B RVA=0x21B5B60");
    }

    [Token(Token = "0x6006F9C")]
    [Address(RVA = "0x21B5BE0", Offset = "0x21B45E0", VA = "0x1821B5BE0", Slot = "11")]
    public void UpdateRotation(float rotationAngle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F9C token=0x6006F9C RVA=0x21B5BE0");
    }

    [Token(Token = "0x6006F9D")]
    [Address(RVA = "0x21B5BF0", Offset = "0x21B45F0", VA = "0x1821B5BF0")]
    private void UpdateAcceleration(float dt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F9D token=0x6006F9D RVA=0x21B5BF0");
    }

    [Token(Token = "0x6006F9E")]
    [Address(RVA = "0x21B5C60", Offset = "0x21B4660", VA = "0x1821B5C60")]
    private void InitStates()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F9E token=0x6006F9E RVA=0x21B5C60");
    }

    [Token(Token = "0x6006F9F")]
    [Address(RVA = "0x21B61E0", Offset = "0x21B4BE0", VA = "0x1821B61E0")]
    internal void StartVehicleSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F9F token=0x6006F9F RVA=0x21B61E0");
    }

    [Token(Token = "0x6006FA0")]
    [Address(RVA = "0x21B6270", Offset = "0x21B4C70", VA = "0x1821B6270")]
    internal void PlayRunningStartAccelSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FA0 token=0x6006FA0 RVA=0x21B6270");
    }

    [Token(Token = "0x6006FA1")]
    [Address(RVA = "0x21B6310", Offset = "0x21B4D10", VA = "0x1821B6310")]
    internal void TryPlayRunningAccelerationSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FA1 token=0x6006FA1 RVA=0x21B6310");
    }

    [Token(Token = "0x6006FA2")]
    [Address(RVA = "0x21B64B0", Offset = "0x21B4EB0", VA = "0x1821B64B0")]
    internal void PlayBreakSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FA2 token=0x6006FA2 RVA=0x21B64B0");
    }

    [Token(Token = "0x6006FA3")]
    [Address(RVA = "0x21B65A0", Offset = "0x21B4FA0", VA = "0x1821B65A0")]
    internal void TryPlaySuspensionImpactSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FA3 token=0x6006FA3 RVA=0x21B65A0");
    }

    [Token(Token = "0x6006FA4")]
    [Address(RVA = "0x21B6800", Offset = "0x21B5200", VA = "0x1821B6800")]
    internal EVehicleMovementStatus RunState(EVehicleMovementStatus nextStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FA4 token=0x6006FA4 RVA=0x21B6800");
    }

    [Token(Token = "0x6006FA5")]
    [Address(RVA = "0x21B69D0", Offset = "0x21B53D0", VA = "0x1821B69D0")]
    private void StartSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FA5 token=0x6006FA5 RVA=0x21B69D0");
    }

    [Token(Token = "0x6006FA6")]
    [Address(RVA = "0x21B6D60", Offset = "0x21B5760", VA = "0x1821B6D60")]
    internal void UpdateParametersBySpeed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FA6 token=0x6006FA6 RVA=0x21B6D60");
    }

    [Token(Token = "0x6006FA7")]
    [Address(RVA = "0x21B7120", Offset = "0x21B5B20", VA = "0x1821B7120")]
    private float CalculateSlopeFactor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FA7 token=0x6006FA7 RVA=0x21B7120");
    }

    [Token(Token = "0x6006FA8")]
    [Address(RVA = "0x21B71E0", Offset = "0x21B5BE0", VA = "0x1821B71E0")]
    internal void StopAllSources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FA8 token=0x6006FA8 RVA=0x21B71E0");
    }

    [Token(Token = "0x6006FA9")]
    [Address(RVA = "0x21B7560", Offset = "0x21B5F60", VA = "0x1821B7560")]
    private float QuadraticInterpolation(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FA9 token=0x6006FA9 RVA=0x21B7560");
    }

    [Token(Token = "0x6006FAA")]
    [Address(RVA = "0x21B7580", Offset = "0x21B5F80", VA = "0x1821B7580")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FAA token=0x6006FAA RVA=0x21B7580");
    }

    [Token(Token = "0x6006FAB")]
    [Address(RVA = "0x21B75B0", Offset = "0x21B5FB0", VA = "0x1821B75B0")]
    private void SetUpAudioSource(ref AudioSource source, AudioClip clip, bool loop = true, bool playOnAwake = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FAB token=0x6006FAB RVA=0x21B75B0");
    }

    [Token(Token = "0x6006FAC")]
    [Address(RVA = "0x21B78F0", Offset = "0x21B62F0", VA = "0x1821B78F0")]
    private void UpdateDoppler()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FAC token=0x6006FAC RVA=0x21B78F0");
    }

    [Token(Token = "0x6006FAD")]
    [Address(RVA = "0x21B7970", Offset = "0x21B6370", VA = "0x1821B7970")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FAD token=0x6006FAD RVA=0x21B7970");
    }

    [Token(Token = "0x6006FAE")]
    [Address(RVA = "0x21B7970", Offset = "0x21B6370", VA = "0x1821B7970", Slot = "9")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FAE token=0x6006FAE RVA=0x21B7970");
    }

    [Token(Token = "0x6006FAF")]
    [Address(RVA = "0x21B7980", Offset = "0x21B6380", VA = "0x1821B7980")]
    public VehicleMovementSoundContext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006FAF token=0x6006FAF RVA=0x21B7980");
    }
}

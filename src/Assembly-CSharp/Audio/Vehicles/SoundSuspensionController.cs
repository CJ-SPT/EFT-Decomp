// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.Vehicles.BTR;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.Vehicles;

[Token(Token = "0x20010F1")]
public class SoundSuspensionController : MonoBehaviour, ISoundSuspensionController
{
    [Token(Token = "0x40067F3")]
    private const float FORCE_MAGNITUDE_DIVIDER = 10000f;

    [Token(Token = "0x40067F4")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private float _volumeMult;

    [Token(Token = "0x40067F5")]
    [FieldOffset(Offset = "0x24")]
    [SerializeField]
    private float _playingTimeThreshold;

    [Token(Token = "0x40067F6")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private SoundSuspensionImpactSoundPlayer[] _impactSoundPlayers;

    [Token(Token = "0x40067F7")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private VehicleMovementSoundContainer _indoorSoundContainer;

    [Token(Token = "0x40067F8")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private VehicleMovementSoundContainer _outdoorSoundContainer;

    [Token(Token = "0x40067F9")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private Vector2 _randomPitchRange;

    [Token(Token = "0x40067FA")]
    [FieldOffset(Offset = "0x48")]
    private EnvironmentType _currentEnvironment;

    [Token(Token = "0x40067FB")]
    [FieldOffset(Offset = "0x50")]
    private AudioMixerGroup _currentMixerGroup;

    [Token(Token = "0x170010F2")]
    public float PlayingTimeThresholdSeconds
    {
        [Token(Token = "0x6006F7C")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0", Slot = "4")]
        get
        {
            // Reimplemented token=0x06006F7C nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._playingTimeThreshold;
        }
    }

    [Token(Token = "0x6006F7D")]
    [Address(RVA = "0x21B4740", Offset = "0x21B3140", VA = "0x1821B4740")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F7D token=0x6006F7D RVA=0x21B4740");
    }

    [Token(Token = "0x6006F7E")]
    [Address(RVA = "0x21B4870", Offset = "0x21B3270", VA = "0x1821B4870", Slot = "5")]
    public void SetEnvironment(EnvironmentType environment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F7E token=0x6006F7E RVA=0x21B4870");
    }

    [Token(Token = "0x6006F7F")]
    [Address(RVA = "0x21B4920", Offset = "0x21B3320", VA = "0x1821B4920", Slot = "6")]
    public AudioClip GetImpactClip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F7F token=0x6006F7F RVA=0x21B4920");
    }

    [Token(Token = "0x6006F80")]
    [Address(RVA = "0x21B4A20", Offset = "0x21B3420", VA = "0x1821B4A20", Slot = "7")]
    public float CalculateVolume(float forceMagnitude)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F80 token=0x6006F80 RVA=0x21B4A20");
    }

    [Token(Token = "0x6006F81")]
    [Address(RVA = "0x21B4A50", Offset = "0x21B3450", VA = "0x1821B4A50", Slot = "8")]
    public float GetRandomPitch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F81 token=0x6006F81 RVA=0x21B4A50");
    }

    [Token(Token = "0x6006F82")]
    [Address(RVA = "0x21B4A70", Offset = "0x21B3470", VA = "0x1821B4A70", Slot = "9")]
    public bool IsOutOfRange(Vector3 position, int sqrRolloff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F82 token=0x6006F82 RVA=0x21B4A70");
    }

    [Token(Token = "0x6006F83")]
    [Address(RVA = "0x21B4B40", Offset = "0x21B3540", VA = "0x1821B4B40")]
    public void UpdateImpactPlayers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F83 token=0x6006F83 RVA=0x21B4B40");
    }

    [Token(Token = "0x6006F84")]
    [Address(RVA = "0x21B4BC0", Offset = "0x21B35C0", VA = "0x1821B4BC0")]
    private AudioMixerGroup GetMixerByEnvironment()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F84 token=0x6006F84 RVA=0x21B4BC0");
    }

    [Token(Token = "0x6006F85")]
    [Address(RVA = "0x21B4C30", Offset = "0x21B3630", VA = "0x1821B4C30")]
    public SoundSuspensionController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F85 token=0x6006F85 RVA=0x21B4C30");
    }
}

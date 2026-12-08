// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.Effects;

[Serializable]
[Token(Token = "0x200112F")]
public sealed class ZombieInfectionHearingPreset : HearingPreset
{
    [Token(Token = "0x400693F")]
    [FieldOffset(Offset = "0x18")]
    [Tooltip("Played once when the infection starts accumulating.")]
    [SerializeField]
    private AudioClip _startClip;

    [Token(Token = "0x4006940")]
    [FieldOffset(Offset = "0x20")]
    [Tooltip("Heartbeat pitch by apply progress. 1 is the clip base tempo")]
    [SerializeField]
    private AnimationCurve _heartbeatPitchCurve;

    [Token(Token = "0x4006941")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float _heartbeatVolume;

    [Token(Token = "0x4006942")]
    [FieldOffset(Offset = "0x2C")]
    [SerializeField]
    private float _heartbeatFadeOut;

    [Token(Token = "0x4006943")]
    [FieldOffset(Offset = "0x30")]
    [Tooltip("World lowpass frequency in Hz by apply progress from 0 to 1. The last key is held while the effect is active.")]
    [SerializeField]
    private AnimationCurve _lowpassCurve;

    [Token(Token = "0x4006944")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Highpass frequency in Hz by apply progress from 0 to 1. The last key is held while the effect is active.")]
    [SerializeField]
    private AnimationCurve _highpassCurve;

    [Token(Token = "0x4006945")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private float _highpassResonance;

    [Token(Token = "0x4006946")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("Head pain and psycho sounds played at random intervals.")]
    [SerializeField]
    private AudioClip[] _psychoClips;

    [Token(Token = "0x4006947")]
    [FieldOffset(Offset = "0x50")]
    [Tooltip("Random delay between psycho sounds, seconds: x is min, y is max.")]
    [SerializeField]
    private Vector2 _psychoDelay;

    [Token(Token = "0x4006948")]
    [FieldOffset(Offset = "0x58")]
    [Tooltip("Interval between coughs while the infection is accumulating, seconds.")]
    [SerializeField]
    private float _coughInterval;

    [Token(Token = "0x1700111F")]
    public AudioClip StartClip
    {
        [Token(Token = "0x600712B")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600712B nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._startClip;
        }
    }

    [Token(Token = "0x17001120")]
    public AnimationCurve HeartbeatPitchCurve
    {
        [Token(Token = "0x600712C")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600712C nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._heartbeatPitchCurve;
        }
    }

    [Token(Token = "0x17001121")]
    public float HeartbeatVolume
    {
        [Token(Token = "0x600712D")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get
        {
            // Reimplemented token=0x0600712D nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._heartbeatVolume;
        }
    }

    [Token(Token = "0x17001122")]
    public float HeartbeatFadeOut
    {
        [Token(Token = "0x600712E")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        get
        {
            // Reimplemented token=0x0600712E nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._heartbeatFadeOut;
        }
    }

    [Token(Token = "0x17001123")]
    public AnimationCurve LowpassCurve
    {
        [Token(Token = "0x600712F")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600712F nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lowpassCurve;
        }
    }

    [Token(Token = "0x17001124")]
    public AnimationCurve HighpassCurve
    {
        [Token(Token = "0x6007130")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06007130 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._highpassCurve;
        }
    }

    [Token(Token = "0x17001125")]
    public float HighpassResonance
    {
        [Token(Token = "0x6007131")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get
        {
            // Reimplemented token=0x06007131 nativeRVA=0x715F40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._highpassResonance;
        }
    }

    [Token(Token = "0x17001126")]
    public AudioClip[] PsychoClips
    {
        [Token(Token = "0x6007132")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x06007132 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._psychoClips;
        }
    }

    [Token(Token = "0x17001127")]
    public Vector2 PsychoDelay
    {
        [Token(Token = "0x6007133")]
        [Address(RVA = "0xEE3F90", Offset = "0xEE2990", VA = "0x180EE3F90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007133 token=0x6007133 RVA=0xEE3F90"); }
    }

    [Token(Token = "0x17001128")]
    public float CoughInterval
    {
        [Token(Token = "0x6007134")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        get
        {
            // Reimplemented token=0x06007134 nativeRVA=0x927B40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._coughInterval;
        }
    }

    [Token(Token = "0x6007135")]
    [Address(RVA = "0x21CE1F0", Offset = "0x21CCBF0", VA = "0x1821CE1F0", Slot = "4")]
    public override void Preload()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007135 token=0x6007135 RVA=0x21CE1F0");
    }

    [Token(Token = "0x6007136")]
    [Address(RVA = "0x21CE350", Offset = "0x21CCD50", VA = "0x1821CE350")]
    public ZombieInfectionHearingPreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007136 token=0x6007136 RVA=0x21CE350");
    }
}

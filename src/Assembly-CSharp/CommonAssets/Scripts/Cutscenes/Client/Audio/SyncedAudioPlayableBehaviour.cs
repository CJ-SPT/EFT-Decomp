// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Playables;

namespace CommonAssets.Scripts.Cutscenes.Client.Audio;

[Token(Token = "0x20015FD")]
public class SyncedAudioPlayableBehaviour : PlayableBehaviour
{
    [Token(Token = "0x40083F6")]
    private const float DESYNC_THRESHOLD = 0.05f;

    [Token(Token = "0x40083F7")]
    private const float DESYNC_STABLE_DURATION = 0.2f;

    [Token(Token = "0x40083F8")]
    private const float SMOOTH_CORRECTION_THRESHOLD = 0.12f;

    [Token(Token = "0x40083F9")]
    private const float AGGRESSIVE_CORRECTION_THRESHOLD = 0.25f;

    [Token(Token = "0x40083FA")]
    private const int FRAME_TIME_SAMPLE_COUNT = 10;

    [Token(Token = "0x40083FB")]
    private const float FREEZE_DETECTION_MULTIPLIER = 10f;

    [Token(Token = "0x40083FC")]
    private const float FREEZE_COOLDOWN_DURATION = 0.5f;

    [Token(Token = "0x40083FD")]
    private const float HARD_RESYNC_COOLDOWN_DURATION = 0.5f;

    [Token(Token = "0x40083FE")]
    private const float FREEZE_GRACE_PERIOD = 0.5f;

    [Token(Token = "0x40083FF")]
    private const float TIMELINE_JUMP_MULTIPLIER = 5f;

    [Token(Token = "0x4008400")]
    private const float TIMELINE_JUMP_MIN_THRESHOLD = 0.1f;

    [Token(Token = "0x4008401")]
    private const float NO_TIMESTAMP = -1f;

    [Token(Token = "0x4008402")]
    private const int WARMUP_FRAMES = 10;

    [Token(Token = "0x4008403")]
    private const float MIN_PITCH_ADJUSTMENT = 0.005f;

    [Token(Token = "0x4008404")]
    private const float MAX_PITCH_ADJUSTMENT = 0.02f;

    [Token(Token = "0x4008405")]
    private const float AGGRESSIVE_PITCH_AHEAD = 1.05f;

    [Token(Token = "0x4008406")]
    private const float AGGRESSIVE_PITCH_BEHIND = 0.95f;

    [Token(Token = "0x4008407")]
    private const float NORMAL_PITCH = 1f;

    [Token(Token = "0x4008408")]
    private const float SMOOTH_PITCH_LERP_SPEED = 0.4f;

    [Token(Token = "0x4008409")]
    private const float AGGRESSIVE_PITCH_LERP_SPEED = 0.7f;

    [Token(Token = "0x400840A")]
    private const float PITCH_RESET_LERP_SPEED = 0.2f;

    [Token(Token = "0x400840B")]
    private const float NEAR_CLIP_END_THRESHOLD = 0.05f;

    [Token(Token = "0x400840C")]
    private const float PITCH_RESET_THRESHOLD = 0.001f;

    [Token(Token = "0x400840D")]
    private const float SHORT_CLIP_THRESHOLD = 5f;

    [Token(Token = "0x400840E")]
    private const float REFERENCE_FPS = 60f;

    [Token(Token = "0x400840F")]
    private const float DEFAULT_FRAME_TIME = 1f / 60f;

    [Token(Token = "0x4008410")]
    private const float MAX_FRAME_TIME_FOR_TRACKING = 1f;

    [Token(Token = "0x4008411")]
    private const float STABLE_PERIOD_HYSTERESIS_MULTIPLIER = 1.5f;

    [Token(Token = "0x4008412")]
    private const float SHORT_CLIP_ADAPTIVE_THRESHOLD_MIN = 0.6f;

    [Token(Token = "0x4008413")]
    private const float LOOP_WRAP_THRESHOLD_SHORT_CLIP = 10f;

    [Token(Token = "0x4008414")]
    private const float LOOP_WRAP_THRESHOLD_SHORT = 0.3f;

    [Token(Token = "0x4008415")]
    private const float LOOP_WRAP_THRESHOLD_LONG = 0.5f;

    [Token(Token = "0x4008416")]
    private const float CLIP_END_EPSILON_PERCENT = 0.01f;

    [Token(Token = "0x4008417")]
    private const float CLIP_END_EPSILON_ABSOLUTE_MIN = 0.001f;

    [Token(Token = "0x4008418")]
    [FieldOffset(Offset = "0x10")]
    private AudioSource _audioSource;

    [Token(Token = "0x4008419")]
    [FieldOffset(Offset = "0x18")]
    private bool _isPlaying;

    [Token(Token = "0x400841A")]
    [FieldOffset(Offset = "0x20")]
    private double _previousTime;

    [Token(Token = "0x400841B")]
    [FieldOffset(Offset = "0x28")]
    private int _framesSinceReady;

    [Token(Token = "0x400841C")]
    [FieldOffset(Offset = "0x2C")]
    private float _realTimeAtPlayStart;

    [Token(Token = "0x400841D")]
    [FieldOffset(Offset = "0x30")]
    private bool _hasStartedPlaying;

    [Token(Token = "0x400841E")]
    [FieldOffset(Offset = "0x34")]
    private float _lastFrameRealTime;

    [Token(Token = "0x400841F")]
    [FieldOffset(Offset = "0x38")]
    private int _frameTimeIndex;

    [Token(Token = "0x4008420")]
    [FieldOffset(Offset = "0x3C")]
    private float _averageFrameTime;

    [Token(Token = "0x4008421")]
    [FieldOffset(Offset = "0x40")]
    private readonly float[] _recentFrameTimes;

    [Token(Token = "0x4008422")]
    [FieldOffset(Offset = "0x48")]
    private float _lastFreezeTime;

    [Token(Token = "0x4008423")]
    [FieldOffset(Offset = "0x4C")]
    private float _lastHardResyncTime;

    [Token(Token = "0x4008424")]
    [FieldOffset(Offset = "0x50")]
    private float _syncStableUntil;

    [Token(Token = "0x4008425")]
    [FieldOffset(Offset = "0x54")]
    private float _nextAllowedLargeDeltaLogTime;

    [Token(Token = "0x4008426")]
    [FieldOffset(Offset = "0x58")]
    private float _nextAllowedDesyncLogTime;

    [Token(Token = "0x4008427")]
    [FieldOffset(Offset = "0x5C")]
    private float _cachedAdaptiveThreshold;

    [Token(Token = "0x4008428")]
    [FieldOffset(Offset = "0x60")]
    private bool _gracePeriodLogged;

    [Token(Token = "0x4008429")]
    [FieldOffset(Offset = "0x68")]
    public AudioClip clip;

    [Token(Token = "0x400842A")]
    [FieldOffset(Offset = "0x70")]
    public AudioMixerGroup mixerGroup;

    [Token(Token = "0x400842B")]
    [FieldOffset(Offset = "0x78")]
    public float volume;

    [Token(Token = "0x400842C")]
    [FieldOffset(Offset = "0x7C")]
    public bool loop;

    [Token(Token = "0x6008DA7")]
    [Address(RVA = "0x2474C60", Offset = "0x2473660", VA = "0x182474C60", Slot = "15")]
    public override void OnPlayableCreate(Playable playable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DA7 token=0x6008DA7 RVA=0x2474C60");
    }

    [Token(Token = "0x6008DA8")]
    [Address(RVA = "0x2474DE0", Offset = "0x24737E0", VA = "0x182474DE0", Slot = "19")]
    public override void PrepareFrame(Playable playable, FrameData info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DA8 token=0x6008DA8 RVA=0x2474DE0");
    }

    [Token(Token = "0x6008DA9")]
    [Address(RVA = "0x24752A0", Offset = "0x2473CA0", VA = "0x1824752A0")]
    private void HandleWarmupPhase(double currentTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DA9 token=0x6008DA9 RVA=0x24752A0");
    }

    [Token(Token = "0x6008DAA")]
    [Address(RVA = "0x2475380", Offset = "0x2473D80", VA = "0x182475380")]
    private void HandlePlaybackSync(double currentTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DAA token=0x6008DAA RVA=0x2475380");
    }

    [Token(Token = "0x6008DAB")]
    [Address(RVA = "0x24757C0", Offset = "0x24741C0", VA = "0x1824757C0")]
    private float CalculateSyncDelta(float targetTime, float actualTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DAB token=0x6008DAB RVA=0x24757C0");
    }

    [Token(Token = "0x6008DAC")]
    [Address(RVA = "0x2475860", Offset = "0x2474260", VA = "0x182475860")]
    private float GetAdaptiveAggressiveThreshold()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DAC token=0x6008DAC RVA=0x2475860");
    }

    [Token(Token = "0x6008DAD")]
    [Address(RVA = "0x2475920", Offset = "0x2474320", VA = "0x182475920")]
    private bool IsNearClipStart(float actualTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DAD token=0x6008DAD RVA=0x2475920");
    }

    [Token(Token = "0x6008DAE")]
    [Address(RVA = "0x2475930", Offset = "0x2474330", VA = "0x182475930")]
    private bool DetectAndHandleTimelineJump(double currentTime, float targetTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DAE token=0x6008DAE RVA=0x2475930");
    }

    [Token(Token = "0x6008DAF")]
    [Address(RVA = "0x2475AA0", Offset = "0x24744A0", VA = "0x182475AA0")]
    private void ApplySyncCorrection(float delta, float targetTime, float actualTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DAF token=0x6008DAF RVA=0x2475AA0");
    }

    [Token(Token = "0x6008DB0")]
    [Address(RVA = "0x2475C70", Offset = "0x2474670", VA = "0x182475C70")]
    private bool IsNearClipEnd(float actualTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DB0 token=0x6008DB0 RVA=0x2475C70");
    }

    [Token(Token = "0x6008DB1")]
    [Address(RVA = "0x2475D30", Offset = "0x2474730", VA = "0x182475D30")]
    private void ApplyPitchCorrection(float delta, float targetTime, float actualTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DB1 token=0x6008DB1 RVA=0x2475D30");
    }

    [Token(Token = "0x6008DB2")]
    [Address(RVA = "0x2476030", Offset = "0x2474A30", VA = "0x182476030")]
    private void ApplySmoothPitchCorrection(float delta, float targetTime, float actualTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DB2 token=0x6008DB2 RVA=0x2476030");
    }

    [Token(Token = "0x6008DB3")]
    [Address(RVA = "0x2476170", Offset = "0x2474B70", VA = "0x182476170")]
    private void ApplyAggressivePitchCorrection(float delta, float targetTime, float actualTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DB3 token=0x6008DB3 RVA=0x2476170");
    }

    [Token(Token = "0x6008DB4")]
    [Address(RVA = "0x2476260", Offset = "0x2474C60", VA = "0x182476260")]
    private void ForceResync(float targetTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DB4 token=0x6008DB4 RVA=0x2476260");
    }

    [Token(Token = "0x6008DB5")]
    [Address(RVA = "0x24762B0", Offset = "0x2474CB0", VA = "0x1824762B0")]
    private void ResetPitchToNormal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DB5 token=0x6008DB5 RVA=0x24762B0");
    }

    [Token(Token = "0x6008DB6")]
    [Address(RVA = "0x24762E0", Offset = "0x2474CE0", VA = "0x1824762E0")]
    private void ResetPitchSmoothly(float baseLerpSpeed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DB6 token=0x6008DB6 RVA=0x24762E0");
    }

    [Token(Token = "0x6008DB7")]
    [Address(RVA = "0x2476400", Offset = "0x2474E00", VA = "0x182476400", Slot = "17")]
    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DB7 token=0x6008DB7 RVA=0x2476400");
    }

    [Token(Token = "0x6008DB8")]
    [Address(RVA = "0x2476630", Offset = "0x2475030", VA = "0x182476630", Slot = "18")]
    public override void OnBehaviourPause(Playable playable, FrameData info)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DB8 token=0x6008DB8 RVA=0x2476630");
    }

    [Token(Token = "0x6008DB9")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public void SetAudioSource(AudioSource audioSource)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DB9 token=0x6008DB9 RVA=0x700780");
    }

    [Token(Token = "0x6008DBA")]
    [Address(RVA = "0x24767A0", Offset = "0x24751A0", VA = "0x1824767A0")]
    private void StartPlayback(double currentTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DBA token=0x6008DBA RVA=0x24767A0");
    }

    [Token(Token = "0x6008DBB")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void ValidateClipSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DBB token=0x6008DBB RVA=0x6C2000");
    }

    [Token(Token = "0x6008DBC")]
    [Address(RVA = "0x2476B30", Offset = "0x2475530", VA = "0x182476B30")]
    private void InitializeAudioSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DBC token=0x6008DBC RVA=0x2476B30");
    }

    [Token(Token = "0x6008DBD")]
    [Address(RVA = "0x2476C90", Offset = "0x2475690", VA = "0x182476C90")]
    public SyncedAudioPlayableBehaviour()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008DBD token=0x6008DBD RVA=0x2476C90");
    }
}

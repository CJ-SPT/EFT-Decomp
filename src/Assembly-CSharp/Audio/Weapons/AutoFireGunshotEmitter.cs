// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.BackendSettings;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.Weapons;

[Token(Token = "0x20010D4")]
public sealed class AutoFireGunshotEmitter : IAudioGunshotEmitter, IDisposable
{
    [Token(Token = "0x20010D5")]
    private sealed class PendingFade
    {
        [Token(Token = "0x40067A8")]
        [FieldOffset(Offset = "0x10")]
        public BetterSource target;

        [Token(Token = "0x40067A9")]
        [FieldOffset(Offset = "0x18")]
        public BetterSource trigger;

        [Token(Token = "0x40067AA")]
        [FieldOffset(Offset = "0x20")]
        public float fadeDuration;

        [Token(Token = "0x40067AB")]
        [FieldOffset(Offset = "0x24")]
        public bool hasStarted;

        [Token(Token = "0x6006F08")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public PendingFade()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F08 token=0x6006F08 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4006799")]
    [FieldOffset(Offset = "0x10")]
    private readonly Transform _soundTransform;

    [Token(Token = "0x400679A")]
    [FieldOffset(Offset = "0x18")]
    private readonly IAudioScheduleService _scheduler;

    [Token(Token = "0x400679B")]
    [FieldOffset(Offset = "0x20")]
    private readonly IBetterSourceCustomPool _sourcePool;

    [Token(Token = "0x400679C")]
    [FieldOffset(Offset = "0x28")]
    private readonly ClientAudioWeaponSettings.WeaponPlaybackSettings _settings;

    [Token(Token = "0x400679D")]
    [FieldOffset(Offset = "0x30")]
    private AudioMixerGroup _currentMixerGroup;

    [Token(Token = "0x400679E")]
    [FieldOffset(Offset = "0x38")]
    private float _currentFadeTime;

    [Token(Token = "0x400679F")]
    [FieldOffset(Offset = "0x3C")]
    private bool _occlusionEnabled;

    [Token(Token = "0x40067A0")]
    [FieldOffset(Offset = "0x3D")]
    private bool _reverbEnabled;

    [Token(Token = "0x40067A1")]
    [FieldOffset(Offset = "0x40")]
    private double _nextIdealShotTime;

    [Token(Token = "0x40067A2")]
    [FieldOffset(Offset = "0x48")]
    private BetterSource _lastUsedSource;

    [Token(Token = "0x40067A3")]
    [FieldOffset(Offset = "0x50")]
    private readonly List<PendingFade> _pendingFades;

    [Token(Token = "0x40067A4")]
    [FieldOffset(Offset = "0x58")]
    private readonly float _sequenceResetMultiplier;

    [Token(Token = "0x40067A5")]
    [FieldOffset(Offset = "0x5C")]
    private bool _isDisposed;

    [Token(Token = "0x40067A6")]
    [FieldOffset(Offset = "0x60")]
    private float _plannedFadeTime;

    [Token(Token = "0x40067A7")]
    [FieldOffset(Offset = "0x68")]
    [CompilerGenerated]
    private double LastScheduledDspTime__BackingField;

    [Token(Token = "0x170010E4")]
    public double LastScheduledDspTime
    {
        [Token(Token = "0x6006EF9")]
        [Address(RVA = "0xA53FB0", Offset = "0xA529B0", VA = "0x180A53FB0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006EF9 nativeRVA=0xA53FB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastScheduledDspTime__BackingField;
        }
        [Token(Token = "0x6006EFA")]
        [Address(RVA = "0x21AEAE0", Offset = "0x21AD4E0", VA = "0x1821AEAE0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006EFA nativeRVA=0x21AEAE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastScheduledDspTime__BackingField = value;
        }
    }

    [Token(Token = "0x170010E5")]
    public bool HasPendingFades
    {
        [Token(Token = "0x6006EFB")]
        [Address(RVA = "0x21AEAF0", Offset = "0x21AD4F0", VA = "0x1821AEAF0", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EFB token=0x6006EFB RVA=0x21AEAF0"); }
    }

    [Token(Token = "0x6006EF8")]
    [Address(RVA = "0x21AE820", Offset = "0x21AD220", VA = "0x1821AE820")]
    public AutoFireGunshotEmitter(
        Transform soundTransform,
        ClientAudioWeaponSettings.WeaponPlaybackSettings settings,
        IBetterSourceCustomPool sourcePool,
        IServerTimeProvider serverTimeProvider
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EF8 token=0x6006EF8 RVA=0x21AE820");
    }

    [Token(Token = "0x6006EFC")]
    [Address(RVA = "0x21AEB40", Offset = "0x21AD540", VA = "0x1821AEB40", Slot = "9")]
    public void RegisterInOcclusionProcess(BaseSoundPlayer.IObserverToPlayerBridge playerBridge)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EFC token=0x6006EFC RVA=0x21AEB40");
    }

    [Token(Token = "0x6006EFD")]
    [Address(RVA = "0x7D5EE0", Offset = "0x7D48E0", VA = "0x1807D5EE0", Slot = "5")]
    public void SetMixerGroup(AudioMixerGroup mixerGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EFD token=0x6006EFD RVA=0x7D5EE0");
    }

    [Token(Token = "0x6006EFE")]
    [Address(RVA = "0xC1C790", Offset = "0xC1B190", VA = "0x180C1C790", Slot = "6")]
    public void EnabledOcclusion(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EFE token=0x6006EFE RVA=0xC1C790");
    }

    [Token(Token = "0x6006EFF")]
    [Address(RVA = "0x21AEBA0", Offset = "0x21AD5A0", VA = "0x1821AEBA0", Slot = "7")]
    public void EnabledReverb(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006EFF token=0x6006EFF RVA=0x21AEBA0");
    }

    [Token(Token = "0x6006F00")]
    [Address(RVA = "0x21AEBB0", Offset = "0x21AD5B0", VA = "0x1821AEBB0", Slot = "8")]
    public void ScheduleShotSound(ShotPlaybackContext playbackContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F00 token=0x6006F00 RVA=0x21AEBB0");
    }

    [Token(Token = "0x6006F01")]
    [Address(RVA = "0x21AF450", Offset = "0x21ADE50", VA = "0x1821AF450")]
    private void UpdatePoolSize(in ShotPlaybackContext context, double scheduledPlayTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F01 token=0x6006F01 RVA=0x21AF450");
    }

    [Token(Token = "0x6006F02")]
    [Address(RVA = "0x21AF5D0", Offset = "0x21ADFD0", VA = "0x1821AF5D0")]
    private void SetFadeTime(float fadeTime = 0.1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F02 token=0x6006F02 RVA=0x21AF5D0");
    }

    [Token(Token = "0x6006F03")]
    [Address(RVA = "0x21AF600", Offset = "0x21AE000", VA = "0x1821AF600")]
    private void AdjustFadeTimeForLead(float leadSec, float beatDuration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F03 token=0x6006F03 RVA=0x21AF600");
    }

    [Token(Token = "0x6006F04")]
    [Address(RVA = "0x21AF690", Offset = "0x21AE090", VA = "0x1821AF690")]
    private void TrackPendingFade(BetterSource sourceToPlay, double scheduledPlayTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F04 token=0x6006F04 RVA=0x21AF690");
    }

    [Token(Token = "0x6006F05")]
    [Address(RVA = "0x21AF980", Offset = "0x21AE380", VA = "0x1821AF980", Slot = "10")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F05 token=0x6006F05 RVA=0x21AF980");
    }

    [Token(Token = "0x6006F06")]
    [Address(RVA = "0x21AFAB0", Offset = "0x21AE4B0", VA = "0x1821AFAB0", Slot = "13")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F06 token=0x6006F06 RVA=0x21AFAB0");
    }

    [Token(Token = "0x6006F07")]
    [Address(RVA = "0x21AFB80", Offset = "0x21AE580", VA = "0x1821AFB80", Slot = "11")]
    public void Tick(double dspNow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F07 token=0x6006F07 RVA=0x21AFB80");
    }
}

// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Audio.BackendSettings;
using EFT;
using Il2CppDummyDll;
using UnityEngine.Audio;

namespace Audio.Weapons;

[Token(Token = "0x20010D9")]
public sealed class SingleGunshotEmitter : IAudioGunshotEmitter, IDisposable
{
    [Token(Token = "0x40067BC")]
    [FieldOffset(Offset = "0x10")]
    private readonly BifacialTransform _soundTransform;

    [Token(Token = "0x40067BD")]
    [FieldOffset(Offset = "0x18")]
    private readonly IAudioScheduleService _scheduler;

    [Token(Token = "0x40067BE")]
    [FieldOffset(Offset = "0x20")]
    private readonly ClientAudioWeaponSettings.WeaponPlaybackSettings _settings;

    [Token(Token = "0x40067BF")]
    [FieldOffset(Offset = "0x28")]
    private AudioMixerGroup _currentMixerGroup;

    [Token(Token = "0x40067C0")]
    [FieldOffset(Offset = "0x30")]
    private IPlayer _player;

    [Token(Token = "0x40067C1")]
    [FieldOffset(Offset = "0x38")]
    private bool _occlusionEnabled;

    [Token(Token = "0x40067C2")]
    [FieldOffset(Offset = "0x39")]
    private bool _reverbEnabled;

    [Token(Token = "0x40067C3")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private double LastScheduledDspTime__BackingField;

    [Token(Token = "0x40067C4")]
    [FieldOffset(Offset = "0x48")]
    private double _nextIdealShotTime;

    [Token(Token = "0x170010EA")]
    public double LastScheduledDspTime
    {
        [Token(Token = "0x6006F20")]
        [Address(RVA = "0xCE5AA0", Offset = "0xCE44A0", VA = "0x180CE5AA0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006F20 nativeRVA=0xCE5AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LastScheduledDspTime__BackingField;
        }
        [Token(Token = "0x6006F21")]
        [Address(RVA = "0xCE5AB0", Offset = "0xCE44B0", VA = "0x180CE5AB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06006F21 nativeRVA=0xCE5AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LastScheduledDspTime__BackingField = value;
        }
    }

    [Token(Token = "0x170010EB")]
    public bool HasPendingFades
    {
        [Token(Token = "0x6006F22")]
        [Address(RVA = "0x6C3680", Offset = "0x6C2080", VA = "0x1806C3680", Slot = "12")]
        get
        {
            // Reimplemented token=0x06006F22 nativeRVA=0x6C3680.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return false;
        }
    }

    [Token(Token = "0x6006F1F")]
    [Address(RVA = "0x21B0750", Offset = "0x21AF150", VA = "0x1821B0750")]
    public SingleGunshotEmitter(
        BifacialTransform soundTransform,
        IServerTimeProvider serverTimeProvider,
        ClientAudioWeaponSettings.WeaponPlaybackSettings settings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F1F token=0x6006F1F RVA=0x21B0750");
    }

    [Token(Token = "0x6006F23")]
    [Address(RVA = "0x21B0920", Offset = "0x21AF320", VA = "0x1821B0920", Slot = "9")]
    public void RegisterInOcclusionProcess(BaseSoundPlayer.IObserverToPlayerBridge playerBridge)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F23 token=0x6006F23 RVA=0x21B0920");
    }

    [Token(Token = "0x6006F24")]
    [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0", Slot = "5")]
    public void SetMixerGroup(AudioMixerGroup mixerGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F24 token=0x6006F24 RVA=0x7246B0");
    }

    [Token(Token = "0x6006F25")]
    [Address(RVA = "0x73CB80", Offset = "0x73B580", VA = "0x18073CB80", Slot = "6")]
    public void EnabledOcclusion(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F25 token=0x6006F25 RVA=0x73CB80");
    }

    [Token(Token = "0x6006F26")]
    [Address(RVA = "0x1AAF400", Offset = "0x1AADE00", VA = "0x181AAF400", Slot = "7")]
    public void EnabledReverb(bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F26 token=0x6006F26 RVA=0x1AAF400");
    }

    [Token(Token = "0x6006F27")]
    [Address(RVA = "0x21B09D0", Offset = "0x21AF3D0", VA = "0x1821B09D0", Slot = "8")]
    public void ScheduleShotSound(ShotPlaybackContext playbackContext)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F27 token=0x6006F27 RVA=0x21B09D0");
    }

    [Token(Token = "0x6006F28")]
    [Address(RVA = "0x21B0EC0", Offset = "0x21AF8C0", VA = "0x1821B0EC0", Slot = "13")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F28 token=0x6006F28 RVA=0x21B0EC0");
    }

    [Token(Token = "0x6006F29")]
    [Address(RVA = "0x21B0EC0", Offset = "0x21AF8C0", VA = "0x1821B0EC0", Slot = "10")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F29 token=0x6006F29 RVA=0x21B0EC0");
    }

    [Token(Token = "0x6006F2A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "11")]
    public void Tick(double dspNow)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006F2A token=0x6006F2A RVA=0x6C2000");
    }
}

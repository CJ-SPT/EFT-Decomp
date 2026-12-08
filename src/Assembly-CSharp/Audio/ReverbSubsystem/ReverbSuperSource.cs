// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.SpatialSystem;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.ReverbSubsystem;

[Token(Token = "0x2001108")]
public class ReverbSuperSource : SuperSource
{
    [Token(Token = "0x4006898")]
    [FieldOffset(Offset = "0x158")]
    [SerializeField]
    private AudioSource _reverbSourceA;

    [Token(Token = "0x4006899")]
    [FieldOffset(Offset = "0x160")]
    [SerializeField]
    private AudioSource _reverbSourceB;

    [Token(Token = "0x400689A")]
    [FieldOffset(Offset = "0x168")]
    [SerializeField]
    private BaseSpatialAudioSource _spatializerA;

    [Token(Token = "0x400689B")]
    [FieldOffset(Offset = "0x170")]
    [SerializeField]
    private BaseSpatialAudioSource _spatializerB;

    [Token(Token = "0x400689C")]
    [FieldOffset(Offset = "0x178")]
    private AudioSourcePrewarmer _prewarmer;

    [Token(Token = "0x400689D")]
    [FieldOffset(Offset = "0x180")]
    private bool _enabledPrewarm;

    [Token(Token = "0x17001107")]
    public override bool Loop
    {
        [Token(Token = "0x6007030")]
        [Address(RVA = "0x1E4BE90", Offset = "0x1E4A890", VA = "0x181E4BE90", Slot = "51")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007030 token=0x6007030 RVA=0x1E4BE90"); }
        [Token(Token = "0x6007031")]
        [Address(RVA = "0x21C0230", Offset = "0x21BEC30", VA = "0x1821C0230", Slot = "50")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007031 token=0x6007031 RVA=0x21C0230"); }
    }

    [Token(Token = "0x6007032")]
    [Address(RVA = "0x21C02C0", Offset = "0x21BECC0", VA = "0x1821C02C0", Slot = "84")]
    public override void UpdateSpatialParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007032 token=0x6007032 RVA=0x21C02C0");
    }

    [Token(Token = "0x6007033")]
    [Address(RVA = "0x21C04C0", Offset = "0x21BEEC0", VA = "0x1821C04C0", Slot = "39")]
    protected override void SetSourceActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007033 token=0x6007033 RVA=0x21C04C0");
    }

    [Token(Token = "0x6007034")]
    [Address(RVA = "0x21C0520", Offset = "0x21BEF20", VA = "0x1821C0520")]
    private void ResetReverbComponents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007034 token=0x6007034 RVA=0x21C0520");
    }

    [Token(Token = "0x6007035")]
    [Address(RVA = "0x21C0730", Offset = "0x21BF130", VA = "0x1821C0730", Slot = "66")]
    public override void SetMixerGroup(AudioMixerGroup mixerGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007035 token=0x6007035 RVA=0x21C0730");
    }

    [Token(Token = "0x6007036")]
    [Address(RVA = "0x21C07C0", Offset = "0x21BF1C0", VA = "0x1821C07C0", Slot = "83")]
    public override void SetPriority(int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007036 token=0x6007036 RVA=0x21C07C0");
    }

    [Token(Token = "0x6007037")]
    [Address(RVA = "0x21C0840", Offset = "0x21BF240", VA = "0x1821C0840")]
    private void SetSpatialSettings(BaseSpatialAudioSource spatializer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007037 token=0x6007037 RVA=0x21C0840");
    }

    [Token(Token = "0x6007038")]
    [Address(RVA = "0x21C0940", Offset = "0x21BF340", VA = "0x1821C0940", Slot = "69")]
    protected override void PrepareScheduledPlayback(AudioClip clip1, AudioClip clip2, float balance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007038 token=0x6007038 RVA=0x21C0940");
    }

    [Token(Token = "0x6007039")]
    [Address(RVA = "0x21C09C0", Offset = "0x21BF3C0", VA = "0x1821C09C0")]
    private void PrepareScheduledPlaybackInternal(AudioSource reverbSource, AudioSource donorSource)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007039 token=0x6007039 RVA=0x21C09C0");
    }

    [Token(Token = "0x600703A")]
    [Address(RVA = "0x21C0B20", Offset = "0x21BF520", VA = "0x1821C0B20", Slot = "71")]
    protected override void StartScheduledPlayback(double time, AudioClip clip1, AudioClip clip2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600703A token=0x600703A RVA=0x21C0B20");
    }

    [Token(Token = "0x600703B")]
    [Address(RVA = "0x21C0D90", Offset = "0x21BF790", VA = "0x1821C0D90")]
    private void PlayScheduledInternal(AudioSource reverbSource, double time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600703B token=0x600703B RVA=0x21C0D90");
    }

    [Token(Token = "0x600703C")]
    [Address(RVA = "0x21C0EA0", Offset = "0x21BF8A0", VA = "0x1821C0EA0", Slot = "67")]
    protected override void PreparePlayback(AudioClip clip1, AudioClip clip2, float balance, float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600703C token=0x600703C RVA=0x21C0EA0");
    }

    [Token(Token = "0x600703D")]
    [Address(RVA = "0x21C0F20", Offset = "0x21BF920", VA = "0x1821C0F20")]
    private void PreparePlaybackInternal(AudioSource reverbSource, AudioSource donorSource)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600703D token=0x600703D RVA=0x21C0F20");
    }

    [Token(Token = "0x600703E")]
    [Address(RVA = "0x21C1060", Offset = "0x21BFA60", VA = "0x1821C1060", Slot = "68")]
    protected override void PrepareClips(AudioClip clip1, AudioClip clip2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600703E token=0x600703E RVA=0x21C1060");
    }

    [Token(Token = "0x600703F")]
    [Address(RVA = "0x21C10F0", Offset = "0x21BFAF0", VA = "0x1821C10F0", Slot = "70")]
    protected override void StartPlayback(AudioClip clip1, AudioClip clip2, float balance, float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600703F token=0x600703F RVA=0x21C10F0");
    }

    [Token(Token = "0x6007040")]
    [Address(RVA = "0x21C13D0", Offset = "0x21BFDD0", VA = "0x1821C13D0")]
    private void PlayInternal(AudioSource reverbSource)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007040 token=0x6007040 RVA=0x21C13D0");
    }

    [Token(Token = "0x6007041")]
    [Address(RVA = "0x21C14C0", Offset = "0x21BFEC0", VA = "0x1821C14C0", Slot = "49")]
    public override void SetScheduledEndTime(double time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007041 token=0x6007041 RVA=0x21C14C0");
    }

    [Token(Token = "0x6007042")]
    [Address(RVA = "0x21C1590", Offset = "0x21BFF90", VA = "0x1821C1590", Slot = "89")]
    protected override void TrySetDefaultScheduledEndTime(double startTime, AudioClip clip1, AudioClip clip2, float pitch1, float pitch2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007042 token=0x6007042 RVA=0x21C1590");
    }

    [Token(Token = "0x6007043")]
    [Address(RVA = "0x21C16D0", Offset = "0x21C00D0", VA = "0x1821C16D0", Slot = "52")]
    public override void SetPitch(float p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007043 token=0x6007043 RVA=0x21C16D0");
    }

    [Token(Token = "0x6007044")]
    [Address(RVA = "0x21C1760", Offset = "0x21C0160", VA = "0x1821C1760", Slot = "53")]
    public override void SetPitch(int clipIndex, float p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007044 token=0x6007044 RVA=0x21C1760");
    }

    [Token(Token = "0x6007045")]
    [Address(RVA = "0x21C17E0", Offset = "0x21C01E0", VA = "0x1821C17E0", Slot = "55")]
    public override void SetTime(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007045 token=0x6007045 RVA=0x21C17E0");
    }

    [Token(Token = "0x6007046")]
    [Address(RVA = "0x21C1AB0", Offset = "0x21C04B0", VA = "0x1821C1AB0", Slot = "56")]
    public override void SetSpread(float spread)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007046 token=0x6007046 RVA=0x21C1AB0");
    }

    [Token(Token = "0x6007047")]
    [Address(RVA = "0x21C1C00", Offset = "0x21C0600", VA = "0x1821C1C00", Slot = "36")]
    public override void SetCustomCurve(AudioSourceCurveType type, AnimationCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007047 token=0x6007047 RVA=0x21C1C00");
    }

    [Token(Token = "0x6007048")]
    [Address(RVA = "0x21C1ED0", Offset = "0x21C08D0", VA = "0x1821C1ED0", Slot = "72")]
    protected override void StopPlayback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007048 token=0x6007048 RVA=0x21C1ED0");
    }

    [Token(Token = "0x6007049")]
    [Address(RVA = "0x21C2370", Offset = "0x21C0D70", VA = "0x1821C2370", Slot = "73")]
    protected override void SyncPlayback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007049 token=0x6007049 RVA=0x21C2370");
    }

    [Token(Token = "0x600704A")]
    [Address(RVA = "0x21C24E0", Offset = "0x21C0EE0", VA = "0x1821C24E0", Slot = "64")]
    public override void Balance(float p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600704A token=0x600704A RVA=0x21C24E0");
    }

    [Token(Token = "0x600704B")]
    [Address(RVA = "0x21C2550", Offset = "0x21C0F50", VA = "0x1821C2550", Slot = "45")]
    public override void Mute(bool muted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600704B token=0x600704B RVA=0x21C2550");
    }

    [Token(Token = "0x600704C")]
    [Address(RVA = "0x21C25E0", Offset = "0x21C0FE0", VA = "0x1821C25E0")]
    private void SyncReverbSource(AudioSource reverb, AudioSource donor, double startTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600704C token=0x600704C RVA=0x21C25E0");
    }

    [Token(Token = "0x600704D")]
    [Address(RVA = "0x21C28A0", Offset = "0x21C12A0", VA = "0x1821C28A0")]
    private void Prewarm(AudioSource source, BaseSpatialAudioSource spatializer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600704D token=0x600704D RVA=0x21C28A0");
    }

    [Token(Token = "0x600704E")]
    [Address(RVA = "0x1E4D340", Offset = "0x1E4BD40", VA = "0x181E4D340")]
    public ReverbSuperSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600704E token=0x600704E RVA=0x1E4D340");
    }
}

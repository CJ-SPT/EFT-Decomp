// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.SpatialSystem;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.ReverbSubsystem;

[Token(Token = "0x2001107")]
public class ReverbSimpleSource : SimpleSource
{
    [Token(Token = "0x4006894")]
    [FieldOffset(Offset = "0x140")]
    [SerializeField]
    private AudioSource _reverbSource;

    [Token(Token = "0x4006895")]
    [FieldOffset(Offset = "0x148")]
    [SerializeField]
    private BaseSpatialAudioSource _spatializer;

    [Token(Token = "0x4006896")]
    [FieldOffset(Offset = "0x150")]
    private AudioSourcePrewarmer _prewarmer;

    [Token(Token = "0x4006897")]
    [FieldOffset(Offset = "0x158")]
    private bool _enabledPrewarm;

    [Token(Token = "0x17001106")]
    public override bool Loop
    {
        [Token(Token = "0x6007017")]
        [Address(RVA = "0x1E4BE90", Offset = "0x1E4A890", VA = "0x181E4BE90", Slot = "51")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007017 token=0x6007017 RVA=0x1E4BE90"); }
        [Token(Token = "0x6007018")]
        [Address(RVA = "0x21BE450", Offset = "0x21BCE50", VA = "0x1821BE450", Slot = "50")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007018 token=0x6007018 RVA=0x21BE450"); }
    }

    [Token(Token = "0x6007019")]
    [Address(RVA = "0x21BE4A0", Offset = "0x21BCEA0", VA = "0x1821BE4A0", Slot = "84")]
    public override void UpdateSpatialParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007019 token=0x6007019 RVA=0x21BE4A0");
    }

    [Token(Token = "0x600701A")]
    [Address(RVA = "0x21BE6A0", Offset = "0x21BD0A0", VA = "0x1821BE6A0", Slot = "39")]
    protected override void SetSourceActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600701A token=0x600701A RVA=0x21BE6A0");
    }

    [Token(Token = "0x600701B")]
    [Address(RVA = "0x21BE7D0", Offset = "0x21BD1D0", VA = "0x1821BE7D0")]
    private void ResetReverbComponents()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600701B token=0x600701B RVA=0x21BE7D0");
    }

    [Token(Token = "0x600701C")]
    [Address(RVA = "0x21BE8F0", Offset = "0x21BD2F0", VA = "0x1821BE8F0", Slot = "83")]
    public override void SetPriority(int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600701C token=0x600701C RVA=0x21BE8F0");
    }

    [Token(Token = "0x600701D")]
    [Address(RVA = "0x21BE940", Offset = "0x21BD340", VA = "0x1821BE940", Slot = "66")]
    public override void SetMixerGroup(AudioMixerGroup mixerGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600701D token=0x600701D RVA=0x21BE940");
    }

    [Token(Token = "0x600701E")]
    [Address(RVA = "0x21BE990", Offset = "0x21BD390", VA = "0x1821BE990", Slot = "67")]
    protected override void PreparePlayback(AudioClip clip1, AudioClip clip2, float balance, float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600701E token=0x600701E RVA=0x21BE990");
    }

    [Token(Token = "0x600701F")]
    [Address(RVA = "0x21BEB20", Offset = "0x21BD520", VA = "0x1821BEB20", Slot = "68")]
    protected override void PrepareClips(AudioClip clip1, AudioClip clip2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600701F token=0x600701F RVA=0x21BEB20");
    }

    [Token(Token = "0x6007020")]
    [Address(RVA = "0x21BEBA0", Offset = "0x21BD5A0", VA = "0x1821BEBA0", Slot = "69")]
    protected override void PrepareScheduledPlayback(AudioClip clip1, AudioClip clip2, float balance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007020 token=0x6007020 RVA=0x21BEBA0");
    }

    [Token(Token = "0x6007021")]
    [Address(RVA = "0x21BED50", Offset = "0x21BD750", VA = "0x1821BED50", Slot = "70")]
    protected override void StartPlayback(AudioClip clip1, AudioClip clip2, float balance, float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007021 token=0x6007021 RVA=0x21BED50");
    }

    [Token(Token = "0x6007022")]
    [Address(RVA = "0x21BF350", Offset = "0x21BDD50", VA = "0x1821BF350", Slot = "71")]
    protected override void StartScheduledPlayback(double time, AudioClip clip1, AudioClip clip2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007022 token=0x6007022 RVA=0x21BF350");
    }

    [Token(Token = "0x6007023")]
    [Address(RVA = "0x1E522C0", Offset = "0x1E50CC0", VA = "0x181E522C0", Slot = "36")]
    public override void SetCustomCurve(AudioSourceCurveType type, AnimationCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007023 token=0x6007023 RVA=0x1E522C0");
    }

    [Token(Token = "0x6007024")]
    [Address(RVA = "0x21BF650", Offset = "0x21BE050", VA = "0x1821BF650", Slot = "72")]
    protected override void StopPlayback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007024 token=0x6007024 RVA=0x21BF650");
    }

    [Token(Token = "0x6007025")]
    [Address(RVA = "0x21BF880", Offset = "0x21BE280", VA = "0x1821BF880", Slot = "37")]
    public override void UpdateParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007025 token=0x6007025 RVA=0x21BF880");
    }

    [Token(Token = "0x6007026")]
    [Address(RVA = "0x21BF8D0", Offset = "0x21BE2D0", VA = "0x1821BF8D0", Slot = "45")]
    public override void Mute(bool muted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007026 token=0x6007026 RVA=0x21BF8D0");
    }

    [Token(Token = "0x6007027")]
    [Address(RVA = "0x21BF920", Offset = "0x21BE320", VA = "0x1821BF920")]
    private void Prewarm()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007027 token=0x6007027 RVA=0x21BF920");
    }

    [Token(Token = "0x6007028")]
    [Address(RVA = "0x21BFA10", Offset = "0x21BE410", VA = "0x1821BFA10", Slot = "78")]
    public override void UpdateSourceVolume(float speed = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007028 token=0x6007028 RVA=0x21BFA10");
    }

    [Token(Token = "0x6007029")]
    [Address(RVA = "0x21BFBE0", Offset = "0x21BE5E0", VA = "0x1821BFBE0", Slot = "52")]
    public override void SetPitch(float p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007029 token=0x6007029 RVA=0x21BFBE0");
    }

    [Token(Token = "0x600702A")]
    [Address(RVA = "0x21BFC40", Offset = "0x21BE640", VA = "0x1821BFC40", Slot = "53")]
    public override void SetPitch(int clipIndex, float p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600702A token=0x600702A RVA=0x21BFC40");
    }

    [Token(Token = "0x600702B")]
    [Address(RVA = "0x21BFCA0", Offset = "0x21BE6A0", VA = "0x1821BFCA0", Slot = "55")]
    public override void SetTime(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600702B token=0x600702B RVA=0x21BFCA0");
    }

    [Token(Token = "0x600702C")]
    [Address(RVA = "0x21BFE30", Offset = "0x21BE830", VA = "0x1821BFE30", Slot = "56")]
    public override void SetSpread(float spread)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600702C token=0x600702C RVA=0x21BFE30");
    }

    [Token(Token = "0x600702D")]
    [Address(RVA = "0x21BFF30", Offset = "0x21BE930", VA = "0x1821BFF30", Slot = "89")]
    protected override void TrySetDefaultScheduledEndTime(double startTime, AudioClip clip1, AudioClip clip2, float pitch1, float pitch2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600702D token=0x600702D RVA=0x21BFF30");
    }

    [Token(Token = "0x600702E")]
    [Address(RVA = "0x21C0180", Offset = "0x21BEB80", VA = "0x1821C0180", Slot = "73")]
    protected override void SyncPlayback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600702E token=0x600702E RVA=0x21C0180");
    }

    [Token(Token = "0x600702F")]
    [Address(RVA = "0x1E4D340", Offset = "0x1E4BD40", VA = "0x181E4D340")]
    public ReverbSimpleSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600702F token=0x600702F RVA=0x1E4D340");
    }
}

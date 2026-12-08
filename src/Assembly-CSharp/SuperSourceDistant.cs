// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.SpatialSystem;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

[Token(Token = "0x2000B2A")]
public class SuperSourceDistant : BetterSource
{
    [Token(Token = "0x400433E")]
    [FieldOffset(Offset = "0x140")]
    public double Delay;

    [Token(Token = "0x400433F")]
    [FieldOffset(Offset = "0x148")]
    public float SpatialBlend;

    [Token(Token = "0x4004340")]
    [FieldOffset(Offset = "0x150")]
    private AudioSource _source2;

    [Token(Token = "0x4004341")]
    [FieldOffset(Offset = "0x158")]
    private BaseSpatialAudioSource _secondSourceSpatializer;

    [Token(Token = "0x4004342")]
    [FieldOffset(Offset = "0x160")]
    private double _currentlyScheduledEndTime;

    [Token(Token = "0x4004343")]
    [FieldOffset(Offset = "0x168")]
    private float _secondPreEffectsVolume;

    [Token(Token = "0x17000C3C")]
    public override bool Loop
    {
        [Token(Token = "0x6004EF8")]
        [Address(RVA = "0x1E4BE90", Offset = "0x1E4A890", VA = "0x181E4BE90", Slot = "51")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EF8 token=0x6004EF8 RVA=0x1E4BE90"); }
        [Token(Token = "0x6004EF9")]
        [Address(RVA = "0x1E54220", Offset = "0x1E52C20", VA = "0x181E54220", Slot = "50")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EF9 token=0x6004EF9 RVA=0x1E54220"); }
    }

    [Token(Token = "0x17000C3D")]
    public override bool EnableSpatialization
    {
        [Token(Token = "0x6004EFA")]
        [Address(RVA = "0x1E34420", Offset = "0x1E32E20", VA = "0x181E34420", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EFA token=0x6004EFA RVA=0x1E34420"); }
        [Token(Token = "0x6004EFB")]
        [Address(RVA = "0x1E54270", Offset = "0x1E52C70", VA = "0x181E54270", Slot = "18")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EFB token=0x6004EFB RVA=0x1E54270"); }
    }

    [Token(Token = "0x17000C3E")]
    public override bool EnableReverb
    {
        [Token(Token = "0x6004EFC")]
        [Address(RVA = "0x1E345E0", Offset = "0x1E32FE0", VA = "0x181E345E0", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EFC token=0x6004EFC RVA=0x1E345E0"); }
        [Token(Token = "0x6004EFD")]
        [Address(RVA = "0x1E543A0", Offset = "0x1E52DA0", VA = "0x181E543A0", Slot = "24")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EFD token=0x6004EFD RVA=0x1E543A0"); }
    }

    [Token(Token = "0x17000C3F")]
    public override float ReverbSendDB
    {
        [Token(Token = "0x6004EFE")]
        [Address(RVA = "0x1E346A0", Offset = "0x1E330A0", VA = "0x181E346A0", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EFE token=0x6004EFE RVA=0x1E346A0"); }
        [Token(Token = "0x6004EFF")]
        [Address(RVA = "0x1E544D0", Offset = "0x1E52ED0", VA = "0x181E544D0", Slot = "26")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EFF token=0x6004EFF RVA=0x1E544D0"); }
    }

    [Token(Token = "0x17000C40")]
    public override float EarlyReflectionsSendDB
    {
        [Token(Token = "0x6004F00")]
        [Address(RVA = "0x1E34700", Offset = "0x1E33100", VA = "0x181E34700", Slot = "27")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F00 token=0x6004F00 RVA=0x1E34700"); }
        [Token(Token = "0x6004F01")]
        [Address(RVA = "0x1E54600", Offset = "0x1E53000", VA = "0x181E54600", Slot = "28")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F01 token=0x6004F01 RVA=0x1E54600"); }
    }

    [Token(Token = "0x17000C41")]
    public override float ReverbReach
    {
        [Token(Token = "0x6004F02")]
        [Address(RVA = "0x1E34760", Offset = "0x1E33160", VA = "0x181E34760", Slot = "29")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F02 token=0x6004F02 RVA=0x1E34760"); }
        [Token(Token = "0x6004F03")]
        [Address(RVA = "0x1E54730", Offset = "0x1E53130", VA = "0x181E54730", Slot = "30")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F03 token=0x6004F03 RVA=0x1E54730"); }
    }

    [Token(Token = "0x6004F04")]
    [Address(RVA = "0x1E54860", Offset = "0x1E53260", VA = "0x181E54860", Slot = "63")]
    protected override double CalculatePlaybackDuration(AudioClip clip1, float pitch1, AudioClip clip2, float pitch2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F04 token=0x6004F04 RVA=0x1E54860");
    }

    [Token(Token = "0x6004F05")]
    [Address(RVA = "0x1E548A0", Offset = "0x1E532A0", VA = "0x181E548A0", Slot = "49")]
    public override void SetScheduledEndTime(double time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F05 token=0x6004F05 RVA=0x1E548A0");
    }

    [Token(Token = "0x6004F06")]
    [Address(RVA = "0x1E548F0", Offset = "0x1E532F0", VA = "0x181E548F0", Slot = "33")]
    public override AudioClip GetClip(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F06 token=0x6004F06 RVA=0x1E548F0");
    }

    [Token(Token = "0x6004F07")]
    [Address(RVA = "0x1E54920", Offset = "0x1E53320", VA = "0x181E54920", Slot = "34")]
    public override float GetVolume(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F07 token=0x6004F07 RVA=0x1E54920");
    }

    [Token(Token = "0x6004F08")]
    [Address(RVA = "0x1E54950", Offset = "0x1E53350", VA = "0x181E54950", Slot = "35")]
    public override void SetClip(int id, AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F08 token=0x6004F08 RVA=0x1E54950");
    }

    [Token(Token = "0x6004F09")]
    [Address(RVA = "0x1E54A20", Offset = "0x1E53420", VA = "0x181E54A20", Slot = "36")]
    public override void SetCustomCurve(AudioSourceCurveType type, AnimationCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F09 token=0x6004F09 RVA=0x1E54A20");
    }

    [Token(Token = "0x6004F0A")]
    [Address(RVA = "0x1E54B30", Offset = "0x1E53530", VA = "0x181E54B30")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F0A token=0x6004F0A RVA=0x1E54B30");
    }

    [Token(Token = "0x6004F0B")]
    [Address(RVA = "0x1E54B40", Offset = "0x1E53540", VA = "0x181E54B40", Slot = "57")]
    protected override void OnInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F0B token=0x6004F0B RVA=0x1E54B40");
    }

    [Token(Token = "0x6004F0C")]
    [Address(RVA = "0x1E550F0", Offset = "0x1E53AF0", VA = "0x181E550F0", Slot = "52")]
    public override void SetPitch(float p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F0C token=0x6004F0C RVA=0x1E550F0");
    }

    [Token(Token = "0x6004F0D")]
    [Address(RVA = "0x1E55150", Offset = "0x1E53B50", VA = "0x181E55150", Slot = "53")]
    public override void SetPitch(int clipIndex, float p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F0D token=0x6004F0D RVA=0x1E55150");
    }

    [Token(Token = "0x6004F0E")]
    [Address(RVA = "0x1E551A0", Offset = "0x1E53BA0", VA = "0x181E551A0", Slot = "54")]
    public override void SetPanStereo(float pan = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F0E token=0x6004F0E RVA=0x1E551A0");
    }

    [Token(Token = "0x6004F0F")]
    [Address(RVA = "0x1E551F0", Offset = "0x1E53BF0", VA = "0x181E551F0", Slot = "55")]
    public override void SetTime(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F0F token=0x6004F0F RVA=0x1E551F0");
    }

    [Token(Token = "0x6004F10")]
    [Address(RVA = "0x1E55780", Offset = "0x1E54180", VA = "0x181E55780", Slot = "56")]
    public override void SetSpread(float spread)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F10 token=0x6004F10 RVA=0x1E55780");
    }

    [Token(Token = "0x6004F11")]
    [Address(RVA = "0x1E557F0", Offset = "0x1E541F0", VA = "0x181E557F0", Slot = "39")]
    protected override void SetSourceActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F11 token=0x6004F11 RVA=0x1E557F0");
    }

    [Token(Token = "0x6004F12")]
    [Address(RVA = "0x1E55840", Offset = "0x1E54240", VA = "0x181E55840", Slot = "43")]
    public override void SetSpatialBlend(float spatialBlend = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F12 token=0x6004F12 RVA=0x1E55840");
    }

    [Token(Token = "0x6004F13")]
    [Address(RVA = "0x1E55890", Offset = "0x1E54290", VA = "0x181E55890", Slot = "44")]
    public override void SetDopplerLevel(float dopplerLevel = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F13 token=0x6004F13 RVA=0x1E55890");
    }

    [Token(Token = "0x6004F14")]
    [Address(RVA = "0x1E55900", Offset = "0x1E54300", VA = "0x181E55900", Slot = "45")]
    public override void Mute(bool muted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F14 token=0x6004F14 RVA=0x1E55900");
    }

    [Token(Token = "0x6004F15")]
    [Address(RVA = "0x1E55950", Offset = "0x1E54350", VA = "0x181E55950", Slot = "67")]
    protected override void PreparePlayback(AudioClip clip1, AudioClip clip2, float balance, float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F15 token=0x6004F15 RVA=0x1E55950");
    }

    [Token(Token = "0x6004F16")]
    [Address(RVA = "0x1E55990", Offset = "0x1E54390", VA = "0x181E55990", Slot = "68")]
    protected override void PrepareClips(AudioClip clip1, AudioClip clip2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F16 token=0x6004F16 RVA=0x1E55990");
    }

    [Token(Token = "0x6004F17")]
    [Address(RVA = "0x1E559E0", Offset = "0x1E543E0", VA = "0x181E559E0", Slot = "70")]
    protected override void StartPlayback(AudioClip clip1, AudioClip clip2, float balance, float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F17 token=0x6004F17 RVA=0x1E559E0");
    }

    [Token(Token = "0x6004F18")]
    [Address(RVA = "0x1E55B00", Offset = "0x1E54500", VA = "0x181E55B00")]
    private void PlayInternal(double time, AudioSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F18 token=0x6004F18 RVA=0x1E55B00");
    }

    [Token(Token = "0x6004F19")]
    [Address(RVA = "0x1E55C30", Offset = "0x1E54630", VA = "0x181E55C30", Slot = "69")]
    protected override void PrepareScheduledPlayback(AudioClip clip1, AudioClip clip2, float balance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F19 token=0x6004F19 RVA=0x1E55C30");
    }

    [Token(Token = "0x6004F1A")]
    [Address(RVA = "0x1E55CC0", Offset = "0x1E546C0", VA = "0x181E55CC0", Slot = "71")]
    protected override void StartScheduledPlayback(double time, AudioClip clip1, AudioClip clip2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F1A token=0x6004F1A RVA=0x1E55CC0");
    }

    [Token(Token = "0x6004F1B")]
    [Address(RVA = "0x1E55D90", Offset = "0x1E54790", VA = "0x181E55D90")]
    private void PlayScheduledInternal(AudioSource source, double time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F1B token=0x6004F1B RVA=0x1E55D90");
    }

    [Token(Token = "0x6004F1C")]
    [Address(RVA = "0x1E55EB0", Offset = "0x1E548B0", VA = "0x181E55EB0", Slot = "89")]
    protected override void TrySetDefaultScheduledEndTime(double startTime, AudioClip clip1, AudioClip clip2, float pitch1, float pitch2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F1C token=0x6004F1C RVA=0x1E55EB0");
    }

    [Token(Token = "0x6004F1D")]
    [Address(RVA = "0x1E55F30", Offset = "0x1E54930", VA = "0x181E55F30")]
    private void TrySetDefaultScheduledEndTimeInternal(AudioSource source, double startTime, AudioClip clip, float pitch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F1D token=0x6004F1D RVA=0x1E55F30");
    }

    [Token(Token = "0x6004F1E")]
    [Address(RVA = "0x1E56070", Offset = "0x1E54A70", VA = "0x181E56070", Slot = "72")]
    protected override void StopPlayback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F1E token=0x6004F1E RVA=0x1E56070");
    }

    [Token(Token = "0x6004F1F")]
    [Address(RVA = "0x1E56200", Offset = "0x1E54C00", VA = "0x181E56200", Slot = "76")]
    public override void Clear(float spatial = 1f, float pitch = 1f, float panStereo = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F1F token=0x6004F1F RVA=0x1E56200");
    }

    [Token(Token = "0x6004F20")]
    [Address(RVA = "0x1E53E60", Offset = "0x1E52860", VA = "0x181E53E60", Slot = "77")]
    protected override void ClearClips()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F20 token=0x6004F20 RVA=0x1E53E60");
    }

    [Token(Token = "0x6004F21")]
    [Address(RVA = "0x1E56220", Offset = "0x1E54C20", VA = "0x181E56220", Slot = "64")]
    public override void Balance(float p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F21 token=0x6004F21 RVA=0x1E56220");
    }

    [Token(Token = "0x6004F22")]
    [Address(RVA = "0x1E56240", Offset = "0x1E54C40", VA = "0x181E56240", Slot = "65")]
    public override void SetRolloff(float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F22 token=0x6004F22 RVA=0x1E56240");
    }

    [Token(Token = "0x6004F23")]
    [Address(RVA = "0x1E562A0", Offset = "0x1E54CA0", VA = "0x181E562A0", Slot = "66")]
    public override void SetMixerGroup(AudioMixerGroup mixerGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F23 token=0x6004F23 RVA=0x1E562A0");
    }

    [Token(Token = "0x6004F24")]
    [Address(RVA = "0x1E52420", Offset = "0x1E50E20", VA = "0x181E52420", Slot = "82")]
    public override void SetBaseVolume(float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F24 token=0x6004F24 RVA=0x1E52420");
    }

    [Token(Token = "0x6004F25")]
    [Address(RVA = "0x1E562F0", Offset = "0x1E54CF0", VA = "0x181E562F0", Slot = "78")]
    public override void UpdateSourceVolume(float speed = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F25 token=0x6004F25 RVA=0x1E562F0");
    }

    [Token(Token = "0x6004F26")]
    [Address(RVA = "0x1E56520", Offset = "0x1E54F20", VA = "0x181E56520", Slot = "84")]
    public override void UpdateSpatialParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F26 token=0x6004F26 RVA=0x1E56520");
    }

    [Token(Token = "0x6004F27")]
    [Address(RVA = "0x1E56650", Offset = "0x1E55050", VA = "0x181E56650", Slot = "79")]
    protected override float CalculateFinalVolume(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F27 token=0x6004F27 RVA=0x1E56650");
    }

    [Token(Token = "0x6004F28")]
    [Address(RVA = "0x1E56690", Offset = "0x1E55090", VA = "0x181E56690", Slot = "87")]
    public override float GetPitch(int clipIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F28 token=0x6004F28 RVA=0x1E56690");
    }

    [Token(Token = "0x6004F29")]
    [Address(RVA = "0x1E566D0", Offset = "0x1E550D0", VA = "0x181E566D0", Slot = "91")]
    protected override double GetActualStartTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F29 token=0x6004F29 RVA=0x1E566D0");
    }

    [Token(Token = "0x6004F2A")]
    [Address(RVA = "0x1E566F0", Offset = "0x1E550F0", VA = "0x181E566F0")]
    private BaseSpatialAudioSource CreateSecondSpatializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F2A token=0x6004F2A RVA=0x1E566F0");
    }

    [Token(Token = "0x6004F2B")]
    [Address(RVA = "0x1E56760", Offset = "0x1E55160", VA = "0x181E56760")]
    private AudioSource CreateSecondAudioSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F2B token=0x6004F2B RVA=0x1E56760");
    }

    [Token(Token = "0x6004F2C")]
    [Address(RVA = "0x1E567D0", Offset = "0x1E551D0", VA = "0x181E567D0", Slot = "73")]
    protected override void SyncPlayback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F2C token=0x6004F2C RVA=0x1E567D0");
    }

    [Token(Token = "0x6004F2D")]
    [Address(RVA = "0x1E56840", Offset = "0x1E55240", VA = "0x181E56840")]
    public SuperSourceDistant()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004F2D token=0x6004F2D RVA=0x1E56840");
    }
}

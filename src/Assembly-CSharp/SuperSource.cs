// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.SpatialSystem;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

[Token(Token = "0x2000B29")]
public class SuperSource : BetterSource
{
    [Token(Token = "0x400433A")]
    [FieldOffset(Offset = "0x140")]
    protected AudioSource Source2;

    [Token(Token = "0x400433B")]
    private const float MIN_PLAYBACK_VOLUME = 0.001f;

    [Token(Token = "0x400433C")]
    [FieldOffset(Offset = "0x148")]
    private BaseSpatialAudioSource _secondSourceSpatializer;

    [Token(Token = "0x400433D")]
    [FieldOffset(Offset = "0x150")]
    private float _secondPreEffectsVolume;

    [Token(Token = "0x17000C36")]
    public override bool Loop
    {
        [Token(Token = "0x6004EC4")]
        [Address(RVA = "0x1E4BE90", Offset = "0x1E4A890", VA = "0x181E4BE90", Slot = "51")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EC4 token=0x6004EC4 RVA=0x1E4BE90"); }
        [Token(Token = "0x6004EC5")]
        [Address(RVA = "0x1E51B50", Offset = "0x1E50550", VA = "0x181E51B50", Slot = "50")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EC5 token=0x6004EC5 RVA=0x1E51B50"); }
    }

    [Token(Token = "0x17000C37")]
    public override bool EnableSpatialization
    {
        [Token(Token = "0x6004EC6")]
        [Address(RVA = "0x1E34420", Offset = "0x1E32E20", VA = "0x181E34420", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EC6 token=0x6004EC6 RVA=0x1E34420"); }
        [Token(Token = "0x6004EC7")]
        [Address(RVA = "0x1E51BA0", Offset = "0x1E505A0", VA = "0x181E51BA0", Slot = "18")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EC7 token=0x6004EC7 RVA=0x1E51BA0"); }
    }

    [Token(Token = "0x17000C38")]
    public override bool EnableReverb
    {
        [Token(Token = "0x6004EC8")]
        [Address(RVA = "0x1E345E0", Offset = "0x1E32FE0", VA = "0x181E345E0", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EC8 token=0x6004EC8 RVA=0x1E345E0"); }
        [Token(Token = "0x6004EC9")]
        [Address(RVA = "0x1E51CD0", Offset = "0x1E506D0", VA = "0x181E51CD0", Slot = "24")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EC9 token=0x6004EC9 RVA=0x1E51CD0"); }
    }

    [Token(Token = "0x17000C39")]
    public override float ReverbSendDB
    {
        [Token(Token = "0x6004ECA")]
        [Address(RVA = "0x1E346A0", Offset = "0x1E330A0", VA = "0x181E346A0", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ECA token=0x6004ECA RVA=0x1E346A0"); }
        [Token(Token = "0x6004ECB")]
        [Address(RVA = "0x1E51E00", Offset = "0x1E50800", VA = "0x181E51E00", Slot = "26")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ECB token=0x6004ECB RVA=0x1E51E00"); }
    }

    [Token(Token = "0x17000C3A")]
    public override float EarlyReflectionsSendDB
    {
        [Token(Token = "0x6004ECC")]
        [Address(RVA = "0x1E34700", Offset = "0x1E33100", VA = "0x181E34700", Slot = "27")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ECC token=0x6004ECC RVA=0x1E34700"); }
        [Token(Token = "0x6004ECD")]
        [Address(RVA = "0x1E51F30", Offset = "0x1E50930", VA = "0x181E51F30", Slot = "28")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ECD token=0x6004ECD RVA=0x1E51F30"); }
    }

    [Token(Token = "0x17000C3B")]
    public override float ReverbReach
    {
        [Token(Token = "0x6004ECE")]
        [Address(RVA = "0x1E34760", Offset = "0x1E33160", VA = "0x181E34760", Slot = "29")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ECE token=0x6004ECE RVA=0x1E34760"); }
        [Token(Token = "0x6004ECF")]
        [Address(RVA = "0x1E52060", Offset = "0x1E50A60", VA = "0x181E52060", Slot = "30")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ECF token=0x6004ECF RVA=0x1E52060"); }
    }

    [Token(Token = "0x6004ED0")]
    [Address(RVA = "0x1E52190", Offset = "0x1E50B90", VA = "0x181E52190", Slot = "33")]
    public override AudioClip GetClip(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ED0 token=0x6004ED0 RVA=0x1E52190");
    }

    [Token(Token = "0x6004ED1")]
    [Address(RVA = "0x1E521C0", Offset = "0x1E50BC0", VA = "0x181E521C0", Slot = "34")]
    public override float GetVolume(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ED1 token=0x6004ED1 RVA=0x1E521C0");
    }

    [Token(Token = "0x6004ED2")]
    [Address(RVA = "0x1E521F0", Offset = "0x1E50BF0", VA = "0x181E521F0", Slot = "35")]
    public override void SetClip(int id, AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ED2 token=0x6004ED2 RVA=0x1E521F0");
    }

    [Token(Token = "0x6004ED3")]
    [Address(RVA = "0x1E522C0", Offset = "0x1E50CC0", VA = "0x181E522C0", Slot = "36")]
    public override void SetCustomCurve(AudioSourceCurveType type, AnimationCurve curve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ED3 token=0x6004ED3 RVA=0x1E522C0");
    }

    [Token(Token = "0x6004ED4")]
    [Address(RVA = "0x1E523D0", Offset = "0x1E50DD0", VA = "0x181E523D0", Slot = "66")]
    public override void SetMixerGroup(AudioMixerGroup mixerGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ED4 token=0x6004ED4 RVA=0x1E523D0");
    }

    [Token(Token = "0x6004ED5")]
    [Address(RVA = "0x1E52420", Offset = "0x1E50E20", VA = "0x181E52420", Slot = "82")]
    public override void SetBaseVolume(float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ED5 token=0x6004ED5 RVA=0x1E52420");
    }

    [Token(Token = "0x6004ED6")]
    [Address(RVA = "0x1E52470", Offset = "0x1E50E70", VA = "0x181E52470", Slot = "78")]
    public override void UpdateSourceVolume(float speed = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ED6 token=0x6004ED6 RVA=0x1E52470");
    }

    [Token(Token = "0x6004ED7")]
    [Address(RVA = "0x1E526A0", Offset = "0x1E510A0", VA = "0x181E526A0", Slot = "79")]
    protected override float CalculateFinalVolume(int id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ED7 token=0x6004ED7 RVA=0x1E526A0");
    }

    [Token(Token = "0x6004ED8")]
    [Address(RVA = "0x1E526E0", Offset = "0x1E510E0", VA = "0x181E526E0", Slot = "57")]
    protected override void OnInit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ED8 token=0x6004ED8 RVA=0x1E526E0");
    }

    [Token(Token = "0x6004ED9")]
    [Address(RVA = "0x1E52D90", Offset = "0x1E51790", VA = "0x181E52D90", Slot = "76")]
    public override void Clear(float spatial = 1f, float pitch = 1f, float panStereo = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004ED9 token=0x6004ED9 RVA=0x1E52D90");
    }

    [Token(Token = "0x6004EDA")]
    [Address(RVA = "0x1E52DB0", Offset = "0x1E517B0", VA = "0x181E52DB0", Slot = "39")]
    protected override void SetSourceActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EDA token=0x6004EDA RVA=0x1E52DB0");
    }

    [Token(Token = "0x6004EDB")]
    [Address(RVA = "0x1E52E00", Offset = "0x1E51800", VA = "0x181E52E00", Slot = "43")]
    public override void SetSpatialBlend(float spatialBlend = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EDB token=0x6004EDB RVA=0x1E52E00");
    }

    [Token(Token = "0x6004EDC")]
    [Address(RVA = "0x1E52E50", Offset = "0x1E51850", VA = "0x181E52E50", Slot = "44")]
    public override void SetDopplerLevel(float dopplerLevel = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EDC token=0x6004EDC RVA=0x1E52E50");
    }

    [Token(Token = "0x6004EDD")]
    [Address(RVA = "0x1E52EC0", Offset = "0x1E518C0", VA = "0x181E52EC0", Slot = "45")]
    public override void Mute(bool muted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EDD token=0x6004EDD RVA=0x1E52EC0");
    }

    [Token(Token = "0x6004EDE")]
    [Address(RVA = "0x1E52F10", Offset = "0x1E51910", VA = "0x181E52F10", Slot = "67")]
    protected override void PreparePlayback(AudioClip clip1, AudioClip clip2, float balance, float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EDE token=0x6004EDE RVA=0x1E52F10");
    }

    [Token(Token = "0x6004EDF")]
    [Address(RVA = "0x1E52F50", Offset = "0x1E51950", VA = "0x181E52F50", Slot = "68")]
    protected override void PrepareClips(AudioClip clip1, AudioClip clip2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EDF token=0x6004EDF RVA=0x1E52F50");
    }

    [Token(Token = "0x6004EE0")]
    [Address(RVA = "0x1E52FA0", Offset = "0x1E519A0", VA = "0x181E52FA0", Slot = "70")]
    protected override void StartPlayback(AudioClip clip1, AudioClip clip2, float balance, float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EE0 token=0x6004EE0 RVA=0x1E52FA0");
    }

    [Token(Token = "0x6004EE1")]
    [Address(RVA = "0x1E530D0", Offset = "0x1E51AD0", VA = "0x181E530D0")]
    private void PlayInternal(AudioSource source, AudioClip clip, float preEffectsVolume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EE1 token=0x6004EE1 RVA=0x1E530D0");
    }

    [Token(Token = "0x6004EE2")]
    [Address(RVA = "0x1E531D0", Offset = "0x1E51BD0", VA = "0x181E531D0", Slot = "69")]
    protected override void PrepareScheduledPlayback(AudioClip clip1, AudioClip clip2, float balance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EE2 token=0x6004EE2 RVA=0x1E531D0");
    }

    [Token(Token = "0x6004EE3")]
    [Address(RVA = "0x1E53220", Offset = "0x1E51C20", VA = "0x181E53220", Slot = "71")]
    protected override void StartScheduledPlayback(double time, AudioClip clip1, AudioClip clip2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EE3 token=0x6004EE3 RVA=0x1E53220");
    }

    [Token(Token = "0x6004EE4")]
    [Address(RVA = "0x1E53320", Offset = "0x1E51D20", VA = "0x181E53320")]
    private void PlayScheduledInternal(AudioSource source, AudioClip clip, double time, float preEffectsVolume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EE4 token=0x6004EE4 RVA=0x1E53320");
    }

    [Token(Token = "0x6004EE5")]
    [Address(RVA = "0x1E53440", Offset = "0x1E51E40", VA = "0x181E53440", Slot = "49")]
    public override void SetScheduledEndTime(double time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EE5 token=0x6004EE5 RVA=0x1E53440");
    }

    [Token(Token = "0x6004EE6")]
    [Address(RVA = "0x1E534B0", Offset = "0x1E51EB0", VA = "0x181E534B0", Slot = "52")]
    public override void SetPitch(float p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EE6 token=0x6004EE6 RVA=0x1E534B0");
    }

    [Token(Token = "0x6004EE7")]
    [Address(RVA = "0x1E53510", Offset = "0x1E51F10", VA = "0x181E53510", Slot = "53")]
    public override void SetPitch(int clipIndex, float p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EE7 token=0x6004EE7 RVA=0x1E53510");
    }

    [Token(Token = "0x6004EE8")]
    [Address(RVA = "0x1E53560", Offset = "0x1E51F60", VA = "0x181E53560", Slot = "54")]
    public override void SetPanStereo(float pan = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EE8 token=0x6004EE8 RVA=0x1E53560");
    }

    [Token(Token = "0x6004EE9")]
    [Address(RVA = "0x1E535B0", Offset = "0x1E51FB0", VA = "0x181E535B0", Slot = "55")]
    public override void SetTime(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EE9 token=0x6004EE9 RVA=0x1E535B0");
    }

    [Token(Token = "0x6004EEA")]
    [Address(RVA = "0x1E53A40", Offset = "0x1E52440", VA = "0x181E53A40", Slot = "56")]
    public override void SetSpread(float spread)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EEA token=0x6004EEA RVA=0x1E53A40");
    }

    [Token(Token = "0x6004EEB")]
    [Address(RVA = "0x1E53AB0", Offset = "0x1E524B0", VA = "0x181E53AB0", Slot = "87")]
    public override float GetPitch(int clipIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EEB token=0x6004EEB RVA=0x1E53AB0");
    }

    [Token(Token = "0x6004EEC")]
    [Address(RVA = "0x1E53AF0", Offset = "0x1E524F0", VA = "0x181E53AF0", Slot = "89")]
    protected override void TrySetDefaultScheduledEndTime(double startTime, AudioClip clip1, AudioClip clip2, float pitch1, float pitch2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EEC token=0x6004EEC RVA=0x1E53AF0");
    }

    [Token(Token = "0x6004EED")]
    [Address(RVA = "0x1E53B90", Offset = "0x1E52590", VA = "0x181E53B90")]
    protected void TrySetDefaultScheduledEndTimeInternal(AudioSource source, double startTime, AudioClip clip, float pitch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EED token=0x6004EED RVA=0x1E53B90");
    }

    [Token(Token = "0x6004EEE")]
    [Address(RVA = "0x1E53CD0", Offset = "0x1E526D0", VA = "0x181E53CD0", Slot = "72")]
    protected override void StopPlayback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EEE token=0x6004EEE RVA=0x1E53CD0");
    }

    [Token(Token = "0x6004EEF")]
    [Address(RVA = "0x1E53E60", Offset = "0x1E52860", VA = "0x181E53E60", Slot = "77")]
    protected override void ClearClips()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EEF token=0x6004EEF RVA=0x1E53E60");
    }

    [Token(Token = "0x6004EF0")]
    [Address(RVA = "0x1E53EB0", Offset = "0x1E528B0", VA = "0x181E53EB0", Slot = "83")]
    public override void SetPriority(int priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EF0 token=0x6004EF0 RVA=0x1E53EB0");
    }

    [Token(Token = "0x6004EF1")]
    [Address(RVA = "0x1E53F00", Offset = "0x1E52900", VA = "0x181E53F00", Slot = "64")]
    public override void Balance(float p)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EF1 token=0x6004EF1 RVA=0x1E53F00");
    }

    [Token(Token = "0x6004EF2")]
    [Address(RVA = "0x1E53F20", Offset = "0x1E52920", VA = "0x181E53F20", Slot = "65")]
    public override void SetRolloff(float distance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EF2 token=0x6004EF2 RVA=0x1E53F20");
    }

    [Token(Token = "0x6004EF3")]
    [Address(RVA = "0x1E53F80", Offset = "0x1E52980", VA = "0x181E53F80", Slot = "84")]
    public override void UpdateSpatialParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EF3 token=0x6004EF3 RVA=0x1E53F80");
    }

    [Token(Token = "0x6004EF4")]
    [Address(RVA = "0x1E540B0", Offset = "0x1E52AB0", VA = "0x181E540B0")]
    private BaseSpatialAudioSource CreateSecondSpatializer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EF4 token=0x6004EF4 RVA=0x1E540B0");
    }

    [Token(Token = "0x6004EF5")]
    [Address(RVA = "0x1E54120", Offset = "0x1E52B20", VA = "0x181E54120")]
    private AudioSource CreateSecondAudioSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EF5 token=0x6004EF5 RVA=0x1E54120");
    }

    [Token(Token = "0x6004EF6")]
    [Address(RVA = "0x1E54190", Offset = "0x1E52B90", VA = "0x181E54190", Slot = "73")]
    protected override void SyncPlayback()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EF6 token=0x6004EF6 RVA=0x1E54190");
    }

    [Token(Token = "0x6004EF7")]
    [Address(RVA = "0x1E4D340", Offset = "0x1E4BD40", VA = "0x181E4D340")]
    public SuperSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004EF7 token=0x6004EF7 RVA=0x1E4D340");
    }
}

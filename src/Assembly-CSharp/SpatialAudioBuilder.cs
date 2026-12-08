// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using EFT;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

[Token(Token = "0x2000AC2")]
public struct SpatialAudioBuilder
{
    [Token(Token = "0x40040E2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly BetterAudio _audioSystem;

    [Token(Token = "0x40040E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
    private readonly AudioClip _clip;

    [Token(Token = "0x40040E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly SoundBank _soundBank;

    [Token(Token = "0x40040E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private Vector3 _position;

    [Token(Token = "0x40040E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
    private float _distance;

    [Token(Token = "0x40040E7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    private BetterAudio.AudioSourceGroupType _groupType;

    [Token(Token = "0x40040E8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    private float _rolloff;

    [Token(Token = "0x40040E9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    private PlayOptions _options;

    [Token(Token = "0x40040EA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private bool _useFixedDelay;

    [Token(Token = "0x40040EB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x84")]
    private float _delayTime;

    [Token(Token = "0x40040EC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
    private bool _usePhysicalDelay;

    [Token(Token = "0x40040ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    private GameObject _trackingObject;

    [Token(Token = "0x40040EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    private IPlayer _trackingPlayer;

    [Token(Token = "0x40040EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    private bool _useLimiter;

    [Token(Token = "0x40040F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA4")]
    private Vector2 _limitGagRadius;

    [Token(Token = "0x40040F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xAC")]
    private float _limitChokeTime;

    [Token(Token = "0x40040F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
    private string _limitKey;

    [Token(Token = "0x6004B7D")]
    [Address(RVA = "0x1E19BA0", Offset = "0x1E185A0", VA = "0x181E19BA0")]
    internal SpatialAudioBuilder(BetterAudio audioSystem, AudioClip clip, int rolloff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B7D token=0x6004B7D RVA=0x1E19BA0");
    }

    [Token(Token = "0x6004B7E")]
    [Address(RVA = "0x1E19CB0", Offset = "0x1E186B0", VA = "0x181E19CB0")]
    internal SpatialAudioBuilder(BetterAudio audioSystem, SoundBank soundBank)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B7E token=0x6004B7E RVA=0x1E19CB0");
    }

    [Token(Token = "0x6004B7F")]
    [Address(RVA = "0x1E19DB0", Offset = "0x1E187B0", VA = "0x181E19DB0")]
    private void InitDefaults()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B7F token=0x6004B7F RVA=0x1E19DB0");
    }

    [Token(Token = "0x6004B80")]
    [Address(RVA = "0x1E19EC0", Offset = "0x1E188C0", VA = "0x181E19EC0")]
    public SpatialAudioBuilder At(Vector3 position, float knownDistance = -1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B80 token=0x6004B80 RVA=0x1E19EC0");
    }

    [Token(Token = "0x6004B81")]
    [Address(RVA = "0x1E19F50", Offset = "0x1E18950", VA = "0x181E19F50")]
    public SpatialAudioBuilder AtListener(bool atListener = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B81 token=0x6004B81 RVA=0x1E19F50");
    }

    [Token(Token = "0x6004B82")]
    [Address(RVA = "0x1E19FD0", Offset = "0x1E189D0", VA = "0x181E19FD0")]
    public SpatialAudioBuilder InGroup(BetterAudio.AudioSourceGroupType groupType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B82 token=0x6004B82 RVA=0x1E19FD0");
    }

    [Token(Token = "0x6004B83")]
    [Address(RVA = "0x1E1A050", Offset = "0x1E18A50", VA = "0x181E1A050")]
    public SpatialAudioBuilder WithRolloff(float rolloff)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B83 token=0x6004B83 RVA=0x1E1A050");
    }

    [Token(Token = "0x6004B84")]
    [Address(RVA = "0x1E1A0D0", Offset = "0x1E18AD0", VA = "0x181E1A0D0")]
    public SpatialAudioBuilder WithVolume(float volume)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B84 token=0x6004B84 RVA=0x1E1A0D0");
    }

    [Token(Token = "0x6004B85")]
    [Address(RVA = "0x1E1A150", Offset = "0x1E18B50", VA = "0x181E1A150")]
    public SpatialAudioBuilder WithPitch(float pitch)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B85 token=0x6004B85 RVA=0x1E1A150");
    }

    [Token(Token = "0x6004B86")]
    [Address(RVA = "0x1E1A1D0", Offset = "0x1E18BD0", VA = "0x181E1A1D0")]
    public SpatialAudioBuilder WithMixerGroup(AudioMixerGroup mixerGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B86 token=0x6004B86 RVA=0x1E1A1D0");
    }

    [Token(Token = "0x6004B87")]
    [Address(RVA = "0x1E1A2B0", Offset = "0x1E18CB0", VA = "0x181E1A2B0")]
    public SpatialAudioBuilder WithOcclusion(bool useOcclusion, [Optional] [MetadataOffset(Offset = "0x106137")] EOcclusionTest testType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B87 token=0x6004B87 RVA=0x1E1A2B0");
    }

    [Token(Token = "0x6004B88")]
    [Address(RVA = "0x1E1A340", Offset = "0x1E18D40", VA = "0x181E1A340")]
    public SpatialAudioBuilder WithEnvironment(EnvironmentType environment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B88 token=0x6004B88 RVA=0x1E1A340");
    }

    [Token(Token = "0x6004B89")]
    [Address(RVA = "0x1E1A3C0", Offset = "0x1E18DC0", VA = "0x181E1A3C0")]
    public SpatialAudioBuilder Spatialize(bool spatialize = true, float spatialBlend = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B89 token=0x6004B89 RVA=0x1E1A3C0");
    }

    [Token(Token = "0x6004B8A")]
    [Address(RVA = "0x1E1A450", Offset = "0x1E18E50", VA = "0x181E1A450")]
    public SpatialAudioBuilder WithClipStartOffset(float clipStartOffsetSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B8A token=0x6004B8A RVA=0x1E1A450");
    }

    [Token(Token = "0x6004B8B")]
    [Address(RVA = "0x1E1A4E0", Offset = "0x1E18EE0", VA = "0x181E1A4E0")]
    public SpatialAudioBuilder WithDelay(float delayInSeconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B8B token=0x6004B8B RVA=0x1E1A4E0");
    }

    [Token(Token = "0x6004B8C")]
    [Address(RVA = "0x1E1A570", Offset = "0x1E18F70", VA = "0x181E1A570")]
    public SpatialAudioBuilder WithPhysicalDelay()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B8C token=0x6004B8C RVA=0x1E1A570");
    }

    [Token(Token = "0x6004B8D")]
    [Address(RVA = "0x1E1A600", Offset = "0x1E19000", VA = "0x181E1A600")]
    public SpatialAudioBuilder TrackedBy(GameObject gameObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B8D token=0x6004B8D RVA=0x1E1A600");
    }

    [Token(Token = "0x6004B8E")]
    [Address(RVA = "0x1E1A760", Offset = "0x1E19160", VA = "0x181E1A760")]
    public SpatialAudioBuilder ForPlayer(IPlayer player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B8E token=0x6004B8E RVA=0x1E1A760");
    }

    [Token(Token = "0x6004B8F")]
    [Address(RVA = "0x1E1A8C0", Offset = "0x1E192C0", VA = "0x181E1A8C0")]
    public SpatialAudioBuilder WithLimiter(string gagKey, Vector2 gagRadius, float chokeTime = 0f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B8F token=0x6004B8F RVA=0x1E1A8C0");
    }

    [Token(Token = "0x6004B90")]
    [Address(RVA = "0x1E1A9C0", Offset = "0x1E193C0", VA = "0x181E1A9C0")]
    public SpatialAudioBuilder WithOcclusionOffset(Vector3 offset, bool positionStatic = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B90 token=0x6004B90 RVA=0x1E1A9C0");
    }

    [Token(Token = "0x6004B91")]
    [Address(RVA = "0x1E1AA50", Offset = "0x1E19450", VA = "0x181E1AA50")]
    public SpatialAudioBuilder RequiresUpdate(bool needUpdate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B91 token=0x6004B91 RVA=0x1E1AA50");
    }

    [Token(Token = "0x6004B92")]
    [Address(RVA = "0x1E1AAD0", Offset = "0x1E194D0", VA = "0x181E1AAD0")]
    public SpatialAudioBuilder WithReverb(bool enable = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B92 token=0x6004B92 RVA=0x1E1AAD0");
    }

    [Token(Token = "0x6004B93")]
    [Address(RVA = "0x1E1AB50", Offset = "0x1E19550", VA = "0x181E1AB50")]
    public SpatialAudioBuilder WithEQ(bool enable = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B93 token=0x6004B93 RVA=0x1E1AB50");
    }

    [Token(Token = "0x6004B94")]
    [Address(RVA = "0x1E1ABD0", Offset = "0x1E195D0", VA = "0x181E1ABD0")]
    public SpatialAudioBuilder WithCustomOutputGroup(BetterAudio.AudioSourceGroupType customOutputGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B94 token=0x6004B94 RVA=0x1E1ABD0");
    }

    [Token(Token = "0x6004B95")]
    [Address(RVA = "0x1E1AC50", Offset = "0x1E19650", VA = "0x181E1AC50")]
    public SpatialAudioBuilder WithBankBlend(float bankBlendValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B95 token=0x6004B95 RVA=0x1E1AC50");
    }

    [Token(Token = "0x6004B96")]
    [Address(RVA = "0x1E1ACD0", Offset = "0x1E196D0", VA = "0x181E1ACD0")]
    public SpatialAudioBuilder AsLooped()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B96 token=0x6004B96 RVA=0x1E1ACD0");
    }

    [Token(Token = "0x6004B97")]
    [Address(RVA = "0x1E1AD50", Offset = "0x1E19750", VA = "0x181E1AD50")]
    public AudioHandle Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B97 token=0x6004B97 RVA=0x1E1AD50");
    }

    [Token(Token = "0x6004B98")]
    [Address(RVA = "0x1E1B010", Offset = "0x1E19A10", VA = "0x181E1B010")]
    private float CalculateDistance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B98 token=0x6004B98 RVA=0x1E1B010");
    }

    [Token(Token = "0x6004B99")]
    [Address(RVA = "0x1E1B070", Offset = "0x1E19A70", VA = "0x181E1B070")]
    private void GetOptionsWithDistanceBlend(out PlayOptions opts)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B99 token=0x6004B99 RVA=0x1E1B070");
    }

    [Token(Token = "0x6004B9A")]
    [Address(RVA = "0x1E1B100", Offset = "0x1E19B00", VA = "0x181E1B100")]
    private bool TryFireLimiter(out BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B9A token=0x6004B9A RVA=0x1E1B100");
    }

    [Token(Token = "0x6004B9B")]
    [Address(RVA = "0x1E1B680", Offset = "0x1E1A080", VA = "0x181E1B680")]
    private bool TryFirePhysicalDelay(out BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B9B token=0x6004B9B RVA=0x1E1B680");
    }

    [Token(Token = "0x6004B9C")]
    [Address(RVA = "0x1E1B9E0", Offset = "0x1E1A3E0", VA = "0x181E1B9E0")]
    private bool TryFireFixedDelay(out BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B9C token=0x6004B9C RVA=0x1E1B9E0");
    }

    [Token(Token = "0x6004B9D")]
    [Address(RVA = "0x1E1BDA0", Offset = "0x1E1A7A0", VA = "0x181E1BDA0")]
    private bool TryFireTracked(out BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B9D token=0x6004B9D RVA=0x1E1BDA0");
    }

    [Token(Token = "0x6004B9E")]
    [Address(RVA = "0x1E1C390", Offset = "0x1E1AD90", VA = "0x181E1C390")]
    private void FireSimple(out BetterSource source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004B9E token=0x6004B9E RVA=0x1E1C390");
    }
}

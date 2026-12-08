// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001186")]
[RequireComponent(typeof(MetaXRAudioSource), typeof(MetaXRAudioSourceExperimentalFeatures))]
public sealed class MetaSpatialAudioSource : BaseSpatialAudioSource
{
    [Token(Token = "0x4006B6C")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private MetaXRAudioSource _metaXRAudioSource;

    [Token(Token = "0x4006B6D")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private MetaXRAudioSourceExperimentalFeatures _metaXRAudioSourceExperimental;

    [Token(Token = "0x4006B6E")]
    [FieldOffset(Offset = "0x38")]
    private bool _isActive;

    [Token(Token = "0x4006B6F")]
    [FieldOffset(Offset = "0x40")]
    private AudioGroupPreset _preset;

    [Token(Token = "0x4006B70")]
    [FieldOffset(Offset = "0x48")]
    private AudioGroupPreset.AcousticSettings _acousticSettings;

    [Token(Token = "0x17001192")]
    public override bool EnableSpatialization
    {
        [Token(Token = "0x60073CA")]
        [Address(RVA = "0x21FEBE0", Offset = "0x21FD5E0", VA = "0x1821FEBE0", Slot = "17")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073CA token=0x60073CA RVA=0x21FEBE0"); }
        [Token(Token = "0x60073CB")]
        [Address(RVA = "0x21FEC00", Offset = "0x21FD600", VA = "0x1821FEC00", Slot = "18")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073CB token=0x60073CB RVA=0x21FEC00"); }
    }

    [Token(Token = "0x17001193")]
    public override float HrtfIntensity
    {
        [Token(Token = "0x60073CC")]
        [Address(RVA = "0x21FEC40", Offset = "0x21FD640", VA = "0x1821FEC40", Slot = "19")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073CC token=0x60073CC RVA=0x21FEC40"); }
        [Token(Token = "0x60073CD")]
        [Address(RVA = "0x21FEC60", Offset = "0x21FD660", VA = "0x1821FEC60", Slot = "20")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073CD token=0x60073CD RVA=0x21FEC60"); }
    }

    [Token(Token = "0x17001194")]
    public override float DirectivityIntensity
    {
        [Token(Token = "0x60073CE")]
        [Address(RVA = "0x21FECA0", Offset = "0x21FD6A0", VA = "0x1821FECA0", Slot = "21")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073CE token=0x60073CE RVA=0x21FECA0"); }
        [Token(Token = "0x60073CF")]
        [Address(RVA = "0x21FECC0", Offset = "0x21FD6C0", VA = "0x1821FECC0", Slot = "22")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073CF token=0x60073CF RVA=0x21FECC0"); }
    }

    [Token(Token = "0x17001195")]
    public override bool EnableReverb
    {
        [Token(Token = "0x60073D0")]
        [Address(RVA = "0x1B66830", Offset = "0x1B65230", VA = "0x181B66830", Slot = "23")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073D0 token=0x60073D0 RVA=0x1B66830"); }
        [Token(Token = "0x60073D1")]
        [Address(RVA = "0x21FED00", Offset = "0x21FD700", VA = "0x1821FED00", Slot = "24")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073D1 token=0x60073D1 RVA=0x21FED00"); }
    }

    [Token(Token = "0x17001196")]
    public override bool EnableDirectSound
    {
        [Token(Token = "0x60073D2")]
        [Address(RVA = "0x21FED20", Offset = "0x21FD720", VA = "0x1821FED20", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073D2 token=0x60073D2 RVA=0x21FED20"); }
        [Token(Token = "0x60073D3")]
        [Address(RVA = "0x21FED40", Offset = "0x21FD740", VA = "0x1821FED40", Slot = "26")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073D3 token=0x60073D3 RVA=0x21FED40"); }
    }

    [Token(Token = "0x17001197")]
    public override float ReverbSendDB
    {
        [Token(Token = "0x60073D4")]
        [Address(RVA = "0x21FED60", Offset = "0x21FD760", VA = "0x1821FED60", Slot = "27")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073D4 token=0x60073D4 RVA=0x21FED60"); }
        [Token(Token = "0x60073D5")]
        [Address(RVA = "0x21FED80", Offset = "0x21FD780", VA = "0x1821FED80", Slot = "28")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073D5 token=0x60073D5 RVA=0x21FED80"); }
    }

    [Token(Token = "0x17001198")]
    public override float EarlyReflectionsSendDB
    {
        [Token(Token = "0x60073D6")]
        [Address(RVA = "0x1E1F900", Offset = "0x1E1E300", VA = "0x181E1F900", Slot = "29")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073D6 token=0x60073D6 RVA=0x1E1F900"); }
        [Token(Token = "0x60073D7")]
        [Address(RVA = "0x21FEDC0", Offset = "0x21FD7C0", VA = "0x1821FEDC0", Slot = "30")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073D7 token=0x60073D7 RVA=0x21FEDC0"); }
    }

    [Token(Token = "0x17001199")]
    public override float ReverbReach
    {
        [Token(Token = "0x60073D8")]
        [Address(RVA = "0x21FEE00", Offset = "0x21FD800", VA = "0x1821FEE00", Slot = "31")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073D8 token=0x60073D8 RVA=0x21FEE00"); }
        [Token(Token = "0x60073D9")]
        [Address(RVA = "0x21FEE20", Offset = "0x21FD820", VA = "0x1821FEE20", Slot = "32")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073D9 token=0x60073D9 RVA=0x21FEE20"); }
    }

    [Token(Token = "0x1700119A")]
    public override float VolumetricRadius
    {
        [Token(Token = "0x60073DA")]
        [Address(RVA = "0x21FEE60", Offset = "0x21FD860", VA = "0x1821FEE60", Slot = "33")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073DA token=0x60073DA RVA=0x21FEE60"); }
        [Token(Token = "0x60073DB")]
        [Address(RVA = "0x21FEE80", Offset = "0x21FD880", VA = "0x1821FEE80", Slot = "34")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073DB token=0x60073DB RVA=0x21FEE80"); }
    }

    [Token(Token = "0x1700119B")]
    public override bool DirectSoundEnabled
    {
        [Token(Token = "0x60073DC")]
        [Address(RVA = "0x21FED20", Offset = "0x21FD720", VA = "0x1821FED20", Slot = "35")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073DC token=0x60073DC RVA=0x21FED20"); }
        [Token(Token = "0x60073DD")]
        [Address(RVA = "0x21FED40", Offset = "0x21FD740", VA = "0x1821FED40", Slot = "36")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073DD token=0x60073DD RVA=0x21FED40"); }
    }

    [Token(Token = "0x60073DE")]
    [Address(RVA = "0x21FEEB0", Offset = "0x21FD8B0", VA = "0x1821FEEB0", Slot = "38")]
    public override void UpdateParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073DE token=0x60073DE RVA=0x21FEEB0");
    }

    [Token(Token = "0x60073DF")]
    [Address(RVA = "0x21FEEF0", Offset = "0x21FD8F0", VA = "0x1821FEEF0", Slot = "39")]
    protected override void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073DF token=0x60073DF RVA=0x21FEEF0");
    }

    [Token(Token = "0x60073E0")]
    [Address(RVA = "0x21FF040", Offset = "0x21FDA40", VA = "0x1821FF040", Slot = "41")]
    public override void SetActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073E0 token=0x60073E0 RVA=0x21FF040");
    }

    [Token(Token = "0x60073E1")]
    [Address(RVA = "0x21FF0B0", Offset = "0x21FDAB0", VA = "0x1821FF0B0", Slot = "42")]
    public override void ApplyAcousticSettings(AudioGroupPreset.AcousticSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073E1 token=0x60073E1 RVA=0x21FF0B0");
    }

    [Token(Token = "0x60073E2")]
    [Address(RVA = "0x21FF1D0", Offset = "0x21FDBD0", VA = "0x1821FF1D0", Slot = "43")]
    public override void ApplySpatializerSettings(AudioGroupPreset.SpatializerSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073E2 token=0x60073E2 RVA=0x21FF1D0");
    }

    [Token(Token = "0x60073E3")]
    [Address(RVA = "0x21FF2A0", Offset = "0x21FDCA0", VA = "0x1821FF2A0", Slot = "37")]
    public override void SetParameters(AudioGroupPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073E3 token=0x60073E3 RVA=0x21FF2A0");
    }

    [Token(Token = "0x60073E4")]
    [Address(RVA = "0x21FF440", Offset = "0x21FDE40", VA = "0x1821FF440", Slot = "40")]
    public override void ManualUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073E4 token=0x60073E4 RVA=0x21FF440");
    }

    [Token(Token = "0x60073E5")]
    [Address(RVA = "0x21FF640", Offset = "0x21FE040", VA = "0x1821FF640", Slot = "44")]
    public override void ResetToDefault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073E5 token=0x60073E5 RVA=0x21FF640");
    }

    [Token(Token = "0x60073E6")]
    [Address(RVA = "0x136B500", Offset = "0x1369F00", VA = "0x18136B500")]
    public MetaSpatialAudioSource()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060073E6 token=0x60073E6 RVA=0x136B500");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio;
using Audio.AuxiliaryAudioUtils;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using UnityEngine.Audio;

namespace EFT.ActiveHeadphones;

[Token(Token = "0x200247E")]
public class ActiveHeadphonesThreeBandEQ : BaseActiveHeadphonesMixerDependentComponent
{
    [Token(Token = "0x400CEB1")]
    private const string HEADPHONES_BAND1_GAIN = "HeadphonesBand1Gain";

    [Token(Token = "0x400CEB2")]
    private const string HEADPHONES_BAND1_FREQ = "HeadphonesBand1Freq";

    [Token(Token = "0x400CEB3")]
    private const string HEADPHONES_BAND1_Q = "HeadphonesBand1Q";

    [Token(Token = "0x400CEB4")]
    private const string HEADPHONES_BAND2_GAIN = "HeadphonesBand2Gain";

    [Token(Token = "0x400CEB5")]
    private const string HEADPHONES_BAND2_FREQ = "HeadphonesBand2Freq";

    [Token(Token = "0x400CEB6")]
    private const string HEADPHONES_BAND2_Q = "HeadphonesBand2Q";

    [Token(Token = "0x400CEB7")]
    private const string HEADPHONES_BAND3_GAIN = "HeadphonesBand3Gain";

    [Token(Token = "0x400CEB8")]
    private const string HEADPHONES_BAND3_FREQ = "HeadphonesBand3Freq";

    [Token(Token = "0x400CEB9")]
    private const string HEADPHONES_BAND3_Q = "HeadphonesBand3Q";

    [Token(Token = "0x400CEBA")]
    private const string HEADPHONES_HIGH_PASS_FREQ = "HeadphonesHighpassFreq";

    [Token(Token = "0x400CEBB")]
    private const string HEADPHONES_HIGHPASS_RESONANCE = "HeadphonesHighpassResonance";

    [Token(Token = "0x400CEBC")]
    private const string HEADPHONES_LOWPASS_FREQ = "HeadphonesLowpassFreq";

    [Token(Token = "0x400CEBD")]
    [FieldOffset(Offset = "0x30")]
    private readonly EQBandExposedParameters _eqBand1Params;

    [Token(Token = "0x400CEBE")]
    [FieldOffset(Offset = "0x38")]
    private readonly EQBandExposedParameters _eqBand2Params;

    [Token(Token = "0x400CEBF")]
    [FieldOffset(Offset = "0x40")]
    private readonly EQBandExposedParameters _eqBand3Params;

    [Token(Token = "0x600E66D")]
    [Address(RVA = "0xCD33D0", Offset = "0xCD1DD0", VA = "0x180CD33D0")]
    public ActiveHeadphonesThreeBandEQ(
        AudioMixer masterMixer,
        IAudioMixerFader mixerFader,
        ClientAudioSettings.ActiveHeadphonesSettings headphonesSettings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E66D token=0x600E66D RVA=0xCD33D0");
    }

    [Token(Token = "0x600E66E")]
    [Address(RVA = "0xCD3680", Offset = "0xCD2080", VA = "0x180CD3680", Slot = "6")]
    protected override void ConfigureTemplate(HeadphonesTemplate template, bool doFade = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E66E token=0x600E66E RVA=0xCD3680");
    }

    [Token(Token = "0x600E66F")]
    [Address(RVA = "0xCD39D0", Offset = "0xCD23D0", VA = "0x180CD39D0")]
    private void ApplyLowpass(float freq, bool doFade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E66F token=0x600E66F RVA=0xCD39D0");
    }

    [Token(Token = "0x600E670")]
    [Address(RVA = "0xCD3A40", Offset = "0xCD2440", VA = "0x180CD3A40")]
    private void ApplyHighpass(float freq, float resonance, bool doFade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E670 token=0x600E670 RVA=0xCD3A40");
    }

    [Token(Token = "0x600E671")]
    [Address(RVA = "0xCD3AF0", Offset = "0xCD24F0", VA = "0x180CD3AF0")]
    private void ApplyBandParams(EQBand band, EQBandExposedParameters exposedParameters, bool doFade)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E671 token=0x600E671 RVA=0xCD3AF0");
    }
}

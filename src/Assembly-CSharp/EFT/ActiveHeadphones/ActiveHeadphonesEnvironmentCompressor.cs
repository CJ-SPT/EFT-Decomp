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

[Token(Token = "0x200247C")]
public class ActiveHeadphonesEnvironmentCompressor : BaseActiveHeadphonesMixerDependentComponent
{
    [Token(Token = "0x400CEA7")]
    private const string COMPRESSOR_ATTACK = "CompressorAttack";

    [Token(Token = "0x400CEA8")]
    private const string COMPRESSOR_GAIN = "CompressorGain";

    [Token(Token = "0x400CEA9")]
    private const string COMPRESSOR_RELEASE = "CompressorRelease";

    [Token(Token = "0x400CEAA")]
    private const string COMPRESSOR_THRESHOLD = "CompressorThreshold";

    [Token(Token = "0x400CEAB")]
    private const string COMPRESSOR_DISTORTION = "CompressorDistortion";

    [Token(Token = "0x600E669")]
    [Address(RVA = "0xCD2B20", Offset = "0xCD1520", VA = "0x180CD2B20")]
    public ActiveHeadphonesEnvironmentCompressor(
        AudioMixer masterMixer,
        IAudioMixerFader mixerFader,
        ClientAudioSettings.ActiveHeadphonesSettings headphonesSettings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E669 token=0x600E669 RVA=0xCD2B20");
    }

    [Token(Token = "0x600E66A")]
    [Address(RVA = "0xCD3130", Offset = "0xCD1B30", VA = "0x180CD3130", Slot = "6")]
    protected override void ConfigureTemplate(HeadphonesTemplate template, bool doFade = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E66A token=0x600E66A RVA=0xCD3130");
    }
}

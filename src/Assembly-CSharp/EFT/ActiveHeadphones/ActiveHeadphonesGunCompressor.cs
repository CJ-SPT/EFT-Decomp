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

[Token(Token = "0x200247D")]
public class ActiveHeadphonesGunCompressor : BaseActiveHeadphonesMixerDependentComponent
{
    [Token(Token = "0x400CEAC")]
    private const string GUN_COMPRESSOR_ATTACK = "GunCompressorAttack";

    [Token(Token = "0x400CEAD")]
    private const string GUN_COMPRESSOR_GAIN = "GunCompressorGain";

    [Token(Token = "0x400CEAE")]
    private const string GUN_COMPRESSOR_RELEASE = "GunCompressorRelease";

    [Token(Token = "0x400CEAF")]
    private const string GUN_COMPRESSOR_THRESHOLD = "GunCompressorThreshold";

    [Token(Token = "0x400CEB0")]
    private const string GUN_COMPRESSOR_DISTORTION = "GunCompressorDistortion";

    [Token(Token = "0x600E66B")]
    [Address(RVA = "0xCD2B20", Offset = "0xCD1520", VA = "0x180CD2B20")]
    public ActiveHeadphonesGunCompressor(
        AudioMixer masterMixer,
        IAudioMixerFader mixerFader,
        ClientAudioSettings.ActiveHeadphonesSettings headphonesSettings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E66B token=0x600E66B RVA=0xCD2B20");
    }

    [Token(Token = "0x600E66C")]
    [Address(RVA = "0xCD3280", Offset = "0xCD1C80", VA = "0x180CD3280", Slot = "6")]
    protected override void ConfigureTemplate(HeadphonesTemplate template, bool doFade = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E66C token=0x600E66C RVA=0xCD3280");
    }
}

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

[Token(Token = "0x200247B")]
public class ActiveHeadphonesDefaultConfigurator : BaseActiveHeadphonesMixerDependentComponent
{
    [Token(Token = "0x400CE90")]
    private const float AMBIENT_VOLUME_OFFSET = 20f;

    [Token(Token = "0x400CE91")]
    private const float GUNS_VOLUME_OFFSET = 15f;

    [Token(Token = "0x400CE92")]
    private const string GUNS_COMPRESSOR_SEND_LEVEL = "GunsCompressorSendLevel";

    [Token(Token = "0x400CE93")]
    private const string CLIENT_PLAYER_COMPRESSOR_SEND_LEVEL = "ClientPlayerCompressorSendLevel";

    [Token(Token = "0x400CE94")]
    private const string OBSERVED_PLAYER_COMPRESSOR_SEND_LEVEL = "ObservedPlayerCompressorSendLevel";

    [Token(Token = "0x400CE95")]
    private const string NPC_COMPRESSOR_SEND_LEVEL = "NpcCompressorSendLevel";

    [Token(Token = "0x400CE96")]
    private const string ENV_TECHNICAL_COMPRESSOR_SEND_LEVEL = "EnvTechnicalCompressorSendLevel";

    [Token(Token = "0x400CE97")]
    private const string ENV_NATURE_COMPRESSOR_SEND_LEVEL = "EnvNatureCompressorSendLevel";

    [Token(Token = "0x400CE98")]
    private const string ENV_COMMON_COMPRESSOR_SEND_LEVEL = "EnvCommonCompressorSendLevel";

    [Token(Token = "0x400CE99")]
    private const string AMBIENT_COMPRESSOR_SEND_LEVEL = "AmbientCompressorSendLevel";

    [Token(Token = "0x400CE9A")]
    private const string EFFECTS_RETURNS_COMPRESSOR_SEND_LEVEL = "EffectsReturnsCompressorSendLevel";

    [Token(Token = "0x400CE9B")]
    private const string HEADPHONES_MIXER_VOLUME = "HeadphonesMixerVolume";

    [Token(Token = "0x400CE9C")]
    private const string GUNS_MIXER_TINNITUS_SEND_LEVEL = "Tinnitus1";

    [Token(Token = "0x400CE9D")]
    private const string MAIN_MIXER_TINNITUS_SEND_LEVEL = "Tinnitus2";

    [Token(Token = "0x400CE9E")]
    private const string OCCLUSION_MIXER_VOLUME = "OcclusionVolume";

    [Token(Token = "0x400CE9F")]
    private const string ENVIRONMENT_MIXER_VOLUME = "EnvironmentVolume";

    [Token(Token = "0x400CEA0")]
    private const string AMBIENT_MIXER_VOLUME = "AmbientVolume";

    [Token(Token = "0x400CEA1")]
    private const string AMBIENT_MIXER_OCCLUSION_SEND_LEVEL = "AmbientOccluded";

    [Token(Token = "0x400CEA2")]
    private const string EFFECTS_RETURNS_GROUP_VOLUME = "EffectsReturnsGroupVolume";

    [Token(Token = "0x400CEA3")]
    private const string GUNS_MIXER_VOLUME = "GunsVolume";

    [Token(Token = "0x400CEA4")]
    private const string OUT_ENVIRONMENT_VOLUME = "OutEnvironmentVolume";

    [Token(Token = "0x400CEA5")]
    private const string PRECIPITATION_IN_MIXER_VOLUME = "PrecipitationInVolume";

    [Token(Token = "0x400CEA6")]
    private const string PRECIPITATION_OUT_MIXER_VOLUME = "PrecipitationOutVolume";

    [Token(Token = "0x600E664")]
    [Address(RVA = "0xCD2B20", Offset = "0xCD1520", VA = "0x180CD2B20")]
    public ActiveHeadphonesDefaultConfigurator(
        AudioMixer masterMixer,
        IAudioMixerFader mixerFader,
        ClientAudioSettings.ActiveHeadphonesSettings headphonesSettings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E664 token=0x600E664 RVA=0xCD2B20");
    }

    [Token(Token = "0x600E665")]
    [Address(RVA = "0xCD2B30", Offset = "0xCD1530", VA = "0x180CD2B30", Slot = "5")]
    public override void Configure(HeadphonesApplyContext context, bool doFade = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E665 token=0x600E665 RVA=0xCD2B30");
    }

    [Token(Token = "0x600E666")]
    [Address(RVA = "0xCD3040", Offset = "0xCD1A40", VA = "0x180CD3040")]
    private float GetOcclusionSendLevelOffset(HeadphonesApplyContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E666 token=0x600E666 RVA=0xCD3040");
    }

    [Token(Token = "0x600E667")]
    [Address(RVA = "0xCD3060", Offset = "0xCD1A60", VA = "0x180CD3060")]
    private float GetGunsSendLevelOffset(HeadphonesApplyContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E667 token=0x600E667 RVA=0xCD3060");
    }

    [Token(Token = "0x600E668")]
    [Address(RVA = "0xCD30A0", Offset = "0xCD1AA0", VA = "0x180CD30A0", Slot = "6")]
    protected override void ConfigureTemplate(HeadphonesTemplate template, bool doFade = true)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E668 token=0x600E668 RVA=0xCD30A0");
    }
}

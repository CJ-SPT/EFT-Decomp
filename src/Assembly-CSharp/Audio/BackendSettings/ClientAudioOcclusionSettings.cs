// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace Audio.BackendSettings;

[Serializable]
[Token(Token = "0x200120D")]
public class ClientAudioOcclusionSettings
{
    [Token(Token = "0x4006EBA")]
    [FieldOffset(Offset = "0x10")]
    public LocationOcclusionBackendSettings locationOcclusionSettings;

    [Token(Token = "0x4006EBB")]
    [FieldOffset(Offset = "0x18")]
    public AudioGroupOcclusionBackendSettings[] audioGroupOcclusionSettings;

    [Token(Token = "0x4006EBC")]
    [FieldOffset(Offset = "0x20")]
    private Dictionary<BetterAudio.AudioSourceGroupType, AudioGroupOcclusionBackendSettings> _audioGroupOcclusionSettingsMap;

    [Token(Token = "0x6007656")]
    [Address(RVA = "0x222DE70", Offset = "0x222C870", VA = "0x18222DE70")]
    public bool TryGetSettingsForGroup(BetterAudio.AudioSourceGroupType groupType, out string jsonSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007656 token=0x6007656 RVA=0x222DE70");
    }

    [Token(Token = "0x6007657")]
    [Address(RVA = "0x222E140", Offset = "0x222CB40", VA = "0x18222E140")]
    public ClientAudioOcclusionSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007657 token=0x6007657 RVA=0x222E140");
    }
}

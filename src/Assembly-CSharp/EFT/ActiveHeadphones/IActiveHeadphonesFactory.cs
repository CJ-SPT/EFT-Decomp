// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Audio;
using Audio.AuxiliaryAudioUtils;
using Il2CppDummyDll;
using UnityEngine.Audio;

namespace EFT.ActiveHeadphones;

[Token(Token = "0x2002489")]
public interface IActiveHeadphonesFactory
{
    [Token(Token = "0x600E68B")]
    IActiveHeadphones CreateHeadphones(
        AudioMixer masterMixer,
        IAudioMixerFader mixerFader,
        ClientAudioSettings.ActiveHeadphonesSettings headphonesSettings
    );
}

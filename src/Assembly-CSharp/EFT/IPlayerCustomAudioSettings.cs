// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.Audio;

namespace EFT;

[Token(Token = "0x2002190")]
public interface IPlayerCustomAudioSettings
{
    [Token(Token = "0x17001EE1")]
    EOcclusionTest OcclusionTest
    {
        [Token(Token = "0x600D8CC")]
        get;
    }

    [Token(Token = "0x600D8CD")]
    AudioMixerGroup GetSpeechGroup(bool isMuffled = false);

    [Token(Token = "0x600D8CE")]
    AudioMixerGroup GetGunshotGroup();

    [Token(Token = "0x600D8CF")]
    Transform GetOcclusionTransform();
}

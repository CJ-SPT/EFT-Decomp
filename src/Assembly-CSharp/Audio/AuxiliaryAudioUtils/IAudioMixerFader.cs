// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using CommonAssets.Scripts.Audio;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AuxiliaryAudioUtils;

[Token(Token = "0x2001218")]
public interface IAudioMixerFader : IDisposable
{
    [Token(Token = "0x17001208")]
    bool IsFading
    {
        [Token(Token = "0x600768B")]
        get;
    }

    [Token(Token = "0x600768C")]
    void StartFade(
        string mixerParameter,
        float targetValue,
        [Optional] [MetadataOffset(Offset = "0x1070AE")] EAudioFadeType fadeType,
        float duration = 0f
    );

    [Token(Token = "0x600768D")]
    void StartFade(string mixerParameter, float targetValue, AnimationCurve fadeCurve, float duration = 0f);

    [Token(Token = "0x600768E")]
    void StopFade(string mixerParameter);

    [Token(Token = "0x600768F")]
    void StopFade();
}

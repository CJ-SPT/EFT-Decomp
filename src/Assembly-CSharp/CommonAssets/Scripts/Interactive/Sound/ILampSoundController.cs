// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace CommonAssets.Scripts.Interactive.Sound;

[Token(Token = "0x2001558")]
public interface ILampSoundController : IDisposable
{
    [Token(Token = "0x1700142E")]
    bool Enabled
    {
        [Token(Token = "0x6008A43")]
        get;
    }

    [Token(Token = "0x1700142F")]
    bool IsPlaying
    {
        [Token(Token = "0x6008A44")]
        get;
    }

    [Token(Token = "0x17001430")]
    bool IsLoop
    {
        [Token(Token = "0x6008A45")]
        get;
    }

    [Token(Token = "0x6008A46")]
    void SetPitch(int seed, float pitch);

    [Token(Token = "0x6008A47")]
    void Stop();

    [Token(Token = "0x6008A48")]
    void Play([CanBeNull] AudioClip clip, float volume, bool loop = false);

    [Token(Token = "0x6008A49")]
    void ContinuePlay();

    [Token(Token = "0x6008A4A")]
    void Release();
}

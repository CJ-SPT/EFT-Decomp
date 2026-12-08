// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001248")]
public interface ISoundPlayer
{
    [Token(Token = "0x17001231")]
    Vector3 Position
    {
        [Token(Token = "0x60077E3")]
        get;
        [Token(Token = "0x60077E4")]
        set;
    }

    [Token(Token = "0x17001232")]
    bool IsPlaying
    {
        [Token(Token = "0x60077E5")]
        get;
    }

    [Token(Token = "0x14000142")]
    event Action Stopped;

    [Token(Token = "0x14000143")]
    event Action Played;

    [Token(Token = "0x14000144")]
    event Action StartPlay;

    [Token(Token = "0x60077E6")]
    void Play();

    [Token(Token = "0x60077E7")]
    void Stop(bool immediate = false);

    [Token(Token = "0x60077E8")]
    void FadeIn(float fadeInSec);

    [Token(Token = "0x60077E9")]
    void FadeOut(float fadeOutSec);

    [Token(Token = "0x60077EA")]
    void SetMute(bool muted, bool useFading = true);
}

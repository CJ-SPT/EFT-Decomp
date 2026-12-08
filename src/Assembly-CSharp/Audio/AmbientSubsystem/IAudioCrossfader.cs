// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001268")]
public interface IAudioCrossfader : IAudioEngineResetListener
{
    [Token(Token = "0x17001242")]
    bool IsCrossfadeStarted
    {
        [Token(Token = "0x6007885")]
        get;
    }

    [Token(Token = "0x17001243")]
    AudioSource CurrentSource
    {
        [Token(Token = "0x6007886")]
        get;
    }

    [Token(Token = "0x17001244")]
    AudioSource MixSource
    {
        [Token(Token = "0x6007887")]
        get;
    }

    [Token(Token = "0x6007888")]
    void StartCrossfade(
        [Optional] [DefaultParameterValue(1f)] float duration,
        [Optional] [DefaultParameterValue(1f)] float speed,
        [Optional] [DefaultParameterValue(1f)] float startVolume,
        [Optional] [DefaultParameterValue(0f)] float endVolume,
        [Optional] [DefaultParameterValue(true)] bool startFromRndTime,
        [Optional] Action callback
    );

    [Token(Token = "0x6007889")]
    void Stop();
}

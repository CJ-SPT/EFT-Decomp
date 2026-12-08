// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine.Audio;

namespace Audio.Weapons;

[Token(Token = "0x20010D7")]
public interface IAudioGunshotEmitter : IDisposable
{
    [Token(Token = "0x170010E8")]
    double LastScheduledDspTime
    {
        [Token(Token = "0x6006F15")]
        get;
    }

    [Token(Token = "0x170010E9")]
    bool HasPendingFades
    {
        [Token(Token = "0x6006F1D")]
        get;
    }

    [Token(Token = "0x6006F16")]
    void SetMixerGroup(AudioMixerGroup mixerGroup);

    [Token(Token = "0x6006F17")]
    void EnabledOcclusion(bool enabled);

    [Token(Token = "0x6006F18")]
    void EnabledReverb(bool enabled);

    [Token(Token = "0x6006F19")]
    void ScheduleShotSound(ShotPlaybackContext playbackContext);

    [Token(Token = "0x6006F1A")]
    void RegisterInOcclusionProcess(BaseSoundPlayer.IObserverToPlayerBridge playerBridge);

    [Token(Token = "0x6006F1B")]
    void Reset();

    [Token(Token = "0x6006F1C")]
    void Tick(double dspNow);
}

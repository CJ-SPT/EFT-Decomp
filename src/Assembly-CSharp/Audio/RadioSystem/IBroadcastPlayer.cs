// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using CommonAssets.Scripts.Audio.RadioSystem;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.RadioSystem;

[Token(Token = "0x200110D")]
public interface IBroadcastPlayer
{
    [Token(Token = "0x1700110C")]
    ERadioStation RadioStation
    {
        [Token(Token = "0x6007072")]
        get;
    }

    [Token(Token = "0x6007073")]
    void Initialize();

    [Token(Token = "0x6007074")]
    void ChangeStation(ERadioStation station);

    [Token(Token = "0x6007075")]
    void SyncBroadcast(AudioClip clip, double time = 0.0, float crossfadeDuration = 1f);

    [Token(Token = "0x6007076")]
    void Stop();

    [Token(Token = "0x6007077")]
    void Mute(bool value);
}

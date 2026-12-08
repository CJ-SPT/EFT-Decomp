// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.Data;
using Il2CppDummyDll;

namespace Audio.QueueSpeakerSystem;

[Token(Token = "0x200110E")]
public interface IQueueSpeaker : IDisposable
{
    [Token(Token = "0x1700110D")]
    bool IsPlaying
    {
        [Token(Token = "0x6007078")]
        get;
    }

    [Token(Token = "0x6007079")]
    void Play(SoundBankWithSettings bank, bool stereo = false);

    [Token(Token = "0x600707A")]
    void ManualUpdate(float dt = 0f);

    [Token(Token = "0x600707B")]
    void Stop();
}

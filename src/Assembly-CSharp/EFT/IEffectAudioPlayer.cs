// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20020C4")]
public interface IEffectAudioPlayer : IDisposable
{
    [Token(Token = "0x600D36F")]
    void Play();

    [Token(Token = "0x600D370")]
    void Stop();

    [Token(Token = "0x600D371")]
    void SetTickPerPlay(int ticks);

    [Token(Token = "0x600D372")]
    void ResetCounter();
}

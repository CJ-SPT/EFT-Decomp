// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Audio.Weapons;

[Token(Token = "0x20010D1")]
public interface IAudioFireModeSelector
{
    [Token(Token = "0x170010E0")]
    EEmitterFireMode CurrentFireMode
    {
        [Token(Token = "0x6006EE8")]
        get;
    }

    [Token(Token = "0x1400012E")]
    event Action<EEmitterFireMode> FireModeChanged;

    [Token(Token = "0x6006EEB")]
    void SetFireMode(EEmitterFireMode fireMode);
}

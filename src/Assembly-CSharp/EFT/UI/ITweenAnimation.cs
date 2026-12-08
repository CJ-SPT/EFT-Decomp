// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003733")]
public interface ITweenAnimation<in T>
    where T : Enum
{
    [Token(Token = "0x6015272")]
    void TransitionToState(T state);

    [Token(Token = "0x6015273")]
    void SetState(T state);

    [Token(Token = "0x6015274")]
    void Stop();
}

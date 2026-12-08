// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace EFT.UI;

[Token(Token = "0x2003C64")]
public interface IValueUpdatable<T>
    where T : struct
{
    [Token(Token = "0x6016F4D")]
    void UpdateValue(T value, [Optional] [DefaultParameterValue(true)] bool sendCallback, [Optional] T? min, [Optional] T? max);

    [Token(Token = "0x6016F4E")]
    void Bind(Action<T> valueChanged);

    [Token(Token = "0x6016F4F")]
    T CurrentValue();
}

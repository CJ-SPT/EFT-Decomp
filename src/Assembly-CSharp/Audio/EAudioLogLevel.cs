// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Audio;

[Token(Token = "0x20010C0")]
[Flags]
public enum EAudioLogLevel
{
    [Token(Token = "0x400675B")]
    None = 0,

    [Token(Token = "0x400675C")]
    Error = 1,

    [Token(Token = "0x400675D")]
    Warn = 2,

    [Token(Token = "0x400675E")]
    Info = 4,

    [Token(Token = "0x400675F")]
    Debug = 8,

    [Token(Token = "0x4006760")]
    Trace = 0x10,

    [Token(Token = "0x4006761")]
    Minimum = Error | Warn,

    [Token(Token = "0x4006762")]
    Normal = Minimum | Info,

    [Token(Token = "0x4006763")]
    Maximum = Normal | Debug | Trace,
}

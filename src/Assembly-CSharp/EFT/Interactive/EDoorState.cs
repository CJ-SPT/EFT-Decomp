// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Interactive;

[Token(Token = "0x20035BC")]
[Flags]
public enum EDoorState : byte
{
    [Token(Token = "0x4011368")]
    None = 0,

    [Token(Token = "0x4011369")]
    Locked = 1,

    [Token(Token = "0x401136A")]
    Shut = 2,

    [Token(Token = "0x401136B")]
    Open = 4,

    [Token(Token = "0x401136C")]
    Interacting = 8,

    [Token(Token = "0x401136D")]
    Breaching = 0x10,

    [Token(Token = "0x401136E")]
    Sealed = 0x20,

    [Token(Token = "0x401136F")]
    SealingInteraction = 0x40,

    [Token(Token = "0x4011370")]
    UnsealingInteraction = 0x80,
}

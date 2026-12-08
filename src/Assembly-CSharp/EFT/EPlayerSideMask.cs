// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C1A")]
[Flags]
public enum EPlayerSideMask
{
    [Token(Token = "0x400A437")]
    None = 0,

    [Token(Token = "0x400A438")]
    Usec = 1,

    [Token(Token = "0x400A439")]
    Bear = 2,

    [Token(Token = "0x400A43A")]
    Savage = 4,

    [Token(Token = "0x400A43B")]
    Pmc = Usec | Bear,

    [Token(Token = "0x400A43C")]
    All = Pmc | Savage,
}

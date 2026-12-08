// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001B71")]
[Flags]
public enum ERecorderHandsAction
{
    [Token(Token = "0x4009F8D")]
    None = 0,

    [Token(Token = "0x4009F8E")]
    UsePlay = 1,

    [Token(Token = "0x4009F8F")]
    UseStop = 2,

    [Token(Token = "0x4009F90")]
    InsertTape = UsePlay | UseStop,

    [Token(Token = "0x4009F91")]
    EjectTape = 4,

    [Token(Token = "0x4009F92")]
    CompleteListening = UsePlay | EjectTape,
}

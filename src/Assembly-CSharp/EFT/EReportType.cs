// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20021EC")]
[Flags]
public enum EReportType
{
    [Token(Token = "0x400C351")]
    None = 0,

    [Token(Token = "0x400C352")]
    [JsonEnumName("abuse")]
    Abuse = 1,

    [Token(Token = "0x400C353")]
    [JsonEnumName("cheat")]
    Cheat = 2,

    [Token(Token = "0x400C354")]
    [JsonEnumName("offensiveNickname")]
    OffensiveNickname = 4,

    [Token(Token = "0x400C355")]
    [JsonEnumName("suspiciousProfile")]
    SuspiciousProfile = 8,

    [Token(Token = "0x400C356")]
    [JsonEnumName("ragfairOffer")]
    RagfairOffer = 0x10,
}

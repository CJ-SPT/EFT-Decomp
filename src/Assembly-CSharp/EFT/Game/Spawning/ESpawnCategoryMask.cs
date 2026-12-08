// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Game.Spawning;

[Token(Token = "0x200322C")]
[Flags]
public enum ESpawnCategoryMask
{
    [Token(Token = "0x4010462")]
    None = 0,

    [Token(Token = "0x4010463")]
    Player = 1,

    [Token(Token = "0x4010464")]
    Bot = 2,

    [Token(Token = "0x4010465")]
    Boss = 4,

    [Token(Token = "0x4010466")]
    Coop = 8,

    [Token(Token = "0x4010467")]
    Group = 0x10,

    [Token(Token = "0x4010468")]
    Opposite = 0x20,

    [Token(Token = "0x4010469")]
    BotPmc = 0x40,

    [Token(Token = "0x401046A")]
    Season01 = 0x80,

    [Token(Token = "0x401046B")]
    All = Player | Bot | Boss | BotPmc,
}

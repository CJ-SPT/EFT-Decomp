// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.BinarySerialization;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001C36")]
[GenerateBinarySerialization]
public sealed class ProfileSettings
{
    [Token(Token = "0x400A4F1")]
    [FieldOffset(Offset = "0x10")]
    public WildSpawnType Role;

    [Token(Token = "0x400A4F2")]
    [FieldOffset(Offset = "0x14")]
    public BotDifficulty BotDifficulty;

    [Token(Token = "0x400A4F3")]
    [FieldOffset(Offset = "0x18")]
    public int Experience;

    [Token(Token = "0x400A4F4")]
    [FieldOffset(Offset = "0x20")]
    public double StandingForKill;

    [Token(Token = "0x400A4F5")]
    [FieldOffset(Offset = "0x28")]
    public double AggressorBonus;

    [Token(Token = "0x400A4F6")]
    [FieldOffset(Offset = "0x30")]
    public bool UseSimpleAnimator;

    [Token(Token = "0x600BB31")]
    [Address(RVA = "0x8E8100", Offset = "0x8E6B00", VA = "0x1808E8100")]
    public void TryChangeRoleToAssaultGroup()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB31 token=0x600BB31 RVA=0x8E8100");
    }

    [Token(Token = "0x600BB32")]
    [Address(RVA = "0x8E8110", Offset = "0x8E6B10", VA = "0x1808E8110")]
    public ProfileSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB32 token=0x600BB32 RVA=0x8E8110");
    }
}

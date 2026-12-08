// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.SeasonBP;

[Token(Token = "0x2002421")]
public sealed class BattlePassDocumentLimitSettings
{
    [Token(Token = "0x400CCF4")]
    [FieldOffset(Offset = "0x10")]
    public readonly int ResetHours;

    [Token(Token = "0x400CCF5")]
    [FieldOffset(Offset = "0x18")]
    public readonly IReadOnlyDictionary<EGameMode, int> Limits;

    [Token(Token = "0x600E436")]
    [Address(RVA = "0xCA80D0", Offset = "0xCA6AD0", VA = "0x180CA80D0")]
    public BattlePassDocumentLimitSettings(BattlePassDocumentLimitSettingsData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E436 token=0x600E436 RVA=0xCA80D0");
    }

    [Token(Token = "0x600E437")]
    [Address(RVA = "0xCA83B0", Offset = "0xCA6DB0", VA = "0x180CA83B0")]
    public int GetLimit(EGameMode mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E437 token=0x600E437 RVA=0xCA83B0");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonBP;

[Token(Token = "0x200241F")]
public sealed class BattlePassDocumentLimitSettingsData
{
    [Token(Token = "0x2002420")]
    public sealed class BattlePassModeLimitData
    {
        [Token(Token = "0x400CCF2")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("gameMode")]
        public readonly EGameMode Mode;

        [Token(Token = "0x400CCF3")]
        [FieldOffset(Offset = "0x14")]
        [JsonProperty("totalLimit")]
        public readonly int Limit;

        [Token(Token = "0x600E435")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public BattlePassModeLimitData()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E435 token=0x600E435 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400CCF0")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("resetHours")]
    public readonly int ResetHours;

    [Token(Token = "0x400CCF1")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("limitsByGameMode")]
    public readonly IReadOnlyCollection<BattlePassModeLimitData> Limits;

    [Token(Token = "0x600E434")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BattlePassDocumentLimitSettingsData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E434 token=0x600E434 RVA=0x6C2000");
    }
}

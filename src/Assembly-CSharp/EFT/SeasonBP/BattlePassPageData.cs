// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.SeasonBP;

[Token(Token = "0x2002429")]
public sealed class BattlePassPageData
{
    [Token(Token = "0x400CD10")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("rewards")]
    public readonly IReadOnlyList<BattlePassRewardData> Rewards;

    [Token(Token = "0x400CD11")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("prevPageItemsRequirement")]
    public readonly int PrevPageItemsRequirement;

    [Token(Token = "0x600E450")]
    [Address(RVA = "0xAC5950", Offset = "0xAC4350", VA = "0x180AC5950")]
    [JsonConstructor]
    public BattlePassPageData(
        [JsonProperty("rewards")] IReadOnlyList<BattlePassRewardData> rewards,
        [JsonProperty("prevPageItemsRequirement")] int prevPageItemsRequirement
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E450 token=0x600E450 RVA=0xAC5950");
    }
}

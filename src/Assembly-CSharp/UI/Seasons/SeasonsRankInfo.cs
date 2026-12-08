// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.UI;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace UI.Seasons;

[Token(Token = "0x2000FCE")]
public sealed class SeasonsRankInfo
{
    [Token(Token = "0x40062A7")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("picture")]
    public string Icon;

    [Token(Token = "0x40062A8")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("rewards")]
    public SeasonRankRewardData[] Rewards;

    [Token(Token = "0x6006AA0")]
    [Address(RVA = "0x213B770", Offset = "0x213A170", VA = "0x18213B770", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AA0 token=0x6006AA0 RVA=0x213B770");
    }

    [Token(Token = "0x6006AA1")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SeasonsRankInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006AA1 token=0x6006AA1 RVA=0x6C2000");
    }
}

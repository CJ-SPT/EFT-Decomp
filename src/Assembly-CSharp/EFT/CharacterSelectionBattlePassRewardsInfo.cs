// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Serializable]
[Token(Token = "0x20021D6")]
public sealed class CharacterSelectionBattlePassRewardsInfo
{
    [Token(Token = "0x400C310")]
    [FieldOffset(Offset = "0x10")]
    [JsonProperty("battlePassId")]
    public string BattlePassId;

    [Token(Token = "0x400C311")]
    [FieldOffset(Offset = "0x18")]
    [JsonProperty("completed")]
    public int Completed;

    [Token(Token = "0x400C312")]
    [FieldOffset(Offset = "0x1C")]
    [JsonProperty("total")]
    public int Total;

    [Token(Token = "0x600DA8D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CharacterSelectionBattlePassRewardsInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DA8D token=0x600DA8D RVA=0x6C2000");
    }
}

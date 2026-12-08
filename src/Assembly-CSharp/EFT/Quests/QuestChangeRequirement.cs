// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT.Quests;

[Token(Token = "0x200426D")]
public struct QuestChangeRequirement
{
    [Token(Token = "0x40157A1")]
    [FieldOffset(Offset = "0x0")]
    [JsonProperty("changeCost")]
    public QuestChangeCost[] ChangeCosts;

    [Token(Token = "0x40157A2")]
    [FieldOffset(Offset = "0x8")]
    [JsonProperty("changeStandingCost")]
    public double ChangeStandingCost;
}

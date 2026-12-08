// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Quests;
using Il2CppDummyDll;

namespace EFT.SeasonalRewards;

[Token(Token = "0x2002808")]
public sealed class SeasonalRewardBook : ConditionalBook<SeasonalReward>
{
    [Token(Token = "0x400E01E")]
    [FieldOffset(Offset = "0x88")]
    public readonly IReadOnlyList<SeasonalRewardTemplate> Templates;

    [Token(Token = "0x400E01F")]
    [FieldOffset(Offset = "0x90")]
    private readonly SeasonalRewardsContainer _claims;

    [Token(Token = "0x600FA22")]
    [Address(RVA = "0xE76B40", Offset = "0xE75540", VA = "0x180E76B40")]
    public SeasonalRewardBook(
        string profileId,
        EPlayerSide profileSide,
        SeasonalRewardsContainer claims,
        Dictionary<MongoID, TaskConditionCounter> conditionCounters
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA22 token=0x600FA22 RVA=0xE76B40");
    }

    [Token(Token = "0x600FA23")]
    [Address(RVA = "0xE76D30", Offset = "0xE75730", VA = "0x180E76D30", Slot = "33")]
    public override void LoadAll()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA23 token=0x600FA23 RVA=0xE76D30");
    }

    [Token(Token = "0x600FA24")]
    [Address(RVA = "0xE76EF0", Offset = "0xE758F0", VA = "0x180E76EF0", Slot = "34")]
    public override void RemoveConditionalsWithoutTemplate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA24 token=0x600FA24 RVA=0xE76EF0");
    }

    [Token(Token = "0x600FA25")]
    [Address(RVA = "0xE77020", Offset = "0xE75A20", VA = "0x180E77020", Slot = "35")]
    public override void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA25 token=0x600FA25 RVA=0xE77020");
    }

    [Token(Token = "0x600FA26")]
    [Address(RVA = "0xE77200", Offset = "0xE75C00", VA = "0x180E77200")]
    private void TryCreateSeasonalReward(SeasonalRewardTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA26 token=0x600FA26 RVA=0xE77200");
    }

    [Token(Token = "0x600FA27")]
    [Address(RVA = "0xE77490", Offset = "0xE75E90", VA = "0x180E77490")]
    private bool IsClaimed(SeasonalRewardTemplate template)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA27 token=0x600FA27 RVA=0xE77490");
    }

    [Token(Token = "0x600FA28")]
    [Address(RVA = "0xE774F0", Offset = "0xE75EF0", VA = "0x180E774F0")]
    private bool ContainsTemplate(MongoID templateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA28 token=0x600FA28 RVA=0xE774F0");
    }
}

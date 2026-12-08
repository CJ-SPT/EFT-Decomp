// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Diz.Binding;
using Il2CppDummyDll;

namespace EFT.SeasonBP;

[Token(Token = "0x2002426")]
public interface IBattlePassPage : IDisposable
{
    [Token(Token = "0x170020DB")]
    IBindableEvent<BattlePassReward> OnRewardClaimed
    {
        [Token(Token = "0x600E43E")]
        get;
    }

    [Token(Token = "0x170020DC")]
    int RewardsClaimed
    {
        [Token(Token = "0x600E43F")]
        get;
    }

    [Token(Token = "0x170020DD")]
    bool CanBuy
    {
        [Token(Token = "0x600E440")]
        get;
    }

    [Token(Token = "0x170020DE")]
    int RequirementCount
    {
        [Token(Token = "0x600E441")]
        get;
    }

    [Token(Token = "0x170020DF")]
    IReadOnlyCollection<BattlePassReward> Rewards
    {
        [Token(Token = "0x600E442")]
        get;
    }

    [Token(Token = "0x170020E0")]
    int Index
    {
        [Token(Token = "0x600E443")]
        get;
    }
}

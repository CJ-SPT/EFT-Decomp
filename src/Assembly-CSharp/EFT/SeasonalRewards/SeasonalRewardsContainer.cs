// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Il2CppDummyDll;

namespace EFT.SeasonalRewards;

[Token(Token = "0x200280A")]
public sealed class SeasonalRewardsContainer
{
    [Serializable]
    [Token(Token = "0x200280B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400E024")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400E025")]
        [FieldOffset(Offset = "0x8")]
        public static Func<KeyValuePair<MongoID, HashSet<MongoID>>, MongoID> _003C_003E9__7_0;

        [Token(Token = "0x400E026")]
        [FieldOffset(Offset = "0x10")]
        public static Func<KeyValuePair<MongoID, HashSet<MongoID>>, SeasonalRewardData> _003C_003E9__7_1;

        [Token(Token = "0x600FA34")]
        [Address(RVA = "0xE78670", Offset = "0xE77070", VA = "0x180E78670")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA34 token=0x600FA34 RVA=0xE78670");
        }

        [Token(Token = "0x600FA35")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA35 token=0x600FA35 RVA=0x6C2000");
        }

        [Token(Token = "0x600FA36")]
        [Address(RVA = "0xE78710", Offset = "0xE77110", VA = "0x180E78710")]
        internal MongoID _003CToDescriptor_003Eb__7_0(KeyValuePair<MongoID, HashSet<MongoID>> kvp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA36 token=0x600FA36 RVA=0xE78710");
        }

        [Token(Token = "0x600FA37")]
        [Address(RVA = "0xE78760", Offset = "0xE77160", VA = "0x180E78760")]
        internal SeasonalRewardData _003CToDescriptor_003Eb__7_1(KeyValuePair<MongoID, HashSet<MongoID>> kvp)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA37 token=0x600FA37 RVA=0xE78760");
        }
    }

    [Token(Token = "0x400E022")]
    [FieldOffset(Offset = "0x10")]
    private readonly Dictionary<MongoID, HashSet<MongoID>> _rewards;

    [Token(Token = "0x400E023")]
    [FieldOffset(Offset = "0x18")]
    private readonly BindableEvent<MongoID> _onRewardClaimed;

    [Token(Token = "0x1700249D")]
    public IBindableEvent<MongoID> OnRewardClaimed
    {
        [Token(Token = "0x600FA2F")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA2F token=0x600FA2F RVA=0x765DD0"); }
    }

    [Token(Token = "0x600FA30")]
    [Address(RVA = "0xE77AE0", Offset = "0xE764E0", VA = "0x180E77AE0")]
    public SeasonalRewardsContainer(Dictionary<MongoID, SeasonalRewardData> rewardsData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA30 token=0x600FA30 RVA=0xE77AE0");
    }

    [Token(Token = "0x600FA31")]
    [Address(RVA = "0xE77FF0", Offset = "0xE769F0", VA = "0x180E77FF0")]
    public bool IsClaimed(MongoID seasonId, MongoID rewardId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA31 token=0x600FA31 RVA=0xE77FF0");
    }

    [Token(Token = "0x600FA32")]
    [Address(RVA = "0xE78150", Offset = "0xE76B50", VA = "0x180E78150")]
    public void AddReward(MongoID seasonId, MongoID rewardId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA32 token=0x600FA32 RVA=0xE78150");
    }

    [Token(Token = "0x600FA33")]
    [Address(RVA = "0xE783C0", Offset = "0xE76DC0", VA = "0x180E783C0")]
    public Dictionary<MongoID, SeasonalRewardData> ToDescriptor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600FA33 token=0x600FA33 RVA=0xE783C0");
    }
}

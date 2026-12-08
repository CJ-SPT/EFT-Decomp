// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.SeasonBP;

[Token(Token = "0x2002427")]
public sealed class BattlePassPage : IBattlePassPage, IDisposable
{
    [Token(Token = "0x2002428")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass23_0
    {
        [Token(Token = "0x400CD0E")]
        [FieldOffset(Offset = "0x10")]
        public BattlePassReward reward;

        [Token(Token = "0x400CD0F")]
        [FieldOffset(Offset = "0x18")]
        public BattlePassPage _003C_003E4__this;

        [Token(Token = "0x600E44E")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass23_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E44E token=0x600E44E RVA=0x6C2000");
        }

        [Token(Token = "0x600E44F")]
        [Address(RVA = "0xCA9A40", Offset = "0xCA8440", VA = "0x180CA9A40")]
        internal void _003C_002Ector_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E44F token=0x600E44F RVA=0xCA9A40");
        }
    }

    [Token(Token = "0x400CD07")]
    [FieldOffset(Offset = "0x10")]
    private readonly BindableEvent<BattlePassReward> _onRewardClaimed;

    [Token(Token = "0x400CD08")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly int Index__BackingField;

    [Token(Token = "0x400CD09")]
    [FieldOffset(Offset = "0x20")]
    private readonly BattlePassPageData _template;

    [Token(Token = "0x400CD0A")]
    [FieldOffset(Offset = "0x28")]
    public readonly BattlePass BattlePass;

    [Token(Token = "0x400CD0B")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly int RewardCount__BackingField;

    [Token(Token = "0x400CD0C")]
    [FieldOffset(Offset = "0x38")]
    private readonly HashSet<BattlePassReward> _rewards;

    [Token(Token = "0x400CD0D")]
    [FieldOffset(Offset = "0x40")]
    private readonly CompositeDisposable _unsubscriber;

    [Token(Token = "0x170020E1")]
    public IBindableEvent<BattlePassReward> OnRewardClaimed
    {
        [Token(Token = "0x600E444")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E444 token=0x600E444 RVA=0x747140"); }
    }

    [Token(Token = "0x170020E2")]
    public int Index
    {
        [Token(Token = "0x600E445")]
        [Address(RVA = "0x78F5F0", Offset = "0x78DFF0", VA = "0x18078F5F0", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E445 nativeRVA=0x78F5F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Index__BackingField;
        }
    }

    [Token(Token = "0x170020E3")]
    public int RewardCount
    {
        [Token(Token = "0x600E446")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600E446 nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RewardCount__BackingField;
        }
    }

    [Token(Token = "0x170020E4")]
    public int RewardsClaimed
    {
        [Token(Token = "0x600E447")]
        [Address(RVA = "0xCA9030", Offset = "0xCA7A30", VA = "0x180CA9030", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E447 token=0x600E447 RVA=0xCA9030"); }
    }

    [Token(Token = "0x170020E5")]
    public IReadOnlyCollection<BattlePassReward> Rewards
    {
        [Token(Token = "0x600E448")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E448 token=0x600E448 RVA=0x72C150"); }
    }

    [Token(Token = "0x170020E6")]
    public bool CanBuy
    {
        [Token(Token = "0x600E449")]
        [Address(RVA = "0xCA91B0", Offset = "0xCA7BB0", VA = "0x180CA91B0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E449 token=0x600E449 RVA=0xCA91B0"); }
    }

    [Token(Token = "0x170020E7")]
    public int RequirementCount
    {
        [Token(Token = "0x600E44A")]
        [Address(RVA = "0xCA9260", Offset = "0xCA7C60", VA = "0x180CA9260", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E44A token=0x600E44A RVA=0xCA9260"); }
    }

    [Token(Token = "0x170020E8")]
    public int RequirementProgress
    {
        [Token(Token = "0x600E44B")]
        [Address(RVA = "0xCA9290", Offset = "0xCA7C90", VA = "0x180CA9290")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E44B token=0x600E44B RVA=0xCA9290"); }
    }

    [Token(Token = "0x600E44C")]
    [Address(RVA = "0xCA9330", Offset = "0xCA7D30", VA = "0x180CA9330")]
    public BattlePassPage(
        int index,
        BattlePassPageData template,
        BattlePass battlePass,
        [CanBeNull] IReadOnlyCollection<MongoID> claimedRewards,
        int rewardStartIndex
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E44C token=0x600E44C RVA=0xCA9330");
    }

    [Token(Token = "0x600E44D")]
    [Address(RVA = "0xCA9A20", Offset = "0xCA8420", VA = "0x180CA9A20", Slot = "10")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E44D token=0x600E44D RVA=0xCA9A20");
    }
}

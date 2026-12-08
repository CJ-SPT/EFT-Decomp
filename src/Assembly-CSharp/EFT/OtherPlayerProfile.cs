// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Counters;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using Newtonsoft.Json;

namespace EFT;

[Token(Token = "0x2001F45")]
public sealed class OtherPlayerProfile : IPlayerProfileDataContainer, IProfileDataContainer
{
    [Token(Token = "0x2001F46")]
    public sealed class OtherPlayerInfo
    {
        [Token(Token = "0x400B70D")]
        [FieldOffset(Offset = "0x10")]
        [JsonProperty("Nickname")]
        public string Nickname;

        [Token(Token = "0x400B70E")]
        [FieldOffset(Offset = "0x18")]
        [JsonProperty("Side")]
        public EPlayerSide Side;

        [Token(Token = "0x400B70F")]
        [FieldOffset(Offset = "0x1C")]
        [JsonProperty("Experience")]
        public int Experience;

        [Token(Token = "0x400B710")]
        [FieldOffset(Offset = "0x20")]
        [JsonProperty("PrestigeLevel")]
        public int PrestigeLevel;

        [Token(Token = "0x400B711")]
        [FieldOffset(Offset = "0x24")]
        [JsonProperty("PrestigeGameMode")]
        public EGameMode PrestigeGameMode;

        [Token(Token = "0x400B712")]
        [FieldOffset(Offset = "0x28")]
        [JsonProperty("leagueRank")]
        public int? SeasonRank;

        [Token(Token = "0x400B713")]
        [FieldOffset(Offset = "0x30")]
        [JsonProperty("MemberCategory")]
        public EMemberCategory MemberCategory;

        [Token(Token = "0x400B714")]
        [FieldOffset(Offset = "0x34")]
        [JsonProperty("SelectedMemberCategory")]
        public EMemberCategory SelectedMemberCategory;

        [Token(Token = "0x400B715")]
        [FieldOffset(Offset = "0x38")]
        [JsonProperty("RegistrationDate")]
        public int RegistrationDate;

        [Token(Token = "0x600CA6F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public OtherPlayerInfo()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA6F token=0x600CA6F RVA=0x6C2000");
        }
    }

    [Token(Token = "0x400B6FC")]
    [FieldOffset(Offset = "0x10")]
    public readonly string AccountId;

    [Token(Token = "0x400B6FD")]
    [FieldOffset(Offset = "0x18")]
    public readonly OtherPlayerInfo Info;

    [Token(Token = "0x400B6FE")]
    [FieldOffset(Offset = "0x20")]
    public readonly SkillManager Skills;

    [Token(Token = "0x400B6FF")]
    [FieldOffset(Offset = "0x28")]
    public readonly CountersCollection OverallCounters;

    [Token(Token = "0x400B700")]
    [FieldOffset(Offset = "0x30")]
    public readonly Stash FavoriteItems;

    [Token(Token = "0x400B701")]
    [FieldOffset(Offset = "0x38")]
    public readonly InventoryEquipment Equipment;

    [Token(Token = "0x400B702")]
    [FieldOffset(Offset = "0x40")]
    public readonly BodyCustomization Customization;

    [Token(Token = "0x400B703")]
    [FieldOffset(Offset = "0x48")]
    public readonly ItemController ItemController;

    [Token(Token = "0x400B704")]
    [FieldOffset(Offset = "0x50")]
    public readonly IReadOnlyDictionary<MongoID, int> AchievementsData;

    [Token(Token = "0x400B705")]
    [FieldOffset(Offset = "0x58")]
    public readonly ProfileStatsSeparator PmcStats;

    [Token(Token = "0x400B706")]
    [FieldOffset(Offset = "0x60")]
    public readonly ProfileStatsSeparator ScavStats;

    [Token(Token = "0x400B707")]
    [FieldOffset(Offset = "0x68")]
    public readonly HideoutData HideoutData;

    [Token(Token = "0x400B708")]
    [FieldOffset(Offset = "0x70")]
    public readonly EndingInfo Ending;

    [Token(Token = "0x400B709")]
    [FieldOffset(Offset = "0x78")]
    public readonly PerkManager Perks;

    [Token(Token = "0x400B70A")]
    [FieldOffset(Offset = "0x80")]
    public readonly IReadOnlyList<OtherPlayerProfileDescriptor.BattlePassProgressData> BattlePassProgress;

    [Token(Token = "0x400B70B")]
    [FieldOffset(Offset = "0x88")]
    public readonly IReadOnlyList<OtherPlayerProfileDescriptor.SeasonalRewardProgressData> SeasonalRewardsProgress;

    [Token(Token = "0x400B70C")]
    [FieldOffset(Offset = "0x90")]
    private PlayerVisualRepresentation _playerVisualRepresentation;

    [Token(Token = "0x17001D81")]
    public PlayerVisualRepresentation PlayerVisualRepresentation
    {
        [Token(Token = "0x600CA67")]
        [Address(RVA = "0xA98880", Offset = "0xA97280", VA = "0x180A98880")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA67 token=0x600CA67 RVA=0xA98880"); }
    }

    [Token(Token = "0x17001D82")]
    public string ProfileId
    {
        [Token(Token = "0x600CA68")]
        [Address(RVA = "0xA8D1C0", Offset = "0xA8BBC0", VA = "0x180A8D1C0", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA68 token=0x600CA68 RVA=0xA8D1C0"); }
    }

    [Token(Token = "0x17001D83")]
    public string Nickname
    {
        [Token(Token = "0x600CA69")]
        [Address(RVA = "0xA98AB0", Offset = "0xA974B0", VA = "0x180A98AB0", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA69 token=0x600CA69 RVA=0xA98AB0"); }
    }

    [Token(Token = "0x17001D84")]
    public EPlayerSide Side
    {
        [Token(Token = "0x600CA6A")]
        [Address(RVA = "0xA98AD0", Offset = "0xA974D0", VA = "0x180A98AD0", Slot = "8")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA6A token=0x600CA6A RVA=0xA98AD0"); }
    }

    [Token(Token = "0x17001D85")]
    public int PrestigeLevel
    {
        [Token(Token = "0x600CA6B")]
        [Address(RVA = "0xA98AF0", Offset = "0xA974F0", VA = "0x180A98AF0", Slot = "9")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA6B token=0x600CA6B RVA=0xA98AF0"); }
    }

    [Token(Token = "0x17001D86")]
    private EGameMode EFT_002EIPlayerProfileDataContainer_002EPrestigeGameMode
    {
        [Token(Token = "0x600CA6C")]
        [Address(RVA = "0xA98B10", Offset = "0xA97510", VA = "0x180A98B10", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA6C token=0x600CA6C RVA=0xA98B10"); }
    }

    [Token(Token = "0x17001D87")]
    private EndingInfo EFT_002EIPlayerProfileDataContainer_002EEnding
    {
        [Token(Token = "0x600CA6D")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0", Slot = "5")]
        get
        {
            // Reimplemented token=0x0600CA6D nativeRVA=0x6F3AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Ending;
        }
    }

    [Token(Token = "0x17001D88")]
    public int SeasonRank
    {
        [Token(Token = "0x600CA6E")]
        [Address(RVA = "0xA98B30", Offset = "0xA97530", VA = "0x180A98B30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA6E token=0x600CA6E RVA=0xA98B30"); }
    }

    [Token(Token = "0x600CA66")]
    [Address(RVA = "0xA97E70", Offset = "0xA96870", VA = "0x180A97E70")]
    public OtherPlayerProfile(OtherPlayerProfileDescriptor descriptor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CA66 token=0x600CA66 RVA=0xA97E70");
    }
}

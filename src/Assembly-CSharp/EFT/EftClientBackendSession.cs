// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using ChatShared;
using Comfort.Common;
using EFT.Achievements;
using EFT.AnimationSequencePlayer;
using EFT.Builds;
using EFT.Dialogs;
using EFT.Expansions;
using EFT.HealthSystem;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.Repairing;
using EFT.Trading;
using EFT.UI.Builds;
using EFT.UI.Ragfair;
using EFT.Weather;
using Il2CppDummyDll;
using JsonType;
using UI.Seasons;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001F8C")]
internal sealed class EftClientBackendSession
    : ClientBackendSession,
        IEftSession,
        IRepairController,
        IMatchmakerSession<RaidSettings>,
        IProfileSession,
        IBackendSession,
        IClientSession,
        ITradingSession,
        IImageLoader,
        ISocial,
        IQuestSession,
        ILocalizationLoader
{
    [Token(Token = "0x2001F8D")]
    private sealed class PingLogger : AbstractLogger
    {
        [Token(Token = "0x600CCBC")]
        [Address(RVA = "0xAD71D0", Offset = "0xAD5BD0", VA = "0x180AD71D0")]
        public PingLogger()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCBC token=0x600CCBC RVA=0xAD71D0");
        }
    }

    [Token(Token = "0x2001F8E")]
    private enum EProfileRequestPriority
    {
        [Token(Token = "0x400B87B")]
        Normal,

        [Token(Token = "0x400B87C")]
        High,
    }

    [Serializable]
    [Token(Token = "0x2001F8F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x400B87D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x400B87E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<ProfileDescriptor, Profile> _003C_003E9__81_0;

        [Token(Token = "0x400B87F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<Profile, bool> _003C_003E9__81_1;

        [Token(Token = "0x400B880")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<Profile, bool> _003C_003E9__81_2;

        [Token(Token = "0x400B881")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<Consequence, int> _003C_003E9__82_0;

        [Token(Token = "0x400B882")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<ItemReference, _003C_003Ef__AnonymousType12<string, int>> _003C_003E9__91_1;

        [Token(Token = "0x400B883")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<
            CommodityToPurchase,
            _003C_003Ef__AnonymousType56<string, int, IEnumerable<_003C_003Ef__AnonymousType12<string, int>>>
        > _003C_003E9__91_0;

        [Token(Token = "0x400B884")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Func<WeaponBuild, MongoID> _003C_003E9__133_0;

        [Token(Token = "0x400B885")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public static Func<WeaponBuild, WeaponBuild> _003C_003E9__133_1;

        [Token(Token = "0x400B886")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public static Func<EquipmentBuild, MongoID> _003C_003E9__133_2;

        [Token(Token = "0x400B887")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public static Func<EquipmentBuild, EquipmentBuild> _003C_003E9__133_3;

        [Token(Token = "0x400B888")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        public static Callback<GameServerPing[]> _003C_003E9__141_0;

        [Token(Token = "0x400B889")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
        public static Func<GameServer, GameServerPing> _003C_003E9__141_2;

        [Token(Token = "0x400B88A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
        public static Callback _003C_003E9__158_0;

        [Token(Token = "0x400B88B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
        public static Callback _003C_003E9__160_0;

        [Token(Token = "0x400B88C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
        public static Callback _003C_003E9__166_0;

        [Token(Token = "0x400B88D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
        public static Callback _003C_003E9__170_0;

        [Token(Token = "0x400B88E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x88")]
        public static Func<KeyValuePair<ETraderServiceType, GlobalConfiguration.ServiceData>, ETraderServiceType> _003C_003E9__175_0;

        [Token(Token = "0x400B88F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
        public static Func<
            KeyValuePair<ETraderServiceType, GlobalConfiguration.ServiceData>,
            GlobalConfiguration.ServiceData
        > _003C_003E9__175_1;

        [Token(Token = "0x400B890")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
        public static Func<SubtitleDTO, MongoID> _003C_003E9__195_0;

        [Token(Token = "0x400B891")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
        public static Func<SubtitleDTO, SubtitleParams[]> _003C_003E9__195_1;

        [Token(Token = "0x400B892")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
        public static Func<SubtitleDTO, MongoID> _003C_003E9__196_0;

        [Token(Token = "0x400B893")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB0")]
        public static Func<SubtitleDTO, SubtitleParams[]> _003C_003E9__196_1;

        [Token(Token = "0x400B894")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
        public static Callback _003C_003E9__204_0;

        [Token(Token = "0x400B895")]
        [Il2CppDummyDll.FieldOffset(Offset = "0xC0")]
        public static Callback<ExpansionsAccessData> _003C_003E9__208_0;

        [Token(Token = "0x600CCBD")]
        [Address(RVA = "0xAD7250", Offset = "0xAD5C50", VA = "0x180AD7250")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCBD token=0x600CCBD RVA=0xAD7250");
        }

        [Token(Token = "0x600CCBE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCBE token=0x600CCBE RVA=0x6C2000");
        }

        [Token(Token = "0x600CCBF")]
        [Address(RVA = "0xAD72F0", Offset = "0xAD5CF0", VA = "0x180AD72F0")]
        internal Profile _003CSetProfiles_003Eb__81_0(ProfileDescriptor descriptor)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCBF token=0x600CCBF RVA=0xAD72F0");
        }

        [Token(Token = "0x600CCC0")]
        [Address(RVA = "0xAD7350", Offset = "0xAD5D50", VA = "0x180AD7350")]
        internal bool _003CSetProfiles_003Eb__81_1(Profile value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCC0 token=0x600CCC0 RVA=0xAD7350");
        }

        [Token(Token = "0x600CCC1")]
        [Address(RVA = "0xAB4E90", Offset = "0xAB3890", VA = "0x180AB4E90")]
        internal bool _003CSetProfiles_003Eb__81_2(Profile value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCC1 token=0x600CCC1 RVA=0xAB4E90");
        }

        [Token(Token = "0x600CCC2")]
        [Address(RVA = "0xAD7380", Offset = "0xAD5D80", VA = "0x180AD7380")]
        internal int _003CGetFinals_003Eb__82_0(Consequence elem)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCC2 token=0x600CCC2 RVA=0xAD7380");
        }

        [Token(Token = "0x600CCC3")]
        [Address(RVA = "0xAD73A0", Offset = "0xAD5DA0", VA = "0x180AD73A0")]
        internal _003C_003Ef__AnonymousType56<
            string,
            int,
            IEnumerable<_003C_003Ef__AnonymousType12<string, int>>
        > _003CRagfairPurchaseOffers_003Eb__91_0(CommodityToPurchase x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCC3 token=0x600CCC3 RVA=0xAD73A0");
        }

        [Token(Token = "0x600CCC4")]
        [Address(RVA = "0xAD7660", Offset = "0xAD6060", VA = "0x180AD7660")]
        internal _003C_003Ef__AnonymousType12<string, int> _003CRagfairPurchaseOffers_003Eb__91_1(ItemReference item)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCC4 token=0x600CCC4 RVA=0xAD7660");
        }

        [Token(Token = "0x600CCC5")]
        [Address(RVA = "0x905750", Offset = "0x904150", VA = "0x180905750")]
        internal MongoID _003CRequestBuilds_003Eb__133_0(WeaponBuild x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCC5 token=0x600CCC5 RVA=0x905750");
        }

        [Token(Token = "0x600CCC6")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal WeaponBuild _003CRequestBuilds_003Eb__133_1(WeaponBuild x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCC6 token=0x600CCC6 RVA=0x7BF0C0");
        }

        [Token(Token = "0x600CCC7")]
        [Address(RVA = "0x905750", Offset = "0x904150", VA = "0x180905750")]
        internal MongoID _003CRequestBuilds_003Eb__133_2(EquipmentBuild x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCC7 token=0x600CCC7 RVA=0x905750");
        }

        [Token(Token = "0x600CCC8")]
        [Address(RVA = "0x7BF0C0", Offset = "0x7BDAC0", VA = "0x1807BF0C0")]
        internal EquipmentBuild _003CRequestBuilds_003Eb__133_3(EquipmentBuild x)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCC8 token=0x600CCC8 RVA=0x7BF0C0");
        }

        [Token(Token = "0x600CCC9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CRefreshPings_003Eb__141_0(Result<GameServerPing[]> _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCC9 token=0x600CCC9 RVA=0x6C2000");
        }

        [Token(Token = "0x600CCCA")]
        [Address(RVA = "0xAD7730", Offset = "0xAD6130", VA = "0x180AD7730")]
        internal GameServerPing _003CRefreshPings_003Eb__141_2(GameServer server)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCCA token=0x600CCCA RVA=0xAD7730");
        }

        [Token(Token = "0x600CCCB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CStartContinuousProduction_003Eb__158_0(IResult _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCCB token=0x600CCCB RVA=0x6C2000");
        }

        [Token(Token = "0x600CCCC")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CFinishCultistsProduction_003Eb__160_0(IResult _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCCC token=0x600CCCC RVA=0x6C2000");
        }

        [Token(Token = "0x600CCCD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CToggleArea_003Eb__166_0(IResult _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCCD token=0x600CCCD RVA=0x6C2000");
        }

        [Token(Token = "0x600CCCE")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CRestoreHealth_003Eb__170_0(IResult _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCCE token=0x600CCCE RVA=0x6C2000");
        }

        [Token(Token = "0x600CCCF")]
        [Address(RVA = "0xAD7840", Offset = "0xAD6240", VA = "0x180AD7840")]
        internal ETraderServiceType _003CLocalRaidStarted_003Eb__175_0(
            KeyValuePair<ETraderServiceType, GlobalConfiguration.ServiceData> serviceKvp
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCCF token=0x600CCCF RVA=0xAD7840");
        }

        [Token(Token = "0x600CCD0")]
        [Address(RVA = "0xAD7880", Offset = "0xAD6280", VA = "0x180AD7880")]
        internal GlobalConfiguration.ServiceData _003CLocalRaidStarted_003Eb__175_1(
            KeyValuePair<ETraderServiceType, GlobalConfiguration.ServiceData> serviceKvp
        )
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCD0 token=0x600CCD0 RVA=0xAD7880");
        }

        [Token(Token = "0x600CCD1")]
        [Address(RVA = "0xAD78C0", Offset = "0xAD62C0", VA = "0x180AD78C0")]
        internal MongoID _003CGetTapesSubtitlesData_003Eb__195_0(SubtitleDTO key)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCD1 token=0x600CCD1 RVA=0xAD78C0");
        }

        [Token(Token = "0x600CCD2")]
        [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
        internal SubtitleParams[] _003CGetTapesSubtitlesData_003Eb__195_1(SubtitleDTO value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCD2 token=0x600CCD2 RVA=0xAD7900");
        }

        [Token(Token = "0x600CCD3")]
        [Address(RVA = "0xAD78C0", Offset = "0xAD62C0", VA = "0x180AD78C0")]
        internal MongoID _003CGetCutscenesSubtitlesData_003Eb__196_0(SubtitleDTO key)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCD3 token=0x600CCD3 RVA=0xAD78C0");
        }

        [Token(Token = "0x600CCD4")]
        [Address(RVA = "0xAD7900", Offset = "0xAD6300", VA = "0x180AD7900")]
        internal SubtitleParams[] _003CGetCutscenesSubtitlesData_003Eb__196_1(SubtitleDTO value)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCD4 token=0x600CCD4 RVA=0xAD7900");
        }

        [Token(Token = "0x600CCD5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CEFT_002EIQuestSession_002EAddQuestNote_003Eb__204_0(IResult _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCD5 token=0x600CCD5 RVA=0x6C2000");
        }

        [Token(Token = "0x600CCD6")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003CGetExpansionsAccessData_003Eb__208_0(Result<ExpansionsAccessData> _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCD6 token=0x600CCD6 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2001F90")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass100_0
    {
        [Token(Token = "0x400B896")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<bool> source;

        [Token(Token = "0x600CCD7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass100_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCD7 token=0x600CCD7 RVA=0x6C2000");
        }

        [Token(Token = "0x600CCD8")]
        [Address(RVA = "0xAD7920", Offset = "0xAD6320", VA = "0x180AD7920")]
        internal void _003CRedeemProfileRewards_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCD8 token=0x600CCD8 RVA=0xAD7920");
        }
    }

    [Token(Token = "0x2001F91")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass101_0
    {
        [Token(Token = "0x400B897")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B898")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B899")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public TaskCompletionSource<SelectProfileResponse> completionSource;

        [Token(Token = "0x400B89A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public Profile profile;

        [Token(Token = "0x600CCD9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass101_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCD9 token=0x600CCD9 RVA=0x6C2000");
        }

        [Token(Token = "0x600CCDA")]
        [Address(RVA = "0xAD79C0", Offset = "0xAD63C0", VA = "0x180AD79C0")]
        internal void _003CSetMainProfile_003Eg__ApplyResult_007C0(Result<SelectProfileResponse> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCDA token=0x600CCDA RVA=0xAD79C0");
        }
    }

    [Token(Token = "0x2001F92")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass113_0
    {
        [Token(Token = "0x400B89B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B89C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public TaskCompletionSource<SeasonsRankInfo[]> completionSource;

        [Token(Token = "0x600CCDB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass113_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCDB token=0x600CCDB RVA=0x6C2000");
        }

        [Token(Token = "0x600CCDC")]
        [Address(RVA = "0xAD7B70", Offset = "0xAD6570", VA = "0x180AD7B70")]
        internal void _003CGetSeasonalLeaguesRanks_003Eg__ApplyResult_007C0(Result<SeasonsRankInfo[]> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCDC token=0x600CCDC RVA=0xAD7B70");
        }
    }

    [Token(Token = "0x2001F93")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass123_0
    {
        [Token(Token = "0x400B89D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<LocationWeatherTime> completionSource;

        [Token(Token = "0x400B89E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x600CCDD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass123_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCDD token=0x600CCDD RVA=0x6C2000");
        }

        [Token(Token = "0x600CCDE")]
        [Address(RVA = "0xAD7CB0", Offset = "0xAD66B0", VA = "0x180AD7CB0")]
        internal void _003CGetWeatherAndTime_003Eb__0(Result<LocationWeatherTime> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCDE token=0x600CCDE RVA=0xAD7CB0");
        }
    }

    [Token(Token = "0x2001F94")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass124_0
    {
        [Token(Token = "0x400B89F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B8A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public bool withCompleted;

        [Token(Token = "0x600CCDF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass124_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCDF token=0x600CCDF RVA=0x6C2000");
        }

        [Token(Token = "0x600CCE0")]
        [Address(RVA = "0xAD80B0", Offset = "0xAD6AB0", VA = "0x180AD80B0")]
        internal Task<List<QuestTemplate>> _003CEFT_002EIQuestSession_002ERequestQuestsTemplates_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCE0 token=0x600CCE0 RVA=0xAD80B0");
        }
    }

    [Token(Token = "0x2001F95")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass138_0
    {
        [Token(Token = "0x400B8A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<IResult> taskSource;

        [Token(Token = "0x600CCE1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass138_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCE1 token=0x600CCE1 RVA=0x6C2000");
        }

        [Token(Token = "0x600CCE2")]
        [Address(RVA = "0xAD8370", Offset = "0xAD6D70", VA = "0x180AD8370")]
        internal void _003CFinishScavSession_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCE2 token=0x600CCE2 RVA=0xAD8370");
        }
    }

    [Token(Token = "0x2001F96")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass140_0
    {
        [Token(Token = "0x400B8A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public bool skipped;

        [Token(Token = "0x400B8A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public Callback<ClientQueueCallback> callback;

        [Token(Token = "0x600CCE3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass140_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCE3 token=0x600CCE3 RVA=0x6C2000");
        }

        [Token(Token = "0x600CCE4")]
        [Address(RVA = "0xAD83D0", Offset = "0xAD6DD0", VA = "0x180AD83D0")]
        internal void _003CCo_CheckQueue_003Eb__0(Result<ClientQueueCallback> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCE4 token=0x600CCE4 RVA=0xAD83D0");
        }
    }

    [Token(Token = "0x2001F97")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass141_0
    {
        [Token(Token = "0x400B8A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B8A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public int sendPingResultInterval;

        [Token(Token = "0x400B8A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
        public int pingServersInterval;

        [Token(Token = "0x400B8A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Callback<GameServerPing[]> callback;

        [Token(Token = "0x600CCE5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass141_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCE5 token=0x600CCE5 RVA=0x6C2000");
        }

        [Token(Token = "0x600CCE6")]
        [Address(RVA = "0xAD84B0", Offset = "0xAD6EB0", VA = "0x180AD84B0")]
        internal void _003CRefreshPings_003Eb__1(Result<GameServer[]> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCE6 token=0x600CCE6 RVA=0xAD84B0");
        }
    }

    [Token(Token = "0x2001F98")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass153_0
    {
        [Token(Token = "0x400B8A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public int value;

        [Token(Token = "0x600CCE7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass153_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCE7 token=0x600CCE7 RVA=0x6C2000");
        }

        [Token(Token = "0x600CCE8")]
        [Address(RVA = "0xAD8AC0", Offset = "0xAD74C0", VA = "0x180AD8AC0")]
        internal void _003CSetHideoutShootingRangeScore_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCE8 token=0x600CCE8 RVA=0xAD8AC0");
        }
    }

    [Token(Token = "0x2001F99")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass154_0
    {
        [Token(Token = "0x400B8A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string schemeId;

        [Token(Token = "0x600CCE9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass154_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCE9 token=0x600CCE9 RVA=0x6C2000");
        }

        [Token(Token = "0x600CCEA")]
        [Address(RVA = "0xAD8C60", Offset = "0xAD7660", VA = "0x180AD8C60")]
        internal void _003CStartSingleProduction_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCEA token=0x600CCEA RVA=0xAD8C60");
        }
    }

    [Token(Token = "0x2001F9A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass155_0
    {
        [Token(Token = "0x400B8AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<IResult> source;

        [Token(Token = "0x600CCEB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass155_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCEB token=0x600CCEB RVA=0x6C2000");
        }

        [Token(Token = "0x600CCEC")]
        [Address(RVA = "0xAD8DE0", Offset = "0xAD77E0", VA = "0x180AD8DE0")]
        internal void _003CHideoutProductionCancel_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCEC token=0x600CCEC RVA=0xAD8DE0");
        }
    }

    [Token(Token = "0x2001F9B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass164_0
    {
        [Token(Token = "0x400B8AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string id;

        [Token(Token = "0x600CCED")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass164_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCED token=0x600CCED RVA=0x6C2000");
        }

        [Token(Token = "0x600CCEE")]
        [Address(RVA = "0xAD8E40", Offset = "0xAD7840", VA = "0x180AD8E40")]
        internal void _003CStartImprovement_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCEE token=0x600CCEE RVA=0xAD8E40");
        }
    }

    [Token(Token = "0x2001F9C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass165_0
    {
        [Token(Token = "0x400B8AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Callback onComplete;

        [Token(Token = "0x600CCEF")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass165_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCEF token=0x600CCEF RVA=0x6C2000");
        }

        [Token(Token = "0x600CCF0")]
        [Address(RVA = "0x8E3730", Offset = "0x8E2130", VA = "0x1808E3730")]
        internal void _003CPutItemsInAreaSlots_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCF0 token=0x600CCF0 RVA=0x8E3730");
        }
    }

    [Token(Token = "0x2001F9D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass167_0
    {
        [Token(Token = "0x400B8AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<IResult> source;

        [Token(Token = "0x600CCF1")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass167_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCF1 token=0x600CCF1 RVA=0x6C2000");
        }

        [Token(Token = "0x600CCF2")]
        [Address(RVA = "0xAD8FC0", Offset = "0xAD79C0", VA = "0x180AD8FC0")]
        internal void _003CTakeHideoutProduction_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCF2 token=0x600CCF2 RVA=0xAD8FC0");
        }
    }

    [Token(Token = "0x2001F9E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass169_0
    {
        [Token(Token = "0x400B8AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<IResult> source;

        [Token(Token = "0x600CCF3")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass169_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCF3 token=0x600CCF3 RVA=0x6C2000");
        }

        [Token(Token = "0x600CCF4")]
        [Address(RVA = "0xAD9020", Offset = "0xAD7A20", VA = "0x180AD9020")]
        internal void _003CTakeItemsFromAreaSlotsAsync_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCF4 token=0x600CCF4 RVA=0xAD9020");
        }
    }

    [Token(Token = "0x2001F9F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass173_0
    {
        [Token(Token = "0x400B8AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Callback<MatchmakerGroupStatus<RaidSettings>> callback;

        [Token(Token = "0x600CCF5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass173_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCF5 token=0x600CCF5 RVA=0x6C2000");
        }

        [Token(Token = "0x600CCF6")]
        [Address(RVA = "0xAD9080", Offset = "0xAD7A80", VA = "0x180AD9080")]
        internal void _003CGetGroupStatus_003Eb__0(Result<MatchmakerGroupStatus<RaidSettings>> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCF6 token=0x600CCF6 RVA=0xAD9080");
        }
    }

    [Token(Token = "0x2001FA0")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass190_0
    {
        [Token(Token = "0x400B8B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<IResult> completionSource;

        [Token(Token = "0x600CCF7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass190_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCF7 token=0x600CCF7 RVA=0x6C2000");
        }

        [Token(Token = "0x600CCF8")]
        [Address(RVA = "0xAD9120", Offset = "0xAD7B20", VA = "0x180AD9120")]
        internal void _003CObtainPrestige_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCF8 token=0x600CCF8 RVA=0xAD9120");
        }
    }

    [Token(Token = "0x2001FA1")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass191_0
    {
        [Token(Token = "0x400B8B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<IResult> completionSource;

        [Token(Token = "0x600CCF9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass191_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCF9 token=0x600CCF9 RVA=0x6C2000");
        }

        [Token(Token = "0x600CCFA")]
        [Address(RVA = "0xAD9180", Offset = "0xAD7B80", VA = "0x180AD9180")]
        internal void _003CObtainFinalReward_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCFA token=0x600CCFA RVA=0xAD9180");
        }
    }

    [Token(Token = "0x2001FA2")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass198_0
    {
        [Token(Token = "0x400B8B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<IResult> completionSource;

        [Token(Token = "0x600CCFB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass198_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCFB token=0x600CCFB RVA=0x6C2000");
        }

        [Token(Token = "0x600CCFC")]
        [Address(RVA = "0xAD91E0", Offset = "0xAD7BE0", VA = "0x180AD91E0")]
        internal void _003CMarkSurveyAsViewed_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCFC token=0x600CCFC RVA=0xAD91E0");
        }
    }

    [Token(Token = "0x2001FA3")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass199_0
    {
        [Token(Token = "0x400B8B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<IResult> completionSource;

        [Token(Token = "0x600CCFD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass199_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCFD token=0x600CCFD RVA=0x6C2000");
        }

        [Token(Token = "0x600CCFE")]
        [Address(RVA = "0xAD9240", Offset = "0xAD7C40", VA = "0x180AD9240")]
        internal void _003CSendSurveyResult_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCFE token=0x600CCFE RVA=0xAD9240");
        }
    }

    [Token(Token = "0x2001FA4")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass74_0<T>
    {
        [Token(Token = "0x400B8B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B8B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Func<Task<T>> request;

        [Token(Token = "0x400B8B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TaskCompletionSource<T> completionSource;

        [Token(Token = "0x600CCFF")]
        public _003C_003Ec__DisplayClass74_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCFF token=0x600CCFF RVA=unavailable");
        }

        [Token(Token = "0x600CD00")]
        internal void _003CRunProfileRequestLocked_003Eg__ExecuteRequest_007C0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD00 token=0x600CD00 RVA=unavailable");
        }
    }

    [Token(Token = "0x2001FA5")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass93_0
    {
        [Token(Token = "0x400B8B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<Result<CaptchaData>> taskSource;

        [Token(Token = "0x600CD01")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass93_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD01 token=0x600CD01 RVA=0x6C2000");
        }

        [Token(Token = "0x600CD02")]
        [Address(RVA = "0xAD92A0", Offset = "0xAD7CA0", VA = "0x180AD92A0")]
        internal void _003CGetCaptcha_003Eb__0(Result<CaptchaData> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD02 token=0x600CD02 RVA=0xAD92A0");
        }
    }

    [Token(Token = "0x2001FA6")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass94_0
    {
        [Token(Token = "0x400B8B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<Result<CaptchaValidation>> taskSource;

        [Token(Token = "0x600CD03")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass94_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD03 token=0x600CD03 RVA=0x6C2000");
        }

        [Token(Token = "0x600CD04")]
        [Address(RVA = "0xAD9330", Offset = "0xAD7D30", VA = "0x180AD9330")]
        internal void _003CValidateCaptcha_003Eb__0(Result<CaptchaValidation> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD04 token=0x600CD04 RVA=0xAD9330");
        }
    }

    [Token(Token = "0x2001FA7")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass95_0
    {
        [Token(Token = "0x400B8B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B8BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public long offerId;

        [Token(Token = "0x400B8BB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Callback callback;

        [Token(Token = "0x600CD05")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass95_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD05 token=0x600CD05 RVA=0x6C2000");
        }

        [Token(Token = "0x600CD06")]
        [Address(RVA = "0xAD93C0", Offset = "0xAD7DC0", VA = "0x180AD93C0")]
        internal void _003CRagfairReportOffer_003Eb__0(IResult result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD06 token=0x600CD06 RVA=0xAD93C0");
        }
    }

    [Token(Token = "0x2001FA8")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass96_0
    {
        [Token(Token = "0x400B8BC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<Result<OffersList>> completionSource;

        [Token(Token = "0x600CD07")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass96_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD07 token=0x600CD07 RVA=0x6C2000");
        }

        [Token(Token = "0x600CD08")]
        [Address(RVA = "0xAD9470", Offset = "0xAD7E70", VA = "0x180AD9470")]
        internal void _003CGetOffers_003Eb__0(Result<OffersList> result)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD08 token=0x600CD08 RVA=0xAD9470");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FA9")]
    [CompilerGenerated]
    private struct _003CCheckVersion_003Ed__171 : IAsyncStateMachine
    {
        [Token(Token = "0x400B8BD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B8BE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<CheckVersionData> _003C_003Et__builder;

        [Token(Token = "0x400B8BF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B8C0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<CheckVersionData> _003C_003Eu__1;

        [Token(Token = "0x600CD09")]
        [Address(RVA = "0xAD96B0", Offset = "0xAD80B0", VA = "0x180AD96B0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD09 token=0x600CD09 RVA=0xAD96B0");
        }

        [Token(Token = "0x600CD0A")]
        [Address(RVA = "0xAD9AD0", Offset = "0xAD84D0", VA = "0x180AD9AD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD0A token=0x600CD0A RVA=0xAD9AD0");
        }
    }

    [Token(Token = "0x2001FAA")]
    [CompilerGenerated]
    private sealed class _003CCo_CheckQueue_003Ed__140 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400B8C1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400B8C2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400B8C3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Callback<ClientQueueCallback> callback;

        [Token(Token = "0x400B8C4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private _003C_003Ec__DisplayClass140_0 _003C_003E8__1;

        [Token(Token = "0x400B8C5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x17001DC4")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600CD0E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD0E token=0x600CD0E RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001DC5")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600CD10")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD10 token=0x600CD10 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600CD0B")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CCo_CheckQueue_003Ed__140(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD0B token=0x600CD0B RVA=0x6C2010");
        }

        [Token(Token = "0x600CD0C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD0C token=0x600CD0C RVA=0x6C2000");
        }

        [Token(Token = "0x600CD0D")]
        [Address(RVA = "0xAD9B40", Offset = "0xAD8540", VA = "0x180AD9B40", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD0D token=0x600CD0D RVA=0xAD9B40");
        }

        [Token(Token = "0x600CD0F")]
        [Address(RVA = "0xADA000", Offset = "0xAD8A00", VA = "0x180ADA000", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD0F token=0x600CD0F RVA=0xADA000");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FAB")]
    [CompilerGenerated]
    private struct _003CConfirmSeasonalLeaguesRankEnd_003Ed__116 : IAsyncStateMachine
    {
        [Token(Token = "0x400B8C6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B8C7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400B8C8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B8C9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskCompletionSource<IResult> _003CcompletionSource_003E5__2;

        [Token(Token = "0x400B8CA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600CD11")]
        [Address(RVA = "0xADA040", Offset = "0xAD8A40", VA = "0x180ADA040", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD11 token=0x600CD11 RVA=0xADA040");
        }

        [Token(Token = "0x600CD12")]
        [Address(RVA = "0xADA6C0", Offset = "0xAD90C0", VA = "0x180ADA6C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD12 token=0x600CD12 RVA=0xADA6C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FAC")]
    [CompilerGenerated]
    private struct _003CDestroy_003Ed__205 : IAsyncStateMachine
    {
        [Token(Token = "0x400B8CB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B8CC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B8CD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B8CE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600CD13")]
        [Address(RVA = "0xADA730", Offset = "0xAD9130", VA = "0x180ADA730", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD13 token=0x600CD13 RVA=0xADA730");
        }

        [Token(Token = "0x600CD14")]
        [Address(RVA = "0xADB2D0", Offset = "0xAD9CD0", VA = "0x180ADB2D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD14 token=0x600CD14 RVA=0xADB2D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FAD")]
    [CompilerGenerated]
    private struct _003CDownloadQuestTraderDialog_003Ed__120 : IAsyncStateMachine
    {
        [Token(Token = "0x400B8CF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B8D0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<TraderDialogTemplate>> _003C_003Et__builder;

        [Token(Token = "0x400B8D1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B8D2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MongoID dialogId;

        [Token(Token = "0x400B8D3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<Result<TraderDialogTemplate>> _003C_003Eu__1;

        [Token(Token = "0x600CD15")]
        [Address(RVA = "0xADB330", Offset = "0xAD9D30", VA = "0x180ADB330", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD15 token=0x600CD15 RVA=0xADB330");
        }

        [Token(Token = "0x600CD16")]
        [Address(RVA = "0xADB820", Offset = "0xADA220", VA = "0x180ADB820", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD16 token=0x600CD16 RVA=0xADB820");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FAE")]
    [CompilerGenerated]
    private struct _003CEFT_002DIQuestSession_002DGetQuestsByCompletableItem_003Ed__188 : IAsyncStateMachine
    {
        [Token(Token = "0x400B8D4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B8D5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<List<QuestTemplate>> _003C_003Et__builder;

        [Token(Token = "0x400B8D6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B8D7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MongoID completableItemTemplateId;

        [Token(Token = "0x400B8D8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<List<QuestTemplate>> _003C_003Eu__1;

        [Token(Token = "0x600CD17")]
        [Address(RVA = "0xADB890", Offset = "0xADA290", VA = "0x180ADB890", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD17 token=0x600CD17 RVA=0xADB890");
        }

        [Token(Token = "0x600CD18")]
        [Address(RVA = "0xADBDA0", Offset = "0xADA7A0", VA = "0x180ADBDA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD18 token=0x600CD18 RVA=0xADBDA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FAF")]
    [CompilerGenerated]
    private struct _003CEFT_002DIQuestSession_002DRequestAchievementsGlobalProgress_003Ed__187 : IAsyncStateMachine
    {
        [Token(Token = "0x400B8D9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B8DA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Dictionary<MongoID, float>> _003C_003Et__builder;

        [Token(Token = "0x400B8DB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B8DC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<AchievementsGlobalProgressDTO> _003C_003Eu__1;

        [Token(Token = "0x600CD19")]
        [Address(RVA = "0xADBE10", Offset = "0xADA810", VA = "0x180ADBE10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD19 token=0x600CD19 RVA=0xADBE10");
        }

        [Token(Token = "0x600CD1A")]
        [Address(RVA = "0xADC4B0", Offset = "0xADAEB0", VA = "0x180ADC4B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD1A token=0x600CD1A RVA=0xADC4B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FB0")]
    [CompilerGenerated]
    private struct _003CEFT_002DIQuestSession_002DRequestAchievementsTemplates_003Ed__186 : IAsyncStateMachine
    {
        [Token(Token = "0x400B8DD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B8DE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IEnumerable<AchievementTemplate>> _003C_003Et__builder;

        [Token(Token = "0x400B8DF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B8E0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public bool withCompleted;

        [Token(Token = "0x400B8E1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<AchievementsListDTO> _003C_003Eu__1;

        [Token(Token = "0x600CD1B")]
        [Address(RVA = "0xADC520", Offset = "0xADAF20", VA = "0x180ADC520", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD1B token=0x600CD1B RVA=0xADC520");
        }

        [Token(Token = "0x600CD1C")]
        [Address(RVA = "0xADCC50", Offset = "0xADB650", VA = "0x180ADCC50", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD1C token=0x600CD1C RVA=0xADCC50");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FB1")]
    [CompilerGenerated]
    private struct _003CEFT_002DIQuestSession_002DRequestQuestChains_003Ed__125 : IAsyncStateMachine
    {
        [Token(Token = "0x400B8E2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B8E3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Dictionary<string, string[]>> _003C_003Et__builder;

        [Token(Token = "0x400B8E4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B8E5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<QuestChainsResponse> _003C_003Eu__1;

        [Token(Token = "0x600CD1D")]
        [Address(RVA = "0xADCCC0", Offset = "0xADB6C0", VA = "0x180ADCCC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD1D token=0x600CD1D RVA=0xADCCC0");
        }

        [Token(Token = "0x600CD1E")]
        [Address(RVA = "0xADD090", Offset = "0xADBA90", VA = "0x180ADD090", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD1E token=0x600CD1E RVA=0xADD090");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FB2")]
    [CompilerGenerated]
    private struct _003CEstablishWSConnectionAsync_003Ed__180 : IAsyncStateMachine
    {
        [Token(Token = "0x400B8E6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B8E7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B8E8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B8E9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private int _003Cattempt_003E5__2;

        [Token(Token = "0x400B8EA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600CD1F")]
        [Address(RVA = "0xADD100", Offset = "0xADBB00", VA = "0x180ADD100", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD1F token=0x600CD1F RVA=0xADD100");
        }

        [Token(Token = "0x600CD20")]
        [Address(RVA = "0xADD8C0", Offset = "0xADC2C0", VA = "0x180ADD8C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD20 token=0x600CD20 RVA=0xADD8C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FB3")]
    [CompilerGenerated]
    private struct _003CEstablishWSConnectionInternal_003Ed__181 : IAsyncStateMachine
    {
        [Token(Token = "0x400B8EB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B8EC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B8ED")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B8EE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<string> _003C_003Eu__1;

        [Token(Token = "0x400B8EF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<BackendResponse> _003C_003Eu__2;

        [Token(Token = "0x400B8F0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__3;

        [Token(Token = "0x600CD21")]
        [Address(RVA = "0xADD920", Offset = "0xADC320", VA = "0x180ADD920", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD21 token=0x600CD21 RVA=0xADD920");
        }

        [Token(Token = "0x600CD22")]
        [Address(RVA = "0xADEB60", Offset = "0xADD560", VA = "0x180ADEB60", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD22 token=0x600CD22 RVA=0xADEB60");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FB4")]
    [CompilerGenerated]
    private struct _003CExecuteProfileRequest_003Ed__76<T> : IAsyncStateMachine
    {
        [Token(Token = "0x400B8F1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B8F2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B8F3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public TaskCompletionSource<T> completionSource;

        [Token(Token = "0x400B8F4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Func<Task<T>> request;

        [Token(Token = "0x400B8F5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B8F6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskCompletionSource<T> _003C_003E7__wrap1;

        [Token(Token = "0x400B8F7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        private TaskAwaiter<T> _003C_003Eu__1;

        [Token(Token = "0x600CD23")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD23 token=0x600CD23 RVA=unavailable");
        }

        [Token(Token = "0x600CD24")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD24 token=0x600CD24 RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FB5")]
    [CompilerGenerated]
    private struct _003CGetAreaTemplatesUnparsed_003Ed__147 : IAsyncStateMachine
    {
        [Token(Token = "0x400B8F8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B8F9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<UnparsedData> _003C_003Et__builder;

        [Token(Token = "0x400B8FA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B8FB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<UnparsedData> _003C_003Eu__1;

        [Token(Token = "0x600CD25")]
        [Address(RVA = "0xADEBC0", Offset = "0xADD5C0", VA = "0x180ADEBC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD25 token=0x600CD25 RVA=0xADEBC0");
        }

        [Token(Token = "0x600CD26")]
        [Address(RVA = "0xADF0E0", Offset = "0xADDAE0", VA = "0x180ADF0E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD26 token=0x600CD26 RVA=0xADF0E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FB6")]
    [CompilerGenerated]
    private struct _003CGetAreasQte_003Ed__151 : IAsyncStateMachine
    {
        [Token(Token = "0x400B8FC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B8FD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<QteData[]> _003C_003Et__builder;

        [Token(Token = "0x400B8FE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B8FF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<QteData[]> _003C_003Eu__1;

        [Token(Token = "0x600CD27")]
        [Address(RVA = "0xADF150", Offset = "0xADDB50", VA = "0x180ADF150", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD27 token=0x600CD27 RVA=0xADF150");
        }

        [Token(Token = "0x600CD28")]
        [Address(RVA = "0xADF670", Offset = "0xADE070", VA = "0x180ADF670", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD28 token=0x600CD28 RVA=0xADF670");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FB7")]
    [CompilerGenerated]
    private struct _003CGetBaseTraderDialogs_003Ed__194 : IAsyncStateMachine
    {
        [Token(Token = "0x400B900")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B901")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<TraderDialogsDTO>> _003C_003Et__builder;

        [Token(Token = "0x400B902")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B903")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<TraderDialogsDTO> _003C_003Eu__1;

        [Token(Token = "0x600CD29")]
        [Address(RVA = "0xADF6E0", Offset = "0xADE0E0", VA = "0x180ADF6E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD29 token=0x600CD29 RVA=0xADF6E0");
        }

        [Token(Token = "0x600CD2A")]
        [Address(RVA = "0xADFDA0", Offset = "0xADE7A0", VA = "0x180ADFDA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD2A token=0x600CD2A RVA=0xADFDA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FB8")]
    [CompilerGenerated]
    private struct _003CGetCutscenesSubtitlesData_003Ed__196 : IAsyncStateMachine
    {
        [Token(Token = "0x400B904")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B905")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<Dictionary<MongoID, SubtitleParams[]>>> _003C_003Et__builder;

        [Token(Token = "0x400B906")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B907")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<SubtitleDTO[]> _003C_003Eu__1;

        [Token(Token = "0x600CD2B")]
        [Address(RVA = "0xADFE10", Offset = "0xADE810", VA = "0x180ADFE10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD2B token=0x600CD2B RVA=0xADFE10");
        }

        [Token(Token = "0x600CD2C")]
        [Address(RVA = "0xAE06B0", Offset = "0xADF0B0", VA = "0x180AE06B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD2C token=0x600CD2C RVA=0xAE06B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FB9")]
    [CompilerGenerated]
    private struct _003CGetExpansionsAccessData_003Ed__208 : IAsyncStateMachine
    {
        [Token(Token = "0x400B908")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B909")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<ExpansionsAccessData>> _003C_003Et__builder;

        [Token(Token = "0x400B90A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B90B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string body;

        [Token(Token = "0x400B90C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Result<ExpansionsAccessData>> _003C_003Eu__1;

        [Token(Token = "0x600CD2D")]
        [Address(RVA = "0xAE0720", Offset = "0xADF120", VA = "0x180AE0720", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD2D token=0x600CD2D RVA=0xAE0720");
        }

        [Token(Token = "0x600CD2E")]
        [Address(RVA = "0xAE1210", Offset = "0xADFC10", VA = "0x180AE1210", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD2E token=0x600CD2E RVA=0xAE1210");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FBA")]
    [CompilerGenerated]
    private struct _003CGetExpansionsPlayerData_003Ed__209 : IAsyncStateMachine
    {
        [Token(Token = "0x400B90D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B90E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<ExpansionsPlayerData>> _003C_003Et__builder;

        [Token(Token = "0x400B90F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B910")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<ExpansionsPlayerData> _003C_003Eu__1;

        [Token(Token = "0x600CD2F")]
        [Address(RVA = "0xAE1280", Offset = "0xADFC80", VA = "0x180AE1280", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD2F token=0x600CD2F RVA=0xAE1280");
        }

        [Token(Token = "0x600CD30")]
        [Address(RVA = "0xAE17E0", Offset = "0xAE01E0", VA = "0x180AE17E0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD30 token=0x600CD30 RVA=0xAE17E0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FBB")]
    [CompilerGenerated]
    private struct _003CGetFinalLocalization_003Ed__83 : IAsyncStateMachine
    {
        [Token(Token = "0x400B911")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B912")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B913")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B914")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string endingId;

        [Token(Token = "0x400B915")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<FinalsLocalizationResponse> _003C_003Eu__1;

        [Token(Token = "0x600CD31")]
        [Address(RVA = "0xAE1850", Offset = "0xAE0250", VA = "0x180AE1850", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD31 token=0x600CD31 RVA=0xAE1850");
        }

        [Token(Token = "0x600CD32")]
        [Address(RVA = "0xAE2170", Offset = "0xAE0B70", VA = "0x180AE2170", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD32 token=0x600CD32 RVA=0xAE2170");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FBC")]
    [CompilerGenerated]
    private struct _003CGetFinals_003Ed__82 : IAsyncStateMachine
    {
        [Token(Token = "0x400B916")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B917")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B918")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B919")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<FinalsResponse> _003C_003Eu__1;

        [Token(Token = "0x600CD33")]
        [Address(RVA = "0xAE21D0", Offset = "0xAE0BD0", VA = "0x180AE21D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD33 token=0x600CD33 RVA=0xAE21D0");
        }

        [Token(Token = "0x600CD34")]
        [Address(RVA = "0xAE2970", Offset = "0xAE1370", VA = "0x180AE2970", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD34 token=0x600CD34 RVA=0xAE2970");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FBD")]
    [CompilerGenerated]
    private struct _003CGetHideoutCustomizationOffers_003Ed__150 : IAsyncStateMachine
    {
        [Token(Token = "0x400B91A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B91B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<HideoutCustomizationOffersCollection> _003C_003Et__builder;

        [Token(Token = "0x400B91C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B91D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<HideoutCustomizationOffersCollection> _003C_003Eu__1;

        [Token(Token = "0x600CD35")]
        [Address(RVA = "0xAE29D0", Offset = "0xAE13D0", VA = "0x180AE29D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD35 token=0x600CD35 RVA=0xAE29D0");
        }

        [Token(Token = "0x600CD36")]
        [Address(RVA = "0xAE2EF0", Offset = "0xAE18F0", VA = "0x180AE2EF0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD36 token=0x600CD36 RVA=0xAE2EF0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FBE")]
    [CompilerGenerated]
    private struct _003CGetHideoutSettings_003Ed__148 : IAsyncStateMachine
    {
        [Token(Token = "0x400B91E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B91F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<HideoutSettings> _003C_003Et__builder;

        [Token(Token = "0x400B920")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B921")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<HideoutSettings> _003C_003Eu__1;

        [Token(Token = "0x600CD37")]
        [Address(RVA = "0xAE2F60", Offset = "0xAE1960", VA = "0x180AE2F60", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD37 token=0x600CD37 RVA=0xAE2F60");
        }

        [Token(Token = "0x600CD38")]
        [Address(RVA = "0xAE3480", Offset = "0xAE1E80", VA = "0x180AE3480", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD38 token=0x600CD38 RVA=0xAE3480");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FBF")]
    [CompilerGenerated]
    private struct _003CGetLevelSettings_003Ed__121 : IAsyncStateMachine
    {
        [Token(Token = "0x400B922")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B923")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<LocationSettings> _003C_003Et__builder;

        [Token(Token = "0x400B924")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B925")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<LocationSettings> _003C_003Eu__1;

        [Token(Token = "0x600CD39")]
        [Address(RVA = "0xAE34F0", Offset = "0xAE1EF0", VA = "0x180AE34F0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD39 token=0x600CD39 RVA=0xAE34F0");
        }

        [Token(Token = "0x600CD3A")]
        [Address(RVA = "0xAE3E20", Offset = "0xAE2820", VA = "0x180AE3E20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD3A token=0x600CD3A RVA=0xAE3E20");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FC0")]
    [CompilerGenerated]
    private struct _003CGetProductionRecipes_003Ed__149 : IAsyncStateMachine
    {
        [Token(Token = "0x400B926")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B927")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<ProductionSchemesCollection> _003C_003Et__builder;

        [Token(Token = "0x400B928")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B929")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<ProductionSchemesCollection> _003C_003Eu__1;

        [Token(Token = "0x600CD3B")]
        [Address(RVA = "0xAE3E90", Offset = "0xAE2890", VA = "0x180AE3E90", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD3B token=0x600CD3B RVA=0xAE3E90");
        }

        [Token(Token = "0x600CD3C")]
        [Address(RVA = "0xAE43B0", Offset = "0xAE2DB0", VA = "0x180AE43B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD3C token=0x600CD3C RVA=0xAE43B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FC1")]
    [CompilerGenerated]
    private struct _003CGetProfiles_003Ed__80 : IAsyncStateMachine
    {
        [Token(Token = "0x400B92A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B92B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B92C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B92D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CancellationToken cancellationToken;

        [Token(Token = "0x400B92E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<ProfileDescriptor[]> _003C_003Eu__1;

        [Token(Token = "0x600CD3D")]
        [Address(RVA = "0xAE4420", Offset = "0xAE2E20", VA = "0x180AE4420", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD3D token=0x600CD3D RVA=0xAE4420");
        }

        [Token(Token = "0x600CD3E")]
        [Address(RVA = "0xAE47A0", Offset = "0xAE31A0", VA = "0x180AE47A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD3E token=0x600CD3E RVA=0xAE47A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FC2")]
    [CompilerGenerated]
    private struct _003CGetQuestTraderDialog_003Ed__197 : IAsyncStateMachine
    {
        [Token(Token = "0x400B92F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B930")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<TraderDialogTemplate>> _003C_003Et__builder;

        [Token(Token = "0x400B931")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B932")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MongoID dialogId;

        [Token(Token = "0x400B933")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<TraderDialogTemplate> _003C_003Eu__1;

        [Token(Token = "0x600CD3F")]
        [Address(RVA = "0xAE4800", Offset = "0xAE3200", VA = "0x180AE4800", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD3F token=0x600CD3F RVA=0xAE4800");
        }

        [Token(Token = "0x600CD40")]
        [Address(RVA = "0xAE4F40", Offset = "0xAE3940", VA = "0x180AE4F40", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD40 token=0x600CD40 RVA=0xAE4F40");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FC3")]
    [CompilerGenerated]
    private struct _003CGetSeasonalLeaderboardInfo_003Ed__115 : IAsyncStateMachine
    {
        [Token(Token = "0x400B934")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B935")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<SeasonsLeaderboardInfo> _003C_003Et__builder;

        [Token(Token = "0x400B936")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B937")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<SeasonsLeaderboardInfo> _003C_003Eu__1;

        [Token(Token = "0x600CD41")]
        [Address(RVA = "0xAE4FB0", Offset = "0xAE39B0", VA = "0x180AE4FB0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD41 token=0x600CD41 RVA=0xAE4FB0");
        }

        [Token(Token = "0x600CD42")]
        [Address(RVA = "0xAE5590", Offset = "0xAE3F90", VA = "0x180AE5590", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD42 token=0x600CD42 RVA=0xAE5590");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FC4")]
    [CompilerGenerated]
    private struct _003CGetSeasonalLeaguesState_003Ed__114 : IAsyncStateMachine
    {
        [Token(Token = "0x400B938")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B939")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<SeasonsRanksPlayerState> _003C_003Et__builder;

        [Token(Token = "0x400B93A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B93B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<SeasonsRanksPlayerState> _003C_003Eu__1;

        [Token(Token = "0x600CD43")]
        [Address(RVA = "0xAE5600", Offset = "0xAE4000", VA = "0x180AE5600", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD43 token=0x600CD43 RVA=0xAE5600");
        }

        [Token(Token = "0x600CD44")]
        [Address(RVA = "0xAE5BA0", Offset = "0xAE45A0", VA = "0x180AE5BA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD44 token=0x600CD44 RVA=0xAE5BA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FC5")]
    [CompilerGenerated]
    private struct _003CGetTapesSubtitlesData_003Ed__195 : IAsyncStateMachine
    {
        [Token(Token = "0x400B93C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B93D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<Dictionary<MongoID, SubtitleParams[]>>> _003C_003Et__builder;

        [Token(Token = "0x400B93E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B93F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<SubtitleDTO[]> _003C_003Eu__1;

        [Token(Token = "0x600CD45")]
        [Address(RVA = "0xAE5C10", Offset = "0xAE4610", VA = "0x180AE5C10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD45 token=0x600CD45 RVA=0xAE5C10");
        }

        [Token(Token = "0x600CD46")]
        [Address(RVA = "0xAE64B0", Offset = "0xAE4EB0", VA = "0x180AE64B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD46 token=0x600CD46 RVA=0xAE64B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FC6")]
    [CompilerGenerated]
    private struct _003CGetValidWSToken_003Ed__183 : IAsyncStateMachine
    {
        [Token(Token = "0x400B940")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B941")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<string> _003C_003Et__builder;

        [Token(Token = "0x400B942")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B943")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private int _003Ci_003E5__2;

        [Token(Token = "0x400B944")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IssueTokenResponse> _003C_003Eu__1;

        [Token(Token = "0x400B945")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter _003C_003Eu__2;

        [Token(Token = "0x600CD47")]
        [Address(RVA = "0xAE6520", Offset = "0xAE4F20", VA = "0x180AE6520", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD47 token=0x600CD47 RVA=0xAE6520");
        }

        [Token(Token = "0x600CD48")]
        [Address(RVA = "0xAE6E30", Offset = "0xAE5830", VA = "0x180AE6E30", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD48 token=0x600CD48 RVA=0xAE6E30");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FC7")]
    [CompilerGenerated]
    private struct _003CIssueWSToken_003Ed__178 : IAsyncStateMachine
    {
        [Token(Token = "0x400B946")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B947")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IssueTokenResponse> _003C_003Et__builder;

        [Token(Token = "0x400B948")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B949")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<IssueTokenResponse> _003C_003Eu__1;

        [Token(Token = "0x600CD49")]
        [Address(RVA = "0xAE6EA0", Offset = "0xAE58A0", VA = "0x180AE6EA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD49 token=0x600CD49 RVA=0xAE6EA0");
        }

        [Token(Token = "0x600CD4A")]
        [Address(RVA = "0xAE73C0", Offset = "0xAE5DC0", VA = "0x180AE73C0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD4A token=0x600CD4A RVA=0xAE73C0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FC8")]
    [CompilerGenerated]
    private struct _003CLocalRaidEnded_003Ed__176 : IAsyncStateMachine
    {
        [Token(Token = "0x400B94A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B94B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B94C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public SessionResult results;

        [Token(Token = "0x400B94D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B94E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public LocalRaidSettings settings;

        [Token(Token = "0x400B94F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public FlatItem[] lostInsuredItems;

        [Token(Token = "0x400B950")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public Dictionary<string, FlatItem[]> transferItems;

        [Token(Token = "0x400B951")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600CD4B")]
        [Address(RVA = "0xAE7430", Offset = "0xAE5E30", VA = "0x180AE7430", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD4B token=0x600CD4B RVA=0xAE7430");
        }

        [Token(Token = "0x600CD4C")]
        [Address(RVA = "0xAE7C20", Offset = "0xAE6620", VA = "0x180AE7C20", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD4C token=0x600CD4C RVA=0xAE7C20");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FC9")]
    [CompilerGenerated]
    private struct _003CLocalRaidStarted_003Ed__175 : IAsyncStateMachine
    {
        [Token(Token = "0x400B952")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B953")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<LocalSettings> _003C_003Et__builder;

        [Token(Token = "0x400B954")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B955")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public LocalRaidSettings settings;

        [Token(Token = "0x400B956")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<LocalSettings> _003C_003Eu__1;

        [Token(Token = "0x600CD4D")]
        [Address(RVA = "0xAE7C80", Offset = "0xAE6680", VA = "0x180AE7C80", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD4D token=0x600CD4D RVA=0xAE7C80");
        }

        [Token(Token = "0x600CD4E")]
        [Address(RVA = "0xAE84D0", Offset = "0xAE6ED0", VA = "0x180AE84D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD4E token=0x600CD4E RVA=0xAE84D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FCA")]
    [CompilerGenerated]
    private struct _003CObtainFinalReward_003Ed__191 : IAsyncStateMachine
    {
        [Token(Token = "0x400B957")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B958")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400B959")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B95A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string endingId;

        [Token(Token = "0x400B95B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass191_0 _003C_003E8__1;

        [Token(Token = "0x400B95C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600CD4F")]
        [Address(RVA = "0xAE8540", Offset = "0xAE6F40", VA = "0x180AE8540", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD4F token=0x600CD4F RVA=0xAE8540");
        }

        [Token(Token = "0x600CD50")]
        [Address(RVA = "0xAE8CD0", Offset = "0xAE76D0", VA = "0x180AE8CD0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD50 token=0x600CD50 RVA=0xAE8CD0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FCB")]
    [CompilerGenerated]
    private struct _003CObtainPrestige_003Ed__190 : IAsyncStateMachine
    {
        [Token(Token = "0x400B95D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B95E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400B95F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B960")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public PrestigeObtainData[] prestigeObtainData;

        [Token(Token = "0x400B961")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private _003C_003Ec__DisplayClass190_0 _003C_003E8__1;

        [Token(Token = "0x400B962")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600CD51")]
        [Address(RVA = "0xAE8D40", Offset = "0xAE7740", VA = "0x180AE8D40", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD51 token=0x600CD51 RVA=0xAE8D40");
        }

        [Token(Token = "0x600CD52")]
        [Address(RVA = "0xAE94B0", Offset = "0xAE7EB0", VA = "0x180AE94B0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD52 token=0x600CD52 RVA=0xAE94B0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FCC")]
    [CompilerGenerated]
    private struct _003CObtainSeasonalReward_003Ed__193 : IAsyncStateMachine
    {
        [Token(Token = "0x400B963")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B964")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400B965")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B966")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MongoID seasonalRewardConfigId;

        [Token(Token = "0x400B967")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600CD53")]
        [Address(RVA = "0xAE9520", Offset = "0xAE7F20", VA = "0x180AE9520", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD53 token=0x600CD53 RVA=0xAE9520");
        }

        [Token(Token = "0x600CD54")]
        [Address(RVA = "0xAE99A0", Offset = "0xAE83A0", VA = "0x180AE99A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD54 token=0x600CD54 RVA=0xAE99A0");
        }
    }

    [Token(Token = "0x2001FCD")]
    [CompilerGenerated]
    private sealed class _003CPing_003Ed__142 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400B968")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400B969")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400B96A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B96B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int sendPingResultInterval;

        [Token(Token = "0x400B96C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public int pingServersInterval;

        [Token(Token = "0x400B96D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public Callback<GameServerPing[]> callback;

        [Token(Token = "0x400B96E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private Coroutine[] _003C_003E7__wrap1;

        [Token(Token = "0x400B96F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x17001DC6")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600CD58")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD58 token=0x600CD58 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001DC7")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600CD5A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD5A token=0x600CD5A RVA=0x765DD0"); }
        }

        [Token(Token = "0x600CD55")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CPing_003Ed__142(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD55 token=0x600CD55 RVA=0x6C2010");
        }

        [Token(Token = "0x600CD56")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD56 token=0x600CD56 RVA=0x6C2000");
        }

        [Token(Token = "0x600CD57")]
        [Address(RVA = "0xAE9A10", Offset = "0xAE8410", VA = "0x180AE9A10", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD57 token=0x600CD57 RVA=0xAE9A10");
        }

        [Token(Token = "0x600CD59")]
        [Address(RVA = "0xAE9DC0", Offset = "0xAE87C0", VA = "0x180AE9DC0", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD59 token=0x600CD59 RVA=0xAE9DC0");
        }
    }

    [Token(Token = "0x2001FCE")]
    [CompilerGenerated]
    private sealed class _003CPingCoroutine_003Ed__143 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400B970")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400B971")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400B972")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B973")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int pingServersInterval;

        [Token(Token = "0x400B974")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        public int sendPingResultInterval;

        [Token(Token = "0x17001DC8")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600CD5E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD5E token=0x600CD5E RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001DC9")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600CD60")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD60 token=0x600CD60 RVA=0x765DD0"); }
        }

        [Token(Token = "0x600CD5B")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CPingCoroutine_003Ed__143(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD5B token=0x600CD5B RVA=0x6C2010");
        }

        [Token(Token = "0x600CD5C")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD5C token=0x600CD5C RVA=0x6C2000");
        }

        [Token(Token = "0x600CD5D")]
        [Address(RVA = "0xAE9E00", Offset = "0xAE8800", VA = "0x180AE9E00", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD5D token=0x600CD5D RVA=0xAE9E00");
        }

        [Token(Token = "0x600CD5F")]
        [Address(RVA = "0xAEA060", Offset = "0xAE8A60", VA = "0x180AEA060", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD5F token=0x600CD5F RVA=0xAEA060");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FCF")]
    [CompilerGenerated]
    private struct _003CRemoveBuild_003Ed__137 : IAsyncStateMachine
    {
        [Token(Token = "0x400B975")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B976")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400B977")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B978")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MongoID id;

        [Token(Token = "0x400B979")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600CD61")]
        [Address(RVA = "0xAEA0A0", Offset = "0xAE8AA0", VA = "0x180AEA0A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD61 token=0x600CD61 RVA=0xAEA0A0");
        }

        [Token(Token = "0x600CD62")]
        [Address(RVA = "0xAEA5A0", Offset = "0xAE8FA0", VA = "0x180AEA5A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD62 token=0x600CD62 RVA=0xAEA5A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FD0")]
    [CompilerGenerated]
    private struct _003CRequestBuilds_003Ed__133 : IAsyncStateMachine
    {
        [Token(Token = "0x400B97A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B97B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400B97C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B97D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<BuildsResponse> _003C_003Eu__1;

        [Token(Token = "0x600CD63")]
        [Address(RVA = "0xAEA610", Offset = "0xAE9010", VA = "0x180AEA610", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD63 token=0x600CD63 RVA=0xAEA610");
        }

        [Token(Token = "0x600CD64")]
        [Address(RVA = "0xAEB2A0", Offset = "0xAE9CA0", VA = "0x180AEB2A0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD64 token=0x600CD64 RVA=0xAEB2A0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FD1")]
    [CompilerGenerated]
    private struct _003CRequestSurvey_003Ed__189 : IAsyncStateMachine
    {
        [Token(Token = "0x400B97E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B97F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<SurveyData> _003C_003Et__builder;

        [Token(Token = "0x400B980")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B981")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<SurveyData> _003C_003Eu__1;

        [Token(Token = "0x600CD65")]
        [Address(RVA = "0xAEB310", Offset = "0xAE9D10", VA = "0x180AEB310", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD65 token=0x600CD65 RVA=0xAEB310");
        }

        [Token(Token = "0x600CD66")]
        [Address(RVA = "0xAEB730", Offset = "0xAEA130", VA = "0x180AEB730", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD66 token=0x600CD66 RVA=0xAEB730");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FD2")]
    [CompilerGenerated]
    private struct _003CResendPings_003Ed__145 : IAsyncStateMachine
    {
        [Token(Token = "0x400B982")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B983")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400B984")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B985")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int sendPingResultInterval;

        [Token(Token = "0x400B986")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
        private int _003Cpinging_003E5__2;

        [Token(Token = "0x400B987")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x400B988")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__2;

        [Token(Token = "0x600CD67")]
        [Address(RVA = "0xAEB7A0", Offset = "0xAEA1A0", VA = "0x180AEB7A0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD67 token=0x600CD67 RVA=0xAEB7A0");
        }

        [Token(Token = "0x600CD68")]
        [Address(RVA = "0xAEC060", Offset = "0xAEAA60", VA = "0x180AEC060", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD68 token=0x600CD68 RVA=0xAEC060");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FD3")]
    [CompilerGenerated]
    private struct _003CSaveEquipmentBuild_003Ed__136 : IAsyncStateMachine
    {
        [Token(Token = "0x400B989")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B98A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400B98B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B98C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MongoID id;

        [Token(Token = "0x400B98D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public string name;

        [Token(Token = "0x400B98E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public string root;

        [Token(Token = "0x400B98F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public FlatItem[] items;

        [Token(Token = "0x400B990")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600CD69")]
        [Address(RVA = "0xAEC0C0", Offset = "0xAEAAC0", VA = "0x180AEC0C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD69 token=0x600CD69 RVA=0xAEC0C0");
        }

        [Token(Token = "0x600CD6A")]
        [Address(RVA = "0xAEC5D0", Offset = "0xAEAFD0", VA = "0x180AEC5D0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD6A token=0x600CD6A RVA=0xAEC5D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FD4")]
    [CompilerGenerated]
    private struct _003CSaveMagBuild_003Ed__134 : IAsyncStateMachine
    {
        [Token(Token = "0x400B991")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B992")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400B993")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B994")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MagPreset preset;

        [Token(Token = "0x400B995")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600CD6B")]
        [Address(RVA = "0xAEC640", Offset = "0xAEB040", VA = "0x180AEC640", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD6B token=0x600CD6B RVA=0xAEC640");
        }

        [Token(Token = "0x600CD6C")]
        [Address(RVA = "0xAECAA0", Offset = "0xAEB4A0", VA = "0x180AECAA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD6C token=0x600CD6C RVA=0xAECAA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FD5")]
    [CompilerGenerated]
    private struct _003CSaveWeaponBuild_003Ed__135 : IAsyncStateMachine
    {
        [Token(Token = "0x400B996")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B997")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400B998")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B999")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public MongoID id;

        [Token(Token = "0x400B99A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public string name;

        [Token(Token = "0x400B99B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public string root;

        [Token(Token = "0x400B99C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        public FlatItem[] items;

        [Token(Token = "0x400B99D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600CD6D")]
        [Address(RVA = "0xAECB10", Offset = "0xAEB510", VA = "0x180AECB10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD6D token=0x600CD6D RVA=0xAECB10");
        }

        [Token(Token = "0x600CD6E")]
        [Address(RVA = "0xAED020", Offset = "0xAEBA20", VA = "0x180AED020", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD6E token=0x600CD6E RVA=0xAED020");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FD6")]
    [CompilerGenerated]
    private struct _003CSendQuestComplete_003Ed__206 : IAsyncStateMachine
    {
        [Token(Token = "0x400B99E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B99F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<AutoStartQuestsDTO>> _003C_003Et__builder;

        [Token(Token = "0x400B9A0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B9A1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string questId;

        [Token(Token = "0x400B9A2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<AutoStartQuestsDTO> _003C_003Eu__1;

        [Token(Token = "0x600CD6F")]
        [Address(RVA = "0xAED090", Offset = "0xAEBA90", VA = "0x180AED090", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD6F token=0x600CD6F RVA=0xAED090");
        }

        [Token(Token = "0x600CD70")]
        [Address(RVA = "0xAED660", Offset = "0xAEC060", VA = "0x180AED660", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD70 token=0x600CD70 RVA=0xAED660");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FD7")]
    [CompilerGenerated]
    private struct _003CSendQuestFail_003Ed__207 : IAsyncStateMachine
    {
        [Token(Token = "0x400B9A3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B9A4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<Result<AutoStartQuestsDTO>> _003C_003Et__builder;

        [Token(Token = "0x400B9A5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B9A6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string questId;

        [Token(Token = "0x400B9A7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<AutoStartQuestsDTO> _003C_003Eu__1;

        [Token(Token = "0x600CD71")]
        [Address(RVA = "0xAED6D0", Offset = "0xAEC0D0", VA = "0x180AED6D0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD71 token=0x600CD71 RVA=0xAED6D0");
        }

        [Token(Token = "0x600CD72")]
        [Address(RVA = "0xAEDCA0", Offset = "0xAEC6A0", VA = "0x180AEDCA0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD72 token=0x600CD72 RVA=0xAEDCA0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FD8")]
    [CompilerGenerated]
    private struct _003CSendTransactionSignRequest_003Ed__210 : IAsyncStateMachine
    {
        [Token(Token = "0x400B9A8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B9A9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<IResult> _003C_003Et__builder;

        [Token(Token = "0x400B9AA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B9AB")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string transactionId;

        [Token(Token = "0x400B9AC")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskCompletionSource<IResult> _003CcompletionSource_003E5__2;

        [Token(Token = "0x400B9AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private TaskAwaiter<IResult> _003C_003Eu__1;

        [Token(Token = "0x600CD73")]
        [Address(RVA = "0xAEDD10", Offset = "0xAEC710", VA = "0x180AEDD10", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD73 token=0x600CD73 RVA=0xAEDD10");
        }

        [Token(Token = "0x600CD74")]
        [Address(RVA = "0xAEE400", Offset = "0xAECE00", VA = "0x180AEE400", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD74 token=0x600CD74 RVA=0xAEE400");
        }
    }

    [Token(Token = "0x2001FD9")]
    [CompilerGenerated]
    private sealed class _003CUpdatePings_003Ed__144 : IEnumerator<object>, IEnumerator, IDisposable
    {
        [Token(Token = "0x400B9AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400B9AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private object _003C_003E2__current;

        [Token(Token = "0x400B9B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public GameServerPing server;

        [Token(Token = "0x400B9B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public int timeout;

        [Token(Token = "0x400B9B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B9B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public int sendPingResultInterval;

        [Token(Token = "0x400B9B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        private Ping _003Cping_003E5__2;

        [Token(Token = "0x400B9B5")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        private DateTime _003CdateTime_003E5__3;

        [Token(Token = "0x400B9B6")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private TimeSpan _003CpingTimeout_003E5__4;

        [Token(Token = "0x17001DCA")]
        private object System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EObject_003E_002ECurrent
        {
            [Token(Token = "0x600CD78")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "4")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD78 token=0x600CD78 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17001DCB")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x600CD7A")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "7")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD7A token=0x600CD7A RVA=0x765DD0"); }
        }

        [Token(Token = "0x600CD75")]
        [Address(RVA = "0x6C2010", Offset = "0x6C0A10", VA = "0x1806C2010")]
        [DebuggerHidden]
        public _003CUpdatePings_003Ed__144(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD75 token=0x600CD75 RVA=0x6C2010");
        }

        [Token(Token = "0x600CD76")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "5")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD76 token=0x600CD76 RVA=0x6C2000");
        }

        [Token(Token = "0x600CD77")]
        [Address(RVA = "0xAEE470", Offset = "0xAECE70", VA = "0x180AEE470", Slot = "6")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD77 token=0x600CD77 RVA=0xAEE470");
        }

        [Token(Token = "0x600CD79")]
        [Address(RVA = "0xAEEC80", Offset = "0xAED680", VA = "0x180AEEC80", Slot = "8")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD79 token=0x600CD79 RVA=0xAEEC80");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2001FDA")]
    [CompilerGenerated]
    private struct _003CWeatherRequest_003Ed__122 : IAsyncStateMachine
    {
        [Token(Token = "0x400B9B7")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400B9B8")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder<WeatherResponse> _003C_003Et__builder;

        [Token(Token = "0x400B9B9")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public EftClientBackendSession _003C_003E4__this;

        [Token(Token = "0x400B9BA")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter<WeatherResponse> _003C_003Eu__1;

        [Token(Token = "0x600CD7B")]
        [Address(RVA = "0xAEECC0", Offset = "0xAED6C0", VA = "0x180AEECC0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD7B token=0x600CD7B RVA=0xAEECC0");
        }

        [Token(Token = "0x600CD7C")]
        [Address(RVA = "0xAEF190", Offset = "0xAEDB90", VA = "0x180AEF190", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CD7C token=0x600CD7C RVA=0xAEF190");
        }
    }

    [Token(Token = "0x400B861")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x218")]
    private readonly PingLogger _pingLogger;

    [Token(Token = "0x400B862")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x220")]
    private readonly HashSet<long> _reportedOffers;

    [Token(Token = "0x400B863")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x228")]
    private readonly object _profileRequestQueueLock;

    [Token(Token = "0x400B864")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x230")]
    private readonly Queue<Action> _normalProfileRequests;

    [Token(Token = "0x400B865")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x238")]
    private readonly Queue<Action> _highProfileRequests;

    [Token(Token = "0x400B866")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x240")]
    private bool _profileRequestRunning;

    [Token(Token = "0x400B867")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static int _serverIndex;

    [Token(Token = "0x400B868")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x248")]
    private string _wsAuthTokenB64;

    [Token(Token = "0x400B869")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x250")]
    private string _wsSessionId;

    [Token(Token = "0x400B86A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x258")]
    private Task _establishWSTask;

    [Token(Token = "0x400B86B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x260")]
    [CompilerGenerated]
    private RepairController RepairController__BackingField;

    [Token(Token = "0x400B86C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x268")]
    [CompilerGenerated]
    private LocationSettings LocationSettings__BackingField;

    [Token(Token = "0x400B86D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x270")]
    [CompilerGenerated]
    private FinalsResponse FinalsResponse__BackingField;

    [Token(Token = "0x400B86E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x278")]
    [CompilerGenerated]
    private float ProfilesUpdateTime__BackingField;

    [Token(Token = "0x400B86F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x27C")]
    [CompilerGenerated]
    private ESeason Season__BackingField;

    [Token(Token = "0x400B870")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x280")]
    [CompilerGenerated]
    private SeasonsSettings SeasonsSettings__BackingField;

    [Token(Token = "0x400B871")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x288")]
    [CompilerGenerated]
    private WeatherNode Weather__BackingField;

    [Token(Token = "0x400B872")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x290")]
    [CompilerGenerated]
    private string LocationTime__BackingField;

    [Token(Token = "0x400B873")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x298")]
    [CompilerGenerated]
    private float Acceleration__BackingField;

    [Token(Token = "0x400B874")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A0")]
    [CompilerGenerated]
    private readonly RagFair RagFair__BackingField;

    [Token(Token = "0x400B875")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2A8")]
    [CompilerGenerated]
    private WeaponBuildsStorage WeaponBuildsStorage__BackingField;

    [Token(Token = "0x400B876")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B0")]
    [CompilerGenerated]
    private EquipmentBuildsStorage EquipmentBuildsStorage__BackingField;

    [Token(Token = "0x400B877")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2B8")]
    [CompilerGenerated]
    private MagBuildsStorage MagBuildsStorage__BackingField;

    [Token(Token = "0x400B878")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C0")]
    [CompilerGenerated]
    private Action<WsPushNotificationMessage> m_OnLobbyPushNotificationReceived;

    [Token(Token = "0x400B879")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C8")]
    [CompilerGenerated]
    private readonly SeasonRanksDataStorage SeasonRankDataStorage__BackingField;

    [Token(Token = "0x17001DB4")]
    public RepairController RepairController
    {
        [Token(Token = "0x600CC10")]
        [Address(RVA = "0x80A3F0", Offset = "0x808DF0", VA = "0x18080A3F0", Slot = "293")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CC10 nativeRVA=0x80A3F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RepairController__BackingField;
        }
        [Token(Token = "0x600CC11")]
        [Address(RVA = "0x80A400", Offset = "0x808E00", VA = "0x18080A400")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC11 token=0x600CC11 RVA=0x80A400"); }
    }

    [Token(Token = "0x17001DB5")]
    public new LocationSettings LocationSettings
    {
        [Token(Token = "0x600CC12")]
        [Address(RVA = "0x80A460", Offset = "0x808E60", VA = "0x18080A460", Slot = "325")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CC12 nativeRVA=0x80A460.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LocationSettings__BackingField;
        }
        [Token(Token = "0x600CC13")]
        [Address(RVA = "0x80A470", Offset = "0x808E70", VA = "0x18080A470")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC13 token=0x600CC13 RVA=0x80A470"); }
    }

    [Token(Token = "0x17001DB6")]
    public FinalsResponse FinalsResponse
    {
        [Token(Token = "0x600CC14")]
        [Address(RVA = "0x80A4D0", Offset = "0x808ED0", VA = "0x18080A4D0", Slot = "197")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CC14 nativeRVA=0x80A4D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.FinalsResponse__BackingField;
        }
        [Token(Token = "0x600CC15")]
        [Address(RVA = "0x80A4E0", Offset = "0x808EE0", VA = "0x18080A4E0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC15 token=0x600CC15 RVA=0x80A4E0"); }
    }

    [Token(Token = "0x17001DB7")]
    public float ProfilesUpdateTime
    {
        [Token(Token = "0x600CC16")]
        [Address(RVA = "0xAC59B0", Offset = "0xAC43B0", VA = "0x180AC59B0", Slot = "209")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CC16 nativeRVA=0xAC59B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.ProfilesUpdateTime__BackingField;
        }
        [Token(Token = "0x600CC17")]
        [Address(RVA = "0xAC59C0", Offset = "0xAC43C0", VA = "0x180AC59C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600CC17 nativeRVA=0xAC59C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.ProfilesUpdateTime__BackingField = value;
        }
    }

    [Token(Token = "0x17001DB8")]
    public ESeason Season
    {
        [Token(Token = "0x600CC18")]
        [Address(RVA = "0xAC59D0", Offset = "0xAC43D0", VA = "0x180AC59D0", Slot = "215")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CC18 nativeRVA=0xAC59D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Season__BackingField;
        }
        [Token(Token = "0x600CC19")]
        [Address(RVA = "0xAC59E0", Offset = "0xAC43E0", VA = "0x180AC59E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600CC19 nativeRVA=0xAC59E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Season__BackingField = value;
        }
    }

    [Token(Token = "0x17001DB9")]
    public SeasonsSettings SeasonsSettings
    {
        [Token(Token = "0x600CC1A")]
        [Address(RVA = "0x80A5B0", Offset = "0x808FB0", VA = "0x18080A5B0", Slot = "216")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CC1A nativeRVA=0x80A5B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SeasonsSettings__BackingField;
        }
        [Token(Token = "0x600CC1B")]
        [Address(RVA = "0x80A5C0", Offset = "0x808FC0", VA = "0x18080A5C0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC1B token=0x600CC1B RVA=0x80A5C0"); }
    }

    [Token(Token = "0x17001DBA")]
    public WeatherNode Weather
    {
        [Token(Token = "0x600CC1C")]
        [Address(RVA = "0x80A620", Offset = "0x809020", VA = "0x18080A620", Slot = "296")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CC1C nativeRVA=0x80A620.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Weather__BackingField;
        }
        [Token(Token = "0x600CC1D")]
        [Address(RVA = "0x80A630", Offset = "0x809030", VA = "0x18080A630")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC1D token=0x600CC1D RVA=0x80A630"); }
    }

    [Token(Token = "0x17001DBB")]
    public string LocationTime
    {
        [Token(Token = "0x600CC1E")]
        [Address(RVA = "0x80A690", Offset = "0x809090", VA = "0x18080A690", Slot = "218")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CC1E nativeRVA=0x80A690.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LocationTime__BackingField;
        }
        [Token(Token = "0x600CC1F")]
        [Address(RVA = "0x80A6A0", Offset = "0x8090A0", VA = "0x18080A6A0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC1F token=0x600CC1F RVA=0x80A6A0"); }
    }

    [Token(Token = "0x17001DBC")]
    public float Acceleration
    {
        [Token(Token = "0x600CC20")]
        [Address(RVA = "0xAC59F0", Offset = "0xAC43F0", VA = "0x180AC59F0", Slot = "219")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CC20 nativeRVA=0xAC59F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Acceleration__BackingField;
        }
        [Token(Token = "0x600CC21")]
        [Address(RVA = "0xAC5A00", Offset = "0xAC4400", VA = "0x180AC5A00")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600CC21 nativeRVA=0xAC5A00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Acceleration__BackingField = value;
        }
    }

    [Token(Token = "0x17001DBD")]
    public RagFair RagFair
    {
        [Token(Token = "0x600CC22")]
        [Address(RVA = "0x80A770", Offset = "0x809170", VA = "0x18080A770", Slot = "193")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CC22 nativeRVA=0x80A770.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RagFair__BackingField;
        }
    }

    [Token(Token = "0x17001DBE")]
    public WeaponBuildsStorage WeaponBuildsStorage
    {
        [Token(Token = "0x600CC23")]
        [Address(RVA = "0x80A7E0", Offset = "0x8091E0", VA = "0x18080A7E0", Slot = "194")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CC23 nativeRVA=0x80A7E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.WeaponBuildsStorage__BackingField;
        }
        [Token(Token = "0x600CC24")]
        [Address(RVA = "0x80A7F0", Offset = "0x8091F0", VA = "0x18080A7F0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC24 token=0x600CC24 RVA=0x80A7F0"); }
    }

    [Token(Token = "0x17001DBF")]
    public EquipmentBuildsStorage EquipmentBuildsStorage
    {
        [Token(Token = "0x600CC25")]
        [Address(RVA = "0x80A850", Offset = "0x809250", VA = "0x18080A850", Slot = "195")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CC25 nativeRVA=0x80A850.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.EquipmentBuildsStorage__BackingField;
        }
        [Token(Token = "0x600CC26")]
        [Address(RVA = "0x80A860", Offset = "0x809260", VA = "0x18080A860")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC26 token=0x600CC26 RVA=0x80A860"); }
    }

    [Token(Token = "0x17001DC0")]
    public MagBuildsStorage MagBuildsStorage
    {
        [Token(Token = "0x600CC27")]
        [Address(RVA = "0x80A8C0", Offset = "0x8092C0", VA = "0x18080A8C0", Slot = "196")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CC27 nativeRVA=0x80A8C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.MagBuildsStorage__BackingField;
        }
        [Token(Token = "0x600CC28")]
        [Address(RVA = "0x80A8D0", Offset = "0x8092D0", VA = "0x18080A8D0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC28 token=0x600CC28 RVA=0x80A8D0"); }
    }

    [Token(Token = "0x17001DC1")]
    public bool IsLobbyConnectionEstablished
    {
        [Token(Token = "0x600CC29")]
        [Address(RVA = "0xAC5A10", Offset = "0xAC4410", VA = "0x180AC5A10", Slot = "324")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC29 token=0x600CC29 RVA=0xAC5A10"); }
    }

    [Token(Token = "0x17001DC2")]
    public DateTime GetCurrentLocationTime
    {
        [Token(Token = "0x600CC2D")]
        [Address(RVA = "0xAC5CC0", Offset = "0xAC46C0", VA = "0x180AC5CC0", Slot = "295")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC2D token=0x600CC2D RVA=0xAC5CC0"); }
    }

    [Token(Token = "0x17001DC3")]
    public SeasonRanksDataStorage SeasonRankDataStorage
    {
        [Token(Token = "0x600CC55")]
        [Address(RVA = "0x80A9A0", Offset = "0x8093A0", VA = "0x18080A9A0", Slot = "287")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600CC55 nativeRVA=0x80A9A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.SeasonRankDataStorage__BackingField;
        }
    }

    [Token(Token = "0x1400025C")]
    public event Action<WsPushNotificationMessage> OnLobbyPushNotificationReceived
    {
        [Token(Token = "0x600CC2A")]
        [Address(RVA = "0xAC5A40", Offset = "0xAC4440", VA = "0x180AC5A40", Slot = "322")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC2A token=0x600CC2A RVA=0xAC5A40"); }
        [Token(Token = "0x600CC2B")]
        [Address(RVA = "0xAC5B60", Offset = "0xAC4560", VA = "0x180AC5B60", Slot = "323")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC2B token=0x600CC2B RVA=0xAC5B60"); }
    }

    [Token(Token = "0x600CC2C")]
    [Address(RVA = "0xAC5C80", Offset = "0xAC4680", VA = "0x180AC5C80")]
    private void HandleLobbyPushNotificationReceived(WsPushNotificationMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC2C token=0x600CC2C RVA=0xAC5C80");
    }

    [Token(Token = "0x600CC2E")]
    [Address(RVA = "0xAC5E50", Offset = "0xAC4850", VA = "0x180AC5E50")]
    internal EftClientBackendSession(
        HTTPTransportManager httpTransport,
        WsTransportManager wsTransport,
        BackendUrls backendUrls,
        LoginDataResponse loginData,
        BackendCache cache,
        GameModeDescriptor gameModeDescriptor
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC2E token=0x600CC2E RVA=0xAC5E50");
    }

    [Token(Token = "0x600CC2F")]
    [Address(RVA = "0xAC68F0", Offset = "0xAC52F0", VA = "0x180AC68F0", Slot = "186")]
    public string GetPhpSessionId()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC2F token=0x600CC2F RVA=0xAC68F0");
    }

    [Token(Token = "0x600CC30")]
    private Task<T> RunProfileRequestLocked<T>(Func<Task<T>> request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC30 token=0x600CC30 RVA=unavailable");
    }

    [Token(Token = "0x600CC31")]
    private Task<T> RunProfileRequestLocked<T>(EProfileRequestPriority priority, Func<Task<T>> request)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC31 token=0x600CC31 RVA=unavailable");
    }

    [Token(Token = "0x600CC32")]
    [Address(RVA = "0xAC6970", Offset = "0xAC5370", VA = "0x180AC6970")]
    private Queue<Action> GetProfileRequestQueue(EProfileRequestPriority priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC32 token=0x600CC32 RVA=0xAC6970");
    }

    [Token(Token = "0x600CC33")]
    [AsyncStateMachine(typeof(_003CExecuteProfileRequest_003Ed__76<>))]
    private Task ExecuteProfileRequest<T>(Func<Task<T>> request, TaskCompletionSource<T> completionSource)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC33 token=0x600CC33 RVA=unavailable");
    }

    [Token(Token = "0x600CC34")]
    [Address(RVA = "0xAC6990", Offset = "0xAC5390", VA = "0x180AC6990")]
    private void ScheduleNextProfileRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC34 token=0x600CC34 RVA=0xAC6990");
    }

    [Token(Token = "0x600CC35")]
    public Task<T> LoadProfiles<T>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC35 token=0x600CC35 RVA=unavailable");
    }

    [Token(Token = "0x600CC36")]
    private Task<T> LoadProfiles<T>(EProfileRequestPriority priority)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC36 token=0x600CC36 RVA=unavailable");
    }

    [Token(Token = "0x600CC37")]
    [Address(RVA = "0xAC6BF0", Offset = "0xAC55F0", VA = "0x180AC6BF0", Slot = "190")]
    [AsyncStateMachine(typeof(_003CGetProfiles_003Ed__80))]
    public Task GetProfiles([Optional] CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC37 token=0x600CC37 RVA=0xAC6BF0");
    }

    [Token(Token = "0x600CC38")]
    [Address(RVA = "0xAC6DF0", Offset = "0xAC57F0", VA = "0x180AC6DF0", Slot = "276")]
    public void SetProfiles(ProfileDescriptor[] profilesData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC38 token=0x600CC38 RVA=0xAC6DF0");
    }

    [Token(Token = "0x600CC39")]
    [Address(RVA = "0xAC74C0", Offset = "0xAC5EC0", VA = "0x180AC74C0", Slot = "269")]
    [AsyncStateMachine(typeof(_003CGetFinals_003Ed__82))]
    public Task GetFinals()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC39 token=0x600CC39 RVA=0xAC74C0");
    }

    [Token(Token = "0x600CC3A")]
    [Address(RVA = "0xAC7670", Offset = "0xAC6070", VA = "0x180AC7670", Slot = "270")]
    [AsyncStateMachine(typeof(_003CGetFinalLocalization_003Ed__83))]
    public Task GetFinalLocalization(string endingId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC3A token=0x600CC3A RVA=0xAC7670");
    }

    [Token(Token = "0x600CC3B")]
    [Address(RVA = "0xAC7870", Offset = "0xAC6270", VA = "0x180AC7870", Slot = "47")]
    protected override void OnProfileRecoveryPrepared()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC3B token=0x600CC3B RVA=0xAC7870");
    }

    [Token(Token = "0x600CC3C")]
    [Address(RVA = "0xAC7890", Offset = "0xAC6290", VA = "0x180AC7890")]
    private void UpdateTraders()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC3C token=0x600CC3C RVA=0xAC7890");
    }

    [Token(Token = "0x600CC3D")]
    [Address(RVA = "0xAC7E00", Offset = "0xAC6800", VA = "0x180AC7E00")]
    private void UpdateRepairs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC3D token=0x600CC3D RVA=0xAC7E00");
    }

    [Token(Token = "0x600CC3E")]
    [Address(RVA = "0xAC7ED0", Offset = "0xAC68D0", VA = "0x180AC7ED0", Slot = "191")]
    public bool OfferAlreadyReported(long offerId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC3E token=0x600CC3E RVA=0xAC7ED0");
    }

    [Token(Token = "0x600CC3F")]
    [Address(RVA = "0xAC7F30", Offset = "0xAC6930", VA = "0x180AC7F30", Slot = "198")]
    public void RagfairAddOffer(bool sellInOnePiece, string[] items, BarterTemplate[] requirements, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC3F token=0x600CC3F RVA=0xAC7F30");
    }

    [Token(Token = "0x600CC40")]
    [Address(RVA = "0xAC80D0", Offset = "0xAC6AD0", VA = "0x180AC80D0", Slot = "199")]
    public void RagfairRemoveOffer(string offerId, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC40 token=0x600CC40 RVA=0xAC80D0");
    }

    [Token(Token = "0x600CC41")]
    [Address(RVA = "0xAC8210", Offset = "0xAC6C10", VA = "0x180AC8210", Slot = "200")]
    public void RagfairRenewOffer(string offerId, bool priority, int renewalTime, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC41 token=0x600CC41 RVA=0xAC8210");
    }

    [Token(Token = "0x600CC42")]
    [Address(RVA = "0xAC8370", Offset = "0xAC6D70", VA = "0x180AC8370", Slot = "201")]
    public Task<IResult> RagfairPurchaseOffers(CommoditiesToPurchase commodities)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC42 token=0x600CC42 RVA=0xAC8370");
    }

    [Token(Token = "0x600CC43")]
    [Address(RVA = "0xAC86C0", Offset = "0xAC70C0", VA = "0x180AC86C0", Slot = "202")]
    public void RagfairGetPrices(Callback<Dictionary<string, float>> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC43 token=0x600CC43 RVA=0xAC86C0");
    }

    [Token(Token = "0x600CC44")]
    [Address(RVA = "0xAC88B0", Offset = "0xAC72B0", VA = "0x180AC88B0", Slot = "204")]
    public Task<Result<CaptchaData>> GetCaptcha()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC44 token=0x600CC44 RVA=0xAC88B0");
    }

    [Token(Token = "0x600CC45")]
    [Address(RVA = "0xAC8D80", Offset = "0xAC7780", VA = "0x180AC8D80", Slot = "205")]
    public Task<Result<CaptchaValidation>> ValidateCaptcha(IEnumerable<string> items, string captchaType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC45 token=0x600CC45 RVA=0xAC8D80");
    }

    [Token(Token = "0x600CC46")]
    [Address(RVA = "0xAC9260", Offset = "0xAC7C60", VA = "0x180AC9260", Slot = "203")]
    public void RagfairReportOffer(long offerId, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC46 token=0x600CC46 RVA=0xAC9260");
    }

    [Token(Token = "0x600CC47")]
    [Address(RVA = "0xAC9440", Offset = "0xAC7E40", VA = "0x180AC9440", Slot = "206")]
    public Task<Result<OffersList>> GetOffers(
        int page,
        int limit,
        int sortType,
        bool direction,
        int currency,
        int priceFrom,
        int priceTo,
        int quantityFrom,
        int quantityTo,
        int conditionFrom,
        int conditionTo,
        bool oneHourExpiration,
        bool removeBartering,
        int offerOwnerType,
        bool onlyFunctional,
        string handbookId,
        string linkedSearchId,
        string neededSearchId,
        Dictionary<string, int> buildItems,
        int buildCount,
        bool updateOfferCount
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC47 token=0x600CC47 RVA=0xAC9440");
    }

    [Token(Token = "0x600CC48")]
    [Address(RVA = "0xAC9A00", Offset = "0xAC8400", VA = "0x180AC9A00", Slot = "207")]
    public void GetMarketPrices(string templateId, Callback<ItemMarketPrices> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC48 token=0x600CC48 RVA=0xAC9A00");
    }

    [Token(Token = "0x600CC49")]
    [Address(RVA = "0xAC9CE0", Offset = "0xAC86E0", VA = "0x180AC9CE0", Slot = "208")]
    public void FindById(long id, Callback<Offer> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC49 token=0x600CC49 RVA=0xAC9CE0");
    }

    [Token(Token = "0x600CC4A")]
    [Address(RVA = "0xAC9F80", Offset = "0xAC8980", VA = "0x180AC9F80", Slot = "294")]
    public Task<IResult> RepairItemsByRepairKit(RepairItem[] repairKitsInfo, string targetItemId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC4A token=0x600CC4A RVA=0xAC9F80");
    }

    [Token(Token = "0x600CC4B")]
    [Address(RVA = "0xACA1D0", Offset = "0xAC8BD0", VA = "0x180ACA1D0", Slot = "138")]
    public override Task<bool> RedeemProfileRewards(ChatMessageProfileEvent[] rewards)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC4B token=0x600CC4B RVA=0xACA1D0");
    }

    [Token(Token = "0x600CC4C")]
    [Address(RVA = "0xACA440", Offset = "0xAC8E40", VA = "0x180ACA440", Slot = "189")]
    public Task<SelectProfileResponse> SetMainProfile(Profile profile, [Optional] CancellationToken cancellationToken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC4C token=0x600CC4C RVA=0xACA440");
    }

    [Token(Token = "0x600CC4D")]
    public Task<T> LoadGlobalConfig<T>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC4D token=0x600CC4D RVA=unavailable");
    }

    [Token(Token = "0x600CC4E")]
    public override Task<T> GetGlobalConfig<T>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC4E token=0x600CC4E RVA=unavailable");
    }

    [Token(Token = "0x600CC4F")]
    public Task<T> GetTraderSettings<T>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC4F token=0x600CC4F RVA=unavailable");
    }

    [Token(Token = "0x600CC50")]
    public Task<T> GetPrestigeSettings<T>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC50 token=0x600CC50 RVA=unavailable");
    }

    [Token(Token = "0x600CC51")]
    public Task<T> GetMainQuestSettings<T>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC51 token=0x600CC51 RVA=unavailable");
    }

    [Token(Token = "0x600CC52")]
    public Task<T> GetQuestNoteTemplate<T>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC52 token=0x600CC52 RVA=unavailable");
    }

    [Token(Token = "0x600CC53")]
    public Task<T> GetProfileVariables<T>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC53 token=0x600CC53 RVA=unavailable");
    }

    [Token(Token = "0x600CC54")]
    public Task<T> GetSeasonalPerks<T>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC54 token=0x600CC54 RVA=unavailable");
    }

    [Token(Token = "0x600CC56")]
    [Address(RVA = "0xACAA70", Offset = "0xAC9470", VA = "0x180ACAA70", Slot = "288")]
    public Task<SeasonsRankInfo[]> GetSeasonalLeaguesRanks()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC56 token=0x600CC56 RVA=0xACAA70");
    }

    [Token(Token = "0x600CC57")]
    [Address(RVA = "0xACAF60", Offset = "0xAC9960", VA = "0x180ACAF60", Slot = "289")]
    [AsyncStateMachine(typeof(_003CGetSeasonalLeaguesState_003Ed__114))]
    public Task<SeasonsRanksPlayerState> GetSeasonalLeaguesState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC57 token=0x600CC57 RVA=0xACAF60");
    }

    [Token(Token = "0x600CC58")]
    [Address(RVA = "0xACB0E0", Offset = "0xAC9AE0", VA = "0x180ACB0E0", Slot = "290")]
    [AsyncStateMachine(typeof(_003CGetSeasonalLeaderboardInfo_003Ed__115))]
    public Task<SeasonsLeaderboardInfo> GetSeasonalLeaderboardInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC58 token=0x600CC58 RVA=0xACB0E0");
    }

    [Token(Token = "0x600CC59")]
    [Address(RVA = "0xACB260", Offset = "0xAC9C60", VA = "0x180ACB260", Slot = "291")]
    [AsyncStateMachine(typeof(_003CConfirmSeasonalLeaguesRankEnd_003Ed__116))]
    public Task<IResult> ConfirmSeasonalLeaguesRankEnd()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC59 token=0x600CC59 RVA=0xACB260");
    }

    [Token(Token = "0x600CC5A")]
    [Address(RVA = "0xACB3E0", Offset = "0xAC9DE0", VA = "0x180ACB3E0", Slot = "292")]
    public Task<IResult> ClaimSeasonalLeaguesRankReward()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC5A token=0x600CC5A RVA=0xACB3E0");
    }

    [Token(Token = "0x600CC5B")]
    [Address(RVA = "0xACB570", Offset = "0xAC9F70", VA = "0x180ACB570", Slot = "266")]
    public Task<ActiveSeasonResponse> GetSeasonalRewards()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC5B token=0x600CC5B RVA=0xACB570");
    }

    [Token(Token = "0x600CC5C")]
    [Address(RVA = "0xACB750", Offset = "0xACA150", VA = "0x180ACB750", Slot = "267")]
    public Task<GlobalConfiguration.BattlePassConfig> GetBattlePassData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC5C token=0x600CC5C RVA=0xACB750");
    }

    [Token(Token = "0x600CC5D")]
    [Address(RVA = "0xACB930", Offset = "0xACA330", VA = "0x180ACB930", Slot = "274")]
    [AsyncStateMachine(typeof(_003CDownloadQuestTraderDialog_003Ed__120))]
    public Task<Result<TraderDialogTemplate>> DownloadQuestTraderDialog(MongoID dialogId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC5D token=0x600CC5D RVA=0xACB930");
    }

    [Token(Token = "0x600CC5E")]
    [Address(RVA = "0xACBB30", Offset = "0xACA530", VA = "0x180ACBB30", Slot = "212")]
    [AsyncStateMachine(typeof(_003CGetLevelSettings_003Ed__121))]
    public Task<LocationSettings> GetLevelSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC5E token=0x600CC5E RVA=0xACBB30");
    }

    [Token(Token = "0x600CC5F")]
    [Address(RVA = "0xACBCB0", Offset = "0xACA6B0", VA = "0x180ACBCB0", Slot = "213")]
    [AsyncStateMachine(typeof(_003CWeatherRequest_003Ed__122))]
    public Task<WeatherResponse> WeatherRequest()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC5F token=0x600CC5F RVA=0xACBCB0");
    }

    [Token(Token = "0x600CC60")]
    [Address(RVA = "0xACBE30", Offset = "0xACA830", VA = "0x180ACBE30", Slot = "214")]
    public Task<LocationWeatherTime> GetWeatherAndTime()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC60 token=0x600CC60 RVA=0xACBE30");
    }

    [Token(Token = "0x600CC61")]
    [Address(RVA = "0xACC230", Offset = "0xACAC30", VA = "0x180ACC230", Slot = "447")]
    private Task<List<QuestTemplate>> EFT_002EIQuestSession_002ERequestQuestsTemplates(bool withCompleted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC61 token=0x600CC61 RVA=0xACC230");
    }

    [Token(Token = "0x600CC62")]
    [Address(RVA = "0xACC370", Offset = "0xACAD70", VA = "0x180ACC370", Slot = "448")]
    [AsyncStateMachine(typeof(_003CEFT_002DIQuestSession_002DRequestQuestChains_003Ed__125))]
    private Task<Dictionary<string, string[]>> EFT_002EIQuestSession_002ERequestQuestChains()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC62 token=0x600CC62 RVA=0xACC370");
    }

    [Token(Token = "0x600CC63")]
    [Address(RVA = "0xACC4F0", Offset = "0xACAEF0", VA = "0x180ACC4F0", Slot = "449")]
    private Task<RepeatableQuestsRange[]> EFT_002EIQuestSession_002EGetDailyQuests()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC63 token=0x600CC63 RVA=0xACC4F0");
    }

    [Token(Token = "0x600CC64")]
    [Address(RVA = "0xACC5B0", Offset = "0xACAFB0", VA = "0x180ACC5B0", Slot = "450")]
    private Task<IResult> EFT_002EIQuestSession_002EQuestChange(string qid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC64 token=0x600CC64 RVA=0xACC5B0");
    }

    [Token(Token = "0x600CC65")]
    [Address(RVA = "0xACC700", Offset = "0xACB100", VA = "0x180ACC700", Slot = "451")]
    private Task<IResult> EFT_002EIQuestSession_002EQuestAccept(string qid, bool isRepeatable)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC65 token=0x600CC65 RVA=0xACC700");
    }

    [Token(Token = "0x600CC66")]
    [Address(RVA = "0xACC830", Offset = "0xACB230", VA = "0x180ACC830", Slot = "452")]
    private Task<IResult> EFT_002EIQuestSession_002EAchievementComplete(string qid, bool removeExcessItems)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC66 token=0x600CC66 RVA=0xACC830");
    }

    [Token(Token = "0x600CC67")]
    [Address(RVA = "0xACCA30", Offset = "0xACB430", VA = "0x180ACCA30", Slot = "456")]
    private Task<IResult> EFT_002EIQuestSession_002EQuestFail(string qid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC67 token=0x600CC67 RVA=0xACCA30");
    }

    [Token(Token = "0x600CC68")]
    [Address(RVA = "0xACCB80", Offset = "0xACB580", VA = "0x180ACCB80", Slot = "83")]
    public override string GetSessionId(bool isPet)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC68 token=0x600CC68 RVA=0xACCB80");
    }

    [Token(Token = "0x600CC69")]
    [Address(RVA = "0xACCBF0", Offset = "0xACB5F0", VA = "0x180ACCBF0", Slot = "84")]
    public override Profile GetProfileBySide(ESideType side)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC69 token=0x600CC69 RVA=0xACCBF0");
    }

    [Token(Token = "0x600CC6A")]
    [Address(RVA = "0xACCC70", Offset = "0xACB670", VA = "0x180ACCC70", Slot = "173")]
    [AsyncStateMachine(typeof(_003CRequestBuilds_003Ed__133))]
    public override Task<IResult> RequestBuilds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC6A token=0x600CC6A RVA=0xACCC70");
    }

    [Token(Token = "0x600CC6B")]
    [Address(RVA = "0xACCDF0", Offset = "0xACB7F0", VA = "0x180ACCDF0", Slot = "174")]
    [AsyncStateMachine(typeof(_003CSaveMagBuild_003Ed__134))]
    public override Task<IResult> SaveMagBuild(MagPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC6B token=0x600CC6B RVA=0xACCDF0");
    }

    [Token(Token = "0x600CC6C")]
    [Address(RVA = "0xACCFD0", Offset = "0xACB9D0", VA = "0x180ACCFD0", Slot = "175")]
    [AsyncStateMachine(typeof(_003CSaveWeaponBuild_003Ed__135))]
    public override Task<IResult> SaveWeaponBuild(MongoID id, string name, string root, FlatItem[] items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC6C token=0x600CC6C RVA=0xACCFD0");
    }

    [Token(Token = "0x600CC6D")]
    [Address(RVA = "0xACD2E0", Offset = "0xACBCE0", VA = "0x180ACD2E0", Slot = "176")]
    [AsyncStateMachine(typeof(_003CSaveEquipmentBuild_003Ed__136))]
    public override Task<IResult> SaveEquipmentBuild(MongoID id, string name, string root, FlatItem[] items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC6D token=0x600CC6D RVA=0xACD2E0");
    }

    [Token(Token = "0x600CC6E")]
    [Address(RVA = "0xACD5F0", Offset = "0xACBFF0", VA = "0x180ACD5F0", Slot = "177")]
    [AsyncStateMachine(typeof(_003CRemoveBuild_003Ed__137))]
    public override Task<IResult> RemoveBuild(MongoID id)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC6E token=0x600CC6E RVA=0xACD5F0");
    }

    [Token(Token = "0x600CC6F")]
    [Address(RVA = "0xACD7F0", Offset = "0xACC1F0", VA = "0x180ACD7F0", Slot = "220")]
    public Task<IResult> FinishScavSession()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC6F token=0x600CC6F RVA=0xACD7F0");
    }

    [Token(Token = "0x600CC70")]
    [Address(RVA = "0xACDB70", Offset = "0xACC570", VA = "0x180ACDB70", Slot = "192")]
    public void CheckLoginQueue(Callback<ClientQueueCallback> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC70 token=0x600CC70 RVA=0xACDB70");
    }

    [Token(Token = "0x600CC71")]
    [Address(RVA = "0xACDCA0", Offset = "0xACC6A0", VA = "0x180ACDCA0")]
    [IteratorStateMachine(typeof(_003CCo_CheckQueue_003Ed__140))]
    private IEnumerator Co_CheckQueue(Callback<ClientQueueCallback> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC71 token=0x600CC71 RVA=0xACDCA0");
    }

    [Token(Token = "0x600CC72")]
    [Address(RVA = "0xACDDA0", Offset = "0xACC7A0", VA = "0x180ACDDA0", Slot = "221")]
    public void RefreshPings(int sendPingResultInterval, int pingServersInterval, [Optional] Callback<GameServerPing[]> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC72 token=0x600CC72 RVA=0xACDDA0");
    }

    [Token(Token = "0x600CC73")]
    [Address(RVA = "0xACE2A0", Offset = "0xACCCA0", VA = "0x180ACE2A0")]
    [IteratorStateMachine(typeof(_003CPing_003Ed__142))]
    private IEnumerator Ping(int sendPingResultInterval, int pingServersInterval, Callback<GameServerPing[]> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC73 token=0x600CC73 RVA=0xACE2A0");
    }

    [Token(Token = "0x600CC74")]
    [Address(RVA = "0xACE3D0", Offset = "0xACCDD0", VA = "0x180ACE3D0")]
    [IteratorStateMachine(typeof(_003CPingCoroutine_003Ed__143))]
    private IEnumerator PingCoroutine(int sendPingResultInterval, int pingServersInterval)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC74 token=0x600CC74 RVA=0xACE3D0");
    }

    [Token(Token = "0x600CC75")]
    [Address(RVA = "0xACE490", Offset = "0xACCE90", VA = "0x180ACE490")]
    [IteratorStateMachine(typeof(_003CUpdatePings_003Ed__144))]
    private IEnumerator UpdatePings(GameServerPing server, int timeout, int sendPingResultInterval)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC75 token=0x600CC75 RVA=0xACE490");
    }

    [Token(Token = "0x600CC76")]
    [Address(RVA = "0xACE5B0", Offset = "0xACCFB0", VA = "0x180ACE5B0")]
    [AsyncStateMachine(typeof(_003CResendPings_003Ed__145))]
    private Task ResendPings(int sendPingResultInterval)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC76 token=0x600CC76 RVA=0xACE5B0");
    }

    [Token(Token = "0x600CC77")]
    [Address(RVA = "0xACE780", Offset = "0xACD180", VA = "0x180ACE780", Slot = "222")]
    public AreaInfo[] GetHideoutAreasInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC77 token=0x600CC77 RVA=0xACE780");
    }

    [Token(Token = "0x600CC78")]
    [Address(RVA = "0xACE7B0", Offset = "0xACD1B0", VA = "0x180ACE7B0", Slot = "223")]
    [AsyncStateMachine(typeof(_003CGetAreaTemplatesUnparsed_003Ed__147))]
    public Task<UnparsedData> GetAreaTemplatesUnparsed()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC78 token=0x600CC78 RVA=0xACE7B0");
    }

    [Token(Token = "0x600CC79")]
    [Address(RVA = "0xACE930", Offset = "0xACD330", VA = "0x180ACE930", Slot = "224")]
    [AsyncStateMachine(typeof(_003CGetHideoutSettings_003Ed__148))]
    public Task<HideoutSettings> GetHideoutSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC79 token=0x600CC79 RVA=0xACE930");
    }

    [Token(Token = "0x600CC7A")]
    [Address(RVA = "0xACEAB0", Offset = "0xACD4B0", VA = "0x180ACEAB0", Slot = "225")]
    [AsyncStateMachine(typeof(_003CGetProductionRecipes_003Ed__149))]
    public Task<ProductionSchemesCollection> GetProductionRecipes()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC7A token=0x600CC7A RVA=0xACEAB0");
    }

    [Token(Token = "0x600CC7B")]
    [Address(RVA = "0xACEC30", Offset = "0xACD630", VA = "0x180ACEC30", Slot = "260")]
    [AsyncStateMachine(typeof(_003CGetHideoutCustomizationOffers_003Ed__150))]
    public Task<HideoutCustomizationOffersCollection> GetHideoutCustomizationOffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC7B token=0x600CC7B RVA=0xACEC30");
    }

    [Token(Token = "0x600CC7C")]
    [Address(RVA = "0xACEDB0", Offset = "0xACD7B0", VA = "0x180ACEDB0", Slot = "254")]
    [AsyncStateMachine(typeof(_003CGetAreasQte_003Ed__151))]
    public Task<QteData[]> GetAreasQte()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC7C token=0x600CC7C RVA=0xACEDB0");
    }

    [Token(Token = "0x600CC7D")]
    [Address(RVA = "0xACEF30", Offset = "0xACD930", VA = "0x180ACEF30", Slot = "247")]
    public int GetHideoutShootingRangeScore()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC7D token=0x600CC7D RVA=0xACEF30");
    }

    [Token(Token = "0x600CC7E")]
    [Address(RVA = "0xACF030", Offset = "0xACDA30", VA = "0x180ACF030", Slot = "248")]
    public void SetHideoutShootingRangeScore(int value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC7E token=0x600CC7E RVA=0xACF030");
    }

    [Token(Token = "0x600CC7F")]
    [Address(RVA = "0xACF1A0", Offset = "0xACDBA0", VA = "0x180ACF1A0", Slot = "228")]
    public void StartSingleProduction(string schemeId, IEnumerable<ItemToHandover> items, IEnumerable<ItemToHandover> tools)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC7F token=0x600CC7F RVA=0xACF1A0");
    }

    [Token(Token = "0x600CC80")]
    [Address(RVA = "0xACF460", Offset = "0xACDE60", VA = "0x180ACF460", Slot = "226")]
    public Task<IResult> HideoutProductionCancel(string recipeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC80 token=0x600CC80 RVA=0xACF460");
    }

    [Token(Token = "0x600CC81")]
    [Address(RVA = "0xACF6B0", Offset = "0xACE0B0", VA = "0x180ACF6B0", Slot = "227")]
    public Task<IResult> HideoutProductionReset(string recipeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC81 token=0x600CC81 RVA=0xACF6B0");
    }

    [Token(Token = "0x600CC82")]
    [Address(RVA = "0xACF880", Offset = "0xACE280", VA = "0x180ACF880", Slot = "229")]
    public Task<IResult> StartScavCaseProduction(string schemeId, IEnumerable<ItemToHandover> items, IEnumerable<ItemToHandover> tools)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC82 token=0x600CC82 RVA=0xACF880");
    }

    [Token(Token = "0x600CC83")]
    [Address(RVA = "0xACFA70", Offset = "0xACE470", VA = "0x180ACFA70", Slot = "230")]
    public void StartContinuousProduction(string schemeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC83 token=0x600CC83 RVA=0xACFA70");
    }

    [Token(Token = "0x600CC84")]
    [Address(RVA = "0xACFCB0", Offset = "0xACE6B0", VA = "0x180ACFCB0", Slot = "231")]
    public Task<IResult> StartCultistsProduction()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC84 token=0x600CC84 RVA=0xACFCB0");
    }

    [Token(Token = "0x600CC85")]
    [Address(RVA = "0xACFEB0", Offset = "0xACE8B0", VA = "0x180ACFEB0", Slot = "232")]
    public void FinishCultistsProduction(string schemeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC85 token=0x600CC85 RVA=0xACFEB0");
    }

    [Token(Token = "0x600CC86")]
    [Address(RVA = "0xAD00F0", Offset = "0xACEAF0", VA = "0x180AD00F0", Slot = "233")]
    public Task<IResult> UpgradeZone(int areaType, IEnumerable<HideoutItemReference> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC86 token=0x600CC86 RVA=0xAD00F0");
    }

    [Token(Token = "0x600CC87")]
    [Address(RVA = "0xAD02D0", Offset = "0xACECD0", VA = "0x180AD02D0", Slot = "234")]
    public Task<IResult> CompleteUpgradeZone(int areaType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC87 token=0x600CC87 RVA=0xAD02D0");
    }

    [Token(Token = "0x600CC88")]
    [Address(RVA = "0xAD04E0", Offset = "0xACEEE0", VA = "0x180AD04E0", Slot = "235")]
    public Dictionary<string, ImprovementData> GetHideoutImprovements()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC88 token=0x600CC88 RVA=0xAD04E0");
    }

    [Token(Token = "0x600CC89")]
    [Address(RVA = "0xAD0510", Offset = "0xACEF10", VA = "0x180AD0510", Slot = "236")]
    public void StartImprovement(string id, EAreaType areaType, IEnumerable<ItemToHandover> items)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC89 token=0x600CC89 RVA=0xAD0510");
    }

    [Token(Token = "0x600CC8A")]
    [Address(RVA = "0xAD08C0", Offset = "0xACF2C0", VA = "0x180AD08C0", Slot = "237")]
    public void PutItemsInAreaSlots(EAreaType areaType, Dictionary<int, HideoutItemReference> items, Callback onComplete)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC8A token=0x600CC8A RVA=0xAD08C0");
    }

    [Token(Token = "0x600CC8B")]
    [Address(RVA = "0xAD0AC0", Offset = "0xACF4C0", VA = "0x180AD0AC0", Slot = "238")]
    public void ToggleArea(EAreaType areaType, bool enabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC8B token=0x600CC8B RVA=0xAD0AC0");
    }

    [Token(Token = "0x600CC8C")]
    [Address(RVA = "0xAD0D60", Offset = "0xACF760", VA = "0x180AD0D60", Slot = "239")]
    public Task<IResult> TakeHideoutProduction(string recipeId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC8C token=0x600CC8C RVA=0xAD0D60");
    }

    [Token(Token = "0x600CC8D")]
    [Address(RVA = "0xAD0FB0", Offset = "0xACF9B0", VA = "0x180AD0FB0", Slot = "240")]
    public void TakeItemsFromAreaSlots(EAreaType areaType, int[] slots, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC8D token=0x600CC8D RVA=0xAD0FB0");
    }

    [Token(Token = "0x600CC8E")]
    [Address(RVA = "0xAD10E0", Offset = "0xACFAE0", VA = "0x180AD10E0", Slot = "241")]
    public Task<IResult> TakeItemsFromAreaSlotsAsync(EAreaType areaType, int[] slots)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC8E token=0x600CC8E RVA=0xAD10E0");
    }

    [Token(Token = "0x600CC8F")]
    [Address(RVA = "0xAD1330", Offset = "0xACFD30", VA = "0x180AD1330", Slot = "242")]
    public void RestoreHealth(HealthTreatmentData treatmentData, List<ItemToHandover> cost, string traderId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC8F token=0x600CC8F RVA=0xAD1330");
    }

    [Token(Token = "0x600CC90")]
    [Address(RVA = "0xAD16D0", Offset = "0xAD00D0", VA = "0x180AD16D0", Slot = "243")]
    [AsyncStateMachine(typeof(_003CCheckVersion_003Ed__171))]
    public Task<CheckVersionData> CheckVersion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC90 token=0x600CC90 RVA=0xAD16D0");
    }

    [Token(Token = "0x600CC91")]
    [Address(RVA = "0xAD1850", Offset = "0xAD0250", VA = "0x180AD1850", Slot = "297")]
    public Task<IResult> SendRaidSettings(RaidSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC91 token=0x600CC91 RVA=0xAD1850");
    }

    [Token(Token = "0x600CC92")]
    [Address(RVA = "0xAD1CD0", Offset = "0xAD06D0", VA = "0x180AD1CD0", Slot = "303")]
    public void GetGroupStatus(Callback<MatchmakerGroupStatus<RaidSettings>> callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC92 token=0x600CC92 RVA=0xAD1CD0");
    }

    [Token(Token = "0x600CC93")]
    [Address(RVA = "0xAD1F80", Offset = "0xAD0980", VA = "0x180AD1F80", Slot = "253")]
    public Task<RaidSettings> ReceiveCoopRaidSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC93 token=0x600CC93 RVA=0xAD1F80");
    }

    [Token(Token = "0x600CC94")]
    [Address(RVA = "0xAD2160", Offset = "0xAD0B60", VA = "0x180AD2160", Slot = "244")]
    [AsyncStateMachine(typeof(_003CLocalRaidStarted_003Ed__175))]
    public Task<LocalSettings> LocalRaidStarted(LocalRaidSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC94 token=0x600CC94 RVA=0xAD2160");
    }

    [Token(Token = "0x600CC95")]
    [Address(RVA = "0xAD2340", Offset = "0xAD0D40", VA = "0x180AD2340", Slot = "245")]
    [AsyncStateMachine(typeof(_003CLocalRaidEnded_003Ed__176))]
    public Task LocalRaidEnded(
        LocalRaidSettings settings,
        SessionResult results,
        FlatItem[] lostInsuredItems,
        Dictionary<string, FlatItem[]> transferItems
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC95 token=0x600CC95 RVA=0xAD2340");
    }

    [Token(Token = "0x600CC96")]
    [Address(RVA = "0xAD2670", Offset = "0xAD1070", VA = "0x180AD2670", Slot = "249")]
    public void ConfigureLobbyRelatedParameters(ClientSettingsConfig config)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC96 token=0x600CC96 RVA=0xAD2670");
    }

    [Token(Token = "0x600CC97")]
    [Address(RVA = "0xAD27B0", Offset = "0xAD11B0", VA = "0x180AD27B0", Slot = "250")]
    [AsyncStateMachine(typeof(_003CIssueWSToken_003Ed__178))]
    public Task<IssueTokenResponse> IssueWSToken()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC97 token=0x600CC97 RVA=0xAD27B0");
    }

    [Token(Token = "0x600CC98")]
    [Address(RVA = "0xAD2930", Offset = "0xAD1330", VA = "0x180AD2930", Slot = "251")]
    public Task EstablishWSConnection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC98 token=0x600CC98 RVA=0xAD2930");
    }

    [Token(Token = "0x600CC99")]
    [Address(RVA = "0xAD2C20", Offset = "0xAD1620", VA = "0x180AD2C20")]
    [AsyncStateMachine(typeof(_003CEstablishWSConnectionAsync_003Ed__180))]
    private Task EstablishWSConnectionAsync()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC99 token=0x600CC99 RVA=0xAD2C20");
    }

    [Token(Token = "0x600CC9A")]
    [Address(RVA = "0xAD2DD0", Offset = "0xAD17D0", VA = "0x180AD2DD0")]
    [AsyncStateMachine(typeof(_003CEstablishWSConnectionInternal_003Ed__181))]
    private Task EstablishWSConnectionInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC9A token=0x600CC9A RVA=0xAD2DD0");
    }

    [Token(Token = "0x600CC9B")]
    [Address(RVA = "0xAD2F80", Offset = "0xAD1980", VA = "0x180AD2F80")]
    private bool IsTokenExpired(string token)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC9B token=0x600CC9B RVA=0xAD2F80");
    }

    [Token(Token = "0x600CC9C")]
    [Address(RVA = "0xAD3480", Offset = "0xAD1E80", VA = "0x180AD3480", Slot = "252")]
    [AsyncStateMachine(typeof(_003CGetValidWSToken_003Ed__183))]
    public Task<string> GetValidWSToken()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC9C token=0x600CC9C RVA=0xAD3480");
    }

    [Token(Token = "0x600CC9D")]
    [Address(RVA = "0xAD3610", Offset = "0xAD2010", VA = "0x180AD3610")]
    private static string GetResponseHeader(Dictionary<string, string> headers, string headerName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC9D token=0x600CC9D RVA=0xAD3610");
    }

    [Token(Token = "0x600CC9E")]
    [Address(RVA = "0xAD3880", Offset = "0xAD2280", VA = "0x180AD3880", Slot = "255")]
    public void WorkoutEnded(IEnumerable<bool> results, string id, string aid, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC9E token=0x600CC9E RVA=0xAD3880");
    }

    [Token(Token = "0x600CC9F")]
    [Address(RVA = "0xAD3AF0", Offset = "0xAD24F0", VA = "0x180AD3AF0", Slot = "453")]
    [AsyncStateMachine(typeof(_003CEFT_002DIQuestSession_002DRequestAchievementsTemplates_003Ed__186))]
    private Task<IEnumerable<AchievementTemplate>> EFT_002EIQuestSession_002ERequestAchievementsTemplates(bool withCompleted)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CC9F token=0x600CC9F RVA=0xAD3AF0");
    }

    [Token(Token = "0x600CCA0")]
    [Address(RVA = "0xAD3C80", Offset = "0xAD2680", VA = "0x180AD3C80", Slot = "454")]
    [AsyncStateMachine(typeof(_003CEFT_002DIQuestSession_002DRequestAchievementsGlobalProgress_003Ed__187))]
    private Task<Dictionary<MongoID, float>> EFT_002EIQuestSession_002ERequestAchievementsGlobalProgress()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCA0 token=0x600CCA0 RVA=0xAD3C80");
    }

    [Token(Token = "0x600CCA1")]
    [Address(RVA = "0xAD3E00", Offset = "0xAD2800", VA = "0x180AD3E00", Slot = "455")]
    [AsyncStateMachine(typeof(_003CEFT_002DIQuestSession_002DGetQuestsByCompletableItem_003Ed__188))]
    private Task<List<QuestTemplate>> EFT_002EIQuestSession_002EGetQuestsByCompletableItem(MongoID completableItemTemplateId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCA1 token=0x600CCA1 RVA=0xAD3E00");
    }

    [Token(Token = "0x600CCA2")]
    [Address(RVA = "0xAD4000", Offset = "0xAD2A00", VA = "0x180AD4000", Slot = "257")]
    [AsyncStateMachine(typeof(_003CRequestSurvey_003Ed__189))]
    public Task<SurveyData> RequestSurvey()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCA2 token=0x600CCA2 RVA=0xAD4000");
    }

    [Token(Token = "0x600CCA3")]
    [Address(RVA = "0xAD4180", Offset = "0xAD2B80", VA = "0x180AD4180", Slot = "263")]
    [AsyncStateMachine(typeof(_003CObtainPrestige_003Ed__190))]
    public Task<IResult> ObtainPrestige(PrestigeObtainData[] prestigeObtainData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCA3 token=0x600CCA3 RVA=0xAD4180");
    }

    [Token(Token = "0x600CCA4")]
    [Address(RVA = "0xAD4370", Offset = "0xAD2D70", VA = "0x180AD4370", Slot = "264")]
    [AsyncStateMachine(typeof(_003CObtainFinalReward_003Ed__191))]
    public Task<IResult> ObtainFinalReward(string endingId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCA4 token=0x600CCA4 RVA=0xAD4370");
    }

    [Token(Token = "0x600CCA5")]
    [Address(RVA = "0xAD4560", Offset = "0xAD2F60", VA = "0x180AD4560", Slot = "265")]
    public void SetDisplayedEnding(string endingId, Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCA5 token=0x600CCA5 RVA=0xAD4560");
    }

    [Token(Token = "0x600CCA6")]
    [Address(RVA = "0xAD46A0", Offset = "0xAD30A0", VA = "0x180AD46A0", Slot = "268")]
    [AsyncStateMachine(typeof(_003CObtainSeasonalReward_003Ed__193))]
    public Task<IResult> ObtainSeasonalReward(MongoID seasonalRewardConfigId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCA6 token=0x600CCA6 RVA=0xAD46A0");
    }

    [Token(Token = "0x600CCA7")]
    [Address(RVA = "0xAD48A0", Offset = "0xAD32A0", VA = "0x180AD48A0", Slot = "273")]
    [AsyncStateMachine(typeof(_003CGetBaseTraderDialogs_003Ed__194))]
    public Task<Result<TraderDialogsDTO>> GetBaseTraderDialogs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCA7 token=0x600CCA7 RVA=0xAD48A0");
    }

    [Token(Token = "0x600CCA8")]
    [Address(RVA = "0xAD4A20", Offset = "0xAD3420", VA = "0x180AD4A20", Slot = "271")]
    [AsyncStateMachine(typeof(_003CGetTapesSubtitlesData_003Ed__195))]
    public Task<Result<Dictionary<MongoID, SubtitleParams[]>>> GetTapesSubtitlesData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCA8 token=0x600CCA8 RVA=0xAD4A20");
    }

    [Token(Token = "0x600CCA9")]
    [Address(RVA = "0xAD4BA0", Offset = "0xAD35A0", VA = "0x180AD4BA0", Slot = "272")]
    [AsyncStateMachine(typeof(_003CGetCutscenesSubtitlesData_003Ed__196))]
    public Task<Result<Dictionary<MongoID, SubtitleParams[]>>> GetCutscenesSubtitlesData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCA9 token=0x600CCA9 RVA=0xAD4BA0");
    }

    [Token(Token = "0x600CCAA")]
    [Address(RVA = "0xAD4D20", Offset = "0xAD3720", VA = "0x180AD4D20")]
    [AsyncStateMachine(typeof(_003CGetQuestTraderDialog_003Ed__197))]
    public Task<Result<TraderDialogTemplate>> GetQuestTraderDialog(MongoID dialogId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCAA token=0x600CCAA RVA=0xAD4D20");
    }

    [Token(Token = "0x600CCAB")]
    [Address(RVA = "0xAD4F20", Offset = "0xAD3920", VA = "0x180AD4F20", Slot = "258")]
    public void MarkSurveyAsViewed(int surveyId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCAB token=0x600CCAB RVA=0xAD4F20");
    }

    [Token(Token = "0x600CCAC")]
    [Address(RVA = "0xAD5310", Offset = "0xAD3D10", VA = "0x180AD5310", Slot = "259")]
    public void SendSurveyResult(SurveyAnswersData answerData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCAC token=0x600CCAC RVA=0xAD5310");
    }

    [Token(Token = "0x600CCAD")]
    [Address(RVA = "0xAD5700", Offset = "0xAD4100", VA = "0x180AD5700", Slot = "256")]
    public void SetFavoriteItems(IEnumerable<MongoID> items, [Optional] Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCAD token=0x600CCAD RVA=0xAD5700");
    }

    [Token(Token = "0x600CCAE")]
    [Address(RVA = "0xAD58C0", Offset = "0xAD42C0", VA = "0x180AD58C0", Slot = "261")]
    public void SetHideoutCustomizationItem(MongoID offerId, [Optional] Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCAE token=0x600CCAE RVA=0xAD58C0");
    }

    [Token(Token = "0x600CCAF")]
    [Address(RVA = "0xAD5A90", Offset = "0xAD4490", VA = "0x180AD5A90", Slot = "262")]
    public void SetHideoutMannequinPose(Dictionary<string, MongoID> poses, [Optional] Callback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCAF token=0x600CCAF RVA=0xAD5A90");
    }

    [Token(Token = "0x600CCB0")]
    [Address(RVA = "0xAD5C50", Offset = "0xAD4650", VA = "0x180AD5C50", Slot = "246")]
    public Task<IResult> Unpack(string targetItemId, string profileId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCB0 token=0x600CCB0 RVA=0xAD5C50");
    }

    [Token(Token = "0x600CCB1")]
    [Address(RVA = "0xAD5F90", Offset = "0xAD4990", VA = "0x180AD5F90", Slot = "457")]
    private void EFT_002EIQuestSession_002EAddQuestNote(string questId, MongoID conditionId, MongoID noteId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCB1 token=0x600CCB1 RVA=0xAD5F90");
    }

    [Token(Token = "0x600CCB2")]
    [Address(RVA = "0xAD6350", Offset = "0xAD4D50", VA = "0x180AD6350", Slot = "181")]
    [AsyncStateMachine(typeof(_003CDestroy_003Ed__205))]
    public override Task Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCB2 token=0x600CCB2 RVA=0xAD6350");
    }

    [Token(Token = "0x600CCB3")]
    [Address(RVA = "0xAD6500", Offset = "0xAD4F00", VA = "0x180AD6500", Slot = "458")]
    [AsyncStateMachine(typeof(_003CSendQuestComplete_003Ed__206))]
    public Task<Result<AutoStartQuestsDTO>> SendQuestComplete(string questId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCB3 token=0x600CCB3 RVA=0xAD6500");
    }

    [Token(Token = "0x600CCB4")]
    [Address(RVA = "0xAD66E0", Offset = "0xAD50E0", VA = "0x180AD66E0", Slot = "459")]
    [AsyncStateMachine(typeof(_003CSendQuestFail_003Ed__207))]
    public Task<Result<AutoStartQuestsDTO>> SendQuestFail(string questId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCB4 token=0x600CCB4 RVA=0xAD66E0");
    }

    [Token(Token = "0x600CCB5")]
    [Address(RVA = "0xAD68C0", Offset = "0xAD52C0", VA = "0x180AD68C0", Slot = "283")]
    [AsyncStateMachine(typeof(_003CGetExpansionsAccessData_003Ed__208))]
    public Task<Result<ExpansionsAccessData>> GetExpansionsAccessData(string body)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCB5 token=0x600CCB5 RVA=0xAD68C0");
    }

    [Token(Token = "0x600CCB6")]
    [Address(RVA = "0xAD6AA0", Offset = "0xAD54A0", VA = "0x180AD6AA0", Slot = "284")]
    [AsyncStateMachine(typeof(_003CGetExpansionsPlayerData_003Ed__209))]
    public Task<Result<ExpansionsPlayerData>> GetExpansionsPlayerData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCB6 token=0x600CCB6 RVA=0xAD6AA0");
    }

    [Token(Token = "0x600CCB7")]
    [Address(RVA = "0xAD6C20", Offset = "0xAD5620", VA = "0x180AD6C20", Slot = "285")]
    [AsyncStateMachine(typeof(_003CSendTransactionSignRequest_003Ed__210))]
    public Task<IResult> SendTransactionSignRequest(string transactionId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCB7 token=0x600CCB7 RVA=0xAD6C20");
    }

    [Token(Token = "0x600CCB8")]
    [CompilerGenerated]
    private Task<T> _003CLoadProfiles_003Eb__79_0<T>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCB8 token=0x600CCB8 RVA=unavailable");
    }

    [Token(Token = "0x600CCB9")]
    [Address(RVA = "0xAD6E10", Offset = "0xAD5810", VA = "0x180AD6E10")]
    [CompilerGenerated]
    private Task<QuestChainsResponse> _003CEFT_002EIQuestSession_002ERequestQuestChains_003Eb__125_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCB9 token=0x600CCB9 RVA=0xAD6E10");
    }

    [Token(Token = "0x600CCBA")]
    [Address(RVA = "0xAD6FF0", Offset = "0xAD59F0", VA = "0x180AD6FF0")]
    [CompilerGenerated]
    private Task<RepeatableQuestsRange[]> _003CEFT_002EIQuestSession_002EGetDailyQuests_003Eb__126_0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCBA token=0x600CCBA RVA=0xAD6FF0");
    }

    [Token(Token = "0x600CCBB")]
    [Address(RVA = "0xAB3730", Offset = "0xAB2130", VA = "0x180AB3730")]
    [CompilerGenerated]
    [DebuggerHidden]
    private Task _003C_003En__0()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600CCBB token=0x600CCBB RVA=0xAB3730");
    }
}

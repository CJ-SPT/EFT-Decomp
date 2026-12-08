// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x2002380")]
public enum ENotificationType
{
    [Token(Token = "0x400CB32")]
    [JsonEnumName("ping")]
    Ping,

    [Token(Token = "0x400CB33")]
    [JsonEnumName("channel_deleted")]
    ChannelDeleted,

    [Token(Token = "0x400CB34")]
    [JsonEnumName("trader_supply")]
    TraderSupply,

    [Token(Token = "0x400CB35")]
    [JsonEnumName("groupMatchInviteAccept")]
    GroupMatchInviteAccept,

    [Token(Token = "0x400CB36")]
    [JsonEnumName("groupMatchInviteDecline")]
    GroupMatchInviteDecline,

    [Token(Token = "0x400CB37")]
    [JsonEnumName("groupMatchWasRemoved")]
    GroupMatchWasRemoved,

    [Token(Token = "0x400CB38")]
    [JsonEnumName("groupMatchInviteSend")]
    GroupMatchInviteSend,

    [Token(Token = "0x400CB39")]
    [JsonEnumName("groupMatchInviteCancel")]
    GroupMatchInviteCancel,

    [Token(Token = "0x400CB3A")]
    [JsonEnumName("groupMatchInviteExpired")]
    GroupMatchInviteExpired,

    [Token(Token = "0x400CB3B")]
    [JsonEnumName("groupMatchLeaderChanged")]
    GroupMatchLeaderChanged,

    [Token(Token = "0x400CB3C")]
    [JsonEnumName("groupMatchUserLeave")]
    GroupMatchUserLeave,

    [Token(Token = "0x400CB3D")]
    [JsonEnumName("groupMaxCountReached")]
    GroupMaxCountReached,

    [Token(Token = "0x400CB3E")]
    [JsonEnumName("groupMatchStartGame")]
    GroupMatchStartGame,

    [Token(Token = "0x400CB3F")]
    [JsonEnumName("groupMatchRaidSettings")]
    GroupMatchRaidSettings,

    [Token(Token = "0x400CB40")]
    [JsonEnumName("groupMatchRaidReady")]
    GroupMatchRaidReady,

    [Token(Token = "0x400CB41")]
    [JsonEnumName("groupMatchRaidNotReady")]
    GroupMatchRaidNotReady,

    [Token(Token = "0x400CB42")]
    [JsonEnumName("groupMatchAbort")]
    GroupMatchAbort,

    [Token(Token = "0x400CB43")]
    [JsonEnumName("groupMatchUserHasBadVersion")]
    WrongMajorVersion,

    [Token(Token = "0x400CB44")]
    [JsonEnumName("new_message")]
    ChatMessageReceived,

    [Token(Token = "0x400CB45")]
    [JsonEnumName("youAreRemovedFromFriendList")]
    RemovedFromFriendsList,

    [Token(Token = "0x400CB46")]
    [JsonEnumName("friendListNewRequest")]
    FriendsListNewRequest,

    [Token(Token = "0x400CB47")]
    [JsonEnumName("friendListRequestCancel")]
    FriendsListRequestCanceled,

    [Token(Token = "0x400CB48")]
    [JsonEnumName("tournamentWarning")]
    TournamentWarning,

    [Token(Token = "0x400CB49")]
    [JsonEnumName("friendListRequestDecline")]
    FriendsListDecline,

    [Token(Token = "0x400CB4A")]
    [JsonEnumName("friendListRequestAccept")]
    FriendsListAccept,

    [Token(Token = "0x400CB4B")]
    [JsonEnumName("groupMatchYouWasKicked")]
    YouWasKickedFromDialogue,

    [Token(Token = "0x400CB4C")]
    [JsonEnumName("youAreAddToIgnoreList")]
    YouWereAddedToIgnoreList,

    [Token(Token = "0x400CB4D")]
    [JsonEnumName("youAreRemoveFromIgnoreList")]
    YouWereRemovedToIgnoreList,

    [Token(Token = "0x400CB4E")]
    [JsonEnumName("CustomizationUpdateRequired")]
    CustomizationUpdateRequired,

    [Token(Token = "0x400CB4F")]
    [JsonEnumName("ragfairOfferSold")]
    RagfairOfferSold,

    [Token(Token = "0x400CB50")]
    [JsonEnumName("ragfairRatingChange")]
    RagfairRatingChange,

    [Token(Token = "0x400CB51")]
    [JsonEnumName("ragfairNewRating")]
    RagfairNewRating,

    [Token(Token = "0x400CB52")]
    [JsonEnumName("forceLogout")]
    ForceLogout,

    [Token(Token = "0x400CB53")]
    [JsonEnumName("inGameBan")]
    InGameBan,

    [Token(Token = "0x400CB54")]
    [JsonEnumName("inGameUnBan")]
    InGameUnBan,

    [Token(Token = "0x400CB55")]
    [JsonEnumName("hideout")]
    Hideout,

    [Token(Token = "0x400CB56")]
    [JsonEnumName("traderStanding")]
    TraderStanding,

    [Token(Token = "0x400CB57")]
    [JsonEnumName("profileLevel")]
    ProfileLevel,

    [Token(Token = "0x400CB58")]
    [JsonEnumName("skillPoints")]
    SkillPoints,

    [Token(Token = "0x400CB59")]
    [JsonEnumName("hideoutAreaLevel")]
    HideoutAreaLevel,

    [Token(Token = "0x400CB5A")]
    [JsonEnumName("assortmentUnlockRule")]
    AssortmentUnlockRule,

    [Token(Token = "0x400CB5B")]
    [JsonEnumName("examineItems")]
    ExamineItems,

    [Token(Token = "0x400CB5C")]
    [JsonEnumName("examineAllItems")]
    ExamineAllItems,

    [Token(Token = "0x400CB5D")]
    [JsonEnumName("traderSalesSum")]
    TraderSalesSum,

    [Token(Token = "0x400CB5E")]
    [JsonEnumName("unlockTrader")]
    UnlockTrader,

    [Token(Token = "0x400CB5F")]
    [JsonEnumName("stashRows")]
    StashRows,

    [Token(Token = "0x400CB60")]
    [JsonEnumName("profileLockTimer")]
    ProfileLockTimer,

    [Token(Token = "0x400CB61")]
    [JsonEnumName("masteringSkill")]
    MasteringSkill,

    [Token(Token = "0x400CB62")]
    [JsonEnumName("profileExperienceDelta")]
    ProfileExperienceDelta,

    [Token(Token = "0x400CB63")]
    [JsonEnumName("traderStandingDelta")]
    TraderStandingDelta,

    [Token(Token = "0x400CB64")]
    [JsonEnumName("traderSalesSumDelta")]
    TraderSalesSumDelta,

    [Token(Token = "0x400CB65")]
    [JsonEnumName("skillPointsDelta")]
    SkillPointsDelta,

    [Token(Token = "0x400CB66")]
    [JsonEnumName("masteringSkillDelta")]
    MasteringSkillDelta,

    [Token(Token = "0x400CB67")]
    [JsonEnumName("selectedSeasonalPerks")]
    SelectedSeasonalPerks,

    [Token(Token = "0x400CB68")]
    [JsonEnumName("userMatched")]
    UserMatched,

    [Token(Token = "0x400CB69")]
    [JsonEnumName("userMatchOver")]
    UserMatchOver,

    [Token(Token = "0x400CB6A")]
    [JsonEnumName("userConfirmed")]
    UserConfirmed,

    [Token(Token = "0x400CB6B")]
    [JsonEnumName("userMatchCreated")]
    UserMatchCreated,

    [Token(Token = "0x400CB6C")]
    [JsonEnumName("userRoomStarted")]
    UserRoomStarted,

    [Token(Token = "0x400CB6D")]
    [JsonEnumName("PopupMessage")]
    NotificationPopup,

    [Token(Token = "0x400CB6E")]
    [JsonEnumName("arenaCustomGamePlayerJoined")]
    ACGPlayerJoined,

    [Token(Token = "0x400CB6F")]
    [JsonEnumName("arenaCustomGameSquadMemberInvite")]
    ACGSquadInvite,

    [Token(Token = "0x400CB70")]
    [JsonEnumName("arenaCustomGameSquadMemberInviteError")]
    ACGMemberCantJoin,

    [Token(Token = "0x400CB71")]
    [JsonEnumName("arenaCustomGamePlayerLeft")]
    ACGPlayerLeft,

    [Token(Token = "0x400CB72")]
    [JsonEnumName("arenaCustomGamePlayerKicked")]
    ACGPlayerKicked,

    [Token(Token = "0x400CB73")]
    [JsonEnumName("arenaCustomGamePlayerMoved")]
    ACGPlayerMoved,

    [Token(Token = "0x400CB74")]
    [JsonEnumName("arenaCustomGameSquadLeaderLeft")]
    ACGGroupLeaderLeft,

    [Token(Token = "0x400CB75")]
    [JsonEnumName("arenaCustomGameSquadLeaderKicked")]
    ACGGroupLeaderKicked,

    [Token(Token = "0x400CB76")]
    [JsonEnumName("arenaCustomGameRemoved")]
    ACGGameRemoved,

    [Token(Token = "0x400CB77")]
    [JsonEnumName("arenaCustomGameStarted")]
    ACGGameStarted,

    [Token(Token = "0x400CB78")]
    [JsonEnumName("arenaCustomGameConfigurationUpdated")]
    ACGGameSettingsUpdated,

    [Token(Token = "0x400CB79")]
    [JsonEnumName("arenaCustomGameCountdownStarted")]
    ACGCountdownStarted,

    [Token(Token = "0x400CB7A")]
    [JsonEnumName("arenaCustomGameCountdownCanceled")]
    ACGTCountdownStopped,

    [Token(Token = "0x400CB7B")]
    [JsonEnumName("arenaCustomGameTeamNameChanged")]
    ACGTeamNameChanged,

    [Token(Token = "0x400CB7C")]
    [JsonEnumName("arenaCustomGameNewOwnerAppointed")]
    SCGNewLobbyOwner,

    [Token(Token = "0x400CB7D")]
    [JsonEnumName("arenaAchievementObtain")]
    ArenaAchievementObtain,

    [Token(Token = "0x400CB7E")]
    [JsonEnumName("AchievementUnlocked")]
    AchievementUnlocked,

    [Token(Token = "0x400CB7F")]
    [JsonEnumName("shopLabelsUpdated")]
    ExpansionsLabelsUpdated,

    [Token(Token = "0x400CB80")]
    [JsonEnumName("UpdateAccountTarcoinBalance")]
    ExpansionsAccountTarcoinBalance,

    [Token(Token = "0x400CB81")]
    [JsonEnumName("UpdateAccountOfferPurchased")]
    ExpansionsAccountOfferPurchased,

    [Token(Token = "0x400CB82")]
    [JsonEnumName("UpdateAccountOfferReceived")]
    ExpansionsAccountOfferReceived,

    [Token(Token = "0x400CB83")]
    [JsonEnumName("UpdateAccountTarcoinBalanceIncreased")]
    ExpansionsAccountBalanceIncreased,

    [Token(Token = "0x400CB84")]
    [JsonEnumName("OffersCompositionChanged")]
    ExpansionsOffersCompositionChanged,

    [Token(Token = "0x400CB85")]
    [JsonEnumName("SaleContentChanged")]
    ExpansionsSaleContentChanged,

    [Token(Token = "0x400CB86")]
    [JsonEnumName("MenuLabelsChanged")]
    ExpansionsMenuLabelsChanged,

    [Token(Token = "0x400CB87")]
    [JsonEnumName("GameEditionUpgrade")]
    ExpansionsGameEditionUpgrade,

    [Token(Token = "0x400CB88")]
    [JsonEnumName("UpdateAccountEftBattlePassUniversalDocumentBalance")]
    BattlePassUniversalDocuments,

    [Token(Token = "0x400CB89")]
    [JsonEnumName("UpdateAccountBonusesAdded")]
    ExpansionsAccountBonusesAdded,
}

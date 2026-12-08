// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Diz.Binding;
using Il2CppDummyDll;
using JsonType;
using UnityEngine;

namespace EFT.UI.Matchmaker;

[Token(Token = "0x2003E49")]
public interface IMatchmakerController
{
    [Token(Token = "0x17003BC7")]
    bool IsLookingForGroup
    {
        [Token(Token = "0x6017AC9")]
        get;
    }

    [Token(Token = "0x17003BC8")]
    bool LookingForGroupBlocked
    {
        [Token(Token = "0x6017ACA")]
        get;
    }

    [Token(Token = "0x17003BC9")]
    string GroupId
    {
        [Token(Token = "0x6017ACB")]
        get;
    }

    [Token(Token = "0x17003BCA")]
    bool IsOwner
    {
        [Token(Token = "0x6017ACC")]
        get;
    }

    [Token(Token = "0x17003BCB")]
    BindableList<RaidPlayer> GroupPlayers
    {
        [Token(Token = "0x6017ACD")]
        get;
    }

    [Token(Token = "0x17003BCC")]
    bool IsLocalGame
    {
        [Token(Token = "0x6017ACE")]
        get;
    }

    [Token(Token = "0x17003BCD")]
    bool GroupIsFull
    {
        [Token(Token = "0x6017ACF")]
        get;
    }

    [Token(Token = "0x17003BCE")]
    bool EnforceLocationGroupLimit
    {
        [Token(Token = "0x6017AD0")]
        get;
        [Token(Token = "0x6017AD1")]
        set;
    }

    [Token(Token = "0x17003BCF")]
    int MaxGroupPlayersCount
    {
        [Token(Token = "0x6017AD2")]
        get;
    }

    [Token(Token = "0x17003BD0")]
    bool Enabled
    {
        [Token(Token = "0x6017AD3")]
        get;
        [Token(Token = "0x6017AD4")]
        set;
    }

    [Token(Token = "0x17003BD1")]
    BindableState<MatchmakerUpdatableGroup> GroupState
    {
        [Token(Token = "0x6017AD5")]
        get;
    }

    [Token(Token = "0x17003BD2")]
    bool LeaderRaidReadyStatus
    {
        [Token(Token = "0x6017AD6")]
        get;
    }

    [Token(Token = "0x17003BD3")]
    MatchmakerUpdatableGroup Group
    {
        [Token(Token = "0x6017AD7")]
        get;
    }

    [Token(Token = "0x17003BD4")]
    int TotalReadyGroupPlayers
    {
        [Token(Token = "0x6017AD8")]
        get;
    }

    [Token(Token = "0x17003BD5")]
    string CurrentProfileAid
    {
        [Token(Token = "0x6017AD9")]
        get;
    }

    [Token(Token = "0x17003BD6")]
    GroupPlayer MyPlayer
    {
        [Token(Token = "0x6017ADA")]
        get;
    }

    [Token(Token = "0x17003BD7")]
    BindableList<GroupInvite> SentInvites
    {
        [Token(Token = "0x6017ADB")]
        get;
    }

    [Token(Token = "0x17003BD8")]
    bool IsSearchingForGame
    {
        [Token(Token = "0x6017ADC")]
        get;
    }

    [Token(Token = "0x17003BD9")]
    LocationSettings.Location SelectedLocation
    {
        [Token(Token = "0x6017ADD")]
        get;
    }

    [Token(Token = "0x17003BDA")]
    MatchingProgress MatchingProgress
    {
        [Token(Token = "0x6017ADE")]
        get;
    }

    [Token(Token = "0x140004CF")]
    event Action<RaidPlayer, bool> OnRaidReadyStatusChanged;

    [Token(Token = "0x140004D0")]
    event Action<RaidPlayer, Vector2, bool> OnPlayerContextRequest;

    [Token(Token = "0x140004D1")]
    event Action<EMatchingType> OnMatchingTypeUpdate;

    [Token(Token = "0x6017ADF")]
    bool IsInvitedByMe(string profileAid);

    [Token(Token = "0x6017AE0")]
    Task LeaveGroup();

    [Token(Token = "0x6017AE1")]
    void TransferLeadership(string selectedPlayerAccountId, Action action);

    [Token(Token = "0x6017AE2")]
    void RemovePlayerFromGroup(string selectedPlayerAccountId, Action action);

    [Token(Token = "0x6017AE3")]
    void DisbandGroup(Action action);

    [Token(Token = "0x6017AE4")]
    void SendInvite(string selectedPlayerAccountId, bool inLobby, Action action);

    [Token(Token = "0x6017AE5")]
    void CancelInvite(string selectedPlayerAccountId, Action action);

    [Token(Token = "0x6017AE6")]
    Task StartLookingForGroup();

    [Token(Token = "0x6017AE7")]
    Task StopLookingForGroup();

    [Token(Token = "0x6017AE8")]
    void CreateGroupForSoloPlayer();

    [Token(Token = "0x6017AE9")]
    void ReportNickname(string selectedPlayerId);

    [Token(Token = "0x6017AEA")]
    bool CanReportPlayer(string accountId, EReportType reportType);

    [Token(Token = "0x6017AEB")]
    bool IsInGroup(string accountId);

    [Token(Token = "0x6017AEC")]
    EMatchingType GetMatchingType(string accountId);

    [Token(Token = "0x6017AEF")]
    RaidGroupContextInteractions GetContextInteractions(
        GroupPlayer player,
        bool canShowProfile,
        bool inLobby = false,
        bool allowFriendPin = false
    );

    [Token(Token = "0x6017AF0")]
    void RequestContextMenuForPlayer(RaidPlayer player, Vector2 position, bool allowFriendPin = false);

    [Token(Token = "0x6017AF1")]
    void OpenPlayerProfile(string accountId);
}

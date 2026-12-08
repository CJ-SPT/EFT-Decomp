// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Weather;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2001FE6")]
public interface IMatchmakerSession<TRaidSettings> : IProfileSession, IBackendSession
    where TRaidSettings : IRaidSettings<TRaidSettings>
{
    [Token(Token = "0x17001DF2")]
    DateTime GetCurrentLocationTime
    {
        [Token(Token = "0x600CE4E")]
        get;
    }

    [Token(Token = "0x17001DF3")]
    WeatherNode Weather
    {
        [Token(Token = "0x600CE4F")]
        get;
    }

    [Token(Token = "0x600CE50")]
    Task<IResult> SendRaidSettings(TRaidSettings raidSettings);

    [Token(Token = "0x600CE51")]
    void GetRaidReadyStatus(object readyStatusParams, Callback<MatchmakerPlayersStatus> callback);

    [Token(Token = "0x600CE52")]
    void SendGroupInvite(string accountId, bool inLobby, Callback<GroupInviteResponse> callback);

    [Token(Token = "0x600CE53")]
    void CancelInvite(string requestId, Callback callback);

    [Token(Token = "0x600CE54")]
    Task<IResult> CancelAllInvites();

    [Token(Token = "0x600CE55")]
    void AcceptGroupInvite(string requestId, Callback<GroupPlayer[]> callback);

    [Token(Token = "0x600CE56")]
    void GetGroupStatus(Callback<MatchmakerGroupStatus<TRaidSettings>> callback);

    [Token(Token = "0x600CE57")]
    void DeclineGroupInvite(string requestId, Callback callback);

    [Token(Token = "0x600CE58")]
    void SetReadyRaidStatus(Callback callback);

    [Token(Token = "0x600CE59")]
    void SetNotReadyReadyStatus(Callback callback);

    [Token(Token = "0x600CE5A")]
    void DisbandRaidGroup(Callback callback);

    [Token(Token = "0x600CE5B")]
    Task<IResult> LeaveMatchmakerGroup();

    [Token(Token = "0x600CE5C")]
    void RemovePlayerFromGroup(string profileAid, Callback callback);

    [Token(Token = "0x600CE5D")]
    void TransferGroupLeadership(string profileAid, Callback callback);

    [Token(Token = "0x600CE5E")]
    Task<IResult> ExitFromMatchmakerGroupMenu();

    [Token(Token = "0x600CE5F")]
    Task<IResult> StartLookingForGroup();

    [Token(Token = "0x600CE60")]
    Task<IResult> StopLookingForGroup();
}

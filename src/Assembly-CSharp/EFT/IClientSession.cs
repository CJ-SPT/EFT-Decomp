// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.Binding;
using EFT.Builds;
using EFT.Counters;
using EFT.HandBook;
using EFT.Trading;
using EFT.Utilities;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;

namespace EFT;

[Token(Token = "0x2001FE3")]
public interface IClientSession : IBackendSession, ITradingSession, IImageLoader, ISocial, IProfileSession, IQuestSession
{
    [Token(Token = "0x17001DCD")]
    bool IsLobbyConnectionEstablished
    {
        [Token(Token = "0x600CD88")]
        get;
    }

    [Token(Token = "0x17001DCE")]
    LocationSettings LocationSettings
    {
        [Token(Token = "0x600CD89")]
        get;
    }

    [Token(Token = "0x17001DCF")]
    EGameMode GameMode
    {
        [Token(Token = "0x600CD8D")]
        get;
    }

    [Token(Token = "0x17001DD0")]
    GameModeDescriptor GameModeDescriptor
    {
        [Token(Token = "0x600CD8E")]
        get;
    }

    [Token(Token = "0x17001DD1")]
    bool IsFlushing
    {
        [Token(Token = "0x600CD94")]
        get;
    }

    [Token(Token = "0x17001DD2")]
    EOperationQueueStatus QueueStatus
    {
        [Token(Token = "0x600CD95")]
        get;
    }

    [Token(Token = "0x17001DD3")]
    int InventoryGeneration
    {
        [Token(Token = "0x600CD96")]
        get;
    }

    [Token(Token = "0x17001DD4")]
    BindableEvent QueueStatusChanged
    {
        [Token(Token = "0x600CD9D")]
        get;
    }

    [Token(Token = "0x17001DD5")]
    Action<MongoID> ExamineRequestFailed
    {
        [Token(Token = "0x600CD9E")]
        get;
        [Token(Token = "0x600CD9F")]
        set;
    }

    [Token(Token = "0x17001DD6")]
    Profile[] AllProfiles
    {
        [Token(Token = "0x600CDA3")]
        get;
    }

    [Token(Token = "0x17001DD7")]
    [CanBeNull]
    ProfileStatus[] AllProfileStatus
    {
        [Token(Token = "0x600CDA4")]
        get;
    }

    [Token(Token = "0x17001DD8")]
    [CanBeNull]
    ProfileStatus ActiveProfileStatus
    {
        [Token(Token = "0x600CDA5")]
        get;
    }

    [Token(Token = "0x17001DD9")]
    CountersCollection OverallAccountStats
    {
        [Token(Token = "0x600CDA7")]
        get;
    }

    [Token(Token = "0x17001DDA")]
    long TotalInGameTime
    {
        [Token(Token = "0x600CDB5")]
        get;
    }

    [Token(Token = "0x17001DDB")]
    Dictionary<EGame, bool> PurchasedGames
    {
        [Token(Token = "0x600CDB6")]
        get;
    }

    [Token(Token = "0x17001DDC")]
    bool IsGameSynced
    {
        [Token(Token = "0x600CDB7")]
        get;
    }

    [Token(Token = "0x17001DDD")]
    bool LimitedServersAvailability
    {
        [Token(Token = "0x600CDBA")]
        get;
    }

    [Token(Token = "0x17001DDE")]
    GameServerPing[] GameServers
    {
        [Token(Token = "0x600CDBB")]
        get;
    }

    [Token(Token = "0x17001DDF")]
    GlobalConfigurationResponse BackEndConfig
    {
        [Token(Token = "0x600CDBF")]
        get;
    }

    [Token(Token = "0x17001DE0")]
    PlayerVisualRepresentation LastPlayerState
    {
        [Token(Token = "0x600CDCD")]
        get;
        [Token(Token = "0x600CDCE")]
        set;
    }

    [Token(Token = "0x17001DE1")]
    ProfileStats LastPlayerStats
    {
        [Token(Token = "0x600CDCF")]
        get;
        [Token(Token = "0x600CDD0")]
        set;
    }

    [Token(Token = "0x1400025D")]
    event Action<EBackendErrorCode, string> OnSessionError;

    [Token(Token = "0x1400025E")]
    event Action<WsPushNotificationMessage> OnLobbyPushNotificationReceived;

    [Token(Token = "0x1400025F")]
    event Action ProfileRecoveryRequired;

    [Token(Token = "0x14000260")]
    event Action OnTransportLost;

    [Token(Token = "0x14000261")]
    event Action OnTransportRestored;

    [Token(Token = "0x600CD8A")]
    Task<IResult> CreateProfile(
        EPlayerSide profileSide,
        string profileNickname,
        string headId,
        string voiceId,
        IReadOnlyCollection<MongoID> selectedPerkIds
    );

    [Token(Token = "0x600CD8B")]
    void RegisterProfileUpdater(string profileId, IProfileUpdatesHandler profileUpdater);

    [Token(Token = "0x600CD8C")]
    void ClearProfileUpdaters();

    [Token(Token = "0x600CD8F")]
    void SendOperationRightNow(object operation, Callback callback);

    [Token(Token = "0x600CD90")]
    void TrySendCommands();

    [Token(Token = "0x600CD91")]
    Task<IResult> FlushOperationQueue();

    [Token(Token = "0x600CD92")]
    void SendOperationQueued(object operation, Action<Callback> execute, [CanBeNull] Callback callback);

    [Token(Token = "0x600CD93")]
    void ReadEncyclopedia(string[] ids, Callback callback);

    [Token(Token = "0x600CD99")]
    void RequireProfileRecovery();

    [Token(Token = "0x600CD9A")]
    int BeginProfileRecovery();

    [Token(Token = "0x600CD9B")]
    void PrepareProfileRecovery(int generation);

    [Token(Token = "0x600CD9C")]
    void CompleteProfileRecovery(int generation);

    [Token(Token = "0x600CDA0")]
    void ChangeProfileStatus(ProfileStatus status);

    [Token(Token = "0x600CDA1")]
    Task<bool> WaitForProfileStatus(EProfileStatus status, EProfileStatus interruptStatus, bool isPet);

    [Token(Token = "0x600CDA2")]
    void RefreshProfileStatuses(bool isPet, [Optional] Callback<ProfileStatus[]> callback);

    [Token(Token = "0x600CDA6")]
    Task<IResult> Logout();

    [Token(Token = "0x600CDA8")]
    Task<AvailableCustomizationsResponse> GetAvailableCustomizationsStorage();

    [Token(Token = "0x600CDA9")]
    Task<IResult> ApplyCustomization(IEnumerable<AvailableCustomization> customizations);

    [Token(Token = "0x600CDAA")]
    void ChangeNickname(string profileId, string nickname, Callback<ChangeNicknameStatus> callback);

    [Token(Token = "0x600CDAB")]
    Task ValidateNickname(string nickname);

    [Token(Token = "0x600CDAC")]
    Task<string> GetReservedNickname();

    [Token(Token = "0x600CDAD")]
    void SendClientProfileSettings(
        bool? groupInvitesRestrict,
        EMemberCategory? selectedIcon,
        Callback callback,
        [Optional] EGameMode? prestigeGameMode
    );

    [Token(Token = "0x600CDAE")]
    Task<MatchingData> StartGameGroupLeader(string groupId, bool isPet);

    [Token(Token = "0x600CDAF")]
    Task<MatchingData> StartGameGroupPlayer(string groupId, bool isPet);

    [Token(Token = "0x600CDB0")]
    Task<IResult> CancelGameSearching(bool isPet);

    [Token(Token = "0x600CDB1")]
    Task<bool> IsMatchingAvailable();

    [Token(Token = "0x600CDB2")]
    Task<MatchingData> StartMatching(string locationId, bool isPet, EDateTime dateTime, string keyId, Action<int> estimateTimeSetter);

    [Token(Token = "0x600CDB3")]
    void AbortMatching(bool isPet, Callback callback, bool ignoreCallbacks = false);

    [Token(Token = "0x600CDB4")]
    Task AbortMatchingAsync(bool isPet);

    [Token(Token = "0x600CDB8")]
    string GetSessionId(bool isPet);

    [Token(Token = "0x600CDB9")]
    Profile GetProfileBySide(ESideType side);

    [Token(Token = "0x600CDBC")]
    void CreateNotifierChannel(Callback<NotifierParams> callback);

    [Token(Token = "0x600CDBD")]
    Task<T> GetGlobalConfig<T>()
        where T : GlobalConfigurationResponse;

    [Token(Token = "0x600CDBE")]
    Task<ClientSettingsResponse> GetClientSettingsConfig();

    [Token(Token = "0x600CDC0")]
    Task<ClientMetricsConfig> GetMetricsConfig();

    [Token(Token = "0x600CDC1")]
    Task<HandbookInfo<HandbookData>> RequestHandbookInfo([Optional] HandbookInfo<HandbookData> returnInCaseOfCache);

    [Token(Token = "0x600CDC2")]
    Task SendMetrics(ClientMetrics metrics);

    [Token(Token = "0x600CDC3")]
    void SendLoadMetrics(int onlineAffiliation, int metricsType, int metricsValue, string locationName, bool isPMC);

    [Token(Token = "0x600CDC4")]
    Task SendDisconnectEvent(string profileId, string clientHost, string serverHost);

    [Token(Token = "0x600CDC5")]
    void StartKeepAliveCoroutine(int keepAliveInterval, bool keepAliveStaticInterval);

    [Token(Token = "0x600CDC6")]
    void StopKeepAlive();

    [Token(Token = "0x600CDCB")]
    Task<bool> ProbeBackend();

    [Token(Token = "0x600CDCC")]
    Task WaitForTransportRestoreAsync();

    [Token(Token = "0x600CDD1")]
    Task<Profile[]> LoadBots(List<CountTypeBotWave> limit);

    [Token(Token = "0x600CDD2")]
    void SetBotSettings(GlobalConfigurationResponse backEndConfig);

    [Token(Token = "0x600CDD3")]
    void SendReport(EReportType reportType, string profileId, Callback callback);

    [Token(Token = "0x600CDD4")]
    Task Destroy();

    [Token(Token = "0x600CDD5")]
    Task<IResult> SaveWeaponBuild(MongoID id, string name, string root, FlatItem[] items);

    [Token(Token = "0x600CDD6")]
    Task<IResult> SaveEquipmentBuild(MongoID id, string name, string root, FlatItem[] items);

    [Token(Token = "0x600CDD7")]
    Task<IResult> RemoveBuild(MongoID id);

    [Token(Token = "0x600CDD8")]
    Task<IResult> RequestBuilds();

    [Token(Token = "0x600CDD9")]
    Task<IResult> SaveMagBuild(MagPreset preset);

    [Token(Token = "0x600CDDA")]
    Task SendMetricsJson(string output, string error);

    [Token(Token = "0x600CDDB")]
    Task<Profile> GetTutorialProfile();

    [Token(Token = "0x600CDDC")]
    Task<StartTutorialInfo> GetTutorialInfo(bool skipTutorial = false);
}

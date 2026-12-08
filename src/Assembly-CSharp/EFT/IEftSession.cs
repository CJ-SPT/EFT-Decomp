// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.AnimationSequencePlayer;
using EFT.Builds;
using EFT.Dialogs;
using EFT.Expansions;
using EFT.HealthSystem;
using EFT.Hideout;
using EFT.Repairing;
using EFT.Trading;
using EFT.UI.Builds;
using EFT.UI.Ragfair;
using EFT.Weather;
using Il2CppDummyDll;
using JetBrains.Annotations;
using JsonType;
using UI.Seasons;

namespace EFT;

[Token(Token = "0x2001FE4")]
public interface IEftSession
    : IRepairController,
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
    [Token(Token = "0x17001DE2")]
    IBackendCache Cache
    {
        [Token(Token = "0x600CDE2")]
        get;
    }

    [Token(Token = "0x17001DE3")]
    RagFair RagFair
    {
        [Token(Token = "0x600CDE8")]
        get;
    }

    [Token(Token = "0x17001DE4")]
    WeaponBuildsStorage WeaponBuildsStorage
    {
        [Token(Token = "0x600CDE9")]
        get;
    }

    [Token(Token = "0x17001DE5")]
    EquipmentBuildsStorage EquipmentBuildsStorage
    {
        [Token(Token = "0x600CDEA")]
        get;
    }

    [Token(Token = "0x17001DE6")]
    MagBuildsStorage MagBuildsStorage
    {
        [Token(Token = "0x600CDEB")]
        get;
    }

    [Token(Token = "0x17001DE7")]
    FinalsResponse FinalsResponse
    {
        [Token(Token = "0x600CDEC")]
        get;
    }

    [Token(Token = "0x17001DE8")]
    float ProfilesUpdateTime
    {
        [Token(Token = "0x600CDF8")]
        get;
    }

    [Token(Token = "0x17001DE9")]
    [CanBeNull]
    ProfileStatus ActivePetStatus
    {
        [Token(Token = "0x600CDF9")]
        get;
    }

    [Token(Token = "0x17001DEA")]
    ESeason Season
    {
        [Token(Token = "0x600CDFE")]
        get;
    }

    [Token(Token = "0x17001DEB")]
    SeasonsSettings SeasonsSettings
    {
        [Token(Token = "0x600CDFF")]
        get;
    }

    [Token(Token = "0x17001DEC")]
    new WeatherNode Weather
    {
        [Token(Token = "0x600CE00")]
        get;
    }

    [Token(Token = "0x17001DED")]
    string LocationTime
    {
        [Token(Token = "0x600CE01")]
        get;
    }

    [Token(Token = "0x17001DEE")]
    float Acceleration
    {
        [Token(Token = "0x600CE02")]
        get;
    }

    [Token(Token = "0x17001DEF")]
    SeasonRanksDataStorage SeasonRankDataStorage
    {
        [Token(Token = "0x600CE46")]
        get;
    }

    [Token(Token = "0x14000262")]
    event Action<int, string> InventoryErrorHappened;

    [Token(Token = "0x14000263")]
    event Action<IInventoryWarning> InventoryWarningHappened;

    [Token(Token = "0x600CDE1")]
    [CanBeNull]
    string GetPhpSessionId();

    [Token(Token = "0x600CDE3")]
    void RegisterCaptchaHandler(ICaptchaHandler captchaHandler);

    [Token(Token = "0x600CDE4")]
    Task<SelectProfileResponse> SetMainProfile(Profile profile, [Optional] CancellationToken cancellationToken);

    [Token(Token = "0x600CDE5")]
    Task GetProfiles([Optional] CancellationToken cancellationToken);

    [Token(Token = "0x600CDE6")]
    bool OfferAlreadyReported(long offerId);

    [Token(Token = "0x600CDE7")]
    void CheckLoginQueue(Callback<ClientQueueCallback> callback);

    [Token(Token = "0x600CDED")]
    void RagfairAddOffer(bool sellInOnePiece, string[] items, BarterTemplate[] requirements, Callback callback);

    [Token(Token = "0x600CDEE")]
    void RagfairRemoveOffer(string offerId, Callback callback);

    [Token(Token = "0x600CDEF")]
    void RagfairRenewOffer(string offerId, bool priority, int renewalTime, Callback callback);

    [Token(Token = "0x600CDF0")]
    Task<IResult> RagfairPurchaseOffers(CommoditiesToPurchase commodities);

    [Token(Token = "0x600CDF1")]
    void RagfairGetPrices(Callback<Dictionary<string, float>> callback);

    [Token(Token = "0x600CDF2")]
    void RagfairReportOffer(long offerId, Callback callback);

    [Token(Token = "0x600CDF3")]
    Task<Result<CaptchaData>> GetCaptcha();

    [Token(Token = "0x600CDF4")]
    Task<Result<CaptchaValidation>> ValidateCaptcha(IEnumerable<string> items, string captchaType);

    [Token(Token = "0x600CDF5")]
    Task<Result<OffersList>> GetOffers(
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
    );

    [Token(Token = "0x600CDF6")]
    void GetMarketPrices(string templateId, Callback<ItemMarketPrices> callback);

    [Token(Token = "0x600CDF7")]
    void FindById(long id, Callback<Offer> callback);

    [Token(Token = "0x600CDFA")]
    [CanBeNull]
    ProfileStatus GetProfileStatus(bool isPet);

    [Token(Token = "0x600CDFB")]
    Task<LocationSettings> GetLevelSettings();

    [Token(Token = "0x600CDFC")]
    Task<WeatherResponse> WeatherRequest();

    [Token(Token = "0x600CDFD")]
    Task<LocationWeatherTime> GetWeatherAndTime();

    [Token(Token = "0x600CE03")]
    Task<IResult> FinishScavSession();

    [Token(Token = "0x600CE04")]
    void RefreshPings(int sendPingResultInterval, int pingServersInterval, [Optional] Callback<GameServerPing[]> callback);

    [Token(Token = "0x600CE05")]
    AreaInfo[] GetHideoutAreasInfo();

    [Token(Token = "0x600CE06")]
    Task<UnparsedData> GetAreaTemplatesUnparsed();

    [Token(Token = "0x600CE07")]
    Task<HideoutSettings> GetHideoutSettings();

    [Token(Token = "0x600CE08")]
    Task<ProductionSchemesCollection> GetProductionRecipes();

    [Token(Token = "0x600CE09")]
    Task<IResult> HideoutProductionCancel(string recipeId);

    [Token(Token = "0x600CE0A")]
    Task<IResult> HideoutProductionReset(string recipeId);

    [Token(Token = "0x600CE0B")]
    void StartSingleProduction(string schemeId, IEnumerable<ItemToHandover> items, IEnumerable<ItemToHandover> tools);

    [Token(Token = "0x600CE0C")]
    Task<IResult> StartScavCaseProduction(string schemeId, IEnumerable<ItemToHandover> items, IEnumerable<ItemToHandover> tools);

    [Token(Token = "0x600CE0D")]
    void StartContinuousProduction(string schemeId);

    [Token(Token = "0x600CE0E")]
    Task<IResult> StartCultistsProduction();

    [Token(Token = "0x600CE0F")]
    void FinishCultistsProduction(string schemeId);

    [Token(Token = "0x600CE10")]
    Task<IResult> UpgradeZone(int areaType, IEnumerable<HideoutItemReference> items);

    [Token(Token = "0x600CE11")]
    Task<IResult> CompleteUpgradeZone(int areaType);

    [Token(Token = "0x600CE12")]
    Dictionary<string, ImprovementData> GetHideoutImprovements();

    [Token(Token = "0x600CE13")]
    void StartImprovement(string id, EAreaType areaType, IEnumerable<ItemToHandover> items);

    [Token(Token = "0x600CE14")]
    void PutItemsInAreaSlots(EAreaType areaType, Dictionary<int, HideoutItemReference> items, Callback onComplete);

    [Token(Token = "0x600CE15")]
    void ToggleArea(EAreaType areaType, bool enabled);

    [Token(Token = "0x600CE16")]
    Task<IResult> TakeHideoutProduction(string recipeId);

    [Token(Token = "0x600CE17")]
    void TakeItemsFromAreaSlots(EAreaType areaType, int[] slots, Callback callback);

    [Token(Token = "0x600CE18")]
    Task<IResult> TakeItemsFromAreaSlotsAsync(EAreaType areaType, int[] slots);

    [Token(Token = "0x600CE19")]
    void RestoreHealth(HealthTreatmentData treatmentData, List<ItemToHandover> cost, string traderId);

    [Token(Token = "0x600CE1A")]
    Task<CheckVersionData> CheckVersion();

    [Token(Token = "0x600CE1B")]
    Task<LocalSettings> LocalRaidStarted(LocalRaidSettings settings);

    [Token(Token = "0x600CE1C")]
    Task LocalRaidEnded(
        LocalRaidSettings settings,
        SessionResult results,
        FlatItem[] lostInsuredItems,
        Dictionary<string, FlatItem[]> transferItems
    );

    [Token(Token = "0x600CE1D")]
    Task<IResult> Unpack(string targetItemId, string profileId);

    [Token(Token = "0x600CE1E")]
    int GetHideoutShootingRangeScore();

    [Token(Token = "0x600CE1F")]
    void SetHideoutShootingRangeScore(int value);

    [Token(Token = "0x600CE20")]
    void ConfigureLobbyRelatedParameters(ClientSettingsConfig config);

    [Token(Token = "0x600CE21")]
    Task<IssueTokenResponse> IssueWSToken();

    [Token(Token = "0x600CE22")]
    Task EstablishWSConnection();

    [Token(Token = "0x600CE23")]
    Task<string> GetValidWSToken();

    [Token(Token = "0x600CE24")]
    Task<RaidSettings> ReceiveCoopRaidSettings();

    [Token(Token = "0x600CE25")]
    Task<QteData[]> GetAreasQte();

    [Token(Token = "0x600CE26")]
    void WorkoutEnded(IEnumerable<bool> qtesResult, string qteId, string accountId, Callback callback);

    [Token(Token = "0x600CE27")]
    void SetFavoriteItems(IEnumerable<MongoID> items, [Optional] Callback callback);

    [Token(Token = "0x600CE28")]
    Task<SurveyData> RequestSurvey();

    [Token(Token = "0x600CE29")]
    void MarkSurveyAsViewed(int surveyId);

    [Token(Token = "0x600CE2A")]
    void SendSurveyResult(SurveyAnswersData answerData);

    [Token(Token = "0x600CE2B")]
    Task<HideoutCustomizationOffersCollection> GetHideoutCustomizationOffers();

    [Token(Token = "0x600CE2C")]
    void SetHideoutCustomizationItem(MongoID offerId, [Optional] Callback callback);

    [Token(Token = "0x600CE2D")]
    void SetHideoutMannequinPose(Dictionary<string, MongoID> poses, [Optional] Callback callback);

    [Token(Token = "0x600CE2E")]
    Task<IResult> ObtainPrestige(PrestigeObtainData[] prestigeObtainData);

    [Token(Token = "0x600CE2F")]
    Task<IResult> ObtainFinalReward(string endingId);

    [Token(Token = "0x600CE30")]
    void SetDisplayedEnding(string endingId, Callback callback);

    [Token(Token = "0x600CE31")]
    Task<ActiveSeasonResponse> GetSeasonalRewards();

    [Token(Token = "0x600CE32")]
    Task<GlobalConfiguration.BattlePassConfig> GetBattlePassData();

    [Token(Token = "0x600CE33")]
    Task<IResult> ObtainSeasonalReward(MongoID seasonalRewardConfigId);

    [Token(Token = "0x600CE34")]
    Task GetFinals();

    [Token(Token = "0x600CE35")]
    Task GetFinalLocalization(string endingId);

    [Token(Token = "0x600CE36")]
    Task<Result<Dictionary<MongoID, SubtitleParams[]>>> GetTapesSubtitlesData();

    [Token(Token = "0x600CE37")]
    Task<Result<Dictionary<MongoID, SubtitleParams[]>>> GetCutscenesSubtitlesData();

    [Token(Token = "0x600CE38")]
    Task<Result<TraderDialogsDTO>> GetBaseTraderDialogs();

    [Token(Token = "0x600CE39")]
    Task<Result<TraderDialogTemplate>> DownloadQuestTraderDialog(MongoID dialogId);

    [Token(Token = "0x600CE3A")]
    Task<T> LoadProfiles<T>();

    [Token(Token = "0x600CE3B")]
    void SetProfiles(ProfileDescriptor[] profilesData);

    [Token(Token = "0x600CE3C")]
    Task<T> LoadGlobalConfig<T>();

    [Token(Token = "0x600CE3D")]
    Task<T> GetTraderSettings<T>();

    [Token(Token = "0x600CE3E")]
    Task<T> GetPrestigeSettings<T>();

    [Token(Token = "0x600CE3F")]
    Task<T> GetMainQuestSettings<T>();

    [Token(Token = "0x600CE40")]
    Task<T> GetQuestNoteTemplate<T>();

    [Token(Token = "0x600CE41")]
    Task<T> GetProfileVariables<T>();

    [Token(Token = "0x600CE42")]
    Task<Result<ExpansionsAccessData>> GetExpansionsAccessData(string body);

    [Token(Token = "0x600CE43")]
    Task<Result<ExpansionsPlayerData>> GetExpansionsPlayerData();

    [Token(Token = "0x600CE44")]
    Task<IResult> SendTransactionSignRequest(string transactionId);

    [Token(Token = "0x600CE45")]
    Task<T> GetSeasonalPerks<T>();

    [Token(Token = "0x600CE47")]
    Task<SeasonsRankInfo[]> GetSeasonalLeaguesRanks();

    [Token(Token = "0x600CE48")]
    Task<SeasonsRanksPlayerState> GetSeasonalLeaguesState();

    [Token(Token = "0x600CE49")]
    Task<SeasonsLeaderboardInfo> GetSeasonalLeaderboardInfo();

    [Token(Token = "0x600CE4A")]
    Task<IResult> ConfirmSeasonalLeaguesRankEnd();

    [Token(Token = "0x600CE4B")]
    Task<IResult> ClaimSeasonalLeaguesRankReward();
}

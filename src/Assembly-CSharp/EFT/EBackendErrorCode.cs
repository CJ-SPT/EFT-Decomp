// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20017FA")]
public enum EBackendErrorCode
{
    [Token(Token = "0x400900E")]
    None = 0,

    [Token(Token = "0x400900F")]
    UnknownError = 200,

    [Token(Token = "0x4009010")]
    NotAuthorized = 201,

    [Token(Token = "0x4009011")]
    NeedAuthorizationCode = 209,

    [Token(Token = "0x4009012")]
    WrongAuthorizationCode = 211,

    [Token(Token = "0x4009013")]
    NeedCaptcha = 214,

    [Token(Token = "0x4009014")]
    NoNeedCaptcha = 215,

    [Token(Token = "0x4009015")]
    CaptchaInvalidAnswer = 216,

    [Token(Token = "0x4009016")]
    CaptchaFailed = 218,

    [Token(Token = "0x4009017")]
    CaptchaBruteForced = 219,

    [Token(Token = "0x4009018")]
    NoRoomInStash = 223,

    [Token(Token = "0x4009019")]
    NicknameNotUnique = 225,

    [Token(Token = "0x400901A")]
    NicknameNotValid = 226,

    [Token(Token = "0x400901B")]
    UnsupportedClientVersion = 232,

    [Token(Token = "0x400901C")]
    ReportNotAllowed = 238,

    [Token(Token = "0x400901D")]
    NicknameIsAbusive = 241,

    [Token(Token = "0x400901E")]
    NicknameChangeTimeout = 242,

    [Token(Token = "0x400901F")]
    NotEnoughSpaceToUnpack = 257,

    [Token(Token = "0x4009020")]
    NotModified = 304,

    [Token(Token = "0x4009021")]
    HTTPBadRequest = 400,

    [Token(Token = "0x4009022")]
    HTTPNotAuthorized = 401,

    [Token(Token = "0x4009023")]
    HTTPForbidden = 403,

    [Token(Token = "0x4009024")]
    HTTPNotFound = 404,

    [Token(Token = "0x4009025")]
    HTTPMethodNotAllowed = 405,

    [Token(Token = "0x4009026")]
    UnknownTradingError = 500,

    [Token(Token = "0x4009027")]
    HTTPNotImplemented = 501,

    [Token(Token = "0x4009028")]
    HTTPBadGateway = 502,

    [Token(Token = "0x4009029")]
    HTTPServiceUnavailable = 503,

    [Token(Token = "0x400902A")]
    HTTPGatewayTimeout = 504,

    [Token(Token = "0x400902B")]
    TraderOutOfMoney = 505,

    [Token(Token = "0x400902C")]
    HTTPVariantAlsoNegotiates = 506,

    [Token(Token = "0x400902D")]
    PriceChanged = 509,

    [Token(Token = "0x400902E")]
    TraderDisabled = 512,

    [Token(Token = "0x400902F")]
    ItemHasBeenSold = 513,

    [Token(Token = "0x4009030")]
    NotEnoughSpaceForMoney = 518,

    [Token(Token = "0x4009031")]
    HTTPInvalidSSLCertificate = 526,

    [Token(Token = "0x4009032")]
    UnknownRagfairError = 550,

    [Token(Token = "0x4009033")]
    UnknownRagfairError2 = 551,

    [Token(Token = "0x4009034")]
    UnknownMatchMakerError = 600,

    [Token(Token = "0x4009035")]
    SessionParametersError = 601,

    [Token(Token = "0x4009036")]
    SessionLost = 602,

    [Token(Token = "0x4009037")]
    ProfileAlreadyInMatching = 603,

    [Token(Token = "0x4009038")]
    ServerNotRegistered = 604,

    [Token(Token = "0x4009039")]
    UnknownQuestError = 700,

    [Token(Token = "0x400903A")]
    QuestBadParam = 702,

    [Token(Token = "0x400903B")]
    QuestNotFound = 703,

    [Token(Token = "0x400903C")]
    QuestIsUnavailable = 704,

    [Token(Token = "0x400903D")]
    NoFreeSpaceForRewards = 705,

    [Token(Token = "0x400903E")]
    WrongQuestStatus = 706,

    [Token(Token = "0x400903F")]
    CantCompleteQuest = 707,

    [Token(Token = "0x4009040")]
    UnknownMailError = 900,

    [Token(Token = "0x4009041")]
    TooManyFriendRequests = 925,

    [Token(Token = "0x4009042")]
    UnknownScriptExecutionError = 1000,

    [Token(Token = "0x4009043")]
    UnknownRepairingError = 1200,

    [Token(Token = "0x4009044")]
    UnknownInsuranceError = 1300,

    [Token(Token = "0x4009045")]
    UnknownCurrencyExchangeError = 1400,

    [Token(Token = "0x4009046")]
    OfferNotFound = 1503,

    [Token(Token = "0x4009047")]
    NotEnoughSpace = 1505,

    [Token(Token = "0x4009048")]
    OfferOutOfStock = 1506,

    [Token(Token = "0x4009049")]
    OfferSold = 1507,

    [Token(Token = "0x400904A")]
    RagfairUnavailable = 1511,

    [Token(Token = "0x400904B")]
    BannedErrorCode = 1513,

    [Token(Token = "0x400904C")]
    InsufficientNumberInStock = 1516,

    [Token(Token = "0x400904D")]
    TooManyItemsToSell = 1517,

    [Token(Token = "0x400904E")]
    IncorrectClientPrice = 1519,

    [Token(Token = "0x400904F")]
    ExaminationFailed = 22001,

    [Token(Token = "0x4009050")]
    ItemAlreadyExamined = 22002,

    [Token(Token = "0x4009051")]
    UnknownNginxError = 9000,

    [Token(Token = "0x4009052")]
    ParseResponseError = 9001,

    [Token(Token = "0x4009053")]
    UnknownMatchmakerError = 503000,

    [Token(Token = "0x4009054")]
    UnknownGroupError = 502000,

    [Token(Token = "0x4009055")]
    GroupRequestNotFound = 502002,

    [Token(Token = "0x4009056")]
    GroupFull = 502004,

    [Token(Token = "0x4009057")]
    PlayerAlreadyInGroup = 502005,

    [Token(Token = "0x4009058")]
    PlayerNotInGroup = 502006,

    [Token(Token = "0x4009059")]
    PlayerNotLeader = 502007,

    [Token(Token = "0x400905A")]
    CantChangeReadyState = 502010,

    [Token(Token = "0x400905B")]
    PlayerForbiddenGroupInvites = 502011,

    [Token(Token = "0x400905C")]
    LeaderAlreadyReady = 502012,

    [Token(Token = "0x400905D")]
    GroupSendInviteError = 502013,

    [Token(Token = "0x400905E")]
    PlayerIsOffline = 502014,

    [Token(Token = "0x400905F")]
    PlayerIsNotSearchingForGroup = 502018,

    [Token(Token = "0x4009060")]
    PlayerTooManyPartyRequests = 502021,

    [Token(Token = "0x4009061")]
    PlayerIsInRegularMode = 502032,

    [Token(Token = "0x4009062")]
    PlayerIsInPveMode = 502033,

    [Token(Token = "0x4009063")]
    PlayerAlreadyLookingForGame = 503001,

    [Token(Token = "0x4009064")]
    PlayerInRaid = 503002,

    [Token(Token = "0x4009065")]
    LimitForPresetsReached = 504001,

    [Token(Token = "0x4009066")]
    SteamSyncPrivateProfile = 504004,

    [Token(Token = "0x4009067")]
    PlayerProfileNotFound = 505001,

    [Token(Token = "0x4009068")]
    NoArenaSync = 507006,

    [Token(Token = "0x4009069")]
    RagfairSearchError = 517001,
}

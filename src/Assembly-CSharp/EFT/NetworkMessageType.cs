// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x20016E2")]
public enum NetworkMessageType : short
{
    [Token(Token = "0x400889A")]
    None = 0,

    [Token(Token = "0x400889B")]
    Connect = 1,

    [Token(Token = "0x400889C")]
    Disconnect = 5,

    [Token(Token = "0x400889D")]
    MsgTypeRpcStartAuthority = 32,

    [Token(Token = "0x400889E")]
    MsgTypeRpcGameSpawned = 33,

    [Token(Token = "0x400889F")]
    MsgTypeRpcGameMatching = 34,

    [Token(Token = "0x40088A0")]
    MsgTypeRpcGameStarting = 35,

    [Token(Token = "0x40088A1")]
    MsgTypeRpcGameStartingWithTeleport = 36,

    [Token(Token = "0x40088A2")]
    MsgTypeRpcGameStarted = 37,

    [Token(Token = "0x40088A3")]
    MsgTypeRpcGameRestarting = 38,

    [Token(Token = "0x40088A4")]
    MsgTypeRpcGameRestarted = 39,

    [Token(Token = "0x40088A5")]
    MsgTypeRpcGameStopping = 40,

    [Token(Token = "0x40088A6")]
    MsgTypeRpcGameStopped = 41,

    [Token(Token = "0x40088A7")]
    MsgTypeRpcGameOverSaveStatus = 42,

    [Token(Token = "0x40088A8")]
    MsgTypeRpcSyncGameTime = 43,

    [Token(Token = "0x40088A9")]
    MsgTypeRpcDevelopSendBotData = 44,

    [Token(Token = "0x40088AA")]
    MsgTypeRpcDevelopSendBotDataZone = 45,

    [Token(Token = "0x40088AB")]
    MsgTypeRpcDevelopSendBotDataGroups = 46,

    [Token(Token = "0x40088AC")]
    MsgTypeRpcDevelopSendBotDataProfiles = 47,

    [Token(Token = "0x40088AD")]
    MsgTypeRpcSoftStopNotification = 48,

    [Token(Token = "0x40088AE")]
    MsgTypeRpcStartDisconnectionProcedure = 49,

    [Token(Token = "0x40088AF")]
    MsgTypeRpcVoipAbuseNotification = 50,

    [Token(Token = "0x40088B0")]
    MsgTypeRpcAirdropContainerData = 51,

    [Token(Token = "0x40088B1")]
    MsgTypeRpcMineDirectionExplosion = 52,

    [Token(Token = "0x40088B2")]
    MsgTypeRpcSuccessAirdropFlareEvent = 53,

    [Token(Token = "0x40088B3")]
    MsgTypeRpcBufferZoneData = 54,

    [Token(Token = "0x40088B4")]
    MsgTypeRpcSendClientRadioTransmitterData = 55,

    [Token(Token = "0x40088B5")]
    MsgTypeRpcSendObserverRadioTransmitterData = 56,

    [Token(Token = "0x40088B6")]
    MsgTypeRpcSendTraderServicesData = 57,

    [Token(Token = "0x40088B7")]
    MsgTypeRpcSyncLighthouseTraderZoneData = 58,

    [Token(Token = "0x40088B8")]
    MsgTypeRpcSendCompletedAchievementsData = 59,

    [Token(Token = "0x40088B9")]
    MsgTypeRpcReceiveProfile = 60,

    [Token(Token = "0x40088BA")]
    MsgTypeRpcReceiveArtilleryShellingData = 61,

    [Token(Token = "0x40088BB")]
    MsgTypeRpcSendArtilleryZoneData = 62,

    [Token(Token = "0x40088BC")]
    MsgTypeRpcSendLeftHandData = 63,

    [Token(Token = "0x40088BD")]
    MsgTypeCmdStartAuthority = 64,

    [Token(Token = "0x40088BE")]
    MsgTypeCmdSpawn = 65,

    [Token(Token = "0x40088BF")]
    MsgTypeCmdRespawn = 66,

    [Token(Token = "0x40088C0")]
    MsgTypeCmdStartGame = 67,

    [Token(Token = "0x40088C1")]
    MsgTypeCmdStartGameAfterTeleport = 68,

    [Token(Token = "0x40088C2")]
    MsgTypeCmdRestartGameInitiate = 69,

    [Token(Token = "0x40088C3")]
    MsgTypeCmdRestartGame = 70,

    [Token(Token = "0x40088C4")]
    MsgTypeCmdGameStarted = 71,

    [Token(Token = "0x40088C5")]
    MsgTypeCmdStopGame = 72,

    [Token(Token = "0x40088C6")]
    MsgTypeCmdSyncGameTime = 73,

    [Token(Token = "0x40088C7")]
    MsgTypeCmdDisconnectAcceptedOnClient = 74,

    [Token(Token = "0x40088C8")]
    MsgTypeCmdWorldSpawnConfirm = 75,

    [Token(Token = "0x40088C9")]
    MsgTypeCmdSpawnConfirm = 76,

    [Token(Token = "0x40088CA")]
    MsgTypeCmdReportVoipAbuse = 77,

    [Token(Token = "0x40088CB")]
    MsgTypeCmdPlayerEffectsPause = 78,

    [Token(Token = "0x40088CC")]
    MsgTypeCmdOnPlayerKeeperStatisticsChanged = 79,

    [Token(Token = "0x40088CD")]
    MsgTypeCmdGetRadiotransmitterData = 80,

    [Token(Token = "0x40088CE")]
    MsgTypeCmdGetTraderServicesData = 81,

    [Token(Token = "0x40088CF")]
    MsgTypeCmdRequestProfile = 82,

    [Token(Token = "0x40088D0")]
    MsgTypeCmdSyncEffects = 83,

    [Token(Token = "0x40088D1")]
    MsgTypeAccept = 84,

    [Token(Token = "0x40088D2")]
    MsgTypeReject = 85,

    [Token(Token = "0x40088D3")]
    MsgTypeResources = 86,

    [Token(Token = "0x40088D4")]
    MsgTypeTotalProgress = 87,

    [Token(Token = "0x40088D5")]
    MsgTypeProgress = 88,

    [Token(Token = "0x40088D6")]
    MsgWorldSpawn = 89,

    [Token(Token = "0x40088D7")]
    MsgWorldSpawnLoot = 90,

    [Token(Token = "0x40088D8")]
    MsgPlayerSpawn = 91,

    [Token(Token = "0x40088D9")]
    MsgPlayerSpawnProfileChunk = 92,

    [Token(Token = "0x40088DA")]
    MsgObserverDespawn = 93,

    [Token(Token = "0x40088DB")]
    MsgTypeCreateCorpse = 94,

    [Token(Token = "0x40088DC")]
    MsgAnticheatPacket = 95,

    [Token(Token = "0x40088DD")]
    MsgTypeChannelData = 96,

    [Token(Token = "0x40088DE")]
    MessageTypeSpawnObservedPlayer = 97,

    [Token(Token = "0x40088DF")]
    MessageTypeSpawnObservedPlayers = 98,

    [Token(Token = "0x40088E0")]
    MessageTypeSnapshotObservedPlayers = 99,

    [Token(Token = "0x40088E1")]
    MessageTypeCommandsObservedPlayers = 100,

    [Token(Token = "0x40088E2")]
    MessageTypeFramerate = 101,

    [Token(Token = "0x40088E3")]
    MessageTypeSnapShotVehicles = 102,

    [Token(Token = "0x40088E4")]
    MsgTypeTrace = 103,

    [Token(Token = "0x40088E5")]
    MsgTypeTraceWithCode = 104,

    [Token(Token = "0x40088E6")]
    MsgTypeTraceError = 105,

    [Token(Token = "0x40088E7")]
    MsgTypeTraceErrorWithCode = 106,

    [Token(Token = "0x40088E8")]
    MsgTypeWorldSynchronization = 107,

    [Token(Token = "0x40088E9")]
    MsgTypePlayerSynchronization = 108,

    [Token(Token = "0x40088EA")]
    MsgTypeFastPlayerSynchronization = 109,

    [Token(Token = "0x40088EB")]
    CommonEvent = 110,

    [Token(Token = "0x40088EC")]
    MsgTypeGetNewQuestTemplates = 111,

    [Token(Token = "0x40088ED")]
    MsgTypeConfirmQuestTemplates = 112,

    [Token(Token = "0x40088EE")]
    MsgTypeAcceptOnReconnect = 113,

    [Token(Token = "0x40088EF")]
    MsgTypeRaidDialogEntryOccupancySync = 114,

    [Token(Token = "0x40088F0")]
    MsgTypeRpcSyncWeaponData = 115,

    [Token(Token = "0x40088F1")]
    MsgTypeVolumetricSystemInitialState = 116,

    [Token(Token = "0x40088F2")]
    MsgWorldSyncAbles = 117,

    [Token(Token = "0x40088F3")]
    MessageTypeSpectatorSnapshotObservedPlayers = 118,

    [Token(Token = "0x40088F4")]
    MessageTypeSpectatorCommandsObservedPlayers = 119,
}

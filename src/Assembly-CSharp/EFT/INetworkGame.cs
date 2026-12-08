// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Network;
using EFT.Weather;
using Il2CppDummyDll;
using Mirror;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2002077")]
internal interface INetworkGame
{
    [Token(Token = "0x17001E3B")]
    GameDateTime GameDateTime
    {
        [Token(Token = "0x600D121")]
        get;
    }

    [Token(Token = "0x17001E3C")]
    string LocationId
    {
        [Token(Token = "0x600D122")]
        get;
    }

    [Token(Token = "0x17001E3D")]
    Transform Transform
    {
        [Token(Token = "0x600D123")]
        get;
    }

    [Token(Token = "0x17001E3E")]
    IClientSession BackEndSession
    {
        [Token(Token = "0x600D124")]
        get;
    }

    [Token(Token = "0x600D120")]
    Task Run(
        INetworkGameSession session,
        bool canRestart,
        GameDateTime gameDateTime,
        IDictionary<string, int> interactables,
        ResourceKey[] prefabs,
        string[] customizations,
        WeatherNode[] weathers,
        ESeason season,
        bool snowWetRendererDisabled,
        SeasonsSettings seasonsSettings,
        float fixedDeltaTime,
        bool speedLimitsEnabled,
        SpeedLimiter.Config speedLimits,
        bool fastReconnect,
        [Optional] VoipSettings voipSettings
    );

    [Token(Token = "0x600D125")]
    void Stop();

    [Token(Token = "0x600D126")]
    void Abort(string error);

    [Token(Token = "0x600D127")]
    Task WorldSpawn(NetworkMessage message);

    [Token(Token = "0x600D128")]
    void ReceiveWorldSyncAbles(NetworkMessage message);

    [Token(Token = "0x600D129")]
    void WorldSpawnLoot(NetworkMessage message);

    [Token(Token = "0x600D12A")]
    void PlayerSpawn(NetworkReader reader, Callback<int> callback);

    [Token(Token = "0x600D12B")]
    void ObserverDespawn(NetworkReader reader, Callback<int> callback);

    [Token(Token = "0x600D12C")]
    void Spawn();

    [Token(Token = "0x600D12D")]
    Task GameSpawned();

    [Token(Token = "0x600D12E")]
    void GameMatching(float playersReady, float playersToWait, float secondsLeftToStart, float maxWaitSeconds);

    [Token(Token = "0x600D12F")]
    void GameStarting(int seconds);

    [Token(Token = "0x600D130")]
    void GameStartingWithTeleport(Vector3 position, int exfiltrationId, string entryPoint);

    [Token(Token = "0x600D131")]
    void GameStarted(float pastTime, int sessionSeconds);

    [Token(Token = "0x600D132")]
    void GameRestarting();

    [Token(Token = "0x600D133")]
    void GameRestarted();

    [Token(Token = "0x600D134")]
    void GameStopping();

    [Token(Token = "0x600D135")]
    void GameStopped(ExitStatus exitStatus, TimeSpan playTime);

    [Token(Token = "0x600D136")]
    void GameOverSaveStatus(RpcGameOverSaveStatusMessage gameOverSaveStatusMessage);

    [Token(Token = "0x600D137")]
    void SoftStopNotification(TimeSpan sessionTime);

    [Token(Token = "0x600D138")]
    void GetRadioTransmitterData(string profileID);

    [Token(Token = "0x600D139")]
    void GetTraderServicesData(string profileID, string traderId);

    [Token(Token = "0x600D13A")]
    void ReceiveRaidDialogEntryOccupancySync(string pointId, int occupantRaidID);

    [Token(Token = "0x600D13B")]
    void OnDisconnectStatusAccepted(DisconnectionReason disconnectionReason);

    [Token(Token = "0x600D13C")]
    void VoipAbuseNotification();

    [Token(Token = "0x600D13D")]
    void ParseMineExplosionData(byte[] data);

    [Token(Token = "0x600D13E")]
    void ParseAirdropContainerData(byte[] data);

    [Token(Token = "0x600D13F")]
    void AirdropFlareSuccessEvent(bool canSendAirdrop);

    [Token(Token = "0x600D140")]
    void ParseBufferZoneData(byte[] data);

    [Token(Token = "0x600D141")]
    void ReceiveClientRadioTransmitterData(RadioTransmitterData data);

    [Token(Token = "0x600D142")]
    void ReceiveObserverRadioTransmitterData(RadioTransmitterData data);

    [Token(Token = "0x600D143")]
    void ReceiveTraderServicesData(byte[] packet);

    [Token(Token = "0x600D144")]
    void ReceiveLighthouseTraderZoneData(LighthouseTraderZoneData data);

    [Token(Token = "0x600D145")]
    void ReceiveCompletedAchievementsData(CompletedAchievementConditionsData data);

    [Token(Token = "0x600D146")]
    void ReceiveLeftHandData(RpcSendLeftHandDataMessage.LeftHandData data);

    [Token(Token = "0x600D147")]
    void ParseCreateCorpseData(byte[] data);

    [Token(Token = "0x600D148")]
    void SendCommonEventData(ArraySegment<byte> segment);

    [Token(Token = "0x600D149")]
    void GetNewQuestTemplates(byte[] data);

    [Token(Token = "0x600D14A")]
    void ConfirmQuestTemplates(string profileID, string error);

    [Token(Token = "0x600D14B")]
    void RecieveSyncWeaponData(ItemDescriptor weapon);

    [Token(Token = "0x600D14C")]
    void ReceiveVolumetricSystemInitialState(NetworkMessage message);

    [Token(Token = "0x600D14D")]
    void SyncEffects(string profileId);

    [Token(Token = "0x600D14E")]
    void BeginChunkedPlayerSpawnProfile(ClientPlayer player, byte[] messageTail, ClientPlayer.ChunkedProfileSpawnParameters parameters);

    [Token(Token = "0x600D14F")]
    void ReceivePlayerSpawnProfileChunk(NetworkMessage networkMessage);
}

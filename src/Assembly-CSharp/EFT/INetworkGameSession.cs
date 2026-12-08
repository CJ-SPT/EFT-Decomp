// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2002078")]
public interface INetworkGameSession : IAbstractSession
{
    [Token(Token = "0x17001E3F")]
    bool ObserveOnly
    {
        [Token(Token = "0x600D150")]
        get;
    }

    [Token(Token = "0x600D151")]
    void Spawn();

    [Token(Token = "0x600D152")]
    void Respawn();

    [Token(Token = "0x600D153")]
    void StartGame();

    [Token(Token = "0x600D154")]
    void StartGameAfterTeleport();

    [Token(Token = "0x600D155")]
    void RestartGameInitiate();

    [Token(Token = "0x600D156")]
    void RestartGame();

    [Token(Token = "0x600D157")]
    void GameStarted();

    [Token(Token = "0x600D158")]
    void StopGame();

    [Token(Token = "0x600D159")]
    void PrepareForPostRaid(float disconnectDelay);

    [Token(Token = "0x600D15A")]
    void ReportVoipAbuse();

    [Token(Token = "0x600D15B")]
    void PlayerEffectsPause(string playerProfileID, bool isPaused);

    [Token(Token = "0x600D15C")]
    void CmdGetRadiotransmitterData(string playerProfileID);

    [Token(Token = "0x600D15D")]
    void CmdGetTraderServicesData(string playerProfileID, string traderId);

    [Token(Token = "0x600D15E")]
    void OnPlayerNpcStatisticsChanged(string playerProfileID, string statisticsType, int valueToSet);

    [Token(Token = "0x600D15F")]
    void CmdConfirmQuestTemplates(string playerProfileID, string error);

    [Token(Token = "0x600D160")]
    void CmdSyncEffects(string profileId);
}

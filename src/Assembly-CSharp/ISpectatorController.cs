// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using EFT.NextObservedPlayer;
using Il2CppDummyDll;

[Token(Token = "0x2000975")]
public interface ISpectatorController
{
    [Token(Token = "0x2000976")]
    public delegate void SpectatorChangedDelegate(
        int raidId,
        Dictionary<EBodyPart, float> health,
        Dictionary<EffectOnPlayerStatusCommandMessage.EHealthEffectType, int> healthEffects
    );

    [Token(Token = "0x2000977")]
    public delegate void SpectatorHealthChangedDelegate(int raidId, EBodyPart bodyPart, float health);

    [Token(Token = "0x2000978")]
    public delegate void SpectatorHealthEffectDisplayChangedDelegate(
        int raidId,
        bool clear,
        EffectOnPlayerStatusCommandMessage.EHealthEffectType effect,
        int count
    );

    [Token(Token = "0x2000979")]
    public delegate void WhiteNoiseEffectStatusChangedDelegate(bool enable);

    [Token(Token = "0x200097A")]
    public delegate void TeammateDeathDelegate(int raidId);

    [Token(Token = "0x140000CC")]
    event SpectatorChangedDelegate OnSpectatorChange;

    [Token(Token = "0x140000CD")]
    event SpectatorHealthEffectDisplayChangedDelegate OnHealthEffectDisplayChanged;

    [Token(Token = "0x140000CE")]
    event SpectatorHealthChangedDelegate OnSpectatorHealthChange;

    [Token(Token = "0x140000CF")]
    event TeammateDeathDelegate OnTeammateDeath;

    [Token(Token = "0x140000D0")]
    event WhiteNoiseEffectStatusChangedDelegate OnWhiteNoiseEffectStatusChanged;

    [Token(Token = "0x6004464")]
    bool IsTeammateAlive(int raidId);

    [Token(Token = "0x6004465")]
    bool TryGetPlayerIcon(int raidId, out PlayerIconRequest iconRequest);

    [Token(Token = "0x6004466")]
    void StopSpectating();

    [Token(Token = "0x6004467")]
    void ResetCameraEffects();

    [Token(Token = "0x6004468")]
    bool GetWhiteNoiseStatus(int raidId);

    [Token(Token = "0x6004469")]
    IReadOnlyDictionary<EffectOnPlayerStatusCommandMessage.EHealthEffectType, int> GetHealthStatus(int raidId);
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Threading;
using System.Threading.Tasks;
using EFT;
using Il2CppDummyDll;

[Token(Token = "0x2000815")]
public interface IBotCreator
{
    [Token(Token = "0x1700096A")]
    int BotsLoading
    {
        [Token(Token = "0x6003951")]
        get;
    }

    [Token(Token = "0x1700096B")]
    bool StartProfilesLoaded
    {
        [Token(Token = "0x6003952")]
        get;
    }

    [Token(Token = "0x1700096C")]
    int BundlesLoading
    {
        [Token(Token = "0x6003953")]
        get;
    }

    [Token(Token = "0x6003954")]
    Task<Profile> GenerateProfile(BotCreationData data, CancellationToken cancellationToken, bool withDelete);

    [Token(Token = "0x6003955")]
    Task ActivateBot(
        BotCreationData data,
        BotZone zone,
        BotSpawnBossAndGroupParams shallBeGroup,
        Func<BotOwner, BotZone, BotSpawnBossAndGroupParams, BotsGroup> groupAction,
        Action<BotOwner> callback,
        CancellationToken cancellationToken
    );

    [Token(Token = "0x6003956")]
    Task ActivateBot(
        Profile profile,
        PositionNote position,
        BotZone zone,
        BotSpawnBossAndGroupParams shallBeGroup,
        Func<BotOwner, BotZone, BotSpawnBossAndGroupParams, BotsGroup> groupAction,
        Action<BotOwner> callback,
        CancellationToken cancellationToken
    );

    [Token(Token = "0x6003957")]
    void FillBackupProfilesData(DebugBotProfilesStructContainer resultCache);

    [Token(Token = "0x6003958")]
    void AddToTargetBackup(BotDifficulty difficulty, WildSpawnType role, int count);
}

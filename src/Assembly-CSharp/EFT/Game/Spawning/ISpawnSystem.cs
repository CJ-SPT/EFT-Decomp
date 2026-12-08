// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Game.Spawning;

[Token(Token = "0x2003236")]
public interface ISpawnSystem
{
    [Token(Token = "0x170030ED")]
    AbstractLogger Logger
    {
        [Token(Token = "0x60130D7")]
        get;
    }

    [Token(Token = "0x60130D8")]
    [NotNull]
    ISpawnPoint SelectSpawnPoint(
        ESpawnCategory category,
        EPlayerSide side,
        [Optional] [CanBeNull] string groupId,
        [Optional] [CanBeNull] string teamId,
        [Optional] [CanBeNull] IPlayer person,
        [Optional] [CanBeNull] string infiltration,
        [Optional] [CanBeNull] string profileId
    );

    [Token(Token = "0x60130D9")]
    [NotNull]
    ISpawnPoint SelectPlayerSavageSpawn(
        ESpawnCategory category,
        [Optional] [CanBeNull] string groupId,
        [Optional] [CanBeNull] string teamId,
        [Optional] [CanBeNull] IPlayer person,
        [Optional] [CanBeNull] string zoneName,
        [Optional] [CanBeNull] string profileId
    );

    [Token(Token = "0x60130DA")]
    [NotNull]
    List<ISpawnPoint> SelectAISpawnPoints(
        [NotNull] BotCreationData profileData,
        [NotNull] BotZone zone,
        int maxCount,
        [Optional] [CanBeNull] Vector3? closestBossPos,
        [Optional] [DefaultParameterValue(1)] ActionIfNotEnoughPoints mode,
        [Optional] List<BotBossSpawn.BossSpawnProcess> spawnProcess
    );

    [Token(Token = "0x60130DB")]
    bool ValidateSpawnPosition(ref Vector3 position, [NotNull] BotZone zone, [NotNull] IPlayer person, [NotNull] BotCreationData data);

    [Token(Token = "0x60130DC")]
    bool CheckFarthestFromOtherPlayers([NotNull] IPlayer player);

    [Token(Token = "0x60130DD")]
    void Dispose();

    [Token(Token = "0x60130DE")]
    void Validate();

    [Token(Token = "0x60130DF")]
    bool TryGetSpawnPointById(string id, out ISpawnPoint spawnPoint);

    [Token(Token = "0x60130E0")]
    bool IsValidSpawn(ISpawnPoint spawnPoint, [NotNull] BotCreationData profileData, float time);
}

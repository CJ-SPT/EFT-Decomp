// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Game.Spawning;

[Token(Token = "0x200322F")]
public interface IBotZoneCollection
{
    [Token(Token = "0x60130B4")]
    [NotNull]
    IEnumerable<string> ZoneNames(bool canBeSnipe = false);

    [Token(Token = "0x60130B5")]
    [NotNull]
    ISpawnPoint[] ZoneSpawnPoints(string zoneName);

    [Token(Token = "0x60130B6")]
    [NotNull]
    ISpawnPoint[] AllZonesSpawnPoints(bool canBeSnipe = false);

    [Token(Token = "0x60130B7")]
    [CanBeNull]
    Vector3? GetBossPosition(BotZone zone, [Optional] Vector3? closestBossPos);
}

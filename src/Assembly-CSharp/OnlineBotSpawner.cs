// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.Game.Spawning;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x200081B")]
public class OnlineBotSpawner : BotSpawner
{
    [Token(Token = "0x6003990")]
    [Address(RVA = "0x1C97800", Offset = "0x1C96200", VA = "0x181C97800")]
    public OnlineBotSpawner(
        [NotNull] IBotCreator botCreator,
        [NotNull] IBotGame game,
        [NotNull] BotZone[] botZones,
        [NotNull] BotsList bots,
        [NotNull] ISpawnSystem spawnSystem,
        int maxBots,
        bool freeForAll,
        [NotNull] Dictionary<PatrolPoint, BotZone> allZonesPatrols,
        string openZones
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003990 token=0x6003990 RVA=0x1C97800");
    }

    [Token(Token = "0x6003991")]
    [Address(RVA = "0x1C98450", Offset = "0x1C96E50", VA = "0x181C98450", Slot = "5")]
    protected override SimpleBotSpawnDelayModel TrySpawnFreeInner(
        BotCreationData data,
        bool newWave,
        Action<SimpleBotSpawnDelayModel> callback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003991 token=0x6003991 RVA=0x1C98450");
    }

    [Token(Token = "0x6003992")]
    [Address(RVA = "0x1C998F0", Offset = "0x1C982F0", VA = "0x181C998F0")]
    private Dictionary<BotZone, int> GetFreePlacesAtZones(bool isSniper, out int totalSum)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003992 token=0x6003992 RVA=0x1C998F0");
    }
}

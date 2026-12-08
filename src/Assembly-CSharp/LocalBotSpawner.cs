// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.Game.Spawning;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x200081A")]
public class LocalBotSpawner : BotSpawner
{
    [Token(Token = "0x600398E")]
    [Address(RVA = "0x1C97800", Offset = "0x1C96200", VA = "0x181C97800")]
    public LocalBotSpawner(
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
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600398E token=0x600398E RVA=0x1C97800");
    }

    [Token(Token = "0x600398F")]
    [Address(RVA = "0x1C97820", Offset = "0x1C96220", VA = "0x181C97820", Slot = "5")]
    protected override SimpleBotSpawnDelayModel TrySpawnFreeInner(
        BotCreationData data,
        bool newWave,
        Action<SimpleBotSpawnDelayModel> callback
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600398F token=0x600398F RVA=0x1C97820");
    }
}

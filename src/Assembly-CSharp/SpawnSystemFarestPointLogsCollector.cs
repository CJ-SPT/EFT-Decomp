// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Text;
using EFT.Game.Spawning;
using Il2CppDummyDll;

[Token(Token = "0x2000848")]
public class SpawnSystemFarestPointLogsCollector
{
    [Token(Token = "0x4002FF8")]
    [FieldOffset(Offset = "0x10")]
    public bool Inited;

    [Token(Token = "0x4002FF9")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<FarestListDebug> _listfarestListDebug;

    [Token(Token = "0x4002FFA")]
    [FieldOffset(Offset = "0x20")]
    private FarestListDebug _resultFarset;

    [Token(Token = "0x4002FFB")]
    [FieldOffset(Offset = "0x28")]
    private bool _calcFarestFromPlayer;

    [Token(Token = "0x4002FFC")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<ISpawnPoint, bool> _collectionsOccupiedPoints;

    [Token(Token = "0x4002FFD")]
    [FieldOffset(Offset = "0x38")]
    private ISpawnPoint _finalNoValidRandom;

    [Token(Token = "0x6003AD0")]
    [Address(RVA = "0x1CAA6E0", Offset = "0x1CA90E0", VA = "0x181CAA6E0")]
    public StringBuilder DebugInfo()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AD0 token=0x6003AD0 RVA=0x1CAA6E0");
    }

    [Token(Token = "0x6003AD1")]
    [Address(RVA = "0x1CAAF30", Offset = "0x1CA9930", VA = "0x181CAAF30")]
    public void StartCalcFarthestFromPlayers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AD1 token=0x6003AD1 RVA=0x1CAAF30");
    }

    [Token(Token = "0x6003AD2")]
    [Address(RVA = "0x1CAAF40", Offset = "0x1CA9940", VA = "0x181CAAF40")]
    public void AddFarthestFromPlayersResult(ISpawnPoint rnd, float dist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AD2 token=0x6003AD2 RVA=0x1CAAF40");
    }

    [Token(Token = "0x6003AD3")]
    [Address(RVA = "0x1CAB000", Offset = "0x1CA9A00", VA = "0x181CAB000")]
    public void AddFarthestFromPlayers(ISpawnPoint spawnPoint, float sqrDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AD3 token=0x6003AD3 RVA=0x1CAB000");
    }

    [Token(Token = "0x6003AD4")]
    [Address(RVA = "0x1CAB0E0", Offset = "0x1CA9AE0", VA = "0x181CAB0E0")]
    public void AddNotOccupied(ISpawnPoint point, bool isNotOccupied)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AD4 token=0x6003AD4 RVA=0x1CAB0E0");
    }

    [Token(Token = "0x6003AD5")]
    [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
    public void AddFinalNoValiedRandom(ISpawnPoint spawnPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AD5 token=0x6003AD5 RVA=0x72C160");
    }

    [Token(Token = "0x6003AD6")]
    [Address(RVA = "0x1CAB200", Offset = "0x1CA9C00", VA = "0x181CAB200")]
    public SpawnSystemFarestPointLogsCollector()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AD6 token=0x6003AD6 RVA=0x1CAB200");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT;
using EFT.Game.Spawning;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000846")]
public class SpawnSystemDebugCollector
{
    [Token(Token = "0x4002FE6")]
    [FieldOffset(Offset = "0x10")]
    private List<SpawnPointDebugStruct> active;

    [Token(Token = "0x4002FE7")]
    [FieldOffset(Offset = "0x18")]
    private readonly List<SpawnPointDebugStruct> listFirst;

    [Token(Token = "0x4002FE8")]
    [FieldOffset(Offset = "0x20")]
    private readonly List<SpawnPointDebugStruct> listSecond;

    [Token(Token = "0x4002FE9")]
    [FieldOffset(Offset = "0x28")]
    private bool _haveNotValidePoints;

    [Token(Token = "0x4002FEA")]
    [FieldOffset(Offset = "0x30")]
    private readonly Dictionary<string, CheckPoisitonDataCarePlayers> _dcCheckCarePlayers;

    [Token(Token = "0x4002FEB")]
    [FieldOffset(Offset = "0x38")]
    private CheckPoisitonDataCarePlayers _activeCarePLayersInfo;

    [Token(Token = "0x4002FEC")]
    [FieldOffset(Offset = "0x40")]
    private readonly ScavsTogetherDebug _scavsTogetherDebug;

    [Token(Token = "0x4002FED")]
    [FieldOffset(Offset = "0x48")]
    private readonly SpawnSystemFarestPointLogsCollector _farestPointLogsCollector;

    [Token(Token = "0x4002FEE")]
    [FieldOffset(Offset = "0x50")]
    private SpawnPointDebugStruct _curTestingPoint;

    [Token(Token = "0x4002FEF")]
    [FieldOffset(Offset = "0x58")]
    private ISpawnPoint _resultPoint;

    [Token(Token = "0x4002FF0")]
    [FieldOffset(Offset = "0x60")]
    private IEnumerable<ISpawnPoint> _resultPoints;

    [Token(Token = "0x4002FF1")]
    [FieldOffset(Offset = "0x68")]
    private readonly string _title;

    [Token(Token = "0x4002FF2")]
    [FieldOffset(Offset = "0x70")]
    private string _finishTitle;

    [Token(Token = "0x4002FF3")]
    [FieldOffset(Offset = "0x78")]
    private ISpawnPoint _lastRnd;

    [Token(Token = "0x6003AB0")]
    [Address(RVA = "0x1CA7980", Offset = "0x1CA6380", VA = "0x181CA7980")]
    public SpawnSystemDebugCollector(string title)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AB0 token=0x6003AB0 RVA=0x1CA7980");
    }

    [Token(Token = "0x6003AB1")]
    [Address(RVA = "0x1CA7EC0", Offset = "0x1CA68C0", VA = "0x181CA7EC0")]
    public void StartCheckCarePlayers(string spawnPointId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AB1 token=0x6003AB1 RVA=0x1CA7EC0");
    }

    [Token(Token = "0x6003AB2")]
    [Address(RVA = "0x1CA8080", Offset = "0x1CA6A80", VA = "0x181CA8080")]
    public void StartScavTogerther()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AB2 token=0x6003AB2 RVA=0x1CA8080");
    }

    [Token(Token = "0x6003AB3")]
    [Address(RVA = "0x1CA80A0", Offset = "0x1CA6AA0", VA = "0x181CA80A0")]
    public void StartCalcFarthestFromPlayers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AB3 token=0x6003AB3 RVA=0x1CA80A0");
    }

    [Token(Token = "0x6003AB4")]
    [Address(RVA = "0x1CA80C0", Offset = "0x1CA6AC0", VA = "0x181CA80C0")]
    public void Finish(string finishTitle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AB4 token=0x6003AB4 RVA=0x1CA80C0");
    }

    [Token(Token = "0x6003AB5")]
    [Address(RVA = "0x1CA81B0", Offset = "0x1CA6BB0", VA = "0x181CA81B0")]
    public void Finish(IEnumerable<ISpawnPoint> result, string finishTitle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AB5 token=0x6003AB5 RVA=0x1CA81B0");
    }

    [Token(Token = "0x6003AB6")]
    [Address(RVA = "0x1CA8310", Offset = "0x1CA6D10", VA = "0x181CA8310")]
    public void Finish(ISpawnPoint result, string finishTitle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AB6 token=0x6003AB6 RVA=0x1CA8310");
    }

    [Token(Token = "0x6003AB7")]
    [Address(RVA = "0x1CA8470", Offset = "0x1CA6E70", VA = "0x181CA8470")]
    public void NoValidPointsFirstIteration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AB7 token=0x6003AB7 RVA=0x1CA8470");
    }

    [Token(Token = "0x6003AB8")]
    [Address(RVA = "0x1CA84D0", Offset = "0x1CA6ED0", VA = "0x181CA84D0")]
    public void AddValidSpawnPoint(ISpawnPoint sp)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AB8 token=0x6003AB8 RVA=0x1CA84D0");
    }

    [Token(Token = "0x6003AB9")]
    [Address(RVA = "0x1CA8640", Offset = "0x1CA7040", VA = "0x181CA8640")]
    public void AddValidSpawnPointTime(ISpawnPoint sp, bool isValid, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AB9 token=0x6003AB9 RVA=0x1CA8640");
    }

    [Token(Token = "0x6003ABA")]
    [Address(RVA = "0x1CA8660", Offset = "0x1CA7060", VA = "0x181CA8660")]
    public void AddValidSpawnPointSide(ISpawnPoint sp, bool isValid, EPlayerSide? profileDataSide)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003ABA token=0x6003ABA RVA=0x1CA8660");
    }

    [Token(Token = "0x6003ABB")]
    [Address(RVA = "0x1CA8680", Offset = "0x1CA7080", VA = "0x181CA8680")]
    public void CarePlayersIsNull(string spawnPointId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003ABB token=0x6003ABB RVA=0x1CA8680");
    }

    [Token(Token = "0x6003ABC")]
    [Address(RVA = "0x1CA86A0", Offset = "0x1CA70A0", VA = "0x181CA86A0")]
    public void CheckPlayer(string spawnPointId, int playerId, Vector3 playerPosition, ISpawnPointCollider spawnPointCollider, bool contain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003ABC token=0x6003ABC RVA=0x1CA86A0");
    }

    [Token(Token = "0x6003ABD")]
    [Address(RVA = "0x1CA87E0", Offset = "0x1CA71E0", VA = "0x181CA87E0")]
    public void CheckDist(
        string spawnPointId,
        int playerId,
        Vector3 playerPosition,
        Vector3 spawnPointPosition,
        float sDist,
        float distanceSqr
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003ABD token=0x6003ABD RVA=0x1CA87E0");
    }

    [Token(Token = "0x6003ABE")]
    [Address(RVA = "0x1CA88D0", Offset = "0x1CA72D0", VA = "0x181CA88D0")]
    public void CarePlayersIsGood(string spawnPointId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003ABE token=0x6003ABE RVA=0x1CA88D0");
    }

    [Token(Token = "0x6003ABF")]
    [Address(RVA = "0x1CA88F0", Offset = "0x1CA72F0", VA = "0x181CA88F0")]
    public void AddFarthestFromPlayersResult(ISpawnPoint rnd, float dist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003ABF token=0x6003ABF RVA=0x1CA88F0");
    }

    [Token(Token = "0x6003AC0")]
    [Address(RVA = "0x1CA89D0", Offset = "0x1CA73D0", VA = "0x181CA89D0")]
    public void AddFarthestFromPlayers(ISpawnPoint spawnPoint, float sqrDistance)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AC0 token=0x6003AC0 RVA=0x1CA89D0");
    }

    [Token(Token = "0x6003AC1")]
    [Address(RVA = "0x1CA8AC0", Offset = "0x1CA74C0", VA = "0x181CA8AC0")]
    public void AddNotOccupied(ISpawnPoint point, bool isNotOccupied)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AC1 token=0x6003AC1 RVA=0x1CA8AC0");
    }

    [Token(Token = "0x6003AC2")]
    [Address(RVA = "0x1CA8BF0", Offset = "0x1CA75F0", VA = "0x181CA8BF0")]
    public void AddFinalNoValiedRandom(ISpawnPoint spawnPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AC2 token=0x6003AC2 RVA=0x1CA8BF0");
    }

    [Token(Token = "0x6003AC3")]
    [Address(RVA = "0x8D1B40", Offset = "0x8D0540", VA = "0x1808D1B40")]
    public void HaveValidPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AC3 token=0x6003AC3 RVA=0x8D1B40");
    }

    [Token(Token = "0x6003AC4")]
    [Address(RVA = "0x1CA8C60", Offset = "0x1CA7660", VA = "0x181CA8C60")]
    public void GroupPlayerIsNull(ISpawnPoint spawnPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AC4 token=0x6003AC4 RVA=0x1CA8C60");
    }

    [Token(Token = "0x6003AC5")]
    [Address(RVA = "0x1CA8CD0", Offset = "0x1CA76D0", VA = "0x181CA8CD0")]
    public void SetGroupCenter(Vector3 groupCenterPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AC5 token=0x6003AC5 RVA=0x1CA8CD0");
    }

    [Token(Token = "0x6003AC6")]
    [Address(RVA = "0x1CA8D40", Offset = "0x1CA7740", VA = "0x181CA8D40")]
    public void CheckValidPoints(ISpawnPoint validPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AC6 token=0x6003AC6 RVA=0x1CA8D40");
    }

    [Token(Token = "0x6003AC7")]
    [Address(RVA = "0x1CA8EC0", Offset = "0x1CA78C0", VA = "0x181CA8EC0")]
    public void CheckValidPointsIsOccupied(bool notOccupied)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AC7 token=0x6003AC7 RVA=0x1CA8EC0");
    }

    [Token(Token = "0x6003AC8")]
    [Address(RVA = "0x1CA8EF0", Offset = "0x1CA78F0", VA = "0x181CA8EF0")]
    public void CheckValidPointsSDist(float sDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AC8 token=0x6003AC8 RVA=0x1CA8EF0");
    }

    [Token(Token = "0x6003AC9")]
    [Address(RVA = "0x1CA8F20", Offset = "0x1CA7920", VA = "0x181CA8F20")]
    public void SetClosest(ISpawnPoint closest, float tmpDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AC9 token=0x6003AC9 RVA=0x1CA8F20");
    }

    [Token(Token = "0x6003ACA")]
    [Address(RVA = "0x1CA8F90", Offset = "0x1CA7990", VA = "0x181CA8F90")]
    public void SetValid(bool isValid)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003ACA token=0x6003ACA RVA=0x1CA8F90");
    }

    [Token(Token = "0x6003ACB")]
    [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
    public void LastRandom(ISpawnPoint lastRnd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003ACB token=0x6003ACB RVA=0x722910");
    }

    [Token(Token = "0x6003ACC")]
    [Address(RVA = "0x1CA8FB0", Offset = "0x1CA79B0", VA = "0x181CA8FB0")]
    private void PrintTask()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003ACC token=0x6003ACC RVA=0x1CA8FB0");
    }

    [Token(Token = "0x6003ACD")]
    [Address(RVA = "0x1CA9000", Offset = "0x1CA7A00", VA = "0x181CA9000")]
    private void PrintLogs()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003ACD token=0x6003ACD RVA=0x1CA9000");
    }
}

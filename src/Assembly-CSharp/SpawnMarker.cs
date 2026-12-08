// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.Game.Spawning;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000849")]
public sealed class SpawnMarker : MonoBehaviour
{
    [Token(Token = "0x4002FFE")]
    [FieldOffset(Offset = "0x20")]
    public ESpawnCategory Category;

    [Token(Token = "0x4002FFF")]
    [FieldOffset(Offset = "0x24")]
    public EPlayerSide Side;

    [Token(Token = "0x4003000")]
    [FieldOffset(Offset = "0x28")]
    public string GroupId;

    [Token(Token = "0x4003001")]
    [FieldOffset(Offset = "0x30")]
    public string Infiltration;

    [Token(Token = "0x4003002")]
    [FieldOffset(Offset = "0x38")]
    public string BotZoneName;

    [Token(Token = "0x4003003")]
    [FieldOffset(Offset = "0x40")]
    public SpawnPointMarker SpawnPointMarker;

    [Token(Token = "0x6003AD7")]
    [Address(RVA = "0x1CAB360", Offset = "0x1CA9D60", VA = "0x181CAB360")]
    public static SpawnMarker Create(
        SpawnPointMarker spawnPointMarker,
        ESpawnCategory category,
        EPlayerSide side,
        string groupId,
        string infiltration,
        string botZoneName
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AD7 token=0x6003AD7 RVA=0x1CAB360");
    }

    [Token(Token = "0x6003AD8")]
    [Address(RVA = "0x1CAB830", Offset = "0x1CAA230", VA = "0x181CAB830")]
    public static SpawnMarker Create(
        ISpawnPoint spawnPoint,
        ESpawnCategory category,
        EPlayerSide side,
        string groupId,
        string infiltration,
        string botZoneName
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AD8 token=0x6003AD8 RVA=0x1CAB830");
    }

    [Token(Token = "0x6003AD9")]
    [Address(RVA = "0x1CABC70", Offset = "0x1CAA670", VA = "0x181CABC70")]
    private void OnDrawGizmos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003AD9 token=0x6003AD9 RVA=0x1CABC70");
    }

    [Token(Token = "0x6003ADA")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public SpawnMarker()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003ADA token=0x6003ADA RVA=0x6C3700");
    }
}

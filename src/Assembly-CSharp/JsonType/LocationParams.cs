// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT;
using EFT.Game.Spawning;
using EFT.Interactive;
using Il2CppDummyDll;

namespace JsonType;

[Token(Token = "0x200145B")]
public class LocationParams
{
    [Token(Token = "0x4007C19")]
    [FieldOffset(Offset = "0x10")]
    public string Id;

    [Token(Token = "0x4007C1A")]
    [FieldOffset(Offset = "0x18")]
    public long UnixDateTime;

    [Token(Token = "0x4007C1B")]
    [FieldOffset(Offset = "0x20")]
    public LootPointParameters[] Loot;

    [Token(Token = "0x4007C1C")]
    [FieldOffset(Offset = "0x28")]
    public SpawnPointParams[] SpawnPointParams;

    [Token(Token = "0x4007C1D")]
    [FieldOffset(Offset = "0x30")]
    public ExitTriggerSettings[] exits;

    [Token(Token = "0x4007C1E")]
    [FieldOffset(Offset = "0x38")]
    public DailyZoneData[] DailyQuestZones;

    [Token(Token = "0x4007C1F")]
    [FieldOffset(Offset = "0x40")]
    public LootableContainersGroupParams[] LootableContainersGroups;

    [Token(Token = "0x6008354")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public LocationParams()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008354 token=0x6008354 RVA=0x6C2000");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System.Collections.Generic;
using EFT.Game.Spawning;
using Il2CppDummyDll;

[Token(Token = "0x200024B")]
public interface IBotZone
{
    [Token(Token = "0x17000372")]
    string name
    {
        [Token(Token = "0x6000D0C")]
        get;
    }

    [Token(Token = "0x17000373")]
    string NameZone
    {
        [Token(Token = "0x6000D0D")]
        get;
    }

    [Token(Token = "0x17000374")]
    string ShortName
    {
        [Token(Token = "0x6000D0E")]
        get;
    }

    [Token(Token = "0x17000375")]
    BotZoneDangerAreas ZoneDangerAreas
    {
        [Token(Token = "0x6000D0F")]
        get;
    }

    [Token(Token = "0x17000376")]
    PatrolWay[] PatrolWays
    {
        [Token(Token = "0x6000D10")]
        get;
    }

    [Token(Token = "0x17000377")]
    List<SpawnPointMarker> SpawnPointMarkers
    {
        [Token(Token = "0x6000D11")]
        get;
    }

    [Token(Token = "0x17000378")]
    UnspawnPoint[] UnSpawnPoints
    {
        [Token(Token = "0x6000D12")]
        get;
    }

    [Token(Token = "0x17000379")]
    ISpawnPoint[] SpawnPoints
    {
        [Token(Token = "0x6000D13")]
        get;
    }

    [Token(Token = "0x1700037A")]
    int MaxPersons
    {
        [Token(Token = "0x6000D14")]
        get;
    }

    [Token(Token = "0x1700037B")]
    BotLocationModifier Modifier
    {
        [Token(Token = "0x6000D15")]
        get;
    }

    [Token(Token = "0x1700037C")]
    float DistanceCoef
    {
        [Token(Token = "0x6000D16")]
        get;
    }
}

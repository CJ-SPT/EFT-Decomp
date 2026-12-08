// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Game.Spawning;

[Token(Token = "0x2003263")]
public readonly struct SpawnSystemSettings
{
    [Token(Token = "0x4010500")]
    public const float DEFAULT_SPHERE_COLLIDER_RADIUS = 10f;

    [Token(Token = "0x4010501")]
    public const float MIN_MAX_DIST_TO_ENEMY_BY_GROUP_SQR = 2500f;

    [Token(Token = "0x4010502")]
    public const int SPAWN_SAFE_DISTANCE_METERS = 100;

    [Token(Token = "0x4010503")]
    private const float MIN_POSSIBLE_DIST_FREE_POINTS = 50f;

    [Token(Token = "0x4010504")]
    private const float MAX_POSSIBLE_DIST_FREE_POINTS = 350f;

    [Token(Token = "0x4010505")]
    public const float DELAY_TO_CAN_SPAWN_SEC = 4f;

    [Token(Token = "0x4010506")]
    public const float DELAY_TO_PLAYER_CAN_SPAWN_SEC = 15f;

    [Token(Token = "0x4010507")]
    public const float DELAY_TO_NON_PLAYER_CAN_SPAWN_SEC = 10f;

    [Token(Token = "0x4010508")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly float MinPossibleDistFreePointsSqr__BackingField;

    [Token(Token = "0x4010509")]
    [FieldOffset(Offset = "0x4")]
    [CompilerGenerated]
    private readonly float MaxPossibleDistFreePointsSqr__BackingField;

    [Token(Token = "0x401050A")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private readonly float MaxBotPerZone__BackingField;

    [Token(Token = "0x401050B")]
    [FieldOffset(Offset = "0xC")]
    [CompilerGenerated]
    private readonly int SpawnSafeDistanceSqr__BackingField;

    [Token(Token = "0x401050C")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly bool NoGroupSpawn__BackingField;

    [Token(Token = "0x401050D")]
    [FieldOffset(Offset = "0x11")]
    [CompilerGenerated]
    private readonly bool OneTimeSpawn__BackingField;

    [Token(Token = "0x17003117")]
    public float MinPossibleDistFreePointsSqr
    {
        [Token(Token = "0x60131F4")]
        [Address(RVA = "0xEAEAF0", Offset = "0xEAD4F0", VA = "0x180EAEAF0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131F4 token=0x60131F4 RVA=0xEAEAF0"); }
    }

    [Token(Token = "0x17003118")]
    public float MaxPossibleDistFreePointsSqr
    {
        [Token(Token = "0x60131F5")]
        [Address(RVA = "0xEAEB10", Offset = "0xEAD510", VA = "0x180EAEB10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131F5 token=0x60131F5 RVA=0xEAEB10"); }
    }

    [Token(Token = "0x17003119")]
    public float MaxBotPerZone
    {
        [Token(Token = "0x60131F6")]
        [Address(RVA = "0xD6F200", Offset = "0xD6DC00", VA = "0x180D6F200")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131F6 token=0x60131F6 RVA=0xD6F200"); }
    }

    [Token(Token = "0x1700311A")]
    public int SpawnSafeDistanceSqr
    {
        [Token(Token = "0x60131F7")]
        [Address(RVA = "0xAB4710", Offset = "0xAB3110", VA = "0x180AB4710")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131F7 token=0x60131F7 RVA=0xAB4710"); }
    }

    [Token(Token = "0x1700311B")]
    public bool NoGroupSpawn
    {
        [Token(Token = "0x60131F8")]
        [Address(RVA = "0x805030", Offset = "0x803A30", VA = "0x180805030")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131F8 token=0x60131F8 RVA=0x805030"); }
    }

    [Token(Token = "0x1700311C")]
    public bool OneTimeSpawn
    {
        [Token(Token = "0x60131F9")]
        [Address(RVA = "0xDBB600", Offset = "0xDBA000", VA = "0x180DBB600")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131F9 token=0x60131F9 RVA=0xDBB600"); }
    }

    [Token(Token = "0x60131F2")]
    [Address(RVA = "0x1211EA0", Offset = "0x12108A0", VA = "0x181211EA0")]
    public SpawnSystemSettings(
        float minPossibleDistFreePoints,
        float maxPossibleDistFreePoints,
        int maxBotPerZone,
        int spawnSafeDistance,
        bool noGroupSpawn,
        bool oneTimeSpawn
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131F2 token=0x60131F2 RVA=0x1211EA0");
    }

    [Token(Token = "0x60131F3")]
    [Address(RVA = "0x1211EE0", Offset = "0x12108E0", VA = "0x181211EE0")]
    public static SpawnSystemSettings CreateDefault()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060131F3 token=0x60131F3 RVA=0x1211EE0");
    }
}

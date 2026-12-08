// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT;

[Serializable]
[Token(Token = "0x2001C2E")]
public class WildSpawnWave
{
    [Token(Token = "0x400A46F")]
    [FieldOffset(Offset = "0x10")]
    public int time_min;

    [Token(Token = "0x400A470")]
    [FieldOffset(Offset = "0x14")]
    public int time_max;

    [Token(Token = "0x400A471")]
    [FieldOffset(Offset = "0x18")]
    public int slots_min;

    [Token(Token = "0x400A472")]
    [FieldOffset(Offset = "0x1C")]
    public int slots_max;

    [Token(Token = "0x400A473")]
    [FieldOffset(Offset = "0x20")]
    public string SpawnPoints;

    [Token(Token = "0x400A474")]
    [FieldOffset(Offset = "0x28")]
    public EPlayerSide BotSide;

    [Token(Token = "0x400A475")]
    [FieldOffset(Offset = "0x2C")]
    public WildSpawnType WildSpawnType;

    [Token(Token = "0x400A476")]
    [FieldOffset(Offset = "0x30")]
    public BotDifficulty _botDifficulty;

    [Token(Token = "0x400A477")]
    [FieldOffset(Offset = "0x34")]
    public bool isPlayers;

    [Token(Token = "0x400A478")]
    [FieldOffset(Offset = "0x38")]
    public string BotPreset;

    [Token(Token = "0x400A479")]
    [FieldOffset(Offset = "0x40")]
    public float ChanceGroup;

    [Token(Token = "0x400A47A")]
    [FieldOffset(Offset = "0x44")]
    public bool KeepZoneOnSpawn;

    [Token(Token = "0x17001C12")]
    public BotDifficulty BotDifficulty
    {
        [Token(Token = "0x600BB26")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        get
        {
            // Reimplemented token=0x0600BB26 nativeRVA=0x7C63F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._botDifficulty;
        }
        [Token(Token = "0x600BB27")]
        [Address(RVA = "0x8E7650", Offset = "0x8E6050", VA = "0x1808E7650")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB27 token=0x600BB27 RVA=0x8E7650"); }
    }

    [Token(Token = "0x600BB28")]
    [Address(RVA = "0x8E7700", Offset = "0x8E6100", VA = "0x1808E7700")]
    public WildSpawnWave Copy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB28 token=0x600BB28 RVA=0x8E7700");
    }

    [Token(Token = "0x600BB29")]
    [Address(RVA = "0x8E7890", Offset = "0x8E6290", VA = "0x1808E7890")]
    public BotDifficulty GetDifficulty()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB29 token=0x600BB29 RVA=0x8E7890");
    }

    [Token(Token = "0x600BB2A")]
    [Address(RVA = "0x8E79A0", Offset = "0x8E63A0", VA = "0x1808E79A0")]
    public WildSpawnWave()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600BB2A token=0x600BB2A RVA=0x8E79A0");
    }
}

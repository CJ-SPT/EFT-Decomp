// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.GameRandoms;

[Token(Token = "0x2003637")]
public class PrecalculatedNormalDistributedRandoms : PrecalculatedRandom<float>
{
    [Token(Token = "0x401155B")]
    private const float DEFAULT_MEAN = 0f;

    [Token(Token = "0x401155C")]
    private const float DEFAULT_STD_DEV = 1f;

    [Token(Token = "0x401155D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly float[] _PERCENTAGE_RANGE;

    [Token(Token = "0x401155E")]
    [FieldOffset(Offset = "0x20")]
    private readonly int _seed;

    [Token(Token = "0x17003671")]
    public int Seed
    {
        [Token(Token = "0x6014C6C")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x06014C6C nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._seed;
        }
    }

    [Token(Token = "0x6014C6A")]
    [Address(RVA = "0x14041A0", Offset = "0x1402BA0", VA = "0x1814041A0")]
    public PrecalculatedNormalDistributedRandoms(int randomsCount, int seed, int nextValueID = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C6A token=0x6014C6A RVA=0x14041A0");
    }

    [Token(Token = "0x6014C6B")]
    [Address(RVA = "0x14044E0", Offset = "0x1402EE0", VA = "0x1814044E0")]
    public PrecalculatedNormalDistributedRandoms(RandomsSetupInfo setupInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C6B token=0x6014C6B RVA=0x14044E0");
    }

    [Token(Token = "0x6014C6D")]
    [Address(RVA = "0x1404510", Offset = "0x1402F10", VA = "0x181404510")]
    public float GetNormalDistributedValue(int randomIndex, float mean, float stdDev)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C6D token=0x6014C6D RVA=0x1404510");
    }

    [Token(Token = "0x6014C6E")]
    [Address(RVA = "0x1404560", Offset = "0x1402F60", VA = "0x181404560")]
    static PrecalculatedNormalDistributedRandoms()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C6E token=0x6014C6E RVA=0x1404560");
    }
}

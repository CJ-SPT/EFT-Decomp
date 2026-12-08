// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.GameRandoms;

[Token(Token = "0x2003633")]
public class PrecalculatedFloatRandoms : PrecalculatedRandom<float>
{
    [Token(Token = "0x401155A")]
    [FieldOffset(Offset = "0x20")]
    private readonly int _seed;

    [Token(Token = "0x17003670")]
    public int Seed
    {
        [Token(Token = "0x6014C66")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x06014C66 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._seed;
        }
    }

    [Token(Token = "0x6014C64")]
    [Address(RVA = "0x1403AB0", Offset = "0x14024B0", VA = "0x181403AB0")]
    public PrecalculatedFloatRandoms(int randomsCount, int seed, int nextValueID = 0)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C64 token=0x6014C64 RVA=0x1403AB0");
    }

    [Token(Token = "0x6014C65")]
    [Address(RVA = "0x1403BE0", Offset = "0x14025E0", VA = "0x181403BE0")]
    public PrecalculatedFloatRandoms(RandomsSetupInfo setupInfo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014C65 token=0x6014C65 RVA=0x1403BE0");
    }
}

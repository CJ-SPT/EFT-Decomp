// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001273")]
[BurstCompile]
internal struct OptimalPortalCalculationJob : IJob
{
    [Token(Token = "0x4007055")]
    private const float SCORE_DELTA = 0.05f;

    [Token(Token = "0x4007056")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<PortalCalculatedData> calculatedPortalData;

    [Token(Token = "0x4007057")]
    [FieldOffset(Offset = "0x10")]
    [WriteOnly]
    public NativeArray<PortalCalculatedData> optimalCalculatedPortalData;

    [Token(Token = "0x60078C3")]
    [Address(RVA = "0x224C6B0", Offset = "0x224B0B0", VA = "0x18224C6B0", Slot = "4")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078C3 token=0x60078C3 RVA=0x224C6B0");
    }

    [Token(Token = "0x60078C4")]
    [Address(RVA = "0x224C7E0", Offset = "0x224B1E0", VA = "0x18224C7E0")]
    private static bool IsScoresApproximately(float scoreToCompare, float optimalScore)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078C4 token=0x60078C4 RVA=0x224C7E0");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001164")]
[BurstCompile(OptimizeFor = OptimizeFor.Performance, FloatMode = FloatMode.Fast)]
internal struct FastClearCostsJob : IJob
{
    [Token(Token = "0x4006AAA")]
    [FieldOffset(Offset = "0x0")]
    [NativeDisableUnsafePtrRestriction]
    public NativeArray<float> LowerCosts;

    [Token(Token = "0x4006AAB")]
    [FieldOffset(Offset = "0x10")]
    [NativeDisableUnsafePtrRestriction]
    public NativeArray<float> LowerDistances;

    [Token(Token = "0x4006AAC")]
    [FieldOffset(Offset = "0x20")]
    [NativeDisableParallelForRestriction]
    public NativeArray<float> BestCost;

    [Token(Token = "0x4006AAD")]
    [FieldOffset(Offset = "0x30")]
    [NativeDisableParallelForRestriction]
    public NativeArray<float> BestDistance;

    [Token(Token = "0x60072B9")]
    [Address(RVA = "0x21EBEC0", Offset = "0x21EA8C0", VA = "0x1821EBEC0", Slot = "4")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072B9 token=0x60072B9 RVA=0x21EBEC0");
    }
}

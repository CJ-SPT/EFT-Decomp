// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001163")]
[BurstCompile(OptimizeFor = OptimizeFor.Performance, FloatMode = FloatMode.Fast)]
internal struct PropagationEffectCalculationJob : IJob
{
    [Token(Token = "0x4006AA5")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<float> lowerCosts;

    [Token(Token = "0x4006AA6")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public NativeArray<float> lowerDistances;

    [Token(Token = "0x4006AA7")]
    [FieldOffset(Offset = "0x20")]
    public NativeArray<float> bestCost;

    [Token(Token = "0x4006AA8")]
    [FieldOffset(Offset = "0x30")]
    public NativeArray<float> bestDistance;

    [Token(Token = "0x4006AA9")]
    [FieldOffset(Offset = "0x40")]
    [ReadOnly]
    public int lowerCostsLength;

    [Token(Token = "0x60072B8")]
    [Address(RVA = "0x21EBCD0", Offset = "0x21EA6D0", VA = "0x1821EBCD0", Slot = "4")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060072B8 token=0x60072B8 RVA=0x21EBCD0");
    }
}

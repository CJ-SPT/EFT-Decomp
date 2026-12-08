// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter;

[Token(Token = "0x20012BE")]
[BurstCompile]
internal struct ClearJob : IJobParallelFor
{
    [Token(Token = "0x400719A")]
    [FieldOffset(Offset = "0x0")]
    [WriteOnly]
    public NativeArray<Vector3> calculatedClosestPoints;

    [Token(Token = "0x400719B")]
    [FieldOffset(Offset = "0x10")]
    [WriteOnly]
    public NativeArray<double> calculatedSqrDistances;

    [Token(Token = "0x400719C")]
    [FieldOffset(Offset = "0x20")]
    [WriteOnly]
    public NativeArray<Vector3> segmentDirections;

    [Token(Token = "0x400719D")]
    [FieldOffset(Offset = "0x30")]
    [WriteOnly]
    public NativeArray<double> segmentWeights;

    [Token(Token = "0x400719E")]
    [FieldOffset(Offset = "0x40")]
    [WriteOnly]
    public NativeArray<bool> segmentInRange;

    [Token(Token = "0x60079E8")]
    [Address(RVA = "0x2261C10", Offset = "0x2260610", VA = "0x182261C10", Slot = "4")]
    public void Execute(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079E8 token=0x60079E8 RVA=0x2261C10");
    }
}

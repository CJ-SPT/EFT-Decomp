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

[Token(Token = "0x20012BC")]
[BurstCompile]
internal struct TotalAttenuationCalculationJob : IJobParallelFor
{
    [Token(Token = "0x4007187")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public Vector3 listenerPos;

    [Token(Token = "0x4007188")]
    [FieldOffset(Offset = "0xC")]
    [ReadOnly]
    public float calculationRadius;

    [Token(Token = "0x4007189")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public bool projectToXZ;

    [Token(Token = "0x400718A")]
    [FieldOffset(Offset = "0x18")]
    [ReadOnly]
    public NativeArray<Vector3> lineStarts;

    [Token(Token = "0x400718B")]
    [FieldOffset(Offset = "0x28")]
    [ReadOnly]
    public NativeArray<Vector3> lineEnds;

    [Token(Token = "0x400718C")]
    [FieldOffset(Offset = "0x38")]
    [ReadOnly]
    public NativeArray<double> calculatedSqrDistances;

    [Token(Token = "0x400718D")]
    [FieldOffset(Offset = "0x48")]
    [WriteOnly]
    public NativeArray<Vector3> segmentDirections;

    [Token(Token = "0x400718E")]
    [FieldOffset(Offset = "0x58")]
    [WriteOnly]
    public NativeArray<double> segmentWeights;

    [Token(Token = "0x400718F")]
    [FieldOffset(Offset = "0x68")]
    [WriteOnly]
    public NativeArray<bool> segmentInRange;

    [Token(Token = "0x60079E5")]
    [Address(RVA = "0x22614E0", Offset = "0x225FEE0", VA = "0x1822614E0", Slot = "4")]
    public void Execute(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079E5 token=0x60079E5 RVA=0x22614E0");
    }
}

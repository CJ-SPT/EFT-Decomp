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

[Token(Token = "0x20012BD")]
[BurstCompile]
internal struct AverageAttenuatedDirectionCalculationJob : IJob
{
    [Token(Token = "0x4007190")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<Vector3> calculatedClosestPoints;

    [Token(Token = "0x4007191")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public NativeArray<double> calculatedSqrDistances;

    [Token(Token = "0x4007192")]
    [FieldOffset(Offset = "0x20")]
    [ReadOnly]
    public NativeArray<Vector3> segmentDirections;

    [Token(Token = "0x4007193")]
    [FieldOffset(Offset = "0x30")]
    [ReadOnly]
    public NativeArray<double> segmentWeights;

    [Token(Token = "0x4007194")]
    [FieldOffset(Offset = "0x40")]
    [ReadOnly]
    public NativeArray<bool> segmentInRange;

    [Token(Token = "0x4007195")]
    [FieldOffset(Offset = "0x50")]
    [ReadOnly]
    public float calculationRadius;

    [Token(Token = "0x4007196")]
    [FieldOffset(Offset = "0x54")]
    [ReadOnly]
    public Vector3 listenerPos;

    [Token(Token = "0x4007197")]
    [FieldOffset(Offset = "0x60")]
    [ReadOnly]
    public bool projectToXZ;

    [Token(Token = "0x4007198")]
    [FieldOffset(Offset = "0x68")]
    [ReadOnly]
    public NativeArray<int> crossingNumber;

    [Token(Token = "0x4007199")]
    [FieldOffset(Offset = "0x78")]
    [WriteOnly]
    public NativeArray<AverageAttenuatedDirection> result;

    [Token(Token = "0x60079E6")]
    [Address(RVA = "0x2261690", Offset = "0x2260090", VA = "0x182261690", Slot = "4")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079E6 token=0x60079E6 RVA=0x2261690");
    }

    [Token(Token = "0x60079E7")]
    [Address(RVA = "0x2261A50", Offset = "0x2260450", VA = "0x182261A50")]
    private Vector3 DirectionToClosestPoint(Vector3 closestPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079E7 token=0x60079E7 RVA=0x2261A50");
    }
}

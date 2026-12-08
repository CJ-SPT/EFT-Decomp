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

[Token(Token = "0x20012BB")]
[BurstCompile]
internal struct DistanceJob : IJobParallelFor
{
    [Token(Token = "0x4007181")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public Vector3 listenerPos;

    [Token(Token = "0x4007182")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public NativeArray<Vector3> lineStarts;

    [Token(Token = "0x4007183")]
    [FieldOffset(Offset = "0x20")]
    [ReadOnly]
    public NativeArray<Vector3> lineEnds;

    [Token(Token = "0x4007184")]
    [FieldOffset(Offset = "0x30")]
    [ReadOnly]
    public bool projectToXZ;

    [Token(Token = "0x4007185")]
    [FieldOffset(Offset = "0x38")]
    [WriteOnly]
    public NativeArray<Vector3> calculatedClosestPoints;

    [Token(Token = "0x4007186")]
    [FieldOffset(Offset = "0x48")]
    [WriteOnly]
    public NativeArray<double> calculatedSqrDistances;

    [Token(Token = "0x60079E4")]
    [Address(RVA = "0x2261220", Offset = "0x225FC20", VA = "0x182261220", Slot = "4")]
    public void Execute(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079E4 token=0x60079E4 RVA=0x2261220");
    }
}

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

[Token(Token = "0x20012BA")]
[BurstCompile]
internal struct PointInSplineCheckJob : IJob
{
    [Token(Token = "0x400717E")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public Vector3 targetPoint;

    [Token(Token = "0x400717F")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public NativeArray<Vector3> points;

    [Token(Token = "0x4007180")]
    [FieldOffset(Offset = "0x20")]
    [WriteOnly]
    public NativeArray<int> crossingNumber;

    [Token(Token = "0x60079E3")]
    [Address(RVA = "0x2260F00", Offset = "0x225F900", VA = "0x182260F00", Slot = "4")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079E3 token=0x60079E3 RVA=0x2260F00");
    }
}

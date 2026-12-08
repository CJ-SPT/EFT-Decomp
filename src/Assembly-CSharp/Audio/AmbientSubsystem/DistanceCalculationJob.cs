// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Audio.SpatialSystem.Data;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine;

namespace Audio.AmbientSubsystem;

[Token(Token = "0x2001271")]
[BurstCompile]
internal struct DistanceCalculationJob : IJobParallelFor
{
    [Token(Token = "0x4007046")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public Vector3 ListenerPosition;

    [Token(Token = "0x4007047")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public NativeArray<PortalData> PortalsData;

    [Token(Token = "0x4007048")]
    [FieldOffset(Offset = "0x20")]
    [WriteOnly]
    public NativeArray<float> DistancesToListener;

    [Token(Token = "0x60078BF")]
    [Address(RVA = "0x224C100", Offset = "0x224AB00", VA = "0x18224C100", Slot = "4")]
    public void Execute(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060078BF token=0x60078BF RVA=0x224C100");
    }
}

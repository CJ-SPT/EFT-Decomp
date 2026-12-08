// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A75")]
[BurstCompile]
public struct IkApplyLocalEulerOffsetPackedJob : IJobParallelForTransform
{
    [Token(Token = "0x400EA1D")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<quaternion> BaselineLocalRotations;

    [Token(Token = "0x400EA1E")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    public NativeArray<float3> EulerDegreesOffset;

    [Token(Token = "0x601093F")]
    [Address(RVA = "0xF64780", Offset = "0xF63180", VA = "0x180F64780", Slot = "4")]
    public void Execute(int index, TransformAccess transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601093F token=0x601093F RVA=0xF64780");
    }
}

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

[Token(Token = "0x2002A74")]
[BurstCompile]
public struct IkApplyWorldRotationPackedJob : IJobParallelForTransform
{
    [Token(Token = "0x400EA1C")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<quaternion> Rotations;

    [Token(Token = "0x601093E")]
    [Address(RVA = "0xF64320", Offset = "0xF62D20", VA = "0x180F64320", Slot = "4")]
    public void Execute(int index, TransformAccess transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601093E token=0x601093E RVA=0xF64320");
    }
}

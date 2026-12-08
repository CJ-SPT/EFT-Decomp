// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.FlaresStructure.Data;
using Unity.Burst;
using Unity.Collections;
using UnityEngine.Jobs;

namespace RenderStackStructure.FlaresStructure.Jobs;

[Token(Token = "0x2000299")]
[BurstCompile]
public struct GrabPositionsJob : IJobParallelForTransform
{
    [Token(Token = "0x4001172")]
    [FieldOffset(Offset = "0x0")]
    private NativeArray<FlareLightData> _output;

    [Token(Token = "0x6001198")]
    [Address(RVA = "0xEAEBF0", Offset = "0xEAD5F0", VA = "0x180EAEBF0")]
    public GrabPositionsJob(NativeArray<FlareLightData> lights)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001198 token=0x6001198 RVA=0xEAEBF0");
    }

    [Token(Token = "0x6001199")]
    [Address(RVA = "0x20DAFF0", Offset = "0x20D99F0", VA = "0x1820DAFF0", Slot = "4")]
    public void Execute(int index, TransformAccess transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001199 token=0x6001199 RVA=0x20DAFF0");
    }
}

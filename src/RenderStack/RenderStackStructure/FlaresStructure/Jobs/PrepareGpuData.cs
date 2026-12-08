// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.FlaresStructure.Data;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace RenderStackStructure.FlaresStructure.Jobs;

[Token(Token = "0x200029B")]
[BurstCompile]
public struct PrepareGpuData : IJobParallelFor
{
    [Token(Token = "0x4001177")]
    [FieldOffset(Offset = "0x0")]
    private float _sizeMultiplier;

    [Token(Token = "0x4001178")]
    [FieldOffset(Offset = "0x4")]
    private float _alphaMultiplier;

    [Token(Token = "0x4001179")]
    [FieldOffset(Offset = "0x8")]
    [ReadOnly]
    private NativeArray<FlareLightData>.ReadOnly _lights;

    [Token(Token = "0x400117A")]
    [FieldOffset(Offset = "0x18")]
    [ReadOnly]
    private NativeArray<FlareData> _flares;

    [Token(Token = "0x400117B")]
    [FieldOffset(Offset = "0x28")]
    [WriteOnly]
    private NativeList<FlareGpuData>.ParallelWriter _output;

    [Token(Token = "0x600119D")]
    [Address(RVA = "0x4B665C0", Offset = "0x4B64FC0", VA = "0x184B665C0")]
    public PrepareGpuData(
        LightStorage lightStorage,
        NativeList<FlareData> flareCollection,
        DynamicValues dynamicValues,
        NativeList<FlareGpuData> output
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600119D token=0x600119D RVA=0x4B665C0");
    }

    [Token(Token = "0x600119E")]
    [Address(RVA = "0x4B66750", Offset = "0x4B65150", VA = "0x184B66750", Slot = "4")]
    public void Execute(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600119E token=0x600119E RVA=0x4B66750");
    }
}

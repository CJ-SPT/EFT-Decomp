// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace MultiFlare;

[Token(Token = "0x2000F54")]
[BurstCompile]
public struct PrepareGpuData : IJobParallelFor
{
    [Token(Token = "0x4005F66")]
    [FieldOffset(Offset = "0x0")]
    private float _sizeMultiplier;

    [Token(Token = "0x4005F67")]
    [FieldOffset(Offset = "0x4")]
    private float _alphaMultiplier;

    [Token(Token = "0x4005F68")]
    [FieldOffset(Offset = "0x8")]
    [ReadOnly]
    private NativeArray<FlareLightData>.ReadOnly _lights;

    [Token(Token = "0x4005F69")]
    [FieldOffset(Offset = "0x18")]
    [ReadOnly]
    private NativeArray<FlareData> _flares;

    [Token(Token = "0x4005F6A")]
    [FieldOffset(Offset = "0x28")]
    [WriteOnly]
    private NativeList<FlareGpuData>.ParallelWriter _output;

    [Token(Token = "0x600679D")]
    [Address(RVA = "0x20DB3B0", Offset = "0x20D9DB0", VA = "0x1820DB3B0")]
    public PrepareGpuData(
        LightStorage lightStorage,
        NativeList<FlareData> flareCollection,
        BatchSettings settings,
        NativeList<FlareGpuData> output
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600679D token=0x600679D RVA=0x20DB3B0");
    }

    [Token(Token = "0x600679E")]
    [Address(RVA = "0x20DB540", Offset = "0x20D9F40", VA = "0x1820DB540", Slot = "4")]
    public void Execute(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600679E token=0x600679E RVA=0x20DB540");
    }
}

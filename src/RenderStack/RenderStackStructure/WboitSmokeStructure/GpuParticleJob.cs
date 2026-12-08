// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace RenderStackStructure.WboitSmokeStructure;

[Token(Token = "0x20000EA")]
[BurstCompile]
internal struct GpuParticleJob : IJobParallelFor
{
    [Token(Token = "0x400070A")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<int3> Voxels;

    [Token(Token = "0x400070B")]
    [FieldOffset(Offset = "0x10")]
    [WriteOnly]
    public NativeArray<GpuParticle> Particles;

    [Token(Token = "0x400070C")]
    [FieldOffset(Offset = "0x20")]
    public float3 Origin;

    [Token(Token = "0x400070D")]
    [FieldOffset(Offset = "0x2C")]
    public float VoxelSize;

    [Token(Token = "0x400070E")]
    [FieldOffset(Offset = "0x30")]
    public float SpawnTime;

    [Token(Token = "0x6000639")]
    [Address(RVA = "0xBECFD0", Offset = "0xBEB9D0", VA = "0x180BECFD0", Slot = "4")]
    public void Execute(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000639 token=0x6000639 RVA=0xBECFD0");
    }

    [Token(Token = "0x600063A")]
    [Address(RVA = "0xBED100", Offset = "0xBEBB00", VA = "0x180BED100")]
    private static uint HashWorldPosition(float3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600063A token=0x600063A RVA=0xBED100");
    }
}

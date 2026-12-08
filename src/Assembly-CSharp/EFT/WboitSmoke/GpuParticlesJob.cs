// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace EFT.WboitSmoke;

[Token(Token = "0x200221F")]
[BurstCompile]
internal struct GpuParticlesJob : IJobParallelFor
{
    [Token(Token = "0x400C435")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<int3> Voxels;

    [Token(Token = "0x400C436")]
    [FieldOffset(Offset = "0x10")]
    [WriteOnly]
    public NativeArray<GpuParticle> Particles;

    [Token(Token = "0x400C437")]
    [FieldOffset(Offset = "0x20")]
    public float3 Origin;

    [Token(Token = "0x400C438")]
    [FieldOffset(Offset = "0x2C")]
    public float VoxelSize;

    [Token(Token = "0x400C439")]
    [FieldOffset(Offset = "0x30")]
    public float SpawnTime;

    [Token(Token = "0x600DBB5")]
    [Address(RVA = "0xBECFD0", Offset = "0xBEB9D0", VA = "0x180BECFD0", Slot = "4")]
    public void Execute(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBB5 token=0x600DBB5 RVA=0xBECFD0");
    }

    [Token(Token = "0x600DBB6")]
    [Address(RVA = "0xBED100", Offset = "0xBEBB00", VA = "0x180BED100")]
    private static uint HashWorldPosition(float3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBB6 token=0x600DBB6 RVA=0xBED100");
    }
}

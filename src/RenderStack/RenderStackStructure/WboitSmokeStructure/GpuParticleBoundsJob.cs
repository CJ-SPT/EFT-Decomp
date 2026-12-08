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

[Token(Token = "0x20000EB")]
[BurstCompile]
internal struct GpuParticleBoundsJob : IJob
{
    [Token(Token = "0x400070F")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<int3> Voxels;

    [Token(Token = "0x4000710")]
    [FieldOffset(Offset = "0x10")]
    [WriteOnly]
    public NativeArray<GpuBound> Bounds;

    [Token(Token = "0x4000711")]
    [FieldOffset(Offset = "0x20")]
    public float VoxelSize;

    [Token(Token = "0x4000712")]
    [FieldOffset(Offset = "0x24")]
    public float Padding;

    [Token(Token = "0x600063B")]
    [Address(RVA = "0xBED190", Offset = "0xBEBB90", VA = "0x180BED190", Slot = "4")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600063B token=0x600063B RVA=0xBED190");
    }
}

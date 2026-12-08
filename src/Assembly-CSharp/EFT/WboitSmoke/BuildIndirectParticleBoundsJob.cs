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

[Token(Token = "0x2002220")]
[BurstCompile]
internal struct BuildIndirectParticleBoundsJob : IJob
{
    [Token(Token = "0x400C43A")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    public NativeArray<int3> Voxels;

    [Token(Token = "0x400C43B")]
    [FieldOffset(Offset = "0x10")]
    [WriteOnly]
    public NativeArray<ParticleBoundsData> Bounds;

    [Token(Token = "0x400C43C")]
    [FieldOffset(Offset = "0x20")]
    public float VoxelSize;

    [Token(Token = "0x400C43D")]
    [FieldOffset(Offset = "0x24")]
    public float Padding;

    [Token(Token = "0x600DBB7")]
    [Address(RVA = "0xBED190", Offset = "0xBEBB90", VA = "0x180BED190", Slot = "4")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBB7 token=0x600DBB7 RVA=0xBED190");
    }
}

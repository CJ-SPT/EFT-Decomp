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

[Token(Token = "0x200029A")]
[BurstCompile]
public struct ManageFlareOverlap : IJob
{
    [Token(Token = "0x4001173")]
    [FieldOffset(Offset = "0x0")]
    private readonly int _maxNeighborCount;

    [Token(Token = "0x4001174")]
    [FieldOffset(Offset = "0x4")]
    private readonly float _searchRange;

    [Token(Token = "0x4001175")]
    [FieldOffset(Offset = "0x8")]
    private readonly float _maxScaleMultiplier;

    [Token(Token = "0x4001176")]
    [FieldOffset(Offset = "0x10")]
    private NativeArray<FlareGpuData> _data;

    [Token(Token = "0x600119A")]
    [Address(RVA = "0x4B66590", Offset = "0x4B64F90", VA = "0x184B66590")]
    public ManageFlareOverlap(NativeArray<FlareGpuData> data, FlareOverlapSettings overlapSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600119A token=0x600119A RVA=0x4B66590");
    }

    [Token(Token = "0x600119B")]
    [Address(RVA = "0x20DB0D0", Offset = "0x20D9AD0", VA = "0x1820DB0D0", Slot = "4")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600119B token=0x600119B RVA=0x20DB0D0");
    }

    [Token(Token = "0x600119C")]
    [Address(RVA = "0x20DB240", Offset = "0x20D9C40", VA = "0x1820DB240")]
    private float GetNeighborCount(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600119C token=0x600119C RVA=0x20DB240");
    }
}

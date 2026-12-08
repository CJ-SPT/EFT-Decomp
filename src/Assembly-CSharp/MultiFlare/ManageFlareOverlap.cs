// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;

namespace MultiFlare;

[Token(Token = "0x2000F53")]
[BurstCompile]
public struct ManageFlareOverlap : IJob
{
    [Token(Token = "0x4005F62")]
    [FieldOffset(Offset = "0x0")]
    private readonly int _maxNeighborCount;

    [Token(Token = "0x4005F63")]
    [FieldOffset(Offset = "0x4")]
    private readonly float _searchRange;

    [Token(Token = "0x4005F64")]
    [FieldOffset(Offset = "0x8")]
    private readonly float _maxScaleMultiplier;

    [Token(Token = "0x4005F65")]
    [FieldOffset(Offset = "0x10")]
    private NativeArray<FlareGpuData> _data;

    [Token(Token = "0x600679A")]
    [Address(RVA = "0x20DB0A0", Offset = "0x20D9AA0", VA = "0x1820DB0A0")]
    public ManageFlareOverlap(NativeArray<FlareGpuData> data, FlareOverlapSettings overlapSettings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600679A token=0x600679A RVA=0x20DB0A0");
    }

    [Token(Token = "0x600679B")]
    [Address(RVA = "0x20DB0D0", Offset = "0x20D9AD0", VA = "0x1820DB0D0", Slot = "4")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600679B token=0x600679B RVA=0x20DB0D0");
    }

    [Token(Token = "0x600679C")]
    [Address(RVA = "0x20DB240", Offset = "0x20D9C40", VA = "0x1820DB240")]
    private float GetNeighborCount(int index)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600679C token=0x600679C RVA=0x20DB240");
    }
}

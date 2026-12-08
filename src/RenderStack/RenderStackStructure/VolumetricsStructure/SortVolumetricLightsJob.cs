// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;

namespace RenderStackStructure.VolumetricsStructure;

[Token(Token = "0x2000120")]
[BurstCompile]
public struct SortVolumetricLightsJob : IJob
{
    [Token(Token = "0x40008EA")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    private NativeArray<VolumetricLightDynamic> _dynamic;

    [Token(Token = "0x40008EB")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    private NativeArray<VolumetricCullData> _cull;

    [Token(Token = "0x40008EC")]
    [FieldOffset(Offset = "0x20")]
    [ReadOnly]
    private NativeArray<VolumetricGpuData> _gpu;

    [Token(Token = "0x40008ED")]
    [FieldOffset(Offset = "0x30")]
    private readonly float3 _cameraPosition;

    [Token(Token = "0x40008EE")]
    [FieldOffset(Offset = "0x3C")]
    private readonly int _slotCount;

    [Token(Token = "0x40008EF")]
    [FieldOffset(Offset = "0x40")]
    private NativeArray<int> _offsets;

    [Token(Token = "0x40008F0")]
    [FieldOffset(Offset = "0x50")]
    private NativeArray<int> _counts;

    [Token(Token = "0x40008F1")]
    [FieldOffset(Offset = "0x60")]
    [WriteOnly]
    private NativeArray<VolumetricGpuData> _output;

    [Token(Token = "0x60007A6")]
    [Address(RVA = "0x4AD1370", Offset = "0x4ACFD70", VA = "0x184AD1370")]
    public SortVolumetricLightsJob(
        NativeArray<VolumetricLightDynamic> dynamic,
        NativeArray<VolumetricCullData> cull,
        NativeArray<VolumetricGpuData> gpu,
        float3 cameraPosition,
        int slotCount,
        NativeArray<int> offsets,
        NativeArray<int> counts,
        NativeArray<VolumetricGpuData> output
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007A6 token=0x60007A6 RVA=0x4AD1370");
    }

    [Token(Token = "0x60007A7")]
    [Address(RVA = "0x4AD13D0", Offset = "0x4ACFDD0", VA = "0x184AD13D0")]
    public static int GetSlot(int batchIndex, bool inside)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007A7 token=0x60007A7 RVA=0x4AD13D0");
    }

    [Token(Token = "0x60007A8")]
    [Address(RVA = "0x4AD13E0", Offset = "0x4ACFDE0", VA = "0x184AD13E0", Slot = "4")]
    public void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007A8 token=0x60007A8 RVA=0x4AD13E0");
    }

    [Token(Token = "0x60007A9")]
    [Address(RVA = "0x4AD17B0", Offset = "0x4AD01B0", VA = "0x184AD17B0")]
    private bool IsCameraInside(in VolumetricCullData cull)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007A9 token=0x60007A9 RVA=0x4AD17B0");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine.Jobs;

namespace RenderStackStructure.VolumetricsStructure;

[Token(Token = "0x200011F")]
[BurstCompile]
public struct PrepareVolumetricLightsJob : IJobParallelForTransform
{
    [Token(Token = "0x40008E6")]
    [FieldOffset(Offset = "0x0")]
    [ReadOnly]
    private NativeArray<VolumetricLightData> _lights;

    [Token(Token = "0x40008E7")]
    [FieldOffset(Offset = "0x10")]
    [ReadOnly]
    private NativeArray<VolumetricLightDynamic> _dynamic;

    [Token(Token = "0x40008E8")]
    [FieldOffset(Offset = "0x20")]
    [WriteOnly]
    private NativeArray<VolumetricGpuData> _gpu;

    [Token(Token = "0x40008E9")]
    [FieldOffset(Offset = "0x30")]
    [WriteOnly]
    private NativeArray<VolumetricCullData> _cull;

    [Token(Token = "0x60007A2")]
    [Address(RVA = "0x4AD0850", Offset = "0x4ACF250", VA = "0x184AD0850")]
    public PrepareVolumetricLightsJob(
        NativeArray<VolumetricLightData> lights,
        NativeArray<VolumetricLightDynamic> dynamic,
        NativeArray<VolumetricGpuData> gpu,
        NativeArray<VolumetricCullData> cull
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007A2 token=0x60007A2 RVA=0x4AD0850");
    }

    [Token(Token = "0x60007A3")]
    [Address(RVA = "0x4AD0880", Offset = "0x4ACF280", VA = "0x184AD0880", Slot = "4")]
    public void Execute(int index, TransformAccess transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007A3 token=0x60007A3 RVA=0x4AD0880");
    }

    [Token(Token = "0x60007A4")]
    [Address(RVA = "0x4AD1290", Offset = "0x4ACFC90", VA = "0x184AD1290")]
    private static float4x4 CookieClip()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007A4 token=0x60007A4 RVA=0x4AD1290");
    }

    [Token(Token = "0x60007A5")]
    [Address(RVA = "0x4AD12D0", Offset = "0x4ACFCD0", VA = "0x184AD12D0")]
    private static float4x4 Perspective(float fovDegrees)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007A5 token=0x60007A5 RVA=0x4AD12D0");
    }
}

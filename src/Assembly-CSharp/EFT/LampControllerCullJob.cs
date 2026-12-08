// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Burst;
using Unity.Collections;
using UnityEngine;
using UnityEngine.Jobs;

namespace EFT;

[Token(Token = "0x20018EE")]
[BurstCompile]
public struct LampControllerCullJob : IJobParallelForTransform
{
    [Token(Token = "0x40093DC")]
    [FieldOffset(Offset = "0x0")]
    private CameraData _cameraData;

    [Token(Token = "0x40093DD")]
    [FieldOffset(Offset = "0x50")]
    [WriteOnly]
    private NativeList<int>.ParallelWriter _indexMap;

    [Token(Token = "0x6009E9F")]
    [Address(RVA = "0x2593DD0", Offset = "0x25927D0", VA = "0x182593DD0")]
    public LampControllerCullJob(CameraData cameraData, NativeList<int> indexMap)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009E9F token=0x6009E9F RVA=0x2593DD0");
    }

    [Token(Token = "0x6009EA0")]
    [Address(RVA = "0x2593E60", Offset = "0x2592860", VA = "0x182593E60", Slot = "4")]
    public void Execute(int index, TransformAccess transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EA0 token=0x6009EA0 RVA=0x2593E60");
    }

    [Token(Token = "0x6009EA1")]
    [Address(RVA = "0x2594050", Offset = "0x2592A50", VA = "0x182594050")]
    private bool IsPointInsideViewFrustum(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009EA1 token=0x6009EA1 RVA=0x2594050");
    }
}

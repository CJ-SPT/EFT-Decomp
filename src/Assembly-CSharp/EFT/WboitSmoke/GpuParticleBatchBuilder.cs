// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.VolumePropagation;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace EFT.WboitSmoke;

[Token(Token = "0x200221E")]
internal sealed class GpuParticleBatchBuilder
{
    [Token(Token = "0x400C432")]
    private const int JOB_BATCH_SIZE = 64;

    [Token(Token = "0x400C433")]
    [FieldOffset(Offset = "0x10")]
    private readonly Vector3 _origin;

    [Token(Token = "0x400C434")]
    [FieldOffset(Offset = "0x1C")]
    private readonly float _voxelSize;

    [Token(Token = "0x600DBB0")]
    [Address(RVA = "0xBEC340", Offset = "0xBEAD40", VA = "0x180BEC340")]
    public GpuParticleBatchBuilder(Vector3 origin, float voxelSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBB0 token=0x600DBB0 RVA=0xBEC340");
    }

    [Token(Token = "0x600DBB1")]
    [Address(RVA = "0xBEC360", Offset = "0xBEAD60", VA = "0x180BEC360")]
    public IndirectParticleBatch Build(
        IReadOnlyList<VoxelUnit> source,
        int fromIndex,
        int count,
        float spawnTime,
        float visualBoundsPadding
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBB1 token=0x600DBB1 RVA=0xBEC360");
    }

    [Token(Token = "0x600DBB2")]
    [Address(RVA = "0xBECDC0", Offset = "0xBEB7C0", VA = "0x180BECDC0")]
    private static void CopyVoxels(IReadOnlyList<VoxelUnit> source, int fromIndex, int count, NativeArray<int3> voxels)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBB2 token=0x600DBB2 RVA=0xBECDC0");
    }

    [Token(Token = "0x600DBB3")]
    [Address(RVA = "0xBECF20", Offset = "0xBEB920", VA = "0x180BECF20")]
    private static Bounds ToBounds(ParticleBoundsData boundsData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBB3 token=0x600DBB3 RVA=0xBECF20");
    }

    [Token(Token = "0x600DBB4")]
    [Address(RVA = "0xBE71E0", Offset = "0xBE5BE0", VA = "0x180BE71E0")]
    private static Vector3 ToVector3(float3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DBB4 token=0x600DBB4 RVA=0xBE71E0");
    }
}

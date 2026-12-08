// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace RenderStackStructure.WboitSmokeStructure;

[Token(Token = "0x20000E9")]
internal sealed class GpuParticleBatchBuilder
{
    [Token(Token = "0x4000707")]
    private const int JOB_BATCH_SIZE = 64;

    [Token(Token = "0x4000708")]
    [FieldOffset(Offset = "0x10")]
    private readonly Vector3 _origin;

    [Token(Token = "0x4000709")]
    [FieldOffset(Offset = "0x1C")]
    private readonly float _voxelSize;

    [Token(Token = "0x6000634")]
    [Address(RVA = "0xBEC340", Offset = "0xBEAD40", VA = "0x180BEC340")]
    public GpuParticleBatchBuilder(Vector3 origin, float voxelSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000634 token=0x6000634 RVA=0xBEC340");
    }

    [Token(Token = "0x6000635")]
    [Address(RVA = "0x4AB6010", Offset = "0x4AB4A10", VA = "0x184AB6010")]
    public GpuParticleBatch Build(IReadOnlyList<ParticleUnit> source, int fromIndex, int count, float spawnTime, float visualBoundsPadding)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000635 token=0x6000635 RVA=0x4AB6010");
    }

    [Token(Token = "0x6000636")]
    [Address(RVA = "0x4AB6AC0", Offset = "0x4AB54C0", VA = "0x184AB6AC0")]
    private static void CopyVoxels(IReadOnlyList<ParticleUnit> source, int fromIndex, int count, NativeArray<int3> voxels)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000636 token=0x6000636 RVA=0x4AB6AC0");
    }

    [Token(Token = "0x6000637")]
    [Address(RVA = "0xBECF20", Offset = "0xBEB920", VA = "0x180BECF20")]
    private static Bounds ToBounds(GpuBound bound)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000637 token=0x6000637 RVA=0xBECF20");
    }

    [Token(Token = "0x6000638")]
    [Address(RVA = "0xBE71E0", Offset = "0xBE5BE0", VA = "0x180BE71E0")]
    private static Vector3 ToVector3(float3 value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000638 token=0x6000638 RVA=0xBE71E0");
    }
}

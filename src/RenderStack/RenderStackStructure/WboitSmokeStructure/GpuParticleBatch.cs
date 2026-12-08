// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace RenderStackStructure.WboitSmokeStructure;

[Token(Token = "0x20000E8")]
internal struct GpuParticleBatch : IDisposable
{
    [Token(Token = "0x4000703")]
    [FieldOffset(Offset = "0x0")]
    public readonly NativeArray<int3> Voxels;

    [Token(Token = "0x4000704")]
    [FieldOffset(Offset = "0x10")]
    public readonly NativeArray<GpuParticle> Particles;

    [Token(Token = "0x4000705")]
    [FieldOffset(Offset = "0x20")]
    public readonly Bounds LocalBounds;

    [Token(Token = "0x4000706")]
    [FieldOffset(Offset = "0x38")]
    public readonly int Count;

    [Token(Token = "0x6000632")]
    [Address(RVA = "0xBE7200", Offset = "0xBE5C00", VA = "0x180BE7200")]
    public GpuParticleBatch(NativeArray<int3> voxels, NativeArray<GpuParticle> particles, Bounds localBounds, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000632 token=0x6000632 RVA=0xBE7200");
    }

    [Token(Token = "0x6000633")]
    [Address(RVA = "0x4AB5F60", Offset = "0x4AB4960", VA = "0x184AB5F60", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000633 token=0x6000633 RVA=0x4AB5F60");
    }
}

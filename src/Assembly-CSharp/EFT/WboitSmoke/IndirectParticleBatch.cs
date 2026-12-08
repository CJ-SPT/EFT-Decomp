// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace EFT.WboitSmoke;

[Token(Token = "0x2002217")]
internal struct IndirectParticleBatch : IDisposable
{
    [Token(Token = "0x400C406")]
    [FieldOffset(Offset = "0x0")]
    public readonly NativeArray<int3> Voxels;

    [Token(Token = "0x400C407")]
    [FieldOffset(Offset = "0x10")]
    public readonly NativeArray<GpuParticle> Particles;

    [Token(Token = "0x400C408")]
    [FieldOffset(Offset = "0x20")]
    public readonly Bounds LocalBounds;

    [Token(Token = "0x400C409")]
    [FieldOffset(Offset = "0x38")]
    public readonly int Count;

    [Token(Token = "0x600DB87")]
    [Address(RVA = "0xBE7200", Offset = "0xBE5C00", VA = "0x180BE7200")]
    public IndirectParticleBatch(NativeArray<int3> voxels, NativeArray<GpuParticle> particles, Bounds localBounds, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB87 token=0x600DB87 RVA=0xBE7200");
    }

    [Token(Token = "0x600DB88")]
    [Address(RVA = "0xBE7230", Offset = "0xBE5C30", VA = "0x180BE7230", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB88 token=0x600DB88 RVA=0xBE7230");
    }
}

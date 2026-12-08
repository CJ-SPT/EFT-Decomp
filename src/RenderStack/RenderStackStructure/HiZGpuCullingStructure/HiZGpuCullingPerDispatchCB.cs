// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.HiZGpuCullingStructure;

[Token(Token = "0x20001E5")]
internal struct HiZGpuCullingPerDispatchCB
{
    [Token(Token = "0x4000E56")]
    [FieldOffset(Offset = "0x0")]
    public uint _InstanceCount;

    [Token(Token = "0x4000E57")]
    [FieldOffset(Offset = "0x4")]
    public uint _EnableFrustumCulling;

    [Token(Token = "0x4000E58")]
    [FieldOffset(Offset = "0x8")]
    public uint _EnableOcclusionCulling;

    [Token(Token = "0x4000E59")]
    [FieldOffset(Offset = "0xC")]
    public uint _EnableMinPixelCulling;

    [Token(Token = "0x4000E5A")]
    [FieldOffset(Offset = "0x10")]
    public Vector3 _LocalExtents;

    [Token(Token = "0x4000E5B")]
    [FieldOffset(Offset = "0x1C")]
    public float _MinPixelSize;

    [Token(Token = "0x4000E5C")]
    [FieldOffset(Offset = "0x20")]
    public float _OcclusionBias;

    [Token(Token = "0x4000E5D")]
    [FieldOffset(Offset = "0x24")]
    public Vector3 _DispatchPad;

    [Token(Token = "0x6000DA2")]
    [Address(RVA = "0x4B30C20", Offset = "0x4B2F620", VA = "0x184B30C20")]
    public HiZGpuCullingPerDispatchCB(in HiZCullingRequestDesc desc, int instanceCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DA2 token=0x6000DA2 RVA=0x4B30C20");
    }

    [Token(Token = "0x6000DA3")]
    [Address(RVA = "0x4B30D10", Offset = "0x4B2F710", VA = "0x184B30D10")]
    public HiZGpuCullingPerDispatchCB(int instanceCount, Vector3 localExtents, HiZCullingSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DA3 token=0x6000DA3 RVA=0x4B30D10");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.HiZGpuCullingStructure;

[Token(Token = "0x20001EE")]
public readonly struct HiZCullingRequestDesc
{
    [Token(Token = "0x4000E8B")]
    [FieldOffset(Offset = "0x0")]
    public readonly GpuCullingShape Shape;

    [Token(Token = "0x4000E8C")]
    [FieldOffset(Offset = "0x8")]
    public readonly GraphicsBuffer ObjectToWorldBuffer;

    [Token(Token = "0x4000E8D")]
    [FieldOffset(Offset = "0x10")]
    public readonly int InstanceCount;

    [Token(Token = "0x4000E8E")]
    [FieldOffset(Offset = "0x14")]
    public readonly Vector3 LocalExtents;

    [Token(Token = "0x4000E8F")]
    [FieldOffset(Offset = "0x20")]
    public readonly GraphicsBuffer.IndirectDrawIndexedArgs DrawArgs;

    [Token(Token = "0x4000E90")]
    [FieldOffset(Offset = "0x34")]
    public readonly HiZCullingSettings Settings;

    [Token(Token = "0x6000DD5")]
    [Address(RVA = "0x4B34A80", Offset = "0x4B33480", VA = "0x184B34A80")]
    public HiZCullingRequestDesc(
        GpuCullingShape shape,
        GraphicsBuffer objectToWorldBuffer,
        int instanceCount,
        Vector3 localExtents,
        GraphicsBuffer.IndirectDrawIndexedArgs drawArgs,
        HiZCullingSettings settings
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DD5 token=0x6000DD5 RVA=0x4B34A80");
    }

    [Token(Token = "0x6000DD6")]
    [Address(RVA = "0x4B34B20", Offset = "0x4B33520", VA = "0x184B34B20")]
    public HiZCullingRequestDesc(
        GpuCullingShape shape,
        GraphicsBuffer objectToWorldBuffer,
        int instanceCount,
        Vector3 localExtents,
        GraphicsBuffer.IndirectDrawIndexedArgs drawArgs
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000DD6 token=0x6000DD6 RVA=0x4B34B20");
    }
}

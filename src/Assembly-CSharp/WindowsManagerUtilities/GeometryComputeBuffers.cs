// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace WindowsManagerUtilities;

[Token(Token = "0x2000F25")]
internal class GeometryComputeBuffers
{
    [Token(Token = "0x2000F26")]
    public struct IntPair
    {
        [Token(Token = "0x4005E8E")]
        [FieldOffset(Offset = "0x0")]
        public int first;

        [Token(Token = "0x4005E8F")]
        [FieldOffset(Offset = "0x4")]
        public int second;
    }

    [Token(Token = "0x4005E7D")]
    [FieldOffset(Offset = "0x10")]
    public ComputeBuffer _texturesOffsetsBuffer;

    [Token(Token = "0x4005E7E")]
    [FieldOffset(Offset = "0x18")]
    public ComputeBuffer _allVerticesBuffer;

    [Token(Token = "0x4005E7F")]
    [FieldOffset(Offset = "0x20")]
    public ComputeBuffer _verticesIDsForeground;

    [Token(Token = "0x4005E80")]
    [FieldOffset(Offset = "0x28")]
    public ComputeBuffer _verticesIDsBackground;

    [Token(Token = "0x4005E81")]
    [FieldOffset(Offset = "0x30")]
    public ComputeBuffer _allTransformsBuffer;

    [Token(Token = "0x4005E82")]
    [FieldOffset(Offset = "0x38")]
    public ComputeBuffer _allBoundsBuffer;

    [Token(Token = "0x4005E83")]
    [FieldOffset(Offset = "0x40")]
    public ComputeBuffer _allTrianglesBuffer;

    [Token(Token = "0x4005E84")]
    [FieldOffset(Offset = "0x48")]
    public ComputeBuffer _argsBuffer;

    [Token(Token = "0x4005E85")]
    [FieldOffset(Offset = "0x50")]
    public ComputeBuffer _verticesInstances;

    [Token(Token = "0x4005E86")]
    [FieldOffset(Offset = "0x58")]
    public ComputeBuffer _verticesLocalOffsets;

    [Token(Token = "0x4005E87")]
    [FieldOffset(Offset = "0x60")]
    public ComputeBuffer _instancesMeshesIndices;

    [Token(Token = "0x4005E88")]
    [FieldOffset(Offset = "0x68")]
    public ComputeBuffer _instanceIdToStartVertexId;

    [Token(Token = "0x4005E89")]
    [FieldOffset(Offset = "0x70")]
    public ComputeBuffer _meshesOffsets;

    [Token(Token = "0x4005E8A")]
    [FieldOffset(Offset = "0x78")]
    public ComputeBuffer _meshesVerticesCounts;

    [Token(Token = "0x4005E8B")]
    [FieldOffset(Offset = "0x80")]
    public ComputeBuffer _lightsProperties;

    [Token(Token = "0x4005E8C")]
    [FieldOffset(Offset = "0x88")]
    public ComputeBuffer _materialsProperties;

    [Token(Token = "0x4005E8D")]
    [FieldOffset(Offset = "0x90")]
    public ComputeBuffer _instancesEnable;

    [Token(Token = "0x600669D")]
    [Address(RVA = "0x20C7DD0", Offset = "0x20C67D0", VA = "0x1820C7DD0")]
    private void ReleaseComputeBuffer(ref ComputeBuffer buf)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600669D token=0x600669D RVA=0x20C7DD0");
    }

    [Token(Token = "0x600669E")]
    [Address(RVA = "0x20C7E40", Offset = "0x20C6840", VA = "0x1820C7E40")]
    public void Release()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600669E token=0x600669E RVA=0x20C7E40");
    }

    [Token(Token = "0x600669F")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public GeometryComputeBuffers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600669F token=0x600669F RVA=0x6C2000");
    }
}

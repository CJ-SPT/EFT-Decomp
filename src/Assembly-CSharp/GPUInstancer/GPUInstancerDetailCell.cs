// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x200132D")]
public class GPUInstancerDetailCell : GPUInstancerCell
{
    [Token(Token = "0x4007593")]
    [FieldOffset(Offset = "0x50")]
    public Dictionary<int, Matrix4x4[]> detailInstanceList;

    [Token(Token = "0x4007594")]
    [FieldOffset(Offset = "0x58")]
    public Dictionary<int, ComputeBuffer> detailInstanceBuffers;

    [Token(Token = "0x4007595")]
    [FieldOffset(Offset = "0x60")]
    public float[] heightMapData;

    [Token(Token = "0x4007596")]
    [FieldOffset(Offset = "0x68")]
    public List<int[]> detailMapData;

    [Token(Token = "0x4007597")]
    [FieldOffset(Offset = "0x70")]
    public List<int> totalDetailCounts;

    [Token(Token = "0x4007598")]
    [FieldOffset(Offset = "0x78")]
    public Vector3 instanceStartPosition;

    [Token(Token = "0x6007C77")]
    [Address(RVA = "0x229DCF0", Offset = "0x229C6F0", VA = "0x18229DCF0")]
    public GPUInstancerDetailCell(int coordX, int coordZ)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007C77 token=0x6007C77 RVA=0x229DCF0");
    }
}

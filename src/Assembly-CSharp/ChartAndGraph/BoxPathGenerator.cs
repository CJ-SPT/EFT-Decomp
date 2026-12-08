// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace ChartAndGraph;

[Token(Token = "0x200168D")]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class BoxPathGenerator : SmoothPathGenerator
{
    [Token(Token = "0x400871E")]
    [FieldOffset(Offset = "0x50")]
    [Range(0f, 10f)]
    public float HeightRatio;

    [Token(Token = "0x400871F")]
    [FieldOffset(Offset = "0x58")]
    private List<int> mTmpTringle;

    [Token(Token = "0x4008720")]
    [FieldOffset(Offset = "0x60")]
    private List<Vector2> mTmpUv;

    [Token(Token = "0x4008721")]
    [FieldOffset(Offset = "0x68")]
    private List<Vector3> mVertices;

    [Token(Token = "0x600925B")]
    [Address(RVA = "0x24C32D0", Offset = "0x24C1CD0", VA = "0x1824C32D0")]
    private int WriteBox(float thickness, Quaternion rotation, Vector3 center, float u)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600925B token=0x600925B RVA=0x24C32D0");
    }

    [Token(Token = "0x600925C")]
    [Address(RVA = "0x24C3F40", Offset = "0x24C2940", VA = "0x1824C3F40")]
    private void AddTringles(List<int> tringles, int from, int to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600925C token=0x600925C RVA=0x24C3F40");
    }

    [Token(Token = "0x600925D")]
    [Address(RVA = "0x24C46D0", Offset = "0x24C30D0", VA = "0x1824C46D0", Slot = "4")]
    public override void Generator(Vector3[] path, float thickness, bool closed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600925D token=0x600925D RVA=0x24C46D0");
    }

    [Token(Token = "0x600925E")]
    [Address(RVA = "0x24C5430", Offset = "0x24C3E30", VA = "0x1824C5430")]
    public BoxPathGenerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600925E token=0x600925E RVA=0x24C5430");
    }
}

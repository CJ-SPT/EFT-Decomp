// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace ChartAndGraph;

[Token(Token = "0x200168E")]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class CylinderPathGenerator : SmoothPathGenerator
{
    [Token(Token = "0x4008722")]
    [FieldOffset(Offset = "0x50")]
    public int CircleVertices;

    [Token(Token = "0x4008723")]
    [FieldOffset(Offset = "0x54")]
    [Range(0.01f, 10f)]
    public float HeightRatio;

    [Token(Token = "0x4008724")]
    [FieldOffset(Offset = "0x58")]
    private Vector3[] mCircleTemp;

    [Token(Token = "0x4008725")]
    [FieldOffset(Offset = "0x60")]
    private Vector3[] mCurrentCircle;

    [Token(Token = "0x4008726")]
    [FieldOffset(Offset = "0x68")]
    private List<int> mTmpTringle;

    [Token(Token = "0x4008727")]
    [FieldOffset(Offset = "0x70")]
    private List<Vector2> mTmpUv;

    [Token(Token = "0x4008728")]
    [FieldOffset(Offset = "0x78")]
    private List<Vector3> mVertices;

    [Token(Token = "0x600925F")]
    [Address(RVA = "0x24C5640", Offset = "0x24C4040", VA = "0x1824C5640")]
    private void EnsureCirlce()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600925F token=0x600925F RVA=0x24C5640");
    }

    [Token(Token = "0x6009260")]
    [Address(RVA = "0x24C5840", Offset = "0x24C4240", VA = "0x1824C5840")]
    private int WriteCircle(float thickness, Quaternion angle, Vector3 center, float u)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009260 token=0x6009260 RVA=0x24C5840");
    }

    [Token(Token = "0x6009261")]
    [Address(RVA = "0x24C5D10", Offset = "0x24C4710", VA = "0x1824C5D10")]
    private void AddTringles(List<int> tringles, int from, int to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009261 token=0x6009261 RVA=0x24C5D10");
    }

    [Token(Token = "0x6009262")]
    [Address(RVA = "0x24C5E50", Offset = "0x24C4850", VA = "0x1824C5E50", Slot = "4")]
    public override void Generator(Vector3[] path, float thickness, bool closed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009262 token=0x6009262 RVA=0x24C5E50");
    }

    [Token(Token = "0x6009263")]
    [Address(RVA = "0x24C6E00", Offset = "0x24C5800", VA = "0x1824C6E00")]
    public CylinderPathGenerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009263 token=0x6009263 RVA=0x24C6E00");
    }
}

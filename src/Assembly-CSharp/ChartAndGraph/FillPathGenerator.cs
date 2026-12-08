// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace ChartAndGraph;

[Token(Token = "0x200168F")]
public class FillPathGenerator : SmoothPathGenerator
{
    [Token(Token = "0x4008729")]
    [FieldOffset(Offset = "0x50")]
    public bool WithTop;

    [Token(Token = "0x400872A")]
    [FieldOffset(Offset = "0x51")]
    public bool MatchLine;

    [Token(Token = "0x400872B")]
    [FieldOffset(Offset = "0x54")]
    private float mGraphBottom;

    [Token(Token = "0x400872C")]
    [FieldOffset(Offset = "0x58")]
    private float mGraphTop;

    [Token(Token = "0x400872D")]
    [FieldOffset(Offset = "0x5C")]
    private bool StretchFill;

    [Token(Token = "0x400872E")]
    [FieldOffset(Offset = "0x60")]
    private List<int> mTmpTringle;

    [Token(Token = "0x400872F")]
    [FieldOffset(Offset = "0x68")]
    private List<Vector2> mTmpUv;

    [Token(Token = "0x4008730")]
    [FieldOffset(Offset = "0x70")]
    private List<Vector3> mVertices;

    [Token(Token = "0x4008731")]
    [FieldOffset(Offset = "0x78")]
    private bool mHasParent;

    [Token(Token = "0x4008732")]
    [FieldOffset(Offset = "0x7C")]
    private int mParentJointSmoothing;

    [Token(Token = "0x4008733")]
    [FieldOffset(Offset = "0x80")]
    private float mParentJointSize;

    [Token(Token = "0x1700158D")]
    protected override float JointSizeLink
    {
        [Token(Token = "0x6009264")]
        [Address(RVA = "0x24C7010", Offset = "0x24C5A10", VA = "0x1824C7010", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009264 token=0x6009264 RVA=0x24C7010"); }
    }

    [Token(Token = "0x1700158E")]
    protected override int JointSmoothingLink
    {
        [Token(Token = "0x6009265")]
        [Address(RVA = "0x24C7030", Offset = "0x24C5A30", VA = "0x1824C7030", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009265 token=0x6009265 RVA=0x24C7030"); }
    }

    [Token(Token = "0x6009266")]
    [Address(RVA = "0x24C7050", Offset = "0x24C5A50", VA = "0x1824C7050")]
    public void SetLineSmoothing(bool hasParent, int jointSmoothing, float jointSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009266 token=0x6009266 RVA=0x24C7050");
    }

    [Token(Token = "0x6009267")]
    [Address(RVA = "0x8CF080", Offset = "0x8CDA80", VA = "0x1808CF080")]
    public void SetStrechFill(bool strech)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009267 token=0x6009267 RVA=0x8CF080");
    }

    [Token(Token = "0x6009268")]
    [Address(RVA = "0x24C7060", Offset = "0x24C5A60", VA = "0x1824C7060")]
    public void SetGraphBounds(float bottom, float top)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009268 token=0x6009268 RVA=0x24C7060");
    }

    [Token(Token = "0x6009269")]
    [Address(RVA = "0x24C7070", Offset = "0x24C5A70", VA = "0x1824C7070")]
    private int WriteVector(Vector3 position, float thickness, float u)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009269 token=0x6009269 RVA=0x24C7070");
    }

    [Token(Token = "0x600926A")]
    [Address(RVA = "0x24C7800", Offset = "0x24C6200", VA = "0x1824C7800")]
    private void AddTringles(List<int> tringles, int from, int to)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600926A token=0x600926A RVA=0x24C7800");
    }

    [Token(Token = "0x600926B")]
    [Address(RVA = "0x24C7F60", Offset = "0x24C6960", VA = "0x1824C7F60", Slot = "4")]
    public override void Generator(Vector3[] path, float thickness, bool closed)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600926B token=0x600926B RVA=0x24C7F60");
    }

    [Token(Token = "0x600926C")]
    [Address(RVA = "0x24C8A50", Offset = "0x24C7450", VA = "0x1824C8A50")]
    public FillPathGenerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600926C token=0x600926C RVA=0x24C8A50");
    }
}

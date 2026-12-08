// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D44")]
public class Quadrant<TNodeData>
    where TNodeData : class
{
    [Token(Token = "0x4004ECA")]
    [FieldOffset(Offset = "0x0")]
    private Quadrant<TNodeData> parent;

    [Token(Token = "0x4004ECB")]
    [FieldOffset(Offset = "0x0")]
    private Rect bounds;

    [Token(Token = "0x4004ECC")]
    [FieldOffset(Offset = "0x0")]
    protected List<QuadNode<TNodeData>> nodes;

    [Token(Token = "0x4004ECD")]
    [FieldOffset(Offset = "0x0")]
    protected Quadrant<TNodeData> topLeft;

    [Token(Token = "0x4004ECE")]
    [FieldOffset(Offset = "0x0")]
    protected Quadrant<TNodeData> topRight;

    [Token(Token = "0x4004ECF")]
    [FieldOffset(Offset = "0x0")]
    protected Quadrant<TNodeData> bottomLeft;

    [Token(Token = "0x4004ED0")]
    [FieldOffset(Offset = "0x0")]
    protected Quadrant<TNodeData> bottomRight;

    [Token(Token = "0x17000DA5")]
    internal Quadrant<TNodeData> Parent
    {
        [Token(Token = "0x6005AA4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AA4 token=0x6005AA4 RVA=unavailable"); }
    }

    [Token(Token = "0x17000DA6")]
    internal Rect Bounds
    {
        [Token(Token = "0x6005AA5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AA5 token=0x6005AA5 RVA=unavailable"); }
    }

    [Token(Token = "0x6005AA2")]
    protected virtual Quadrant<TNodeData> CreateQuadrant(Quadrant<TNodeData> parent, Rect bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AA2 token=0x6005AA2 RVA=unavailable");
    }

    [Token(Token = "0x6005AA3")]
    public Quadrant(Quadrant<TNodeData> parent, Rect bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AA3 token=0x6005AA3 RVA=unavailable");
    }

    [Token(Token = "0x6005AA6")]
    public List<TNodeData> GetDataList()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AA6 token=0x6005AA6 RVA=unavailable");
    }

    [Token(Token = "0x6005AA7")]
    internal Quadrant<TNodeData> Insert(TNodeData node, Rect bounds, float sizeLimit)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AA7 token=0x6005AA7 RVA=unavailable");
    }

    [Token(Token = "0x6005AA8")]
    internal void GetIntersectingNodes(List<QuadNode<TNodeData>> nodes, Rect bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AA8 token=0x6005AA8 RVA=unavailable");
    }

    [Token(Token = "0x6005AA9")]
    private static void GetIntersectingNodes(List<QuadNode<TNodeData>> last, List<QuadNode<TNodeData>> nodes, Rect bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AA9 token=0x6005AA9 RVA=unavailable");
    }

    [Token(Token = "0x6005AAA")]
    internal bool HasIntersectingNodes(Rect bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AAA token=0x6005AAA RVA=unavailable");
    }

    [Token(Token = "0x6005AAB")]
    private static bool HasIntersectingNodes(List<QuadNode<TNodeData>> last, Rect bounds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AAB token=0x6005AAB RVA=unavailable");
    }

    [Token(Token = "0x6005AAC")]
    internal bool RemoveNode(TNodeData node)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005AAC token=0x6005AAC RVA=unavailable");
    }
}

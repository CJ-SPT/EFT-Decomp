// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph;

[Token(Token = "0x200168B")]
public class WorldSpaceChartMesh : ChartMeshBase
{
    [Token(Token = "0x4008717")]
    [FieldOffset(Offset = "0x58")]
    private List<Vector3> _verticesList;

    [Token(Token = "0x4008718")]
    [FieldOffset(Offset = "0x60")]
    private List<Vector2> _vectorList;

    [Token(Token = "0x4008719")]
    [FieldOffset(Offset = "0x68")]
    private readonly List<int>[] _trianglesList;

    [Token(Token = "0x400871A")]
    [FieldOffset(Offset = "0x70")]
    private readonly bool _isCanvas;

    [Token(Token = "0x6009233")]
    [Address(RVA = "0x24C0DA0", Offset = "0x24BF7A0", VA = "0x1824C0DA0")]
    public WorldSpaceChartMesh(bool isCanvas)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009233 token=0x6009233 RVA=0x24C0DA0");
    }

    [Token(Token = "0x6009234")]
    [Address(RVA = "0x24C0DE0", Offset = "0x24BF7E0", VA = "0x1824C0DE0")]
    public WorldSpaceChartMesh(int groups)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009234 token=0x6009234 RVA=0x24C0DE0");
    }

    [Token(Token = "0x6009235")]
    [Address(RVA = "0x24C0E90", Offset = "0x24BF890", VA = "0x1824C0E90")]
    protected void ValidateMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009235 token=0x6009235 RVA=0x24C0E90");
    }

    [Token(Token = "0x6009236")]
    [Address(RVA = "0x24C1000", Offset = "0x24BFA00", VA = "0x1824C1000")]
    public int AddVertex(UIVertex v)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009236 token=0x6009236 RVA=0x24C1000");
    }

    [Token(Token = "0x6009237")]
    [Address(RVA = "0x24C1040", Offset = "0x24BFA40", VA = "0x1824C1040", Slot = "19")]
    [CanBeNull]
    public override BillboardText AddText(
        AnyChart chart,
        Text prefab,
        Transform parentTransform,
        int fontSize,
        float fontScale,
        string text,
        float x,
        float y,
        float z,
        float angle,
        object userData
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009237 token=0x6009237 RVA=0x24C1040");
    }

    [Token(Token = "0x6009238")]
    [Address(RVA = "0x24C1060", Offset = "0x24BFA60", VA = "0x1824C1060")]
    public int AddVertex(Vector3 pos, Vector2 uv)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009238 token=0x6009238 RVA=0x24C1060");
    }

    [Token(Token = "0x6009239")]
    [Address(RVA = "0x24C11F0", Offset = "0x24BFBF0", VA = "0x1824C11F0")]
    public void AddTriangle(int x, int y, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009239 token=0x6009239 RVA=0x24C11F0");
    }

    [Token(Token = "0x600923A")]
    [Address(RVA = "0x24C1250", Offset = "0x24BFC50", VA = "0x1824C1250")]
    protected void AddTriangle(List<int> tringleList, int x, int y, int z)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600923A token=0x600923A RVA=0x24C1250");
    }

    [Token(Token = "0x600923B")]
    [Address(RVA = "0x24C13A0", Offset = "0x24BFDA0", VA = "0x1824C13A0", Slot = "18")]
    public override void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600923B token=0x600923B RVA=0x24C13A0");
    }

    [Token(Token = "0x600923C")]
    [Address(RVA = "0x24C1470", Offset = "0x24BFE70", VA = "0x1824C1470")]
    protected List<int> GetTrianglesForGroup(int subMeshGroup)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600923C token=0x600923C RVA=0x24C1470");
    }

    [Token(Token = "0x600923D")]
    [Address(RVA = "0x24C1570", Offset = "0x24BFF70", VA = "0x1824C1570", Slot = "23")]
    public override void AddYZRect(Rect rect, int subMeshGroup, float xPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600923D token=0x600923D RVA=0x24C1570");
    }

    [Token(Token = "0x600923E")]
    [Address(RVA = "0x24C1950", Offset = "0x24C0350", VA = "0x1824C1950", Slot = "22")]
    public override void AddXZRect(Rect rect, int subMeshGroup, float yPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600923E token=0x600923E RVA=0x24C1950");
    }

    [Token(Token = "0x600923F")]
    [Address(RVA = "0x24C1D10", Offset = "0x24C0710", VA = "0x1824C1D10", Slot = "21")]
    public override void AddXYRect(Rect rect, int subMeshGroup, float depth)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600923F token=0x600923F RVA=0x24C1D10");
    }

    [Token(Token = "0x6009240")]
    [Address(RVA = "0x24C20B0", Offset = "0x24C0AB0", VA = "0x1824C20B0", Slot = "20")]
    public override void AddQuad(UIVertex vLeftTop, UIVertex vRightTop, UIVertex vLeftBottom, UIVertex vRightBottom)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009240 token=0x6009240 RVA=0x24C20B0");
    }

    [Token(Token = "0x6009241")]
    [Address(RVA = "0x24C2240", Offset = "0x24C0C40", VA = "0x1824C2240")]
    private Color[] GetColors()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009241 token=0x6009241 RVA=0x24C2240");
    }

    [Token(Token = "0x6009242")]
    [Address(RVA = "0x24C22E0", Offset = "0x24C0CE0", VA = "0x1824C22E0")]
    public void ApplyToMesh(Mesh mesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009242 token=0x6009242 RVA=0x24C22E0");
    }

    [Token(Token = "0x6009243")]
    [Address(RVA = "0x24C2500", Offset = "0x24C0F00", VA = "0x1824C2500")]
    public Mesh Generate([CanBeNull] Mesh mesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009243 token=0x6009243 RVA=0x24C2500");
    }

    [Token(Token = "0x6009244")]
    [Address(RVA = "0x24C2730", Offset = "0x24C1130", VA = "0x1824C2730")]
    public Mesh Generate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009244 token=0x6009244 RVA=0x24C2730");
    }
}

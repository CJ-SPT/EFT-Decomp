// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph.Axis;

[Token(Token = "0x20016AA")]
[RequireComponent(typeof(CanvasRenderer))]
[ExecuteInEditMode]
internal class CanvasAxisGenerator : Image, IAxisGenerator
{
    [Token(Token = "0x400877E")]
    [FieldOffset(Offset = "0x120")]
    private MeshRenderer mRenderer;

    [Token(Token = "0x400877F")]
    [FieldOffset(Offset = "0x128")]
    private MeshFilter mFilter;

    [Token(Token = "0x4008780")]
    [FieldOffset(Offset = "0x130")]
    private Mesh mCleanMesh;

    [Token(Token = "0x4008781")]
    [FieldOffset(Offset = "0x138")]
    private AxisBase mAxis;

    [Token(Token = "0x4008782")]
    [FieldOffset(Offset = "0x140")]
    private AnyChart mParent;

    [Token(Token = "0x4008783")]
    [FieldOffset(Offset = "0x148")]
    private ChartOrientation mOrientation;

    [Token(Token = "0x4008784")]
    [FieldOffset(Offset = "0x14C")]
    private bool mIsSubDivisions;

    [Token(Token = "0x4008785")]
    [FieldOffset(Offset = "0x150")]
    private Material mDispose;

    [Token(Token = "0x4008786")]
    [FieldOffset(Offset = "0x158")]
    private Material mMaterial;

    [Token(Token = "0x4008787")]
    [FieldOffset(Offset = "0x160")]
    private CanvasChartMesh mMesh;

    [Token(Token = "0x4008788")]
    [FieldOffset(Offset = "0x168")]
    private float mTiling;

    [Token(Token = "0x4008789")]
    [FieldOffset(Offset = "0x170")]
    private double mScrollOffset;

    [Token(Token = "0x400878A")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _chartTiling;

    [Token(Token = "0x6009309")]
    [Address(RVA = "0x24D2460", Offset = "0x24D0E60", VA = "0x1824D2460", Slot = "44")]
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009309 token=0x6009309 RVA=0x24D2460");
    }

    [Token(Token = "0x600930A")]
    [Address(RVA = "0x24D28F0", Offset = "0x24D12F0", VA = "0x1824D28F0")]
    private void AddToCanvasChartMesh(CanvasChartMesh mesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600930A token=0x600930A RVA=0x24D28F0");
    }

    [Token(Token = "0x600930B")]
    [Address(RVA = "0x24D29D0", Offset = "0x24D13D0", VA = "0x1824D29D0", Slot = "43")]
    protected override void OnPopulateMesh(Mesh m)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600930B token=0x600930B RVA=0x24D29D0");
    }

    [Token(Token = "0x600930C")]
    [Address(RVA = "0x24D2C70", Offset = "0x24D1670", VA = "0x1824D2C70", Slot = "40")]
    protected override void UpdateMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600930C token=0x600930C RVA=0x24D2C70");
    }

    [Token(Token = "0x600930D")]
    [Address(RVA = "0x24D2F20", Offset = "0x24D1920", VA = "0x1824D2F20", Slot = "8")]
    protected override void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600930D token=0x600930D RVA=0x24D2F20");
    }

    [Token(Token = "0x600930E")]
    [Address(RVA = "0x24D3030", Offset = "0x24D1A30", VA = "0x1824D3030")]
    private float GetTiling(MaterialTiling tiling)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600930E token=0x600930E RVA=0x24D3030");
    }

    [Token(Token = "0x600930F")]
    [Address(RVA = "0x24D3100", Offset = "0x24D1B00", VA = "0x1824D3100", Slot = "91")]
    public void SetAxis(double scrollOffset, AnyChart parent, AxisBase axis, ChartOrientation axisOrientation, bool isSubDivisions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600930F token=0x600930F RVA=0x24D3100");
    }

    [Token(Token = "0x6009310")]
    [Address(RVA = "0x24D3D50", Offset = "0x24D2750", VA = "0x1824D3D50", Slot = "92")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009310 token=0x6009310 RVA=0x24D3D50");
    }

    [Token(Token = "0x6009311")]
    [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "90")]
    public GameObject GetGameObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009311 token=0x6009311 RVA=0x1229920");
    }

    [Token(Token = "0x6009312")]
    [Address(RVA = "0xCE87D0", Offset = "0xCE71D0", VA = "0x180CE87D0", Slot = "89")]
    public UnityEngine.Object This()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009312 token=0x6009312 RVA=0xCE87D0");
    }

    [Token(Token = "0x6009313")]
    [Address(RVA = "0x24D4070", Offset = "0x24D2A70", VA = "0x1824D4070")]
    public CanvasAxisGenerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009313 token=0x6009313 RVA=0x24D4070");
    }

    [Token(Token = "0x6009314")]
    [Address(RVA = "0x24D4110", Offset = "0x24D2B10", VA = "0x1824D4110")]
    static CanvasAxisGenerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009314 token=0x6009314 RVA=0x24D4110");
    }
}

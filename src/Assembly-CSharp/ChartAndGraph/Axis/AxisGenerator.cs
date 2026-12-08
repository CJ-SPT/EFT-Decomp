// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace ChartAndGraph.Axis;

[Token(Token = "0x20016A9")]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
[ExecuteInEditMode]
internal class AxisGenerator : MonoBehaviour, IAxisGenerator
{
    [Token(Token = "0x4008774")]
    [FieldOffset(Offset = "0x20")]
    private MeshRenderer mRenderer;

    [Token(Token = "0x4008775")]
    [FieldOffset(Offset = "0x28")]
    private MeshFilter mFilter;

    [Token(Token = "0x4008776")]
    [FieldOffset(Offset = "0x30")]
    private Mesh mCleanMesh;

    [Token(Token = "0x4008777")]
    [FieldOffset(Offset = "0x38")]
    private AxisBase mAxis;

    [Token(Token = "0x4008778")]
    [FieldOffset(Offset = "0x40")]
    private Material mDispose;

    [Token(Token = "0x4008779")]
    [FieldOffset(Offset = "0x48")]
    private Material mMaterial;

    [Token(Token = "0x400877A")]
    [FieldOffset(Offset = "0x50")]
    private float mTiling;

    [Token(Token = "0x400877B")]
    [FieldOffset(Offset = "0x58")]
    private WorldSpaceChartMesh mMesh;

    [Token(Token = "0x400877C")]
    [FieldOffset(Offset = "0x60")]
    private Mesh mCreated;

    [Token(Token = "0x400877D")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _chartTiling;

    [Token(Token = "0x6009301")]
    [Address(RVA = "0x24D1210", Offset = "0x24CFC10", VA = "0x1824D1210")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009301 token=0x6009301 RVA=0x24D1210");
    }

    [Token(Token = "0x6009302")]
    [Address(RVA = "0x24D1270", Offset = "0x24CFC70", VA = "0x1824D1270")]
    private float GetTiling(AnyChart parent, ChartOrientation orientation, ChartDivisionInfo inf)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009302 token=0x6009302 RVA=0x24D1270");
    }

    [Token(Token = "0x6009303")]
    [Address(RVA = "0x24D1480", Offset = "0x24CFE80", VA = "0x1824D1480", Slot = "6")]
    public void SetAxis(double scrollOffset, AnyChart parent, AxisBase axis, ChartOrientation axisOrientation, bool isSubDivisions)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009303 token=0x6009303 RVA=0x24D1480");
    }

    [Token(Token = "0x6009304")]
    [Address(RVA = "0x24D20B0", Offset = "0x24D0AB0", VA = "0x1824D20B0", Slot = "7")]
    protected virtual void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009304 token=0x6009304 RVA=0x24D20B0");
    }

    [Token(Token = "0x6009305")]
    [Address(RVA = "0xCE87D0", Offset = "0xCE71D0", VA = "0x180CE87D0", Slot = "4")]
    public UnityEngine.Object This()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009305 token=0x6009305 RVA=0xCE87D0");
    }

    [Token(Token = "0x6009306")]
    [Address(RVA = "0x1229920", Offset = "0x1228320", VA = "0x181229920", Slot = "5")]
    public GameObject GetGameObject()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009306 token=0x6009306 RVA=0x1229920");
    }

    [Token(Token = "0x6009307")]
    [Address(RVA = "0x24D23B0", Offset = "0x24D0DB0", VA = "0x1824D23B0")]
    public AxisGenerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009307 token=0x6009307 RVA=0x24D23B0");
    }

    [Token(Token = "0x6009308")]
    [Address(RVA = "0x24D2400", Offset = "0x24D0E00", VA = "0x1824D2400")]
    static AxisGenerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06009308 token=0x6009308 RVA=0x24D2400");
    }
}

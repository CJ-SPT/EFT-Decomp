// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.SynchronizableObjects;

[Token(Token = "0x20027E2")]
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[DisallowMultipleComponent]
public class TripwireProceduralMesh : MonoBehaviour
{
    [Token(Token = "0x400DEFB")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _colorId;

    [Token(Token = "0x400DEFC")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _reflectColorId;

    [Token(Token = "0x400DEFD")]
    private const float BASE_WIDTH = 0.0025f;

    [Token(Token = "0x400DEFE")]
    private const float MAX_SEGMENT_LENGTH = 0.01f;

    [Token(Token = "0x400DEFF")]
    [FieldOffset(Offset = "0x20")]
    private Mesh _mesh;

    [Token(Token = "0x400DF00")]
    [FieldOffset(Offset = "0x28")]
    private MeshRenderer _meshRenderer;

    [Token(Token = "0x400DF01")]
    [FieldOffset(Offset = "0x30")]
    private MaterialPropertyBlock _propertyBlock;

    [Token(Token = "0x400DF02")]
    [FieldOffset(Offset = "0x38")]
    private Vector3 _fromPositionPivot;

    [Token(Token = "0x400DF03")]
    [FieldOffset(Offset = "0x44")]
    private Vector3 _toPositionPivot;

    [Token(Token = "0x400DF04")]
    [FieldOffset(Offset = "0x50")]
    private Vector3 _direction;

    [Token(Token = "0x400DF05")]
    [FieldOffset(Offset = "0x60")]
    private Vector3[] _vertices;

    [Token(Token = "0x400DF06")]
    [FieldOffset(Offset = "0x68")]
    private int[] _triangles;

    [Token(Token = "0x400DF07")]
    [FieldOffset(Offset = "0x70")]
    private int _currentSegmentCount;

    [Token(Token = "0x400DF08")]
    [FieldOffset(Offset = "0x74")]
    private float _previousTotalLength;

    [Token(Token = "0x400DF09")]
    [FieldOffset(Offset = "0x78")]
    private float _totalLength;

    [Token(Token = "0x400DF0A")]
    [FieldOffset(Offset = "0x7C")]
    [Range(0.1f, 5f)]
    public float Width;

    [Token(Token = "0x400DF0B")]
    [FieldOffset(Offset = "0x80")]
    [Range(1f, 5f)]
    public float SegmentLength;

    [Token(Token = "0x600F8E1")]
    [Address(RVA = "0xE539C0", Offset = "0xE523C0", VA = "0x180E539C0")]
    public void SetPosition(Vector3 fromPositionPivot, Vector3 toPositionPivot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8E1 token=0x600F8E1 RVA=0xE539C0");
    }

    [Token(Token = "0x600F8E2")]
    [Address(RVA = "0xE53AA0", Offset = "0xE524A0", VA = "0x180E53AA0")]
    public void Initialize(bool isVisualPlacer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8E2 token=0x600F8E2 RVA=0xE53AA0");
    }

    [Token(Token = "0x600F8E3")]
    [Address(RVA = "0xE53D80", Offset = "0xE52780", VA = "0x180E53D80")]
    public void SetColor(Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8E3 token=0x600F8E3 RVA=0xE53D80");
    }

    [Token(Token = "0x600F8E4")]
    [Address(RVA = "0xE53F90", Offset = "0xE52990", VA = "0x180E53F90")]
    public void UpdateMeshIfNeeded(bool forceRotate = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8E4 token=0x600F8E4 RVA=0xE53F90");
    }

    [Token(Token = "0x600F8E5")]
    [Address(RVA = "0xE541E0", Offset = "0xE52BE0", VA = "0x180E541E0")]
    private void GenerateMesh(bool forceRotate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8E5 token=0x600F8E5 RVA=0xE541E0");
    }

    [Token(Token = "0x600F8E6")]
    [Address(RVA = "0xE54710", Offset = "0xE53110", VA = "0x180E54710")]
    private void SetupVertices()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8E6 token=0x600F8E6 RVA=0xE54710");
    }

    [Token(Token = "0x600F8E7")]
    [Address(RVA = "0xE54C70", Offset = "0xE53670", VA = "0x180E54C70")]
    private void SetupTriangles()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8E7 token=0x600F8E7 RVA=0xE54C70");
    }

    [Token(Token = "0x600F8E8")]
    [Address(RVA = "0xE54FE0", Offset = "0xE539E0", VA = "0x180E54FE0")]
    public TripwireProceduralMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8E8 token=0x600F8E8 RVA=0xE54FE0");
    }

    [Token(Token = "0x600F8E9")]
    [Address(RVA = "0xE55040", Offset = "0xE53A40", VA = "0x180E55040")]
    static TripwireProceduralMesh()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F8E9 token=0x600F8E9 RVA=0xE55040");
    }
}

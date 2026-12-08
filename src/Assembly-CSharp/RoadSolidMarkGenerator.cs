// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000C0D")]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class RoadSolidMarkGenerator : MonoBehaviour
{
    [Token(Token = "0x4004813")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public RoadSplineGenerator Parent;

    [Token(Token = "0x4004814")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public int Road;

    [Token(Token = "0x4004815")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    public float Shift;

    [Token(Token = "0x4004816")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public float Width;

    [Token(Token = "0x4004817")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    [Range(0f, 1f)]
    public float Start;

    [Token(Token = "0x4004818")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [Range(0f, 1f)]
    public float End;

    [Token(Token = "0x4004819")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    public Rect UvRect;

    [Token(Token = "0x400481A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x4C")]
    public float RoadOffset;

    [Token(Token = "0x400481B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    public int LodParts;

    [Token(Token = "0x400481C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    [Range(0f, 100f)]
    public float CullingRate;

    [Token(Token = "0x400481D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    private MeshFilter _meshFilter;

    [Token(Token = "0x400481E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private float _actualCullingRate;

    [Token(Token = "0x400481F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    public string Culled;

    [Token(Token = "0x4004820")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public LayerMask Mask;

    [Token(Token = "0x4004821")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x74")]
    private float _oldStart;

    [Token(Token = "0x4004822")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    private bool _copyColorsInReverseOrder;

    [Token(Token = "0x6005520")]
    [Address(RVA = "0x1EDC210", Offset = "0x1EDAC10", VA = "0x181EDC210")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005520 token=0x6005520 RVA=0x1EDC210");
    }

    [Token(Token = "0x6005521")]
    [Address(RVA = "0x1EDC220", Offset = "0x1EDAC20", VA = "0x181EDC220")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005521 token=0x6005521 RVA=0x1EDC220");
    }

    [Token(Token = "0x6005522")]
    [Address(RVA = "0x1EDC410", Offset = "0x1EDAE10", VA = "0x181EDC410")]
    private void Generate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005522 token=0x6005522 RVA=0x1EDC410");
    }

    [Token(Token = "0x6005523")]
    [Address(RVA = "0x1EDCBB0", Offset = "0x1EDB5B0", VA = "0x181EDCBB0")]
    private void GenerateLods(Vector3[] points, int parts, float cullingRate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005523 token=0x6005523 RVA=0x1EDCBB0");
    }

    [Token(Token = "0x6005524")]
    [Address(RVA = "0x1EDD4F0", Offset = "0x1EDBEF0", VA = "0x181EDD4F0")]
    public Vector3 FixOnGround(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005524 token=0x6005524 RVA=0x1EDD4F0");
    }

    [Token(Token = "0x6005525")]
    [Address(RVA = "0x1EDD870", Offset = "0x1EDC270", VA = "0x181EDD870")]
    private Mesh GetMesh(Vector3[] points, Vector3[] forwards, ref float uvY, [Optional] Mesh mesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005525 token=0x6005525 RVA=0x1EDD870");
    }

    [Token(Token = "0x6005526")]
    [Address(RVA = "0x1EDDDB0", Offset = "0x1EDC7B0", VA = "0x181EDDDB0")]
    private static void SplitPoints(
        Vector3[] points,
        Vector3[] forwards,
        int parts,
        out Vector3[][] lodsPoints,
        out Vector3[][] lodsForwards
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005526 token=0x6005526 RVA=0x1EDDDB0");
    }

    [Token(Token = "0x6005527")]
    [Address(RVA = "0x1EDE370", Offset = "0x1EDCD70", VA = "0x181EDE370")]
    private static void FillMesh(
        Vector3[] points,
        Vector3[] forwards,
        int[] tris,
        Vector3[] verts,
        Vector3[] normals,
        Vector4[] tangents,
        Vector2[] uv,
        Rect uvRect,
        float width,
        ref float uvY,
        Color[] colors,
        Color[] oldColors,
        bool copyColorsInReverseOrder
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005527 token=0x6005527 RVA=0x1EDE370");
    }

    [Token(Token = "0x6005528")]
    [Address(RVA = "0x1EDEAD0", Offset = "0x1EDD4D0", VA = "0x181EDEAD0")]
    public static Vector3[] GeneratePoints(Vector3[] positions, float start, float end, float shift)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005528 token=0x6005528 RVA=0x1EDEAD0");
    }

    [Token(Token = "0x6005529")]
    [Address(RVA = "0x1EDF320", Offset = "0x1EDDD20", VA = "0x181EDF320")]
    public static Vector3[] GetForwards(Vector3[] points)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005529 token=0x6005529 RVA=0x1EDF320");
    }

    [Token(Token = "0x600552A")]
    [Address(RVA = "0x1EDBBE0", Offset = "0x1EDA5E0", VA = "0x181EDBBE0")]
    public static Vector3 Lerp(Vector3 from, Vector3 to, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600552A token=0x600552A RVA=0x1EDBBE0");
    }

    [Token(Token = "0x600552B")]
    [Address(RVA = "0x1EDF4D0", Offset = "0x1EDDED0", VA = "0x181EDF4D0")]
    public RoadSolidMarkGenerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600552B token=0x600552B RVA=0x1EDF4D0");
    }
}

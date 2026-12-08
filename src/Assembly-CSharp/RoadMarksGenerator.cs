// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000C0C")]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class RoadMarksGenerator : MonoBehaviour
{
    [Token(Token = "0x4004801")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public RoadSplineGenerator Parent;

    [Token(Token = "0x4004802")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public int Road;

    [Token(Token = "0x4004803")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    public float Shift;

    [Token(Token = "0x4004804")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public float Width;

    [Token(Token = "0x4004805")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    public float MarkLength;

    [Token(Token = "0x4004806")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public float MarkDist;

    [Token(Token = "0x4004807")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    [Range(0f, 1f)]
    public float Start;

    [Token(Token = "0x4004808")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    [Range(0f, 1f)]
    public float End;

    [Token(Token = "0x4004809")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    public Rect UvRect;

    [Token(Token = "0x400480A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    public float RoadOffset;

    [Token(Token = "0x400480B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
    public int LodParts;

    [Token(Token = "0x400480C")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x5C")]
    [Range(0f, 100f)]
    public float CullingRate;

    [Token(Token = "0x400480D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x60")]
    private MeshFilter _meshFilter;

    [Token(Token = "0x400480E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x68")]
    private float _actualCullingRate;

    [Token(Token = "0x400480F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x70")]
    public string Culled;

    [Token(Token = "0x4004810")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x78")]
    public LayerMask Mask;

    [Token(Token = "0x4004811")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x7C")]
    private float _oldStart;

    [Token(Token = "0x4004812")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x80")]
    private bool _copyColorsInReverseOrder;

    [Token(Token = "0x6005514")]
    [Address(RVA = "0x1ED90C0", Offset = "0x1ED7AC0", VA = "0x181ED90C0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005514 token=0x6005514 RVA=0x1ED90C0");
    }

    [Token(Token = "0x6005515")]
    [Address(RVA = "0x1ED90D0", Offset = "0x1ED7AD0", VA = "0x181ED90D0")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005515 token=0x6005515 RVA=0x1ED90D0");
    }

    [Token(Token = "0x6005516")]
    [Address(RVA = "0x1ED9340", Offset = "0x1ED7D40", VA = "0x181ED9340")]
    private void Generate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005516 token=0x6005516 RVA=0x1ED9340");
    }

    [Token(Token = "0x6005517")]
    [Address(RVA = "0x1ED9A80", Offset = "0x1ED8480", VA = "0x181ED9A80")]
    private void GenerateLods(Vector3[] marksPos, int parts, float cullingRate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005517 token=0x6005517 RVA=0x1ED9A80");
    }

    [Token(Token = "0x6005518")]
    [Address(RVA = "0x1EDA470", Offset = "0x1ED8E70", VA = "0x181EDA470")]
    public Vector3 FixOnGround(Vector3 point)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005518 token=0x6005518 RVA=0x1EDA470");
    }

    [Token(Token = "0x6005519")]
    [Address(RVA = "0x1EDA7F0", Offset = "0x1ED91F0", VA = "0x181EDA7F0")]
    private Mesh GetMesh(Vector3[] marksPos, [Optional] Mesh mesh)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005519 token=0x6005519 RVA=0x1EDA7F0");
    }

    [Token(Token = "0x600551A")]
    [Address(RVA = "0x1EDAD00", Offset = "0x1ED9700", VA = "0x181EDAD00")]
    private Vector3[][] Split(Vector3[] marksPos, int parts)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600551A token=0x600551A RVA=0x1EDAD00");
    }

    [Token(Token = "0x600551B")]
    [Address(RVA = "0x1EDAE50", Offset = "0x1ED9850", VA = "0x181EDAE50")]
    private void FillMesh(
        Vector3[] marksPos,
        int[] tris,
        Vector3[] verts,
        Vector3[] normals,
        Vector4[] tangents,
        Vector2[] uv,
        Rect uvRect,
        float width,
        Color[] colors,
        Color[] oldColors,
        bool copyColorsInReverseOrder
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600551B token=0x600551B RVA=0x1EDAE50");
    }

    [Token(Token = "0x600551C")]
    [Address(RVA = "0x1EDB740", Offset = "0x1EDA140", VA = "0x181EDB740")]
    private static Vector3[] GetMarksPos(
        RoadSplineGenerator.Road road,
        float shift,
        float markLength,
        float markDist,
        float start,
        float end
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600551C token=0x600551C RVA=0x1EDB740");
    }

    [Token(Token = "0x600551D")]
    [Address(RVA = "0x1EDBBE0", Offset = "0x1EDA5E0", VA = "0x181EDBBE0")]
    public static Vector3 Lerp(Vector3 from, Vector3 to, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600551D token=0x600551D RVA=0x1EDBBE0");
    }

    [Token(Token = "0x600551E")]
    [Address(RVA = "0x1EDBC30", Offset = "0x1EDA630", VA = "0x181EDBC30")]
    public static void GeneratePoints(Vector3[] positions, float[] lengths, float shift)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600551E token=0x600551E RVA=0x1EDBC30");
    }

    [Token(Token = "0x600551F")]
    [Address(RVA = "0x1EDC190", Offset = "0x1EDAB90", VA = "0x181EDC190")]
    public RoadMarksGenerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600551F token=0x600551F RVA=0x1EDC190");
    }
}

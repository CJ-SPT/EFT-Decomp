// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using EFT.Ballistics;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E59")]
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class Tracers : MonoBehaviour
{
    [Token(Token = "0x4005826")]
    [FieldOffset(Offset = "0x20")]
    private readonly HashSet<Shot> _usedShots;

    [Token(Token = "0x4005827")]
    [FieldOffset(Offset = "0x28")]
    public float MaxDistance;

    [Token(Token = "0x4005828")]
    [FieldOffset(Offset = "0x2C")]
    public float Probobility;

    [Token(Token = "0x4005829")]
    [FieldOffset(Offset = "0x30")]
    public int Count;

    [Token(Token = "0x400582A")]
    [FieldOffset(Offset = "0x38")]
    private Vector3[] _vertices;

    [Token(Token = "0x400582B")]
    [FieldOffset(Offset = "0x40")]
    private Vector4[] _tangents;

    [Token(Token = "0x400582C")]
    [FieldOffset(Offset = "0x48")]
    private Mesh _mesh;

    [Token(Token = "0x400582D")]
    [FieldOffset(Offset = "0x50")]
    private Bounds _bounds;

    [Token(Token = "0x400582E")]
    [FieldOffset(Offset = "0x68")]
    private Material _material;

    [Token(Token = "0x400582F")]
    [FieldOffset(Offset = "0x70")]
    private bool _needToUpdate;

    [Token(Token = "0x4005830")]
    [FieldOffset(Offset = "0x74")]
    private int _lastPos;

    [Token(Token = "0x4005831")]
    [FieldOffset(Offset = "0x78")]
    private float _lastFrameTime;

    [Token(Token = "0x4005832")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _mainTime;

    [Token(Token = "0x6006164")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006164 token=0x6006164 RVA=0x6C2000");
    }

    [Token(Token = "0x6006165")]
    [Address(RVA = "0x2033040", Offset = "0x2031A40", VA = "0x182033040")]
    private void OnValidate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006165 token=0x6006165 RVA=0x2033040");
    }

    [Token(Token = "0x6006166")]
    [Address(RVA = "0x20330C0", Offset = "0x2031AC0", VA = "0x1820330C0")]
    public void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006166 token=0x6006166 RVA=0x20330C0");
    }

    [Token(Token = "0x6006167")]
    [Address(RVA = "0x2033730", Offset = "0x2032130", VA = "0x182033730")]
    public void Fill(int pos, Vector2[] uv0, Vector2[] uv1, int[] triangles)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006167 token=0x6006167 RVA=0x2033730");
    }

    [Token(Token = "0x6006168")]
    [Address(RVA = "0x20339D0", Offset = "0x20323D0", VA = "0x1820339D0")]
    public void EmitSeg(Vector3 start, Vector3 direction, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006168 token=0x6006168 RVA=0x20339D0");
    }

    [Token(Token = "0x6006169")]
    [Address(RVA = "0x2033D70", Offset = "0x2032770", VA = "0x182033D70")]
    private static void ExpandBoundsFast(ref Bounds bounds, Vector3 p0, Vector3 p1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006169 token=0x6006169 RVA=0x2033D70");
    }

    [Token(Token = "0x600616A")]
    [Address(RVA = "0x2033F40", Offset = "0x2032940", VA = "0x182033F40")]
    private static void Abs(ref Vector3 vec)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600616A token=0x600616A RVA=0x2033F40");
    }

    [Token(Token = "0x600616B")]
    [Address(RVA = "0x2033F80", Offset = "0x2032980", VA = "0x182033F80")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600616B token=0x600616B RVA=0x2033F80");
    }

    [Token(Token = "0x600616C")]
    [Address(RVA = "0x2033FF0", Offset = "0x20329F0", VA = "0x182033FF0")]
    private void WorkCycle()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600616C token=0x600616C RVA=0x2033FF0");
    }

    [Token(Token = "0x600616D")]
    [Address(RVA = "0x2034540", Offset = "0x2032F40", VA = "0x182034540")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600616D token=0x600616D RVA=0x2034540");
    }

    [Token(Token = "0x600616E")]
    [Address(RVA = "0x2034720", Offset = "0x2033120", VA = "0x182034720")]
    private void CreateTracer(Shot shot)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600616E token=0x600616E RVA=0x2034720");
    }

    [Token(Token = "0x600616F")]
    [Address(RVA = "0x2034A00", Offset = "0x2033400", VA = "0x182034A00")]
    public Tracers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600616F token=0x600616F RVA=0x2034A00");
    }

    [Token(Token = "0x6006170")]
    [Address(RVA = "0x2034B00", Offset = "0x2033500", VA = "0x182034B00")]
    static Tracers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006170 token=0x6006170 RVA=0x2034B00");
    }
}

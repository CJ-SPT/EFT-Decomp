// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E18")]
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class TracerSystem : MonoBehaviour
{
    [Token(Token = "0x2000E19")]
    private class Particle
    {
        [Token(Token = "0x40055EE")]
        [FieldOffset(Offset = "0x10")]
        public int Pos4;

        [Token(Token = "0x40055EF")]
        [FieldOffset(Offset = "0x18")]
        public Vector3[] Vertices;

        [Token(Token = "0x40055F0")]
        [FieldOffset(Offset = "0x20")]
        public Vector2 Uv2Val;

        [Token(Token = "0x40055F1")]
        [FieldOffset(Offset = "0x28")]
        public Color32 Color;

        [Token(Token = "0x6005FE3")]
        [Address(RVA = "0x200AED0", Offset = "0x20098D0", VA = "0x18200AED0")]
        public void Calc(Vector3 start, Vector3 end, float size, float time, Color32 color)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FE3 token=0x6005FE3 RVA=0x200AED0");
        }

        [Token(Token = "0x6005FE4")]
        [Address(RVA = "0x200B2C0", Offset = "0x2009CC0", VA = "0x18200B2C0")]
        public void Update(Vector3[] vertices, Vector2[] uv2, Color32[] colors)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FE4 token=0x6005FE4 RVA=0x200B2C0");
        }

        [Token(Token = "0x6005FE5")]
        [Address(RVA = "0x200B390", Offset = "0x2009D90", VA = "0x18200B390")]
        public Particle()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FE5 token=0x6005FE5 RVA=0x200B390");
        }
    }

    [Token(Token = "0x40055DE")]
    [FieldOffset(Offset = "0x20")]
    public int Count;

    [Token(Token = "0x40055DF")]
    [FieldOffset(Offset = "0x24")]
    public float Size;

    [Token(Token = "0x40055E0")]
    [FieldOffset(Offset = "0x28")]
    private int _count2;

    [Token(Token = "0x40055E1")]
    [FieldOffset(Offset = "0x30")]
    private LinkedList<Particle> _changedParticles;

    [Token(Token = "0x40055E2")]
    [FieldOffset(Offset = "0x38")]
    private Particle[] _particles;

    [Token(Token = "0x40055E3")]
    [FieldOffset(Offset = "0x40")]
    private int _currentParticleId;

    [Token(Token = "0x40055E4")]
    [FieldOffset(Offset = "0x48")]
    private Vector3[] _vertices;

    [Token(Token = "0x40055E5")]
    [FieldOffset(Offset = "0x50")]
    private Vector3[] _normals;

    [Token(Token = "0x40055E6")]
    [FieldOffset(Offset = "0x58")]
    private Vector4[] _tangents;

    [Token(Token = "0x40055E7")]
    [FieldOffset(Offset = "0x60")]
    private Vector2[] _uv;

    [Token(Token = "0x40055E8")]
    [FieldOffset(Offset = "0x68")]
    private Vector2[] _uv2Vals;

    [Token(Token = "0x40055E9")]
    [FieldOffset(Offset = "0x70")]
    private Color32[] _colors;

    [Token(Token = "0x40055EA")]
    [FieldOffset(Offset = "0x78")]
    private int[] _triangles;

    [Token(Token = "0x40055EB")]
    [FieldOffset(Offset = "0x80")]
    private Mesh _mesh;

    [Token(Token = "0x40055EC")]
    [FieldOffset(Offset = "0x88")]
    private Vector3 _bMin;

    [Token(Token = "0x40055ED")]
    [FieldOffset(Offset = "0x94")]
    private Vector3 _bMax;

    [Token(Token = "0x6005FDD")]
    [Address(RVA = "0x2009780", Offset = "0x2008180", VA = "0x182009780")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FDD token=0x6005FDD RVA=0x2009780");
    }

    [Token(Token = "0x6005FDE")]
    [Address(RVA = "0x200A430", Offset = "0x2008E30", VA = "0x18200A430")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FDE token=0x6005FDE RVA=0x200A430");
    }

    [Token(Token = "0x6005FDF")]
    [Address(RVA = "0x200A810", Offset = "0x2009210", VA = "0x18200A810")]
    public void Add(Vector3 start, Vector3 end, Color32 color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FDF token=0x6005FDF RVA=0x200A810");
    }

    [Token(Token = "0x6005FE0")]
    [Address(RVA = "0x200A980", Offset = "0x2009380", VA = "0x18200A980")]
    public void Add(Vector3 start, Vector3 end, Color32 color, float size, float time = 1f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FE0 token=0x6005FE0 RVA=0x200A980");
    }

    [Token(Token = "0x6005FE1")]
    [Address(RVA = "0x200AAF0", Offset = "0x20094F0", VA = "0x18200AAF0")]
    private void CalcBounds(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FE1 token=0x6005FE1 RVA=0x200AAF0");
    }

    [Token(Token = "0x6005FE2")]
    [Address(RVA = "0x200ADF0", Offset = "0x20097F0", VA = "0x18200ADF0")]
    public TracerSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FE2 token=0x6005FE2 RVA=0x200ADF0");
    }
}

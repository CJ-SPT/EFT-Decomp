// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E04")]
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class DecalSystem : MonoBehaviour
{
    [Token(Token = "0x2000E05")]
    private class Decal
    {
        [Token(Token = "0x400555B")]
        [FieldOffset(Offset = "0x10")]
        public int Pos4;

        [Token(Token = "0x400555C")]
        [FieldOffset(Offset = "0x18")]
        public Vector3[] Vertices;

        [Token(Token = "0x400555D")]
        [FieldOffset(Offset = "0x20")]
        public Vector3 Normal;

        [Token(Token = "0x400555E")]
        [FieldOffset(Offset = "0x2C")]
        public Vector4 Tangent;

        [Token(Token = "0x400555F")]
        [FieldOffset(Offset = "0x40")]
        public Vector2[] Uv;

        [Token(Token = "0x6005F79")]
        [Address(RVA = "0x1FFE750", Offset = "0x1FFD150", VA = "0x181FFE750")]
        public void FastCalcWithoutRotation(Vector3 position, Vector3 normal, float radius)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F79 token=0x6005F79 RVA=0x1FFE750");
        }

        [Token(Token = "0x6005F7A")]
        [Address(RVA = "0x1FFEC10", Offset = "0x1FFD610", VA = "0x181FFEC10")]
        public void Calc(Vector3 position, Vector3 normal, float radius)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F7A token=0x6005F7A RVA=0x1FFEC10");
        }

        [Token(Token = "0x6005F7B")]
        [Address(RVA = "0x1FFEFD0", Offset = "0x1FFD9D0", VA = "0x181FFEFD0")]
        public void Update(Vector3[] vertices, Vector3[] normals, Vector4[] tangents)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F7B token=0x6005F7B RVA=0x1FFEFD0");
        }

        [Token(Token = "0x6005F7C")]
        [Address(RVA = "0x1FFF0B0", Offset = "0x1FFDAB0", VA = "0x181FFF0B0")]
        public void Update(Vector3[] vertices, Vector3[] normals, Vector4[] tangents, Vector2[] uv)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F7C token=0x6005F7C RVA=0x1FFF0B0");
        }

        [Token(Token = "0x6005F7D")]
        [Address(RVA = "0x1FFF200", Offset = "0x1FFDC00", VA = "0x181FFF200")]
        public Decal()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F7D token=0x6005F7D RVA=0x1FFF200");
        }
    }

    [Token(Token = "0x4005546")]
    [FieldOffset(Offset = "0x20")]
    public int Count;

    [Token(Token = "0x4005547")]
    [FieldOffset(Offset = "0x24")]
    public float SizeMin;

    [Token(Token = "0x4005548")]
    [FieldOffset(Offset = "0x28")]
    public float SizeRandomRange;

    [Token(Token = "0x4005549")]
    [FieldOffset(Offset = "0x2C")]
    private bool _sizeRandom;

    [Token(Token = "0x400554A")]
    [FieldOffset(Offset = "0x30")]
    public int TileSheetRows;

    [Token(Token = "0x400554B")]
    [FieldOffset(Offset = "0x34")]
    public int TileSheetColumns;

    [Token(Token = "0x400554C")]
    [FieldOffset(Offset = "0x38")]
    private Vector2[][] _tiles;

    [Token(Token = "0x400554D")]
    [FieldOffset(Offset = "0x40")]
    private int _tilesCount;

    [Token(Token = "0x400554E")]
    [FieldOffset(Offset = "0x44")]
    private bool _updateUv;

    [Token(Token = "0x400554F")]
    [FieldOffset(Offset = "0x48")]
    private LinkedList<Decal> _changedDecals;

    [Token(Token = "0x4005550")]
    [FieldOffset(Offset = "0x50")]
    private int _currentDecalId;

    [Token(Token = "0x4005551")]
    [FieldOffset(Offset = "0x58")]
    private Decal[] _decals;

    [Token(Token = "0x4005552")]
    [FieldOffset(Offset = "0x60")]
    private Vector3[] _vertices;

    [Token(Token = "0x4005553")]
    [FieldOffset(Offset = "0x68")]
    private Vector3[] _normals;

    [Token(Token = "0x4005554")]
    [FieldOffset(Offset = "0x70")]
    private Vector4[] _tangents;

    [Token(Token = "0x4005555")]
    [FieldOffset(Offset = "0x78")]
    private Vector2[] _uv;

    [Token(Token = "0x4005556")]
    [FieldOffset(Offset = "0x80")]
    private Vector2[] _uv2Vals;

    [Token(Token = "0x4005557")]
    [FieldOffset(Offset = "0x88")]
    private int[] _triangles;

    [Token(Token = "0x4005558")]
    [FieldOffset(Offset = "0x90")]
    private Mesh _mesh;

    [Token(Token = "0x4005559")]
    [FieldOffset(Offset = "0x98")]
    private Vector3 _bMin;

    [Token(Token = "0x400555A")]
    [FieldOffset(Offset = "0xA4")]
    private Vector3 _bMax;

    [Token(Token = "0x6005F72")]
    [Address(RVA = "0x1FFC270", Offset = "0x1FFAC70", VA = "0x181FFC270")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F72 token=0x6005F72 RVA=0x1FFC270");
    }

    [Token(Token = "0x6005F73")]
    [Address(RVA = "0x1FFD170", Offset = "0x1FFBB70", VA = "0x181FFD170")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F73 token=0x6005F73 RVA=0x1FFD170");
    }

    [Token(Token = "0x6005F74")]
    [Address(RVA = "0x1FFD890", Offset = "0x1FFC290", VA = "0x181FFD890")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F74 token=0x6005F74 RVA=0x1FFD890");
    }

    [Token(Token = "0x6005F75")]
    [Address(RVA = "0x1FFDB80", Offset = "0x1FFC580", VA = "0x181FFDB80")]
    public void Add(Vector3 position, Vector3 normal)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F75 token=0x6005F75 RVA=0x1FFDB80");
    }

    [Token(Token = "0x6005F76")]
    [Address(RVA = "0x1FFDFE0", Offset = "0x1FFC9E0", VA = "0x181FFDFE0")]
    public void Add(Vector3 position, Vector3 normal, int tile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F76 token=0x6005F76 RVA=0x1FFDFE0");
    }

    [Token(Token = "0x6005F77")]
    [Address(RVA = "0x1FFE350", Offset = "0x1FFCD50", VA = "0x181FFE350")]
    private void CalcBounds(Vector3 position)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F77 token=0x6005F77 RVA=0x1FFE350");
    }

    [Token(Token = "0x6005F78")]
    [Address(RVA = "0x1FFE650", Offset = "0x1FFD050", VA = "0x181FFE650")]
    public DecalSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005F78 token=0x6005F78 RVA=0x1FFE650");
    }
}

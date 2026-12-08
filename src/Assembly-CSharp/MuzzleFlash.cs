// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Utilities;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E0D")]
[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class MuzzleFlash : MonoBehaviour
{
    [Token(Token = "0x4005596")]
    [FieldOffset(Offset = "0x20")]
    public int Count;

    [Token(Token = "0x4005597")]
    [FieldOffset(Offset = "0x24")]
    public int TileSheetRows;

    [Token(Token = "0x4005598")]
    [FieldOffset(Offset = "0x28")]
    public int TileSheetColumns;

    [Token(Token = "0x4005599")]
    [FieldOffset(Offset = "0x30")]
    private Vector2[][] _tiles;

    [Token(Token = "0x400559A")]
    [FieldOffset(Offset = "0x38")]
    private Vector3[] _vertices;

    [Token(Token = "0x400559B")]
    [FieldOffset(Offset = "0x40")]
    private Vector2[] _uv;

    [Token(Token = "0x400559C")]
    [FieldOffset(Offset = "0x48")]
    private Vector2[] _uv2Vals;

    [Token(Token = "0x400559D")]
    [FieldOffset(Offset = "0x50")]
    private int[] _triangles;

    [Token(Token = "0x400559E")]
    [FieldOffset(Offset = "0x58")]
    private Mesh _mesh;

    [Token(Token = "0x400559F")]
    [FieldOffset(Offset = "0x60")]
    private int _tilesCount;

    [Token(Token = "0x40055A0")]
    [FieldOffset(Offset = "0x64")]
    private bool _oneTile;

    [Token(Token = "0x40055A1")]
    [FieldOffset(Offset = "0x68")]
    private int _lastTile;

    [Token(Token = "0x40055A2")]
    [FieldOffset(Offset = "0x70")]
    private FastRndom.Unrepeated _random;

    [Token(Token = "0x6005FB2")]
    [Address(RVA = "0x2004A10", Offset = "0x2003410", VA = "0x182004A10")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FB2 token=0x6005FB2 RVA=0x2004A10");
    }

    [Token(Token = "0x6005FB3")]
    [Address(RVA = "0x2005540", Offset = "0x2003F40", VA = "0x182005540")]
    public void AddFlash(float radius, float durationTime, float addTime, bool randomRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FB3 token=0x6005FB3 RVA=0x2005540");
    }

    [Token(Token = "0x6005FB4")]
    [Address(RVA = "0x2005A90", Offset = "0x2004490", VA = "0x182005A90")]
    private void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FB4 token=0x6005FB4 RVA=0x2005A90");
    }

    [Token(Token = "0x6005FB5")]
    [Address(RVA = "0x2005B90", Offset = "0x2004590", VA = "0x182005B90")]
    public MuzzleFlash()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005FB5 token=0x6005FB5 RVA=0x2005B90");
    }
}

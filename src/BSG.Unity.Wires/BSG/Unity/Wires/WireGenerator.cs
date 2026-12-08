// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace BSG.Unity.Wires;

[Token(Token = "0x200000B")]
[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class WireGenerator : MonoBehaviour
{
    [Token(Token = "0x4000044")]
    [FieldOffset(Offset = "0x20")]
    public Wire[] Wires;

    [Token(Token = "0x4000045")]
    [FieldOffset(Offset = "0x28")]
    public int ShapeDetails;

    [Token(Token = "0x4000046")]
    [FieldOffset(Offset = "0x2C")]
    public float ShapeSize;

    [Token(Token = "0x4000047")]
    [FieldOffset(Offset = "0x30")]
    public bool IsPlacePrefabsAlongWires;

    [Token(Token = "0x4000048")]
    [FieldOffset(Offset = "0x38")]
    public GameObject[] Prefabs;

    [Token(Token = "0x4000049")]
    [FieldOffset(Offset = "0x40")]
    public GameObject StartsWithPrefab;

    [Token(Token = "0x400004A")]
    [FieldOffset(Offset = "0x48")]
    public bool StickAtStart;

    [Token(Token = "0x400004B")]
    [FieldOffset(Offset = "0x50")]
    public GameObject EndsWithPrefab;

    [Token(Token = "0x400004C")]
    [FieldOffset(Offset = "0x58")]
    public bool StickAtEnd;

    [Token(Token = "0x400004D")]
    [FieldOffset(Offset = "0x5C")]
    public float PlacePrefabShiftAtStart;

    [Token(Token = "0x400004E")]
    [FieldOffset(Offset = "0x60")]
    public float PlacePrefabShiftAtEnd;

    [Token(Token = "0x400004F")]
    [FieldOffset(Offset = "0x68")]
    public Mesh Mesh;

    [Token(Token = "0x600000B")]
    [Address(RVA = "0x26377E0", Offset = "0x26361E0", VA = "0x1826377E0")]
    public WireGenerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=0x26377E0");
    }
}

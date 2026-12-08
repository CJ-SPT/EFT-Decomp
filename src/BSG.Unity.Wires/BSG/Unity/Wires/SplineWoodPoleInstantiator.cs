// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace BSG.Unity.Wires;

[Token(Token = "0x2000008")]
public class SplineWoodPoleInstantiator : SplinePrefabInstantiator
{
    [Token(Token = "0x4000026")]
    [FieldOffset(Offset = "0xD8")]
    public Vector2 RandomOffset;

    [Token(Token = "0x4000027")]
    [FieldOffset(Offset = "0xE0")]
    private List<Transform> _instantiatedPrefabs;

    [Token(Token = "0x4000028")]
    [FieldOffset(Offset = "0xE8")]
    public float WireShapeSize;

    [Token(Token = "0x4000029")]
    [FieldOffset(Offset = "0xEC")]
    public int WireShapeDetails;

    [Token(Token = "0x400002A")]
    [FieldOffset(Offset = "0xF0")]
    public int WireRestart;

    [Token(Token = "0x400002B")]
    [FieldOffset(Offset = "0xF4")]
    public int WireParts;

    [Token(Token = "0x400002C")]
    [FieldOffset(Offset = "0xF8")]
    public float Gravity;

    [Token(Token = "0x400002D")]
    [FieldOffset(Offset = "0xFC")]
    public Vector2 GravityRandom;

    [Token(Token = "0x400002E")]
    [FieldOffset(Offset = "0x108")]
    public Material WireMaterial;

    [Token(Token = "0x400002F")]
    [FieldOffset(Offset = "0x110")]
    public bool AutoGenerateWires;

    [Token(Token = "0x4000030")]
    [FieldOffset(Offset = "0x111")]
    public bool AddLods;

    [Token(Token = "0x4000031")]
    [FieldOffset(Offset = "0x114")]
    public float CullingRate;

    [Token(Token = "0x4000032")]
    [FieldOffset(Offset = "0x118")]
    public bool OrientationByWorldUp;

    [Token(Token = "0x4000033")]
    [FieldOffset(Offset = "0x120")]
    public List<WireGenerator> WireGenerators;

    [Token(Token = "0x4000034")]
    [FieldOffset(Offset = "0x128")]
    public float WireSpawnProbability;

    [Token(Token = "0x4000035")]
    [FieldOffset(Offset = "0x12C")]
    public bool DontGenerateWires;

    [Token(Token = "0x4000036")]
    [FieldOffset(Offset = "0x12D")]
    public bool CastShadows;

    [Token(Token = "0x4000037")]
    [FieldOffset(Offset = "0x130")]
    private int _wiresOnPoleCount;

    [Token(Token = "0x4000038")]
    [FieldOffset(Offset = "0x138")]
    private string[] _names;

    [Token(Token = "0x4000039")]
    [FieldOffset(Offset = "0x140")]
    private Transform _wireGeneratorParent;

    [Token(Token = "0x400003A")]
    [FieldOffset(Offset = "0x148")]
    private bool _generateWireDelayed;

    [Token(Token = "0x400003B")]
    [FieldOffset(Offset = "0x149")]
    public bool Hold;

    [Token(Token = "0x6000009")]
    [Address(RVA = "0x2637550", Offset = "0x2635F50", VA = "0x182637550")]
    public SplineWoodPoleInstantiator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=0x2637550");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace GPUInstancer;

[Token(Token = "0x2001304")]
public class AstroidGenerator : MonoBehaviour
{
    [Token(Token = "0x40073AE")]
    [FieldOffset(Offset = "0x20")]
    [Range(0f, 200000f)]
    public int count;

    [Token(Token = "0x40073AF")]
    [FieldOffset(Offset = "0x28")]
    public List<GPUInstancerPrefab> asteroidObjects;

    [Token(Token = "0x40073B0")]
    [FieldOffset(Offset = "0x30")]
    public GPUInstancerPrefabManager prefabManager;

    [Token(Token = "0x40073B1")]
    [FieldOffset(Offset = "0x38")]
    public Transform centerTransform;

    [Token(Token = "0x40073B2")]
    [FieldOffset(Offset = "0x40")]
    private List<GPUInstancerPrefab> asteroidInstances;

    [Token(Token = "0x40073B3")]
    [FieldOffset(Offset = "0x48")]
    private int instantiatedCount;

    [Token(Token = "0x40073B4")]
    [FieldOffset(Offset = "0x4C")]
    private Vector3 center;

    [Token(Token = "0x40073B5")]
    [FieldOffset(Offset = "0x58")]
    private Vector3 allocatedPos;

    [Token(Token = "0x40073B6")]
    [FieldOffset(Offset = "0x64")]
    private Quaternion allocatedRot;

    [Token(Token = "0x40073B7")]
    [FieldOffset(Offset = "0x74")]
    private Vector3 allocatedLocalEulerRot;

    [Token(Token = "0x40073B8")]
    [FieldOffset(Offset = "0x80")]
    private Vector3 allocatedLocalScale;

    [Token(Token = "0x40073B9")]
    [FieldOffset(Offset = "0x90")]
    private GPUInstancerPrefab allocatedGO;

    [Token(Token = "0x40073BA")]
    [FieldOffset(Offset = "0x98")]
    private GameObject goParent;

    [Token(Token = "0x40073BB")]
    [FieldOffset(Offset = "0xA0")]
    private float allocatedLocalScaleFactor;

    [Token(Token = "0x40073BC")]
    [FieldOffset(Offset = "0xA4")]
    private int columnSize;

    [Token(Token = "0x40073BD")]
    [FieldOffset(Offset = "0xA8")]
    private int columnSpace;

    [Token(Token = "0x6007B6E")]
    [Address(RVA = "0x227D6C0", Offset = "0x227C0C0", VA = "0x18227D6C0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B6E token=0x6007B6E RVA=0x227D6C0");
    }

    [Token(Token = "0x6007B6F")]
    [Address(RVA = "0x227DD60", Offset = "0x227C760", VA = "0x18227DD60")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B6F token=0x6007B6F RVA=0x227DD60");
    }

    [Token(Token = "0x6007B70")]
    [Address(RVA = "0x227DEA0", Offset = "0x227C8A0", VA = "0x18227DEA0")]
    private void SetRandomPosInCircle(Vector3 center, int column, float radius)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B70 token=0x6007B70 RVA=0x227DEA0");
    }

    [Token(Token = "0x6007B71")]
    [Address(RVA = "0x227E030", Offset = "0x227CA30", VA = "0x18227E030")]
    private GPUInstancerPrefab InstantiateInCircle(Vector3 center, int column)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B71 token=0x6007B71 RVA=0x227E030");
    }

    [Token(Token = "0x6007B72")]
    [Address(RVA = "0x227E8F0", Offset = "0x227D2F0", VA = "0x18227E8F0")]
    public AstroidGenerator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007B72 token=0x6007B72 RVA=0x227E8F0");
    }
}

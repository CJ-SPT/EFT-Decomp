// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000882")]
public class SmallPhysicsSystem : MonoBehaviour
{
    [Token(Token = "0x4003171")]
    private const float UPDATE_DELTA_TIMES = 0.2f;

    [Token(Token = "0x4003172")]
    private const float MIN_DISTANCE_TO_PLAYER = 5f;

    [Token(Token = "0x4003173")]
    [FieldOffset(Offset = "0x0")]
    private static SmallPhysicsSystem _instance;

    [Token(Token = "0x4003174")]
    [FieldOffset(Offset = "0x8")]
    private static bool _onApplicationQuiting;

    [Token(Token = "0x4003175")]
    [FieldOffset(Offset = "0x10")]
    private static object _lock;

    [Token(Token = "0x4003176")]
    [FieldOffset(Offset = "0x20")]
    private List<SmallPhysicsObject> _smallPhysicsObjects;

    [Token(Token = "0x4003177")]
    [FieldOffset(Offset = "0x28")]
    private float _lastTime;

    [Token(Token = "0x4003178")]
    [FieldOffset(Offset = "0x2C")]
    private int _frames;

    [Token(Token = "0x4003179")]
    [FieldOffset(Offset = "0x30")]
    private float _fps;

    [Token(Token = "0x400317A")]
    [FieldOffset(Offset = "0x34")]
    private float _maxUpdateObjects;

    [Token(Token = "0x400317B")]
    [FieldOffset(Offset = "0x38")]
    private float _minSqrDistance;

    [Token(Token = "0x400317C")]
    [FieldOffset(Offset = "0x3C")]
    private int _index;

    [Token(Token = "0x170009C4")]
    public static SmallPhysicsSystem Instance
    {
        [Token(Token = "0x6003C59")]
        [Address(RVA = "0x1CC9060", Offset = "0x1CC7A60", VA = "0x181CC9060")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C59 token=0x6003C59 RVA=0x1CC9060"); }
    }

    [Token(Token = "0x6003C5A")]
    [Address(RVA = "0x1CC9430", Offset = "0x1CC7E30", VA = "0x181CC9430")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C5A token=0x6003C5A RVA=0x1CC9430");
    }

    [Token(Token = "0x6003C5B")]
    [Address(RVA = "0x1CC9490", Offset = "0x1CC7E90", VA = "0x181CC9490")]
    public void AddObject(SmallPhysicsObject smallPhysicsObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C5B token=0x6003C5B RVA=0x1CC9490");
    }

    [Token(Token = "0x6003C5C")]
    [Address(RVA = "0x1CC9530", Offset = "0x1CC7F30", VA = "0x181CC9530")]
    public void RemoveObject(SmallPhysicsObject smallPhysicsObject)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C5C token=0x6003C5C RVA=0x1CC9530");
    }

    [Token(Token = "0x6003C5D")]
    [Address(RVA = "0x1CC9590", Offset = "0x1CC7F90", VA = "0x181CC9590")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C5D token=0x6003C5D RVA=0x1CC9590");
    }

    [Token(Token = "0x6003C5E")]
    [Address(RVA = "0x1CC9A30", Offset = "0x1CC8430", VA = "0x181CC9A30")]
    public void OnApplicationQuit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C5E token=0x6003C5E RVA=0x1CC9A30");
    }

    [Token(Token = "0x6003C5F")]
    [Address(RVA = "0x1CC9A90", Offset = "0x1CC8490", VA = "0x181CC9A90")]
    public SmallPhysicsSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C5F token=0x6003C5F RVA=0x1CC9A90");
    }

    [Token(Token = "0x6003C60")]
    [Address(RVA = "0x1CC9C00", Offset = "0x1CC8600", VA = "0x181CC9C00")]
    static SmallPhysicsSystem()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06003C60 token=0x6003C60 RVA=0x1CC9C00");
    }
}

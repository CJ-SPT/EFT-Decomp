// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Systems.Effects;

[Token(Token = "0x2000FA3")]
public class LightPool
{
    [Token(Token = "0x2000FA4")]
    private class LightStruct
    {
        [Token(Token = "0x40061B7")]
        [FieldOffset(Offset = "0x10")]
        public Light LightScript;

        [Token(Token = "0x40061B8")]
        [FieldOffset(Offset = "0x18")]
        public GameObject LightObject;

        [Token(Token = "0x40061B9")]
        [FieldOffset(Offset = "0x20")]
        public Transform LightTransform;

        [Token(Token = "0x40061BA")]
        [FieldOffset(Offset = "0x28")]
        public float DeathTime;

        [Token(Token = "0x40061BB")]
        [FieldOffset(Offset = "0x2C")]
        public float RangeFallof;

        [Token(Token = "0x40061BC")]
        [FieldOffset(Offset = "0x30")]
        public float IntensityFallof;

        [Token(Token = "0x60069D6")]
        [Address(RVA = "0x2129740", Offset = "0x2128140", VA = "0x182129740")]
        public void Start(float time, float range, float intensity, Vector3 position, Color color, bool shadows = false)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069D6 token=0x60069D6 RVA=0x2129740");
        }

        [Token(Token = "0x60069D7")]
        [Address(RVA = "0x21299C0", Offset = "0x21283C0", VA = "0x1821299C0")]
        public void Update(float deltaTime)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069D7 token=0x60069D7 RVA=0x21299C0");
        }

        [Token(Token = "0x60069D8")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public LightStruct()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069D8 token=0x60069D8 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x40061B0")]
    [FieldOffset(Offset = "0x10")]
    private GameObject _lightParent;

    [Token(Token = "0x40061B1")]
    [FieldOffset(Offset = "0x18")]
    private LinkedList<LightStruct> _free;

    [Token(Token = "0x40061B2")]
    [FieldOffset(Offset = "0x20")]
    private LinkedList<LightStruct> _used;

    [Token(Token = "0x40061B3")]
    private const int MAX_FREE_LIGHTS = 100;

    [Token(Token = "0x40061B4")]
    private const float DEFAULT_RANGE = 1.5f;

    [Token(Token = "0x40061B5")]
    private const float DEFAULT_LIFE_TIME = 0.1f;

    [Token(Token = "0x40061B6")]
    private const float DEFAULT_INTENSITY = 5f;

    [Token(Token = "0x60069CE")]
    [Address(RVA = "0x2128680", Offset = "0x2127080", VA = "0x182128680")]
    public void Init()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069CE token=0x60069CE RVA=0x2128680");
    }

    [Token(Token = "0x60069CF")]
    [Address(RVA = "0x21287F0", Offset = "0x21271F0", VA = "0x1821287F0")]
    public void Destroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069CF token=0x60069CF RVA=0x21287F0");
    }

    [Token(Token = "0x60069D0")]
    [Address(RVA = "0x2128C70", Offset = "0x2127670", VA = "0x182128C70")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069D0 token=0x60069D0 RVA=0x2128C70");
    }

    [Token(Token = "0x60069D1")]
    [Address(RVA = "0x2128E60", Offset = "0x2127860", VA = "0x182128E60")]
    public void Add(Vector3 position, Color color, float range = 1.5f, float intensity = 5f, float time = 0.1f, bool shadows = false)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069D1 token=0x60069D1 RVA=0x2128E60");
    }

    [Token(Token = "0x60069D2")]
    [Address(RVA = "0x21290C0", Offset = "0x2127AC0", VA = "0x1821290C0")]
    private void FillFreeLights()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069D2 token=0x60069D2 RVA=0x21290C0");
    }

    [Token(Token = "0x60069D3")]
    [Address(RVA = "0x2129130", Offset = "0x2127B30", VA = "0x182129130")]
    private LightStruct CreateLightStruct()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069D3 token=0x60069D3 RVA=0x2129130");
    }

    [Token(Token = "0x60069D4")]
    [Address(RVA = "0x2129450", Offset = "0x2127E50", VA = "0x182129450")]
    private GameObject CreateOrGetLightParent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069D4 token=0x60069D4 RVA=0x2129450");
    }

    [Token(Token = "0x60069D5")]
    [Address(RVA = "0x2129620", Offset = "0x2128020", VA = "0x182129620")]
    public LightPool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060069D5 token=0x60069D5 RVA=0x2129620");
    }
}

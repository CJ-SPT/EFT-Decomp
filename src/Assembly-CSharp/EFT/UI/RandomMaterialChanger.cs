// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003670")]
public sealed class RandomMaterialChanger : MonoBehaviour
{
    [Token(Token = "0x40116D1")]
    [FieldOffset(Offset = "0x20")]
    [Header("Materials list")]
    [SerializeField]
    private Material[] _materials;

    [Token(Token = "0x40116D2")]
    [FieldOffset(Offset = "0x28")]
    [Header("Material change on start")]
    [SerializeField]
    private bool _changeOnStart;

    [Token(Token = "0x40116D3")]
    [FieldOffset(Offset = "0x29")]
    [Header("Material change on object activation")]
    [SerializeField]
    private bool _changeOnEnable;

    [Token(Token = "0x40116D4")]
    [FieldOffset(Offset = "0x30")]
    private Renderer _objectRenderer;

    [Token(Token = "0x6014DA7")]
    [Address(RVA = "0x1424410", Offset = "0x1422E10", VA = "0x181424410")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DA7 token=0x6014DA7 RVA=0x1424410");
    }

    [Token(Token = "0x6014DA8")]
    [Address(RVA = "0x1424630", Offset = "0x1423030", VA = "0x181424630")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DA8 token=0x6014DA8 RVA=0x1424630");
    }

    [Token(Token = "0x6014DA9")]
    [Address(RVA = "0x1424730", Offset = "0x1423130", VA = "0x181424730")]
    public void ChangeMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DA9 token=0x6014DA9 RVA=0x1424730");
    }

    [Token(Token = "0x6014DAA")]
    [Address(RVA = "0xA84C10", Offset = "0xA83610", VA = "0x180A84C10")]
    public RandomMaterialChanger()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014DAA token=0x6014DAA RVA=0xA84C10");
    }
}

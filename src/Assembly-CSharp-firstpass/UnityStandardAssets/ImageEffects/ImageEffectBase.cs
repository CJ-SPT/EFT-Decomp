// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000042")]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("")]
public class ImageEffectBase : MonoBehaviour
{
    [Token(Token = "0x40001E7")]
    [FieldOffset(Offset = "0x20")]
    public Shader shader;

    [Token(Token = "0x40001E8")]
    [FieldOffset(Offset = "0x28")]
    private Material m_Material;

    [Token(Token = "0x1700000C")]
    protected Material material
    {
        [Token(Token = "0x6000101")]
        [Address(RVA = "0x6E5C20", Offset = "0x6E4620", VA = "0x1806E5C20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000101 token=0x6000101 RVA=0x6E5C20"); }
    }

    [Token(Token = "0x6000100")]
    [Address(RVA = "0x6E5B20", Offset = "0x6E4520", VA = "0x1806E5B20", Slot = "4")]
    protected virtual void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000100 token=0x6000100 RVA=0x6E5B20");
    }

    [Token(Token = "0x6000102")]
    [Address(RVA = "0x6E5DA0", Offset = "0x6E47A0", VA = "0x1806E5DA0", Slot = "5")]
    protected virtual void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000102 token=0x6000102 RVA=0x6E5DA0");
    }

    [Token(Token = "0x6000103")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public ImageEffectBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000103 token=0x6000103 RVA=0x6C3700");
    }
}

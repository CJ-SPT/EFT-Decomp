// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000E58")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/TopLight")]
public class TopLight : MonoBehaviour
{
    [Token(Token = "0x4005821")]
    [FieldOffset(Offset = "0x20")]
    public Shader TheShader;

    [Token(Token = "0x4005822")]
    [FieldOffset(Offset = "0x28")]
    public Color Color;

    [Token(Token = "0x4005823")]
    [FieldOffset(Offset = "0x38")]
    private Material _material;

    [Token(Token = "0x4005824")]
    [FieldOffset(Offset = "0x40")]
    private Color _lastColor;

    [Token(Token = "0x4005825")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _color;

    [Token(Token = "0x17000F00")]
    private Material Mat
    {
        [Token(Token = "0x600615E")]
        [Address(RVA = "0x2032810", Offset = "0x2031210", VA = "0x182032810")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600615E token=0x600615E RVA=0x2032810"); }
    }

    [Token(Token = "0x600615F")]
    [Address(RVA = "0x2032A90", Offset = "0x2031490", VA = "0x182032A90")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600615F token=0x600615F RVA=0x2032A90");
    }

    [Token(Token = "0x6006160")]
    [Address(RVA = "0x2032C80", Offset = "0x2031680", VA = "0x182032C80")]
    protected void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006160 token=0x6006160 RVA=0x2032C80");
    }

    [Token(Token = "0x6006161")]
    [Address(RVA = "0x2032DB0", Offset = "0x20317B0", VA = "0x182032DB0")]
    [ImageEffectOpaque]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006161 token=0x6006161 RVA=0x2032DB0");
    }

    [Token(Token = "0x6006162")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public TopLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006162 token=0x6006162 RVA=0x6C3700");
    }

    [Token(Token = "0x6006163")]
    [Address(RVA = "0x2032FE0", Offset = "0x20319E0", VA = "0x182032FE0")]
    static TopLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006163 token=0x6006163 RVA=0x2032FE0");
    }
}

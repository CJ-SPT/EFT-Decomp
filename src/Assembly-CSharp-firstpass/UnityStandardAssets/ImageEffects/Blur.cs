// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x200002C")]
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Blur/Blur")]
public class Blur : MonoBehaviour
{
    [Token(Token = "0x4000116")]
    [FieldOffset(Offset = "0x20")]
    public int iterations;

    [Token(Token = "0x4000117")]
    [FieldOffset(Offset = "0x24")]
    public float blurSpread;

    [Token(Token = "0x4000118")]
    [FieldOffset(Offset = "0x28")]
    public Shader blurShader;

    [Token(Token = "0x4000119")]
    [FieldOffset(Offset = "0x0")]
    private static Material m_Material;

    [Token(Token = "0x17000007")]
    protected Material material
    {
        [Token(Token = "0x60000A1")]
        [Address(RVA = "0x6D40E0", Offset = "0x6D2AE0", VA = "0x1806D40E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A1 token=0x60000A1 RVA=0x6D40E0"); }
    }

    [Token(Token = "0x60000A2")]
    [Address(RVA = "0x6D42A0", Offset = "0x6D2CA0", VA = "0x1806D42A0")]
    protected void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A2 token=0x60000A2 RVA=0x6D42A0");
    }

    [Token(Token = "0x60000A3")]
    [Address(RVA = "0x6D43F0", Offset = "0x6D2DF0", VA = "0x1806D43F0")]
    protected void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A3 token=0x60000A3 RVA=0x6D43F0");
    }

    [Token(Token = "0x60000A4")]
    [Address(RVA = "0x6D4500", Offset = "0x6D2F00", VA = "0x1806D4500")]
    public void FourTapCone(RenderTexture source, RenderTexture dest, int iteration)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A4 token=0x60000A4 RVA=0x6D4500");
    }

    [Token(Token = "0x60000A5")]
    [Address(RVA = "0x6D4650", Offset = "0x6D3050", VA = "0x1806D4650")]
    private void DownSample4x(RenderTexture source, RenderTexture dest)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A5 token=0x60000A5 RVA=0x6D4650");
    }

    [Token(Token = "0x60000A6")]
    [Address(RVA = "0x6D4780", Offset = "0x6D3180", VA = "0x1806D4780")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A6 token=0x60000A6 RVA=0x6D4780");
    }

    [Token(Token = "0x60000A7")]
    [Address(RVA = "0x6D4C60", Offset = "0x6D3660", VA = "0x1806D4C60")]
    public Blur()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A7 token=0x60000A7 RVA=0x6D4C60");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000036")]
[ExecuteInEditMode]
[AddComponentMenu("Image Effects/Color Adjustments/Contrast Stretch")]
public class ContrastStretch : MonoBehaviour
{
    [Token(Token = "0x4000173")]
    [FieldOffset(Offset = "0x20")]
    public float adaptationSpeed;

    [Token(Token = "0x4000174")]
    [FieldOffset(Offset = "0x24")]
    public float limitMinimum;

    [Token(Token = "0x4000175")]
    [FieldOffset(Offset = "0x28")]
    public float limitMaximum;

    [Token(Token = "0x4000176")]
    [FieldOffset(Offset = "0x30")]
    private RenderTexture[] adaptRenderTex;

    [Token(Token = "0x4000177")]
    [FieldOffset(Offset = "0x38")]
    private int curAdaptIndex;

    [Token(Token = "0x4000178")]
    [FieldOffset(Offset = "0x40")]
    public Shader shaderLum;

    [Token(Token = "0x4000179")]
    [FieldOffset(Offset = "0x48")]
    private Material m_materialLum;

    [Token(Token = "0x400017A")]
    [FieldOffset(Offset = "0x50")]
    public Shader shaderReduce;

    [Token(Token = "0x400017B")]
    [FieldOffset(Offset = "0x58")]
    private Material m_materialReduce;

    [Token(Token = "0x400017C")]
    [FieldOffset(Offset = "0x60")]
    public Shader shaderAdapt;

    [Token(Token = "0x400017D")]
    [FieldOffset(Offset = "0x68")]
    private Material m_materialAdapt;

    [Token(Token = "0x400017E")]
    [FieldOffset(Offset = "0x70")]
    public Shader shaderApply;

    [Token(Token = "0x400017F")]
    [FieldOffset(Offset = "0x78")]
    private Material m_materialApply;

    [Token(Token = "0x4000180")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _adaptTex;

    [Token(Token = "0x4000181")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _curTex;

    [Token(Token = "0x4000182")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _adaptParams;

    [Token(Token = "0x17000008")]
    protected Material materialLum
    {
        [Token(Token = "0x60000D1")]
        [Address(RVA = "0x6DD4F0", Offset = "0x6DBEF0", VA = "0x1806DD4F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D1 token=0x60000D1 RVA=0x6DD4F0"); }
    }

    [Token(Token = "0x17000009")]
    protected Material materialReduce
    {
        [Token(Token = "0x60000D2")]
        [Address(RVA = "0x6DD670", Offset = "0x6DC070", VA = "0x1806DD670")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D2 token=0x60000D2 RVA=0x6DD670"); }
    }

    [Token(Token = "0x1700000A")]
    protected Material materialAdapt
    {
        [Token(Token = "0x60000D3")]
        [Address(RVA = "0x6DD7F0", Offset = "0x6DC1F0", VA = "0x1806DD7F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D3 token=0x60000D3 RVA=0x6DD7F0"); }
    }

    [Token(Token = "0x1700000B")]
    protected Material materialApply
    {
        [Token(Token = "0x60000D4")]
        [Address(RVA = "0x6DD970", Offset = "0x6DC370", VA = "0x1806DD970")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D4 token=0x60000D4 RVA=0x6DD970"); }
    }

    [Token(Token = "0x60000D5")]
    [Address(RVA = "0x6DDAF0", Offset = "0x6DC4F0", VA = "0x1806DDAF0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D5 token=0x60000D5 RVA=0x6DDAF0");
    }

    [Token(Token = "0x60000D6")]
    [Address(RVA = "0x6DDBF0", Offset = "0x6DC5F0", VA = "0x1806DDBF0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D6 token=0x60000D6 RVA=0x6DDBF0");
    }

    [Token(Token = "0x60000D7")]
    [Address(RVA = "0x6DDE00", Offset = "0x6DC800", VA = "0x1806DDE00")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D7 token=0x60000D7 RVA=0x6DDE00");
    }

    [Token(Token = "0x60000D8")]
    [Address(RVA = "0x6DE310", Offset = "0x6DCD10", VA = "0x1806DE310")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D8 token=0x60000D8 RVA=0x6DE310");
    }

    [Token(Token = "0x60000D9")]
    [Address(RVA = "0x6DE7B0", Offset = "0x6DD1B0", VA = "0x1806DE7B0")]
    private void CalculateAdaptation(Texture curTexture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D9 token=0x60000D9 RVA=0x6DE7B0");
    }

    [Token(Token = "0x60000DA")]
    [Address(RVA = "0x6DEA70", Offset = "0x6DD470", VA = "0x1806DEA70")]
    public ContrastStretch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000DA token=0x60000DA RVA=0x6DEA70");
    }

    [Token(Token = "0x60000DB")]
    [Address(RVA = "0x6DEB50", Offset = "0x6DD550", VA = "0x1806DEB50")]
    static ContrastStretch()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000DB token=0x60000DB RVA=0x6DEB50");
    }
}

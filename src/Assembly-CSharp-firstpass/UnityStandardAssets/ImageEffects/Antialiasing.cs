// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x200001D")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Other/Antialiasing")]
public class Antialiasing : PostEffectsBase
{
    [Token(Token = "0x4000080")]
    [FieldOffset(Offset = "0x30")]
    public AAMode mode;

    [Token(Token = "0x4000081")]
    [FieldOffset(Offset = "0x34")]
    public bool showGeneratedNormals;

    [Token(Token = "0x4000082")]
    [FieldOffset(Offset = "0x38")]
    public float offsetScale;

    [Token(Token = "0x4000083")]
    [FieldOffset(Offset = "0x3C")]
    public float blurRadius;

    [Token(Token = "0x4000084")]
    [FieldOffset(Offset = "0x40")]
    public float edgeThresholdMin;

    [Token(Token = "0x4000085")]
    [FieldOffset(Offset = "0x44")]
    public float edgeThreshold;

    [Token(Token = "0x4000086")]
    [FieldOffset(Offset = "0x48")]
    public float edgeSharpness;

    [Token(Token = "0x4000087")]
    [FieldOffset(Offset = "0x4C")]
    public bool dlaaSharp;

    [Token(Token = "0x4000088")]
    [FieldOffset(Offset = "0x50")]
    public Shader ssaaShader;

    [Token(Token = "0x4000089")]
    [FieldOffset(Offset = "0x58")]
    private Material ssaa;

    [Token(Token = "0x400008A")]
    [FieldOffset(Offset = "0x60")]
    public Shader dlaaShader;

    [Token(Token = "0x400008B")]
    [FieldOffset(Offset = "0x68")]
    private Material dlaa;

    [Token(Token = "0x400008C")]
    [FieldOffset(Offset = "0x70")]
    public Shader nfaaShader;

    [Token(Token = "0x400008D")]
    [FieldOffset(Offset = "0x78")]
    private Material nfaa;

    [Token(Token = "0x400008E")]
    [FieldOffset(Offset = "0x80")]
    public Shader shaderFXAAPreset2;

    [Token(Token = "0x400008F")]
    [FieldOffset(Offset = "0x88")]
    private Material materialFXAAPreset2;

    [Token(Token = "0x4000090")]
    [FieldOffset(Offset = "0x90")]
    public Shader shaderFXAAPreset3;

    [Token(Token = "0x4000091")]
    [FieldOffset(Offset = "0x98")]
    private Material materialFXAAPreset3;

    [Token(Token = "0x4000092")]
    [FieldOffset(Offset = "0xA0")]
    public Shader shaderFXAAII;

    [Token(Token = "0x4000093")]
    [FieldOffset(Offset = "0xA8")]
    private Material materialFXAAII;

    [Token(Token = "0x4000094")]
    [FieldOffset(Offset = "0xB0")]
    public Shader shaderFXAAIII;

    [Token(Token = "0x4000095")]
    [FieldOffset(Offset = "0xB8")]
    private Material materialFXAAIII;

    [Token(Token = "0x4000096")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _edgeThresholdMin;

    [Token(Token = "0x4000097")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _edgeThreshold;

    [Token(Token = "0x4000098")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _edgeSharpness;

    [Token(Token = "0x4000099")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _offsetScale;

    [Token(Token = "0x400009A")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _blurRadius;

    [Token(Token = "0x6000087")]
    [Address(RVA = "0x6CD920", Offset = "0x6CC320", VA = "0x1806CD920")]
    public Material CurrentAAMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000087 token=0x6000087 RVA=0x6CD920");
    }

    [Token(Token = "0x6000088")]
    [Address(RVA = "0x6CD990", Offset = "0x6CC390", VA = "0x1806CD990", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000088 token=0x6000088 RVA=0x6CD990");
    }

    [Token(Token = "0x6000089")]
    [Address(RVA = "0x6CDD50", Offset = "0x6CC750", VA = "0x1806CDD50")]
    public void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000089 token=0x6000089 RVA=0x6CDD50");
    }

    [Token(Token = "0x600008A")]
    [Address(RVA = "0x6CE540", Offset = "0x6CCF40", VA = "0x1806CE540")]
    public Antialiasing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008A token=0x600008A RVA=0x6CE540");
    }

    [Token(Token = "0x600008B")]
    [Address(RVA = "0x6CE5C0", Offset = "0x6CCFC0", VA = "0x1806CE5C0")]
    static Antialiasing()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008B token=0x600008B RVA=0x6CE5C0");
    }
}

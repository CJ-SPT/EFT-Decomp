// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x200000E")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Screen Space Ambient Occlusion")]
public class SSAOEffect : MonoBehaviour
{
    [Token(Token = "0x200000F")]
    public enum SSAOSamples
    {
        [Token(Token = "0x4000042")]
        Low,

        [Token(Token = "0x4000043")]
        Medium,

        [Token(Token = "0x4000044")]
        High,
    }

    [Token(Token = "0x400002F")]
    [FieldOffset(Offset = "0x20")]
    public float m_Radius;

    [Token(Token = "0x4000030")]
    [FieldOffset(Offset = "0x24")]
    public SSAOSamples m_SampleCount;

    [Token(Token = "0x4000031")]
    [FieldOffset(Offset = "0x28")]
    public float m_OcclusionIntensity;

    [Token(Token = "0x4000032")]
    [FieldOffset(Offset = "0x2C")]
    public int m_Blur;

    [Token(Token = "0x4000033")]
    [FieldOffset(Offset = "0x30")]
    public int m_Downsampling;

    [Token(Token = "0x4000034")]
    [FieldOffset(Offset = "0x34")]
    public float m_OcclusionAttenuation;

    [Token(Token = "0x4000035")]
    [FieldOffset(Offset = "0x38")]
    public float m_MinZ;

    [Token(Token = "0x4000036")]
    [FieldOffset(Offset = "0x3C")]
    public float FogDensity;

    [Token(Token = "0x4000037")]
    [FieldOffset(Offset = "0x40")]
    public float Bias;

    [Token(Token = "0x4000038")]
    [FieldOffset(Offset = "0x48")]
    public Shader m_SSAOShader;

    [Token(Token = "0x4000039")]
    [FieldOffset(Offset = "0x50")]
    private Material m_SSAOMaterial;

    [Token(Token = "0x400003A")]
    [FieldOffset(Offset = "0x58")]
    private bool m_Supported;

    [Token(Token = "0x400003B")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _farCorner;

    [Token(Token = "0x400003C")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _params;

    [Token(Token = "0x400003D")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _bias;

    [Token(Token = "0x400003E")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _texelOffsetScale;

    [Token(Token = "0x400003F")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _ssao;

    [Token(Token = "0x4000040")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _aofog;

    [Token(Token = "0x600004A")]
    [Address(RVA = "0x6C4210", Offset = "0x6C2C10", VA = "0x1806C4210")]
    private static Material CreateMaterial(Shader shader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004A token=0x600004A RVA=0x6C4210");
    }

    [Token(Token = "0x600004B")]
    [Address(RVA = "0x6C4330", Offset = "0x6C2D30", VA = "0x1806C4330")]
    private static void DestroyMaterial(Material mat)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004B token=0x600004B RVA=0x6C4330");
    }

    [Token(Token = "0x600004C")]
    [Address(RVA = "0x6C4450", Offset = "0x6C2E50", VA = "0x1806C4450")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004C token=0x600004C RVA=0x6C4450");
    }

    [Token(Token = "0x600004D")]
    [Address(RVA = "0x6C45B0", Offset = "0x6C2FB0", VA = "0x1806C45B0")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004D token=0x600004D RVA=0x6C45B0");
    }

    [Token(Token = "0x600004E")]
    [Address(RVA = "0x6C46E0", Offset = "0x6C30E0", VA = "0x1806C46E0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004E token=0x600004E RVA=0x6C46E0");
    }

    [Token(Token = "0x600004F")]
    [Address(RVA = "0x6C47C0", Offset = "0x6C31C0", VA = "0x1806C47C0")]
    private void CreateMaterials()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004F token=0x600004F RVA=0x6C47C0");
    }

    [Token(Token = "0x6000050")]
    [Address(RVA = "0x6C4A30", Offset = "0x6C3430", VA = "0x1806C4A30")]
    [ImageEffectOpaque]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000050 token=0x6000050 RVA=0x6C4A30");
    }

    [Token(Token = "0x6000051")]
    [Address(RVA = "0x6C5050", Offset = "0x6C3A50", VA = "0x1806C5050")]
    public SSAOEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000051 token=0x6000051 RVA=0x6C5050");
    }

    [Token(Token = "0x6000052")]
    [Address(RVA = "0x6C50E0", Offset = "0x6C3AE0", VA = "0x1806C50E0")]
    static SSAOEffect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000052 token=0x6000052 RVA=0x6C50E0");
    }
}

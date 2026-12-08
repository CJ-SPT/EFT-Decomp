// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x200004D")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Rendering/Screen Space Ambient Occlusion")]
public class ScreenSpaceAmbientOcclusion : MonoBehaviour
{
    [Token(Token = "0x200004E")]
    public enum SSAOSamples
    {
        [Token(Token = "0x4000255")]
        Low,

        [Token(Token = "0x4000256")]
        Medium,

        [Token(Token = "0x4000257")]
        High,
    }

    [Token(Token = "0x4000249")]
    [FieldOffset(Offset = "0x20")]
    public float m_Radius;

    [Token(Token = "0x400024A")]
    [FieldOffset(Offset = "0x24")]
    public SSAOSamples m_SampleCount;

    [Token(Token = "0x400024B")]
    [FieldOffset(Offset = "0x28")]
    public float m_OcclusionIntensity;

    [Token(Token = "0x400024C")]
    [FieldOffset(Offset = "0x2C")]
    public int m_Blur;

    [Token(Token = "0x400024D")]
    [FieldOffset(Offset = "0x30")]
    public int m_Downsampling;

    [Token(Token = "0x400024E")]
    [FieldOffset(Offset = "0x34")]
    public float m_OcclusionAttenuation;

    [Token(Token = "0x400024F")]
    [FieldOffset(Offset = "0x38")]
    public float m_MinZ;

    [Token(Token = "0x4000250")]
    [FieldOffset(Offset = "0x40")]
    public Shader m_SSAOShader;

    [Token(Token = "0x4000251")]
    [FieldOffset(Offset = "0x48")]
    private Material m_SSAOMaterial;

    [Token(Token = "0x4000252")]
    [FieldOffset(Offset = "0x50")]
    public Texture2D m_RandomTexture;

    [Token(Token = "0x4000253")]
    [FieldOffset(Offset = "0x58")]
    private bool m_Supported;

    [Token(Token = "0x6000139")]
    [Address(RVA = "0x6ED320", Offset = "0x6EBD20", VA = "0x1806ED320")]
    private static Material CreateMaterial(Shader shader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000139 token=0x6000139 RVA=0x6ED320");
    }

    [Token(Token = "0x600013A")]
    [Address(RVA = "0x6ED440", Offset = "0x6EBE40", VA = "0x1806ED440")]
    private static void DestroyMaterial(Material mat)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600013A token=0x600013A RVA=0x6ED440");
    }

    [Token(Token = "0x600013B")]
    [Address(RVA = "0x6ED560", Offset = "0x6EBF60", VA = "0x1806ED560")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600013B token=0x600013B RVA=0x6ED560");
    }

    [Token(Token = "0x600013C")]
    [Address(RVA = "0x6ED680", Offset = "0x6EC080", VA = "0x1806ED680")]
    private void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600013C token=0x600013C RVA=0x6ED680");
    }

    [Token(Token = "0x600013D")]
    [Address(RVA = "0x6ED7B0", Offset = "0x6EC1B0", VA = "0x1806ED7B0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600013D token=0x600013D RVA=0x6ED7B0");
    }

    [Token(Token = "0x600013E")]
    [Address(RVA = "0x6ED890", Offset = "0x6EC290", VA = "0x1806ED890")]
    private void CreateMaterials()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600013E token=0x600013E RVA=0x6ED890");
    }

    [Token(Token = "0x600013F")]
    [Address(RVA = "0x6EDB20", Offset = "0x6EC520", VA = "0x1806EDB20")]
    [ImageEffectOpaque]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600013F token=0x600013F RVA=0x6EDB20");
    }

    [Token(Token = "0x6000140")]
    [Address(RVA = "0x6EE250", Offset = "0x6ECC50", VA = "0x1806EE250")]
    public ScreenSpaceAmbientOcclusion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000140 token=0x6000140 RVA=0x6EE250");
    }
}

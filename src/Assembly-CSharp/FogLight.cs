// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Features.CustomLights;
using UnityEngine;
using UnityEngine.Rendering;

[Token(Token = "0x2000D26")]
[ExecuteInEditMode]
public class FogLight : LightOverride
{
    [Token(Token = "0x2000D27")]
    public enum TextureSize
    {
        [Token(Token = "0x4004DAD")]
        x256 = 0x100,

        [Token(Token = "0x4004DAE")]
        x512 = 0x200,

        [Token(Token = "0x4004DAF")]
        x1024 = 0x400,
    }

    [Token(Token = "0x4004D9A")]
    [FieldOffset(Offset = "0x48")]
    private CommandBuffer m_BufGrabShadowmap;

    [Token(Token = "0x4004D9B")]
    [FieldOffset(Offset = "0x50")]
    private CommandBuffer m_BufGrabShadowParams;

    [Token(Token = "0x4004D9C")]
    [FieldOffset(Offset = "0x58")]
    private RenderTexture m_Shadowmap;

    [Token(Token = "0x4004D9D")]
    [FieldOffset(Offset = "0x60")]
    private ComputeBuffer m_ShadowParamsCB;

    [Token(Token = "0x4004D9E")]
    [FieldOffset(Offset = "0x68")]
    public Shader m_BlurShadowmapShader;

    [Token(Token = "0x4004D9F")]
    [FieldOffset(Offset = "0x70")]
    private Material m_BlurShadowmapMaterial;

    [Token(Token = "0x4004DA0")]
    [FieldOffset(Offset = "0x78")]
    public Shader m_CopyShadowParamsShader;

    [Token(Token = "0x4004DA1")]
    [FieldOffset(Offset = "0x80")]
    private Material m_CopyShadowParamsMaterial;

    [Token(Token = "0x4004DA2")]
    [FieldOffset(Offset = "0x88")]
    private int[] temp;

    [Token(Token = "0x4004DA3")]
    [FieldOffset(Offset = "0x90")]
    public bool m_ForceOnForFog;

    [Token(Token = "0x4004DA4")]
    [FieldOffset(Offset = "0x91")]
    [Tooltip("Only one shadowed fog AreaLight at a time.")]
    [Header("Shadows")]
    public bool m_Shadows;

    [Token(Token = "0x4004DA5")]
    [FieldOffset(Offset = "0x94")]
    [Tooltip("Always at most half the res of the AreaLight's shadowmap.")]
    public TextureSize m_ShadowmapRes;

    [Token(Token = "0x4004DA6")]
    [FieldOffset(Offset = "0x98")]
    [Range(0f, 3f)]
    public int m_BlurIterations;

    [Token(Token = "0x4004DA7")]
    [FieldOffset(Offset = "0x9C")]
    [MinValue(0f)]
    public float m_BlurSize;

    [Token(Token = "0x4004DA8")]
    [FieldOffset(Offset = "0xA0")]
    [MinValue(0f)]
    [Tooltip("Affects shadow softness.")]
    public float m_ESMExponent;

    [Token(Token = "0x4004DA9")]
    [FieldOffset(Offset = "0xA4")]
    public bool m_Bounded;

    [Token(Token = "0x4004DAA")]
    [FieldOffset(Offset = "0xA5")]
    private bool m_AddedToLightManager;

    [Token(Token = "0x4004DAB")]
    [FieldOffset(Offset = "0xA8")]
    private RenderStackStructure.Features.CustomLights.AreaLight _areaLight;

    [Token(Token = "0x17000D95")]
    private bool directionalShadow
    {
        [Token(Token = "0x60059FA")]
        [Address(RVA = "0x1F4B9C0", Offset = "0x1F4A3C0", VA = "0x181F4B9C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059FA token=0x60059FA RVA=0x1F4B9C0"); }
    }

    [Token(Token = "0x60059FB")]
    [Address(RVA = "0x1F4B9F0", Offset = "0x1F4A3F0", VA = "0x181F4B9F0")]
    private void InitDirectionalShadowmap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059FB token=0x60059FB RVA=0x1F4B9F0");
    }

    [Token(Token = "0x60059FC")]
    [Address(RVA = "0x1F4BDD0", Offset = "0x1F4A7D0", VA = "0x181F4BDD0")]
    public void UpdateDirectionalShadowmap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059FC token=0x60059FC RVA=0x1F4BDD0");
    }

    [Token(Token = "0x60059FD")]
    [Address(RVA = "0x1F4C930", Offset = "0x1F4B330", VA = "0x181F4C930")]
    private void CleanupDirectionalShadowmap()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059FD token=0x60059FD RVA=0x1F4C930");
    }

    [Token(Token = "0x60059FE")]
    [Address(RVA = "0x1F4CA70", Offset = "0x1F4B470", VA = "0x181F4CA70")]
    public bool SetUpDirectionalShadowmapForSampling(bool shadows, ComputeShader cs, int kernel)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059FE token=0x60059FE RVA=0x1F4CA70");
    }

    [Token(Token = "0x60059FF")]
    [Address(RVA = "0x1F4CC50", Offset = "0x1F4B650", VA = "0x181F4CC50")]
    private void ReleaseTemporary(ref RenderTexture rt)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060059FF token=0x60059FF RVA=0x1F4CC50");
    }

    [Token(Token = "0x6005A00")]
    [Address(RVA = "0xD53260", Offset = "0xD51C60", VA = "0x180D53260", Slot = "4")]
    public override bool GetForceOn()
    {
        // Reimplemented token=0x06005A00 nativeRVA=0xD53260.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this.m_ForceOnForFog;
    }

    [Token(Token = "0x6005A01")]
    [Address(RVA = "0x1F4CDF0", Offset = "0x1F4B7F0", VA = "0x181F4CDF0")]
    private void AddToLightManager()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A01 token=0x6005A01 RVA=0x1F4CDF0");
    }

    [Token(Token = "0x6005A02")]
    [Address(RVA = "0x1F4D070", Offset = "0x1F4BA70", VA = "0x181F4D070")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A02 token=0x6005A02 RVA=0x1F4D070");
    }

    [Token(Token = "0x6005A03")]
    [Address(RVA = "0x1F4D070", Offset = "0x1F4BA70", VA = "0x181F4D070")]
    private void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A03 token=0x6005A03 RVA=0x1F4D070");
    }

    [Token(Token = "0x6005A04")]
    [Address(RVA = "0x1F4D080", Offset = "0x1F4BA80", VA = "0x181F4D080")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A04 token=0x6005A04 RVA=0x1F4D080");
    }

    [Token(Token = "0x6005A05")]
    [Address(RVA = "0x1F4D0D0", Offset = "0x1F4BAD0", VA = "0x181F4D0D0")]
    public FogLight()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005A05 token=0x6005A05 RVA=0x1F4D0D0");
    }
}

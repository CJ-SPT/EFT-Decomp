// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Prism.Utils;
using UnityEngine;

[Token(Token = "0x2000A80")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("PRISM/Prism Effects SSAO")]
public class PrismSSAO : MonoBehaviour
{
    [Token(Token = "0x4003ECB")]
    [FieldOffset(Offset = "0x20")]
    public PrismPreset currentPrismPreset;

    [Token(Token = "0x4003ECC")]
    [FieldOffset(Offset = "0x28")]
    private bool shouldSkipNextFrame;

    [Token(Token = "0x4003ECD")]
    [FieldOffset(Offset = "0x29")]
    public bool isParentPrism;

    [Token(Token = "0x4003ECE")]
    [FieldOffset(Offset = "0x2A")]
    public bool isChildPrism;

    [Token(Token = "0x4003ECF")]
    [FieldOffset(Offset = "0x30")]
    private RenderTexture depthTex;

    [Token(Token = "0x4003ED0")]
    [FieldOffset(Offset = "0x38")]
    public Material m_Material;

    [Token(Token = "0x4003ED1")]
    [FieldOffset(Offset = "0x40")]
    public Shader m_Shader;

    [Token(Token = "0x4003ED2")]
    [FieldOffset(Offset = "0x48")]
    public Material m_Material2;

    [Token(Token = "0x4003ED3")]
    [FieldOffset(Offset = "0x50")]
    public Shader m_Shader2;

    [Token(Token = "0x4003ED4")]
    [FieldOffset(Offset = "0x58")]
    public Material m_AOMaterial;

    [Token(Token = "0x4003ED5")]
    [FieldOffset(Offset = "0x60")]
    public Shader m_AOShader;

    [Token(Token = "0x4003ED6")]
    [FieldOffset(Offset = "0x68")]
    public Material m_Material3;

    [Token(Token = "0x4003ED7")]
    [FieldOffset(Offset = "0x70")]
    public Shader m_Shader3;

    [Token(Token = "0x4003ED8")]
    [FieldOffset(Offset = "0x78")]
    private Camera m_Camera;

    [Token(Token = "0x4003ED9")]
    [FieldOffset(Offset = "0x80")]
    private SSAA m_SSAA;

    [Token(Token = "0x4003EDA")]
    [FieldOffset(Offset = "0x88")]
    public Texture2D lensDirtTexture;

    [Token(Token = "0x4003EDB")]
    [FieldOffset(Offset = "0x90")]
    public bool useLensDirt;

    [Token(Token = "0x4003EDC")]
    [FieldOffset(Offset = "0x91")]
    public bool useAmbientObscurance;

    [Token(Token = "0x4003EDD")]
    [FieldOffset(Offset = "0x94")]
    public SampleCount aoSampleCount;

    [Token(Token = "0x4003EDE")]
    [FieldOffset(Offset = "0x98")]
    public bool useAODistanceCutoff;

    [Token(Token = "0x4003EDF")]
    [FieldOffset(Offset = "0x9C")]
    public float aoDistanceCutoffLength;

    [Token(Token = "0x4003EE0")]
    [FieldOffset(Offset = "0xA0")]
    public float aoDistanceCutoffStart;

    [Token(Token = "0x4003EE1")]
    [FieldOffset(Offset = "0xA4")]
    public float aoIntensity;

    [Token(Token = "0x4003EE2")]
    [FieldOffset(Offset = "0xA8")]
    public float aoMinIntensity;

    [Token(Token = "0x4003EE3")]
    [FieldOffset(Offset = "0xAC")]
    public float aoRadius;

    [Token(Token = "0x4003EE4")]
    [FieldOffset(Offset = "0xB0")]
    public bool aoDownsample;

    [Token(Token = "0x4003EE5")]
    [FieldOffset(Offset = "0xB4")]
    public AOBlurType aoBlurType;

    [Token(Token = "0x4003EE6")]
    [FieldOffset(Offset = "0xB8")]
    [Range(0f, 3f)]
    public int aoBlurIterations;

    [Token(Token = "0x4003EE7")]
    [FieldOffset(Offset = "0xBC")]
    public float aoBias;

    [Token(Token = "0x4003EE8")]
    [FieldOffset(Offset = "0xC0")]
    public float aoBlurFilterDistance;

    [Token(Token = "0x4003EE9")]
    [FieldOffset(Offset = "0xC4")]
    public float aoLightingContribution;

    [Token(Token = "0x4003EEA")]
    [FieldOffset(Offset = "0xC8")]
    public bool aoShowDebug;

    [Token(Token = "0x4003EEB")]
    [FieldOffset(Offset = "0xC9")]
    [Space(10f)]
    public bool advancedVignette;

    [Token(Token = "0x4003EEC")]
    [FieldOffset(Offset = "0xCA")]
    public bool advancedAO;

    [Token(Token = "0x4003EED")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _fogIntensity;

    [Token(Token = "0x4003EEE")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _vignetteIntensity;

    [Token(Token = "0x4003EEF")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _chromaticIntensity;

    [Token(Token = "0x4003EF0")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _gamma;

    [Token(Token = "0x4003EF1")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _dirtIntensity;

    [Token(Token = "0x4003EF2")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _lutAmount;

    [Token(Token = "0x4003EF3")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _secondLutAmount;

    [Token(Token = "0x4003EF4")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _useNoise;

    [Token(Token = "0x4003EF5")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _useNightVision;

    [Token(Token = "0x4003EF6")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _sunWeight;

    [Token(Token = "0x4003EF7")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _aoIntensity;

    [Token(Token = "0x4003EF8")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int _aoLuminanceWeighting;

    [Token(Token = "0x4003EF9")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int _aoSpiralTurns;

    [Token(Token = "0x4003EFA")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int _aoRadius;

    [Token(Token = "0x4003EFB")]
    [FieldOffset(Offset = "0x38")]
    private static readonly int _aoBias;

    [Token(Token = "0x4003EFC")]
    [FieldOffset(Offset = "0x3C")]
    private static readonly int _aoTargetScale;

    [Token(Token = "0x4003EFD")]
    [FieldOffset(Offset = "0x40")]
    private static readonly int _aoCutoff;

    [Token(Token = "0x4003EFE")]
    [FieldOffset(Offset = "0x44")]
    private static readonly int _aoCutoffRange;

    [Token(Token = "0x4003EFF")]
    [FieldOffset(Offset = "0x48")]
    private static readonly int _aoCameraModelView;

    [Token(Token = "0x4003F00")]
    [FieldOffset(Offset = "0x4C")]
    private static readonly int _aoProjInfo;

    [Token(Token = "0x4003F01")]
    [FieldOffset(Offset = "0x50")]
    private static readonly int _aoBlurVector;

    [Token(Token = "0x4003F02")]
    [FieldOffset(Offset = "0x54")]
    private static readonly int _aoTex;

    [Token(Token = "0x4003F03")]
    [FieldOffset(Offset = "0x58")]
    private static readonly int _aoSampleCount;

    [Token(Token = "0x17000BBE")]
    private RenderTextureFormat aoTextureFormat
    {
        [Token(Token = "0x6004A8A")]
        [Address(RVA = "0x6F35D0", Offset = "0x6F1FD0", VA = "0x1806F35D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A8A token=0x6004A8A RVA=0x6F35D0"); }
    }

    [Token(Token = "0x17000BBF")]
    public int aoSampleCountValue
    {
        [Token(Token = "0x6004A8B")]
        [Address(RVA = "0x1DF56B0", Offset = "0x1DF40B0", VA = "0x181DF56B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A8B token=0x6004A8B RVA=0x1DF56B0"); }
        [Token(Token = "0x6004A8C")]
        [Address(RVA = "0x13EA870", Offset = "0x13E9270", VA = "0x1813EA870")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A8C token=0x6004A8C RVA=0x13EA870"); }
    }

    [Token(Token = "0x17000BC0")]
    public bool UsingTerrain
    {
        [Token(Token = "0x6004A8D")]
        [Address(RVA = "0x1DF56F0", Offset = "0x1DF40F0", VA = "0x181DF56F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A8D token=0x6004A8D RVA=0x1DF56F0"); }
    }

    [Token(Token = "0x17000BC1")]
    public bool IsGBufferAvailable
    {
        [Token(Token = "0x6004A8E")]
        [Address(RVA = "0x1DF57C0", Offset = "0x1DF41C0", VA = "0x181DF57C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A8E token=0x6004A8E RVA=0x1DF57C0"); }
    }

    [Token(Token = "0x6004A8F")]
    [Address(RVA = "0x1DF5860", Offset = "0x1DF4260", VA = "0x181DF5860")]
    public Camera GetPrismCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A8F token=0x6004A8F RVA=0x1DF5860");
    }

    [Token(Token = "0x6004A90")]
    [Address(RVA = "0x1DF5A20", Offset = "0x1DF4420", VA = "0x181DF5A20")]
    public void SetPrismPreset(PrismPreset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A90 token=0x6004A90 RVA=0x1DF5A20");
    }

    [Token(Token = "0x6004A91")]
    [Address(RVA = "0x1DF5BE0", Offset = "0x1DF45E0", VA = "0x181DF5BE0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A91 token=0x6004A91 RVA=0x1DF5BE0");
    }

    [Token(Token = "0x6004A92")]
    [Address(RVA = "0x1DF65D0", Offset = "0x1DF4FD0", VA = "0x181DF65D0")]
    [ContextMenu("DontRenderDepthTexture")]
    private void DontRenderDepthTexture()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A92 token=0x6004A92 RVA=0x1DF65D0");
    }

    [Token(Token = "0x6004A93")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A93 token=0x6004A93 RVA=0x6C2000");
    }

    [Token(Token = "0x6004A94")]
    [Address(RVA = "0x1DF6670", Offset = "0x1DF5070", VA = "0x181DF6670")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A94 token=0x6004A94 RVA=0x1DF6670");
    }

    [Token(Token = "0x6004A95")]
    [Address(RVA = "0x1DF6F50", Offset = "0x1DF5950", VA = "0x181DF6F50")]
    private Material CreateMaterial(Shader shader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A95 token=0x6004A95 RVA=0x1DF6F50");
    }

    [Token(Token = "0x6004A96")]
    [Address(RVA = "0x1DF7070", Offset = "0x1DF5A70", VA = "0x181DF7070")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A96 token=0x6004A96 RVA=0x1DF7070");
    }

    [Token(Token = "0x6004A97")]
    [Address(RVA = "0x1DF7090", Offset = "0x1DF5A90", VA = "0x181DF7090")]
    private bool CreateMaterials()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A97 token=0x6004A97 RVA=0x1DF7090");
    }

    [Token(Token = "0x6004A98")]
    [Address(RVA = "0x1DF7850", Offset = "0x1DF6250", VA = "0x181DF7850")]
    public void UpdateShaderValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A98 token=0x6004A98 RVA=0x1DF7850");
    }

    [Token(Token = "0x6004A99")]
    [Address(RVA = "0x1DF7FA0", Offset = "0x1DF69A0", VA = "0x181DF7FA0")]
    private void SetAOShaderValues(Material aoMaterial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A99 token=0x6004A99 RVA=0x1DF7FA0");
    }

    [Token(Token = "0x6004A9A")]
    [Address(RVA = "0x1DF8650", Offset = "0x1DF7050", VA = "0x181DF8650")]
    [ImageEffectOpaque]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A9A token=0x6004A9A RVA=0x1DF8650");
    }

    [Token(Token = "0x6004A9B")]
    [Address(RVA = "0x1DF8FA0", Offset = "0x1DF79A0", VA = "0x181DF8FA0")]
    public PrismSSAO()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A9B token=0x6004A9B RVA=0x1DF8FA0");
    }

    [Token(Token = "0x6004A9C")]
    [Address(RVA = "0x1DF9050", Offset = "0x1DF7A50", VA = "0x181DF9050")]
    static PrismSSAO()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A9C token=0x6004A9C RVA=0x1DF9050");
    }
}

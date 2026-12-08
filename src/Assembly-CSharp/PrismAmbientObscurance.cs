// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using Prism.Utils;
using UnityEngine;

[Token(Token = "0x2000A7E")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class PrismAmbientObscurance : MonoBehaviour
{
    [Token(Token = "0x4003DD2")]
    [FieldOffset(Offset = "0x20")]
    public Material m_Material;

    [Token(Token = "0x4003DD3")]
    [FieldOffset(Offset = "0x28")]
    public Shader m_Shader;

    [Token(Token = "0x4003DD4")]
    [FieldOffset(Offset = "0x30")]
    public Material m_AOMaterial;

    [Token(Token = "0x4003DD5")]
    [FieldOffset(Offset = "0x38")]
    public Shader m_AOShader;

    [Token(Token = "0x4003DD6")]
    [FieldOffset(Offset = "0x40")]
    private Camera m_Camera;

    [Token(Token = "0x4003DD7")]
    [FieldOffset(Offset = "0x48")]
    private SSAA m_SSAA;

    [Token(Token = "0x4003DD8")]
    [FieldOffset(Offset = "0x50")]
    public bool useAmbientObscurance;

    [Token(Token = "0x4003DD9")]
    [FieldOffset(Offset = "0x54")]
    public SampleCount aoSampleCount;

    [Token(Token = "0x4003DDA")]
    [FieldOffset(Offset = "0x58")]
    public bool useAODistanceCutoff;

    [Token(Token = "0x4003DDB")]
    [FieldOffset(Offset = "0x5C")]
    public float aoDistanceCutoffLength;

    [Token(Token = "0x4003DDC")]
    [FieldOffset(Offset = "0x60")]
    public float aoDistanceCutoffStart;

    [Token(Token = "0x4003DDD")]
    [FieldOffset(Offset = "0x64")]
    public float aoIntensity;

    [Token(Token = "0x4003DDE")]
    [FieldOffset(Offset = "0x68")]
    public float aoMinIntensity;

    [Token(Token = "0x4003DDF")]
    [FieldOffset(Offset = "0x6C")]
    public float aoRadius;

    [Token(Token = "0x4003DE0")]
    [FieldOffset(Offset = "0x70")]
    public bool aoDownsample;

    [Token(Token = "0x4003DE1")]
    [FieldOffset(Offset = "0x74")]
    public AOBlurType aoBlurType;

    [Token(Token = "0x4003DE2")]
    [FieldOffset(Offset = "0x78")]
    [Range(0f, 3f)]
    public int aoBlurIterations;

    [Token(Token = "0x4003DE3")]
    [FieldOffset(Offset = "0x7C")]
    public float aoBias;

    [Token(Token = "0x4003DE4")]
    [FieldOffset(Offset = "0x80")]
    public float aoBlurFilterDistance;

    [Token(Token = "0x4003DE5")]
    [FieldOffset(Offset = "0x84")]
    public float aoLightingContribution;

    [Token(Token = "0x4003DE6")]
    [FieldOffset(Offset = "0x88")]
    public bool aoShowDebug;

    [Token(Token = "0x4003DE7")]
    [FieldOffset(Offset = "0x89")]
    public bool advancedAO;

    [Token(Token = "0x4003DE8")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _aoIntensity;

    [Token(Token = "0x4003DE9")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _aoLuminanceWeighting;

    [Token(Token = "0x4003DEA")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _aoSampleCount;

    [Token(Token = "0x4003DEB")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _aoSpiralTurns;

    [Token(Token = "0x4003DEC")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _aoRadius;

    [Token(Token = "0x4003DED")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _aoBias;

    [Token(Token = "0x4003DEE")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _aoTargetScale;

    [Token(Token = "0x4003DEF")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _aoCutoff;

    [Token(Token = "0x4003DF0")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _aoCutoffRange;

    [Token(Token = "0x4003DF1")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _aoCameraModelView;

    [Token(Token = "0x4003DF2")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _aoProjInfo;

    [Token(Token = "0x4003DF3")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int _aoTexPrismAo;

    [Token(Token = "0x4003DF4")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int _aoBlurVector;

    [Token(Token = "0x4003DF5")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int _aoTex;

    [Token(Token = "0x17000BB3")]
    private RenderTextureFormat aoTextureFormat
    {
        [Token(Token = "0x6004A47")]
        [Address(RVA = "0x6F35D0", Offset = "0x6F1FD0", VA = "0x1806F35D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A47 token=0x6004A47 RVA=0x6F35D0"); }
    }

    [Token(Token = "0x17000BB4")]
    public int aoSampleCountValue
    {
        [Token(Token = "0x6004A48")]
        [Address(RVA = "0x1DE4360", Offset = "0x1DE2D60", VA = "0x181DE4360")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A48 token=0x6004A48 RVA=0x1DE4360"); }
        [Token(Token = "0x6004A49")]
        [Address(RVA = "0xDBE330", Offset = "0xDBCD30", VA = "0x180DBE330")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A49 token=0x6004A49 RVA=0xDBE330"); }
    }

    [Token(Token = "0x17000BB5")]
    public bool UsingTerrain
    {
        [Token(Token = "0x6004A4A")]
        [Address(RVA = "0x1DE43A0", Offset = "0x1DE2DA0", VA = "0x181DE43A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A4A token=0x6004A4A RVA=0x1DE43A0"); }
    }

    [Token(Token = "0x17000BB6")]
    public bool IsGBufferAvailable
    {
        [Token(Token = "0x6004A4B")]
        [Address(RVA = "0x1DE4470", Offset = "0x1DE2E70", VA = "0x181DE4470")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A4B token=0x6004A4B RVA=0x1DE4470"); }
    }

    [Token(Token = "0x6004A4C")]
    [Address(RVA = "0x1DE4510", Offset = "0x1DE2F10", VA = "0x181DE4510")]
    public Camera GetPrismCamera()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A4C token=0x6004A4C RVA=0x1DE4510");
    }

    [Token(Token = "0x6004A4D")]
    [Address(RVA = "0x1DE46D0", Offset = "0x1DE30D0", VA = "0x181DE46D0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A4D token=0x6004A4D RVA=0x1DE46D0");
    }

    [Token(Token = "0x6004A4E")]
    [Address(RVA = "0x1DE4C60", Offset = "0x1DE3660", VA = "0x181DE4C60")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A4E token=0x6004A4E RVA=0x1DE4C60");
    }

    [Token(Token = "0x6004A4F")]
    [Address(RVA = "0x1DE5090", Offset = "0x1DE3A90", VA = "0x181DE5090")]
    private Material CreateMaterial(Shader shader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A4F token=0x6004A4F RVA=0x1DE5090");
    }

    [Token(Token = "0x6004A50")]
    [Address(RVA = "0x1DE51B0", Offset = "0x1DE3BB0", VA = "0x181DE51B0")]
    public void Reset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A50 token=0x6004A50 RVA=0x1DE51B0");
    }

    [Token(Token = "0x6004A51")]
    [Address(RVA = "0x1DE51D0", Offset = "0x1DE3BD0", VA = "0x181DE51D0")]
    private bool CreateMaterials()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A51 token=0x6004A51 RVA=0x1DE51D0");
    }

    [Token(Token = "0x6004A52")]
    [Address(RVA = "0x1DE5670", Offset = "0x1DE4070", VA = "0x181DE5670")]
    public void UpdateShaderValues()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A52 token=0x6004A52 RVA=0x1DE5670");
    }

    [Token(Token = "0x6004A53")]
    [Address(RVA = "0x1DE5B80", Offset = "0x1DE4580", VA = "0x181DE5B80")]
    private void SetAOShaderValues(Material aoMaterial)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A53 token=0x6004A53 RVA=0x1DE5B80");
    }

    [Token(Token = "0x6004A54")]
    [Address(RVA = "0x1DE6210", Offset = "0x1DE4C10", VA = "0x181DE6210")]
    [ImageEffectOpaque]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A54 token=0x6004A54 RVA=0x1DE6210");
    }

    [Token(Token = "0x6004A55")]
    [Address(RVA = "0x1DE6BB0", Offset = "0x1DE55B0", VA = "0x181DE6BB0")]
    public PrismAmbientObscurance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A55 token=0x6004A55 RVA=0x1DE6BB0");
    }

    [Token(Token = "0x6004A56")]
    [Address(RVA = "0x1DE6C40", Offset = "0x1DE5640", VA = "0x181DE6C40")]
    static PrismAmbientObscurance()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004A56 token=0x6004A56 RVA=0x1DE6C40");
    }
}

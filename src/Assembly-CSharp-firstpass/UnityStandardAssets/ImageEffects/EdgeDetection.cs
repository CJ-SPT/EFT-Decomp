// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x200003D")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Edge Detection/Edge Detection")]
public class EdgeDetection : PostEffectsBase
{
    [Token(Token = "0x200003E")]
    public enum EdgeDetectMode
    {
        [Token(Token = "0x40001D2")]
        TriangleDepthNormals,

        [Token(Token = "0x40001D3")]
        RobertsCrossDepthNormals,

        [Token(Token = "0x40001D4")]
        SobelDepth,

        [Token(Token = "0x40001D5")]
        SobelDepthThin,

        [Token(Token = "0x40001D6")]
        TriangleLuminance,
    }

    [Token(Token = "0x40001C6")]
    [FieldOffset(Offset = "0x30")]
    public EdgeDetectMode mode;

    [Token(Token = "0x40001C7")]
    [FieldOffset(Offset = "0x34")]
    public float sensitivityDepth;

    [Token(Token = "0x40001C8")]
    [FieldOffset(Offset = "0x38")]
    public float sensitivityNormals;

    [Token(Token = "0x40001C9")]
    [FieldOffset(Offset = "0x3C")]
    public float lumThreshold;

    [Token(Token = "0x40001CA")]
    [FieldOffset(Offset = "0x40")]
    public float edgeExp;

    [Token(Token = "0x40001CB")]
    [FieldOffset(Offset = "0x44")]
    public float sampleDist;

    [Token(Token = "0x40001CC")]
    [FieldOffset(Offset = "0x48")]
    public float edgesOnly;

    [Token(Token = "0x40001CD")]
    [FieldOffset(Offset = "0x4C")]
    public Color edgesOnlyBgColor;

    [Token(Token = "0x40001CE")]
    [FieldOffset(Offset = "0x60")]
    public Shader edgeDetectShader;

    [Token(Token = "0x40001CF")]
    [FieldOffset(Offset = "0x68")]
    private Material edgeDetectMaterial;

    [Token(Token = "0x40001D0")]
    [FieldOffset(Offset = "0x70")]
    private EdgeDetectMode oldMode;

    [Token(Token = "0x60000F0")]
    [Address(RVA = "0x6E40C0", Offset = "0x6E2AC0", VA = "0x1806E40C0", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F0 token=0x60000F0 RVA=0x6E40C0");
    }

    [Token(Token = "0x60000F1")]
    [Address(RVA = "0x6E4170", Offset = "0x6E2B70", VA = "0x1806E4170")]
    private new void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F1 token=0x60000F1 RVA=0x6E4170");
    }

    [Token(Token = "0x60000F2")]
    [Address(RVA = "0x6E4180", Offset = "0x6E2B80", VA = "0x1806E4180")]
    private void SetCameraFlag()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F2 token=0x60000F2 RVA=0x6E4180");
    }

    [Token(Token = "0x60000F3")]
    [Address(RVA = "0x6E42C0", Offset = "0x6E2CC0", VA = "0x1806E42C0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F3 token=0x60000F3 RVA=0x6E42C0");
    }

    [Token(Token = "0x60000F4")]
    [Address(RVA = "0x6E42D0", Offset = "0x6E2CD0", VA = "0x1806E42D0")]
    [ImageEffectOpaque]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F4 token=0x60000F4 RVA=0x6E42D0");
    }

    [Token(Token = "0x60000F5")]
    [Address(RVA = "0x6E4570", Offset = "0x6E2F70", VA = "0x1806E4570")]
    public EdgeDetection()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000F5 token=0x60000F5 RVA=0x6E4570");
    }
}

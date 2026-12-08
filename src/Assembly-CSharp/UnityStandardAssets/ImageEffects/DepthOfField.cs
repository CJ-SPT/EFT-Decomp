// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace UnityStandardAssets.ImageEffects;

[Token(Token = "0x2000FAB")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Camera/Depth of Field (Lens Blur, Scatter, DX11)")]
public class DepthOfField : PostEffectsBase, IDepthOfField
{
    [Token(Token = "0x2000FAC")]
    public enum BlurType
    {
        [Token(Token = "0x40061F8")]
        DiscBlur,

        [Token(Token = "0x40061F9")]
        DX11,
    }

    [Token(Token = "0x2000FAD")]
    public enum BlurSampleCount
    {
        [Token(Token = "0x40061FB")]
        Low,

        [Token(Token = "0x40061FC")]
        Medium,

        [Token(Token = "0x40061FD")]
        High,
    }

    [Token(Token = "0x40061D3")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _fgOverlap;

    [Token(Token = "0x40061D4")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _offsets;

    [Token(Token = "0x40061D5")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _curveParams;

    [Token(Token = "0x40061D6")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _blurredColor;

    [Token(Token = "0x40061D7")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _spawnHeuristic;

    [Token(Token = "0x40061D8")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _bokehParams;

    [Token(Token = "0x40061D9")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _fgCocMask;

    [Token(Token = "0x40061DA")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _pointBuffer;

    [Token(Token = "0x40061DB")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _mainTex;

    [Token(Token = "0x40061DC")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _screen;

    [Token(Token = "0x40061DD")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _lowRez;

    [Token(Token = "0x40061DE")]
    [FieldOffset(Offset = "0x30")]
    private float _focalDistance01;

    [Token(Token = "0x40061DF")]
    [FieldOffset(Offset = "0x38")]
    private ComputeBuffer _cbDrawArgs;

    [Token(Token = "0x40061E0")]
    [FieldOffset(Offset = "0x40")]
    private ComputeBuffer _cbPoints;

    [Token(Token = "0x40061E1")]
    [FieldOffset(Offset = "0x48")]
    private float _internalBlurWidth;

    [Token(Token = "0x40061E2")]
    [FieldOffset(Offset = "0x50")]
    private Camera _camera;

    [Token(Token = "0x40061E3")]
    [FieldOffset(Offset = "0x58")]
    public bool visualizeFocus;

    [Token(Token = "0x40061E4")]
    [FieldOffset(Offset = "0x5C")]
    public float focalLength;

    [Token(Token = "0x40061E5")]
    [FieldOffset(Offset = "0x60")]
    public float focalSize;

    [Token(Token = "0x40061E6")]
    [FieldOffset(Offset = "0x64")]
    public float aperture;

    [Token(Token = "0x40061E7")]
    [FieldOffset(Offset = "0x68")]
    public Transform focalTransform;

    [Token(Token = "0x40061E8")]
    [FieldOffset(Offset = "0x70")]
    public float maxBlurSize;

    [Token(Token = "0x40061E9")]
    [FieldOffset(Offset = "0x74")]
    public bool highResolution;

    [Token(Token = "0x40061EA")]
    [FieldOffset(Offset = "0x78")]
    public BlurType blurType;

    [Token(Token = "0x40061EB")]
    [FieldOffset(Offset = "0x7C")]
    public BlurSampleCount blurSampleCount;

    [Token(Token = "0x40061EC")]
    [FieldOffset(Offset = "0x80")]
    public bool nearBlur;

    [Token(Token = "0x40061ED")]
    [FieldOffset(Offset = "0x84")]
    public float foregroundOverlap;

    [Token(Token = "0x40061EE")]
    [FieldOffset(Offset = "0x88")]
    public Shader dofHdrShader;

    [Token(Token = "0x40061EF")]
    [FieldOffset(Offset = "0x90")]
    private Material dofHdrMaterial;

    [Token(Token = "0x40061F0")]
    [FieldOffset(Offset = "0x98")]
    public Shader dx11BokehShader;

    [Token(Token = "0x40061F1")]
    [FieldOffset(Offset = "0xA0")]
    private Material dx11bokehMaterial;

    [Token(Token = "0x40061F2")]
    [FieldOffset(Offset = "0xA8")]
    public float dx11BokehThreshold;

    [Token(Token = "0x40061F3")]
    [FieldOffset(Offset = "0xAC")]
    public float dx11SpawnHeuristic;

    [Token(Token = "0x40061F4")]
    [FieldOffset(Offset = "0xB0")]
    public Texture2D dx11BokehTexture;

    [Token(Token = "0x40061F5")]
    [FieldOffset(Offset = "0xB8")]
    public float dx11BokehScale;

    [Token(Token = "0x40061F6")]
    [FieldOffset(Offset = "0xBC")]
    public float dx11BokehIntensity;

    [Token(Token = "0x1700104D")]
    public bool Enabled
    {
        [Token(Token = "0x6006A03")]
        [Address(RVA = "0x8209B0", Offset = "0x81F3B0", VA = "0x1808209B0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A03 token=0x6006A03 RVA=0x8209B0"); }
        [Token(Token = "0x6006A04")]
        [Address(RVA = "0x820A50", Offset = "0x81F450", VA = "0x180820A50", Slot = "6")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A04 token=0x6006A04 RVA=0x820A50"); }
    }

    [Token(Token = "0x6006A05")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void SetFocalLength(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A05 token=0x6006A05 RVA=0x6C2000");
    }

    [Token(Token = "0x6006A06")]
    [Address(RVA = "0x212B420", Offset = "0x2129E20", VA = "0x18212B420", Slot = "4")]
    public override bool CheckResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A06 token=0x6006A06 RVA=0x212B420");
    }

    [Token(Token = "0x6006A07")]
    [Address(RVA = "0x212B560", Offset = "0x2129F60", VA = "0x18212B560")]
    public void CopyParametersFrom(DepthOfField other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A07 token=0x6006A07 RVA=0x212B560");
    }

    [Token(Token = "0x6006A08")]
    [Address(RVA = "0x212B610", Offset = "0x212A010", VA = "0x18212B610")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A08 token=0x6006A08 RVA=0x212B610");
    }

    [Token(Token = "0x6006A09")]
    [Address(RVA = "0x212B6A0", Offset = "0x212A0A0", VA = "0x18212B6A0")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A09 token=0x6006A09 RVA=0x212B6A0");
    }

    [Token(Token = "0x6006A0A")]
    [Address(RVA = "0x212B750", Offset = "0x212A150", VA = "0x18212B750")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A0A token=0x6006A0A RVA=0x212B750");
    }

    [Token(Token = "0x6006A0B")]
    [Address(RVA = "0x212BAF0", Offset = "0x212A4F0", VA = "0x18212BAF0")]
    private void ReleaseComputeResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A0B token=0x6006A0B RVA=0x212BAF0");
    }

    [Token(Token = "0x6006A0C")]
    [Address(RVA = "0x212BBE0", Offset = "0x212A5E0", VA = "0x18212BBE0")]
    private void CreateComputeResources()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A0C token=0x6006A0C RVA=0x212BBE0");
    }

    [Token(Token = "0x6006A0D")]
    [Address(RVA = "0x212BDD0", Offset = "0x212A7D0", VA = "0x18212BDD0")]
    private float GetFocalDistance01(float worldDist)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A0D token=0x6006A0D RVA=0x212BDD0");
    }

    [Token(Token = "0x6006A0E")]
    [Address(RVA = "0x212C120", Offset = "0x212AB20", VA = "0x18212C120")]
    private void WriteCoc(RenderTexture fromTo, bool fgDilate)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A0E token=0x6006A0E RVA=0x212C120");
    }

    [Token(Token = "0x6006A0F")]
    [Address(RVA = "0x212C5C0", Offset = "0x212AFC0", VA = "0x18212C5C0")]
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A0F token=0x6006A0F RVA=0x212C5C0");
    }

    [Token(Token = "0x6006A10")]
    [Address(RVA = "0x212E4E0", Offset = "0x212CEE0", VA = "0x18212E4E0")]
    public DepthOfField()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A10 token=0x6006A10 RVA=0x212E4E0");
    }

    [Token(Token = "0x6006A11")]
    [Address(RVA = "0x212E590", Offset = "0x212CF90", VA = "0x18212E590")]
    static DepthOfField()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006A11 token=0x6006A11 RVA=0x212E590");
    }
}

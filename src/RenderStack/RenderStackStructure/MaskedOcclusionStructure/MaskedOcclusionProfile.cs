// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.MaskedOcclusionStructure;

[Token(Token = "0x20001BA")]
[CreateAssetMenu(menuName = "RenderStack/Features/Masked Occlusion")]
public class MaskedOcclusionProfile : FeatureProfile<MaskedOcclusion>
{
    [Token(Token = "0x4000D3C")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _aoPass;

    [Token(Token = "0x4000D3D")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private InjectionPoint _maskPass;

    [Token(Token = "0x4000D3E")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Shader _aoShader;

    [Token(Token = "0x4000D3F")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private Shader _maskShader;

    [Token(Token = "0x4000D40")]
    [FieldOffset(Offset = "0x40")]
    [Tooltip("Degree of darkness produced by the effect.")]
    [SerializeField]
    [Range(0f, 4f)]
    private float _intensity;

    [Token(Token = "0x4000D41")]
    [FieldOffset(Offset = "0x44")]
    [Tooltip("Radius of sample points, which affects extent of darkened areas.")]
    [SerializeField]
    private float _radius;

    [Token(Token = "0x4000D42")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("If true, the effect would be only applied for prerendered mask.")]
    [SerializeField]
    private bool _useMask;

    [Token(Token = "0x4000D43")]
    [FieldOffset(Offset = "0x4C")]
    [Tooltip("CutOff Distance.")]
    [SerializeField]
    private float _cutOffDistance;

    [Token(Token = "0x4000D44")]
    [FieldOffset(Offset = "0x50")]
    [Tooltip("Number of sample points, which affects quality and performance.")]
    [SerializeField]
    private SampleCount _sampleCount;

    [Token(Token = "0x4000D45")]
    [FieldOffset(Offset = "0x54")]
    [Tooltip("Halves the resolution of the effect to increase performance.")]
    [SerializeField]
    private bool _downsampling;

    [Token(Token = "0x17000538")]
    public Shader AoShader
    {
        [Token(Token = "0x6000C5B")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C5B token=0x6000C5B RVA=0x78C440"); }
    }

    [Token(Token = "0x17000539")]
    public Shader MaskShader
    {
        [Token(Token = "0x6000C5C")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C5C token=0x6000C5C RVA=0x72C150"); }
    }

    [Token(Token = "0x1700053A")]
    public InjectionPoint AoPass
    {
        [Token(Token = "0x6000C5D")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C5D token=0x6000C5D RVA=0x710A10"); }
    }

    [Token(Token = "0x1700053B")]
    public InjectionPoint MaskPass
    {
        [Token(Token = "0x6000C5E")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C5E token=0x6000C5E RVA=0x7246A0"); }
    }

    [Token(Token = "0x1700053C")]
    public float Intensity
    {
        [Token(Token = "0x6000C5F")]
        [Address(RVA = "0x715F40", Offset = "0x714940", VA = "0x180715F40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C5F token=0x6000C5F RVA=0x715F40"); }
    }

    [Token(Token = "0x1700053D")]
    public bool UseMask
    {
        [Token(Token = "0x6000C60")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C60 token=0x6000C60 RVA=0x751BB0"); }
    }

    [Token(Token = "0x1700053E")]
    public float Radius
    {
        [Token(Token = "0x6000C61")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C61 token=0x6000C61 RVA=0xE16DA0"); }
    }

    [Token(Token = "0x1700053F")]
    public float CutOffDistance
    {
        [Token(Token = "0x6000C62")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C62 token=0x6000C62 RVA=0xE486D0"); }
    }

    [Token(Token = "0x17000540")]
    public SampleCount SampleCount
    {
        [Token(Token = "0x6000C63")]
        [Address(RVA = "0x73EC80", Offset = "0x73D680", VA = "0x18073EC80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C63 token=0x6000C63 RVA=0x73EC80"); }
    }

    [Token(Token = "0x17000541")]
    public bool Downsampling
    {
        [Token(Token = "0x6000C64")]
        [Address(RVA = "0x1A08CF0", Offset = "0x1A076F0", VA = "0x181A08CF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C64 token=0x6000C64 RVA=0x1A08CF0"); }
    }

    [Token(Token = "0x6000C65")]
    [Address(RVA = "0x4B1CC90", Offset = "0x4B1B690", VA = "0x184B1CC90", Slot = "5")]
    protected override MaskedOcclusion CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C65 token=0x6000C65 RVA=0x4B1CC90");
    }

    [Token(Token = "0x6000C66")]
    [Address(RVA = "0x4B1CCF0", Offset = "0x4B1B6F0", VA = "0x184B1CCF0")]
    public MaskedOcclusionProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000C66 token=0x6000C66 RVA=0x4B1CCF0");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using UnityEngine;

namespace RenderStackStructure.DistantShadowsStructure;

[Token(Token = "0x20002AF")]
[CreateAssetMenu(menuName = "RenderStack/Features/Distant Shadows")]
public sealed class DistantShadowsProfile : FeatureProfile<DistantShadows>
{
    [Token(Token = "0x4001204")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private InjectionPoint _setup;

    [Token(Token = "0x4001205")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private InjectionPoint _cleanup;

    [Token(Token = "0x4001206")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private RenderStackStructure.Data.CameraType _sourceCameraType;

    [Token(Token = "0x4001207")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [Min(0f)]
    private float _minimumCasterSize;

    [Token(Token = "0x4001208")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private bool _disableWind;

    [Token(Token = "0x4001209")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    [Min(256f)]
    private int _resolution;

    [Token(Token = "0x400120A")]
    [FieldOffset(Offset = "0x44")]
    [SerializeField]
    [Min(1f)]
    private float _halfExtent;

    [Token(Token = "0x400120B")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    [Min(0f)]
    private float _lightOffset;

    [Token(Token = "0x400120C")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    [Min(1f)]
    private float _depth;

    [Token(Token = "0x400120D")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [Min(1f)]
    private int _drawsPerFrame;

    [Token(Token = "0x400120E")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    [Min(1f)]
    private int _instancesPerFrame;

    [Token(Token = "0x400120F")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    [Range(0.05f, 10f)]
    private float _rebuildAngle;

    [Token(Token = "0x4001210")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    [Min(1f)]
    private float _rebuildDistance;

    [Token(Token = "0x4001211")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    [Range(1f, 90f)]
    private float _instantRebuildAngle;

    [Token(Token = "0x4001212")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    [Min(0f)]
    private float _maximumBlendTime;

    [Token(Token = "0x4001213")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    [Min(0f)]
    private float _depthBias;

    [Token(Token = "0x4001214")]
    [FieldOffset(Offset = "0x6C")]
    [SerializeField]
    [Min(0f)]
    private float _normalBias;

    [Token(Token = "0x4001215")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    [Range(0f, 4f)]
    private float _filterRadius;

    [Token(Token = "0x4001216")]
    [FieldOffset(Offset = "0x74")]
    [SerializeField]
    [Range(0.01f, 1f)]
    private float _cascadeBlend;

    [Token(Token = "0x4001217")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    [Range(0.001f, 0.5f)]
    private float _edgeFade;

    [Token(Token = "0x4001218")]
    [FieldOffset(Offset = "0x7C")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _farVegetationLight;

    [Token(Token = "0x17000719")]
    public InjectionPoint Setup
    {
        [Token(Token = "0x600122A")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600122A token=0x600122A RVA=0x710A10"); }
    }

    [Token(Token = "0x1700071A")]
    public InjectionPoint Cleanup
    {
        [Token(Token = "0x600122B")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600122B token=0x600122B RVA=0x7246A0"); }
    }

    [Token(Token = "0x1700071B")]
    public RenderStackStructure.Data.CameraType SourceCameraType
    {
        [Token(Token = "0x600122C")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600122C token=0x600122C RVA=0x78C440"); }
    }

    [Token(Token = "0x1700071C")]
    public float MinimumCasterSize
    {
        [Token(Token = "0x600122D")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600122D token=0x600122D RVA=0x715F00"); }
    }

    [Token(Token = "0x1700071D")]
    public bool DisableWind
    {
        [Token(Token = "0x600122E")]
        [Address(RVA = "0xBD7B00", Offset = "0xBD6500", VA = "0x180BD7B00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600122E token=0x600122E RVA=0xBD7B00"); }
    }

    [Token(Token = "0x1700071E")]
    public int Resolution
    {
        [Token(Token = "0x600122F")]
        [Address(RVA = "0x759E00", Offset = "0x758800", VA = "0x180759E00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600122F token=0x600122F RVA=0x759E00"); }
    }

    [Token(Token = "0x1700071F")]
    public float HalfExtent
    {
        [Token(Token = "0x6001230")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001230 token=0x6001230 RVA=0xE16DA0"); }
    }

    [Token(Token = "0x17000720")]
    public float LightOffset
    {
        [Token(Token = "0x6001231")]
        [Address(RVA = "0xCCD1F0", Offset = "0xCCBBF0", VA = "0x180CCD1F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001231 token=0x6001231 RVA=0xCCD1F0"); }
    }

    [Token(Token = "0x17000721")]
    public float Depth
    {
        [Token(Token = "0x6001232")]
        [Address(RVA = "0xE486D0", Offset = "0xE470D0", VA = "0x180E486D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001232 token=0x6001232 RVA=0xE486D0"); }
    }

    [Token(Token = "0x17000722")]
    public int DrawsPerFrame
    {
        [Token(Token = "0x6001233")]
        [Address(RVA = "0x73EC80", Offset = "0x73D680", VA = "0x18073EC80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001233 token=0x6001233 RVA=0x73EC80"); }
    }

    [Token(Token = "0x17000723")]
    public int InstancesPerFrame
    {
        [Token(Token = "0x6001234")]
        [Address(RVA = "0xDBE320", Offset = "0xDBCD20", VA = "0x180DBE320")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001234 token=0x6001234 RVA=0xDBE320"); }
    }

    [Token(Token = "0x17000724")]
    public float RebuildAngle
    {
        [Token(Token = "0x6001235")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001235 token=0x6001235 RVA=0x927B40"); }
    }

    [Token(Token = "0x17000725")]
    public float RebuildDistance
    {
        [Token(Token = "0x6001236")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001236 token=0x6001236 RVA=0xBE6B20"); }
    }

    [Token(Token = "0x17000726")]
    public float InstantRebuildAngle
    {
        [Token(Token = "0x6001237")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001237 token=0x6001237 RVA=0xBE6AA0"); }
    }

    [Token(Token = "0x17000727")]
    public float MaximumBlendTime
    {
        [Token(Token = "0x6001238")]
        [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001238 token=0x6001238 RVA=0x78D420"); }
    }

    [Token(Token = "0x17000728")]
    public float DepthBias
    {
        [Token(Token = "0x6001239")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001239 token=0x6001239 RVA=0xBE6AB0"); }
    }

    [Token(Token = "0x17000729")]
    public float NormalBias
    {
        [Token(Token = "0x600123A")]
        [Address(RVA = "0xBE6AC0", Offset = "0xBE54C0", VA = "0x180BE6AC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600123A token=0x600123A RVA=0xBE6AC0"); }
    }

    [Token(Token = "0x1700072A")]
    public float FilterRadius
    {
        [Token(Token = "0x600123B")]
        [Address(RVA = "0xA6F990", Offset = "0xA6E390", VA = "0x180A6F990")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600123B token=0x600123B RVA=0xA6F990"); }
    }

    [Token(Token = "0x1700072B")]
    public float CascadeBlend
    {
        [Token(Token = "0x600123C")]
        [Address(RVA = "0xBE6AD0", Offset = "0xBE54D0", VA = "0x180BE6AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600123C token=0x600123C RVA=0xBE6AD0"); }
    }

    [Token(Token = "0x1700072C")]
    public float EdgeFade
    {
        [Token(Token = "0x600123D")]
        [Address(RVA = "0xBE6AE0", Offset = "0xBE54E0", VA = "0x180BE6AE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600123D token=0x600123D RVA=0xBE6AE0"); }
    }

    [Token(Token = "0x1700072D")]
    public float FarVegetationLight
    {
        [Token(Token = "0x600123E")]
        [Address(RVA = "0xBE6AF0", Offset = "0xBE54F0", VA = "0x180BE6AF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600123E token=0x600123E RVA=0xBE6AF0"); }
    }

    [Token(Token = "0x600123F")]
    [Address(RVA = "0x4B72EA0", Offset = "0x4B718A0", VA = "0x184B72EA0", Slot = "5")]
    protected override DistantShadows CreateInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600123F token=0x600123F RVA=0x4B72EA0");
    }

    [Token(Token = "0x6001240")]
    [Address(RVA = "0x4B73080", Offset = "0x4B71A80", VA = "0x184B73080")]
    public DistantShadowsProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001240 token=0x6001240 RVA=0x4B73080");
    }
}

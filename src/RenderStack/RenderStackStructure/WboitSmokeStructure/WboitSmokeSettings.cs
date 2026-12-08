// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RenderStackStructure.WboitSmokeStructure;

[Token(Token = "0x20000F6")]
[CreateAssetMenu(menuName = "RenderStack/Data/WboitSmokeSettings")]
public class WboitSmokeSettings : ScriptableObject
{
    [Token(Token = "0x4000778")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private ComputeShader _cullingShader;

    [Token(Token = "0x4000779")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private ComputeShader _depthMinMaxShader;

    [Token(Token = "0x400077A")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Material _particleMaterial;

    [Token(Token = "0x400077B")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Material _compositeMaterial;

    [Token(Token = "0x400077C")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _particleSize;

    [Token(Token = "0x400077D")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _fadeoutDuration;

    [Token(Token = "0x400077E")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private AnimationCurve _lodLevels;

    [Token(Token = "0x400077F")]
    [FieldOffset(Offset = "0x48")]
    [Space]
    [SerializeField]
    private EParticleRenderScale _renderScale;

    [Token(Token = "0x4000780")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private bool _useGraphicsSettingsScale;

    [Token(Token = "0x4000781")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    [Min(100f)]
    private int _capacity;

    [Token(Token = "0x4000782")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    private float _cullingSpeed;

    [Token(Token = "0x4000783")]
    [FieldOffset(Offset = "0x58")]
    [Space]
    [SerializeField]
    [Range(0f, 1f)]
    private float _volumeDepthCullRatio;

    [Token(Token = "0x4000784")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    [Min(0f)]
    private float _volumeDepthCullOffset;

    [Token(Token = "0x4000785")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    private float _occlusionBias;

    [Token(Token = "0x4000786")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _occlusionMaxFactor;

    [Token(Token = "0x4000787")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    [Range(0f, 0.1f)]
    private float _smokeAlphaClip;

    [Token(Token = "0x4000788")]
    [FieldOffset(Offset = "0x6C")]
    [SerializeField]
    [Min(0f)]
    private float _smokeDepthRejectBias;

    [Token(Token = "0x4000789")]
    [FieldOffset(Offset = "0x70")]
    [Space]
    [SerializeField]
    [Min(0f)]
    private float _nearDepthFadeMin;

    [Token(Token = "0x400078A")]
    [FieldOffset(Offset = "0x74")]
    [SerializeField]
    [Min(0f)]
    private float _nearDepthFadeMax;

    [Token(Token = "0x400078B")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _nearDepthFadeIntensity;

    [Token(Token = "0x400078C")]
    [FieldOffset(Offset = "0x7C")]
    [Space]
    [SerializeField]
    [Min(0f)]
    private float _foregroundDepthBias;

    [Token(Token = "0x400078D")]
    [FieldOffset(Offset = "0x80")]
    [SerializeField]
    [Min(0f)]
    private float _foregroundDepthFade;

    [Token(Token = "0x400078E")]
    [FieldOffset(Offset = "0x84")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _foregroundOcclusionStrength;

    [Token(Token = "0x400078F")]
    [FieldOffset(Offset = "0x88")]
    [Space]
    [SerializeField]
    [Range(0f, 1f)]
    private float _depthMinMaxThreshold;

    [Token(Token = "0x4000790")]
    [FieldOffset(Offset = "0x8C")]
    [SerializeField]
    private float _depthEdgeStart;

    [Token(Token = "0x4000791")]
    [FieldOffset(Offset = "0x90")]
    [SerializeField]
    private float _depthEdgeEnd;

    [Token(Token = "0x4000792")]
    [FieldOffset(Offset = "0x94")]
    [SerializeField]
    private float _depthContourBias;

    [Token(Token = "0x4000793")]
    [FieldOffset(Offset = "0x98")]
    [Space]
    [SerializeField]
    [Min(0f)]
    private float _rotationSpeedMin;

    [Token(Token = "0x4000794")]
    [FieldOffset(Offset = "0x9C")]
    [SerializeField]
    [Min(0f)]
    private float _rotationSpeedMax;

    [Token(Token = "0x4000795")]
    [FieldOffset(Offset = "0xA0")]
    [Space]
    [SerializeField]
    private EParticleMotionMode _motionMode;

    [Token(Token = "0x4000796")]
    [FieldOffset(Offset = "0xA4")]
    [SerializeField]
    [Min(0f)]
    private float _sizePulseOffset;

    [Token(Token = "0x4000797")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    [Min(0f)]
    private float _sizePulseFrequency;

    [Token(Token = "0x4000798")]
    [FieldOffset(Offset = "0xAC")]
    [Space]
    [SerializeField]
    private float _smokeAbsorptionScale;

    [Token(Token = "0x4000799")]
    [FieldOffset(Offset = "0xB0")]
    [SerializeField]
    private float _smokeAbsorptionStrength;

    [Token(Token = "0x400079A")]
    [FieldOffset(Offset = "0xB4")]
    [Space]
    [SerializeField]
    private Color _smokeIndoorDayAmbient;

    [Token(Token = "0x400079B")]
    [FieldOffset(Offset = "0xC4")]
    [SerializeField]
    private Color _smokeOutdoorDayAmbient;

    [Token(Token = "0x400079C")]
    [FieldOffset(Offset = "0xD4")]
    [Space]
    [SerializeField]
    private Color _smokeIndoorNightAmbient;

    [Token(Token = "0x400079D")]
    [FieldOffset(Offset = "0xE4")]
    [SerializeField]
    private Color _smokeOutdoorNightAmbient;

    [Token(Token = "0x170002C3")]
    public int Capacity
    {
        [Token(Token = "0x600068C")]
        [Address(RVA = "0x73EC80", Offset = "0x73D680", VA = "0x18073EC80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600068C token=0x600068C RVA=0x73EC80"); }
    }

    [Token(Token = "0x170002C4")]
    public Material ParticleMaterial
    {
        [Token(Token = "0x600068D")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600068D token=0x600068D RVA=0x7246A0"); }
    }

    [Token(Token = "0x170002C5")]
    public Material CompositeMaterial
    {
        [Token(Token = "0x600068E")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600068E token=0x600068E RVA=0x78C440"); }
    }

    [Token(Token = "0x170002C6")]
    public AnimationCurve LodLevels
    {
        [Token(Token = "0x600068F")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600068F token=0x600068F RVA=0x7397A0"); }
    }

    [Token(Token = "0x170002C7")]
    public EParticleRenderScale RenderScale
    {
        [Token(Token = "0x6000690")]
        [Address(RVA = "0xBE6A50", Offset = "0xBE5450", VA = "0x180BE6A50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000690 token=0x6000690 RVA=0xBE6A50"); }
    }

    [Token(Token = "0x170002C8")]
    public bool UseGraphicsSettingsScale
    {
        [Token(Token = "0x6000691")]
        [Address(RVA = "0xBE6A60", Offset = "0xBE5460", VA = "0x180BE6A60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000691 token=0x6000691 RVA=0xBE6A60"); }
    }

    [Token(Token = "0x170002C9")]
    public ComputeShader CullingShader
    {
        [Token(Token = "0x6000692")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000692 token=0x6000692 RVA=0x765DD0"); }
    }

    [Token(Token = "0x170002CA")]
    public ComputeShader DepthMinMaxShader
    {
        [Token(Token = "0x6000693")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000693 token=0x6000693 RVA=0x710A10"); }
    }

    [Token(Token = "0x170002CB")]
    public float RotationSpeedMin
    {
        [Token(Token = "0x6000694")]
        [Address(RVA = "0x14A1320", Offset = "0x149FD20", VA = "0x1814A1320")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000694 token=0x6000694 RVA=0x14A1320"); }
    }

    [Token(Token = "0x170002CC")]
    public float RotationSpeedMax
    {
        [Token(Token = "0x6000695")]
        [Address(RVA = "0x8813E0", Offset = "0x87FDE0", VA = "0x1808813E0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000695 token=0x6000695 RVA=0x8813E0"); }
    }

    [Token(Token = "0x170002CD")]
    public EParticleMotionMode MotionMode
    {
        [Token(Token = "0x6000696")]
        [Address(RVA = "0x7298B0", Offset = "0x7282B0", VA = "0x1807298B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000696 token=0x6000696 RVA=0x7298B0"); }
    }

    [Token(Token = "0x170002CE")]
    public float SizePulseOffset
    {
        [Token(Token = "0x6000697")]
        [Address(RVA = "0x87D260", Offset = "0x87BC60", VA = "0x18087D260")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000697 token=0x6000697 RVA=0x87D260"); }
    }

    [Token(Token = "0x170002CF")]
    public float SizePulseFrequency
    {
        [Token(Token = "0x6000698")]
        [Address(RVA = "0x72C2D0", Offset = "0x72ACD0", VA = "0x18072C2D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000698 token=0x6000698 RVA=0x72C2D0"); }
    }

    [Token(Token = "0x170002D0")]
    public Color SmokeOutdoorDayAmbient
    {
        [Token(Token = "0x6000699")]
        [Address(RVA = "0x4ABCB40", Offset = "0x4ABB540", VA = "0x184ABCB40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000699 token=0x6000699 RVA=0x4ABCB40"); }
    }

    [Token(Token = "0x170002D1")]
    public Color SmokeOutdoorNightAmbient
    {
        [Token(Token = "0x600069A")]
        [Address(RVA = "0x4ABCB50", Offset = "0x4ABB550", VA = "0x184ABCB50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600069A token=0x600069A RVA=0x4ABCB50"); }
    }

    [Token(Token = "0x170002D2")]
    public Color SmokeIndoorDayAmbient
    {
        [Token(Token = "0x600069B")]
        [Address(RVA = "0x4ABCB60", Offset = "0x4ABB560", VA = "0x184ABCB60")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600069B token=0x600069B RVA=0x4ABCB60"); }
    }

    [Token(Token = "0x170002D3")]
    public Color SmokeIndoorNightAmbient
    {
        [Token(Token = "0x600069C")]
        [Address(RVA = "0x4ABCB70", Offset = "0x4ABB570", VA = "0x184ABCB70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600069C token=0x600069C RVA=0x4ABCB70"); }
    }

    [Token(Token = "0x170002D4")]
    public float SmokeAbsorptionScale
    {
        [Token(Token = "0x600069D")]
        [Address(RVA = "0x71BCE0", Offset = "0x71A6E0", VA = "0x18071BCE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600069D token=0x600069D RVA=0x71BCE0"); }
    }

    [Token(Token = "0x170002D5")]
    public float SmokeAbsorptionStrength
    {
        [Token(Token = "0x600069E")]
        [Address(RVA = "0x71BCF0", Offset = "0x71A6F0", VA = "0x18071BCF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600069E token=0x600069E RVA=0x71BCF0"); }
    }

    [Token(Token = "0x170002D6")]
    public float SmokeAlphaClip
    {
        [Token(Token = "0x600069F")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600069F token=0x600069F RVA=0xBE6AB0"); }
    }

    [Token(Token = "0x170002D7")]
    public float SmokeDepthRejectBias
    {
        [Token(Token = "0x60006A0")]
        [Address(RVA = "0xBE6AC0", Offset = "0xBE54C0", VA = "0x180BE6AC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006A0 token=0x60006A0 RVA=0xBE6AC0"); }
    }

    [Token(Token = "0x170002D8")]
    public float NearDepthFadeMin
    {
        [Token(Token = "0x60006A1")]
        [Address(RVA = "0xA6F990", Offset = "0xA6E390", VA = "0x180A6F990")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006A1 token=0x60006A1 RVA=0xA6F990"); }
    }

    [Token(Token = "0x170002D9")]
    public float NearDepthFadeMax
    {
        [Token(Token = "0x60006A2")]
        [Address(RVA = "0xBE6AD0", Offset = "0xBE54D0", VA = "0x180BE6AD0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006A2 token=0x60006A2 RVA=0xBE6AD0"); }
    }

    [Token(Token = "0x170002DA")]
    public float NearDepthFadeIntensity
    {
        [Token(Token = "0x60006A3")]
        [Address(RVA = "0xBE6AE0", Offset = "0xBE54E0", VA = "0x180BE6AE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006A3 token=0x60006A3 RVA=0xBE6AE0"); }
    }

    [Token(Token = "0x170002DB")]
    public float ForegroundDepthBias
    {
        [Token(Token = "0x60006A4")]
        [Address(RVA = "0xBE6AF0", Offset = "0xBE54F0", VA = "0x180BE6AF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006A4 token=0x60006A4 RVA=0xBE6AF0"); }
    }

    [Token(Token = "0x170002DC")]
    public float ForegroundDepthFade
    {
        [Token(Token = "0x60006A5")]
        [Address(RVA = "0xBE6B00", Offset = "0xBE5500", VA = "0x180BE6B00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006A5 token=0x60006A5 RVA=0xBE6B00"); }
    }

    [Token(Token = "0x170002DD")]
    public float ForegroundOcclusionStrength
    {
        [Token(Token = "0x60006A6")]
        [Address(RVA = "0x8612B0", Offset = "0x85FCB0", VA = "0x1808612B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006A6 token=0x60006A6 RVA=0x8612B0"); }
    }

    [Token(Token = "0x170002DE")]
    public float DepthMinMaxThreshold
    {
        [Token(Token = "0x60006A7")]
        [Address(RVA = "0x8094C0", Offset = "0x807EC0", VA = "0x1808094C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006A7 token=0x60006A7 RVA=0x8094C0"); }
    }

    [Token(Token = "0x170002DF")]
    public float DepthEdgeStart
    {
        [Token(Token = "0x60006A8")]
        [Address(RVA = "0xBE6B10", Offset = "0xBE5510", VA = "0x180BE6B10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006A8 token=0x60006A8 RVA=0xBE6B10"); }
    }

    [Token(Token = "0x170002E0")]
    public float DepthEdgeEnd
    {
        [Token(Token = "0x60006A9")]
        [Address(RVA = "0x87D750", Offset = "0x87C150", VA = "0x18087D750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006A9 token=0x60006A9 RVA=0x87D750"); }
    }

    [Token(Token = "0x170002E1")]
    public float DepthContourBias
    {
        [Token(Token = "0x60006AA")]
        [Address(RVA = "0x884CB0", Offset = "0x8836B0", VA = "0x180884CB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006AA token=0x60006AA RVA=0x884CB0"); }
    }

    [Token(Token = "0x170002E2")]
    public float CullingSpeed
    {
        [Token(Token = "0x60006AB")]
        [Address(RVA = "0x927B30", Offset = "0x926530", VA = "0x180927B30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006AB token=0x60006AB RVA=0x927B30"); }
    }

    [Token(Token = "0x170002E3")]
    public float VolumeDepthCullRatio
    {
        [Token(Token = "0x60006AC")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006AC token=0x60006AC RVA=0x927B40"); }
    }

    [Token(Token = "0x170002E4")]
    public float VolumeDepthCullOffset
    {
        [Token(Token = "0x60006AD")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006AD token=0x60006AD RVA=0xBE6B20"); }
    }

    [Token(Token = "0x170002E5")]
    public float OcclusionBias
    {
        [Token(Token = "0x60006AE")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006AE token=0x60006AE RVA=0xBE6AA0"); }
    }

    [Token(Token = "0x170002E6")]
    public float OcclusionMaxFactor
    {
        [Token(Token = "0x60006AF")]
        [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006AF token=0x60006AF RVA=0x78D420"); }
    }

    [Token(Token = "0x170002E7")]
    public float ParticleSize
    {
        [Token(Token = "0x60006B0")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006B0 token=0x60006B0 RVA=0x715F00"); }
    }

    [Token(Token = "0x170002E8")]
    public float FadeoutDuration
    {
        [Token(Token = "0x60006B1")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006B1 token=0x60006B1 RVA=0x715F20"); }
    }

    [Token(Token = "0x60006B2")]
    [Address(RVA = "0x4ABCB80", Offset = "0x4ABB580", VA = "0x184ABCB80")]
    public WboitSmokeSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060006B2 token=0x60006B2 RVA=0x4ABCB80");
    }
}

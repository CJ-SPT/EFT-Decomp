// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.WboitSmoke;

[Token(Token = "0x2002215")]
public class IndirectParticlesProfile : ScriptableObject
{
    [Token(Token = "0x400C3DB")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private ComputeShader _cullingShader;

    [Token(Token = "0x400C3DC")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private ComputeShader _depthMinMaxShader;

    [Token(Token = "0x400C3DD")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Material _particleMaterial;

    [Token(Token = "0x400C3DE")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Material _compositeMaterial;

    [Token(Token = "0x400C3DF")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private float _particleSize;

    [Token(Token = "0x400C3E0")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    private float _fadeoutDuration;

    [Token(Token = "0x400C3E1")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private AnimationCurve _lodLevels;

    [Token(Token = "0x400C3E2")]
    [FieldOffset(Offset = "0x48")]
    [Space]
    [SerializeField]
    private EParticleRenderScale _renderScale;

    [Token(Token = "0x400C3E3")]
    [FieldOffset(Offset = "0x4C")]
    [SerializeField]
    private bool _overrideScaleFromGraphicsSettings;

    [Token(Token = "0x400C3E4")]
    [FieldOffset(Offset = "0x50")]
    [Header("Culling")]
    [SerializeField]
    [Min(100f)]
    private int _capacity;

    [Token(Token = "0x400C3E5")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    private float _cullingSpeed;

    [Token(Token = "0x400C3E6")]
    [FieldOffset(Offset = "0x58")]
    [Space]
    [SerializeField]
    [Range(0f, 1f)]
    private float _volumeDepthCullRatio;

    [Token(Token = "0x400C3E7")]
    [FieldOffset(Offset = "0x5C")]
    [SerializeField]
    [Min(0f)]
    private float _volumeDepthCullOffset;

    [Token(Token = "0x400C3E8")]
    [FieldOffset(Offset = "0x60")]
    [SerializeField]
    [Range(0f, 0.1f)]
    private float _smokeAlphaClip;

    [Token(Token = "0x400C3E9")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    [Min(0f)]
    private float _smokeDepthRejectBias;

    [Token(Token = "0x400C3EA")]
    [FieldOffset(Offset = "0x68")]
    [Header("Near Depth Fade")]
    [SerializeField]
    [Min(0f)]
    private float _nearDepthFadeMin;

    [Token(Token = "0x400C3EB")]
    [FieldOffset(Offset = "0x6C")]
    [SerializeField]
    [Min(0f)]
    private float _nearDepthFadeMax;

    [Token(Token = "0x400C3EC")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _nearDepthFadeIntensity;

    [Token(Token = "0x400C3ED")]
    [FieldOffset(Offset = "0x74")]
    [Header("Foreground Rejection")]
    [SerializeField]
    [Min(0f)]
    private float _smokeForegroundDepthBias;

    [Token(Token = "0x400C3EE")]
    [FieldOffset(Offset = "0x78")]
    [SerializeField]
    [Min(0f)]
    private float _smokeForegroundDepthFade;

    [Token(Token = "0x400C3EF")]
    [FieldOffset(Offset = "0x7C")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _smokeForegroundOcclusionStrength;

    [Token(Token = "0x400C3F0")]
    [FieldOffset(Offset = "0x80")]
    [Space]
    [SerializeField]
    [Range(0f, 1f)]
    private float _depthMinMaxThreshold;

    [Token(Token = "0x400C3F1")]
    [FieldOffset(Offset = "0x84")]
    [SerializeField]
    private float _depthEdgeStart;

    [Token(Token = "0x400C3F2")]
    [FieldOffset(Offset = "0x88")]
    [SerializeField]
    private float _depthEdgeEnd;

    [Token(Token = "0x400C3F3")]
    [FieldOffset(Offset = "0x8C")]
    [SerializeField]
    private float _depthContourBias;

    [Token(Token = "0x400C3F4")]
    [FieldOffset(Offset = "0x90")]
    [Header("Particle")]
    [SerializeField]
    [Min(0f)]
    private float _rotationSpeedMin;

    [Token(Token = "0x400C3F5")]
    [FieldOffset(Offset = "0x94")]
    [SerializeField]
    [Min(0f)]
    private float _rotationSpeedMax;

    [Token(Token = "0x400C3F6")]
    [FieldOffset(Offset = "0x98")]
    [Space]
    [SerializeField]
    private EParticleMotionMode _motionMode;

    [Token(Token = "0x400C3F7")]
    [FieldOffset(Offset = "0x9C")]
    [SerializeField]
    [Min(0f)]
    private float _sizePulseOffset;

    [Token(Token = "0x400C3F8")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    [Min(0f)]
    private float _sizePulseFrequency;

    [Token(Token = "0x400C3F9")]
    [FieldOffset(Offset = "0xA4")]
    [Space]
    [SerializeField]
    private float _smokeAbsorptionScale;

    [Token(Token = "0x400C3FA")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private float _smokeAbsorptionStrength;

    [Token(Token = "0x400C3FB")]
    [FieldOffset(Offset = "0xAC")]
    [Space]
    [SerializeField]
    private Color _smokeIndoorDayAmbient;

    [Token(Token = "0x400C3FC")]
    [FieldOffset(Offset = "0xBC")]
    [SerializeField]
    private Color _smokeOutdoorDayAmbient;

    [Token(Token = "0x400C3FD")]
    [FieldOffset(Offset = "0xCC")]
    [Space]
    [SerializeField]
    private Color _smokeIndoorNightAmbient;

    [Token(Token = "0x400C3FE")]
    [FieldOffset(Offset = "0xDC")]
    [SerializeField]
    private Color _smokeOutdoorNightAmbient;

    [Token(Token = "0x400C3FF")]
    [FieldOffset(Offset = "0xEC")]
    [Space]
    [SerializeField]
    private Color _smokeColor;

    [Token(Token = "0x400C400")]
    [FieldOffset(Offset = "0xFC")]
    [SerializeField]
    [Range(-1f, 1f)]
    private float _brightness;

    [Token(Token = "0x400C401")]
    [FieldOffset(Offset = "0x100")]
    [SerializeField]
    [Range(0f, 3f)]
    private float _contrast;

    [Token(Token = "0x400C402")]
    [FieldOffset(Offset = "0x104")]
    [SerializeField]
    [Range(0f, 3f)]
    private float _saturation;

    [Token(Token = "0x400C403")]
    [FieldOffset(Offset = "0x108")]
    [SerializeField]
    private float _thermalPower;

    [Token(Token = "0x17001F41")]
    public int Capacity
    {
        [Token(Token = "0x600DB58")]
        [Address(RVA = "0x73EC80", Offset = "0x73D680", VA = "0x18073EC80")]
        get
        {
            // Reimplemented token=0x0600DB58 nativeRVA=0x73EC80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._capacity;
        }
    }

    [Token(Token = "0x17001F42")]
    public Material ParticleMaterial
    {
        [Token(Token = "0x600DB59")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600DB59 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._particleMaterial;
        }
    }

    [Token(Token = "0x17001F43")]
    public Material CompositeMaterial
    {
        [Token(Token = "0x600DB5A")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600DB5A nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._compositeMaterial;
        }
    }

    [Token(Token = "0x17001F44")]
    public AnimationCurve LodLevels
    {
        [Token(Token = "0x600DB5B")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x0600DB5B nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lodLevels;
        }
    }

    [Token(Token = "0x17001F45")]
    public EParticleRenderScale RenderScale
    {
        [Token(Token = "0x600DB5C")]
        [Address(RVA = "0xBE6A50", Offset = "0xBE5450", VA = "0x180BE6A50")]
        get
        {
            // Reimplemented token=0x0600DB5C nativeRVA=0xBE6A50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._renderScale;
        }
    }

    [Token(Token = "0x17001F46")]
    public bool OverrideScaleFromGraphicsSettings
    {
        [Token(Token = "0x600DB5D")]
        [Address(RVA = "0xBE6A60", Offset = "0xBE5460", VA = "0x180BE6A60")]
        get
        {
            // Reimplemented token=0x0600DB5D nativeRVA=0xBE6A60.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._overrideScaleFromGraphicsSettings;
        }
    }

    [Token(Token = "0x17001F47")]
    public ComputeShader CullingShader
    {
        [Token(Token = "0x600DB5E")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600DB5E nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cullingShader;
        }
    }

    [Token(Token = "0x17001F48")]
    public ComputeShader DepthMinMaxShader
    {
        [Token(Token = "0x600DB5F")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600DB5F nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._depthMinMaxShader;
        }
    }

    [Token(Token = "0x17001F49")]
    public float RotationSpeedMin
    {
        [Token(Token = "0x600DB60")]
        [Address(RVA = "0x87D750", Offset = "0x87C150", VA = "0x18087D750")]
        get
        {
            // Reimplemented token=0x0600DB60 nativeRVA=0x87D750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rotationSpeedMin;
        }
    }

    [Token(Token = "0x17001F4A")]
    public float RotationSpeedMax
    {
        [Token(Token = "0x600DB61")]
        [Address(RVA = "0x884CB0", Offset = "0x8836B0", VA = "0x180884CB0")]
        get
        {
            // Reimplemented token=0x0600DB61 nativeRVA=0x884CB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rotationSpeedMax;
        }
    }

    [Token(Token = "0x17001F4B")]
    public EParticleMotionMode MotionMode
    {
        [Token(Token = "0x600DB62")]
        [Address(RVA = "0xA3E400", Offset = "0xA3CE00", VA = "0x180A3E400")]
        get
        {
            // Reimplemented token=0x0600DB62 nativeRVA=0xA3E400.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._motionMode;
        }
    }

    [Token(Token = "0x17001F4C")]
    public float SizePulseOffset
    {
        [Token(Token = "0x600DB63")]
        [Address(RVA = "0x8813E0", Offset = "0x87FDE0", VA = "0x1808813E0")]
        get
        {
            // Reimplemented token=0x0600DB63 nativeRVA=0x8813E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._sizePulseOffset;
        }
    }

    [Token(Token = "0x17001F4D")]
    public float SizePulseFrequency
    {
        [Token(Token = "0x600DB64")]
        [Address(RVA = "0x87D2B0", Offset = "0x87BCB0", VA = "0x18087D2B0")]
        get
        {
            // Reimplemented token=0x0600DB64 nativeRVA=0x87D2B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._sizePulseFrequency;
        }
    }

    [Token(Token = "0x17001F4E")]
    public Color SmokeOutdoorDayAmbient
    {
        [Token(Token = "0x600DB65")]
        [Address(RVA = "0x8B34A0", Offset = "0x8B1EA0", VA = "0x1808B34A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB65 token=0x600DB65 RVA=0x8B34A0"); }
    }

    [Token(Token = "0x17001F4F")]
    public Color SmokeOutdoorNightAmbient
    {
        [Token(Token = "0x600DB66")]
        [Address(RVA = "0xBE6A70", Offset = "0xBE5470", VA = "0x180BE6A70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB66 token=0x600DB66 RVA=0xBE6A70"); }
    }

    [Token(Token = "0x17001F50")]
    public Color SmokeIndoorDayAmbient
    {
        [Token(Token = "0x600DB67")]
        [Address(RVA = "0xBE6A80", Offset = "0xBE5480", VA = "0x180BE6A80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB67 token=0x600DB67 RVA=0xBE6A80"); }
    }

    [Token(Token = "0x17001F51")]
    public Color SmokeIndoorNightAmbient
    {
        [Token(Token = "0x600DB68")]
        [Address(RVA = "0xBE6A90", Offset = "0xBE5490", VA = "0x180BE6A90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB68 token=0x600DB68 RVA=0xBE6A90"); }
    }

    [Token(Token = "0x17001F52")]
    public float SmokeAbsorptionScale
    {
        [Token(Token = "0x600DB69")]
        [Address(RVA = "0x87D260", Offset = "0x87BC60", VA = "0x18087D260")]
        get
        {
            // Reimplemented token=0x0600DB69 nativeRVA=0x87D260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._smokeAbsorptionScale;
        }
    }

    [Token(Token = "0x17001F53")]
    public float SmokeAbsorptionStrength
    {
        [Token(Token = "0x600DB6A")]
        [Address(RVA = "0x72C2D0", Offset = "0x72ACD0", VA = "0x18072C2D0")]
        get
        {
            // Reimplemented token=0x0600DB6A nativeRVA=0x72C2D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._smokeAbsorptionStrength;
        }
    }

    [Token(Token = "0x17001F54")]
    public float SmokeAlphaClip
    {
        [Token(Token = "0x600DB6B")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        get
        {
            // Reimplemented token=0x0600DB6B nativeRVA=0xBE6AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._smokeAlphaClip;
        }
    }

    [Token(Token = "0x17001F55")]
    public float SmokeDepthRejectBias
    {
        [Token(Token = "0x600DB6C")]
        [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420")]
        get
        {
            // Reimplemented token=0x0600DB6C nativeRVA=0x78D420.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._smokeDepthRejectBias;
        }
    }

    [Token(Token = "0x17001F56")]
    public float NearDepthFadeMin
    {
        [Token(Token = "0x600DB6D")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        get
        {
            // Reimplemented token=0x0600DB6D nativeRVA=0xBE6AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._nearDepthFadeMin;
        }
    }

    [Token(Token = "0x17001F57")]
    public float NearDepthFadeMax
    {
        [Token(Token = "0x600DB6E")]
        [Address(RVA = "0xBE6AC0", Offset = "0xBE54C0", VA = "0x180BE6AC0")]
        get
        {
            // Reimplemented token=0x0600DB6E nativeRVA=0xBE6AC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._nearDepthFadeMax;
        }
    }

    [Token(Token = "0x17001F58")]
    public float NearDepthFadeIntensity
    {
        [Token(Token = "0x600DB6F")]
        [Address(RVA = "0xA6F990", Offset = "0xA6E390", VA = "0x180A6F990")]
        get
        {
            // Reimplemented token=0x0600DB6F nativeRVA=0xA6F990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._nearDepthFadeIntensity;
        }
    }

    [Token(Token = "0x17001F59")]
    public float SmokeForegroundDepthBias
    {
        [Token(Token = "0x600DB70")]
        [Address(RVA = "0xBE6AD0", Offset = "0xBE54D0", VA = "0x180BE6AD0")]
        get
        {
            // Reimplemented token=0x0600DB70 nativeRVA=0xBE6AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._smokeForegroundDepthBias;
        }
    }

    [Token(Token = "0x17001F5A")]
    public float SmokeForegroundDepthFade
    {
        [Token(Token = "0x600DB71")]
        [Address(RVA = "0xBE6AE0", Offset = "0xBE54E0", VA = "0x180BE6AE0")]
        get
        {
            // Reimplemented token=0x0600DB71 nativeRVA=0xBE6AE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._smokeForegroundDepthFade;
        }
    }

    [Token(Token = "0x17001F5B")]
    public float SmokeForegroundOcclusionStrength
    {
        [Token(Token = "0x600DB72")]
        [Address(RVA = "0xBE6AF0", Offset = "0xBE54F0", VA = "0x180BE6AF0")]
        get
        {
            // Reimplemented token=0x0600DB72 nativeRVA=0xBE6AF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._smokeForegroundOcclusionStrength;
        }
    }

    [Token(Token = "0x17001F5C")]
    public float DepthMinMaxThreshold
    {
        [Token(Token = "0x600DB73")]
        [Address(RVA = "0xBE6B00", Offset = "0xBE5500", VA = "0x180BE6B00")]
        get
        {
            // Reimplemented token=0x0600DB73 nativeRVA=0xBE6B00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._depthMinMaxThreshold;
        }
    }

    [Token(Token = "0x17001F5D")]
    public float DepthEdgeStart
    {
        [Token(Token = "0x600DB74")]
        [Address(RVA = "0x8612B0", Offset = "0x85FCB0", VA = "0x1808612B0")]
        get
        {
            // Reimplemented token=0x0600DB74 nativeRVA=0x8612B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._depthEdgeStart;
        }
    }

    [Token(Token = "0x17001F5E")]
    public float DepthEdgeEnd
    {
        [Token(Token = "0x600DB75")]
        [Address(RVA = "0x8094C0", Offset = "0x807EC0", VA = "0x1808094C0")]
        get
        {
            // Reimplemented token=0x0600DB75 nativeRVA=0x8094C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._depthEdgeEnd;
        }
    }

    [Token(Token = "0x17001F5F")]
    public float DepthContourBias
    {
        [Token(Token = "0x600DB76")]
        [Address(RVA = "0xBE6B10", Offset = "0xBE5510", VA = "0x180BE6B10")]
        get
        {
            // Reimplemented token=0x0600DB76 nativeRVA=0xBE6B10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._depthContourBias;
        }
    }

    [Token(Token = "0x17001F60")]
    public float CullingSpeed
    {
        [Token(Token = "0x600DB77")]
        [Address(RVA = "0x927B30", Offset = "0x926530", VA = "0x180927B30")]
        get
        {
            // Reimplemented token=0x0600DB77 nativeRVA=0x927B30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._cullingSpeed;
        }
    }

    [Token(Token = "0x17001F61")]
    public float VolumeDepthCullRatio
    {
        [Token(Token = "0x600DB78")]
        [Address(RVA = "0x927B40", Offset = "0x926540", VA = "0x180927B40")]
        get
        {
            // Reimplemented token=0x0600DB78 nativeRVA=0x927B40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._volumeDepthCullRatio;
        }
    }

    [Token(Token = "0x17001F62")]
    public float VolumeDepthCullOffset
    {
        [Token(Token = "0x600DB79")]
        [Address(RVA = "0xBE6B20", Offset = "0xBE5520", VA = "0x180BE6B20")]
        get
        {
            // Reimplemented token=0x0600DB79 nativeRVA=0xBE6B20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._volumeDepthCullOffset;
        }
    }

    [Token(Token = "0x17001F63")]
    public float ParticleSize
    {
        [Token(Token = "0x600DB7A")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        get
        {
            // Reimplemented token=0x0600DB7A nativeRVA=0x715F00.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._particleSize;
        }
    }

    [Token(Token = "0x17001F64")]
    public float FadeoutDuration
    {
        [Token(Token = "0x600DB7B")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        get
        {
            // Reimplemented token=0x0600DB7B nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fadeoutDuration;
        }
    }

    [Token(Token = "0x17001F65")]
    public Color SmokeColor
    {
        [Token(Token = "0x600DB7C")]
        [Address(RVA = "0xBE6B30", Offset = "0xBE5530", VA = "0x180BE6B30")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB7C token=0x600DB7C RVA=0xBE6B30"); }
    }

    [Token(Token = "0x17001F66")]
    public float Brightness
    {
        [Token(Token = "0x600DB7D")]
        [Address(RVA = "0x776870", Offset = "0x775270", VA = "0x180776870")]
        get
        {
            // Reimplemented token=0x0600DB7D nativeRVA=0x776870.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._brightness;
        }
    }

    [Token(Token = "0x17001F67")]
    public float Contrast
    {
        [Token(Token = "0x600DB7E")]
        [Address(RVA = "0xBE6B40", Offset = "0xBE5540", VA = "0x180BE6B40")]
        get
        {
            // Reimplemented token=0x0600DB7E nativeRVA=0xBE6B40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._contrast;
        }
    }

    [Token(Token = "0x17001F68")]
    public float Saturation
    {
        [Token(Token = "0x600DB7F")]
        [Address(RVA = "0x702D80", Offset = "0x701780", VA = "0x180702D80")]
        get
        {
            // Reimplemented token=0x0600DB7F nativeRVA=0x702D80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._saturation;
        }
    }

    [Token(Token = "0x17001F69")]
    public float ThermalPower
    {
        [Token(Token = "0x600DB80")]
        [Address(RVA = "0x702D90", Offset = "0x701790", VA = "0x180702D90")]
        get
        {
            // Reimplemented token=0x0600DB80 nativeRVA=0x702D90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._thermalPower;
        }
    }

    [Token(Token = "0x600DB81")]
    [Address(RVA = "0xBE6B50", Offset = "0xBE5550", VA = "0x180BE6B50")]
    public IndirectParticlesProfile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DB81 token=0x600DB81 RVA=0xBE6B50");
    }
}

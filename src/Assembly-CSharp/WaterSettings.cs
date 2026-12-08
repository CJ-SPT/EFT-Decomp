// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000E80")]
public class WaterSettings
{
    [Serializable]
    [Token(Token = "0x2000E81")]
    public class TextureBlendSetting
    {
        [Token(Token = "0x40059A2")]
        [FieldOffset(Offset = "0x10")]
        public float Scale;

        [Token(Token = "0x40059A3")]
        [FieldOffset(Offset = "0x14")]
        public Vector2 MovementDirection;

        [Token(Token = "0x40059A4")]
        [FieldOffset(Offset = "0x1C")]
        [Range(0f, 1f)]
        public float Blend;

        [Token(Token = "0x60062CE")]
        [Address(RVA = "0x20594F0", Offset = "0x2057EF0", VA = "0x1820594F0")]
        public Vector4 Pack()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062CE token=0x60062CE RVA=0x20594F0");
        }

        [Token(Token = "0x60062CF")]
        [Address(RVA = "0x2059510", Offset = "0x2057F10", VA = "0x182059510")]
        public TextureBlendSetting()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062CF token=0x60062CF RVA=0x2059510");
        }
    }

    [Token(Token = "0x400596C")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int _bumpMapID;

    [Token(Token = "0x400596D")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int _bumpMapDetailsID;

    [Token(Token = "0x400596E")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int _foamTexID;

    [Token(Token = "0x400596F")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int _depthValsID;

    [Token(Token = "0x4005970")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int _borderFadeDistValsID;

    [Token(Token = "0x4005971")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int _bumpinessID;

    [Token(Token = "0x4005972")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int _depthColorDeepID;

    [Token(Token = "0x4005973")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int _depthColorShallowID;

    [Token(Token = "0x4005974")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int _foamValsID;

    [Token(Token = "0x4005975")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int _foamColorID;

    [Token(Token = "0x4005976")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int _reflectionColorID;

    [Token(Token = "0x4005977")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int _diffuseColorID;

    [Token(Token = "0x4005978")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int _valsNormAID;

    [Token(Token = "0x4005979")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int _valsNormBID;

    [Token(Token = "0x400597A")]
    [FieldOffset(Offset = "0x38")]
    private static readonly int _valsNormDID;

    [Token(Token = "0x400597B")]
    [FieldOffset(Offset = "0x3C")]
    private static readonly int _valsFoamAID;

    [Token(Token = "0x400597C")]
    [FieldOffset(Offset = "0x40")]
    private static readonly int _valsFoamBID;

    [Token(Token = "0x400597D")]
    [FieldOffset(Offset = "0x44")]
    private static readonly int _additionalCubemapReflectionID;

    [Token(Token = "0x400597E")]
    [FieldOffset(Offset = "0x48")]
    private static readonly int _rippleScaleID;

    [Token(Token = "0x400597F")]
    [FieldOffset(Offset = "0x4C")]
    private static readonly int _rippleBumpnessID;

    [Token(Token = "0x4005980")]
    [FieldOffset(Offset = "0x50")]
    private static readonly int _fresnelValsID;

    [Token(Token = "0x4005981")]
    [FieldOffset(Offset = "0x54")]
    private static readonly int _rippleTexID;

    [Token(Token = "0x4005982")]
    [FieldOffset(Offset = "0x10")]
    [Space]
    [Header("Textures")]
    [SerializeField]
    private Texture2D _rippleTexture;

    [Token(Token = "0x4005983")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private Texture _normals;

    [Token(Token = "0x4005984")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Texture _normalsDetails;

    [Token(Token = "0x4005985")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private float _normalsDetailsMipMapBias;

    [Token(Token = "0x4005986")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Texture _foam;

    [Token(Token = "0x4005987")]
    [FieldOffset(Offset = "0x38")]
    [Space(32f)]
    [Header("Layers Settings")]
    [SerializeField]
    private TextureBlendSetting _normalsA;

    [Token(Token = "0x4005988")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private TextureBlendSetting _normalsB;

    [Token(Token = "0x4005989")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private TextureBlendSetting _normalsDetails0;

    [Token(Token = "0x400598A")]
    [FieldOffset(Offset = "0x50")]
    [Space]
    [SerializeField]
    private TextureBlendSetting _foamA;

    [Token(Token = "0x400598B")]
    [FieldOffset(Offset = "0x58")]
    [SerializeField]
    private TextureBlendSetting _foamB;

    [Token(Token = "0x400598C")]
    [FieldOffset(Offset = "0x60")]
    [Space(32f)]
    [Header("Depth Settings")]
    [SerializeField]
    private float _borderFade;

    [Token(Token = "0x400598D")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    private float _borderFadeDistStart;

    [Token(Token = "0x400598E")]
    [FieldOffset(Offset = "0x68")]
    [SerializeField]
    private float _borderFadeDistRange;

    [Token(Token = "0x400598F")]
    [FieldOffset(Offset = "0x6C")]
    [SerializeField]
    private float _depthFade;

    [Token(Token = "0x4005990")]
    [FieldOffset(Offset = "0x70")]
    [SerializeField]
    private float _depthColorFade;

    [Token(Token = "0x4005991")]
    [FieldOffset(Offset = "0x74")]
    [SerializeField]
    private float _depthRefractions;

    [Token(Token = "0x4005992")]
    [FieldOffset(Offset = "0x78")]
    [ColorUsage(false)]
    [SerializeField]
    private Color _depthColorDeep;

    [Token(Token = "0x4005993")]
    [FieldOffset(Offset = "0x88")]
    [ColorUsage(false)]
    [SerializeField]
    private Color _depthColorShallow;

    [Token(Token = "0x4005994")]
    [FieldOffset(Offset = "0x98")]
    [Space(32f)]
    [Header("Other")]
    [SerializeField]
    private float _bumpiness;

    [Token(Token = "0x4005995")]
    [FieldOffset(Offset = "0x9C")]
    [Space]
    [SerializeField]
    private float _rippleScale;

    [Token(Token = "0x4005996")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private float _rippleBumpness;

    [Token(Token = "0x4005997")]
    [FieldOffset(Offset = "0xA4")]
    [Space]
    [SerializeField]
    private float _foamSize;

    [Token(Token = "0x4005998")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private float _foamIntensity;

    [Token(Token = "0x4005999")]
    [FieldOffset(Offset = "0xAC")]
    [ColorUsage(false)]
    [SerializeField]
    private Color _foamColor;

    [Token(Token = "0x400599A")]
    [FieldOffset(Offset = "0xBC")]
    [Space]
    [Range(0f, 1f)]
    [SerializeField]
    private float _fresnelIntensity;

    [Token(Token = "0x400599B")]
    [FieldOffset(Offset = "0xC0")]
    [SerializeField]
    private float _fresnelPower;

    [Token(Token = "0x400599C")]
    [FieldOffset(Offset = "0xC4")]
    [Space]
    [SerializeField]
    private float _additionalCubemapReflectionMinWetting;

    [Token(Token = "0x400599D")]
    [FieldOffset(Offset = "0xC8")]
    [SerializeField]
    private float _additionalCubemapReflectionMaxWetting;

    [Token(Token = "0x400599E")]
    [FieldOffset(Offset = "0xD0")]
    [SerializeField]
    private AnimationCurve _reflectionWettingFunc;

    [Token(Token = "0x400599F")]
    [FieldOffset(Offset = "0xD8")]
    [SerializeField]
    private Color _reflectionColor;

    [Token(Token = "0x40059A0")]
    [FieldOffset(Offset = "0xE8")]
    [SerializeField]
    private Color _diffuseColor;

    [Token(Token = "0x40059A1")]
    [FieldOffset(Offset = "0xF8")]
    [CompilerGenerated]
    private bool IsDirty__BackingField;

    [Token(Token = "0x17000F28")]
    public bool IsDirty
    {
        [Token(Token = "0x6006289")]
        [Address(RVA = "0x777450", Offset = "0x775E50", VA = "0x180777450")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06006289 nativeRVA=0x777450.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.IsDirty__BackingField;
        }
        [Token(Token = "0x600628A")]
        [Address(RVA = "0x7C3D10", Offset = "0x7C2710", VA = "0x1807C3D10")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600628A nativeRVA=0x7C3D10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.IsDirty__BackingField = value;
        }
    }

    [Token(Token = "0x17000F29")]
    public Texture2D RippleTexture
    {
        [Token(Token = "0x600628B")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x0600628B nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rippleTexture;
        }
        [Token(Token = "0x600628C")]
        [Address(RVA = "0x2057780", Offset = "0x2056180", VA = "0x182057780")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600628C token=0x600628C RVA=0x2057780"); }
    }

    [Token(Token = "0x17000F2A")]
    public Texture Normals
    {
        [Token(Token = "0x600628D")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600628D nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._normals;
        }
        [Token(Token = "0x600628E")]
        [Address(RVA = "0x20577F0", Offset = "0x20561F0", VA = "0x1820577F0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600628E token=0x600628E RVA=0x20577F0"); }
    }

    [Token(Token = "0x17000F2B")]
    public Texture NormalsDetails
    {
        [Token(Token = "0x600628F")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600628F nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._normalsDetails;
        }
        [Token(Token = "0x6006290")]
        [Address(RVA = "0x2057860", Offset = "0x2056260", VA = "0x182057860")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006290 token=0x6006290 RVA=0x2057860"); }
    }

    [Token(Token = "0x17000F2C")]
    public float NormalsDetailsMipMapBias
    {
        [Token(Token = "0x6006291")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        get
        {
            // Reimplemented token=0x06006291 nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._normalsDetailsMipMapBias;
        }
        [Token(Token = "0x6006292")]
        [Address(RVA = "0x20578D0", Offset = "0x20562D0", VA = "0x1820578D0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006292 token=0x6006292 RVA=0x20578D0"); }
    }

    [Token(Token = "0x17000F2D")]
    public Texture Foam
    {
        [Token(Token = "0x6006293")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06006293 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._foam;
        }
        [Token(Token = "0x6006294")]
        [Address(RVA = "0x20578E0", Offset = "0x20562E0", VA = "0x1820578E0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006294 token=0x6006294 RVA=0x20578E0"); }
    }

    [Token(Token = "0x17000F2E")]
    public TextureBlendSetting NormalsA
    {
        [Token(Token = "0x6006295")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06006295 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._normalsA;
        }
        [Token(Token = "0x6006296")]
        [Address(RVA = "0x2057950", Offset = "0x2056350", VA = "0x182057950")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006296 token=0x6006296 RVA=0x2057950"); }
    }

    [Token(Token = "0x17000F2F")]
    public TextureBlendSetting NormalsB
    {
        [Token(Token = "0x6006297")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06006297 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._normalsB;
        }
        [Token(Token = "0x6006298")]
        [Address(RVA = "0x20579C0", Offset = "0x20563C0", VA = "0x1820579C0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06006298 token=0x6006298 RVA=0x20579C0"); }
    }

    [Token(Token = "0x17000F30")]
    public TextureBlendSetting NormalsDetails0
    {
        [Token(Token = "0x6006299")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x06006299 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._normalsDetails0;
        }
        [Token(Token = "0x600629A")]
        [Address(RVA = "0x2057A30", Offset = "0x2056430", VA = "0x182057A30")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600629A token=0x600629A RVA=0x2057A30"); }
    }

    [Token(Token = "0x17000F31")]
    public TextureBlendSetting FoamA
    {
        [Token(Token = "0x600629B")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x0600629B nativeRVA=0x7226E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._foamA;
        }
        [Token(Token = "0x600629C")]
        [Address(RVA = "0x2057AA0", Offset = "0x20564A0", VA = "0x182057AA0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600629C token=0x600629C RVA=0x2057AA0"); }
    }

    [Token(Token = "0x17000F32")]
    public TextureBlendSetting FoamB
    {
        [Token(Token = "0x600629D")]
        [Address(RVA = "0x722750", Offset = "0x721150", VA = "0x180722750")]
        get
        {
            // Reimplemented token=0x0600629D nativeRVA=0x722750.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._foamB;
        }
        [Token(Token = "0x600629E")]
        [Address(RVA = "0x2057B10", Offset = "0x2056510", VA = "0x182057B10")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600629E token=0x600629E RVA=0x2057B10"); }
    }

    [Token(Token = "0x17000F33")]
    public float BorderFade
    {
        [Token(Token = "0x600629F")]
        [Address(RVA = "0xBE6AA0", Offset = "0xBE54A0", VA = "0x180BE6AA0")]
        get
        {
            // Reimplemented token=0x0600629F nativeRVA=0xBE6AA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._borderFade;
        }
        [Token(Token = "0x60062A0")]
        [Address(RVA = "0x2057B80", Offset = "0x2056580", VA = "0x182057B80")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062A0 token=0x60062A0 RVA=0x2057B80"); }
    }

    [Token(Token = "0x17000F34")]
    public float BorderFadeDistStart
    {
        [Token(Token = "0x60062A1")]
        [Address(RVA = "0x78D420", Offset = "0x78BE20", VA = "0x18078D420")]
        get
        {
            // Reimplemented token=0x060062A1 nativeRVA=0x78D420.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._borderFadeDistStart;
        }
        [Token(Token = "0x60062A2")]
        [Address(RVA = "0x2057B90", Offset = "0x2056590", VA = "0x182057B90")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062A2 token=0x60062A2 RVA=0x2057B90"); }
    }

    [Token(Token = "0x17000F35")]
    public float BorderFadeDistRange
    {
        [Token(Token = "0x60062A3")]
        [Address(RVA = "0xBE6AB0", Offset = "0xBE54B0", VA = "0x180BE6AB0")]
        get
        {
            // Reimplemented token=0x060062A3 nativeRVA=0xBE6AB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._borderFadeDistRange;
        }
        [Token(Token = "0x60062A4")]
        [Address(RVA = "0x2057BA0", Offset = "0x20565A0", VA = "0x182057BA0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062A4 token=0x60062A4 RVA=0x2057BA0"); }
    }

    [Token(Token = "0x17000F36")]
    public float DepthFade
    {
        [Token(Token = "0x60062A5")]
        [Address(RVA = "0xBE6AC0", Offset = "0xBE54C0", VA = "0x180BE6AC0")]
        get
        {
            // Reimplemented token=0x060062A5 nativeRVA=0xBE6AC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._depthFade;
        }
        [Token(Token = "0x60062A6")]
        [Address(RVA = "0x2057BB0", Offset = "0x20565B0", VA = "0x182057BB0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062A6 token=0x60062A6 RVA=0x2057BB0"); }
    }

    [Token(Token = "0x17000F37")]
    public float DepthColorFade
    {
        [Token(Token = "0x60062A7")]
        [Address(RVA = "0xA6F990", Offset = "0xA6E390", VA = "0x180A6F990")]
        get
        {
            // Reimplemented token=0x060062A7 nativeRVA=0xA6F990.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._depthColorFade;
        }
        [Token(Token = "0x60062A8")]
        [Address(RVA = "0x2057BC0", Offset = "0x20565C0", VA = "0x182057BC0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062A8 token=0x60062A8 RVA=0x2057BC0"); }
    }

    [Token(Token = "0x17000F38")]
    public float DepthRefractions
    {
        [Token(Token = "0x60062A9")]
        [Address(RVA = "0xBE6AD0", Offset = "0xBE54D0", VA = "0x180BE6AD0")]
        get
        {
            // Reimplemented token=0x060062A9 nativeRVA=0xBE6AD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._depthRefractions;
        }
        [Token(Token = "0x60062AA")]
        [Address(RVA = "0x2057BD0", Offset = "0x20565D0", VA = "0x182057BD0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062AA token=0x60062AA RVA=0x2057BD0"); }
    }

    [Token(Token = "0x17000F39")]
    public Color DepthColorDeep
    {
        [Token(Token = "0x60062AB")]
        [Address(RVA = "0x2057BE0", Offset = "0x20565E0", VA = "0x182057BE0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062AB token=0x60062AB RVA=0x2057BE0"); }
        [Token(Token = "0x60062AC")]
        [Address(RVA = "0x2057BF0", Offset = "0x20565F0", VA = "0x182057BF0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062AC token=0x60062AC RVA=0x2057BF0"); }
    }

    [Token(Token = "0x17000F3A")]
    public Color DepthColorShallow
    {
        [Token(Token = "0x60062AD")]
        [Address(RVA = "0x2057C00", Offset = "0x2056600", VA = "0x182057C00")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062AD token=0x60062AD RVA=0x2057C00"); }
        [Token(Token = "0x60062AE")]
        [Address(RVA = "0x2057C10", Offset = "0x2056610", VA = "0x182057C10")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062AE token=0x60062AE RVA=0x2057C10"); }
    }

    [Token(Token = "0x17000F3B")]
    public float Bumpiness
    {
        [Token(Token = "0x60062AF")]
        [Address(RVA = "0x14A1320", Offset = "0x149FD20", VA = "0x1814A1320")]
        get
        {
            // Reimplemented token=0x060062AF nativeRVA=0x14A1320.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._bumpiness;
        }
        [Token(Token = "0x60062B0")]
        [Address(RVA = "0x2057C30", Offset = "0x2056630", VA = "0x182057C30")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062B0 token=0x60062B0 RVA=0x2057C30"); }
    }

    [Token(Token = "0x17000F3C")]
    public float RippleScale
    {
        [Token(Token = "0x60062B1")]
        [Address(RVA = "0x8813E0", Offset = "0x87FDE0", VA = "0x1808813E0")]
        get
        {
            // Reimplemented token=0x060062B1 nativeRVA=0x8813E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rippleScale;
        }
        [Token(Token = "0x60062B2")]
        [Address(RVA = "0x2057C40", Offset = "0x2056640", VA = "0x182057C40")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062B2 token=0x60062B2 RVA=0x2057C40"); }
    }

    [Token(Token = "0x17000F3D")]
    public float RippleBumpness
    {
        [Token(Token = "0x60062B3")]
        [Address(RVA = "0x87D2B0", Offset = "0x87BCB0", VA = "0x18087D2B0")]
        get
        {
            // Reimplemented token=0x060062B3 nativeRVA=0x87D2B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._rippleBumpness;
        }
        [Token(Token = "0x60062B4")]
        [Address(RVA = "0x2057C50", Offset = "0x2056650", VA = "0x182057C50")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062B4 token=0x60062B4 RVA=0x2057C50"); }
    }

    [Token(Token = "0x17000F3E")]
    public float FoamSize
    {
        [Token(Token = "0x60062B5")]
        [Address(RVA = "0x87D260", Offset = "0x87BC60", VA = "0x18087D260")]
        get
        {
            // Reimplemented token=0x060062B5 nativeRVA=0x87D260.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._foamSize;
        }
        [Token(Token = "0x60062B6")]
        [Address(RVA = "0x2057C60", Offset = "0x2056660", VA = "0x182057C60")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062B6 token=0x60062B6 RVA=0x2057C60"); }
    }

    [Token(Token = "0x17000F3F")]
    public float FoamIntensity
    {
        [Token(Token = "0x60062B7")]
        [Address(RVA = "0x72C2D0", Offset = "0x72ACD0", VA = "0x18072C2D0")]
        get
        {
            // Reimplemented token=0x060062B7 nativeRVA=0x72C2D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._foamIntensity;
        }
        [Token(Token = "0x60062B8")]
        [Address(RVA = "0x2057C70", Offset = "0x2056670", VA = "0x182057C70")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062B8 token=0x60062B8 RVA=0x2057C70"); }
    }

    [Token(Token = "0x17000F40")]
    public Color FoamColor
    {
        [Token(Token = "0x60062B9")]
        [Address(RVA = "0xBE6A80", Offset = "0xBE5480", VA = "0x180BE6A80")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062B9 token=0x60062B9 RVA=0xBE6A80"); }
        [Token(Token = "0x60062BA")]
        [Address(RVA = "0x2057C80", Offset = "0x2056680", VA = "0x182057C80")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062BA token=0x60062BA RVA=0x2057C80"); }
    }

    [Token(Token = "0x17000F41")]
    public float FresnelIntensity
    {
        [Token(Token = "0x60062BB")]
        [Address(RVA = "0x72C4D0", Offset = "0x72AED0", VA = "0x18072C4D0")]
        get
        {
            // Reimplemented token=0x060062BB nativeRVA=0x72C4D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fresnelIntensity;
        }
        [Token(Token = "0x60062BC")]
        [Address(RVA = "0x2057CA0", Offset = "0x20566A0", VA = "0x182057CA0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062BC token=0x60062BC RVA=0x2057CA0"); }
    }

    [Token(Token = "0x17000F42")]
    public float FresnelPower
    {
        [Token(Token = "0x60062BD")]
        [Address(RVA = "0x72C4F0", Offset = "0x72AEF0", VA = "0x18072C4F0")]
        get
        {
            // Reimplemented token=0x060062BD nativeRVA=0x72C4F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._fresnelPower;
        }
        [Token(Token = "0x60062BE")]
        [Address(RVA = "0x2057CB0", Offset = "0x20566B0", VA = "0x182057CB0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062BE token=0x60062BE RVA=0x2057CB0"); }
    }

    [Token(Token = "0x17000F43")]
    public Color ReflectionColor
    {
        [Token(Token = "0x60062BF")]
        [Address(RVA = "0x2057CC0", Offset = "0x20566C0", VA = "0x182057CC0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062BF token=0x60062BF RVA=0x2057CC0"); }
        [Token(Token = "0x60062C0")]
        [Address(RVA = "0x2057CD0", Offset = "0x20566D0", VA = "0x182057CD0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062C0 token=0x60062C0 RVA=0x2057CD0"); }
    }

    [Token(Token = "0x17000F44")]
    public Color DiffuseColor
    {
        [Token(Token = "0x60062C1")]
        [Address(RVA = "0x2057CF0", Offset = "0x20566F0", VA = "0x182057CF0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062C1 token=0x60062C1 RVA=0x2057CF0"); }
        [Token(Token = "0x60062C2")]
        [Address(RVA = "0x2057D00", Offset = "0x2056700", VA = "0x182057D00")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062C2 token=0x60062C2 RVA=0x2057D00"); }
    }

    [Token(Token = "0x17000F45")]
    public float AdditionalCubemapReflectionMinWetting
    {
        [Token(Token = "0x60062C3")]
        [Address(RVA = "0x72C510", Offset = "0x72AF10", VA = "0x18072C510")]
        get
        {
            // Reimplemented token=0x060062C3 nativeRVA=0x72C510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._additionalCubemapReflectionMinWetting;
        }
        [Token(Token = "0x60062C4")]
        [Address(RVA = "0x72C520", Offset = "0x72AF20", VA = "0x18072C520")]
        set
        {
            // Reimplemented token=0x060062C4 nativeRVA=0x72C520.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._additionalCubemapReflectionMinWetting = value;
        }
    }

    [Token(Token = "0x17000F46")]
    public float AdditionalCubemapReflectionMaxWetting
    {
        [Token(Token = "0x60062C5")]
        [Address(RVA = "0x12DDB50", Offset = "0x12DC550", VA = "0x1812DDB50")]
        get
        {
            // Reimplemented token=0x060062C5 nativeRVA=0x12DDB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._additionalCubemapReflectionMaxWetting;
        }
        [Token(Token = "0x60062C6")]
        [Address(RVA = "0x1B9A4B0", Offset = "0x1B98EB0", VA = "0x181B9A4B0")]
        set
        {
            // Reimplemented token=0x060062C6 nativeRVA=0x1B9A4B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._additionalCubemapReflectionMaxWetting = value;
        }
    }

    [Token(Token = "0x17000F47")]
    public AnimationCurve ReflectionWettingFunc
    {
        [Token(Token = "0x60062C7")]
        [Address(RVA = "0x702D70", Offset = "0x701770", VA = "0x180702D70")]
        get
        {
            // Reimplemented token=0x060062C7 nativeRVA=0x702D70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._reflectionWettingFunc;
        }
        [Token(Token = "0x60062C8")]
        [Address(RVA = "0x722D80", Offset = "0x721780", VA = "0x180722D80")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062C8 token=0x60062C8 RVA=0x722D80"); }
    }

    [Token(Token = "0x60062C9")]
    [Address(RVA = "0x2057D20", Offset = "0x2056720", VA = "0x182057D20")]
    public void Wet(MaterialPropertyBlock block)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062C9 token=0x60062C9 RVA=0x2057D20");
    }

    [Token(Token = "0x60062CA")]
    [Address(RVA = "0x2057EF0", Offset = "0x20568F0", VA = "0x182057EF0")]
    public void Update(MaterialPropertyBlock block)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062CA token=0x60062CA RVA=0x2057EF0");
    }

    [Token(Token = "0x60062CB")]
    [Address(RVA = "0x2058A70", Offset = "0x2057470", VA = "0x182058A70")]
    public void Validate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062CB token=0x60062CB RVA=0x2058A70");
    }

    [Token(Token = "0x60062CC")]
    [Address(RVA = "0x2058C30", Offset = "0x2057630", VA = "0x182058C30")]
    public WaterSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062CC token=0x60062CC RVA=0x2058C30");
    }

    [Token(Token = "0x60062CD")]
    [Address(RVA = "0x20590A0", Offset = "0x2057AA0", VA = "0x1820590A0")]
    static WaterSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060062CD token=0x60062CD RVA=0x20590A0");
    }
}

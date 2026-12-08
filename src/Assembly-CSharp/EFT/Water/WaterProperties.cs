// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Water;

[Serializable]
[Token(Token = "0x2002235")]
public class WaterProperties
{
    [Serializable]
    [Token(Token = "0x2002236")]
    public class DynamicWaterFoam
    {
        [Token(Token = "0x400C4CB")]
        [FieldOffset(Offset = "0x10")]
        public bool Enabled;

        [Token(Token = "0x400C4CC")]
        [FieldOffset(Offset = "0x18")]
        public Texture2D Texture;

        [Token(Token = "0x400C4CD")]
        [FieldOffset(Offset = "0x20")]
        public Vector2 Direction;

        [Token(Token = "0x400C4CE")]
        [FieldOffset(Offset = "0x28")]
        public Vector4 Tiling;

        [Token(Token = "0x400C4CF")]
        [FieldOffset(Offset = "0x38")]
        public Vector4 Speed;

        [Token(Token = "0x400C4D0")]
        [FieldOffset(Offset = "0x48")]
        public Vector2 Intensity;

        [Token(Token = "0x600DC4F")]
        [Address(RVA = "0xBFC410", Offset = "0xBFAE10", VA = "0x180BFC410")]
        public DynamicWaterFoam()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC4F token=0x600DC4F RVA=0xBFC410");
        }
    }

    [Serializable]
    [Token(Token = "0x2002237")]
    public class UnderwaterColor
    {
        [Token(Token = "0x400C4D1")]
        [FieldOffset(Offset = "0x10")]
        public Color SpecularColor;

        [Token(Token = "0x400C4D2")]
        [FieldOffset(Offset = "0x20")]
        public Color FogColor;

        [Token(Token = "0x400C4D3")]
        [FieldOffset(Offset = "0x30")]
        [Range(0f, 1f)]
        public float Smoothness;

        [Token(Token = "0x400C4D4")]
        [FieldOffset(Offset = "0x34")]
        [Range(0f, 1f)]
        public float FresnelPower;

        [Token(Token = "0x400C4D5")]
        [FieldOffset(Offset = "0x38")]
        [Range(0f, 12f)]
        public float ReflectionPower;

        [Token(Token = "0x400C4D6")]
        [FieldOffset(Offset = "0x3C")]
        [Range(0f, 1f)]
        public float AdditionalLightDamping;

        [Token(Token = "0x400C4D7")]
        [FieldOffset(Offset = "0x40")]
        [Range(1f, 10f)]
        public float UnderwaterSurfaceTranslucency;

        [Token(Token = "0x600DC50")]
        [Address(RVA = "0xBFC4C0", Offset = "0xBFAEC0", VA = "0x180BFC4C0")]
        public UnderwaterColor()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC50 token=0x600DC50 RVA=0xBFC4C0");
        }
    }

    [Serializable]
    [Token(Token = "0x2002238")]
    public class UnderwaterDepth
    {
        [Token(Token = "0x400C4D8")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 Attenuation;

        [Token(Token = "0x400C4D9")]
        [FieldOffset(Offset = "0x1C")]
        [Range(0f, 4f)]
        public float Distance;

        [Token(Token = "0x400C4DA")]
        [FieldOffset(Offset = "0x20")]
        [Range(0f, 4f)]
        public float Density;

        [Token(Token = "0x400C4DB")]
        [FieldOffset(Offset = "0x24")]
        [Range(1.1f, 1.4f)]
        public float WaterIOR;

        [Token(Token = "0x400C4DC")]
        [FieldOffset(Offset = "0x28")]
        [Range(0.001f, 6f)]
        public float InvFade;

        [Token(Token = "0x400C4DD")]
        [FieldOffset(Offset = "0x2C")]
        public float MaxFogLightDepth;

        [Token(Token = "0x400C4DE")]
        [FieldOffset(Offset = "0x30")]
        public float MaxDirLightDepth;

        [Token(Token = "0x400C4DF")]
        [FieldOffset(Offset = "0x34")]
        [Range(0f, 1f)]
        public float NormalInfluenceXZ;

        [Token(Token = "0x400C4E0")]
        [FieldOffset(Offset = "0x38")]
        [Range(0f, 1f)]
        public float NormalInfluenceY;

        [Token(Token = "0x600DC51")]
        [Address(RVA = "0xBFC500", Offset = "0xBFAF00", VA = "0x180BFC500")]
        public UnderwaterDepth()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC51 token=0x600DC51 RVA=0xBFC500");
        }
    }

    [Serializable]
    [Token(Token = "0x2002239")]
    public class UnderwaterScattering
    {
        [Token(Token = "0x400C4E1")]
        [FieldOffset(Offset = "0x10")]
        public Color TranslucencyColor;

        [Token(Token = "0x400C4E2")]
        [FieldOffset(Offset = "0x20")]
        [Range(0.1f, 16f)]
        public float Power;

        [Token(Token = "0x400C4E3")]
        [FieldOffset(Offset = "0x24")]
        [Range(0.01f, 0.5f)]
        public float NormalInfluence;

        [Token(Token = "0x400C4E4")]
        [FieldOffset(Offset = "0x28")]
        [Range(0.001f, 1f)]
        public float Occlusion;

        [Token(Token = "0x400C4E5")]
        [FieldOffset(Offset = "0x2C")]
        [Range(0f, 2f)]
        public float Intensity;

        [Token(Token = "0x600DC52")]
        [Address(RVA = "0xBFC560", Offset = "0xBFAF60", VA = "0x180BFC560")]
        public UnderwaterScattering()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC52 token=0x600DC52 RVA=0xBFC560");
        }
    }

    [Serializable]
    [Token(Token = "0x200223A")]
    public class UnderwaterAbsorption
    {
        [Token(Token = "0x400C4E6")]
        [FieldOffset(Offset = "0x10")]
        public float MaxHeight;

        [Token(Token = "0x400C4E7")]
        [FieldOffset(Offset = "0x14")]
        [Range(0f, 8f)]
        public float Height;

        [Token(Token = "0x400C4E8")]
        [FieldOffset(Offset = "0x18")]
        [Range(0f, 1f)]
        public float Strength;

        [Token(Token = "0x400C4E9")]
        [FieldOffset(Offset = "0x1C")]
        [Range(0f, 0.4f)]
        public float Depth;

        [Token(Token = "0x400C4EA")]
        [FieldOffset(Offset = "0x20")]
        [Range(0f, 1f)]
        public float Cancellation;

        [Token(Token = "0x400C4EB")]
        [FieldOffset(Offset = "0x24")]
        [Range(0f, 1f)]
        public float ColorStrength;

        [Token(Token = "0x600DC53")]
        [Address(RVA = "0xBFC590", Offset = "0xBFAF90", VA = "0x180BFC590")]
        public UnderwaterAbsorption()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC53 token=0x600DC53 RVA=0xBFC590");
        }
    }

    [Serializable]
    [Token(Token = "0x200223B")]
    public class UnderwaterRefraction
    {
        [Token(Token = "0x400C4EC")]
        [FieldOffset(Offset = "0x10")]
        public float Intensity;

        [Token(Token = "0x400C4ED")]
        [FieldOffset(Offset = "0x14")]
        public float Scale;

        [Token(Token = "0x400C4EE")]
        [FieldOffset(Offset = "0x18")]
        public float Speed;

        [Token(Token = "0x600DC54")]
        [Address(RVA = "0xBFC5C0", Offset = "0xBFAFC0", VA = "0x180BFC5C0")]
        public UnderwaterRefraction()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC54 token=0x600DC54 RVA=0xBFC5C0");
        }
    }

    [Token(Token = "0x400C4B9")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private ERenderResolution _renderResolution;

    [Token(Token = "0x400C4BA")]
    [FieldOffset(Offset = "0x14")]
    [SerializeField]
    private bool _enableUnderwater;

    [Token(Token = "0x400C4BB")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private float _waterLevel;

    [Token(Token = "0x400C4BC")]
    [FieldOffset(Offset = "0x1C")]
    [SerializeField]
    [Range(2f, 8f)]
    private int _blurIteration;

    [Token(Token = "0x400C4BD")]
    [FieldOffset(Offset = "0x20")]
    [Space]
    [SerializeField]
    private DynamicWaterFoam _dynamicWaterFoam;

    [Token(Token = "0x400C4BE")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private UnderwaterColor _underwaterColor;

    [Token(Token = "0x400C4BF")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private UnderwaterDepth _underwaterDepth;

    [Token(Token = "0x400C4C0")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private UnderwaterScattering _underwaterScattering;

    [Token(Token = "0x400C4C1")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private UnderwaterAbsorption _underwaterAbsorption;

    [Token(Token = "0x400C4C2")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private UnderwaterRefraction _underwaterRefraction;

    [Token(Token = "0x400C4C3")]
    [FieldOffset(Offset = "0x0")]
    private static Material _waterSurfaceMaterial;

    [Token(Token = "0x400C4C4")]
    [FieldOffset(Offset = "0x8")]
    private static Material _waterMaskMaterial;

    [Token(Token = "0x400C4C5")]
    [FieldOffset(Offset = "0x10")]
    private static Material _underwaterMaterial;

    [Token(Token = "0x400C4C6")]
    [FieldOffset(Offset = "0x18")]
    private static Material _blurMaterial;

    [Token(Token = "0x400C4C7")]
    [FieldOffset(Offset = "0x20")]
    private static Shader _waterSurfaceShader;

    [Token(Token = "0x400C4C8")]
    [FieldOffset(Offset = "0x28")]
    private static Shader _waterMaskShader;

    [Token(Token = "0x400C4C9")]
    [FieldOffset(Offset = "0x30")]
    private static Shader _underwaterShader;

    [Token(Token = "0x400C4CA")]
    [FieldOffset(Offset = "0x38")]
    private static Shader _blurShader;

    [Token(Token = "0x17001F8F")]
    public DynamicWaterFoam GetDynamicWaterFoam
    {
        [Token(Token = "0x600DC3E")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x0600DC3E nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._dynamicWaterFoam;
        }
    }

    [Token(Token = "0x17001F90")]
    public UnderwaterColor GetUnderwaterColor
    {
        [Token(Token = "0x600DC3F")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x0600DC3F nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._underwaterColor;
        }
    }

    [Token(Token = "0x17001F91")]
    public UnderwaterDepth GetUnderwaterDepth
    {
        [Token(Token = "0x600DC40")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x0600DC40 nativeRVA=0x78C440.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._underwaterDepth;
        }
    }

    [Token(Token = "0x17001F92")]
    public UnderwaterScattering GetUnderwaterScattering
    {
        [Token(Token = "0x600DC41")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x0600DC41 nativeRVA=0x72C150.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._underwaterScattering;
        }
    }

    [Token(Token = "0x17001F93")]
    public UnderwaterAbsorption GetUnderwaterAbsorption
    {
        [Token(Token = "0x600DC42")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x0600DC42 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._underwaterAbsorption;
        }
    }

    [Token(Token = "0x17001F94")]
    public UnderwaterRefraction GetUnderwaterRefraction
    {
        [Token(Token = "0x600DC43")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x0600DC43 nativeRVA=0x718780.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._underwaterRefraction;
        }
    }

    [Token(Token = "0x17001F95")]
    public bool EnableUnderwater
    {
        [Token(Token = "0x600DC44")]
        [Address(RVA = "0xBFB2E0", Offset = "0xBF9CE0", VA = "0x180BFB2E0")]
        get
        {
            // Reimplemented token=0x0600DC44 nativeRVA=0xBFB2E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._enableUnderwater;
        }
        [Token(Token = "0x600DC45")]
        [Address(RVA = "0xBFB2F0", Offset = "0xBF9CF0", VA = "0x180BFB2F0")]
        set
        {
            // Reimplemented token=0x0600DC45 nativeRVA=0xBFB2F0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this._enableUnderwater = value;
        }
    }

    [Token(Token = "0x17001F96")]
    public ERenderResolution RenderResolution
    {
        [Token(Token = "0x600DC46")]
        [Address(RVA = "0x804E20", Offset = "0x803820", VA = "0x180804E20")]
        get
        {
            // Reimplemented token=0x0600DC46 nativeRVA=0x804E20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._renderResolution;
        }
    }

    [Token(Token = "0x17001F97")]
    public float WaterLevel
    {
        [Token(Token = "0x600DC47")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        get
        {
            // Reimplemented token=0x0600DC47 nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._waterLevel;
        }
    }

    [Token(Token = "0x17001F98")]
    public int BlurIteration
    {
        [Token(Token = "0x600DC48")]
        [Address(RVA = "0x7DDD20", Offset = "0x7DC720", VA = "0x1807DDD20")]
        get
        {
            // Reimplemented token=0x0600DC48 nativeRVA=0x7DDD20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._blurIteration;
        }
    }

    [Token(Token = "0x17001F99")]
    public Material WaterSurfaceMaterial
    {
        [Token(Token = "0x600DC49")]
        [Address(RVA = "0xBFB300", Offset = "0xBF9D00", VA = "0x180BFB300")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC49 token=0x600DC49 RVA=0xBFB300"); }
    }

    [Token(Token = "0x17001F9A")]
    public Material WaterMaskMaterial
    {
        [Token(Token = "0x600DC4A")]
        [Address(RVA = "0xBFB600", Offset = "0xBFA000", VA = "0x180BFB600")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC4A token=0x600DC4A RVA=0xBFB600"); }
    }

    [Token(Token = "0x17001F9B")]
    public Material UnderwaterMaterial
    {
        [Token(Token = "0x600DC4B")]
        [Address(RVA = "0xBFB910", Offset = "0xBFA310", VA = "0x180BFB910")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC4B token=0x600DC4B RVA=0xBFB910"); }
    }

    [Token(Token = "0x17001F9C")]
    public Material BlurMaterial
    {
        [Token(Token = "0x600DC4C")]
        [Address(RVA = "0xBFBC20", Offset = "0xBFA620", VA = "0x180BFBC20")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC4C token=0x600DC4C RVA=0xBFBC20"); }
    }

    [Token(Token = "0x600DC4D")]
    [Address(RVA = "0xBFBF30", Offset = "0xBFA930", VA = "0x180BFBF30")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC4D token=0x600DC4D RVA=0xBFBF30");
    }

    [Token(Token = "0x600DC4E")]
    [Address(RVA = "0xBFBFC0", Offset = "0xBFA9C0", VA = "0x180BFBFC0")]
    public WaterProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600DC4E token=0x600DC4E RVA=0xBFBFC0");
    }
}

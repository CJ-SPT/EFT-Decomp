// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using RenderStackStructure.WaterStructure.Logic;
using UnityEngine;

namespace RenderStackStructure.WaterStructure;

[Serializable]
[Token(Token = "0x20000FE")]
public class UnderwaterSettings : IWaterSettings
{
    [Serializable]
    [Token(Token = "0x20000FF")]
    internal class GeneralProperties
    {
        [Token(Token = "0x4000809")]
        [FieldOffset(Offset = "0x10")]
        public bool Enabled;

        [Token(Token = "0x400080A")]
        [FieldOffset(Offset = "0x14")]
        public ERenderResolution RenderResolution;

        [Token(Token = "0x400080B")]
        [FieldOffset(Offset = "0x18")]
        [Range(0f, 8f)]
        public int BlurIteration;

        [Token(Token = "0x6000709")]
        [Address(RVA = "0x4AC6F00", Offset = "0x4AC5900", VA = "0x184AC6F00")]
        public GeneralProperties()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000709 token=0x6000709 RVA=0x4AC6F00");
        }
    }

    [Serializable]
    [Token(Token = "0x2000100")]
    public class ColorProperties
    {
        [Token(Token = "0x400080C")]
        [FieldOffset(Offset = "0x10")]
        public Color SpecularColor;

        [Token(Token = "0x400080D")]
        [FieldOffset(Offset = "0x20")]
        public Color FogColor;

        [Token(Token = "0x400080E")]
        [FieldOffset(Offset = "0x30")]
        [Range(0f, 1f)]
        public float Smoothness;

        [Token(Token = "0x400080F")]
        [FieldOffset(Offset = "0x34")]
        [Range(0f, 1f)]
        public float FresnelPower;

        [Token(Token = "0x4000810")]
        [FieldOffset(Offset = "0x38")]
        [Range(0f, 12f)]
        public float ReflectionPower;

        [Token(Token = "0x4000811")]
        [FieldOffset(Offset = "0x3C")]
        [Range(0f, 1f)]
        public float AdditionalLightDamping;

        [Token(Token = "0x4000812")]
        [FieldOffset(Offset = "0x40")]
        [Range(1f, 10f)]
        public float UnderwaterSurfaceTranslucency;

        [Token(Token = "0x600070A")]
        [Address(RVA = "0xBFC4C0", Offset = "0xBFAEC0", VA = "0x180BFC4C0")]
        public ColorProperties()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600070A token=0x600070A RVA=0xBFC4C0");
        }
    }

    [Serializable]
    [Token(Token = "0x2000101")]
    public class DepthProperties
    {
        [Token(Token = "0x4000813")]
        [FieldOffset(Offset = "0x10")]
        public Vector3 Attenuation;

        [Token(Token = "0x4000814")]
        [FieldOffset(Offset = "0x1C")]
        [Range(0f, 4f)]
        public float Distance;

        [Token(Token = "0x4000815")]
        [FieldOffset(Offset = "0x20")]
        [Range(0f, 4f)]
        public float Density;

        [Token(Token = "0x4000816")]
        [FieldOffset(Offset = "0x24")]
        [Range(1.1f, 1.4f)]
        public float WaterIOR;

        [Token(Token = "0x4000817")]
        [FieldOffset(Offset = "0x28")]
        [Range(0.001f, 6f)]
        public float InvFade;

        [Token(Token = "0x4000818")]
        [FieldOffset(Offset = "0x2C")]
        public float MaxFogLightDepth;

        [Token(Token = "0x4000819")]
        [FieldOffset(Offset = "0x30")]
        public float MaxDirLightDepth;

        [Token(Token = "0x400081A")]
        [FieldOffset(Offset = "0x34")]
        [Range(0f, 1f)]
        public float NormalInfluenceXZ;

        [Token(Token = "0x400081B")]
        [FieldOffset(Offset = "0x38")]
        [Range(0f, 1f)]
        public float NormalInfluenceY;

        [Token(Token = "0x600070B")]
        [Address(RVA = "0xBFC500", Offset = "0xBFAF00", VA = "0x180BFC500")]
        public DepthProperties()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600070B token=0x600070B RVA=0xBFC500");
        }
    }

    [Serializable]
    [Token(Token = "0x2000102")]
    internal class ScatteringProperties
    {
        [Token(Token = "0x400081C")]
        [FieldOffset(Offset = "0x10")]
        public Color TranslucencyColor;

        [Token(Token = "0x400081D")]
        [FieldOffset(Offset = "0x20")]
        [Range(0.1f, 16f)]
        public float Power;

        [Token(Token = "0x400081E")]
        [FieldOffset(Offset = "0x24")]
        [Range(0.01f, 0.5f)]
        public float NormalInfluence;

        [Token(Token = "0x400081F")]
        [FieldOffset(Offset = "0x28")]
        [Range(0.001f, 1f)]
        public float Occlusion;

        [Token(Token = "0x4000820")]
        [FieldOffset(Offset = "0x2C")]
        [Range(0f, 2f)]
        public float Intensity;

        [Token(Token = "0x600070C")]
        [Address(RVA = "0xBFC560", Offset = "0xBFAF60", VA = "0x180BFC560")]
        public ScatteringProperties()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600070C token=0x600070C RVA=0xBFC560");
        }
    }

    [Serializable]
    [Token(Token = "0x2000103")]
    internal class AbsorptionProperties
    {
        [Token(Token = "0x4000821")]
        [FieldOffset(Offset = "0x10")]
        public float MaxHeight;

        [Token(Token = "0x4000822")]
        [FieldOffset(Offset = "0x14")]
        [Range(0f, 8f)]
        public float Height;

        [Token(Token = "0x4000823")]
        [FieldOffset(Offset = "0x18")]
        [Range(0f, 1f)]
        public float Strength;

        [Token(Token = "0x4000824")]
        [FieldOffset(Offset = "0x1C")]
        [Range(0f, 0.4f)]
        public float Depth;

        [Token(Token = "0x4000825")]
        [FieldOffset(Offset = "0x20")]
        [Range(0f, 1f)]
        public float Cancellation;

        [Token(Token = "0x4000826")]
        [FieldOffset(Offset = "0x24")]
        [Range(0f, 1f)]
        public float ColorStrength;

        [Token(Token = "0x600070D")]
        [Address(RVA = "0xBFC590", Offset = "0xBFAF90", VA = "0x180BFC590")]
        public AbsorptionProperties()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600070D token=0x600070D RVA=0xBFC590");
        }
    }

    [Serializable]
    [Token(Token = "0x2000104")]
    internal class RefractionProperties
    {
        [Token(Token = "0x4000827")]
        [FieldOffset(Offset = "0x10")]
        public float Intensity;

        [Token(Token = "0x4000828")]
        [FieldOffset(Offset = "0x14")]
        public float Scale;

        [Token(Token = "0x4000829")]
        [FieldOffset(Offset = "0x18")]
        public float Speed;

        [Token(Token = "0x600070E")]
        [Address(RVA = "0xBFC5C0", Offset = "0xBFAFC0", VA = "0x180BFC5C0")]
        public RefractionProperties()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600070E token=0x600070E RVA=0xBFC5C0");
        }
    }

    [Token(Token = "0x4000800")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private Shader _waterMaskShader;

    [Token(Token = "0x4000801")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private Shader _underwaterShader;

    [Token(Token = "0x4000802")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Shader _blurShader;

    [Token(Token = "0x4000803")]
    [FieldOffset(Offset = "0x28")]
    [Space]
    [SerializeField]
    private GeneralProperties _generalProperties;

    [Token(Token = "0x4000804")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private ColorProperties _colorProperties;

    [Token(Token = "0x4000805")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    private DepthProperties _depthProperties;

    [Token(Token = "0x4000806")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private ScatteringProperties _scatteringProperties;

    [Token(Token = "0x4000807")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private AbsorptionProperties _absorptionProperties;

    [Token(Token = "0x4000808")]
    [FieldOffset(Offset = "0x50")]
    [SerializeField]
    private RefractionProperties _refractionProperties;

    [Token(Token = "0x170002FD")]
    internal Shader WaterMaskShader
    {
        [Token(Token = "0x60006FF")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x060006FF nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._waterMaskShader;
        }
    }

    [Token(Token = "0x170002FE")]
    internal Shader UnderwaterShader
    {
        [Token(Token = "0x6000700")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000700 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._underwaterShader;
        }
    }

    [Token(Token = "0x170002FF")]
    internal Shader BlurShader
    {
        [Token(Token = "0x6000701")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000701 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._blurShader;
        }
    }

    [Token(Token = "0x17000300")]
    internal GeneralProperties GetGeneralProperties
    {
        [Token(Token = "0x6000702")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000702 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._generalProperties;
        }
    }

    [Token(Token = "0x17000301")]
    internal ColorProperties GetColorProperties
    {
        [Token(Token = "0x6000703")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000703 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._colorProperties;
        }
    }

    [Token(Token = "0x17000302")]
    internal DepthProperties GetDepthProperties
    {
        [Token(Token = "0x6000704")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        get
        {
            // Reimplemented token=0x06000704 nativeRVA=0x72C150.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._depthProperties;
        }
    }

    [Token(Token = "0x17000303")]
    internal ScatteringProperties GetScatteringProperties
    {
        [Token(Token = "0x6000705")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06000705 nativeRVA=0x7397A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._scatteringProperties;
        }
    }

    [Token(Token = "0x17000304")]
    internal AbsorptionProperties GetAbsorptionProperties
    {
        [Token(Token = "0x6000706")]
        [Address(RVA = "0x718780", Offset = "0x717180", VA = "0x180718780")]
        get
        {
            // Reimplemented token=0x06000706 nativeRVA=0x718780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._absorptionProperties;
        }
    }

    [Token(Token = "0x17000305")]
    internal RefractionProperties GetRefractionProperties
    {
        [Token(Token = "0x6000707")]
        [Address(RVA = "0x7226E0", Offset = "0x7210E0", VA = "0x1807226E0")]
        get
        {
            // Reimplemented token=0x06000707 nativeRVA=0x7226E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._refractionProperties;
        }
    }

    [Token(Token = "0x6000708")]
    [Address(RVA = "0x4AC6B40", Offset = "0x4AC5540", VA = "0x184AC6B40")]
    public UnderwaterSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000708 token=0x6000708 RVA=0x4AC6B40");
    }
}

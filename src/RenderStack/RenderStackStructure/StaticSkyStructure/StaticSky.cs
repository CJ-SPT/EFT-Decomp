// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.AmbientLightStructure;
using RenderStackStructure.Core;
using RenderStackStructure.PbrSkyStructure;
using UnityEngine;

namespace RenderStackStructure.StaticSkyStructure;

[Token(Token = "0x2000153")]
public class StaticSky : IStaticSky, ISky, IFeature, ISunLight
{
    [Token(Token = "0x2000154")]
    private struct LightValues
    {
        [Token(Token = "0x4000A7E")]
        [FieldOffset(Offset = "0x0")]
        public Color Color;

        [Token(Token = "0x4000A7F")]
        [FieldOffset(Offset = "0x10")]
        public float Intensity;

        [Token(Token = "0x4000A80")]
        [FieldOffset(Offset = "0x14")]
        public float ShadowStrength;

        [Token(Token = "0x6000942")]
        [Address(RVA = "0x4AEE220", Offset = "0x4AECC20", VA = "0x184AEE220")]
        public LightValues(Light light)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000942 token=0x6000942 RVA=0x4AEE220");
        }

        [Token(Token = "0x6000943")]
        [Address(RVA = "0x4AEE3E0", Offset = "0x4AECDE0", VA = "0x184AEE3E0")]
        public void CaptureChanges(Light light, in LightValues applied)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000943 token=0x6000943 RVA=0x4AEE3E0");
        }

        [Token(Token = "0x6000944")]
        [Address(RVA = "0x4AEE4B0", Offset = "0x4AECEB0", VA = "0x184AEE4B0")]
        public void Apply(Light light)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000944 token=0x6000944 RVA=0x4AEE4B0");
        }
    }

    [Serializable]
    [Token(Token = "0x2000155")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000A81")]
        [FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000A82")]
        [FieldOffset(Offset = "0x8")]
        public static VolumeValue<StaticSkyOverrides>.Normalizer _003C_003E9__62_0;

        [Token(Token = "0x6000945")]
        [Address(RVA = "0x4AEE590", Offset = "0x4AECF90", VA = "0x184AEE590")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000945 token=0x6000945 RVA=0x4AEE590");
        }

        [Token(Token = "0x6000946")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000946 token=0x6000946 RVA=0x6C2000");
        }

        [Token(Token = "0x6000947")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        internal void _003C_002Ector_003Eb__62_0(ref StaticSkyOverrides _)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000947 token=0x6000947 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x4000A69")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int TodLightDirectionId;

    [Token(Token = "0x4000A6A")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int TodLightColorId;

    [Token(Token = "0x4000A6B")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int SunDirectionId;

    [Token(Token = "0x4000A6C")]
    private const string UseSimpleReflectionProbe = "USE_SIMPLE_REFLECTION_PROBE";

    [Token(Token = "0x4000A6D")]
    private const float Threshold = 0.1f;

    [Token(Token = "0x4000A6E")]
    [FieldOffset(Offset = "0x10")]
    private readonly Color _environmentColor;

    [Token(Token = "0x4000A6F")]
    [FieldOffset(Offset = "0x20")]
    private readonly SkyVolumeValues _sky;

    [Token(Token = "0x4000A70")]
    [FieldOffset(Offset = "0x28")]
    private readonly VolumeValue<StaticSkyOverrides> _lighting;

    [Token(Token = "0x4000A71")]
    private const float AmbientCloudnessColorRatio = 0.333f;

    [Token(Token = "0x4000A72")]
    [FieldOffset(Offset = "0x30")]
    private Transform _lightTransform;

    [Token(Token = "0x4000A73")]
    [FieldOffset(Offset = "0x38")]
    private LightValues _sunSource;

    [Token(Token = "0x4000A74")]
    [FieldOffset(Offset = "0x50")]
    private LightValues _sunApplied;

    [Token(Token = "0x4000A75")]
    [FieldOffset(Offset = "0x68")]
    private bool _sunOverridden;

    [Token(Token = "0x4000A76")]
    [FieldOffset(Offset = "0x70")]
    [CompilerGenerated]
    private readonly StaticSkyProfile Profile__BackingField;

    [Token(Token = "0x4000A77")]
    [FieldOffset(Offset = "0x78")]
    [CompilerGenerated]
    private Light Sun__BackingField;

    [Token(Token = "0x4000A78")]
    [FieldOffset(Offset = "0x80")]
    [CompilerGenerated]
    private Material SkyDomeMaterial__BackingField;

    [Token(Token = "0x4000A79")]
    [FieldOffset(Offset = "0x88")]
    [CompilerGenerated]
    private float SunVisibility__BackingField;

    [Token(Token = "0x4000A7A")]
    [FieldOffset(Offset = "0x8C")]
    [CompilerGenerated]
    private float Fogginess__BackingField;

    [Token(Token = "0x4000A7B")]
    [FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private bool IsDay__BackingField;

    [Token(Token = "0x4000A7C")]
    [FieldOffset(Offset = "0x94")]
    [CompilerGenerated]
    private float LevelRotation__BackingField;

    [Token(Token = "0x4000A7D")]
    [FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private SphericalHarmonicsContainer HarmonicsContainer__BackingField;

    [Token(Token = "0x170003CA")]
    public StaticSkyProfile Profile
    {
        [Token(Token = "0x6000919")]
        [Address(RVA = "0x6F3AD0", Offset = "0x6F24D0", VA = "0x1806F3AD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000919 nativeRVA=0x6F3AD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Profile__BackingField;
        }
    }

    [Token(Token = "0x170003CB")]
    public Light Sun
    {
        [Token(Token = "0x600091A")]
        [Address(RVA = "0x722900", Offset = "0x721300", VA = "0x180722900", Slot = "9")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600091A nativeRVA=0x722900.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Sun__BackingField;
        }
        [Token(Token = "0x600091B")]
        [Address(RVA = "0x722910", Offset = "0x721310", VA = "0x180722910")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600091B token=0x600091B RVA=0x722910"); }
    }

    [Token(Token = "0x170003CC")]
    public Vector3 SunDirection
    {
        [Token(Token = "0x600091C")]
        [Address(RVA = "0x4AEBA60", Offset = "0x4AEA460", VA = "0x184AEBA60", Slot = "10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600091C token=0x600091C RVA=0x4AEBA60"); }
    }

    [Token(Token = "0x170003CD")]
    public Material SkyDomeMaterial
    {
        [Token(Token = "0x600091D")]
        [Address(RVA = "0x702D60", Offset = "0x701760", VA = "0x180702D60")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600091D nativeRVA=0x702D60.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.SkyDomeMaterial__BackingField;
        }
        [Token(Token = "0x600091E")]
        [Address(RVA = "0x722970", Offset = "0x721370", VA = "0x180722970")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600091E token=0x600091E RVA=0x722970"); }
    }

    [Token(Token = "0x170003CE")]
    public float SunVisibility
    {
        [Token(Token = "0x600091F")]
        [Address(RVA = "0x8094C0", Offset = "0x807EC0", VA = "0x1808094C0", Slot = "11")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600091F nativeRVA=0x8094C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.SunVisibility__BackingField;
        }
        [Token(Token = "0x6000920")]
        [Address(RVA = "0x8094D0", Offset = "0x807ED0", VA = "0x1808094D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000920 nativeRVA=0x8094D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.SunVisibility__BackingField = value;
        }
    }

    [Token(Token = "0x170003CF")]
    public float Cloudiness
    {
        [Token(Token = "0x6000921")]
        [Address(RVA = "0x4AEBAC0", Offset = "0x4AEA4C0", VA = "0x184AEBAC0", Slot = "12")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000921 token=0x6000921 RVA=0x4AEBAC0"); }
    }

    [Token(Token = "0x170003D0")]
    public float Fogginess
    {
        [Token(Token = "0x6000922")]
        [Address(RVA = "0xBE6B10", Offset = "0xBE5510", VA = "0x180BE6B10", Slot = "13")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000922 nativeRVA=0xBE6B10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Fogginess__BackingField;
        }
        [Token(Token = "0x6000923")]
        [Address(RVA = "0x21D92F0", Offset = "0x21D7CF0", VA = "0x1821D92F0", Slot = "14")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000923 nativeRVA=0x21D92F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Fogginess__BackingField = value;
        }
    }

    [Token(Token = "0x170003D1")]
    public float ClearSky
    {
        [Token(Token = "0x6000924")]
        [Address(RVA = "0x6C37D0", Offset = "0x6C21D0", VA = "0x1806C37D0", Slot = "15")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000924 token=0x6000924 RVA=0x6C37D0"); }
    }

    [Token(Token = "0x170003D2")]
    public bool IsDay
    {
        [Token(Token = "0x6000925")]
        [Address(RVA = "0xD53260", Offset = "0xD51C60", VA = "0x180D53260", Slot = "16")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000925 nativeRVA=0xD53260.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsDay__BackingField;
        }
        [Token(Token = "0x6000926")]
        [Address(RVA = "0xDC1FC0", Offset = "0xDC09C0", VA = "0x180DC1FC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000926 nativeRVA=0xDC1FC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsDay__BackingField = value;
        }
    }

    [Token(Token = "0x170003D3")]
    public float LevelRotation
    {
        [Token(Token = "0x6000927")]
        [Address(RVA = "0x884CB0", Offset = "0x8836B0", VA = "0x180884CB0", Slot = "17")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000927 nativeRVA=0x884CB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.LevelRotation__BackingField;
        }
        [Token(Token = "0x6000928")]
        [Address(RVA = "0x1571390", Offset = "0x156FD90", VA = "0x181571390", Slot = "18")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000928 nativeRVA=0x1571390.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.LevelRotation__BackingField = value;
        }
    }

    [Token(Token = "0x170003D4")]
    public SphericalHarmonicsContainer HarmonicsContainer
    {
        [Token(Token = "0x6000929")]
        [Address(RVA = "0x4AEBB20", Offset = "0x4AEA520", VA = "0x184AEBB20", Slot = "8")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000929 token=0x6000929 RVA=0x4AEBB20"); }
        [Token(Token = "0x600092A")]
        [Address(RVA = "0x4AEBBB0", Offset = "0x4AEA5B0", VA = "0x184AEBBB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600092A token=0x600092A RVA=0x4AEBBB0"); }
    }

    [Token(Token = "0x170003D5")]
    public VolumeValue<SkySettings> VolumeValue
    {
        [Token(Token = "0x600092B")]
        [Address(RVA = "0x236E300", Offset = "0x236CD00", VA = "0x18236E300", Slot = "7")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600092B token=0x600092B RVA=0x236E300"); }
    }

    [Token(Token = "0x170003D6")]
    public VolumeValue<StaticSkyOverrides> Lighting
    {
        [Token(Token = "0x600092C")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600092C nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._lighting;
        }
    }

    [Token(Token = "0x170003D7")]
    private VolumeValue<Color> RenderStackStructure_002EPbrSkyStructure_002EISunLight_002ESunColor
    {
        [Token(Token = "0x600092D")]
        [Address(RVA = "0xE33790", Offset = "0xE32190", VA = "0x180E33790", Slot = "25")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600092D token=0x600092D RVA=0xE33790"); }
    }

    [Token(Token = "0x170003D8")]
    private VolumeValue<Color> RenderStackStructure_002EPbrSkyStructure_002EISunLight_002ELightColor
    {
        [Token(Token = "0x600092E")]
        [Address(RVA = "0x1D66080", Offset = "0x1D64A80", VA = "0x181D66080", Slot = "26")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600092E token=0x600092E RVA=0x1D66080"); }
    }

    [Token(Token = "0x170003D9")]
    private VolumeValue<float> RenderStackStructure_002EPbrSkyStructure_002EISunLight_002ESunIntensity
    {
        [Token(Token = "0x600092F")]
        [Address(RVA = "0xDA7E60", Offset = "0xDA6860", VA = "0x180DA7E60", Slot = "27")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600092F token=0x600092F RVA=0xDA7E60"); }
    }

    [Token(Token = "0x170003DA")]
    private VolumeValue<float> RenderStackStructure_002EPbrSkyStructure_002EISunLight_002ESunShadowStrength
    {
        [Token(Token = "0x6000930")]
        [Address(RVA = "0x177A3B0", Offset = "0x1778DB0", VA = "0x18177A3B0", Slot = "28")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000930 token=0x6000930 RVA=0x177A3B0"); }
    }

    [Token(Token = "0x6000931")]
    [Address(RVA = "0x4AEBC30", Offset = "0x4AEA630", VA = "0x184AEBC30")]
    public StaticSky(StaticSkyProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000931 token=0x6000931 RVA=0x4AEBC30");
    }

    [Token(Token = "0x6000932")]
    [Address(RVA = "0x4AEC270", Offset = "0x4AEAC70", VA = "0x184AEC270", Slot = "24")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000932 token=0x6000932 RVA=0x4AEC270");
    }

    [Token(Token = "0x6000933")]
    [Address(RVA = "0x4AEC380", Offset = "0x4AEAD80", VA = "0x184AEC380", Slot = "20")]
    public IFeatureRenderer CreateRenderer(FeatureContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000933 token=0x6000933 RVA=0x4AEC380");
    }

    [Token(Token = "0x6000934")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "22")]
    public void EarlyUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000934 token=0x6000934 RVA=0x6C2000");
    }

    [Token(Token = "0x6000935")]
    [Address(RVA = "0x4AEC3F0", Offset = "0x4AEADF0", VA = "0x184AEC3F0", Slot = "23")]
    public void LateUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000935 token=0x6000935 RVA=0x4AEC3F0");
    }

    [Token(Token = "0x6000936")]
    [Address(RVA = "0x4AECB20", Offset = "0x4AEB520", VA = "0x184AECB20", Slot = "19")]
    public void ProvideSun(Light sun)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000936 token=0x6000936 RVA=0x4AECB20");
    }

    [Token(Token = "0x6000937")]
    [Address(RVA = "0x4AECC00", Offset = "0x4AEB600", VA = "0x184AECC00")]
    private void UpdateSun()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000937 token=0x6000937 RVA=0x4AECC00");
    }

    [Token(Token = "0x6000938")]
    [Address(RVA = "0x4AECD10", Offset = "0x4AEB710", VA = "0x184AECD10")]
    private void RestoreSun()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000938 token=0x6000938 RVA=0x4AECD10");
    }

    [Token(Token = "0x6000939")]
    [Address(RVA = "0x4AECE10", Offset = "0x4AEB810", VA = "0x184AECE10", Slot = "5")]
    public void ProvideGlobalReflection(Cubemap atmosphereCubemap)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000939 token=0x6000939 RVA=0x4AECE10");
    }

    [Token(Token = "0x600093A")]
    [Address(RVA = "0x722970", Offset = "0x721370", VA = "0x180722970", Slot = "6")]
    public void ProvideSkyMaterial(Material material)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600093A token=0x600093A RVA=0x722970");
    }

    [Token(Token = "0x600093B")]
    [Address(RVA = "0x4AECFC0", Offset = "0x4AEB9C0", VA = "0x184AECFC0")]
    private StaticSkyAmbient CalculateAmbient(Color lightSourceColor)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600093B token=0x600093B RVA=0x4AECFC0");
    }

    [Token(Token = "0x600093C")]
    [Address(RVA = "0x4AEDC90", Offset = "0x4AEC690", VA = "0x184AEDC90")]
    private void UpdateSunVisibility()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600093C token=0x600093C RVA=0x4AEDC90");
    }

    [Token(Token = "0x600093D")]
    [Address(RVA = "0xE25010", Offset = "0xE23A10", VA = "0x180E25010")]
    private static Color LimitColor(Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600093D token=0x600093D RVA=0xE25010");
    }

    [Token(Token = "0x600093E")]
    [Address(RVA = "0xE25040", Offset = "0xE23A40", VA = "0x180E25040")]
    private static Color SaturateColor(Color color, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600093E token=0x600093E RVA=0xE25040");
    }

    [Token(Token = "0x600093F")]
    [Address(RVA = "0xE250B0", Offset = "0xE23AB0", VA = "0x180E250B0")]
    private static Color ContrastColor(Color color, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600093F token=0x600093F RVA=0xE250B0");
    }

    [Token(Token = "0x6000940")]
    [Address(RVA = "0xE25110", Offset = "0xE23B10", VA = "0x180E25110")]
    private static Color ContrastColor(float light, Color color, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000940 token=0x6000940 RVA=0xE25110");
    }

    [Token(Token = "0x6000941")]
    [Address(RVA = "0x4AEE160", Offset = "0x4AECB60", VA = "0x184AEE160")]
    static StaticSky()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000941 token=0x6000941 RVA=0x4AEE160");
    }
}

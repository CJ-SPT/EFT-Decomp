// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000D98")]
[AddComponentMenu(null)]
public class HBAO_Core : MonoBehaviour
{
    [Token(Token = "0x2000D99")]
    public enum Preset
    {
        [Token(Token = "0x4005285")]
        FastestPerformance,

        [Token(Token = "0x4005286")]
        FastPerformance,

        [Token(Token = "0x4005287")]
        Normal,

        [Token(Token = "0x4005288")]
        HighQuality,

        [Token(Token = "0x4005289")]
        HighestQuality,

        [Token(Token = "0x400528A")]
        ColoredHighestQuality,

        [Token(Token = "0x400528B")]
        Custom,
    }

    [Token(Token = "0x2000D9A")]
    public enum IntegrationStage
    {
        [Token(Token = "0x400528D")]
        BeforeImageEffectsOpaque,

        [Token(Token = "0x400528E")]
        AfterLighting,

        [Token(Token = "0x400528F")]
        BeforeReflections,
    }

    [Token(Token = "0x2000D9B")]
    public enum Quality
    {
        [Token(Token = "0x4005291")]
        Lowest,

        [Token(Token = "0x4005292")]
        Low,

        [Token(Token = "0x4005293")]
        Medium,

        [Token(Token = "0x4005294")]
        High,

        [Token(Token = "0x4005295")]
        Highest,
    }

    [Token(Token = "0x2000D9C")]
    public enum Resolution
    {
        [Token(Token = "0x4005297")]
        Full,

        [Token(Token = "0x4005298")]
        Half,

        [Token(Token = "0x4005299")]
        Quarter,
    }

    [Token(Token = "0x2000D9D")]
    public enum Deinterleaving
    {
        [Token(Token = "0x400529B")]
        Disabled,

        [Token(Token = "0x400529C")]
        _2x,

        [Token(Token = "0x400529D")]
        _4x,
    }

    [Token(Token = "0x2000D9E")]
    public enum DisplayMode
    {
        [Token(Token = "0x400529F")]
        Normal,

        [Token(Token = "0x40052A0")]
        AOOnly,

        [Token(Token = "0x40052A1")]
        ColorBleedingOnly,

        [Token(Token = "0x40052A2")]
        SplitWithoutAOAndWithAO,

        [Token(Token = "0x40052A3")]
        SplitWithAOAndAOOnly,

        [Token(Token = "0x40052A4")]
        SplitWithoutAOAndAOOnly,
    }

    [Token(Token = "0x2000D9F")]
    public enum Blur
    {
        [Token(Token = "0x40052A6")]
        None,

        [Token(Token = "0x40052A7")]
        Narrow,

        [Token(Token = "0x40052A8")]
        Medium,

        [Token(Token = "0x40052A9")]
        Wide,

        [Token(Token = "0x40052AA")]
        ExtraWide,
    }

    [Token(Token = "0x2000DA0")]
    public enum NoiseType
    {
        [Token(Token = "0x40052AC")]
        Random,

        [Token(Token = "0x40052AD")]
        Dither,
    }

    [Token(Token = "0x2000DA1")]
    public enum PerPixelNormals
    {
        [Token(Token = "0x40052AF")]
        GBuffer,

        [Token(Token = "0x40052B0")]
        Camera,

        [Token(Token = "0x40052B1")]
        Reconstruct,
    }

    [Serializable]
    [Token(Token = "0x2000DA2")]
    public struct Presets
    {
        [Token(Token = "0x40052B2")]
        [FieldOffset(Offset = "0x0")]
        public Preset preset;

        [Token(Token = "0x17000E07")]
        public static Presets defaultPresets
        {
            [Token(Token = "0x6005D4F")]
            [Address(RVA = "0x90B070", Offset = "0x909A70", VA = "0x18090B070")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D4F token=0x6005D4F RVA=0x90B070"); }
        }
    }

    [Serializable]
    [Token(Token = "0x2000DA3")]
    public struct GeneralSettings
    {
        [Token(Token = "0x40052B3")]
        [FieldOffset(Offset = "0x0")]
        [Tooltip("The stage the AO is integrated into the rendering pipeline.")]
        [Space(6f)]
        public IntegrationStage integrationStage;

        [Token(Token = "0x40052B4")]
        [FieldOffset(Offset = "0x4")]
        [Tooltip("The quality of the AO.")]
        [Space(10f)]
        public Quality quality;

        [Token(Token = "0x40052B5")]
        [FieldOffset(Offset = "0x8")]
        [Tooltip("The deinterleaving factor.")]
        public Deinterleaving deinterleaving;

        [Token(Token = "0x40052B6")]
        [FieldOffset(Offset = "0xC")]
        [Tooltip("The resolution at which the AO is calculated.")]
        public Resolution resolution;

        [Token(Token = "0x40052B7")]
        [FieldOffset(Offset = "0x10")]
        [Tooltip("The type of noise to use.")]
        [Space(10f)]
        public NoiseType noiseType;

        [Token(Token = "0x40052B8")]
        [FieldOffset(Offset = "0x14")]
        [Tooltip("The way the AO is displayed on screen.")]
        [Space(10f)]
        public DisplayMode displayMode;

        [Token(Token = "0x17000E08")]
        public static GeneralSettings defaultSettings
        {
            [Token(Token = "0x6005D50")]
            [Address(RVA = "0x1FB2A70", Offset = "0x1FB1470", VA = "0x181FB2A70")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D50 token=0x6005D50 RVA=0x1FB2A70"); }
        }
    }

    [Serializable]
    [Token(Token = "0x2000DA4")]
    public struct AOSettings
    {
        [Token(Token = "0x40052B9")]
        [FieldOffset(Offset = "0x0")]
        [Tooltip("AO radius: this is the distance outside which occluders are ignored.")]
        [Space(6f)]
        [Range(0f, 2f)]
        public float radius;

        [Token(Token = "0x40052BA")]
        [FieldOffset(Offset = "0x4")]
        [Tooltip("Maximum radius in pixels: this prevents the radius to grow too much with close-up object and impact on performances.")]
        [Range(64f, 512f)]
        public float maxRadiusPixels;

        [Token(Token = "0x40052BB")]
        [FieldOffset(Offset = "0x8")]
        [Tooltip(
            "For low-tessellated geometry, occlusion variations tend to appear at creases and ridges, which betray the underlying tessellation. To remove these artifacts, we use an angle bias parameter which restricts the hemisphere."
        )]
        [Range(0f, 0.5f)]
        public float bias;

        [Token(Token = "0x40052BC")]
        [FieldOffset(Offset = "0xC")]
        [Tooltip("This value allows to scale up the ambient occlusion values.")]
        [Range(0f, 10f)]
        public float intensity;

        [Token(Token = "0x40052BD")]
        [FieldOffset(Offset = "0x10")]
        [Tooltip("Enable/disable MultiBounce approximation.")]
        public bool useMultiBounce;

        [Token(Token = "0x40052BE")]
        [FieldOffset(Offset = "0x14")]
        [Tooltip("MultiBounce approximation influence.")]
        [Range(0f, 1f)]
        public float multiBounceInfluence;

        [Token(Token = "0x40052BF")]
        [FieldOffset(Offset = "0x18")]
        [Tooltip("The amount of AO offscreen samples are contributing.")]
        [Range(0f, 1f)]
        public float offscreenSamplesContribution;

        [Token(Token = "0x40052C0")]
        [FieldOffset(Offset = "0x1C")]
        [Tooltip("The max distance to display AO.")]
        [Space(10f)]
        public float maxDistance;

        [Token(Token = "0x40052C1")]
        [FieldOffset(Offset = "0x20")]
        [Tooltip("The distance before max distance at which AO start to decrease.")]
        public float distanceFalloff;

        [Token(Token = "0x40052C2")]
        [FieldOffset(Offset = "0x24")]
        [Tooltip("The type of per pixel normals to use.")]
        [Space(10f)]
        public PerPixelNormals perPixelNormals;

        [Token(Token = "0x40052C3")]
        [FieldOffset(Offset = "0x28")]
        [Tooltip("This setting allow you to set the base color if the AO, the alpha channel value is unused.")]
        [Space(10f)]
        public Color baseColor;

        [Token(Token = "0x17000E09")]
        public static AOSettings defaultSettings
        {
            [Token(Token = "0x6005D51")]
            [Address(RVA = "0x1FB2A90", Offset = "0x1FB1490", VA = "0x181FB2A90")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D51 token=0x6005D51 RVA=0x1FB2A90"); }
        }
    }

    [Serializable]
    [Token(Token = "0x2000DA5")]
    public struct ColorBleedingSettings
    {
        [Token(Token = "0x40052C4")]
        [FieldOffset(Offset = "0x0")]
        [Space(6f)]
        public bool enabled;

        [Token(Token = "0x40052C5")]
        [FieldOffset(Offset = "0x4")]
        [Tooltip("This value allows to control the saturation of the color bleeding.")]
        [Space(10f)]
        [Range(0f, 4f)]
        public float saturation;

        [Token(Token = "0x40052C6")]
        [FieldOffset(Offset = "0x8")]
        [Tooltip("This value allows to scale the contribution of the color bleeding samples.")]
        [Range(0f, 32f)]
        public float albedoMultiplier;

        [Token(Token = "0x40052C7")]
        [FieldOffset(Offset = "0xC")]
        [Tooltip("Use masking on emissive pixels")]
        [Range(0f, 1f)]
        public float brightnessMask;

        [Token(Token = "0x40052C8")]
        [FieldOffset(Offset = "0x10")]
        [Tooltip("Brightness level where masking starts/ends")]
        [HBAO_MinMaxSlider(0f, 8f)]
        public Vector2 brightnessMaskRange;

        [Token(Token = "0x17000E0A")]
        public static ColorBleedingSettings defaultSettings
        {
            [Token(Token = "0x6005D52")]
            [Address(RVA = "0x1FB2AE0", Offset = "0x1FB14E0", VA = "0x181FB2AE0")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D52 token=0x6005D52 RVA=0x1FB2AE0"); }
        }
    }

    [Serializable]
    [Token(Token = "0x2000DA6")]
    public struct BlurSettings
    {
        [Token(Token = "0x40052C9")]
        [FieldOffset(Offset = "0x0")]
        [Tooltip("The type of blur to use.")]
        [Space(6f)]
        public Blur amount;

        [Token(Token = "0x40052CA")]
        [FieldOffset(Offset = "0x4")]
        [Tooltip(
            "This parameter controls the depth-dependent weight of the bilateral filter, to avoid bleeding across edges. A zero sharpness is a pure Gaussian blur. Increasing the blur sharpness removes bleeding by using lower weights for samples with large depth delta from the current pixel."
        )]
        [Space(10f)]
        [Range(0f, 16f)]
        public float sharpness;

        [Token(Token = "0x40052CB")]
        [FieldOffset(Offset = "0x8")]
        [Tooltip("Is the blur downsampled.")]
        public bool downsample;

        [Token(Token = "0x17000E0B")]
        public static BlurSettings defaultSettings
        {
            [Token(Token = "0x6005D53")]
            [Address(RVA = "0x1FB2B20", Offset = "0x1FB1520", VA = "0x181FB2B20")]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D53 token=0x6005D53 RVA=0x1FB2B20"); }
        }
    }

    [Token(Token = "0x2000DA7")]
    [AttributeUsage(AttributeTargets.Field)]
    public class SettingsGroup : Attribute
    {
        [Token(Token = "0x6005D54")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public SettingsGroup()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D54 token=0x6005D54 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000DA8")]
    private static class MersenneTwister
    {
        [Token(Token = "0x40052CC")]
        [FieldOffset(Offset = "0x0")]
        public static float[] Numbers;

        [Token(Token = "0x6005D55")]
        [Address(RVA = "0x1FB2B40", Offset = "0x1FB1540", VA = "0x181FB2B40")]
        static MersenneTwister()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D55 token=0x6005D55 RVA=0x1FB2B40");
        }
    }

    [Token(Token = "0x2000DA9")]
    protected static class Pass
    {
        [Token(Token = "0x40052CD")]
        public const int AO_LowestQuality = 0;

        [Token(Token = "0x40052CE")]
        public const int AO_LowQuality = 1;

        [Token(Token = "0x40052CF")]
        public const int AO_MediumQuality = 2;

        [Token(Token = "0x40052D0")]
        public const int AO_HighQuality = 3;

        [Token(Token = "0x40052D1")]
        public const int AO_HighestQuality = 4;

        [Token(Token = "0x40052D2")]
        public const int AO_Deinterleaved_LowestQuality = 5;

        [Token(Token = "0x40052D3")]
        public const int AO_Deinterleaved_LowQuality = 6;

        [Token(Token = "0x40052D4")]
        public const int AO_Deinterleaved_MediumQuality = 7;

        [Token(Token = "0x40052D5")]
        public const int AO_Deinterleaved_HighQuality = 8;

        [Token(Token = "0x40052D6")]
        public const int AO_Deinterleaved_HighestQuality = 9;

        [Token(Token = "0x40052D7")]
        public const int Depth_Deinterleaving_2x2 = 10;

        [Token(Token = "0x40052D8")]
        public const int Depth_Deinterleaving_4x4 = 11;

        [Token(Token = "0x40052D9")]
        public const int Normals_Deinterleaving_2x2 = 12;

        [Token(Token = "0x40052DA")]
        public const int Normals_Deinterleaving_4x4 = 13;

        [Token(Token = "0x40052DB")]
        public const int Atlas = 14;

        [Token(Token = "0x40052DC")]
        public const int Reinterleaving_2x2 = 15;

        [Token(Token = "0x40052DD")]
        public const int Reinterleaving_4x4 = 16;

        [Token(Token = "0x40052DE")]
        public const int Blur_X_Narrow = 17;

        [Token(Token = "0x40052DF")]
        public const int Blur_X_Medium = 18;

        [Token(Token = "0x40052E0")]
        public const int Blur_X_Wide = 19;

        [Token(Token = "0x40052E1")]
        public const int Blur_X_ExtraWide = 20;

        [Token(Token = "0x40052E2")]
        public const int Blur_Y_Narrow = 21;

        [Token(Token = "0x40052E3")]
        public const int Blur_Y_Medium = 22;

        [Token(Token = "0x40052E4")]
        public const int Blur_Y_Wide = 23;

        [Token(Token = "0x40052E5")]
        public const int Blur_Y_ExtraWide = 24;

        [Token(Token = "0x40052E6")]
        public const int Composite = 25;

        [Token(Token = "0x40052E7")]
        public const int Composite_MultiBounce = 26;

        [Token(Token = "0x40052E8")]
        public const int Debug_AO_Only = 27;

        [Token(Token = "0x40052E9")]
        public const int Debug_AO_Only_MultiBounce = 28;

        [Token(Token = "0x40052EA")]
        public const int Debug_ColorBleeding_Only = 29;

        [Token(Token = "0x40052EB")]
        public const int Debug_Split_WithoutAO_WithAO = 30;

        [Token(Token = "0x40052EC")]
        public const int Debug_Split_WithoutAO_WithAO_MultiBounce = 31;

        [Token(Token = "0x40052ED")]
        public const int Debug_Split_WithAO_AOOnly = 32;

        [Token(Token = "0x40052EE")]
        public const int Debug_Split_WithAO_AOOnly_MultiBounce = 33;

        [Token(Token = "0x40052EF")]
        public const int Debug_Split_WithoutAO_AOOnly = 34;

        [Token(Token = "0x40052F0")]
        public const int Debug_Split_WithoutAO_AOOnly_MultiBounce = 35;

        [Token(Token = "0x40052F1")]
        public const int Combine_Deffered = 36;

        [Token(Token = "0x40052F2")]
        public const int Combine_Deffered_Multiplicative = 37;

        [Token(Token = "0x40052F3")]
        public const int Combine_Integrated = 38;

        [Token(Token = "0x40052F4")]
        public const int Combine_Integrated_MultiBounce = 39;

        [Token(Token = "0x40052F5")]
        public const int Combine_Integrated_Multiplicative = 40;

        [Token(Token = "0x40052F6")]
        public const int Combine_Integrated_Multiplicative_MultiBounce = 41;

        [Token(Token = "0x40052F7")]
        public const int Combine_ColorBleeding = 42;

        [Token(Token = "0x40052F8")]
        public const int Debug_Split_Additive = 43;

        [Token(Token = "0x40052F9")]
        public const int Debug_Split_Additive_MultiBounce = 44;

        [Token(Token = "0x40052FA")]
        public const int Debug_Split_Multiplicative = 45;

        [Token(Token = "0x40052FB")]
        public const int Debug_Split_Multiplicative_MultiBounce = 46;
    }

    [Token(Token = "0x2000DAA")]
    protected class RenderTarget
    {
        [Token(Token = "0x40052FC")]
        [FieldOffset(Offset = "0x10")]
        public bool orthographic;

        [Token(Token = "0x40052FD")]
        [FieldOffset(Offset = "0x14")]
        public RenderingPath renderingPath;

        [Token(Token = "0x40052FE")]
        [FieldOffset(Offset = "0x18")]
        public bool hdr;

        [Token(Token = "0x40052FF")]
        [FieldOffset(Offset = "0x1C")]
        public int width;

        [Token(Token = "0x4005300")]
        [FieldOffset(Offset = "0x20")]
        public int height;

        [Token(Token = "0x4005301")]
        [FieldOffset(Offset = "0x24")]
        public int fullWidth;

        [Token(Token = "0x4005302")]
        [FieldOffset(Offset = "0x28")]
        public int fullHeight;

        [Token(Token = "0x4005303")]
        [FieldOffset(Offset = "0x2C")]
        public int layerWidth;

        [Token(Token = "0x4005304")]
        [FieldOffset(Offset = "0x30")]
        public int layerHeight;

        [Token(Token = "0x4005305")]
        [FieldOffset(Offset = "0x34")]
        public int downsamplingFactor;

        [Token(Token = "0x4005306")]
        [FieldOffset(Offset = "0x38")]
        public int deinterleavingFactor;

        [Token(Token = "0x4005307")]
        [FieldOffset(Offset = "0x3C")]
        public int blurDownsamplingFactor;

        [Token(Token = "0x6005D56")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public RenderTarget()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D56 token=0x6005D56 RVA=0x6C2000");
        }
    }

    [Token(Token = "0x2000DAB")]
    protected static class ShaderProperties
    {
        [Token(Token = "0x4005308")]
        [FieldOffset(Offset = "0x0")]
        public static int mainTex;

        [Token(Token = "0x4005309")]
        [FieldOffset(Offset = "0x4")]
        public static int hbaoTex;

        [Token(Token = "0x400530A")]
        [FieldOffset(Offset = "0x8")]
        public static int noiseTex;

        [Token(Token = "0x400530B")]
        [FieldOffset(Offset = "0xC")]
        public static int rt0Tex;

        [Token(Token = "0x400530C")]
        [FieldOffset(Offset = "0x10")]
        public static int rt3Tex;

        [Token(Token = "0x400530D")]
        [FieldOffset(Offset = "0x14")]
        public static int depthTex;

        [Token(Token = "0x400530E")]
        [FieldOffset(Offset = "0x18")]
        public static int normalsTex;

        [Token(Token = "0x400530F")]
        [FieldOffset(Offset = "0x20")]
        public static int[] mrtDepthTex;

        [Token(Token = "0x4005310")]
        [FieldOffset(Offset = "0x28")]
        public static int[] mrtNrmTex;

        [Token(Token = "0x4005311")]
        [FieldOffset(Offset = "0x30")]
        public static int[] mrtHBAOTex;

        [Token(Token = "0x4005312")]
        [FieldOffset(Offset = "0x38")]
        public static int[] deinterleavingOffset;

        [Token(Token = "0x4005313")]
        [FieldOffset(Offset = "0x40")]
        public static int layerOffset;

        [Token(Token = "0x4005314")]
        [FieldOffset(Offset = "0x44")]
        public static int jitter;

        [Token(Token = "0x4005315")]
        [FieldOffset(Offset = "0x48")]
        public static int uvToView;

        [Token(Token = "0x4005316")]
        [FieldOffset(Offset = "0x4C")]
        public static int worldToCameraMatrix;

        [Token(Token = "0x4005317")]
        [FieldOffset(Offset = "0x50")]
        public static int fullResTexelSize;

        [Token(Token = "0x4005318")]
        [FieldOffset(Offset = "0x54")]
        public static int layerResTexelSize;

        [Token(Token = "0x4005319")]
        [FieldOffset(Offset = "0x58")]
        public static int targetScale;

        [Token(Token = "0x400531A")]
        [FieldOffset(Offset = "0x5C")]
        public static int noiseTexSize;

        [Token(Token = "0x400531B")]
        [FieldOffset(Offset = "0x60")]
        public static int radius;

        [Token(Token = "0x400531C")]
        [FieldOffset(Offset = "0x64")]
        public static int maxRadiusPixels;

        [Token(Token = "0x400531D")]
        [FieldOffset(Offset = "0x68")]
        public static int negInvRadius2;

        [Token(Token = "0x400531E")]
        [FieldOffset(Offset = "0x6C")]
        public static int angleBias;

        [Token(Token = "0x400531F")]
        [FieldOffset(Offset = "0x70")]
        public static int aoMultiplier;

        [Token(Token = "0x4005320")]
        [FieldOffset(Offset = "0x74")]
        public static int intensity;

        [Token(Token = "0x4005321")]
        [FieldOffset(Offset = "0x78")]
        public static int multiBounceInfluence;

        [Token(Token = "0x4005322")]
        [FieldOffset(Offset = "0x7C")]
        public static int offscreenSamplesContrib;

        [Token(Token = "0x4005323")]
        [FieldOffset(Offset = "0x80")]
        public static int maxDistance;

        [Token(Token = "0x4005324")]
        [FieldOffset(Offset = "0x84")]
        public static int distanceFalloff;

        [Token(Token = "0x4005325")]
        [FieldOffset(Offset = "0x88")]
        public static int baseColor;

        [Token(Token = "0x4005326")]
        [FieldOffset(Offset = "0x8C")]
        public static int colorBleedSaturation;

        [Token(Token = "0x4005327")]
        [FieldOffset(Offset = "0x90")]
        public static int albedoMultiplier;

        [Token(Token = "0x4005328")]
        [FieldOffset(Offset = "0x94")]
        public static int colorBleedBrightnessMask;

        [Token(Token = "0x4005329")]
        [FieldOffset(Offset = "0x98")]
        public static int colorBleedBrightnessMaskRange;

        [Token(Token = "0x400532A")]
        [FieldOffset(Offset = "0x9C")]
        public static int blurSharpness;

        [Token(Token = "0x6005D57")]
        [Address(RVA = "0x1FB2C50", Offset = "0x1FB1650", VA = "0x181FB2C50")]
        static ShaderProperties()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D57 token=0x6005D57 RVA=0x1FB2C50");
        }
    }

    [Token(Token = "0x4005272")]
    [FieldOffset(Offset = "0x20")]
    public Texture2D noiseTex;

    [Token(Token = "0x4005273")]
    [FieldOffset(Offset = "0x28")]
    public Mesh quadMesh;

    [Token(Token = "0x4005274")]
    [FieldOffset(Offset = "0x30")]
    public Shader hbaoShader;

    [Token(Token = "0x4005275")]
    [FieldOffset(Offset = "0x38")]
    [SerializeField]
    [SettingsGroup]
    private Presets m_Presets;

    [Token(Token = "0x4005276")]
    [FieldOffset(Offset = "0x3C")]
    [SerializeField]
    [SettingsGroup]
    private GeneralSettings m_GeneralSettings;

    [Token(Token = "0x4005277")]
    [FieldOffset(Offset = "0x54")]
    [SerializeField]
    [SettingsGroup]
    private AOSettings m_AOSettings;

    [Token(Token = "0x4005278")]
    [FieldOffset(Offset = "0x8C")]
    [SerializeField]
    [SettingsGroup]
    private ColorBleedingSettings m_ColorBleedingSettings;

    [Token(Token = "0x4005279")]
    [FieldOffset(Offset = "0xA4")]
    [SerializeField]
    [SettingsGroup]
    private BlurSettings m_BlurSettings;

    [Token(Token = "0x400527A")]
    [FieldOffset(Offset = "0xB0")]
    protected Material _hbaoMaterial;

    [Token(Token = "0x400527B")]
    [FieldOffset(Offset = "0xB8")]
    protected Camera _hbaoCamera;

    [Token(Token = "0x400527C")]
    [FieldOffset(Offset = "0xC0")]
    protected RenderTarget _renderTarget;

    [Token(Token = "0x400527D")]
    protected const int NUM_MRTS = 4;

    [Token(Token = "0x400527E")]
    [FieldOffset(Offset = "0xC8")]
    protected Vector4[] _jitter;

    [Token(Token = "0x400527F")]
    [FieldOffset(Offset = "0xD0")]
    private Quality _quality;

    [Token(Token = "0x4005280")]
    [FieldOffset(Offset = "0xD4")]
    private NoiseType _noiseType;

    [Token(Token = "0x4005281")]
    [FieldOffset(Offset = "0xD8")]
    private string[] _hbaoShaderKeywords;

    [Token(Token = "0x4005282")]
    [FieldOffset(Offset = "0xE0")]
    private int[] _numSampleDirections;

    [Token(Token = "0x4005283")]
    [FieldOffset(Offset = "0xE8")]
    private int supportedRenderTargetCount;

    [Token(Token = "0x17000E02")]
    public Presets presets
    {
        [Token(Token = "0x6005D33")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D33 token=0x6005D33 RVA=0x871A70"); }
        [Token(Token = "0x6005D34")]
        [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D34 token=0x6005D34 RVA=0x7C4DB0"); }
    }

    [Token(Token = "0x17000E03")]
    public GeneralSettings generalSettings
    {
        [Token(Token = "0x6005D35")]
        [Address(RVA = "0x1FAF710", Offset = "0x1FAE110", VA = "0x181FAF710")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D35 token=0x6005D35 RVA=0x1FAF710"); }
        [Token(Token = "0x6005D36")]
        [Address(RVA = "0x1FAF730", Offset = "0x1FAE130", VA = "0x181FAF730")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D36 token=0x6005D36 RVA=0x1FAF730"); }
    }

    [Token(Token = "0x17000E04")]
    public AOSettings aoSettings
    {
        [Token(Token = "0x6005D37")]
        [Address(RVA = "0x1FAF750", Offset = "0x1FAE150", VA = "0x181FAF750")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D37 token=0x6005D37 RVA=0x1FAF750"); }
        [Token(Token = "0x6005D38")]
        [Address(RVA = "0x1FAF780", Offset = "0x1FAE180", VA = "0x181FAF780")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D38 token=0x6005D38 RVA=0x1FAF780"); }
    }

    [Token(Token = "0x17000E05")]
    public ColorBleedingSettings colorBleedingSettings
    {
        [Token(Token = "0x6005D39")]
        [Address(RVA = "0x1FAF7B0", Offset = "0x1FAE1B0", VA = "0x181FAF7B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D39 token=0x6005D39 RVA=0x1FAF7B0"); }
        [Token(Token = "0x6005D3A")]
        [Address(RVA = "0x1FAF7D0", Offset = "0x1FAE1D0", VA = "0x181FAF7D0")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D3A token=0x6005D3A RVA=0x1FAF7D0"); }
    }

    [Token(Token = "0x17000E06")]
    public BlurSettings blurSettings
    {
        [Token(Token = "0x6005D3B")]
        [Address(RVA = "0x1FAF7F0", Offset = "0x1FAE1F0", VA = "0x181FAF7F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D3B token=0x6005D3B RVA=0x1FAF7F0"); }
        [Token(Token = "0x6005D3C")]
        [Address(RVA = "0x1FAF810", Offset = "0x1FAE210", VA = "0x181FAF810")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D3C token=0x6005D3C RVA=0x1FAF810"); }
    }

    [Token(Token = "0x6005D3D")]
    [Address(RVA = "0x1FAF830", Offset = "0x1FAE230", VA = "0x181FAF830", Slot = "4")]
    protected virtual void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D3D token=0x6005D3D RVA=0x1FAF830");
    }

    [Token(Token = "0x6005D3E")]
    [Address(RVA = "0x1FAF890", Offset = "0x1FAE290", VA = "0x181FAF890", Slot = "5")]
    protected virtual void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D3E token=0x6005D3E RVA=0x1FAF890");
    }

    [Token(Token = "0x6005D3F")]
    [Address(RVA = "0x1FAFB40", Offset = "0x1FAE540", VA = "0x181FAFB40", Slot = "6")]
    protected virtual void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D3F token=0x6005D3F RVA=0x1FAFB40");
    }

    [Token(Token = "0x6005D40")]
    [Address(RVA = "0x1FAFF20", Offset = "0x1FAE920", VA = "0x181FAFF20")]
    private void CreateMaterial()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D40 token=0x6005D40 RVA=0x1FAFF20");
    }

    [Token(Token = "0x6005D41")]
    [Address(RVA = "0x1FB0510", Offset = "0x1FAEF10", VA = "0x181FB0510", Slot = "7")]
    protected virtual void UpdateShaderProperties()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D41 token=0x6005D41 RVA=0x1FB0510");
    }

    [Token(Token = "0x6005D42")]
    [Address(RVA = "0x1FB19B0", Offset = "0x1FB03B0", VA = "0x181FB19B0")]
    protected void UpdateShaderKeywords()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D42 token=0x6005D42 RVA=0x1FB19B0");
    }

    [Token(Token = "0x6005D43")]
    [Address(RVA = "0x1FB1C00", Offset = "0x1FB0600", VA = "0x181FB1C00", Slot = "8")]
    protected virtual void CheckParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D43 token=0x6005D43 RVA=0x1FB1C00");
    }

    [Token(Token = "0x6005D44")]
    [Address(RVA = "0x1FB1C50", Offset = "0x1FB0650", VA = "0x181FB1C50")]
    protected bool IsDeferredShading()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D44 token=0x6005D44 RVA=0x1FB1C50");
    }

    [Token(Token = "0x6005D45")]
    [Address(RVA = "0x1FB1D00", Offset = "0x1FB0700", VA = "0x181FB1D00")]
    protected bool IsDeferredShadingOrLighting()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D45 token=0x6005D45 RVA=0x1FB1D00");
    }

    [Token(Token = "0x6005D46")]
    [Address(RVA = "0x1FB1DF0", Offset = "0x1FB07F0", VA = "0x181FB1DF0")]
    protected int GetDeinterleavingFactor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D46 token=0x6005D46 RVA=0x1FB1DF0");
    }

    [Token(Token = "0x6005D47")]
    [Address(RVA = "0x1FB1E30", Offset = "0x1FB0830", VA = "0x181FB1E30")]
    protected int GetAoPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D47 token=0x6005D47 RVA=0x1FB1E30");
    }

    [Token(Token = "0x6005D48")]
    [Address(RVA = "0x1FB1E90", Offset = "0x1FB0890", VA = "0x181FB1E90")]
    protected int GetAoDeinterleavedPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D48 token=0x6005D48 RVA=0x1FB1E90");
    }

    [Token(Token = "0x6005D49")]
    [Address(RVA = "0x1FB1EF0", Offset = "0x1FB08F0", VA = "0x181FB1EF0")]
    protected int GetBlurXPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D49 token=0x6005D49 RVA=0x1FB1EF0");
    }

    [Token(Token = "0x6005D4A")]
    [Address(RVA = "0x1FB1F40", Offset = "0x1FB0940", VA = "0x181FB1F40")]
    protected int GetBlurYPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D4A token=0x6005D4A RVA=0x1FB1F40");
    }

    [Token(Token = "0x6005D4B")]
    [Address(RVA = "0x1FB1F90", Offset = "0x1FB0990", VA = "0x181FB1F90")]
    protected int GetFinalPass()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D4B token=0x6005D4B RVA=0x1FB1F90");
    }

    [Token(Token = "0x6005D4C")]
    [Address(RVA = "0x1FB2070", Offset = "0x1FB0A70", VA = "0x181FB2070")]
    private void CreateRandomTexture(int size)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D4C token=0x6005D4C RVA=0x1FB2070");
    }

    [Token(Token = "0x6005D4D")]
    [Address(RVA = "0x1FB2590", Offset = "0x1FB0F90", VA = "0x181FB2590")]
    public void ApplyPreset(Preset preset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D4D token=0x6005D4D RVA=0x1FB2590");
    }

    [Token(Token = "0x6005D4E")]
    [Address(RVA = "0x1FB2790", Offset = "0x1FB1190", VA = "0x181FB2790")]
    public HBAO_Core()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005D4E token=0x6005D4E RVA=0x1FB2790");
    }
}

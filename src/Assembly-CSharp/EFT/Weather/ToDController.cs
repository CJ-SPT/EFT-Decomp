// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Unity.Jobs;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT.Weather;

[Serializable]
[Token(Token = "0x200275D")]
public class ToDController : IToDController
{
    [Token(Token = "0x200275E")]
    public struct SphericalHarmonicsContainer
    {
        [Token(Token = "0x400DCA6")]
        [FieldOffset(Offset = "0x0")]
        public SphericalHarmonicsL2 FullSH;

        [Token(Token = "0x400DCA7")]
        [FieldOffset(Offset = "0x6C")]
        public SphericalHarmonicsL2 SHWithoutTop;
    }

    [Token(Token = "0x200275F")]
    private struct ComputeSphericalHarmonicsContainerJob : IJob
    {
        [Token(Token = "0x400DCA8")]
        [FieldOffset(Offset = "0x0")]
        public float t;

        [Token(Token = "0x400DCA9")]
        [FieldOffset(Offset = "0x4")]
        public float t01;

        [Token(Token = "0x400DCAA")]
        [FieldOffset(Offset = "0x8")]
        public Color LightColor;

        [Token(Token = "0x400DCAB")]
        [FieldOffset(Offset = "0x18")]
        public Quaternion DomeRotation;

        [Token(Token = "0x400DCAC")]
        [FieldOffset(Offset = "0x28")]
        public float Cloudiness;

        [Token(Token = "0x600F602")]
        [Address(RVA = "0xE256A0", Offset = "0xE240A0", VA = "0x180E256A0", Slot = "4")]
        public void Execute()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F602 token=0x600F602 RVA=0xE256A0");
        }

        [Token(Token = "0x600F603")]
        [Address(RVA = "0xE25800", Offset = "0xE24200", VA = "0x180E25800")]
        public SphericalHarmonicsContainer CalculateSphericalHarmonics(float t, float t01)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F603 token=0x600F603 RVA=0xE25800");
        }
    }

    [Token(Token = "0x400DC80")]
    [FieldOffset(Offset = "0x10")]
    [Header("midnight(-1) sunrize/sunset(0) midday(1)")]
    public Vector2 RayleighMultiplierMinMax;

    [Token(Token = "0x400DC81")]
    [FieldOffset(Offset = "0x18")]
    public AnimationCurve RayleighMultiplier;

    [Token(Token = "0x400DC82")]
    [FieldOffset(Offset = "0x20")]
    public Vector2 MieMultiplierMinMax;

    [Token(Token = "0x400DC83")]
    [FieldOffset(Offset = "0x28")]
    public AnimationCurve MieMultiplier;

    [Token(Token = "0x400DC84")]
    [FieldOffset(Offset = "0x30")]
    [Header("1 - DirectionalityMult * Directionality")]
    public float DirectionalityMult;

    [Token(Token = "0x400DC85")]
    [FieldOffset(Offset = "0x38")]
    public AnimationCurve Directionality;

    [Token(Token = "0x400DC86")]
    [FieldOffset(Offset = "0x40")]
    public Vector2 BrightnessMinMax;

    [Token(Token = "0x400DC87")]
    [FieldOffset(Offset = "0x48")]
    public AnimationCurve Brightness;

    [Token(Token = "0x400DC88")]
    [FieldOffset(Offset = "0x50")]
    public float ScatteringBrightnessMultiplier;

    [Token(Token = "0x400DC89")]
    [FieldOffset(Offset = "0x58")]
    public AnimationCurve ScatteringBrightness;

    [Token(Token = "0x400DC8A")]
    [FieldOffset(Offset = "0x60")]
    public float BrightnessOvercast;

    [Token(Token = "0x400DC8B")]
    [FieldOffset(Offset = "0x64")]
    public Vector2 ContrastMinMax;

    [Token(Token = "0x400DC8C")]
    [FieldOffset(Offset = "0x70")]
    public AnimationCurve Contrast;

    [Token(Token = "0x400DC8D")]
    [FieldOffset(Offset = "0x78")]
    [Space(16f)]
    [MinMaxVec2(0f, 1f, -1f)]
    public Vector2 MoonLightMinMax;

    [Token(Token = "0x400DC8E")]
    [FieldOffset(Offset = "0x80")]
    [Space(16f)]
    public Gradient LightColor;

    [Token(Token = "0x400DC8F")]
    [FieldOffset(Offset = "0x88")]
    [Header("SHAmbient")]
    public AmbientLight AmbientLightScript;

    [Token(Token = "0x400DC90")]
    [FieldOffset(Offset = "0x90")]
    public AmbientHighlight AmbientHighlightScript;

    [Token(Token = "0x400DC91")]
    [FieldOffset(Offset = "0x98")]
    public bool HighlightWithoutTopHarmonics;

    [Token(Token = "0x400DC92")]
    [FieldOffset(Offset = "0xA0")]
    [Space(16f)]
    public AnimationCurve TopHarmonicIntensity;

    [Token(Token = "0x400DC93")]
    [FieldOffset(Offset = "0xA8")]
    public AnimationCurve HorizontHarmonicIntensity;

    [Token(Token = "0x400DC94")]
    [FieldOffset(Offset = "0xB0")]
    public AnimationCurve BounceHarmonicIntensity;

    [Token(Token = "0x400DC95")]
    [FieldOffset(Offset = "0xB8")]
    public AnimationCurve ForwarHarmonicIntensity;

    [Token(Token = "0x400DC96")]
    [FieldOffset(Offset = "0xC0")]
    [Space(16f)]
    public Gradient ForwarHarmonicMultiplyer;

    [Token(Token = "0x400DC97")]
    [FieldOffset(Offset = "0xC8")]
    public Gradient BackwardHarmonicMultiplyer;

    [Token(Token = "0x400DC98")]
    [FieldOffset(Offset = "0xD0")]
    [Space(16f)]
    public Gradient AddTopAmbient;

    [Token(Token = "0x400DC99")]
    [FieldOffset(Offset = "0xD8")]
    public Gradient AddAmbient;

    [Token(Token = "0x400DC9A")]
    [FieldOffset(Offset = "0xE0")]
    [Space(16f)]
    public AnimationCurve AmbientBrightness;

    [Token(Token = "0x400DC9B")]
    [FieldOffset(Offset = "0xE8")]
    public AnimationCurve AmbientSaturation;

    [Token(Token = "0x400DC9C")]
    [FieldOffset(Offset = "0xF0")]
    public AnimationCurve AmbientContrast;

    [Token(Token = "0x400DC9D")]
    [FieldOffset(Offset = "0xF8")]
    public Color CloudnessLightColor;

    [Token(Token = "0x400DC9E")]
    [FieldOffset(Offset = "0x108")]
    [CompilerGenerated]
    private SphericalHarmonicsL2 SH__BackingField;

    [Token(Token = "0x400DC9F")]
    [FieldOffset(Offset = "0x174")]
    [CompilerGenerated]
    private Color TopHorizontSkyColor__BackingField;

    [Token(Token = "0x400DCA0")]
    [FieldOffset(Offset = "0x184")]
    [CompilerGenerated]
    private Color EnvironmentColor__BackingField;

    [Token(Token = "0x400DCA1")]
    [FieldOffset(Offset = "0x194")]
    [CompilerGenerated]
    private float HarmonicsDaylight__BackingField;

    [Token(Token = "0x400DCA2")]
    [FieldOffset(Offset = "0x198")]
    private readonly Vector3[] _dirs;

    [Token(Token = "0x400DCA3")]
    [FieldOffset(Offset = "0x1A0")]
    private readonly float[] _qualityUpdateIntervals;

    [Token(Token = "0x400DCA4")]
    [FieldOffset(Offset = "0x1A8")]
    private JobHandle _computeSphericalHarmonicsContainerJobHandle;

    [Token(Token = "0x400DCA5")]
    [FieldOffset(Offset = "0x0")]
    private static SphericalHarmonicsContainer _sphericalHarmonicsContainer;

    [Token(Token = "0x170023A9")]
    public SphericalHarmonicsL2 SH
    {
        [Token(Token = "0x600F5F2")]
        [Address(RVA = "0xE23EE0", Offset = "0xE228E0", VA = "0x180E23EE0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5F2 token=0x600F5F2 RVA=0xE23EE0"); }
        [Token(Token = "0x600F5F3")]
        [Address(RVA = "0xE23F40", Offset = "0xE22940", VA = "0x180E23F40")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5F3 token=0x600F5F3 RVA=0xE23F40"); }
    }

    [Token(Token = "0x170023AA")]
    public Color TopHorizontSkyColor
    {
        [Token(Token = "0x600F5F4")]
        [Address(RVA = "0xE23FA0", Offset = "0xE229A0", VA = "0x180E23FA0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5F4 token=0x600F5F4 RVA=0xE23FA0"); }
        [Token(Token = "0x600F5F5")]
        [Address(RVA = "0xE23FB0", Offset = "0xE229B0", VA = "0x180E23FB0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5F5 token=0x600F5F5 RVA=0xE23FB0"); }
    }

    [Token(Token = "0x170023AB")]
    public Color EnvironmentColor
    {
        [Token(Token = "0x600F5F6")]
        [Address(RVA = "0xE23FC0", Offset = "0xE229C0", VA = "0x180E23FC0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5F6 token=0x600F5F6 RVA=0xE23FC0"); }
        [Token(Token = "0x600F5F7")]
        [Address(RVA = "0xE23FD0", Offset = "0xE229D0", VA = "0x180E23FD0")]
        [CompilerGenerated]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5F7 token=0x600F5F7 RVA=0xE23FD0"); }
    }

    [Token(Token = "0x170023AC")]
    public float HarmonicsDaylight
    {
        [Token(Token = "0x600F5F8")]
        [Address(RVA = "0xE23FE0", Offset = "0xE229E0", VA = "0x180E23FE0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600F5F8 nativeRVA=0xE23FE0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HarmonicsDaylight__BackingField;
        }
        [Token(Token = "0x600F5F9")]
        [Address(RVA = "0xE23FF0", Offset = "0xE229F0", VA = "0x180E23FF0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600F5F9 nativeRVA=0xE23FF0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HarmonicsDaylight__BackingField = value;
        }
    }

    [Token(Token = "0x600F5FA")]
    [Address(RVA = "0xE24000", Offset = "0xE22A00", VA = "0x180E24000")]
    public void Update()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5FA token=0x600F5FA RVA=0xE24000");
    }

    [Token(Token = "0x600F5FB")]
    [Address(RVA = "0xE25010", Offset = "0xE23A10", VA = "0x180E25010")]
    private static Color LimitColor(Color color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5FB token=0x600F5FB RVA=0xE25010");
    }

    [Token(Token = "0x600F5FC")]
    [Address(RVA = "0xE25040", Offset = "0xE23A40", VA = "0x180E25040")]
    public static Color SaturateColor(Color color, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5FC token=0x600F5FC RVA=0xE25040");
    }

    [Token(Token = "0x600F5FD")]
    [Address(RVA = "0xE250B0", Offset = "0xE23AB0", VA = "0x180E250B0")]
    public static Color ContrastColor(Color color, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5FD token=0x600F5FD RVA=0xE250B0");
    }

    [Token(Token = "0x600F5FE")]
    [Address(RVA = "0xE25110", Offset = "0xE23B10", VA = "0x180E25110")]
    private static Color ContrastColor2(float light, Color color, float t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5FE token=0x600F5FE RVA=0xE25110");
    }

    [Token(Token = "0x600F5FF")]
    [Address(RVA = "0xE25160", Offset = "0xE23B60", VA = "0x180E25160", Slot = "4")]
    public void EnableAmbientLight(bool isEnabled)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F5FF token=0x600F5FF RVA=0xE25160");
    }

    [Token(Token = "0x600F600")]
    [Address(RVA = "0xE25190", Offset = "0xE23B90", VA = "0x180E25190", Slot = "5")]
    public void SetAmbientLightReflectionIntensity(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F600 token=0x600F600 RVA=0xE25190");
    }

    [Token(Token = "0x600F601")]
    [Address(RVA = "0xE251B0", Offset = "0xE23BB0", VA = "0x180E251B0")]
    public ToDController()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F601 token=0x600F601 RVA=0xE251B0");
    }
}

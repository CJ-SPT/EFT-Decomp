// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.PbrSkyStructure;

[Token(Token = "0x20001A8")]
internal sealed class SkyVolumeValues : IDisposable
{
    [Token(Token = "0x20001A9")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4000CC0")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<SkySettings>.Normalizer _003C0_003E__Normalize;

        [Token(Token = "0x4000CC1")]
        [FieldOffset(Offset = "0x8")]
        public static VolumeValue<Color>.Normalizer _003C1_003E__NormalizeColor;

        [Token(Token = "0x4000CC2")]
        [FieldOffset(Offset = "0x10")]
        public static VolumeValue<float>.Normalizer _003C2_003E__NormalizeIntensity;

        [Token(Token = "0x4000CC3")]
        [FieldOffset(Offset = "0x18")]
        public static VolumeValue<float>.Normalizer _003C3_003E__NormalizeShadowStrength;
    }

    [Token(Token = "0x4000CBB")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly VolumeValue<SkySettings> Value__BackingField;

    [Token(Token = "0x4000CBC")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly VolumeValue<Color> SunColor__BackingField;

    [Token(Token = "0x4000CBD")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly VolumeValue<Color> LightColor__BackingField;

    [Token(Token = "0x4000CBE")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly VolumeValue<float> SunIntensity__BackingField;

    [Token(Token = "0x4000CBF")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly VolumeValue<float> SunShadowStrength__BackingField;

    [Token(Token = "0x170004E9")]
    public VolumeValue<SkySettings> Value
    {
        [Token(Token = "0x6000B96")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000B96 nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Value__BackingField;
        }
    }

    [Token(Token = "0x170004EA")]
    public VolumeValue<Color> SunColor
    {
        [Token(Token = "0x6000B97")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000B97 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.SunColor__BackingField;
        }
    }

    [Token(Token = "0x170004EB")]
    public VolumeValue<Color> LightColor
    {
        [Token(Token = "0x6000B98")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000B98 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.LightColor__BackingField;
        }
    }

    [Token(Token = "0x170004EC")]
    public VolumeValue<float> SunIntensity
    {
        [Token(Token = "0x6000B99")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000B99 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.SunIntensity__BackingField;
        }
    }

    [Token(Token = "0x170004ED")]
    public VolumeValue<float> SunShadowStrength
    {
        [Token(Token = "0x6000B9A")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000B9A nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.SunShadowStrength__BackingField;
        }
    }

    [Token(Token = "0x6000B9B")]
    [Address(RVA = "0x4B12670", Offset = "0x4B11070", VA = "0x184B12670")]
    public SkyVolumeValues(SkySettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B9B token=0x6000B9B RVA=0x4B12670");
    }

    [Token(Token = "0x6000B9C")]
    [Address(RVA = "0x4B13290", Offset = "0x4B11C90", VA = "0x184B13290")]
    public Color ApplySunColor(Color source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B9C token=0x6000B9C RVA=0x4B13290");
    }

    [Token(Token = "0x6000B9D")]
    [Address(RVA = "0x4B133F0", Offset = "0x4B11DF0", VA = "0x184B133F0")]
    public Color ApplyLightColor(Color source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B9D token=0x6000B9D RVA=0x4B133F0");
    }

    [Token(Token = "0x6000B9E")]
    [Address(RVA = "0x4B13550", Offset = "0x4B11F50", VA = "0x184B13550")]
    public float ApplySunIntensity(float source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B9E token=0x6000B9E RVA=0x4B13550");
    }

    [Token(Token = "0x6000B9F")]
    [Address(RVA = "0x4B135D0", Offset = "0x4B11FD0", VA = "0x184B135D0")]
    public float ApplySunShadowStrength(float source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000B9F token=0x6000B9F RVA=0x4B135D0");
    }

    [Token(Token = "0x6000BA0")]
    [Address(RVA = "0x4B13650", Offset = "0x4B12050", VA = "0x184B13650", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BA0 token=0x6000BA0 RVA=0x4B13650");
    }

    [Token(Token = "0x6000BA1")]
    [Address(RVA = "0x4B137A0", Offset = "0x4B121A0", VA = "0x184B137A0")]
    private static Color Apply(VolumeValue<Color> value, Color source)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BA1 token=0x6000BA1 RVA=0x4B137A0");
    }

    [Token(Token = "0x6000BA2")]
    [Address(RVA = "0x4B138D0", Offset = "0x4B122D0", VA = "0x184B138D0")]
    private static void NormalizeColor(ref Color value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BA2 token=0x6000BA2 RVA=0x4B138D0");
    }

    [Token(Token = "0x6000BA3")]
    [Address(RVA = "0x4B13920", Offset = "0x4B12320", VA = "0x184B13920")]
    private static void NormalizeIntensity(ref float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BA3 token=0x6000BA3 RVA=0x4B13920");
    }

    [Token(Token = "0x6000BA4")]
    [Address(RVA = "0x4A1CF90", Offset = "0x4A1B990", VA = "0x184A1CF90")]
    private static void NormalizeShadowStrength(ref float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000BA4 token=0x6000BA4 RVA=0x4A1CF90");
    }
}

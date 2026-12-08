// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.GradingPostFxStructure;

[Token(Token = "0x200007E")]
public class GradingPostFx : IImageEffect
{
    [Token(Token = "0x200007F")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40003E4")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<GradingPostFxSettings>.Normalizer _003C0_003E__Normalize;

        [Token(Token = "0x40003E5")]
        [FieldOffset(Offset = "0x8")]
        public static VolumeValue<float>.Normalizer _003C1_003E__NormalizeDesaturation;
    }

    [Token(Token = "0x40003B4")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int Tex3Id;

    [Token(Token = "0x40003B5")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int AdaptiveSharpenId;

    [Token(Token = "0x40003B6")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int ClarityStrengthId;

    [Token(Token = "0x40003B7")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int BrightnessId;

    [Token(Token = "0x40003B8")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int SaturationId;

    [Token(Token = "0x40003B9")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int ColourfulnessId;

    [Token(Token = "0x40003BA")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int LumaSharpenStrengthId;

    [Token(Token = "0x40003BB")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int AdaptiveSharpenStrengthId;

    [Token(Token = "0x40003BC")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int DesaturateId;

    [Token(Token = "0x40003BD")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int ColorBlindTexId;

    [Token(Token = "0x40003BE")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int ColorBlindScaleId;

    [Token(Token = "0x40003BF")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int ColorBlindOffsetId;

    [Token(Token = "0x40003C0")]
    [FieldOffset(Offset = "0x30")]
    private static readonly int BlindAmountId;

    [Token(Token = "0x40003C1")]
    [FieldOffset(Offset = "0x34")]
    private static readonly int LutTextId;

    [Token(Token = "0x40003C2")]
    [FieldOffset(Offset = "0x38")]
    private static readonly int LutAmountId;

    [Token(Token = "0x40003C3")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _material;

    [Token(Token = "0x40003C4")]
    [FieldOffset(Offset = "0x18")]
    private readonly GradingPostFxProfile _profile;

    [Token(Token = "0x40003C5")]
    [FieldOffset(Offset = "0x20")]
    private readonly Texture2D[] _filterTextures;

    [Token(Token = "0x40003C6")]
    [FieldOffset(Offset = "0x28")]
    private readonly VolumeValue<GradingPostFxSettings> _value;

    [Token(Token = "0x40003C7")]
    [FieldOffset(Offset = "0x30")]
    private readonly VolumeValue<float> _weather;

    [Token(Token = "0x40003C8")]
    [FieldOffset(Offset = "0x38")]
    private readonly Vector2 _clarityStrengthMinMax;

    [Token(Token = "0x40003C9")]
    [FieldOffset(Offset = "0x40")]
    private readonly Vector2 _technicolorBrightnessMinMax;

    [Token(Token = "0x40003CA")]
    [FieldOffset(Offset = "0x48")]
    private readonly Vector2 _technicolorSaturationMinMax;

    [Token(Token = "0x40003CB")]
    [FieldOffset(Offset = "0x50")]
    private readonly Vector2 _desaturateMultiplyMinMax;

    [Token(Token = "0x40003CC")]
    [FieldOffset(Offset = "0x58")]
    private readonly Vector2 _colourfulnessMinMax;

    [Token(Token = "0x40003CD")]
    [FieldOffset(Offset = "0x60")]
    private readonly Vector2 _lumaSharpenStrengthMinMax;

    [Token(Token = "0x40003CE")]
    [FieldOffset(Offset = "0x68")]
    private readonly Vector2 _adaptiveSharpenStrengthMinMax;

    [Token(Token = "0x40003CF")]
    [FieldOffset(Offset = "0x70")]
    private RenderTexture _tmpTex;

    [Token(Token = "0x40003D0")]
    [FieldOffset(Offset = "0x78")]
    private RenderTexture _finalTex;

    [Token(Token = "0x40003D1")]
    [FieldOffset(Offset = "0x80")]
    private RenderTexture _clarityTex;

    [Token(Token = "0x40003D2")]
    [FieldOffset(Offset = "0x88")]
    private RenderTexture _clarityTex2;

    [Token(Token = "0x40003D3")]
    [FieldOffset(Offset = "0x90")]
    private RenderTexture _clarityTex3;

    [Token(Token = "0x40003D4")]
    [FieldOffset(Offset = "0x98")]
    private RenderTexture _adaptiveSharpen;

    [Token(Token = "0x40003D5")]
    [FieldOffset(Offset = "0xA0")]
    private Texture3D _lut3d;

    [Token(Token = "0x40003D6")]
    [FieldOffset(Offset = "0xA8")]
    private float _clarity;

    [Token(Token = "0x40003D7")]
    [FieldOffset(Offset = "0xAC")]
    private float _brightness;

    [Token(Token = "0x40003D8")]
    [FieldOffset(Offset = "0xB0")]
    private float _saturation;

    [Token(Token = "0x40003D9")]
    [FieldOffset(Offset = "0xB4")]
    private float _colourfulness;

    [Token(Token = "0x40003DA")]
    [FieldOffset(Offset = "0xB8")]
    private float _lumaSharpen;

    [Token(Token = "0x40003DB")]
    [FieldOffset(Offset = "0xBC")]
    private float _adaptiveSharpenAmount;

    [Token(Token = "0x40003DC")]
    [FieldOffset(Offset = "0xC0")]
    private float _weatherDesaturate;

    [Token(Token = "0x40003DD")]
    [FieldOffset(Offset = "0xC4")]
    private ColorBlindMode _colorBlindMode;

    [Token(Token = "0x40003DE")]
    [FieldOffset(Offset = "0xC8")]
    private float _colorBlindAmount;

    [Token(Token = "0x40003DF")]
    [FieldOffset(Offset = "0xCC")]
    private Filter _currentFilter;

    [Token(Token = "0x40003E0")]
    [FieldOffset(Offset = "0xD0")]
    private bool _filterInitialized;

    [Token(Token = "0x40003E1")]
    [FieldOffset(Offset = "0xD4")]
    private float _currentFilterAmount;

    [Token(Token = "0x40003E2")]
    [FieldOffset(Offset = "0xD8")]
    private bool _currentDirty;

    [Token(Token = "0x40003E3")]
    [FieldOffset(Offset = "0xD9")]
    private bool _weatherDirty;

    [Token(Token = "0x17000157")]
    public VolumeValue<GradingPostFxSettings> VolumeValue
    {
        [Token(Token = "0x6000328")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000328 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000158")]
    public VolumeValue<float> Weather
    {
        [Token(Token = "0x6000329")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        get
        {
            // Reimplemented token=0x06000329 nativeRVA=0x78C440.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._weather;
        }
    }

    [Token(Token = "0x17000159")]
    public bool IsEnabled
    {
        [Token(Token = "0x600032A")]
        [Address(RVA = "0x4A1B420", Offset = "0x4A19E20", VA = "0x184A1B420", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600032A token=0x600032A RVA=0x4A1B420"); }
        [Token(Token = "0x600032B")]
        [Address(RVA = "0x4A1B470", Offset = "0x4A19E70", VA = "0x184A1B470", Slot = "5")]
        set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600032B token=0x600032B RVA=0x4A1B470"); }
    }

    [Token(Token = "0x1700015A")]
    public float Clarity
    {
        [Token(Token = "0x600032C")]
        [Address(RVA = "0x4A1B510", Offset = "0x4A19F10", VA = "0x184A1B510")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600032C token=0x600032C RVA=0x4A1B510"); }
    }

    [Token(Token = "0x1700015B")]
    public float Brightness
    {
        [Token(Token = "0x600032D")]
        [Address(RVA = "0x4A1B560", Offset = "0x4A19F60", VA = "0x184A1B560")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600032D token=0x600032D RVA=0x4A1B560"); }
    }

    [Token(Token = "0x1700015C")]
    public float LumaSharpen
    {
        [Token(Token = "0x600032E")]
        [Address(RVA = "0x4A1B5B0", Offset = "0x4A19FB0", VA = "0x184A1B5B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600032E token=0x600032E RVA=0x4A1B5B0"); }
    }

    [Token(Token = "0x1700015D")]
    public float AdaptiveSharpen
    {
        [Token(Token = "0x600032F")]
        [Address(RVA = "0x4A1B600", Offset = "0x4A1A000", VA = "0x184A1B600")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600032F token=0x600032F RVA=0x4A1B600"); }
    }

    [Token(Token = "0x1700015E")]
    public float WeatherDesaturation
    {
        [Token(Token = "0x6000330")]
        [Address(RVA = "0x4A1B650", Offset = "0x4A1A050", VA = "0x184A1B650")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000330 token=0x6000330 RVA=0x4A1B650"); }
    }

    [Token(Token = "0x1700015F")]
    public Filter CurrentFilter
    {
        [Token(Token = "0x6000331")]
        [Address(RVA = "0x4A1B6A0", Offset = "0x4A1A0A0", VA = "0x184A1B6A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000331 token=0x6000331 RVA=0x4A1B6A0"); }
    }

    [Token(Token = "0x17000160")]
    public float FilterAmount
    {
        [Token(Token = "0x6000332")]
        [Address(RVA = "0x4A1B6F0", Offset = "0x4A1A0F0", VA = "0x184A1B6F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000332 token=0x6000332 RVA=0x4A1B6F0"); }
    }

    [Token(Token = "0x6000333")]
    [Address(RVA = "0x4A1B740", Offset = "0x4A1A140", VA = "0x184A1B740")]
    public GradingPostFx(ImageEffectContext context, GradingPostFxProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000333 token=0x6000333 RVA=0x4A1B740");
    }

    [Token(Token = "0x6000334")]
    [Address(RVA = "0x4A1C280", Offset = "0x4A1AC80", VA = "0x184A1C280", Slot = "7")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000334 token=0x6000334 RVA=0x4A1C280");
    }

    [Token(Token = "0x6000335")]
    [Address(RVA = "0x4A1C440", Offset = "0x4A1AE40", VA = "0x184A1C440", Slot = "8")]
    public void NotifySizeChanged(Vector2Int newSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000335 token=0x6000335 RVA=0x4A1C440");
    }

    [Token(Token = "0x6000336")]
    [Address(RVA = "0x4A1C450", Offset = "0x4A1AE50", VA = "0x184A1C450")]
    public void UpdateTechnicolorSaturation(float coef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000336 token=0x6000336 RVA=0x4A1C450");
    }

    [Token(Token = "0x6000337")]
    [Address(RVA = "0x4A1C500", Offset = "0x4A1AF00", VA = "0x184A1C500")]
    public void UpdateColourfullness(float coef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000337 token=0x6000337 RVA=0x4A1C500");
    }

    [Token(Token = "0x6000338")]
    [Address(RVA = "0x4A1C5B0", Offset = "0x4A1AFB0", VA = "0x184A1C5B0")]
    public void SetColorBlindMode(ColorBlindMode colorBlindMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000338 token=0x6000338 RVA=0x4A1C5B0");
    }

    [Token(Token = "0x6000339")]
    [Address(RVA = "0x4A1C660", Offset = "0x4A1B060", VA = "0x184A1C660")]
    public void UpdateColorBlindAmount(float coef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000339 token=0x6000339 RVA=0x4A1C660");
    }

    [Token(Token = "0x600033A")]
    [Address(RVA = "0x4A1C700", Offset = "0x4A1B100", VA = "0x184A1C700", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600033A token=0x600033A RVA=0x4A1C700");
    }

    [Token(Token = "0x600033B")]
    [Address(RVA = "0x4A1CE30", Offset = "0x4A1B830", VA = "0x184A1CE30")]
    private void ApplyCurrent()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600033B token=0x600033B RVA=0x4A1CE30");
    }

    [Token(Token = "0x600033C")]
    [Address(RVA = "0x4A1CEA0", Offset = "0x4A1B8A0", VA = "0x184A1CEA0")]
    private void ApplyWeather()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600033C token=0x600033C RVA=0x4A1CEA0");
    }

    [Token(Token = "0x600033D")]
    [Address(RVA = "0x146C650", Offset = "0x146B050", VA = "0x18146C650")]
    private void OnCurrentChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600033D token=0x600033D RVA=0x146C650");
    }

    [Token(Token = "0x600033E")]
    [Address(RVA = "0x4A1CF80", Offset = "0x4A1B980", VA = "0x184A1CF80")]
    private void OnWeatherChanged()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600033E token=0x600033E RVA=0x4A1CF80");
    }

    [Token(Token = "0x600033F")]
    [Address(RVA = "0x4A1CF90", Offset = "0x4A1B990", VA = "0x184A1CF90")]
    private static void NormalizeDesaturation(ref float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600033F token=0x600033F RVA=0x4A1CF90");
    }

    [Token(Token = "0x6000340")]
    [Address(RVA = "0x4A1CFB0", Offset = "0x4A1B9B0", VA = "0x184A1CFB0")]
    private void Apply(in GradingPostFxSettings settings)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000340 token=0x6000340 RVA=0x4A1CFB0");
    }

    [Token(Token = "0x6000341")]
    [Address(RVA = "0x4A1D310", Offset = "0x4A1BD10", VA = "0x184A1D310")]
    private void ApplyColorBlindness(ColorBlindMode mode, float amount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000341 token=0x6000341 RVA=0x4A1D310");
    }

    [Token(Token = "0x6000342")]
    [Address(RVA = "0x4A1D6D0", Offset = "0x4A1C0D0", VA = "0x184A1D6D0")]
    private void Set(ref float current, float value, int id, Vector2 range)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000342 token=0x6000342 RVA=0x4A1D6D0");
    }

    [Token(Token = "0x6000343")]
    [Address(RVA = "0x4A1D760", Offset = "0x4A1C160", VA = "0x184A1D760")]
    private void RenderLutColoring(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000343 token=0x6000343 RVA=0x4A1D760");
    }

    [Token(Token = "0x6000344")]
    [Address(RVA = "0x4A1D980", Offset = "0x4A1C380", VA = "0x184A1D980")]
    private void RenderColorBlindness(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000344 token=0x6000344 RVA=0x4A1D980");
    }

    [Token(Token = "0x6000345")]
    [Address(RVA = "0x4A1DBA0", Offset = "0x4A1C5A0", VA = "0x184A1DBA0")]
    private void RenderClarity(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000345 token=0x6000345 RVA=0x4A1DBA0");
    }

    [Token(Token = "0x6000346")]
    [Address(RVA = "0x4A1DFA0", Offset = "0x4A1C9A0", VA = "0x184A1DFA0")]
    private void RenderColorGrading(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000346 token=0x6000346 RVA=0x4A1DFA0");
    }

    [Token(Token = "0x6000347")]
    [Address(RVA = "0x4A1E1C0", Offset = "0x4A1CBC0", VA = "0x184A1E1C0")]
    private void RenderAdaptiveSharpness(ImageEffectContext context)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000347 token=0x6000347 RVA=0x4A1E1C0");
    }

    [Token(Token = "0x6000348")]
    [Address(RVA = "0x4A1E4D0", Offset = "0x4A1CED0", VA = "0x184A1E4D0")]
    private void CreateRenderTextures(int cameraWidth, int cameraHeight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000348 token=0x6000348 RVA=0x4A1E4D0");
    }

    [Token(Token = "0x6000349")]
    [Address(RVA = "0x4A1E950", Offset = "0x4A1D350", VA = "0x184A1E950")]
    private void CreateLut3d(Texture2D texture)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000349 token=0x6000349 RVA=0x4A1E950");
    }

    [Token(Token = "0x600034A")]
    [Address(RVA = "0x4A1EE80", Offset = "0x4A1D880", VA = "0x184A1EE80")]
    private Texture2D GetCurrentColorBlindTexture(ColorBlindMode colorBlindMode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600034A token=0x600034A RVA=0x4A1EE80");
    }

    [Token(Token = "0x600034B")]
    [Address(RVA = "0x4A1EFE0", Offset = "0x4A1D9E0", VA = "0x184A1EFE0")]
    private static Texture2D[] CreateFilterTextures(GradingPostFxProfile profile)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600034B token=0x600034B RVA=0x4A1EFE0");
    }

    [Token(Token = "0x600034C")]
    [Address(RVA = "0x4A1F5D0", Offset = "0x4A1DFD0", VA = "0x184A1F5D0")]
    static GradingPostFx()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600034C token=0x600034C RVA=0x4A1F5D0");
    }
}

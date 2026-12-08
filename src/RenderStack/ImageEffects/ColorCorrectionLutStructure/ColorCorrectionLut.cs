// REIMPLEMENTED GAME SOURCE. Native-backed color correction with retained reviewed leaves.
// Evidence: evidence/renderstack-color-correction-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace ImageEffects.ColorCorrectionLutStructure;

[Token(Token = "0x2000005")]
public class ColorCorrectionLut : IImageEffect
{
    [Token(Token = "0x2000006")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400000A")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<ColorCorrectionLutSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x4000002")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int LutScaleId = Shader.PropertyToID("_LutScale");

    [Token(Token = "0x4000003")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int LutOffsetId = Shader.PropertyToID("_LutOffset");

    [Token(Token = "0x4000004")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int LutTexId = Shader.PropertyToID("_LutTex");

    [Token(Token = "0x4000005")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int LutAmountId = Shader.PropertyToID("_LutAmount");

    [Token(Token = "0x4000006")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int GammaId = Shader.PropertyToID("_Gamma");

    [Token(Token = "0x4000007")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _material;

    [Token(Token = "0x4000008")]
    [FieldOffset(Offset = "0x18")]
    private readonly Texture3D _lookupTexture3D;

    [Token(Token = "0x4000009")]
    [FieldOffset(Offset = "0x20")]
    private readonly VolumeValue<ColorCorrectionLutSettings> _value;

    [Token(Token = "0x17000001")]
    public VolumeValue<ColorCorrectionLutSettings> VolumeValue
    {
        [Token(Token = "0x6000004")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000004 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000002")]
    public bool IsEnabled
    {
        [Token(Token = "0x6000005")]
        [Address(RVA = "0x49ED3E0", Offset = "0x49EBDE0", VA = "0x1849ED3E0", Slot = "4")]
        get
        {
            // Reimplemented token=0x06000005; native variants in evidence/renderstack-color-correction-native.json.
            // Evidence: evidence/renderstack-color-correction-recovery.json.
            return _value.Current.Enabled;
        }
        [Token(Token = "0x6000006")]
        [Address(RVA = "0x49ED430", Offset = "0x49EBE30", VA = "0x1849ED430", Slot = "5")]
        set
        {
            // Reimplemented token=0x06000006; native variants in evidence/renderstack-color-correction-native.json.
            // Evidence: evidence/renderstack-color-correction-recovery.json.
            ColorCorrectionLutSettings baseline = _value.Baseline;
            baseline.Enabled = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x6000007")]
    [Address(RVA = "0x49ED580", Offset = "0x49EBF80", VA = "0x1849ED580")]
    public ColorCorrectionLut(ColorCorrectionLutProfile profile)
    {
        // Reimplemented token=0x06000007; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        ColorCorrectionLutSettings initial = new ColorCorrectionLutSettings
        {
            Enabled = profile.IsEnabled,
            GammaExponent = profile.GammaCorrection,
            LutAmount = profile.LutLerpAmount,
        };
        _value = new VolumeValue<ColorCorrectionLutSettings>(
            initial,
            _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<ColorCorrectionLutSettings>.Normalizer(
                ColorCorrectionLutSettings.Normalize
            )
        );
        _material = new Material(profile.Shader);
        _lookupTexture3D = Convert(profile.TwoDLookupTex);
        _material.EnableKeyword("PRISM_LINEAR_LOOKUP");
        _material.DisableKeyword("PRISM_GAMMA_LOOKUP");
    }

    [Token(Token = "0x6000008")]
    [Address(RVA = "0x49EDB20", Offset = "0x49EC520", VA = "0x1849EDB20", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x06000008; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        _value.Dispose();
        RenderStackUtils.SafeDestroy(_material);
        RenderStackUtils.SafeDestroy(_lookupTexture3D);
    }

    [Token(Token = "0x6000009")]
    [Address(RVA = "0x49EDC60", Offset = "0x49EC660", VA = "0x1849EDC60", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x06000009; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        ColorCorrectionLutSettings current = _value.Current;
        int dimension = _lookupTexture3D.width;
        _material.SetFloat(LutScaleId, (float)unchecked(dimension - 1) / dimension);
        float size = dimension;
        _material.SetFloat(LutOffsetId, 1f / (size + size));
        _material.SetTexture(LutTexId, _lookupTexture3D);
        _material.SetFloat(LutAmountId, current.LutAmount);
        _material.SetFloat(GammaId, current.GammaExponent);
        context.CommandBuffer.Blit(context.Source, new RenderTargetIdentifier(context.Destination), _material);
        return RenderResult.Execute;
    }

    [Token(Token = "0x600000A")]
    [Address(RVA = "0x49EDED0", Offset = "0x49EC8D0", VA = "0x1849EDED0")]
    private static Texture3D Convert(Texture2D temp2DTex)
    {
        // Reimplemented token=0x0600000A; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        int dimension = temp2DTex.height;
        if (!ValidDimensions(temp2DTex))
        {
            Debug.LogWarning("The given 2D texture " + temp2DTex.name + " cannot be used as a 3D LUT.");
            return null;
        }
        Color[] pixels = temp2DTex.GetPixels();
        Color[] converted = new Color[pixels.Length];
        for (int i = 0; i < dimension; i++)
        {
            for (int j = 0; j < dimension; j++)
            {
                for (int k = 0; k < dimension; k++)
                {
                    converted[unchecked(i + j * dimension + k * dimension * dimension)] = pixels[
                        unchecked(k * dimension + i + (dimension - j - 1) * dimension * dimension)
                    ];
                }
            }
        }
        Texture3D texture = new Texture3D(dimension, dimension, dimension, TextureFormat.ARGB32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.SetPixels(converted);
        texture.Apply(true, false);
        return texture;
    }

    [Token(Token = "0x600000B")]
    [Address(RVA = "0x49EE2A0", Offset = "0x49ECCA0", VA = "0x1849EE2A0")]
    private static bool ValidDimensions(Texture2D tex)
    {
        // Reimplemented token=0x0600000B; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        return tex && tex.height == Mathf.FloorToInt(Mathf.Sqrt(tex.width));
    }

    // Original initializer token=0x0600000C nativeRVA=0x49EE3E0; field initializers preserve BeforeFieldInit.
}

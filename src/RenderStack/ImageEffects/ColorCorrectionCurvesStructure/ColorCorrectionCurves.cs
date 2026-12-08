// REIMPLEMENTED GAME SOURCE. Native-backed color correction with retained reviewed leaves.
// Evidence: evidence/renderstack-color-correction-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.ImageEffects.ColorCorrectionStructure;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace ImageEffects.ColorCorrectionCurvesStructure;

[Token(Token = "0x2000009")]
public class ColorCorrectionCurves : IImageEffect
{
    [Token(Token = "0x200000A")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400001C")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<ColorCorrectionCurvesSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x4000013")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int RgbTexId = Shader.PropertyToID("_RgbTex");

    [Token(Token = "0x4000014")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int SaturationId = Shader.PropertyToID("_Saturation");

    [Token(Token = "0x4000015")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _material;

    [Token(Token = "0x4000016")]
    [FieldOffset(Offset = "0x18")]
    private readonly Texture2D _rgbChannelTex;

    [Token(Token = "0x4000017")]
    [FieldOffset(Offset = "0x20")]
    private readonly Color[] _curvePixels = new Color[1024];

    [Token(Token = "0x4000018")]
    [FieldOffset(Offset = "0x28")]
    private readonly VolumeValue<ColorCorrectionCurvesSettings> _value;

    [Token(Token = "0x4000019")]
    [FieldOffset(Offset = "0x30")]
    private RgbCurves _curves;

    [Token(Token = "0x400001A")]
    [FieldOffset(Offset = "0x48")]
    private bool _curvesDirty = true;

    [Token(Token = "0x400001B")]
    [FieldOffset(Offset = "0x49")]
    private bool _currentDirty;

    [Token(Token = "0x17000007")]
    public VolumeValue<ColorCorrectionCurvesSettings> VolumeValue
    {
        [Token(Token = "0x6000015")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x06000015 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000008")]
    public bool IsEnabled
    {
        [Token(Token = "0x6000016")]
        [Address(RVA = "0x49EE660", Offset = "0x49ED060", VA = "0x1849EE660", Slot = "4")]
        get
        {
            // Reimplemented token=0x06000016; native variants in evidence/renderstack-color-correction-native.json.
            // Evidence: evidence/renderstack-color-correction-recovery.json.
            return _value.Current.Enabled;
        }
        [Token(Token = "0x6000017")]
        [Address(RVA = "0x49EE6B0", Offset = "0x49ED0B0", VA = "0x1849EE6B0", Slot = "5")]
        set
        {
            // Reimplemented token=0x06000017; native variants in evidence/renderstack-color-correction-native.json.
            // Evidence: evidence/renderstack-color-correction-recovery.json.
            ColorCorrectionCurvesSettings baseline = _value.Baseline;
            baseline.Enabled = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x17000009")]
    public RgbCurves Curves
    {
        [Token(Token = "0x6000018")]
        [Address(RVA = "0x49EE870", Offset = "0x49ED270", VA = "0x1849EE870")]
        get
        {
            // Reimplemented token=0x06000018; native variants in evidence/renderstack-color-correction-native.json.
            // Evidence: evidence/renderstack-color-correction-recovery.json.
            return _value.Current.Curves;
        }
    }

    [Token(Token = "0x6000019")]
    [Address(RVA = "0x49EE8D0", Offset = "0x49ED2D0", VA = "0x1849EE8D0")]
    public ColorCorrectionCurves(ImageEffectContext context, ColorCorrectionCurvesProfile profile)
    {
        // Reimplemented token=0x06000019; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        ColorCorrectionCurvesSettings initial = new ColorCorrectionCurvesSettings
        {
            Enabled = profile.IsEnabled,
            Curves = new RgbCurves(profile.RedChannel, profile.GreenChannel, profile.BlueChannel),
            Saturation = profile.Saturation,
        };
        _value = new VolumeValue<ColorCorrectionCurvesSettings>(
            initial,
            _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<ColorCorrectionCurvesSettings>.Normalizer(
                ColorCorrectionCurvesSettings.Normalize
            )
        );
        _curves = _value.Current.Curves;
        _value.CurrentChanged += OnCurrentChanged;
        _material = new Material(profile.SimpleColorCorrectionCurvesShader);
        Texture2D texture = new Texture2D(256, 4, TextureFormat.ARGB32, false, true);
        texture.name = "Color Correction Curves RGB";
        texture.wrapMode = TextureWrapMode.Clamp;
        _rgbChannelTex = texture;
    }

    [Token(Token = "0x600001A")]
    [Address(RVA = "0x49EF1D0", Offset = "0x49EDBD0", VA = "0x1849EF1D0", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x0600001A; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        _value.Dispose();
        RenderStackUtils.SafeDestroy(_material);
        RenderStackUtils.SafeDestroy(_rgbChannelTex);
    }

    [Token(Token = "0x600001B")]
    [Address(RVA = "0x49EF310", Offset = "0x49EDD10", VA = "0x1849EF310", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x0600001B; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        ApplyCurrent();
        if (_curvesDirty)
        {
            UpdateParameters();
            _curvesDirty = false;
        }
        _material.SetTexture(RgbTexId, _rgbChannelTex);
        _material.SetFloat(SaturationId, _value.Current.Saturation);
        context.CommandBuffer.Blit(context.Source, new RenderTargetIdentifier(context.Destination), _material);
        return RenderResult.Execute;
    }

    [Token(Token = "0x600001C")]
    [Address(RVA = "0x49EF580", Offset = "0x49EDF80", VA = "0x1849EF580")]
    private void ApplyCurrent()
    {
        // Reimplemented token=0x0600001C; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        if (!_currentDirty)
        {
            return;
        }
        _currentDirty = false;
        if (!_curves.Equals(_value.Current.Curves))
        {
            _curves = _value.Current.Curves;
            _curvesDirty = true;
        }
    }

    [Token(Token = "0x600001D")]
    [Address(RVA = "0x49EF670", Offset = "0x49EE070", VA = "0x1849EF670")]
    private void OnCurrentChanged()
    {
        // Reimplemented token=0x0600001D; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        _currentDirty = true;
    }

    [Token(Token = "0x600001E")]
    [Address(RVA = "0x49EF680", Offset = "0x49EE080", VA = "0x1849EF680")]
    private void UpdateParameters()
    {
        // Reimplemented token=0x0600001E; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        for (int i = 0; i < 256; i++)
        {
            float time = i / 255f;
            float red = Mathf.Clamp01(_curves.Red.Evaluate(time));
            float green = Mathf.Clamp01(_curves.Green.Evaluate(time));
            float blue = Mathf.Clamp01(_curves.Blue.Evaluate(time));
            _curvePixels[i] = new Color(red, red, red, 1f);
            _curvePixels[i + 256] = new Color(green, green, green, 1f);
            _curvePixels[i + 512] = new Color(blue, blue, blue, 1f);
        }
        Texture2D texture = _rgbChannelTex;
        Color[] pixels = _curvePixels;
        int width = texture.width;
        int height = texture.height;
        texture.SetPixels(0, 0, width, height, pixels, 0);
        _rgbChannelTex.Apply(true, false);
    }

    // Original initializer token=0x0600001F nativeRVA=0x49EFA20; field initializers preserve BeforeFieldInit.
}

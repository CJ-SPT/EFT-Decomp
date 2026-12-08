// REIMPLEMENTED GAME SOURCE. Native-backed color grading; prior reviewed leaves retained.
// Evidence: evidence/renderstack-color-grading-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Utils;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.ColorCorrectionStructure;

[Token(Token = "0x20000B1")]
public class ColorCorrection : IImageEffect
{
    [Token(Token = "0x20000B2")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4000597")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<ColorCorrectionSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x400057F")]
    private const string NONE_MODE = "None";

    [Token(Token = "0x4000580")]
    private const string CURVES_MODE = "Curves";

    [Token(Token = "0x4000581")]
    private const string LUT_MODE = "LUT";

    [Token(Token = "0x4000582")]
    private const int CURVE_SIZE = 256;

    [Token(Token = "0x4000583")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int ColorCorrectionTexId = Shader.PropertyToID("_ColorCorrectionTex");

    [Token(Token = "0x4000584")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int UseAdjustmentsId = Shader.PropertyToID("_UseAdjustments");

    [Token(Token = "0x4000585")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int AdjustmentsId = Shader.PropertyToID("_Adjustments");

    [Token(Token = "0x4000586")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int UseColorGradingId = Shader.PropertyToID("_UseColorGrading");

    [Token(Token = "0x4000587")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int UseWhiteBalanceId = Shader.PropertyToID("_UseWhiteBalance");

    [Token(Token = "0x4000588")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int UseWheelsId = Shader.PropertyToID("_UseWheels");

    [Token(Token = "0x4000589")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int ColorBalanceId = Shader.PropertyToID("_ColorBalance");

    [Token(Token = "0x400058A")]
    [FieldOffset(Offset = "0x1C")]
    private static readonly int HueShiftId = Shader.PropertyToID("_HueShift");

    [Token(Token = "0x400058B")]
    [FieldOffset(Offset = "0x20")]
    private static readonly int ColorFilterId = Shader.PropertyToID("_ColorFilter");

    [Token(Token = "0x400058C")]
    [FieldOffset(Offset = "0x24")]
    private static readonly int LiftId = Shader.PropertyToID("_Lift");

    [Token(Token = "0x400058D")]
    [FieldOffset(Offset = "0x28")]
    private static readonly int InvGammaId = Shader.PropertyToID("_InvGamma");

    [Token(Token = "0x400058E")]
    [FieldOffset(Offset = "0x2C")]
    private static readonly int GainId = Shader.PropertyToID("_Gain");

    [Token(Token = "0x400058F")]
    [FieldOffset(Offset = "0x10")]
    private readonly MaterialPropertyBlock _propertyBlock;

    [Token(Token = "0x4000590")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x4000591")]
    [FieldOffset(Offset = "0x20")]
    private readonly VolumeValue<ColorCorrectionSettings> _value;

    [Token(Token = "0x4000592")]
    [FieldOffset(Offset = "0x28")]
    private RgbCurves _curves;

    [Token(Token = "0x4000593")]
    [FieldOffset(Offset = "0x40")]
    private Texture2D _curvesTexture;

    [Token(Token = "0x4000594")]
    [FieldOffset(Offset = "0x48")]
    private Color[] _curvePixels;

    [Token(Token = "0x4000595")]
    [FieldOffset(Offset = "0x50")]
    private bool _curvesDirty = true;

    [Token(Token = "0x4000596")]
    [FieldOffset(Offset = "0x51")]
    private bool _currentDirty;

    [Token(Token = "0x17000217")]
    public VolumeValue<ColorCorrectionSettings> VolumeValue
    {
        [Token(Token = "0x60004DA")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x060004DA nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000218")]
    public bool IsEnabled
    {
        [Token(Token = "0x60004DB")]
        [Address(RVA = "0x4AA28F0", Offset = "0x4AA12F0", VA = "0x184AA28F0", Slot = "4")]
        get
        {
            // Reimplemented token=0x060004DB; native variants in evidence/renderstack-color-grading-native.json.
            // Evidence: evidence/renderstack-color-grading-recovery.json.
            return _value.Current.Enabled;
        }
        [Token(Token = "0x60004DC")]
        [Address(RVA = "0x4AA2940", Offset = "0x4AA1340", VA = "0x184AA2940", Slot = "5")]
        set
        {
            // Reimplemented token=0x060004DC; native variants in evidence/renderstack-color-grading-native.json.
            // Evidence: evidence/renderstack-color-grading-recovery.json.
            ColorCorrectionSettings baseline = _value.Baseline;
            baseline.Enabled = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x17000219")]
    public ECorrectionMode Mode
    {
        [Token(Token = "0x60004DD")]
        [Address(RVA = "0x4AA2BC0", Offset = "0x4AA15C0", VA = "0x184AA2BC0")]
        get
        {
            // Reimplemented token=0x060004DD; native variants in evidence/renderstack-color-grading-native.json.
            // Evidence: evidence/renderstack-color-grading-recovery.json.
            return _value.Current.Mode;
        }
    }

    [Token(Token = "0x1700021A")]
    public Texture2D LutTexture
    {
        [Token(Token = "0x60004DE")]
        [Address(RVA = "0x4AA2C10", Offset = "0x4AA1610", VA = "0x184AA2C10")]
        get
        {
            // Reimplemented token=0x060004DE; native variants in evidence/renderstack-color-grading-native.json.
            // Evidence: evidence/renderstack-color-grading-recovery.json.
            return _value.Current.Lut;
        }
    }

    [Token(Token = "0x1700021B")]
    public RgbCurves Curves
    {
        [Token(Token = "0x60004DF")]
        [Address(RVA = "0x4AA2C60", Offset = "0x4AA1660", VA = "0x184AA2C60")]
        get
        {
            // Reimplemented token=0x060004DF; native variants in evidence/renderstack-color-grading-native.json.
            // Evidence: evidence/renderstack-color-grading-recovery.json.
            return _value.Current.Curves;
        }
    }

    [Token(Token = "0x60004E0")]
    [Address(RVA = "0x4AA2CD0", Offset = "0x4AA16D0", VA = "0x184AA2CD0")]
    public ColorCorrection(ImageEffectContext context, ColorCorrectionProfile profile)
    {
        // Reimplemented token=0x060004E0; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        RgbCurves curves = new RgbCurves(profile.RedChannel, profile.GreenChannel, profile.BlueChannel);
        ColorCorrectionSettings initial = new ColorCorrectionSettings
        {
            Enabled = profile.IsEnabled,
            Mode = profile.Mode,
            Lut = profile.LutTexture,
            Curves = curves,
            Brightness = profile.EnableAdjustments ? profile.Brightness : 0f,
            Contrast = profile.EnableAdjustments ? profile.Contrast : 1f,
            Gamma = profile.EnableAdjustments ? profile.Gamma : 1f,
            Saturation = profile.EnableAdjustments ? profile.Saturation : 1f,
            Temperature = profile.EnableAdjustments ? profile.Temperature : 0f,
            Tint = profile.EnableAdjustments ? profile.Tint : 0f,
            HueShift = profile.EnableAdjustments ? profile.HueShift : 0f,
            ColorFilter = profile.EnableAdjustments ? profile.ColorFilter : Color.white,
            Lift = profile.EnableAdjustments ? profile.Lift : Vector4.zero,
            GammaWheel = profile.EnableAdjustments ? profile.GammaWheel : Vector4.zero,
            Gain = profile.EnableAdjustments ? profile.Gain : Vector4.zero,
        };
        _value = new VolumeValue<ColorCorrectionSettings>(
            initial,
            _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<ColorCorrectionSettings>.Normalizer(ColorCorrectionSettings.Normalize)
        );
        _curves = _value.Current.Curves;
        _value.CurrentChanged += OnCurrentChanged;
        _material = new Material(profile.Shader);
        _propertyBlock = new MaterialPropertyBlock();
    }

    [Token(Token = "0x60004E1")]
    [Address(RVA = "0x4AA3820", Offset = "0x4AA2220", VA = "0x184AA3820", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x060004E1; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        ApplyCurrent();
        ColorCorrectionSettings current = _value.Current;
        _propertyBlock.Clear();
        switch (current.Mode)
        {
            case ECorrectionMode.None:
                DisableColorCorrection();
                break;
            case ECorrectionMode.Curves:
                EnableColorCorrectionCurves();
                break;
            case ECorrectionMode.Lut2D:
                EnableColorCorrectionLut(current.Lut);
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
        bool adjustmentsNeutral = ColorCorrectionHelper.AreAdjustmentsNeutral(
            current.Brightness,
            current.Contrast,
            current.Gamma,
            current.Saturation
        );
        _propertyBlock.SetFloat(UseAdjustmentsId, adjustmentsNeutral ? 0f : 1f);
        _propertyBlock.SetVector(AdjustmentsId, new Vector4(current.Brightness, current.Contrast, current.Gamma, current.Saturation));
        bool gradingNeutral = ColorCorrectionMath.IsNeutral(in current);
        _propertyBlock.SetFloat(UseColorGradingId, gradingNeutral ? 0f : 1f);
        if (!gradingNeutral)
        {
            bool whiteBalance = !Mathf.Approximately(current.Temperature, 0f) || !Mathf.Approximately(current.Tint, 0f);
            bool wheels = !(current.Lift == Vector4.zero && current.GammaWheel == Vector4.zero && current.Gain == Vector4.zero);
            _propertyBlock.SetFloat(UseWhiteBalanceId, whiteBalance ? 1f : 0f);
            _propertyBlock.SetFloat(UseWheelsId, wheels ? 1f : 0f);
            if (whiteBalance)
            {
                _propertyBlock.SetVector(ColorBalanceId, ColorCorrectionMath.ColorBalance(current.Temperature, current.Tint));
            }
            _propertyBlock.SetFloat(HueShiftId, current.HueShift / 360f);
            _propertyBlock.SetColor(ColorFilterId, current.ColorFilter);
            _propertyBlock.SetVector(LiftId, ColorCorrectionMath.ToLift(current.Lift));
            _propertyBlock.SetVector(InvGammaId, ColorCorrectionMath.ToInverseGamma(current.GammaWheel));
            _propertyBlock.SetVector(GainId, ColorCorrectionMath.ToGain(current.Gain));
        }
        context.CommandBuffer.BlitProceduralTriangle(context.Source, context.Destination, _material, 0, _propertyBlock);
        return RenderResult.Execute;
    }

    [Token(Token = "0x60004E2")]
    [Address(RVA = "0x4AA49D0", Offset = "0x4AA33D0", VA = "0x184AA49D0", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x060004E2; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        _value.Dispose();
        RenderStackUtils.SafeDestroy(_material);
        RenderStackUtils.SafeDestroy(_curvesTexture);
        _curvePixels = null;
    }

    [Token(Token = "0x60004E3")]
    [Address(RVA = "0x4AA4B90", Offset = "0x4AA3590", VA = "0x184AA4B90")]
    private void EnableColorCorrectionCurves()
    {
        // Reimplemented token=0x060004E3; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        UpdateCurveTextureIfNeeded();
        _material.DisableKeyword(NONE_MODE);
        _material.EnableKeyword(CURVES_MODE);
        _material.DisableKeyword(LUT_MODE);
        _propertyBlock.SetTexture(ColorCorrectionTexId, _curvesTexture);
    }

    [Token(Token = "0x60004E4")]
    [Address(RVA = "0x4AA4CA0", Offset = "0x4AA36A0", VA = "0x184AA4CA0")]
    private void ApplyCurrent()
    {
        // Reimplemented token=0x060004E4; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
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

    [Token(Token = "0x60004E5")]
    [Address(RVA = "0x24667C0", Offset = "0x24651C0", VA = "0x1824667C0")]
    private void OnCurrentChanged()
    {
        // Reimplemented token=0x060004E5; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        _currentDirty = true;
    }

    [Token(Token = "0x60004E6")]
    [Address(RVA = "0x4AA4DA0", Offset = "0x4AA37A0", VA = "0x184AA4DA0")]
    private void EnableColorCorrectionLut(Texture2D lut)
    {
        // Reimplemented token=0x060004E6; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        _material.DisableKeyword(NONE_MODE);
        _material.DisableKeyword(CURVES_MODE);
        _material.EnableKeyword(LUT_MODE);
        _propertyBlock.SetTexture(ColorCorrectionTexId, lut);
    }

    [Token(Token = "0x60004E7")]
    [Address(RVA = "0x4AA4EA0", Offset = "0x4AA38A0", VA = "0x184AA4EA0")]
    private void DisableColorCorrection()
    {
        // Reimplemented token=0x060004E7; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        _material.EnableKeyword(NONE_MODE);
        _material.DisableKeyword(CURVES_MODE);
        _material.DisableKeyword(LUT_MODE);
    }

    [Token(Token = "0x60004E8")]
    [Address(RVA = "0x4AA4F40", Offset = "0x4AA3940", VA = "0x184AA4F40")]
    private void UpdateCurveTextureIfNeeded()
    {
        // Reimplemented token=0x060004E8; native variants in evidence/renderstack-color-grading-native.json.
        // Evidence: evidence/renderstack-color-grading-recovery.json.
        if (!_curvesDirty)
        {
            return;
        }
        if (!_curvesTexture)
        {
            _curvesTexture = new Texture2D(CURVE_SIZE, 1, TextureFormat.RGBA32, 1, true)
            {
                name = "Color Correction Curves",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                hideFlags = HideFlags.HideAndDontSave,
            };
        }
        if (_curvePixels == null || _curvePixels.Length != CURVE_SIZE)
        {
            _curvePixels = new Color[CURVE_SIZE];
        }
        for (int i = 0; i < CURVE_SIZE; i++)
        {
            AnimationCurve red = _curves.Red;
            Color[] pixels = _curvePixels;
            float time = i / 255f;
            float r = red.Evaluate(time);
            float g = _curves.Green.Evaluate(time);
            float b = _curves.Blue.Evaluate(time);
            pixels[i] = new Color(r, g, b, 1f);
        }
        Texture2D texture = _curvesTexture;
        Color[] uploaded = _curvePixels;
        int width = texture.width;
        int height = texture.height;
        texture.SetPixels(0, 0, width, height, uploaded, 0);
        _curvesTexture.Apply(false, false);
        _curvesDirty = false;
    }

    // Original initializer token=0x060004E9 nativeRVA=0x4AA54A0; field initializers preserve BeforeFieldInit.
}

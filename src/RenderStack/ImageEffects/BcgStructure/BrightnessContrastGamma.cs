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

namespace ImageEffects.BcgStructure;

[Token(Token = "0x200000D")]
public class BrightnessContrastGamma : IImageEffect
{
    [Token(Token = "0x200000E")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400002B")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<BrightnessContrastGammaSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x4000026")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int BcgId = Shader.PropertyToID("_BCG");

    [Token(Token = "0x4000027")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int CoeffsId = Shader.PropertyToID("_Coeffs");

    [Token(Token = "0x4000028")]
    [FieldOffset(Offset = "0x10")]
    private readonly BrightnessContrastGammaProfile _profile;

    [Token(Token = "0x4000029")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x400002A")]
    [FieldOffset(Offset = "0x20")]
    private readonly VolumeValue<BrightnessContrastGammaSettings> _value;

    [Token(Token = "0x1700000F")]
    public VolumeValue<BrightnessContrastGammaSettings> VolumeValue
    {
        [Token(Token = "0x6000029")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000029 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000010")]
    public bool IsEnabled
    {
        [Token(Token = "0x600002A")]
        [Address(RVA = "0x49EFC10", Offset = "0x49EE610", VA = "0x1849EFC10", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600002A; native variants in evidence/renderstack-color-correction-native.json.
            // Evidence: evidence/renderstack-color-correction-recovery.json.
            return _value.Current.Enabled;
        }
        [Token(Token = "0x600002B")]
        [Address(RVA = "0x49EFC60", Offset = "0x49EE660", VA = "0x1849EFC60", Slot = "5")]
        set
        {
            // Reimplemented token=0x0600002B; native variants in evidence/renderstack-color-correction-native.json.
            // Evidence: evidence/renderstack-color-correction-recovery.json.
            BrightnessContrastGammaSettings baseline = _value.Baseline;
            baseline.Enabled = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x600002C")]
    [Address(RVA = "0x49EFDD0", Offset = "0x49EE7D0", VA = "0x1849EFDD0")]
    public BrightnessContrastGamma(ImageEffectContext context, BrightnessContrastGammaProfile profile)
    {
        // Reimplemented token=0x0600002C; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        BrightnessContrastGammaSettings initial = new BrightnessContrastGammaSettings
        {
            Enabled = profile.IsEnabled,
            Brightness = profile.Brightness,
            Contrast = profile.Contrast,
            Gamma = profile.Gamma,
        };
        _value = new VolumeValue<BrightnessContrastGammaSettings>(
            initial,
            _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<BrightnessContrastGammaSettings>.Normalizer(
                BrightnessContrastGammaSettings.Normalize
            )
        );
        _material = new Material(profile.Shader);
        _profile = profile;
    }

    [Token(Token = "0x600002D")]
    [Address(RVA = "0x49F02B0", Offset = "0x49EECB0", VA = "0x1849F02B0", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x0600002D; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        _value.Dispose();
        RenderStackUtils.SafeDestroy(_material);
    }

    [Token(Token = "0x600002E")]
    [Address(RVA = "0x49F03E0", Offset = "0x49EEDE0", VA = "0x1849F03E0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x0600002E; native variants in evidence/renderstack-color-correction-native.json.
        // Evidence: evidence/renderstack-color-correction-recovery.json.
        ref readonly BrightnessContrastGammaSettings current = ref _value.Current;
        _material.SetVector(
            BcgId,
            new Vector4((current.Brightness + 100f) * 0.01f, (current.Contrast + 100f) * 0.01f, 1f / current.Gamma, 0f)
        );
        _material.SetVector(CoeffsId, new Vector4(_profile.RedCoeff, _profile.GreenCoeff, _profile.BlueCoeff, 1f));
        context.CommandBuffer.Blit(context.Source, new RenderTargetIdentifier(context.Destination), _material);
        return RenderResult.Execute;
    }

    // Original initializer token=0x0600002F nativeRVA=0x49F05E0; field initializers preserve BeforeFieldInit.
}

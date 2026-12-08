// NATIVE-BACKED GAME SOURCE. Vignette, sharpen and chromatic filters; original reviewed leaves retained.
// Evidence: evidence/renderstack-lens-filters-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ImageEffects.VignetteStructure;

[Token(Token = "0x200002E")]
public class Vignette : IImageEffect
{
    [Token(Token = "0x200002F")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400010A")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<VignetteSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x4000104")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int StartId = Shader.PropertyToID("_VignetteStart");

    [Token(Token = "0x4000105")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int EndId = Shader.PropertyToID("_VignetteEnd");

    [Token(Token = "0x4000106")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int IntensityId = Shader.PropertyToID("_VignetteIntensity");

    [Token(Token = "0x4000107")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int ColorId = Shader.PropertyToID("_VignetteColor");

    [Token(Token = "0x4000108")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _material;

    [Token(Token = "0x4000109")]
    [FieldOffset(Offset = "0x18")]
    private readonly VolumeValue<VignetteSettings> _value;

    [Token(Token = "0x17000062")]
    public VolumeValue<VignetteSettings> VolumeValue
    {
        [Token(Token = "0x60000F5")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060000F5 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000063")]
    public bool IsEnabled
    {
        [Token(Token = "0x60000F6")]
        [Address(RVA = "0x49FE530", Offset = "0x49FCF30", VA = "0x1849FE530", Slot = "4")]
        get
        {
            // Reimplemented token=0x060000F6; native variants in evidence/renderstack-lens-filters-native.json.
            // Evidence: evidence/renderstack-lens-filters-recovery.json.
            return _value.Current.Enabled;
        }
        [Token(Token = "0x60000F7")]
        [Address(RVA = "0x49FE580", Offset = "0x49FCF80", VA = "0x1849FE580", Slot = "5")]
        set
        {
            // Reimplemented token=0x060000F7; native variants in evidence/renderstack-lens-filters-native.json.
            // Evidence: evidence/renderstack-lens-filters-recovery.json.
            VignetteSettings baseline = _value.Baseline;
            baseline.Enabled = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x60000F8")]
    [Address(RVA = "0x49FE610", Offset = "0x49FD010", VA = "0x1849FE610")]
    public Vignette(ImageEffectContext context, VignetteProfile profile)
    {
        // Reimplemented token=0x060000F8; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        VignetteSettings initial = new VignetteSettings(profile.IsEnabled, profile.Strength, profile.Start, profile.End, profile.Color);
        _value = new VolumeValue<VignetteSettings>(
            initial,
            _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<VignetteSettings>.Normalizer(VignetteSettings.Normalize)
        );
        _material = new Material(profile.Shader);
    }

    [Token(Token = "0x60000F9")]
    [Address(RVA = "0x49FEAD0", Offset = "0x49FD4D0", VA = "0x1849FEAD0", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x060000F9; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        _value.Dispose();
        RenderStackUtils.SafeDestroy(_material);
    }

    [Token(Token = "0x60000FA")]
    [Address(RVA = "0x49FEC00", Offset = "0x49FD600", VA = "0x1849FEC00", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x060000FA; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        VignetteSettings current = _value.Current;
        _material.SetFloat(StartId, current.OuterRadius);
        _material.SetFloat(EndId, current.InnerRadius);
        _material.SetFloat(IntensityId, current.Intensity);
        _material.SetColor(ColorId, current.Color);
        context.CommandBuffer.Blit(context.Source, new RenderTargetIdentifier(context.Destination), _material);
        return RenderResult.Execute;
    }

    // Original initializer token=0x060000FB nativeRVA=0x49FEEC0; field initializers preserve BeforeFieldInit.
}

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

namespace RenderStackStructure.ImageEffects.SharpenStructure;

[Token(Token = "0x2000052")]
public class Sharpen : IImageEffect
{
    [Token(Token = "0x2000053")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400024C")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<SharpenSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x4000246")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int PxId = Shader.PropertyToID("_PX");

    [Token(Token = "0x4000247")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int PyId = Shader.PropertyToID("_PY");

    [Token(Token = "0x4000248")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int StrengthId = Shader.PropertyToID("_Strength");

    [Token(Token = "0x4000249")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int ClampId = Shader.PropertyToID("_Clamp");

    [Token(Token = "0x400024A")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _material;

    [Token(Token = "0x400024B")]
    [FieldOffset(Offset = "0x18")]
    private readonly VolumeValue<SharpenSettings> _value;

    [Token(Token = "0x170000BF")]
    public VolumeValue<SharpenSettings> VolumeValue
    {
        [Token(Token = "0x60001CE")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060001CE nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x170000C0")]
    public bool IsEnabled
    {
        [Token(Token = "0x60001CF")]
        [Address(RVA = "0x4A0D210", Offset = "0x4A0BC10", VA = "0x184A0D210", Slot = "4")]
        get
        {
            // Reimplemented token=0x060001CF; native variants in evidence/renderstack-lens-filters-native.json.
            // Evidence: evidence/renderstack-lens-filters-recovery.json.
            return _value.Current.Enabled;
        }
        [Token(Token = "0x60001D0")]
        [Address(RVA = "0x4A0D260", Offset = "0x4A0BC60", VA = "0x184A0D260", Slot = "5")]
        set
        {
            // Reimplemented token=0x060001D0; native variants in evidence/renderstack-lens-filters-native.json.
            // Evidence: evidence/renderstack-lens-filters-recovery.json.
            SharpenSettings baseline = _value.Baseline;
            baseline.Enabled = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x60001D1")]
    [Address(RVA = "0x4A0D2F0", Offset = "0x4A0BCF0", VA = "0x184A0D2F0")]
    public Sharpen(ImageEffectContext context, SharpenProfile profile)
    {
        // Reimplemented token=0x060001D1; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        SharpenSettings initial = new SharpenSettings(profile.IsEnabled, profile.Strength, profile.Clamp);
        _value = new VolumeValue<SharpenSettings>(
            initial,
            _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<SharpenSettings>.Normalizer(SharpenSettings.Normalize)
        );
        _material = new Material(profile.Shader);
    }

    [Token(Token = "0x60001D2")]
    [Address(RVA = "0x4A0D7B0", Offset = "0x4A0C1B0", VA = "0x184A0D7B0", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x060001D2; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        _value.Dispose();
        RenderStackUtils.SafeDestroy(_material);
    }

    [Token(Token = "0x60001D3")]
    [Address(RVA = "0x4A0D8E0", Offset = "0x4A0C2E0", VA = "0x184A0D8E0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x060001D3; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        SharpenSettings current = _value.Current;
        if (!current.Enabled || current.Strength <= 0f)
        {
            return RenderResult.Skip;
        }
        _material.SetFloat(PxId, 1f / context.Destination.width);
        _material.SetFloat(PyId, 1f / context.Destination.height);
        _material.SetFloat(StrengthId, current.Strength);
        _material.SetFloat(ClampId, current.Clamp);
        context.CommandBuffer.Blit(context.Source, new RenderTargetIdentifier(context.Destination), _material);
        return RenderResult.Execute;
    }

    // Original initializer token=0x060001D4 nativeRVA=0x4A0DB70; field initializers preserve BeforeFieldInit.
}

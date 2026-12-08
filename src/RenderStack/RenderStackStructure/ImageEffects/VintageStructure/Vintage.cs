// NATIVE-BACKED GAME SOURCE. Optical filters; original reviewed leaves retained.
// Evidence: evidence/renderstack-optical-filters-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Utils;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.VintageStructure;

[Token(Token = "0x200002A")]
public class Vintage : IImageEffect
{
    [Token(Token = "0x200002B")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40000FD")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<VintageSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x40000F9")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int LookupTexId = Shader.PropertyToID("_LookupTex");

    [Token(Token = "0x40000FA")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int AmountId = Shader.PropertyToID("_Amount");

    [Token(Token = "0x40000FB")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _material;

    [Token(Token = "0x40000FC")]
    [FieldOffset(Offset = "0x18")]
    private readonly VolumeValue<VintageSettings> _value;

    [Token(Token = "0x1700005C")]
    public VolumeValue<VintageSettings> VolumeValue
    {
        [Token(Token = "0x60000E5")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060000E5 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x1700005D")]
    public bool IsEnabled
    {
        [Token(Token = "0x60000E6")]
        [Address(RVA = "0x49FD710", Offset = "0x49FC110", VA = "0x1849FD710", Slot = "4")]
        get
        {
            // Reimplemented token=0x060000E6; native variants in evidence/renderstack-optical-filters-native.json.
            // Evidence: evidence/renderstack-optical-filters-recovery.json.
            return _value.Current.Enabled;
        }
        [Token(Token = "0x60000E7")]
        [Address(RVA = "0x49FD760", Offset = "0x49FC160", VA = "0x1849FD760", Slot = "5")]
        set
        {
            // Reimplemented token=0x060000E7; native variants in evidence/renderstack-optical-filters-native.json.
            // Evidence: evidence/renderstack-optical-filters-recovery.json.
            VintageSettings baseline = _value.Baseline;
            baseline.Enabled = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x1700005E")]
    public Texture2D LookupTexture
    {
        [Token(Token = "0x60000E8")]
        [Address(RVA = "0x49FD910", Offset = "0x49FC310", VA = "0x1849FD910")]
        get
        {
            // Reimplemented token=0x060000E8; native variants in evidence/renderstack-optical-filters-native.json.
            // Evidence: evidence/renderstack-optical-filters-recovery.json.
            return _value.Current.LookupTexture;
        }
    }

    [Token(Token = "0x60000E9")]
    [Address(RVA = "0x49FD960", Offset = "0x49FC360", VA = "0x1849FD960")]
    public Vintage(ImageEffectContext context, VintageProfile profile)
    {
        // Reimplemented token=0x060000E9; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        VintageSettings initial = new VintageSettings(profile.IsEnabled, profile.LookupTexture, profile.Amount);
        _value = new VolumeValue<VintageSettings>(
            initial,
            _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<VintageSettings>.Normalizer(VintageSettings.Normalize)
        );
        _material = new Material(profile.Shader);
    }

    [Token(Token = "0x60000EA")]
    [Address(RVA = "0x49FDF10", Offset = "0x49FC910", VA = "0x1849FDF10", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x060000EA; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        _value.Dispose();
        RenderStackUtils.SafeDestroy(_material);
    }

    [Token(Token = "0x60000EB")]
    [Address(RVA = "0x49FE040", Offset = "0x49FCA40", VA = "0x1849FE040", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x060000EB; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        VintageSettings current = _value.Current;
        _material.SetTexture(LookupTexId, current.LookupTexture);
        _material.SetFloat(AmountId, current.Amount);
        context.CommandBuffer.Blit(context.Source, context.Destination, _material, 0);
        return RenderResult.Execute;
    }

    // Original initializer token=0x060000EC nativeRVA=0x49FE1F0; field initializers preserve BeforeFieldInit.
}

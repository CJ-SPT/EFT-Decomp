// NATIVE-BACKED GAME SOURCE. Tone-mapping and curve behavior; original reviewed leaves retained.
// Evidence: evidence/renderstack-tone-mapping-recovery.json; evidence/renderstack-tone-mapping-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Utils;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.TonemappingStructure;

[Token(Token = "0x2000049")]
public class Tonemapping : IImageEffect
{
    [Token(Token = "0x200004A")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4000203")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<TonemappingSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x40001FC")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int ToneParamsId = Shader.PropertyToID("_ToneParams");

    [Token(Token = "0x40001FD")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int SecondaryToneParamsId = Shader.PropertyToID("_SecondaryToneParams");

    [Token(Token = "0x40001FE")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int ShadowToneParamsId = Shader.PropertyToID("_ShadowParams");

    [Token(Token = "0x40001FF")]
    [FieldOffset(Offset = "0x10")]
    private readonly TonemappingProfile _profile;

    [Token(Token = "0x4000200")]
    [FieldOffset(Offset = "0x18")]
    private readonly VolumeValue<TonemappingSettings> _value;

    [Token(Token = "0x4000201")]
    [FieldOffset(Offset = "0x20")]
    private readonly Material _material;

    [Token(Token = "0x4000202")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Vector3 Values__BackingField;

    [Token(Token = "0x1700009B")]
    public VolumeValue<TonemappingSettings> VolumeValue
    {
        [Token(Token = "0x600018B")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600018B nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x1700009C")]
    public bool IsEnabled
    {
        [Token(Token = "0x600018C")]
        [Address(RVA = "0x4A0A7C0", Offset = "0x4A091C0", VA = "0x184A0A7C0", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600018C; native variants in evidence/renderstack-tone-mapping-native.json.
            // Evidence: evidence/renderstack-tone-mapping-recovery.json.
            return _value.Current.Enabled;
        }
        [Token(Token = "0x600018D")]
        [Address(RVA = "0x4A0A810", Offset = "0x4A09210", VA = "0x184A0A810", Slot = "5")]
        set
        {
            // Reimplemented token=0x0600018D; native variants in evidence/renderstack-tone-mapping-native.json.
            // Evidence: evidence/renderstack-tone-mapping-recovery.json.
            TonemappingSettings baseline = _value.Baseline;
            baseline.Enabled = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x1700009D")]
    public Vector3 Values
    {
        [Token(Token = "0x600018E")]
        [Address(RVA = "0xDC7230", Offset = "0xDC5C30", VA = "0x180DC7230")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600018E; native variants in evidence/renderstack-tone-mapping-native.json.
            // Evidence: evidence/renderstack-tone-mapping-recovery.json.
            return Values__BackingField;
        }
        [Token(Token = "0x600018F")]
        [Address(RVA = "0x1221C70", Offset = "0x1220670", VA = "0x181221C70")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600018F; native variants in evidence/renderstack-tone-mapping-native.json.
            // Evidence: evidence/renderstack-tone-mapping-recovery.json.
            Values__BackingField = value;
        }
    }

    [Token(Token = "0x6000190")]
    [Address(RVA = "0x4A0A980", Offset = "0x4A09380", VA = "0x184A0A980")]
    public Tonemapping(ImageEffectContext context, TonemappingProfile profile)
    {
        // Reimplemented token=0x06000190; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        _profile = profile;
        TonemappingSettings initial = default;
        initial.Enabled = profile.IsEnabled;
        Vector4 shadow = profile.ShadowToneValues;
        initial.ShadowPivot = shadow.x;
        initial.ShadowContrast = shadow.y;
        initial.ShadowBalance = shadow.w;
        _value = new VolumeValue<TonemappingSettings>(
            initial,
            _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<TonemappingSettings>.Normalizer(TonemappingSettings.Normalize)
        );
        Values = profile.Values;
        _material = new Material(profile.Shader);
    }

    [Token(Token = "0x6000191")]
    [Address(RVA = "0x4A0AE90", Offset = "0x4A09890", VA = "0x184A0AE90", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x06000191; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        _value.Dispose();
        RenderStackUtils.SafeDestroy(_material);
    }

    [Token(Token = "0x6000192")]
    [Address(RVA = "0x4A0AFC0", Offset = "0x4A099C0", VA = "0x184A0AFC0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x06000192; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        ApplyMode();
        TonemappingSettings current = _value.Current;
        Vector3 values = Values;
        _material.SetVector(ToneParamsId, new Vector4(values.x, values.y, values.z, values.z));
        Vector3 secondary = _profile.SecondaryToneValues;
        _material.SetVector(SecondaryToneParamsId, new Vector4(secondary.x, secondary.y, secondary.z, secondary.z));
        _material.SetVector(
            ShadowToneParamsId,
            new Vector4(current.ShadowPivot, current.ShadowContrast, _profile.ShadowToneValues.z, current.ShadowBalance)
        );
        context.CommandBuffer.Blit(context.Source, context.Destination, _material);
        return RenderResult.Execute;
    }

    [Token(Token = "0x6000193")]
    [Address(RVA = "0x4A0B340", Offset = "0x4A09D40", VA = "0x184A0B340")]
    private void ApplyMode()
    {
        // Reimplemented token=0x06000193; native variants in evidence/renderstack-tone-mapping-native.json.
        // Evidence: evidence/renderstack-tone-mapping-recovery.json.
        _material.DisableKeyword("PRISM_FILMIC_TONEMAP");
        _material.DisableKeyword("PRISM_ROMB_TONEMAP");
        _material.DisableKeyword("PRISM_ACES_TONEMAP");
        switch (_profile.TonemapType)
        {
            case TonemapType.Filmic:
                _material.EnableKeyword("PRISM_FILMIC_TONEMAP");
                break;
            case TonemapType.RomB:
                _material.EnableKeyword("PRISM_ROMB_TONEMAP");
                break;
            case TonemapType.ACES:
                _material.EnableKeyword("PRISM_ACES_TONEMAP");
                break;
        }
    }

    // Original initializer token=0x06000194 nativeRVA=0x4A0B460; field initializers preserve BeforeFieldInit.
}

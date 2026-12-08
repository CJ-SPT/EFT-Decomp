// NATIVE-BACKED GAME SOURCE. Optical filters; original reviewed leaves retained.
// Evidence: evidence/renderstack-optical-filters-recovery.json; evidence/renderstack-leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Utils;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.FisheyeStructure;

[Token(Token = "0x2000084")]
public class Fisheye : IImageEffect
{
    [Token(Token = "0x2000085")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x4000418")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<FisheyeSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x4000414")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int IntensityId = Shader.PropertyToID("_Intensity");

    [Token(Token = "0x4000415")]
    private const float ONE_OVER_BASE_SIZE = 5f / 32f;

    [Token(Token = "0x4000416")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _material;

    [Token(Token = "0x4000417")]
    [FieldOffset(Offset = "0x18")]
    private readonly VolumeValue<FisheyeSettings> _value;

    [Token(Token = "0x1700017D")]
    public VolumeValue<FisheyeSettings> VolumeValue
    {
        [Token(Token = "0x6000375")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000375 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x1700017E")]
    public bool IsEnabled
    {
        [Token(Token = "0x6000376")]
        [Address(RVA = "0x4A20500", Offset = "0x4A1EF00", VA = "0x184A20500", Slot = "4")]
        get
        {
            // Reimplemented token=0x06000376; native variants in evidence/renderstack-optical-filters-native.json.
            // Evidence: evidence/renderstack-optical-filters-recovery.json.
            return _value.Current.Enabled;
        }
        [Token(Token = "0x6000377")]
        [Address(RVA = "0x4A20550", Offset = "0x4A1EF50", VA = "0x184A20550", Slot = "5")]
        set
        {
            // Reimplemented token=0x06000377; native variants in evidence/renderstack-optical-filters-native.json.
            // Evidence: evidence/renderstack-optical-filters-recovery.json.
            FisheyeSettings baseline = _value.Baseline;
            baseline.Enabled = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x1700017F")]
    public float Intensity
    {
        [Token(Token = "0x6000378")]
        [Address(RVA = "0x4A205E0", Offset = "0x4A1EFE0", VA = "0x184A205E0")]
        get
        {
            // Reimplemented token=0x06000378; native variants in evidence/renderstack-optical-filters-native.json.
            // Evidence: evidence/renderstack-optical-filters-recovery.json.
            return _value.Current.Intensity;
        }
        [Token(Token = "0x6000379")]
        [Address(RVA = "0x4A20630", Offset = "0x4A1F030", VA = "0x184A20630")]
        set
        {
            // Reimplemented token=0x06000379; native variants in evidence/renderstack-optical-filters-native.json.
            // Evidence: evidence/renderstack-optical-filters-recovery.json.
            FisheyeSettings baseline = _value.Baseline;
            baseline.Intensity = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x17000180")]
    public float StrengthX
    {
        [Token(Token = "0x600037A")]
        [Address(RVA = "0x4A206D0", Offset = "0x4A1F0D0", VA = "0x184A206D0")]
        get
        {
            // Reimplemented token=0x0600037A; native variants in evidence/renderstack-optical-filters-native.json.
            // Evidence: evidence/renderstack-optical-filters-recovery.json.
            return _value.Current.StrengthX;
        }
        [Token(Token = "0x600037B")]
        [Address(RVA = "0x4A20720", Offset = "0x4A1F120", VA = "0x184A20720")]
        set
        {
            // Reimplemented token=0x0600037B; native variants in evidence/renderstack-optical-filters-native.json.
            // Evidence: evidence/renderstack-optical-filters-recovery.json.
            FisheyeSettings baseline = _value.Baseline;
            baseline.StrengthX = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x17000181")]
    public float StrengthY
    {
        [Token(Token = "0x600037C")]
        [Address(RVA = "0x4A207C0", Offset = "0x4A1F1C0", VA = "0x184A207C0")]
        get
        {
            // Reimplemented token=0x0600037C; native variants in evidence/renderstack-optical-filters-native.json.
            // Evidence: evidence/renderstack-optical-filters-recovery.json.
            return _value.Current.StrengthY;
        }
        [Token(Token = "0x600037D")]
        [Address(RVA = "0x4A20810", Offset = "0x4A1F210", VA = "0x184A20810")]
        set
        {
            // Reimplemented token=0x0600037D; native variants in evidence/renderstack-optical-filters-native.json.
            // Evidence: evidence/renderstack-optical-filters-recovery.json.
            FisheyeSettings baseline = _value.Baseline;
            baseline.StrengthY = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x600037E")]
    [Address(RVA = "0x4A208B0", Offset = "0x4A1F2B0", VA = "0x184A208B0")]
    public Fisheye(FisheyeProfile profile)
    {
        // Reimplemented token=0x0600037E; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        _material = new Material(profile.Shader);
        FisheyeSettings initial = new FisheyeSettings
        {
            Enabled = profile.IsEnabled,
            Intensity = profile.Intensity,
            StrengthX = profile.StrengthX,
            StrengthY = profile.StrengthY,
        };
        _value = new VolumeValue<FisheyeSettings>(
            initial,
            _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<FisheyeSettings>.Normalizer(FisheyeSettings.Normalize)
        );
    }

    [Token(Token = "0x600037F")]
    [Address(RVA = "0x4A20D40", Offset = "0x4A1F740", VA = "0x184A20D40", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x0600037F; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        _value.Dispose();
        RenderStackUtils.SafeDestroy(_material);
    }

    [Token(Token = "0x6000380")]
    [Address(RVA = "0x4A20E70", Offset = "0x4A1F870", VA = "0x184A20E70", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x06000380; native variants in evidence/renderstack-optical-filters-native.json.
        // Evidence: evidence/renderstack-optical-filters-recovery.json.
        if (!IsEnabled)
        {
            return RenderResult.Skip;
        }
        float aspect = (float)context.Source.width / context.Source.height;
        float horizontal = aspect * StrengthX * ONE_OVER_BASE_SIZE;
        float vertical = StrengthY * ONE_OVER_BASE_SIZE;
        float intensity = Intensity;
        _material.SetVector(IntensityId, new Vector4(intensity * horizontal, intensity * vertical, 0f, 0f));
        context.CommandBuffer.Blit(context.Source, context.Destination, _material);
        return RenderResult.Execute;
    }

    // Original initializer token=0x06000381 nativeRVA=0x4A21160; field initializers preserve BeforeFieldInit.
}

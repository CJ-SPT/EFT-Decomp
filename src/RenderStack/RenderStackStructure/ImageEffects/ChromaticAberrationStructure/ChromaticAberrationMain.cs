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

namespace RenderStackStructure.ImageEffects.ChromaticAberrationStructure;

[Token(Token = "0x20000BC")]
public class ChromaticAberrationMain : IImageEffect
{
    [Token(Token = "0x20000BD")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40005DF")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<ChromaticAberrationMainSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x40005DA")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int ShiftId = Shader.PropertyToID("_Shift");

    [Token(Token = "0x40005DB")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int WidthId = Shader.PropertyToID("_Width");

    [Token(Token = "0x40005DC")]
    [FieldOffset(Offset = "0x10")]
    private readonly VolumeValue<ChromaticAberrationMainSettings> _value;

    [Token(Token = "0x40005DD")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x40005DE")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int Aniso__BackingField;

    [Token(Token = "0x17000236")]
    public VolumeValue<ChromaticAberrationMainSettings> VolumeValue
    {
        [Token(Token = "0x600051E")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        get
        {
            // Reimplemented token=0x0600051E nativeRVA=0x747140.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000237")]
    public bool IsEnabled
    {
        [Token(Token = "0x600051F")]
        [Address(RVA = "0x4AA7640", Offset = "0x4AA6040", VA = "0x184AA7640", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600051F; native variants in evidence/renderstack-lens-filters-native.json.
            // Evidence: evidence/renderstack-lens-filters-recovery.json.
            return _value.Current.Enabled;
        }
        [Token(Token = "0x6000520")]
        [Address(RVA = "0x4AA7690", Offset = "0x4AA6090", VA = "0x184AA7690", Slot = "5")]
        set
        {
            // Reimplemented token=0x06000520; native variants in evidence/renderstack-lens-filters-native.json.
            // Evidence: evidence/renderstack-lens-filters-recovery.json.
            ChromaticAberrationMainSettings baseline = _value.Baseline;
            baseline.Enabled = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x17000238")]
    public int Aniso
    {
        [Token(Token = "0x6000521")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000521 nativeRVA=0x8093C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Aniso__BackingField;
        }
        [Token(Token = "0x6000522")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000522 nativeRVA=0x8093D0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Aniso__BackingField = value;
        }
    }

    [Token(Token = "0x17000239")]
    public float Shift
    {
        [Token(Token = "0x6000523")]
        [Address(RVA = "0x4AA7720", Offset = "0x4AA6120", VA = "0x184AA7720")]
        get
        {
            // Reimplemented token=0x06000523; native variants in evidence/renderstack-lens-filters-native.json.
            // Evidence: evidence/renderstack-lens-filters-recovery.json.
            return _value.Current.Shift;
        }
        [Token(Token = "0x6000524")]
        [Address(RVA = "0x4AA7770", Offset = "0x4AA6170", VA = "0x184AA7770")]
        set
        {
            // Reimplemented token=0x06000524; native variants in evidence/renderstack-lens-filters-native.json.
            // Evidence: evidence/renderstack-lens-filters-recovery.json.
            ChromaticAberrationMainSettings baseline = _value.Baseline;
            baseline.Shift = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x1700023A")]
    public float Width
    {
        [Token(Token = "0x6000525")]
        [Address(RVA = "0x4AA7810", Offset = "0x4AA6210", VA = "0x184AA7810")]
        get
        {
            // Reimplemented token=0x06000525; native variants in evidence/renderstack-lens-filters-native.json.
            // Evidence: evidence/renderstack-lens-filters-recovery.json.
            return _value.Current.Width;
        }
        [Token(Token = "0x6000526")]
        [Address(RVA = "0x4AA7860", Offset = "0x4AA6260", VA = "0x184AA7860")]
        set
        {
            // Reimplemented token=0x06000526; native variants in evidence/renderstack-lens-filters-native.json.
            // Evidence: evidence/renderstack-lens-filters-recovery.json.
            ChromaticAberrationMainSettings baseline = _value.Baseline;
            baseline.Width = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x1700023B")]
    public bool Simple
    {
        [Token(Token = "0x6000527")]
        [Address(RVA = "0x4AA7900", Offset = "0x4AA6300", VA = "0x184AA7900")]
        get
        {
            // Reimplemented token=0x06000527; native variants in evidence/renderstack-lens-filters-native.json.
            // Evidence: evidence/renderstack-lens-filters-recovery.json.
            return _value.Current.Simple;
        }
        [Token(Token = "0x6000528")]
        [Address(RVA = "0x4AA7950", Offset = "0x4AA6350", VA = "0x184AA7950")]
        set
        {
            // Reimplemented token=0x06000528; native variants in evidence/renderstack-lens-filters-native.json.
            // Evidence: evidence/renderstack-lens-filters-recovery.json.
            ChromaticAberrationMainSettings baseline = _value.Baseline;
            baseline.Simple = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x1700023C")]
    public Material Material
    {
        [Token(Token = "0x6000529")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x06000529 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._material;
        }
    }

    [Token(Token = "0x600052A")]
    [Address(RVA = "0x4AA79E0", Offset = "0x4AA63E0", VA = "0x184AA79E0")]
    public ChromaticAberrationMain(ChromaticAberrationMainProfile profile)
    {
        // Reimplemented token=0x0600052A; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        ChromaticAberrationMainSettings initial = new ChromaticAberrationMainSettings
        {
            Enabled = profile.IsEnabled,
            Shift = profile.Shift,
            Width = profile.Width,
            Simple = profile.Simple,
        };
        _value = new VolumeValue<ChromaticAberrationMainSettings>(
            initial,
            _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<ChromaticAberrationMainSettings>.Normalizer(
                ChromaticAberrationMainSettings.Normalize
            )
        );
        _material = new Material(profile.Shader);
        Aniso = profile.Aniso;
    }

    [Token(Token = "0x600052B")]
    [Address(RVA = "0x4AA7E70", Offset = "0x4AA6870", VA = "0x184AA7E70", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x0600052B; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        _value.Dispose();
        RenderStackUtils.SafeDestroy(_material);
    }

    [Token(Token = "0x600052C")]
    [Address(RVA = "0x4AA7FA0", Offset = "0x4AA69A0", VA = "0x184AA7FA0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x0600052C; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        RenderTexture source = context.Source;
        RenderTexture destination = context.Destination;
        ChromaticAberrationMainSettings current = _value.Current;
        _material.SetFloat(WidthId, current.Width);
        float shift = current.Shift;
        _material.SetVector(ShiftId, new Vector4(1f - shift, 1f + shift, 1f - shift * 0.5f, 1f + shift * 0.5f));
        source.anisoLevel = Aniso;
        source.filterMode = FilterMode.Bilinear;
        context.CommandBuffer.Blit(source, new RenderTargetIdentifier(destination), _material, current.Simple ? 0 : 1);
        return RenderResult.Execute;
    }

    // Original initializer token=0x0600052D nativeRVA=0x4AA81F0; field initializers preserve BeforeFieldInit.
}

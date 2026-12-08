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

[Token(Token = "0x20000BA")]
public class ChromaticAberration : IImageEffect
{
    [Token(Token = "0x20000BB")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40005D9")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<ChromaticAberrationSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x40005D4")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int ShiftId = Shader.PropertyToID("_Shift");

    [Token(Token = "0x40005D5")]
    [FieldOffset(Offset = "0x10")]
    private readonly ChromaticAberrationProfile _profile;

    [Token(Token = "0x40005D6")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x40005D7")]
    [FieldOffset(Offset = "0x20")]
    private readonly VolumeValue<ChromaticAberrationSettings> _value;

    [Token(Token = "0x40005D8")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private int Aniso__BackingField;

    [Token(Token = "0x17000232")]
    public VolumeValue<ChromaticAberrationSettings> VolumeValue
    {
        [Token(Token = "0x6000513")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        get
        {
            // Reimplemented token=0x06000513 nativeRVA=0x710A10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000233")]
    public bool IsEnabled
    {
        [Token(Token = "0x6000514")]
        [Address(RVA = "0x4AA6C20", Offset = "0x4AA5620", VA = "0x184AA6C20", Slot = "4")]
        get
        {
            // Reimplemented token=0x06000514; native variants in evidence/renderstack-lens-filters-native.json.
            // Evidence: evidence/renderstack-lens-filters-recovery.json.
            return _value.Current.Enabled;
        }
        [Token(Token = "0x6000515")]
        [Address(RVA = "0x4AA6C70", Offset = "0x4AA5670", VA = "0x184AA6C70", Slot = "5")]
        set
        {
            // Reimplemented token=0x06000515; native variants in evidence/renderstack-lens-filters-native.json.
            // Evidence: evidence/renderstack-lens-filters-recovery.json.
            ChromaticAberrationSettings baseline = _value.Baseline;
            baseline.Enabled = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x17000234")]
    public int Aniso
    {
        [Token(Token = "0x6000516")]
        [Address(RVA = "0x75EB90", Offset = "0x75D590", VA = "0x18075EB90")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000516 nativeRVA=0x75EB90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Aniso__BackingField;
        }
        [Token(Token = "0x6000517")]
        [Address(RVA = "0x75EBA0", Offset = "0x75D5A0", VA = "0x18075EBA0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000517 nativeRVA=0x75EBA0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Aniso__BackingField = value;
        }
    }

    [Token(Token = "0x17000235")]
    public float Shift
    {
        [Token(Token = "0x6000518")]
        [Address(RVA = "0x4AA6CF0", Offset = "0x4AA56F0", VA = "0x184AA6CF0")]
        get
        {
            // Reimplemented token=0x06000518; native variants in evidence/renderstack-lens-filters-native.json.
            // Evidence: evidence/renderstack-lens-filters-recovery.json.
            return _value.Current.Shift;
        }
        [Token(Token = "0x6000519")]
        [Address(RVA = "0x4AA6D40", Offset = "0x4AA5740", VA = "0x184AA6D40")]
        set
        {
            // Reimplemented token=0x06000519; native variants in evidence/renderstack-lens-filters-native.json.
            // Evidence: evidence/renderstack-lens-filters-recovery.json.
            ChromaticAberrationSettings baseline = _value.Baseline;
            baseline.Shift = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x600051A")]
    [Address(RVA = "0x4AA6DC0", Offset = "0x4AA57C0", VA = "0x184AA6DC0")]
    public ChromaticAberration(ImageEffectContext context, ChromaticAberrationProfile profile)
    {
        // Reimplemented token=0x0600051A; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        ChromaticAberrationSettings initial = new ChromaticAberrationSettings { Enabled = profile.IsEnabled, Shift = profile.Shift };
        _value = new VolumeValue<ChromaticAberrationSettings>(
            initial,
            _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<ChromaticAberrationSettings>.Normalizer(
                ChromaticAberrationSettings.Normalize
            )
        );
        _profile = profile;
        _material = new Material(_profile.Shader);
        Aniso = profile.Aniso;
    }

    [Token(Token = "0x600051B")]
    [Address(RVA = "0x4AA7290", Offset = "0x4AA5C90", VA = "0x184AA7290", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x0600051B; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        _value.Dispose();
        RenderStackUtils.SafeDestroy(_material);
    }

    [Token(Token = "0x600051C")]
    [Address(RVA = "0x4AA73C0", Offset = "0x4AA5DC0", VA = "0x184AA73C0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x0600051C; native variants in evidence/renderstack-lens-filters-native.json.
        // Evidence: evidence/renderstack-lens-filters-recovery.json.
        RenderTexture source = context.Source;
        RenderTexture destination = context.Destination;
        float shift = _value.Current.Shift;
        _material.SetVector(ShiftId, new Vector4(1f - shift, 1f + shift, 1f - shift * 0.5f, 1f + shift * 0.5f));
        source.anisoLevel = Aniso;
        source.filterMode = FilterMode.Bilinear;
        context.CommandBuffer.Blit(source, new RenderTargetIdentifier(destination), _material, _profile.Simple ? 0 : 1);
        return RenderResult.Execute;
    }

    // Original initializer token=0x0600051D nativeRVA=0x4AA75E0; field initializers preserve BeforeFieldInit.
}

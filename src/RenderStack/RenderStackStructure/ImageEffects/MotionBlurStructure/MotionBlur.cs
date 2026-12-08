// NATIVE-BACKED GAME SOURCE. Blur-chain behavior; original reviewed leaves retained.
// Evidence: evidence/renderstack-blur-chain-recovery.json; evidence/renderstack-blur-chain-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ImageEffects.MotionBlurStructure;

[Token(Token = "0x2000067")]
public class MotionBlur : IImageEffect
{
    [Token(Token = "0x2000068")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x400032A")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<MotionBlurSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x4000324")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int MainTexId = Shader.PropertyToID("_MainTex");

    [Token(Token = "0x4000325")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int AccumOrigId = Shader.PropertyToID("_AccumOrig");

    [Token(Token = "0x4000326")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _material;

    [Token(Token = "0x4000327")]
    [FieldOffset(Offset = "0x18")]
    private readonly VolumeValue<MotionBlurSettings> _value;

    [Token(Token = "0x4000328")]
    [FieldOffset(Offset = "0x20")]
    private RenderTexture _accumTexture;

    [Token(Token = "0x4000329")]
    [FieldOffset(Offset = "0x28")]
    private bool _appliedEnabled;

    [Token(Token = "0x1700011E")]
    public VolumeValue<MotionBlurSettings> VolumeValue
    {
        [Token(Token = "0x60002A5")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x060002A5 nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x1700011F")]
    public bool IsEnabled
    {
        [Token(Token = "0x60002A6")]
        [Address(RVA = "0x4A16AC0", Offset = "0x4A154C0", VA = "0x184A16AC0", Slot = "4")]
        get
        {
            // Reimplemented token=0x060002A6; native variants in evidence/renderstack-blur-chain-native.json.
            // Evidence: evidence/renderstack-blur-chain-recovery.json.
            return _value.Current.Enabled;
        }
        [Token(Token = "0x60002A7")]
        [Address(RVA = "0x4A16B10", Offset = "0x4A15510", VA = "0x184A16B10", Slot = "5")]
        set
        {
            // Reimplemented token=0x060002A7; native variants in evidence/renderstack-blur-chain-native.json.
            // Evidence: evidence/renderstack-blur-chain-recovery.json.
            MotionBlurSettings baseline = _value.Baseline;
            baseline.Enabled = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x60002A8")]
    [Address(RVA = "0x4A16B90", Offset = "0x4A15590", VA = "0x184A16B90")]
    public MotionBlur(ImageEffectContext context, MotionBlurProfile profile)
    {
        // Reimplemented token=0x060002A8; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        MotionBlurSettings initial = default;
        initial.Enabled = profile.IsEnabled;
        initial.Amount = profile.BlurAmount;
        _value = new VolumeValue<MotionBlurSettings>(
            initial,
            _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<MotionBlurSettings>.Normalizer(MotionBlurSettings.Normalize)
        );
        _appliedEnabled = IsEnabled;
        _value.CurrentChanged += OnCurrentChanged;
        _material = new Material(profile.Shader);
    }

    [Token(Token = "0x60002A9")]
    [Address(RVA = "0x4A17180", Offset = "0x4A15B80", VA = "0x184A17180", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x060002A9; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        _value.Dispose();
        RenderStackUtils.SafeDestroy(_material);
        RenderStackUtils.ReleaseAndDestroyRt(ref _accumTexture);
    }

    [Token(Token = "0x60002AA")]
    [Address(RVA = "0x4A172C0", Offset = "0x4A15CC0", VA = "0x184A172C0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x060002AA; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        RecreateAccumTex(context);
        _material.SetTexture(MainTexId, _accumTexture);
        _material.SetFloat(AccumOrigId, 1f - _value.Current.Amount);
        context.CommandBuffer.Blit(context.Source, _accumTexture, _material);
        context.CommandBuffer.Blit(_accumTexture, context.Destination);
        return RenderResult.Execute;
    }

    [Token(Token = "0x60002AB")]
    [Address(RVA = "0x4A174D0", Offset = "0x4A15ED0", VA = "0x184A174D0")]
    private void OnCurrentChanged()
    {
        // Reimplemented token=0x060002AB; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        bool enabled = IsEnabled;
        if (enabled && !_appliedEnabled)
        {
            RenderStackUtils.ReleaseAndDestroyRt(ref _accumTexture);
        }
        _appliedEnabled = enabled;
    }

    [Token(Token = "0x60002AC")]
    [Address(RVA = "0x4A17570", Offset = "0x4A15F70", VA = "0x184A17570")]
    private void RecreateAccumTex(ImageEffectContext context)
    {
        // Reimplemented token=0x060002AC; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        if (!_accumTexture || _accumTexture.width != context.Source.width || _accumTexture.height != context.Source.height)
        {
            RenderStackUtils.ReleaseAndDestroyRt(ref _accumTexture);
            _accumTexture = new RenderTexture(context.Source.width, context.Source.height, 0, RenderTextureFormat.Default);
            _accumTexture.name = "MotionBlur RT";
            _accumTexture.hideFlags = HideFlags.HideAndDontSave;
            context.CommandBuffer.Blit(context.Source, _accumTexture);
        }
    }

    // Original initializer token=0x060002AD nativeRVA=0x4A178E0; field initializers preserve BeforeFieldInit.
}

// NATIVE-BACKED GAME SOURCE. Classic and Fast Bloom; original reviewed leaves retained.
// Evidence: evidence/renderstack-bloom-pair-recovery.json; evidence/renderstack-bloom-pair-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ImageEffects.BloomStructure;

[Token(Token = "0x20000C2")]
public class Bloom : IImageEffect
{
    [Token(Token = "0x20000C3")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40005FA")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<BloomSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x40005F0")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int OffsetsId = Shader.PropertyToID("offsets");

    [Token(Token = "0x40005F1")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int IntensityId = Shader.PropertyToID("_Intensity");

    [Token(Token = "0x40005F2")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int ColorBufferId = Shader.PropertyToID("_ColorBuffer");

    [Token(Token = "0x40005F3")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int ThresholdId = Shader.PropertyToID("threshold");

    [Token(Token = "0x40005F4")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int UseSrcAlphaAsMaskId = Shader.PropertyToID("useSrcAlphaAsMask");

    [Token(Token = "0x40005F5")]
    [FieldOffset(Offset = "0x10")]
    private readonly BloomProfile _profile;

    [Token(Token = "0x40005F6")]
    [FieldOffset(Offset = "0x18")]
    private readonly VolumeValue<BloomSettings> _value;

    [Token(Token = "0x40005F7")]
    [FieldOffset(Offset = "0x20")]
    private readonly Material _separableBlurMaterial;

    [Token(Token = "0x40005F8")]
    [FieldOffset(Offset = "0x28")]
    private readonly Material _screenBlend;

    [Token(Token = "0x40005F9")]
    [FieldOffset(Offset = "0x30")]
    private readonly Material _brightPassFilterMaterial;

    [Token(Token = "0x17000246")]
    public VolumeValue<BloomSettings> VolumeValue
    {
        [Token(Token = "0x600053F")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        get
        {
            // Reimplemented token=0x0600053F nativeRVA=0x765DD0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x17000247")]
    public bool IsEnabled
    {
        [Token(Token = "0x6000540")]
        [Address(RVA = "0x4AA8490", Offset = "0x4AA6E90", VA = "0x184AA8490", Slot = "4")]
        get
        {
            // Reimplemented token=0x06000540; native variants in evidence/renderstack-bloom-pair-native.json.
            // Evidence: evidence/renderstack-bloom-pair-recovery.json.
            return _value.Current.Enabled;
        }
        [Token(Token = "0x6000541")]
        [Address(RVA = "0x4AA84E0", Offset = "0x4AA6EE0", VA = "0x184AA84E0", Slot = "5")]
        set
        {
            // Reimplemented token=0x06000541; native variants in evidence/renderstack-bloom-pair-native.json.
            // Evidence: evidence/renderstack-bloom-pair-recovery.json.
            BloomSettings baseline = _value.Baseline;
            baseline.Enabled = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x6000542")]
    [Address(RVA = "0x4AA8620", Offset = "0x4AA7020", VA = "0x184AA8620")]
    public Bloom(ImageEffectContext context, BloomProfile profile)
    {
        // Reimplemented token=0x06000542; native variants in evidence/renderstack-bloom-pair-native.json.
        // Evidence: evidence/renderstack-bloom-pair-recovery.json.
        if (profile.Hdr != HDRBloomMode.On && profile.Hdr != HDRBloomMode.Off)
        {
            throw new InvalidOperationException("Bloom HDR mode is invalid");
        }
        _profile = profile;
        BloomSettings initial = new BloomSettings
        {
            Enabled = profile.IsEnabled,
            Intensity = profile.BloomIntensity,
            Threshold = profile.BloomThreshold,
            Spread = profile.SepBlurSpread,
            ThresholdMax = profile.Hdr == HDRBloomMode.On ? float.MaxValue : 0.999f,
        };
        _value = new VolumeValue<BloomSettings>(
            initial,
            _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<BloomSettings>.Normalizer(BloomSettings.Normalize)
        );
        _separableBlurMaterial = new Material(profile.SeparableBlurShader);
        _screenBlend = new Material(profile.ScreenBlendShader);
        _brightPassFilterMaterial = new Material(profile.BrightPassFilterShader);
    }

    [Token(Token = "0x6000543")]
    [Address(RVA = "0x4AA8C20", Offset = "0x4AA7620", VA = "0x184AA8C20", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x06000543; native variants in evidence/renderstack-bloom-pair-native.json.
        // Evidence: evidence/renderstack-bloom-pair-recovery.json.
        _value.Dispose();
        RenderStackUtils.SafeDestroy(_separableBlurMaterial);
        RenderStackUtils.SafeDestroy(_screenBlend);
        RenderStackUtils.SafeDestroy(_brightPassFilterMaterial);
    }

    [Token(Token = "0x6000544")]
    [Address(RVA = "0x4AA8D70", Offset = "0x4AA7770", VA = "0x184AA8D70", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x06000544; native variants in evidence/renderstack-bloom-pair-native.json.
        // Evidence: evidence/renderstack-bloom-pair-recovery.json.
        CommandBuffer commandBuffer = context.CommandBuffer;
        BloomSettings settings = _value.Current;
        HDRBloomMode hdr = _profile.Hdr;
        BloomScreenBlendMode blendMode = hdr == HDRBloomMode.On ? BloomScreenBlendMode.Add : _profile.ScreenBlendMode;
        int width = context.Source.width;
        int height = context.Source.height;
        RenderTextureFormat format = hdr == HDRBloomMode.On ? RenderTextureFormat.ARGBHalf : RenderTextureFormat.ARGB32;
        int original = context.TargetPool.Get();
        int half = context.TargetPool.Get();
        int quarter = context.TargetPool.Get();
        int bright = context.TargetPool.Get();
        int temporary = context.TargetPool.Get();
        float aspect = (float)width / height;
        commandBuffer.GetTemporaryRT(original, context.Source.descriptor, FilterMode.Point);
        commandBuffer.GetTemporaryRT(half, width / 2, height / 2, 0, FilterMode.Bilinear, format, RenderTextureReadWrite.Default, 1, false);
        commandBuffer.GetTemporaryRT(
            quarter,
            width / 4,
            height / 4,
            0,
            FilterMode.Bilinear,
            format,
            RenderTextureReadWrite.Default,
            1,
            false
        );
        commandBuffer.GetTemporaryRT(
            bright,
            width / 4,
            height / 4,
            0,
            FilterMode.Bilinear,
            format,
            RenderTextureReadWrite.Default,
            1,
            false
        );
        commandBuffer.GetTemporaryRT(
            temporary,
            width / 4,
            height / 4,
            0,
            FilterMode.Bilinear,
            format,
            RenderTextureReadWrite.Default,
            1,
            false
        );
        commandBuffer.Blit(context.Source, original);
        commandBuffer.Blit((RenderTargetIdentifier)original, half, _screenBlend, 2);
        commandBuffer.Blit((RenderTargetIdentifier)half, quarter, _screenBlend, 2);
        BrightFilter(settings.Threshold, hdr == HDRBloomMode.On, quarter, bright, commandBuffer);
        for (int i = 0; i < _profile.BloomBlurIterations; i++)
        {
            int source = i == 0 ? bright : quarter;
            float spread = (1f + i * 0.5f) * settings.Spread;
            commandBuffer.SetGlobalVector(OffsetsId, new Vector4(0f, spread * (1f / 512f), 0f, 0f));
            commandBuffer.Blit((RenderTargetIdentifier)source, temporary, _separableBlurMaterial);
            commandBuffer.SetGlobalVector(OffsetsId, new Vector4(spread / aspect * (1f / 512f), 0f, 0f, 0f));
            commandBuffer.Blit((RenderTargetIdentifier)temporary, quarter, _separableBlurMaterial);
        }
        _screenBlend.SetFloat(IntensityId, settings.Intensity);
        commandBuffer.SetGlobalTexture(ColorBufferId, original);
        commandBuffer.Blit((RenderTargetIdentifier)quarter, context.Destination, _screenBlend, (int)blendMode);
        commandBuffer.ReleaseTemporaryRT(original);
        commandBuffer.ReleaseTemporaryRT(half);
        commandBuffer.ReleaseTemporaryRT(quarter);
        commandBuffer.ReleaseTemporaryRT(bright);
        commandBuffer.ReleaseTemporaryRT(temporary);
        return RenderResult.Execute;
    }

    [Token(Token = "0x6000545")]
    [Address(RVA = "0x4AA9D40", Offset = "0x4AA8740", VA = "0x184AA9D40")]
    private void BrightFilter(
        float threshold,
        bool useHdr,
        RenderTargetIdentifier from,
        RenderTargetIdentifier to,
        CommandBuffer commandBuffer
    )
    {
        // Reimplemented token=0x06000545; native variants in evidence/renderstack-bloom-pair-native.json.
        // Evidence: evidence/renderstack-bloom-pair-recovery.json.
        float scale = useHdr ? 1f : 1f / (1f - threshold);
        _brightPassFilterMaterial.SetVector(ThresholdId, new Vector4(threshold, scale, 0f, 0f));
        _brightPassFilterMaterial.SetFloat(UseSrcAlphaAsMaskId, _profile.UseSrcAlphaAsMask);
        commandBuffer.Blit(from, to, _brightPassFilterMaterial);
    }

    // Original initializer token=0x06000546 nativeRVA=0x4AA9EE0; field initializers preserve BeforeFieldInit.
}

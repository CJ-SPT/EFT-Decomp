// NATIVE-BACKED GAME SOURCE. Digital Glitch; prior reviewed leaf bodies retained.
// Evidence: evidence/renderstack-digital-glitch-recovery.json; evidence/renderstack-digital-glitch-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ImageEffects.DigitalGlitchStructure;

[Token(Token = "0x2000099")]
public class DigitalGlitch : IImageEffect
{
    [Token(Token = "0x400048C")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _material;

    [Token(Token = "0x400048D")]
    [FieldOffset(Offset = "0x18")]
    private readonly DigitalGlitchProfile _profile;

    [Token(Token = "0x400048E")]
    [FieldOffset(Offset = "0x20")]
    private float _startTime;

    [Token(Token = "0x400048F")]
    [FieldOffset(Offset = "0x24")]
    private bool _isPlaying;

    [Token(Token = "0x4000490")]
    [FieldOffset(Offset = "0x25")]
    private bool _completionSent;

    [Token(Token = "0x4000491")]
    [FieldOffset(Offset = "0x28")]
    private int _appliedBlurQuality = -1;

    [Token(Token = "0x4000492")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private Action m_Started;

    [Token(Token = "0x4000493")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private Action m_Completed;

    [Token(Token = "0x4000494")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private Action m_Stopped;

    [Token(Token = "0x4000495")]
    [FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x170001BE")]
    public bool IsEnabled
    {
        [Token(Token = "0x600040F")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600040F nativeRVA=0x751BB0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x6000410")]
        [Address(RVA = "0x751BC0", Offset = "0x7505C0", VA = "0x180751BC0", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000410 nativeRVA=0x751BC0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x14000004")]
    public event Action Started
    {
        [Token(Token = "0x6000409")]
        [Address(RVA = "0x4A274A0", Offset = "0x4A25EA0", VA = "0x184A274A0")]
        [CompilerGenerated]
        add
        {
            // Reimplemented token=0x06000409; native variants in evidence/renderstack-digital-glitch-native.json.
            // Evidence: evidence/renderstack-digital-glitch-recovery.json.
            Action previous = m_Started;
            Action observed;
            do
            {
                observed = previous;
                Action next = (Action)Delegate.Combine(observed, value);
                previous = Interlocked.CompareExchange(ref m_Started, next, observed);
            } while (!ReferenceEquals(previous, observed));
        }
        [Token(Token = "0x600040A")]
        [Address(RVA = "0x4A27590", Offset = "0x4A25F90", VA = "0x184A27590")]
        [CompilerGenerated]
        remove
        {
            // Reimplemented token=0x0600040A; native variants in evidence/renderstack-digital-glitch-native.json.
            // Evidence: evidence/renderstack-digital-glitch-recovery.json.
            Action previous = m_Started;
            Action observed;
            do
            {
                observed = previous;
                Action next = (Action)Delegate.Remove(observed, value);
                previous = Interlocked.CompareExchange(ref m_Started, next, observed);
            } while (!ReferenceEquals(previous, observed));
        }
    }

    [Token(Token = "0x14000005")]
    public event Action Completed
    {
        [Token(Token = "0x600040B")]
        [Address(RVA = "0x4A27680", Offset = "0x4A26080", VA = "0x184A27680")]
        [CompilerGenerated]
        add
        {
            // Reimplemented token=0x0600040B; native variants in evidence/renderstack-digital-glitch-native.json.
            // Evidence: evidence/renderstack-digital-glitch-recovery.json.
            Action previous = m_Completed;
            Action observed;
            do
            {
                observed = previous;
                Action next = (Action)Delegate.Combine(observed, value);
                previous = Interlocked.CompareExchange(ref m_Completed, next, observed);
            } while (!ReferenceEquals(previous, observed));
        }
        [Token(Token = "0x600040C")]
        [Address(RVA = "0x4A27770", Offset = "0x4A26170", VA = "0x184A27770")]
        [CompilerGenerated]
        remove
        {
            // Reimplemented token=0x0600040C; native variants in evidence/renderstack-digital-glitch-native.json.
            // Evidence: evidence/renderstack-digital-glitch-recovery.json.
            Action previous = m_Completed;
            Action observed;
            do
            {
                observed = previous;
                Action next = (Action)Delegate.Remove(observed, value);
                previous = Interlocked.CompareExchange(ref m_Completed, next, observed);
            } while (!ReferenceEquals(previous, observed));
        }
    }

    [Token(Token = "0x14000006")]
    public event Action Stopped
    {
        [Token(Token = "0x600040D")]
        [Address(RVA = "0x4A27860", Offset = "0x4A26260", VA = "0x184A27860")]
        [CompilerGenerated]
        add
        {
            // Reimplemented token=0x0600040D; native variants in evidence/renderstack-digital-glitch-native.json.
            // Evidence: evidence/renderstack-digital-glitch-recovery.json.
            Action previous = m_Stopped;
            Action observed;
            do
            {
                observed = previous;
                Action next = (Action)Delegate.Combine(observed, value);
                previous = Interlocked.CompareExchange(ref m_Stopped, next, observed);
            } while (!ReferenceEquals(previous, observed));
        }
        [Token(Token = "0x600040E")]
        [Address(RVA = "0x4A27950", Offset = "0x4A26350", VA = "0x184A27950")]
        [CompilerGenerated]
        remove
        {
            // Reimplemented token=0x0600040E; native variants in evidence/renderstack-digital-glitch-native.json.
            // Evidence: evidence/renderstack-digital-glitch-recovery.json.
            Action previous = m_Stopped;
            Action observed;
            do
            {
                observed = previous;
                Action next = (Action)Delegate.Remove(observed, value);
                previous = Interlocked.CompareExchange(ref m_Stopped, next, observed);
            } while (!ReferenceEquals(previous, observed));
        }
    }

    [Token(Token = "0x6000411")]
    [Address(RVA = "0x4A27A40", Offset = "0x4A26440", VA = "0x184A27A40")]
    public DigitalGlitch(DigitalGlitchProfile profile)
    {
        // Reimplemented token=0x06000411; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
        IsEnabled = profile.IsEnabled;
        _profile = profile;
        _material = new Material(_profile.Shader);
    }

    [Token(Token = "0x6000412")]
    [Address(RVA = "0x4A27B90", Offset = "0x4A26590", VA = "0x184A27B90", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x06000412; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
        RenderStackUtils.SafeDestroy(_material);
    }

    [Token(Token = "0x6000413")]
    [Address(RVA = "0x4A27BF0", Offset = "0x4A265F0", VA = "0x184A27BF0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x06000413; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
        if (!IsEnabled)
            return RenderResult.Skip;
        GetActiveStages(out bool hasBlur, out bool hasPixelation, out bool hasOverlay);
        float elapsed = Mathf.Max(0f, Time.unscaledTime - _startTime);
        float duration = CalculateSequentialPlaybackDuration(hasBlur, hasPixelation, hasOverlay);
        if (_profile.AutoDisableOnComplete && duration != float.PositiveInfinity && elapsed >= duration)
        {
            CompletePlayback();
            return RenderResult.Skip;
        }
        EvaluateSequentialStageProgress(
            elapsed,
            hasBlur,
            hasPixelation,
            hasOverlay,
            out float blurProgress,
            out float pixelationProgress,
            out float overlayProgress
        );
        ApplySettings(_profile, elapsed, hasBlur, hasPixelation, blurProgress, pixelationProgress, overlayProgress);
        float blurBlend = Mathf.Clamp01(blurProgress * _profile.BlurIntensity);
        float pixelationBlend = Mathf.Clamp01(pixelationProgress * _profile.PixelationIntensity);
        bool useBlur = hasBlur && blurBlend > 0.0001f && !(pixelationBlend >= DigitalGlitchIds.SKIP_BLUR_PIXELATION_BLEND_THRESHOLD);
        _material.SetFloat(DigitalGlitchIds.SkipBlurId, useBlur ? 0f : 1f);
        RenderTexture first = null;
        RenderTexture second = null;
        try
        {
            if (useBlur)
            {
                int width = Mathf.Max(1, context.Source.width / DigitalGlitchIds.BLUR_DOWNSAMPLE);
                int height = Mathf.Max(1, context.Source.height / DigitalGlitchIds.BLUR_DOWNSAMPLE);
                first = RenderTexture.GetTemporary(width, height, 0, context.Source.format, RenderTextureReadWrite.Default, 1);
                second = RenderTexture.GetTemporary(width, height, 0, context.Source.format, RenderTextureReadWrite.Default, 1);
                first.filterMode = FilterMode.Bilinear;
                second.filterMode = FilterMode.Bilinear;
                first.wrapMode = TextureWrapMode.Clamp;
                second.wrapMode = TextureWrapMode.Clamp;
                context.CommandBuffer.Blit(context.Source, first, _material, DigitalGlitchIds.PASS_DOWNSAMPLE_4);
                context.CommandBuffer.Blit(first, second, _material, DigitalGlitchIds.PASS_QUARTER_KAWASE);
                _material.SetTexture(DigitalGlitchIds.BlurTexId, second);
            }
            context.CommandBuffer.Blit(context.Source, context.Destination, _material, DigitalGlitchIds.PASS_COMPOSITE);
            return RenderResult.Execute;
        }
        finally
        {
            if (first)
                RenderTexture.ReleaseTemporary(first);
            if (second)
                RenderTexture.ReleaseTemporary(second);
        }
    }

    [Token(Token = "0x6000414")]
    [Address(RVA = "0x4A28840", Offset = "0x4A27240", VA = "0x184A28840")]
    public void Play()
    {
        // Reimplemented token=0x06000414; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
        StartPlayback(true);
    }

    [Token(Token = "0x6000415")]
    [Address(RVA = "0x4A288C0", Offset = "0x4A272C0", VA = "0x184A288C0")]
    public void Stop(bool invokeStoppedEvent = true)
    {
        // Reimplemented token=0x06000415; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
        _isPlaying = false;
        _completionSent = false;
        IsEnabled = false;
        if (invokeStoppedEvent)
            m_Stopped?.Invoke();
    }

    [Token(Token = "0x6000416")]
    [Address(RVA = "0x4A288F0", Offset = "0x4A272F0", VA = "0x184A288F0")]
    private void StartPlayback(bool invokeStartedEvent)
    {
        // Reimplemented token=0x06000416; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
        _isPlaying = true;
        _completionSent = false;
        _startTime = Time.unscaledTime;
        IsEnabled = true;
        if (invokeStartedEvent)
            m_Started?.Invoke();
    }

    [Token(Token = "0x6000417")]
    [Address(RVA = "0x4A28980", Offset = "0x4A27380", VA = "0x184A28980")]
    private void CompletePlayback()
    {
        // Reimplemented token=0x06000417; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
        if (_completionSent)
            return;
        _isPlaying = false;
        _completionSent = true;
        m_Completed?.Invoke();
    }

    [Token(Token = "0x6000418")]
    [Address(RVA = "0x4A289B0", Offset = "0x4A273B0", VA = "0x184A289B0")]
    private void ApplySettings(
        DigitalGlitchProfile profile,
        float elapsed,
        bool hasBlur,
        bool hasPixelation,
        float blurProgress,
        float pixelationProgress,
        float overlayProgress
    )
    {
        // Reimplemented token=0x06000418; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
        int quality = Mathf.Clamp(profile.BlurQuality, 1, 4);
        _material.SetFloat(DigitalGlitchIds.BlurIntensityId, profile.BlurIntensity);
        _material.SetFloat(DigitalGlitchIds.BlurProgressId, blurProgress);
        _material.SetFloat(DigitalGlitchIds.BlurStrengthId, profile.BlurStrength);
        _material.SetFloat(DigitalGlitchIds.BlurQualityId, quality);
        ApplyBlurQualityKeyword(quality);
        _material.SetFloat(DigitalGlitchIds.PixelationIntensityId, profile.PixelationIntensity);
        _material.SetFloat(DigitalGlitchIds.PixelationProgressId, pixelationProgress);
        _material.SetFloat(DigitalGlitchIds.PixelationStrengthId, Mathf.Max(1f, profile.PixelationStrength));
        _material.SetFloat(DigitalGlitchIds.OverlayIntensityId, profile.OverlayIntensity);
        _material.SetFloat(DigitalGlitchIds.OverlayProgressId, overlayProgress);
        _material.SetFloat(DigitalGlitchIds.OverlayStrengthId, Mathf.Max(0f, profile.OverlayStrength));
        _material.SetFloat(DigitalGlitchIds.OverlayAlphaId, Mathf.Clamp01(profile.OverlayAlpha));
        _material.SetColor(DigitalGlitchIds.OverlayBackgroundColorId, profile.OverlayBackgroundColor);
        ApplyOverlayAtlasSettings(profile, elapsed, hasBlur, hasPixelation);
    }

    [Token(Token = "0x6000419")]
    [Address(RVA = "0x4A28E00", Offset = "0x4A27800", VA = "0x184A28E00")]
    private void ApplyBlurQualityKeyword(int blurQuality)
    {
        // Reimplemented token=0x06000419; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
        blurQuality = Mathf.Clamp(blurQuality, 1, 4);
        if (_appliedBlurQuality == blurQuality)
            return;
        if (_appliedBlurQuality >= 1 && _appliedBlurQuality <= 4)
        {
            string keyword = DigitalGlitchUtils.GetBlurQualityKeyword(_appliedBlurQuality);
            _material.DisableKeyword(keyword);
        }
        string nextKeyword = DigitalGlitchUtils.GetBlurQualityKeyword(blurQuality);
        _material.EnableKeyword(nextKeyword);
        _appliedBlurQuality = blurQuality;
    }

    [Token(Token = "0x600041A")]
    [Address(RVA = "0x4A28E90", Offset = "0x4A27890", VA = "0x184A28E90")]
    private void GetActiveStages(out bool hasBlur, out bool hasPixelation, out bool hasOverlay)
    {
        // Reimplemented token=0x0600041A; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
        hasBlur = _profile.BlurIntensity > 0f && _profile.BlurStrength > 0f;
        hasPixelation = _profile.PixelationIntensity > 0f && _profile.PixelationStrength > 1f;
        hasOverlay = _profile.OverlayIntensity > 0f && _profile.OverlayStrength > 0f && _profile.OverlayAlpha > 0f && _profile.OverlayAtlas;
    }

    [Token(Token = "0x600041B")]
    [Address(RVA = "0x4A29030", Offset = "0x4A27A30", VA = "0x184A29030")]
    private void EvaluateSequentialStageProgress(
        float elapsed,
        bool hasBlur,
        bool hasPixelation,
        bool hasOverlay,
        out float blurProgress,
        out float pixelationProgress,
        out float overlayProgress
    )
    {
        // Reimplemented token=0x0600041B; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
        blurProgress = 0f;
        pixelationProgress = 0f;
        overlayProgress = 0f;
        float cursor = 0f;
        if (hasBlur)
        {
            float start = cursor + _profile.BlurStartTime;
            blurProgress = DigitalGlitchUtils.EvaluateStageProgress(
                elapsed,
                start,
                _profile.BlurDuration,
                _profile.BlurFadeInTime,
                _profile.BlurSpeed
            );
            cursor = DigitalGlitchUtils.CalculateStageEndTime(start, _profile.BlurDuration, _profile.BlurSpeed);
        }
        if (hasPixelation)
        {
            float start = cursor + _profile.PixelationStartTime;
            pixelationProgress = DigitalGlitchUtils.EvaluateStageProgress(
                elapsed,
                start,
                _profile.PixelationDuration,
                _profile.PixelationFadeInTime,
                _profile.PixelationSpeed
            );
            cursor = DigitalGlitchUtils.CalculateStageEndTime(start, _profile.PixelationDuration, _profile.PixelationSpeed);
        }
        if (hasOverlay)
        {
            float start = cursor + _profile.OverlayStartTime;
            overlayProgress = DigitalGlitchUtils.EvaluateStageProgress(
                elapsed,
                start,
                _profile.OverlayDuration,
                _profile.OverlayFadeInTime,
                _profile.OverlaySpeed
            );
        }
    }

    [Token(Token = "0x600041C")]
    [Address(RVA = "0x4A29220", Offset = "0x4A27C20", VA = "0x184A29220")]
    private float CalculateSequentialPlaybackDuration(bool hasBlur, bool hasPixelation, bool hasOverlay)
    {
        // Reimplemented token=0x0600041C; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
        float cursor = 0f;
        if (hasBlur)
            cursor = DigitalGlitchUtils.CalculateStageEndTime(
                cursor + Mathf.Max(0f, _profile.BlurStartTime),
                _profile.BlurDuration,
                _profile.BlurSpeed
            );
        if (hasPixelation)
            cursor = DigitalGlitchUtils.CalculateStageEndTime(
                cursor + Mathf.Max(0f, _profile.PixelationStartTime),
                _profile.PixelationDuration,
                _profile.PixelationSpeed
            );
        if (hasOverlay)
            cursor = DigitalGlitchUtils.CalculateStageEndTime(
                cursor + Mathf.Max(0f, _profile.OverlayStartTime),
                _profile.OverlayDuration,
                _profile.OverlaySpeed
            );
        return cursor;
    }

    [Token(Token = "0x600041D")]
    [Address(RVA = "0x4A29320", Offset = "0x4A27D20", VA = "0x184A29320")]
    private void ApplyOverlayAtlasSettings(DigitalGlitchProfile profile, float elapsed, bool hasBlur, bool hasPixelation)
    {
        // Reimplemented token=0x0600041D; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
        Texture2D atlas = profile.OverlayAtlas;
        bool enabled = atlas;
        _material.SetTexture(DigitalGlitchIds.OverlayAtlasId, atlas);
        _material.SetFloat(DigitalGlitchIds.OverlayAtlasEnabledId, enabled ? 1f : 0f);
        _material.SetFloat(DigitalGlitchIds.OverlayAtlasContrastId, profile.OverlayAtlasContrast);
        int cell = 0;
        if (enabled)
        {
            float start = CalculateOverlayAbsoluteStartTime(hasBlur, hasPixelation);
            float localTime = Mathf.Max(0f, elapsed - start);
            float stageTime = localTime * Mathf.Max(0f, profile.OverlaySpeed);
            float rate = profile.OverlayAtlasFrameRate;
            int frame = 0;
            if (!(rate <= 0.0001f))
                frame = Mathf.FloorToInt(rate * stageTime);
            cell = profile.OverlayAtlasRandomize
                ? DigitalGlitchUtils.HashToAtlasCell(frame, profile.OverlayAtlasSeed)
                : DigitalGlitchUtils.PositiveModulo(frame, DigitalGlitchIds.OVERLAY_ATLAS_FRAME_COUNT);
        }
        _material.SetVector(DigitalGlitchIds.OverlayAtlasFrameId, new Vector4(cell % 4, 3 - cell / 4, 0.25f, 0.25f));
    }

    [Token(Token = "0x600041E")]
    [Address(RVA = "0x4A29780", Offset = "0x4A28180", VA = "0x184A29780")]
    private float CalculateOverlayAbsoluteStartTime(bool hasBlur, bool hasPixelation)
    {
        // Reimplemented token=0x0600041E; native variants in evidence/renderstack-digital-glitch-native.json.
        // Evidence: evidence/renderstack-digital-glitch-recovery.json.
        float cursor = 0f;
        if (hasBlur)
            cursor = DigitalGlitchUtils.CalculateStageEndTime(
                cursor + Mathf.Max(0f, _profile.BlurStartTime),
                _profile.BlurDuration,
                _profile.BlurSpeed
            );
        if (hasPixelation)
            cursor = DigitalGlitchUtils.CalculateStageEndTime(
                cursor + Mathf.Max(0f, _profile.PixelationStartTime),
                _profile.PixelationDuration,
                _profile.PixelationSpeed
            );
        return cursor + Mathf.Max(0f, _profile.OverlayStartTime);
    }
}

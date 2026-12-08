// NATIVE-BACKED GAME SOURCE. Autoexposure behavior; original reviewed leaves retained.
// Evidence: evidence/renderstack-autoexposure-recovery.json; evidence/renderstack-autoexposure-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using RenderStackStructure.Utils;
using UnityEngine;
using UnityEngine.Rendering;

namespace RenderStackStructure.ImageEffects.AutoexposureStructure;

[Token(Token = "0x20000D1")]
public class Autoexposure : IImageEffect
{
    [Token(Token = "0x20000D2")]
    [CompilerGenerated]
    private static class _003C_003EO
    {
        [Token(Token = "0x40006B4")]
        [FieldOffset(Offset = "0x0")]
        public static VolumeValue<AutoexposureSettings>.Normalizer _003C0_003E__Normalize;
    }

    [Token(Token = "0x40006A4")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int BrightnessTextureId = Shader.PropertyToID("_BrightnessTexture");

    [Token(Token = "0x40006A5")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int ExposureLowerLimitId = Shader.PropertyToID("_ExposureLowerLimit");

    [Token(Token = "0x40006A6")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int ExposureUpperLimitId = Shader.PropertyToID("_ExposureUpperLimit");

    [Token(Token = "0x40006A7")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int ExposureMiddleGreyId = Shader.PropertyToID("_ExposureMiddleGrey");

    [Token(Token = "0x40006A8")]
    [FieldOffset(Offset = "0x10")]
    private static readonly int ExposureSpeedId = Shader.PropertyToID("_ExposureSpeed");

    [Token(Token = "0x40006A9")]
    [FieldOffset(Offset = "0x14")]
    private static readonly int TempTex1 = Shader.PropertyToID("_ExposureTmp1");

    [Token(Token = "0x40006AA")]
    [FieldOffset(Offset = "0x18")]
    private static readonly int TempTex2 = Shader.PropertyToID("_ExposureTmp2");

    [Token(Token = "0x40006AB")]
    private const string PyramidSampleName = "Prepare Pyramid";

    [Token(Token = "0x40006AC")]
    private const int TargetSize = 1;

    [Token(Token = "0x40006AD")]
    private const int ReduceRatio = 2;

    [Token(Token = "0x40006AE")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _composeMaterial;

    [Token(Token = "0x40006AF")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _pyramidMaterial;

    [Token(Token = "0x40006B0")]
    [FieldOffset(Offset = "0x20")]
    private readonly RenderTexture _adaptationTex;

    [Token(Token = "0x40006B1")]
    [FieldOffset(Offset = "0x28")]
    private readonly VolumeValue<AutoexposureSettings> _value;

    [Token(Token = "0x40006B2")]
    [FieldOffset(Offset = "0x30")]
    private bool _firstRun = true;

    [Token(Token = "0x40006B3")]
    [FieldOffset(Offset = "0x31")]
    private bool _appliedEnabled;

    [Token(Token = "0x1700028B")]
    public VolumeValue<AutoexposureSettings> VolumeValue
    {
        [Token(Token = "0x60005C4")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        get
        {
            // Reimplemented token=0x060005C4 nativeRVA=0x7246A0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x1700028C")]
    public bool IsEnabled
    {
        [Token(Token = "0x60005C5")]
        [Address(RVA = "0x4AAF410", Offset = "0x4AADE10", VA = "0x184AAF410", Slot = "4")]
        get
        {
            // Reimplemented token=0x060005C5; native variants in evidence/renderstack-autoexposure-native.json.
            // Evidence: evidence/renderstack-autoexposure-recovery.json.
            return _value.Current.Enabled;
        }
        [Token(Token = "0x60005C6")]
        [Address(RVA = "0x4AAF460", Offset = "0x4AADE60", VA = "0x184AAF460", Slot = "5")]
        set
        {
            // Reimplemented token=0x060005C6; native variants in evidence/renderstack-autoexposure-native.json.
            // Evidence: evidence/renderstack-autoexposure-recovery.json.
            AutoexposureSettings baseline = _value.Baseline;
            baseline.Enabled = value;
            _value.Baseline = baseline;
        }
    }

    [Token(Token = "0x60005C7")]
    [Address(RVA = "0x4AAF4F0", Offset = "0x4AADEF0", VA = "0x184AAF4F0")]
    public Autoexposure(ImageEffectContext context, AutoexposureProfile profile)
    {
        // Reimplemented token=0x060005C7; native variants in evidence/renderstack-autoexposure-native.json.
        // Evidence: evidence/renderstack-autoexposure-recovery.json.
        AutoexposureSettings initial = new AutoexposureSettings
        {
            Enabled = profile.IsEnabled,
            TargetGrey = profile.ExposureMiddleGrey,
            Range = new Vector2(profile.ExposureLowerLimit, profile.ExposureUpperLimit),
            Speed = profile.ExposureSpeed,
        };
        _value = new VolumeValue<AutoexposureSettings>(
            initial,
            _003C_003EO._003C0_003E__Normalize ??= new VolumeValue<AutoexposureSettings>.Normalizer(AutoexposureSettings.Normalize)
        );
        _appliedEnabled = IsEnabled;
        _value.CurrentChanged += OnCurrentChanged;
        _composeMaterial = new Material(profile.ComposeShader);
        _pyramidMaterial = new Material(profile.ExposurePyramid);
        _adaptationTex = new RenderTexture(TargetSize, TargetSize, 0, RenderTextureFormat.ARGB32)
        {
            name = "Current Adaptation Tex",
            filterMode = FilterMode.Bilinear,
            autoGenerateMips = false,
        };
    }

    [Token(Token = "0x60005C8")]
    [Address(RVA = "0x4AAFC80", Offset = "0x4AAE680", VA = "0x184AAFC80", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x060005C8; native variants in evidence/renderstack-autoexposure-native.json.
        // Evidence: evidence/renderstack-autoexposure-recovery.json.
        _value.Dispose();
        RenderStackUtils.SafeDestroy(_adaptationTex);
        RenderStackUtils.SafeDestroy(_composeMaterial);
        RenderStackUtils.SafeDestroy(_pyramidMaterial);
    }

    [Token(Token = "0x60005C9")]
    [Address(RVA = "0x4AAFDD0", Offset = "0x4AAE7D0", VA = "0x184AAFDD0", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x060005C9; native variants in evidence/renderstack-autoexposure-native.json.
        // Evidence: evidence/renderstack-autoexposure-recovery.json.
        UpdateShaderValues();
        int sourceTex = context.TargetPool.Get();
        RenderTextureDescriptor descriptor = context.Source.descriptor;
        context.CommandBuffer.GetTemporaryRT(sourceTex, descriptor);
        context.CommandBuffer.Blit(context.Source, sourceTex);
        RenderPyramid(context.CommandBuffer, sourceTex, context.Source.width / ReduceRatio);
        context.CommandBuffer.Blit(sourceTex, new RenderTargetIdentifier(context.Destination), _composeMaterial);
        context.CommandBuffer.ReleaseTemporaryRT(sourceTex);
        _firstRun = false;
        return RenderResult.Execute;
    }

    [Token(Token = "0x60005CA")]
    [Address(RVA = "0x4AB00D0", Offset = "0x4AAEAD0", VA = "0x184AB00D0")]
    private void OnCurrentChanged()
    {
        // Reimplemented token=0x060005CA; native variants in evidence/renderstack-autoexposure-native.json.
        // Evidence: evidence/renderstack-autoexposure-recovery.json.
        bool enabled = IsEnabled;
        if (enabled && !_appliedEnabled)
        {
            _firstRun = true;
        }
        _appliedEnabled = enabled;
    }

    [Token(Token = "0x60005CB")]
    [Address(RVA = "0x4AB0130", Offset = "0x4AAEB30", VA = "0x184AB0130")]
    private void RenderPyramid(CommandBuffer commandBuffer, int sourceTex, int screenWidth)
    {
        // Reimplemented token=0x060005CB; native variants in evidence/renderstack-autoexposure-native.json.
        // Evidence: evidence/renderstack-autoexposure-recovery.json.
        int size = screenWidth / ReduceRatio;
        RenderTextureDescriptor descriptor = new RenderTextureDescriptor(size, size, RenderTextureFormat.ARGBHalf, 0);
        int current = TempTex1;
        int next = TempTex2;
        commandBuffer.BeginSample(PyramidSampleName);
        commandBuffer.GetTemporaryRT(TempTex1, descriptor, FilterMode.Bilinear);
        commandBuffer.Blit(sourceTex, current, _pyramidMaterial, 0);
        while (size > TargetSize)
        {
            size = Mathf.Max(TargetSize, size / ReduceRatio);
            commandBuffer.GetTemporaryRT(
                next,
                new RenderTextureDescriptor(size, size, RenderTextureFormat.ARGBHalf, 0),
                FilterMode.Bilinear
            );
            commandBuffer.Blit(current, next, _pyramidMaterial, 1);
            commandBuffer.ReleaseTemporaryRT(current);
            current = current == TempTex1 ? TempTex2 : TempTex1;
            next = next == TempTex1 ? TempTex2 : TempTex1;
        }
        if (_firstRun)
        {
            commandBuffer.Blit(current, new RenderTargetIdentifier(_adaptationTex));
        }
        else
        {
            commandBuffer.Blit(current, new RenderTargetIdentifier(_adaptationTex), _pyramidMaterial, 2);
        }
        commandBuffer.ReleaseTemporaryRT(current);
        commandBuffer.EndSample(PyramidSampleName);
    }

    [Token(Token = "0x60005CC")]
    [Address(RVA = "0x4AB0AE0", Offset = "0x4AAF4E0", VA = "0x184AB0AE0")]
    private void UpdateShaderValues()
    {
        // Reimplemented token=0x060005CC; native variants in evidence/renderstack-autoexposure-native.json.
        // Evidence: evidence/renderstack-autoexposure-recovery.json.
        AutoexposureSettings current = _value.Current;
        _composeMaterial.SetTexture(BrightnessTextureId, _adaptationTex);
        _composeMaterial.SetFloat(ExposureLowerLimitId, current.Range.x);
        _composeMaterial.SetFloat(ExposureUpperLimitId, current.Range.y);
        _composeMaterial.SetFloat(ExposureMiddleGreyId, current.TargetGrey);
        _pyramidMaterial.SetTexture(BrightnessTextureId, _adaptationTex);
        _pyramidMaterial.SetFloat(ExposureSpeedId, current.Speed);
        _pyramidMaterial.SetFloat(ExposureLowerLimitId, current.Range.x);
        _pyramidMaterial.SetFloat(ExposureUpperLimitId, current.Range.y);
        _pyramidMaterial.SetFloat(ExposureMiddleGreyId, current.TargetGrey);
    }

    // Original initializer token=0x060005CD nativeRVA=0x4AB0D10; field initializers preserve BeforeFieldInit.
}

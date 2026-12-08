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

namespace RenderStackStructure.ImageEffects.FastBloomStructure;

[Token(Token = "0x2000091")]
public class FastBloom : IImageEffect
{
    [Token(Token = "0x4000459")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int ParameterId = Shader.PropertyToID("_Parameter");

    [Token(Token = "0x400045A")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int BloomId = Shader.PropertyToID("_Bloom");

    [Token(Token = "0x400045B")]
    [FieldOffset(Offset = "0x10")]
    private readonly FastBloomProfile _profile;

    [Token(Token = "0x400045C")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x400045D")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x400045E")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float Intensity__BackingField;

    [Token(Token = "0x400045F")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private float Threshold__BackingField;

    [Token(Token = "0x4000460")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private float BlurSize__BackingField;

    [Token(Token = "0x4000461")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private int BlurIterations__BackingField;

    [Token(Token = "0x170001A1")]
    public bool IsEnabled
    {
        [Token(Token = "0x60003C6")]
        [Address(RVA = "0x6C3750", Offset = "0x6C2150", VA = "0x1806C3750", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003C6 nativeRVA=0x6C3750.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60003C7")]
        [Address(RVA = "0x6C3760", Offset = "0x6C2160", VA = "0x1806C3760", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060003C7 nativeRVA=0x6C3760.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x170001A2")]
    public float Intensity
    {
        [Token(Token = "0x60003C8")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003C8 nativeRVA=0x8CD1E0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Intensity__BackingField;
        }
        [Token(Token = "0x60003C9")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060003C9 nativeRVA=0x8CD380.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Intensity__BackingField = value;
        }
    }

    [Token(Token = "0x170001A3")]
    public float Threshold
    {
        [Token(Token = "0x60003CA")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003CA nativeRVA=0x8BCB50.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.Threshold__BackingField;
        }
        [Token(Token = "0x60003CB")]
        [Address(RVA = "0x8BCB60", Offset = "0x8BB560", VA = "0x1808BCB60")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060003CB nativeRVA=0x8BCB60.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.Threshold__BackingField = value;
        }
    }

    [Token(Token = "0x170001A4")]
    public float BlurSize
    {
        [Token(Token = "0x60003CC")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003CC nativeRVA=0x8E9200.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.BlurSize__BackingField;
        }
        [Token(Token = "0x60003CD")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060003CD nativeRVA=0x8E9210.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.BlurSize__BackingField = value;
        }
    }

    [Token(Token = "0x170001A5")]
    public int BlurIterations
    {
        [Token(Token = "0x60003CE")]
        [Address(RVA = "0x7C63F0", Offset = "0x7C4DF0", VA = "0x1807C63F0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003CE nativeRVA=0x7C63F0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.BlurIterations__BackingField;
        }
        [Token(Token = "0x60003CF")]
        [Address(RVA = "0x7C6400", Offset = "0x7C4E00", VA = "0x1807C6400")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060003CF nativeRVA=0x7C6400.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.BlurIterations__BackingField = value;
        }
    }

    [Token(Token = "0x60003D0")]
    [Address(RVA = "0x4A23780", Offset = "0x4A22180", VA = "0x184A23780")]
    public FastBloom(FastBloomProfile profile)
    {
        // Reimplemented token=0x060003D0; native variants in evidence/renderstack-bloom-pair-native.json.
        // Evidence: evidence/renderstack-bloom-pair-recovery.json.
        IsEnabled = profile.IsEnabled;
        _profile = profile;
        _material = new Material(_profile.Shader);
        Intensity = profile.Intensity;
        Threshold = profile.Threshold;
        BlurSize = profile.BlurSize;
        BlurIterations = profile.BlurIterations;
    }

    [Token(Token = "0x60003D1")]
    [Address(RVA = "0x4A238F0", Offset = "0x4A222F0", VA = "0x184A238F0", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x060003D1; native variants in evidence/renderstack-bloom-pair-native.json.
        // Evidence: evidence/renderstack-bloom-pair-recovery.json.
        RenderStackUtils.SafeDestroy(_material);
    }

    [Token(Token = "0x60003D2")]
    [Address(RVA = "0x4A23950", Offset = "0x4A22350", VA = "0x184A23950", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x060003D2; native variants in evidence/renderstack-bloom-pair-native.json.
        // Evidence: evidence/renderstack-bloom-pair-recovery.json.
        if (!IsEnabled)
        {
            return RenderResult.Skip;
        }
        bool lowResolution = _profile.GetResolution == FastBloomProfile.Resolution.Low;
        int divisor = lowResolution ? 4 : 2;
        float widthModifier = lowResolution ? 0.5f : 1f;
        float threshold = Threshold;
        float blurSize = widthModifier * BlurSize;
        float intensity = Intensity;
        context.CommandBuffer.SetGlobalVector(ParameterId, new Vector4(blurSize, 0f, threshold, intensity));
        context.Source.filterMode = FilterMode.Bilinear;
        int width = context.Source.width / divisor;
        int height = context.Source.height / divisor;
        int current = context.TargetPool.Get();
        context.CommandBuffer.GetTemporaryRT(current, width, height, 0, FilterMode.Bilinear);
        context.CommandBuffer.Blit(context.Source, current, _material, 1);
        FastBloomProfile.BlurType blurType = _profile.Blur;
        for (int i = 0; i < BlurIterations; i++)
        {
            threshold = Threshold;
            blurSize = widthModifier * BlurSize + i;
            CommandBuffer commandBuffer = context.CommandBuffer;
            intensity = Intensity;
            commandBuffer.SetGlobalVector(ParameterId, new Vector4(blurSize, 0f, threshold, intensity));
            int second = context.TargetPool.Get();
            context.CommandBuffer.GetTemporaryRT(second, width, height, 0, FilterMode.Bilinear);
            context.CommandBuffer.Blit(
                (RenderTargetIdentifier)current,
                second,
                _material,
                blurType == FastBloomProfile.BlurType.Standard ? 2 : 4
            );
            context.CommandBuffer.ReleaseTemporaryRT(current);
            current = context.TargetPool.Get();
            context.CommandBuffer.GetTemporaryRT(current, width, height, 0, FilterMode.Bilinear);
            context.CommandBuffer.Blit(
                (RenderTargetIdentifier)second,
                current,
                _material,
                blurType == FastBloomProfile.BlurType.Standard ? 3 : 5
            );
            context.CommandBuffer.ReleaseTemporaryRT(second);
        }
        context.CommandBuffer.SetGlobalTexture(BloomId, current);
        context.CommandBuffer.Blit(context.Source, context.Destination, _material, 0);
        context.CommandBuffer.ReleaseTemporaryRT(current);
        return RenderResult.Execute;
    }

    // Original initializer token=0x060003D3 nativeRVA=0x4A24600; field initializers preserve BeforeFieldInit.
}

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

namespace RenderStackStructure.ImageEffects.KawaseBlurStructure;

[Token(Token = "0x200006B")]
public class KawaseBlur : IImageEffect
{
    [Token(Token = "0x4000330")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int StepId = Shader.PropertyToID("_KawaseStep");

    [Token(Token = "0x4000331")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int BlurredTexId = Shader.PropertyToID("_KawaseBlurredTex");

    [Token(Token = "0x4000332")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int IntensityId = Shader.PropertyToID("_KawaseIntensity");

    [Token(Token = "0x4000333")]
    [FieldOffset(Offset = "0x10")]
    private readonly Material _material;

    [Token(Token = "0x4000334")]
    [FieldOffset(Offset = "0x18")]
    private float _intensity;

    [Token(Token = "0x4000335")]
    [FieldOffset(Offset = "0x1C")]
    private float _radius;

    [Token(Token = "0x4000336")]
    [FieldOffset(Offset = "0x20")]
    private int _iterations;

    [Token(Token = "0x4000337")]
    [FieldOffset(Offset = "0x24")]
    private int _downsample;

    [Token(Token = "0x4000338")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x17000122")]
    public bool IsEnabled
    {
        [Token(Token = "0x60002B4")]
        [Address(RVA = "0x90B210", Offset = "0x909C10", VA = "0x18090B210", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060002B4 nativeRVA=0x90B210.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60002B5")]
        [Address(RVA = "0x90B200", Offset = "0x909C00", VA = "0x18090B200", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060002B5 nativeRVA=0x90B200.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x17000123")]
    public float Intensity
    {
        [Token(Token = "0x60002B6")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        get
        {
            // Reimplemented token=0x060002B6 nativeRVA=0x8B9A90.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._intensity;
        }
        [Token(Token = "0x60002B7")]
        [Address(RVA = "0x4A17A90", Offset = "0x4A16490", VA = "0x184A17A90")]
        set
        {
            // Reimplemented token=0x060002B7; native variants in evidence/renderstack-blur-chain-native.json.
            // Evidence: evidence/renderstack-blur-chain-recovery.json.
            _intensity = Mathf.Clamp01(value);
        }
    }

    [Token(Token = "0x17000124")]
    public float Radius
    {
        [Token(Token = "0x60002B8")]
        [Address(RVA = "0x8ADD10", Offset = "0x8AC710", VA = "0x1808ADD10")]
        get
        {
            // Reimplemented token=0x060002B8 nativeRVA=0x8ADD10.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._radius;
        }
        [Token(Token = "0x60002B9")]
        [Address(RVA = "0x4A17AB0", Offset = "0x4A164B0", VA = "0x184A17AB0")]
        set
        {
            // Reimplemented token=0x060002B9; native variants in evidence/renderstack-blur-chain-native.json.
            // Evidence: evidence/renderstack-blur-chain-recovery.json.
            _radius = Mathf.Clamp(value, 0f, 4f);
        }
    }

    [Token(Token = "0x17000125")]
    public int Iterations
    {
        [Token(Token = "0x60002BA")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        get
        {
            // Reimplemented token=0x060002BA nativeRVA=0x8093C0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._iterations;
        }
        [Token(Token = "0x60002BB")]
        [Address(RVA = "0x4A17AD0", Offset = "0x4A164D0", VA = "0x184A17AD0")]
        set
        {
            // Reimplemented token=0x060002BB; native variants in evidence/renderstack-blur-chain-native.json.
            // Evidence: evidence/renderstack-blur-chain-recovery.json.
            _iterations = Mathf.Clamp(value, 1, 8);
        }
    }

    [Token(Token = "0x17000126")]
    public int Downsample
    {
        [Token(Token = "0x60002BC")]
        [Address(RVA = "0x70EAE0", Offset = "0x70D4E0", VA = "0x18070EAE0")]
        get
        {
            // Reimplemented token=0x060002BC nativeRVA=0x70EAE0.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this._downsample;
        }
        [Token(Token = "0x60002BD")]
        [Address(RVA = "0x4A17AF0", Offset = "0x4A164F0", VA = "0x184A17AF0")]
        set
        {
            // Reimplemented token=0x060002BD; native variants in evidence/renderstack-blur-chain-native.json.
            // Evidence: evidence/renderstack-blur-chain-recovery.json.
            _downsample = Mathf.Clamp(value, 1, 4);
        }
    }

    [Token(Token = "0x60002BE")]
    [Address(RVA = "0x4A17B10", Offset = "0x4A16510", VA = "0x184A17B10")]
    public KawaseBlur(KawaseBlurProfile profile)
    {
        // Reimplemented token=0x060002BE; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        IsEnabled = profile.IsEnabled;
        Intensity = profile.Intensity;
        Radius = profile.Radius;
        Iterations = profile.Iterations;
        Downsample = profile.Downsample;
        _material = new Material(profile.Shader);
    }

    [Token(Token = "0x60002BF")]
    [Address(RVA = "0x4A17C60", Offset = "0x4A16660", VA = "0x184A17C60", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x060002BF; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        if (!IsEnabled || !_material || _intensity <= 0f || _radius <= 0f)
        {
            return RenderResult.Skip;
        }
        RenderTextureDescriptor descriptor = context.GetActiveTargetDescriptor();
        int width = Mathf.Max(1, descriptor.width / _downsample);
        int height = Mathf.Max(1, descriptor.height / _downsample);
        descriptor.width = width;
        descriptor.height = height;
        descriptor.depthBufferBits = 0;
        CommandBuffer cmd = context.CommandBuffer;
        int first = context.TargetPool.Get();
        cmd.GetTemporaryRT(first, descriptor, FilterMode.Bilinear);
        SetStep(cmd, 0, width, height);
        cmd.Blit(context.Source, first, _material, 0);
        int initialIterations = _iterations;
        int current = first;
        int second = 0;
        if (initialIterations > 1)
        {
            second = context.TargetPool.Get();
            cmd.GetTemporaryRT(second, descriptor, FilterMode.Bilinear);
            int other = second;
            for (int i = 1; i < _iterations; i++)
            {
                SetStep(cmd, i, width, height);
                cmd.Blit(current, other, _material, 0);
                int previous = current;
                current = other;
                other = previous;
            }
        }
        cmd.SetGlobalTexture(BlurredTexId, current);
        cmd.SetGlobalFloat(IntensityId, _intensity);
        cmd.Blit(context.Source, context.Destination, _material, 1);
        cmd.ReleaseTemporaryRT(first);
        if (initialIterations > 1)
        {
            cmd.ReleaseTemporaryRT(second);
        }
        return RenderResult.Execute;
    }

    [Token(Token = "0x60002C0")]
    [Address(RVA = "0x4A18440", Offset = "0x4A16E40", VA = "0x184A18440")]
    private void SetStep(CommandBuffer cmd, int iteration, int width, int height)
    {
        // Reimplemented token=0x060002C0; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        float step = (iteration + 0.5f) * _radius;
        cmd.SetGlobalVector(StepId, new Vector4(step / width, step / height, 0f, 0f));
    }

    [Token(Token = "0x60002C1")]
    [Address(RVA = "0x4A18580", Offset = "0x4A16F80", VA = "0x184A18580", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x060002C1; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        RenderStackUtils.SafeDestroy(_material);
    }

    // Original initializer token=0x060002C2 nativeRVA=0x4A185E0; field initializers preserve BeforeFieldInit.
}

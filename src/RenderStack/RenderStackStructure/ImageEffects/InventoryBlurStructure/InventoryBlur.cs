// NATIVE-BACKED GAME SOURCE. Blur-chain behavior; original reviewed leaves retained.
// Evidence: evidence/renderstack-blur-chain-recovery.json; evidence/renderstack-blur-chain-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.InventoryBlurStructure;

[Token(Token = "0x200006D")]
public class InventoryBlur : IImageEffect
{
    [Token(Token = "0x400033E")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int BlurTexId = Shader.PropertyToID("_BlurTex");

    [Token(Token = "0x400033F")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int ValueId = Shader.PropertyToID("_Value");

    [Token(Token = "0x4000340")]
    [FieldOffset(Offset = "0x10")]
    private readonly InventoryBlurProfile _profile;

    [Token(Token = "0x4000341")]
    [FieldOffset(Offset = "0x18")]
    private float _value;

    [Token(Token = "0x4000342")]
    [FieldOffset(Offset = "0x1C")]
    private float _time;

    [Token(Token = "0x4000343")]
    [FieldOffset(Offset = "0x20")]
    private bool _enabling;

    [Token(Token = "0x4000344")]
    [FieldOffset(Offset = "0x21")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x1700012C")]
    public bool IsEnabled
    {
        [Token(Token = "0x60002CA")]
        [Address(RVA = "0x6C3770", Offset = "0x6C2170", VA = "0x1806C3770", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060002CA nativeRVA=0x6C3770.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60002CB")]
        [Address(RVA = "0x6C3780", Offset = "0x6C2180", VA = "0x1806C3780", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060002CB nativeRVA=0x6C3780.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x60002CC")]
    [Address(RVA = "0x4A18870", Offset = "0x4A17270", VA = "0x184A18870")]
    public InventoryBlur(InventoryBlurProfile profile)
    {
        // Reimplemented token=0x060002CC; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        IsEnabled = profile.IsEnabled;
        _profile = profile;
        _value = 0f;
        _enabling = false;
    }

    [Token(Token = "0x60002CD")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x060002CD; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
    }

    [Token(Token = "0x60002CE")]
    [Address(RVA = "0x4A188F0", Offset = "0x4A172F0", VA = "0x184A188F0")]
    public void Enable(float time = 0.5f)
    {
        // Reimplemented token=0x060002CE; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        _time = time;
        _enabling = true;
        IsEnabled = true;
    }

    [Token(Token = "0x60002CF")]
    [Address(RVA = "0x174B3B0", Offset = "0x1749DB0", VA = "0x18174B3B0")]
    public void Disable()
    {
        // Reimplemented token=0x060002CF; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        _enabling = false;
    }

    [Token(Token = "0x60002D0")]
    [Address(RVA = "0x4A18900", Offset = "0x4A17300", VA = "0x184A18900", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x060002D0; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        UpdateTimer();
        return RenderInternal(context);
    }

    [Token(Token = "0x60002D1")]
    [Address(RVA = "0x4A18A20", Offset = "0x4A17420", VA = "0x184A18A20")]
    private void UpdateTimer()
    {
        // Reimplemented token=0x060002D1; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        float delta = _time > 0f ? Time.deltaTime / _time : 1f;
        if (_enabling)
        {
            _value = Mathf.Clamp01(_value + delta);
        }
        else
        {
            _value = Mathf.Clamp01(_value - delta);
            if (Mathf.Epsilon > _value)
            {
                _value = 0f;
                IsEnabled = false;
            }
        }
    }

    [Token(Token = "0x60002D2")]
    [Address(RVA = "0x4A18B30", Offset = "0x4A17530", VA = "0x184A18B30")]
    private RenderResult RenderInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x060002D2; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        if (Mathf.Epsilon > _value)
        {
            return RenderResult.Skip;
        }
        int upsample = context.TargetPool.Get();
        int downsample = context.TargetPool.Get();
        int upsampleSize = (int)_profile.UpsampleTexDimension;
        context.CommandBuffer.GetTemporaryRT(upsample, upsampleSize, upsampleSize, 0, FilterMode.Bilinear);
        int downsampleSize = (int)_profile.DownsampleTexDimension;
        context.CommandBuffer.GetTemporaryRT(downsample, downsampleSize, downsampleSize, 0, FilterMode.Bilinear);
        context.CommandBuffer.Blit(context.Source, upsample);
        for (int i = 0; i < _profile.BlurCount; i++)
        {
            context.CommandBuffer.Blit(upsample, downsample);
            context.CommandBuffer.Blit(downsample, upsample);
        }
        context.CommandBuffer.SetGlobalTexture(BlurTexId, upsample);
        _profile.Material.SetFloat(ValueId, _value);
        context.CommandBuffer.Blit(context.Source, context.Destination, _profile.Material);
        context.CommandBuffer.ReleaseTemporaryRT(upsample);
        context.CommandBuffer.ReleaseTemporaryRT(downsample);
        return RenderResult.Execute;
    }

    // Original initializer token=0x060002D3 nativeRVA=0x4A19480; field initializers preserve BeforeFieldInit.
}

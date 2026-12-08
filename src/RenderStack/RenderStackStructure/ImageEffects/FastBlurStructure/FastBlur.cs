// NATIVE-BACKED GAME SOURCE. Blur-chain behavior; original reviewed leaves retained.
// Evidence: evidence/renderstack-blur-chain-recovery.json; evidence/renderstack-blur-chain-native.json.
// Original Token/Address/FieldOffset attributes remain navigation identities.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using RenderStackStructure.Core;
using UnityEngine;

namespace RenderStackStructure.ImageEffects.FastBlurStructure;

[Token(Token = "0x200008F")]
public class FastBlur : IImageEffect
{
    [Token(Token = "0x4000443")]
    [FieldOffset(Offset = "0x0")]
    private static readonly int BlurTexId = Shader.PropertyToID("_BlurTex");

    [Token(Token = "0x4000444")]
    [FieldOffset(Offset = "0x4")]
    private static readonly int UpsampleTexId = Shader.PropertyToID("_FastBlur_UpsampleTex");

    [Token(Token = "0x4000445")]
    [FieldOffset(Offset = "0x8")]
    private static readonly int DownsampleTexId = Shader.PropertyToID("_FastBlur_DownsampleTex");

    [Token(Token = "0x4000446")]
    [FieldOffset(Offset = "0xC")]
    private static readonly int ValueId = Shader.PropertyToID("_Value");

    [Token(Token = "0x4000447")]
    [FieldOffset(Offset = "0x10")]
    private readonly FastBlurProfile _profile;

    [Token(Token = "0x4000448")]
    [FieldOffset(Offset = "0x18")]
    private readonly Material _material;

    [Token(Token = "0x4000449")]
    [FieldOffset(Offset = "0x20")]
    private float _value;

    [Token(Token = "0x400044A")]
    [FieldOffset(Offset = "0x24")]
    private float _currentTime = 1f;

    [Token(Token = "0x400044B")]
    [FieldOffset(Offset = "0x28")]
    private float _timer = 1f;

    [Token(Token = "0x400044C")]
    [FieldOffset(Offset = "0x30")]
    private AnimationCurve _currentCurve;

    [Token(Token = "0x400044D")]
    [FieldOffset(Offset = "0x38")]
    private bool _isDead;

    [Token(Token = "0x400044E")]
    [FieldOffset(Offset = "0x3C")]
    private float _power;

    [Token(Token = "0x400044F")]
    [FieldOffset(Offset = "0x40")]
    [CompilerGenerated]
    private bool IsEnabled__BackingField;

    [Token(Token = "0x17000197")]
    public bool IsEnabled
    {
        [Token(Token = "0x60003B0")]
        [Address(RVA = "0x756830", Offset = "0x755230", VA = "0x180756830", Slot = "4")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060003B0 nativeRVA=0x756830.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            return this.IsEnabled__BackingField;
        }
        [Token(Token = "0x60003B1")]
        [Address(RVA = "0x756840", Offset = "0x755240", VA = "0x180756840", Slot = "5")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x060003B1 nativeRVA=0x756840.
            // Evidence: evidence/renderstack-leaf-accessors-recovery.json.
            this.IsEnabled__BackingField = value;
        }
    }

    [Token(Token = "0x60003B2")]
    [Address(RVA = "0x4A22610", Offset = "0x4A21010", VA = "0x184A22610")]
    public FastBlur(FastBlurProfile profile)
    {
        // Reimplemented token=0x060003B2; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        IsEnabled = profile.IsEnabled;
        _profile = profile;
        _currentCurve = _profile.HitCurve;
        _value = _profile.Value;
        _material = _profile.Material;
    }

    [Token(Token = "0x60003B3")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public void Dispose()
    {
        // Reimplemented token=0x060003B3; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
    }

    [Token(Token = "0x60003B4")]
    [Address(RVA = "0x4A22770", Offset = "0x4A21170", VA = "0x184A22770")]
    public void Hit(float power)
    {
        // Reimplemented token=0x060003B4; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        if (!_isDead)
        {
            _timer = 0f;
            _currentTime = _profile.HitTime;
            _currentCurve = _profile.HitCurve;
            _power = power;
            IsEnabled = true;
        }
    }

    [Token(Token = "0x60003B5")]
    [Address(RVA = "0x4A22800", Offset = "0x4A21200", VA = "0x184A22800")]
    public void Die()
    {
        // Reimplemented token=0x060003B5; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        if (!_isDead)
        {
            _timer = 0f;
            _currentTime = _profile.DeathTime;
            _currentCurve = _profile.DeathCurve;
            _isDead = true;
            IsEnabled = true;
        }
    }

    [Token(Token = "0x60003B6")]
    [Address(RVA = "0x4A22890", Offset = "0x4A21290", VA = "0x184A22890")]
    public void Reset()
    {
        // Reimplemented token=0x060003B6; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        _timer = 1f;
        _value = 0f;
        _isDead = false;
        IsEnabled = false;
        _currentCurve = _profile.HitCurve;
    }

    [Token(Token = "0x60003B7")]
    [Address(RVA = "0x4A22910", Offset = "0x4A21310", VA = "0x184A22910", Slot = "6")]
    public RenderResult Render(ImageEffectContext context)
    {
        // Reimplemented token=0x060003B7; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        UpdateTimer();
        return RenderInternal(context);
    }

    [Token(Token = "0x60003B8")]
    [Address(RVA = "0x4A22A60", Offset = "0x4A21460", VA = "0x184A22A60")]
    private RenderResult RenderInternal(ImageEffectContext context)
    {
        // Reimplemented token=0x060003B8; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        if (Mathf.Epsilon > Mathf.Abs(_value))
        {
            return RenderResult.Skip;
        }
        int upsampleSize = (int)_profile.UpsampleTexDimension;
        int downsampleSize = (int)_profile.DownsampleTexDimension;
        context.CommandBuffer.GetTemporaryRT(UpsampleTexId, upsampleSize, upsampleSize, 0, FilterMode.Bilinear);
        context.CommandBuffer.GetTemporaryRT(DownsampleTexId, downsampleSize, downsampleSize, 0, FilterMode.Bilinear);
        context.CommandBuffer.Blit(context.Source, UpsampleTexId);
        for (int i = 0; i < _profile.BlurCount; i++)
        {
            context.CommandBuffer.Blit(UpsampleTexId, DownsampleTexId);
            context.CommandBuffer.Blit(DownsampleTexId, UpsampleTexId);
        }
        context.CommandBuffer.SetGlobalTexture(BlurTexId, UpsampleTexId);
        context.CommandBuffer.SetGlobalFloat(ValueId, _value);
        context.CommandBuffer.Blit(context.Source, context.Destination, _material);
        context.CommandBuffer.ReleaseTemporaryRT(UpsampleTexId);
        context.CommandBuffer.ReleaseTemporaryRT(DownsampleTexId);
        return RenderResult.Execute;
    }

    [Token(Token = "0x60003B9")]
    [Address(RVA = "0x4A23370", Offset = "0x4A21D70", VA = "0x184A23370")]
    private void UpdateTimer()
    {
        // Reimplemented token=0x060003B9; native variants in evidence/renderstack-blur-chain-native.json.
        // Evidence: evidence/renderstack-blur-chain-recovery.json.
        _timer += Time.deltaTime;
        float progress = Mathf.Clamp01(_timer / _currentTime);
        _value = Mathf.Clamp01(_currentCurve.Evaluate(progress) * _power);
        if (progress >= 1f)
        {
            IsEnabled = false;
        }
    }

    // Original initializer token=0x060003BA nativeRVA=0x4A234A0; field initializers preserve BeforeFieldInit.
}

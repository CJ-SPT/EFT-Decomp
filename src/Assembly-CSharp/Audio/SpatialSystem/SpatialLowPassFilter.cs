// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x200113E")]
[RequireComponent(typeof(AudioLowPassFilter))]
public sealed class SpatialLowPassFilter : AudioFilter
{
    [Token(Token = "0x40069A2")]
    private const float LERP_MULTIPLIER = 10f;

    [Token(Token = "0x40069A3")]
    private const float LEVEL_THRESHOLD = 10f;

    [Token(Token = "0x40069A4")]
    private const float DEFAULT_FREQUENCY = 22000f;

    [Token(Token = "0x40069A5")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AudioLowPassFilter _filter;

    [Token(Token = "0x40069A6")]
    [FieldOffset(Offset = "0x30")]
    private float _maxFrequency;

    [Token(Token = "0x40069A7")]
    [FieldOffset(Offset = "0x34")]
    private float _lowerFrequency;

    [Token(Token = "0x40069A8")]
    [FieldOffset(Offset = "0x38")]
    private AnimationCurve _obstructionFilterCurve;

    [Token(Token = "0x40069A9")]
    [FieldOffset(Offset = "0x40")]
    private AnimationCurve _propagationFilterCurve;

    [Token(Token = "0x40069AA")]
    [FieldOffset(Offset = "0x48")]
    private AnimationCurve _currentCurve;

    [Token(Token = "0x40069AB")]
    [FieldOffset(Offset = "0x50")]
    private float _newFilterFreq;

    [Token(Token = "0x40069AC")]
    [FieldOffset(Offset = "0x54")]
    [CompilerGenerated]
    private float CutoffFrequency__BackingField;

    [Token(Token = "0x17001136")]
    public float CutoffFrequency
    {
        [Token(Token = "0x6007190")]
        [Address(RVA = "0x927B30", Offset = "0x926530", VA = "0x180927B30")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007190 nativeRVA=0x927B30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CutoffFrequency__BackingField;
        }
        [Token(Token = "0x6007191")]
        [Address(RVA = "0xE7E6E0", Offset = "0xE7D0E0", VA = "0x180E7E6E0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007191 nativeRVA=0xE7E6E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CutoffFrequency__BackingField = value;
        }
    }

    [Token(Token = "0x6007192")]
    [Address(RVA = "0x21D37B0", Offset = "0x21D21B0", VA = "0x1821D37B0", Slot = "12")]
    protected override void OnAwake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007192 token=0x6007192 RVA=0x21D37B0");
    }

    [Token(Token = "0x6007193")]
    [Address(RVA = "0x21D3220", Offset = "0x21D1C20", VA = "0x1821D3220", Slot = "11")]
    public override void SetActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007193 token=0x6007193 RVA=0x21D3220");
    }

    [Token(Token = "0x6007194")]
    [Address(RVA = "0x21D38F0", Offset = "0x21D22F0", VA = "0x1821D38F0")]
    public void SetOcclusionCurves(AnimationCurve obstructionCurve, AnimationCurve propagationCurve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007194 token=0x6007194 RVA=0x21D38F0");
    }

    [Token(Token = "0x6007195")]
    [Address(RVA = "0x21D3A00", Offset = "0x21D2400", VA = "0x1821D3A00", Slot = "6")]
    public override void ResetFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007195 token=0x6007195 RVA=0x21D3A00");
    }

    [Token(Token = "0x6007196")]
    [Address(RVA = "0x21D3A50", Offset = "0x21D2450", VA = "0x1821D3A50", Slot = "7")]
    public override void SetFilterParams(
        float value,
        bool applyImmediately = false,
        ESoundOcclusionType occlusionType = ESoundOcclusionType.FullOcclusion
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007196 token=0x6007196 RVA=0x21D3A50");
    }

    [Token(Token = "0x6007197")]
    [Address(RVA = "0x21D3AE0", Offset = "0x21D24E0", VA = "0x1821D3AE0", Slot = "8")]
    public override void SetResonance(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007197 token=0x6007197 RVA=0x21D3AE0");
    }

    [Token(Token = "0x6007198")]
    [Address(RVA = "0x21D3B10", Offset = "0x21D2510", VA = "0x1821D3B10")]
    private bool CanUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007198 token=0x6007198 RVA=0x21D3B10");
    }

    [Token(Token = "0x6007199")]
    [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520")]
    public void SetHighestFrequency(float frequency)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007199 token=0x6007199 RVA=0x8AF520");
    }

    [Token(Token = "0x600719A")]
    [Address(RVA = "0x21D3BD0", Offset = "0x21D25D0", VA = "0x1821D3BD0")]
    public void SetLowerFrequency(float frequency)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600719A token=0x600719A RVA=0x21D3BD0");
    }

    [Token(Token = "0x600719B")]
    [Address(RVA = "0x21D3BE0", Offset = "0x21D25E0", VA = "0x1821D3BE0", Slot = "9")]
    protected override void CalculateFrequency(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600719B token=0x600719B RVA=0x21D3BE0");
    }

    [Token(Token = "0x600719C")]
    [Address(RVA = "0x21D3DB0", Offset = "0x21D27B0", VA = "0x1821D3DB0")]
    public SpatialLowPassFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600719C token=0x600719C RVA=0x21D3DB0");
    }
}

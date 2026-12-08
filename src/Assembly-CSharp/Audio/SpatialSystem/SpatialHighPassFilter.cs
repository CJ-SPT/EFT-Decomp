// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.SpatialSystem;

[Token(Token = "0x200113D")]
[RequireComponent(typeof(AudioHighPassFilter))]
public class SpatialHighPassFilter : AudioFilter
{
    [Token(Token = "0x400699A")]
    private const float MIN_CUTOFF_FREQUENCY = 10f;

    [Token(Token = "0x400699B")]
    private const float LERP_MULTIPLIER = 10f;

    [Token(Token = "0x400699C")]
    private const float LEVEL_THRESHOLD = 1f;

    [Token(Token = "0x400699D")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AudioHighPassFilter _filter;

    [Token(Token = "0x400699E")]
    [FieldOffset(Offset = "0x30")]
    private float _newFilterFreq;

    [Token(Token = "0x400699F")]
    [FieldOffset(Offset = "0x38")]
    private AnimationCurve _filterCurve;

    [Token(Token = "0x40069A0")]
    [FieldOffset(Offset = "0x40")]
    private float _maxCutoffFrequency;

    [Token(Token = "0x40069A1")]
    [FieldOffset(Offset = "0x44")]
    [CompilerGenerated]
    private float CutoffFrequency__BackingField;

    [Token(Token = "0x17001135")]
    public float CutoffFrequency
    {
        [Token(Token = "0x6007184")]
        [Address(RVA = "0xE16DA0", Offset = "0xE157A0", VA = "0x180E16DA0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007184 nativeRVA=0xE16DA0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CutoffFrequency__BackingField;
        }
        [Token(Token = "0x6007185")]
        [Address(RVA = "0xE16DB0", Offset = "0xE157B0", VA = "0x180E16DB0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06007185 nativeRVA=0xE16DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CutoffFrequency__BackingField = value;
        }
    }

    [Token(Token = "0x6007186")]
    [Address(RVA = "0x21D30E0", Offset = "0x21D1AE0", VA = "0x1821D30E0", Slot = "12")]
    protected override void OnAwake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007186 token=0x6007186 RVA=0x21D30E0");
    }

    [Token(Token = "0x6007187")]
    [Address(RVA = "0x21D3220", Offset = "0x21D1C20", VA = "0x1821D3220", Slot = "11")]
    public override void SetActive(bool active)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007187 token=0x6007187 RVA=0x21D3220");
    }

    [Token(Token = "0x6007188")]
    [Address(RVA = "0x21D32A0", Offset = "0x21D1CA0", VA = "0x1821D32A0", Slot = "6")]
    public override void ResetFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007188 token=0x6007188 RVA=0x21D32A0");
    }

    [Token(Token = "0x6007189")]
    [Address(RVA = "0x72C160", Offset = "0x72AB60", VA = "0x18072C160")]
    public void SetFilterCurve(AnimationCurve filterCurve)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007189 token=0x6007189 RVA=0x72C160");
    }

    [Token(Token = "0x600718A")]
    [Address(RVA = "0x21D33A0", Offset = "0x21D1DA0", VA = "0x1821D33A0")]
    public void SetMaxCutoffFrequency(float frequency)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600718A token=0x600718A RVA=0x21D33A0");
    }

    [Token(Token = "0x600718B")]
    [Address(RVA = "0x21D33C0", Offset = "0x21D1DC0", VA = "0x1821D33C0", Slot = "7")]
    public override void SetFilterParams(
        float value,
        bool applyImmediately = false,
        ESoundOcclusionType occlusionType = ESoundOcclusionType.FullOcclusion
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600718B token=0x600718B RVA=0x21D33C0");
    }

    [Token(Token = "0x600718C")]
    [Address(RVA = "0x21D33F0", Offset = "0x21D1DF0", VA = "0x1821D33F0", Slot = "8")]
    public override void SetResonance(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600718C token=0x600718C RVA=0x21D33F0");
    }

    [Token(Token = "0x600718D")]
    [Address(RVA = "0x21D3420", Offset = "0x21D1E20", VA = "0x1821D3420")]
    private bool CanUpdate()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600718D token=0x600718D RVA=0x21D3420");
    }

    [Token(Token = "0x600718E")]
    [Address(RVA = "0x21D34E0", Offset = "0x21D1EE0", VA = "0x1821D34E0", Slot = "9")]
    protected override void CalculateFrequency(float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600718E token=0x600718E RVA=0x21D34E0");
    }

    [Token(Token = "0x600718F")]
    [Address(RVA = "0x21D36C0", Offset = "0x21D20C0", VA = "0x1821D36C0")]
    public SpatialHighPassFilter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600718F token=0x600718F RVA=0x21D36C0");
    }
}

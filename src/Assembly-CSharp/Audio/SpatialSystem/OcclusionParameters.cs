// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace Audio.SpatialSystem;

[Token(Token = "0x2001152")]
public sealed class OcclusionParameters : IDisposable
{
    [Token(Token = "0x4006A33")]
    [FieldOffset(Offset = "0x10")]
    public float ObstructionVolumeFactor;

    [Token(Token = "0x4006A34")]
    [FieldOffset(Offset = "0x14")]
    public float PropagationVolumeFactor;

    [Token(Token = "0x4006A35")]
    [FieldOffset(Offset = "0x18")]
    public float OcclusionVolumeFactor;

    [Token(Token = "0x4006A36")]
    [FieldOffset(Offset = "0x1C")]
    public float DistanceHiCutFrequency;

    [Token(Token = "0x4006A37")]
    [FieldOffset(Offset = "0x20")]
    public float DistanceLowCutFrequency;

    [Token(Token = "0x4006A38")]
    [FieldOffset(Offset = "0x24")]
    public float DistancePercentage;

    [Token(Token = "0x4006A39")]
    [FieldOffset(Offset = "0x28")]
    public float IsolationFactor;

    [Token(Token = "0x4006A3A")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private float HighPassResonance__BackingField;

    [Token(Token = "0x4006A3B")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private float LowPassResonance__BackingField;

    [Token(Token = "0x4006A3C")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private float OcclusionRolloffScale__BackingField;

    [Token(Token = "0x17001155")]
    public float HighPassResonance
    {
        [Token(Token = "0x6007250")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007250 nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.HighPassResonance__BackingField;
        }
        [Token(Token = "0x6007251")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06007251 nativeRVA=0x8E9210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.HighPassResonance__BackingField = value;
        }
    }

    [Token(Token = "0x17001156")]
    public float LowPassResonance
    {
        [Token(Token = "0x6007252")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007252 nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LowPassResonance__BackingField;
        }
        [Token(Token = "0x6007253")]
        [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06007253 nativeRVA=0x8AF520.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LowPassResonance__BackingField = value;
        }
    }

    [Token(Token = "0x17001157")]
    public float OcclusionRolloffScale
    {
        [Token(Token = "0x6007254")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06007254 nativeRVA=0xCE5970.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.OcclusionRolloffScale__BackingField;
        }
        [Token(Token = "0x6007255")]
        [Address(RVA = "0xE7E640", Offset = "0xE7D040", VA = "0x180E7E640")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06007255 nativeRVA=0xE7E640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.OcclusionRolloffScale__BackingField = value;
        }
    }

    [Token(Token = "0x6007256")]
    [Address(RVA = "0x21E2D40", Offset = "0x21E1740", VA = "0x1821E2D40")]
    public void Apply(OcclusionParameters parameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007256 token=0x6007256 RVA=0x21E2D40");
    }

    [Token(Token = "0x6007257")]
    [Address(RVA = "0x21E2D90", Offset = "0x21E1790", VA = "0x1821E2D90", Slot = "4")]
    public void Dispose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007257 token=0x6007257 RVA=0x21E2D90");
    }

    [Token(Token = "0x6007258")]
    [Address(RVA = "0x21E2DD0", Offset = "0x21E17D0", VA = "0x1821E2DD0")]
    public OcclusionParameters()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007258 token=0x6007258 RVA=0x21E2DD0");
    }
}

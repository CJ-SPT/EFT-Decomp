// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x200029C")]
public class MiddleGraphWay
{
    [Token(Token = "0x4000D52")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly MiddleGraphPoint From__BackingField;

    [Token(Token = "0x4000D53")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly MiddleGraphPoint To__BackingField;

    [Token(Token = "0x4000D54")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private MiddleGraphWay Reverse__BackingField;

    [Token(Token = "0x4000D55")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly float BaseCost__BackingField;

    [Token(Token = "0x4000D56")]
    [FieldOffset(Offset = "0x2C")]
    [CompilerGenerated]
    private float Cost__BackingField;

    [Token(Token = "0x170003EE")]
    public MiddleGraphPoint From
    {
        [Token(Token = "0x6000F34")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000F34 nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.From__BackingField;
        }
    }

    [Token(Token = "0x170003EF")]
    public MiddleGraphPoint To
    {
        [Token(Token = "0x6000F35")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000F35 nativeRVA=0x765DD0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.To__BackingField;
        }
    }

    [Token(Token = "0x170003F0")]
    public MiddleGraphWay Reverse
    {
        [Token(Token = "0x6000F36")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000F36 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Reverse__BackingField;
        }
        [Token(Token = "0x6000F37")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        internal set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F37 token=0x6000F37 RVA=0x710A20"); }
    }

    [Token(Token = "0x170003F1")]
    public float BaseCost
    {
        [Token(Token = "0x6000F38")]
        [Address(RVA = "0x8BCB50", Offset = "0x8BB550", VA = "0x1808BCB50")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000F38 nativeRVA=0x8BCB50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.BaseCost__BackingField;
        }
    }

    [Token(Token = "0x170003F2")]
    public float Cost
    {
        [Token(Token = "0x6000F39")]
        [Address(RVA = "0x8E9200", Offset = "0x8E7C00", VA = "0x1808E9200")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000F39 nativeRVA=0x8E9200.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Cost__BackingField;
        }
        [Token(Token = "0x6000F3A")]
        [Address(RVA = "0x8E9210", Offset = "0x8E7C10", VA = "0x1808E9210")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000F3A nativeRVA=0x8E9210.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Cost__BackingField = value;
        }
    }

    [Token(Token = "0x6000F33")]
    [Address(RVA = "0x22C92A0", Offset = "0x22C7CA0", VA = "0x1822C92A0")]
    public MiddleGraphWay(MiddleGraphPoint from, MiddleGraphPoint to, float baseCost)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F33 token=0x6000F33 RVA=0x22C92A0");
    }

    [Token(Token = "0x6000F3B")]
    [Address(RVA = "0x1E952F0", Offset = "0x1E93CF0", VA = "0x181E952F0")]
    internal void ResetCost()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F3B token=0x6000F3B RVA=0x1E952F0");
    }
}

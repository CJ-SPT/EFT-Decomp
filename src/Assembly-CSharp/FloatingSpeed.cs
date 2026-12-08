// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x20009BA")]
public class FloatingSpeed
{
    [Token(Token = "0x4003863")]
    [FieldOffset(Offset = "0x10")]
    private FloatingSum _distance;

    [Token(Token = "0x4003864")]
    [FieldOffset(Offset = "0x18")]
    private FloatingSum _time;

    [Token(Token = "0x4003865")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private int Capacity__BackingField;

    [Token(Token = "0x4003866")]
    [FieldOffset(Offset = "0x24")]
    [CompilerGenerated]
    private float Speed__BackingField;

    [Token(Token = "0x17000B07")]
    public int Capacity
    {
        [Token(Token = "0x60045D6")]
        [Address(RVA = "0x8093C0", Offset = "0x807DC0", VA = "0x1808093C0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060045D6 nativeRVA=0x8093C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Capacity__BackingField;
        }
        [Token(Token = "0x60045D7")]
        [Address(RVA = "0x8093D0", Offset = "0x807DD0", VA = "0x1808093D0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060045D7 nativeRVA=0x8093D0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Capacity__BackingField = value;
        }
    }

    [Token(Token = "0x17000B08")]
    public float Speed
    {
        [Token(Token = "0x60045D8")]
        [Address(RVA = "0x8CD1E0", Offset = "0x8CBBE0", VA = "0x1808CD1E0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060045D8 nativeRVA=0x8CD1E0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Speed__BackingField;
        }
        [Token(Token = "0x60045D9")]
        [Address(RVA = "0x8CD380", Offset = "0x8CBD80", VA = "0x1808CD380")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060045D9 nativeRVA=0x8CD380.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Speed__BackingField = value;
        }
    }

    [Token(Token = "0x60045DA")]
    [Address(RVA = "0x1DAC8C0", Offset = "0x1DAB2C0", VA = "0x181DAC8C0")]
    public FloatingSpeed(int capacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045DA token=0x60045DA RVA=0x1DAC8C0");
    }

    [Token(Token = "0x60045DB")]
    [Address(RVA = "0x1DACA00", Offset = "0x1DAB400", VA = "0x181DACA00")]
    public void Add(float distance, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045DB token=0x60045DB RVA=0x1DACA00");
    }

    [Token(Token = "0x60045DC")]
    [Address(RVA = "0x1DACB10", Offset = "0x1DAB510", VA = "0x181DACB10")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045DC token=0x60045DC RVA=0x1DACB10");
    }
}

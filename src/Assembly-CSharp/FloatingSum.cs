// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x20009BB")]
public class FloatingSum
{
    [Token(Token = "0x4003867")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float Sum__BackingField;

    [Token(Token = "0x4003868")]
    [FieldOffset(Offset = "0x18")]
    private float[] _values;

    [Token(Token = "0x4003869")]
    [FieldOffset(Offset = "0x20")]
    private int _head;

    [Token(Token = "0x17000B09")]
    public float Sum
    {
        [Token(Token = "0x60045DD")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x060045DD nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Sum__BackingField;
        }
        [Token(Token = "0x60045DE")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x060045DE nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Sum__BackingField = value;
        }
    }

    [Token(Token = "0x60045DF")]
    [Address(RVA = "0x1DACC50", Offset = "0x1DAB650", VA = "0x181DACC50")]
    public FloatingSum(int capacity)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045DF token=0x60045DF RVA=0x1DACC50");
    }

    [Token(Token = "0x60045E0")]
    [Address(RVA = "0x1DACCF0", Offset = "0x1DAB6F0", VA = "0x181DACCF0")]
    public void Add(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060045E0 token=0x60045E0 RVA=0x1DACCF0");
    }
}

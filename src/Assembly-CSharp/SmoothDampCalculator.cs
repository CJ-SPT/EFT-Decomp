// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

[Token(Token = "0x20009A0")]
public class SmoothDampCalculator
{
    [Token(Token = "0x4003848")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private float Time__BackingField;

    [Token(Token = "0x4003849")]
    [FieldOffset(Offset = "0x14")]
    private float _tolerance;

    [Token(Token = "0x400384A")]
    [FieldOffset(Offset = "0x18")]
    private float _value;

    [Token(Token = "0x400384B")]
    [FieldOffset(Offset = "0x1C")]
    private float _velocity;

    [Token(Token = "0x17000B04")]
    public float Time
    {
        [Token(Token = "0x6004541")]
        [Address(RVA = "0x7262B0", Offset = "0x724CB0", VA = "0x1807262B0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06004541 nativeRVA=0x7262B0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Time__BackingField;
        }
        [Token(Token = "0x6004542")]
        [Address(RVA = "0x7262C0", Offset = "0x724CC0", VA = "0x1807262C0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06004542 nativeRVA=0x7262C0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Time__BackingField = value;
        }
    }

    [Token(Token = "0x17000B05")]
    public float Value
    {
        [Token(Token = "0x6004545")]
        [Address(RVA = "0x8B9A90", Offset = "0x8B8490", VA = "0x1808B9A90")]
        get
        {
            // Reimplemented token=0x06004545 nativeRVA=0x8B9A90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._value;
        }
    }

    [Token(Token = "0x6004543")]
    [Address(RVA = "0x1D96110", Offset = "0x1D94B10", VA = "0x181D96110")]
    public SmoothDampCalculator(float init, float tolerance, float time)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004543 token=0x6004543 RVA=0x1D96110");
    }

    [Token(Token = "0x6004544")]
    [Address(RVA = "0x1D96120", Offset = "0x1D94B20", VA = "0x181D96120")]
    public float Calculate(float targetValue)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004544 token=0x6004544 RVA=0x1D96120");
    }
}

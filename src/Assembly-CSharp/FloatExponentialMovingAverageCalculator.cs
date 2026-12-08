// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x200099F")]
public class FloatExponentialMovingAverageCalculator
{
    [Token(Token = "0x4003846")]
    [FieldOffset(Offset = "0x10")]
    private readonly float _alpha;

    [Token(Token = "0x4003847")]
    [FieldOffset(Offset = "0x14")]
    private float _lastAverage;

    [Token(Token = "0x17000B03")]
    public float Value
    {
        [Token(Token = "0x600453F")]
        [Address(RVA = "0xA52A40", Offset = "0xA51440", VA = "0x180A52A40")]
        get
        {
            // Reimplemented token=0x0600453F nativeRVA=0xA52A40.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._lastAverage;
        }
    }

    [Token(Token = "0x600453E")]
    [Address(RVA = "0x1D960B0", Offset = "0x1D94AB0", VA = "0x181D960B0")]
    public FloatExponentialMovingAverageCalculator(int lookBack)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600453E token=0x600453E RVA=0x1D960B0");
    }

    [Token(Token = "0x6004540")]
    [Address(RVA = "0x1D960E0", Offset = "0x1D94AE0", VA = "0x181D960E0")]
    public float NextValue(float value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004540 token=0x6004540 RVA=0x1D960E0");
    }
}

// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x20009CE")]
public class SimpleAverage
{
    [Token(Token = "0x40038D5")]
    [FieldOffset(Offset = "0x10")]
    private double _sum;

    [Token(Token = "0x40038D6")]
    [FieldOffset(Offset = "0x18")]
    private int _count;

    [Token(Token = "0x17000B18")]
    public double Average
    {
        [Token(Token = "0x6004634")]
        [Address(RVA = "0x1DB39B0", Offset = "0x1DB23B0", VA = "0x181DB39B0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004634 token=0x6004634 RVA=0x1DB39B0"); }
    }

    [Token(Token = "0x17000B19")]
    public double Sum
    {
        [Token(Token = "0x6004635")]
        [Address(RVA = "0xD45D50", Offset = "0xD44750", VA = "0x180D45D50")]
        get
        {
            // Reimplemented token=0x06004635 nativeRVA=0xD45D50.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._sum;
        }
    }

    [Token(Token = "0x17000B1A")]
    public double Count
    {
        [Token(Token = "0x6004636")]
        [Address(RVA = "0x1DB39D0", Offset = "0x1DB23D0", VA = "0x181DB39D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004636 token=0x6004636 RVA=0x1DB39D0"); }
    }

    [Token(Token = "0x6004637")]
    [Address(RVA = "0x1DB39E0", Offset = "0x1DB23E0", VA = "0x181DB39E0")]
    public void AddValue(double value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004637 token=0x6004637 RVA=0x1DB39E0");
    }

    [Token(Token = "0x6004638")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public SimpleAverage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004638 token=0x6004638 RVA=0x6C2000");
    }
}

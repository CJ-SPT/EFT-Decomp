// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002B0A")]
public class TimeSpanStatistics
{
    [Token(Token = "0x400EE28")]
    [FieldOffset(Offset = "0x10")]
    private double _lastTime;

    [Token(Token = "0x400EE29")]
    [FieldOffset(Offset = "0x18")]
    public double _maximumTime;

    [Token(Token = "0x6010CF5")]
    [Address(RVA = "0xFC9DB0", Offset = "0xFC87B0", VA = "0x180FC9DB0")]
    public TimeSpanStatistics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CF5 token=0x6010CF5 RVA=0xFC9DB0");
    }

    [Token(Token = "0x6010CF6")]
    [Address(RVA = "0xFC9E10", Offset = "0xFC8810", VA = "0x180FC9E10")]
    public void OnTick()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CF6 token=0x6010CF6 RVA=0xFC9E10");
    }

    [Token(Token = "0x6010CF7")]
    [Address(RVA = "0xD45D70", Offset = "0xD44770", VA = "0x180D45D70")]
    public double Max()
    {
        // Reimplemented token=0x06010CF7 nativeRVA=0xD45D70.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this._maximumTime;
    }

    [Token(Token = "0x6010CF8")]
    [Address(RVA = "0xFC9F10", Offset = "0xFC8910", VA = "0x180FC9F10")]
    public void Clear()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06010CF8 token=0x6010CF8 RVA=0xFC9F10");
    }
}

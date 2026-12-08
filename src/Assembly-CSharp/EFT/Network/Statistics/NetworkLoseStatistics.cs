// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Network.Statistics;

[Token(Token = "0x2002D35")]
public class NetworkLoseStatistics
{
    [Token(Token = "0x400F418")]
    [FieldOffset(Offset = "0x10")]
    public int totalCount;

    [Token(Token = "0x400F419")]
    [FieldOffset(Offset = "0x14")]
    public int loseCount;

    [Token(Token = "0x400F41A")]
    [FieldOffset(Offset = "0x18")]
    public int lastLoseCountValue;

    [Token(Token = "0x400F41B")]
    [FieldOffset(Offset = "0x1C")]
    public float averageLoseCountValue;

    [Token(Token = "0x400F41C")]
    [FieldOffset(Offset = "0x20")]
    public float lastLosePercentValue;

    [Token(Token = "0x400F41D")]
    [FieldOffset(Offset = "0x24")]
    public float averageLosePercentValue;

    [Token(Token = "0x400F41E")]
    [FieldOffset(Offset = "0x28")]
    private NetworkAverageIntStatistics _loseCountValues;

    [Token(Token = "0x400F41F")]
    [FieldOffset(Offset = "0x30")]
    private NetworkAverageFloatStatistics _losePercentValues;

    [Token(Token = "0x60117DD")]
    [Address(RVA = "0x1058E50", Offset = "0x1057850", VA = "0x181058E50")]
    public void Increment(int total, int lose)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117DD token=0x60117DD RVA=0x1058E50");
    }

    [Token(Token = "0x60117DE")]
    [Address(RVA = "0x1058E60", Offset = "0x1057860", VA = "0x181058E60")]
    public void Commit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117DE token=0x60117DE RVA=0x1058E60");
    }

    [Token(Token = "0x60117DF")]
    [Address(RVA = "0x1058ED0", Offset = "0x10578D0", VA = "0x181058ED0")]
    public NetworkLoseStatistics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117DF token=0x60117DF RVA=0x1058ED0");
    }
}

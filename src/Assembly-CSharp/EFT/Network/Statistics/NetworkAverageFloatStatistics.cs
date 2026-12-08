// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Network.Statistics;

[Token(Token = "0x2002D38")]
public class NetworkAverageFloatStatistics
{
    [Token(Token = "0x400F427")]
    [FieldOffset(Offset = "0x10")]
    private readonly int _length;

    [Token(Token = "0x400F428")]
    [FieldOffset(Offset = "0x18")]
    private readonly float[] _values;

    [Token(Token = "0x400F429")]
    [FieldOffset(Offset = "0x20")]
    private int _index;

    [Token(Token = "0x400F42A")]
    [FieldOffset(Offset = "0x24")]
    private float _sum;

    [Token(Token = "0x60117E4")]
    [Address(RVA = "0x1059200", Offset = "0x1057C00", VA = "0x181059200")]
    public NetworkAverageFloatStatistics(int length)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117E4 token=0x60117E4 RVA=0x1059200");
    }

    [Token(Token = "0x60117E5")]
    [Address(RVA = "0x10592A0", Offset = "0x1057CA0", VA = "0x1810592A0")]
    public float Update(float nextInput)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117E5 token=0x60117E5 RVA=0x10592A0");
    }
}

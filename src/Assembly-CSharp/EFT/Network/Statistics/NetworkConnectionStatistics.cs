// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using Il2CppDummyDll;

namespace EFT.Network.Statistics;

[Token(Token = "0x2002D32")]
public struct NetworkConnectionStatistics
{
    [Token(Token = "0x400F405")]
    [FieldOffset(Offset = "0x0")]
    public float Rtt;

    [Token(Token = "0x400F406")]
    [FieldOffset(Offset = "0x4")]
    public float Lose;

    [Token(Token = "0x400F407")]
    [FieldOffset(Offset = "0x8")]
    public int Disordered;

    [Token(Token = "0x400F408")]
    [FieldOffset(Offset = "0xC")]
    public int Duplicated;

    [Token(Token = "0x400F409")]
    [FieldOffset(Offset = "0x10")]
    public float ReliableReceivedAverage;

    [Token(Token = "0x400F40A")]
    [FieldOffset(Offset = "0x14")]
    public float ReliableSentAverage;

    [Token(Token = "0x400F40B")]
    [FieldOffset(Offset = "0x18")]
    public float UnreliableReceivedAverage;

    [Token(Token = "0x400F40C")]
    [FieldOffset(Offset = "0x1C")]
    public float UnreliableSentAverage;

    [Token(Token = "0x400F40D")]
    [FieldOffset(Offset = "0x20")]
    public float ReceivedAverage;

    [Token(Token = "0x400F40E")]
    [FieldOffset(Offset = "0x24")]
    public float SentAverage;

    [Token(Token = "0x400F40F")]
    [FieldOffset(Offset = "0x28")]
    public int ReceivedTotal;

    [Token(Token = "0x400F410")]
    [FieldOffset(Offset = "0x2C")]
    public int SentTotal;
}

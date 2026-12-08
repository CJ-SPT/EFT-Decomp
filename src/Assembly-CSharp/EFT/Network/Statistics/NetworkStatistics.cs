// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Network.Statistics;

[Token(Token = "0x2002D31")]
public class NetworkStatistics
{
    [Token(Token = "0x400F3F7")]
    [FieldOffset(Offset = "0x10")]
    public readonly NetworkLoseStatistics lose;

    [Token(Token = "0x400F3F8")]
    [FieldOffset(Offset = "0x18")]
    public readonly NetworkValueStatistics rtt;

    [Token(Token = "0x400F3F9")]
    [FieldOffset(Offset = "0x20")]
    public readonly NetworkCountStatistics disordered;

    [Token(Token = "0x400F3FA")]
    [FieldOffset(Offset = "0x28")]
    public readonly NetworkCountStatistics duplicated;

    [Token(Token = "0x400F3FB")]
    [FieldOffset(Offset = "0x30")]
    public readonly NetworkMessageStatistics received;

    [Token(Token = "0x400F3FC")]
    [FieldOffset(Offset = "0x38")]
    public readonly NetworkMessageStatistics sent;

    [Token(Token = "0x400F3FD")]
    [FieldOffset(Offset = "0x40")]
    public readonly NetworkMessageStatistics reliableReceived;

    [Token(Token = "0x400F3FE")]
    [FieldOffset(Offset = "0x48")]
    public readonly NetworkMessageStatistics reliableSent;

    [Token(Token = "0x400F3FF")]
    [FieldOffset(Offset = "0x50")]
    public readonly NetworkMessageStatistics reliableSegmentalReceived;

    [Token(Token = "0x400F400")]
    [FieldOffset(Offset = "0x58")]
    public readonly NetworkMessageStatistics reliableSegmentalSent;

    [Token(Token = "0x400F401")]
    [FieldOffset(Offset = "0x60")]
    public readonly NetworkMessageStatistics unreliableReceived;

    [Token(Token = "0x400F402")]
    [FieldOffset(Offset = "0x68")]
    public readonly NetworkMessageStatistics unreliableSent;

    [Token(Token = "0x400F403")]
    [FieldOffset(Offset = "0x70")]
    public readonly NetworkValueStatistics receivedQueue;

    [Token(Token = "0x400F404")]
    [FieldOffset(Offset = "0x78")]
    public readonly NetworkValueStatistics sentQueue;

    [Token(Token = "0x60117D4")]
    [Address(RVA = "0x10582A0", Offset = "0x1056CA0", VA = "0x1810582A0")]
    public void Commit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117D4 token=0x60117D4 RVA=0x10582A0");
    }

    [Token(Token = "0x60117D5")]
    [Address(RVA = "0x1058390", Offset = "0x1056D90", VA = "0x181058390")]
    public NetworkStatistics()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117D5 token=0x60117D5 RVA=0x1058390");
    }
}

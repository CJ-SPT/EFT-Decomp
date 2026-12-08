// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Network.Transport;

[Token(Token = "0x2002D2C")]
public class UdpSocket
{
    [Token(Token = "0x400F3EA")]
    [FieldOffset(Offset = "0x10")]
    private UnityEngine.UdpSocket _socket;

    [Token(Token = "0x17002AF0")]
    public NetworkConnectionLogger Logger
    {
        [Token(Token = "0x60117AC")]
        [Address(RVA = "0x104A1C0", Offset = "0x1048BC0", VA = "0x18104A1C0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117AC token=0x60117AC RVA=0x104A1C0"); }
    }

    [Token(Token = "0x60117AD")]
    [Address(RVA = "0x1057DA0", Offset = "0x10567A0", VA = "0x181057DA0")]
    public UdpSocket(int port)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117AD token=0x60117AD RVA=0x1057DA0");
    }

    [Token(Token = "0x60117AE")]
    [Address(RVA = "0x1058100", Offset = "0x1056B00", VA = "0x181058100")]
    public void Send(byte[] buffer, int offset, int size, IPEndPointNonAlloc address)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117AE token=0x60117AE RVA=0x1058100");
    }

    [Token(Token = "0x60117AF")]
    [Address(RVA = "0x1058140", Offset = "0x1056B40", VA = "0x181058140")]
    public bool Receive(byte[] buffer, out int size, IPEndPointNonAlloc address)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117AF token=0x60117AF RVA=0x1058140");
    }

    [Token(Token = "0x60117B0")]
    [Address(RVA = "0x1058230", Offset = "0x1056C30", VA = "0x181058230")]
    public void Shutdown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060117B0 token=0x60117B0 RVA=0x1058230");
    }
}

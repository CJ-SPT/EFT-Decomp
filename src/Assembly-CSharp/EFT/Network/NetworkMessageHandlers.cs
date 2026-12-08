// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.Network;

[Token(Token = "0x2002D0D")]
public class NetworkMessageHandlers
{
    [Token(Token = "0x400F367")]
    [FieldOffset(Offset = "0x10")]
    private Dictionary<short, Action<NetworkMessage>> _handlers;

    [Token(Token = "0x60116CC")]
    [Address(RVA = "0x1044DB0", Offset = "0x10437B0", VA = "0x181044DB0")]
    public void Register(short messageType, Action<NetworkMessage> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116CC token=0x60116CC RVA=0x1044DB0");
    }

    [Token(Token = "0x60116CD")]
    [Address(RVA = "0x1044FF0", Offset = "0x10439F0", VA = "0x181044FF0")]
    public void Unregister(short messageType, Action<NetworkMessage> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116CD token=0x60116CD RVA=0x1044FF0");
    }

    [Token(Token = "0x60116CE")]
    [Address(RVA = "0x1045150", Offset = "0x1043B50", VA = "0x181045150")]
    public void Unregister(short messageType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116CE token=0x60116CE RVA=0x1045150");
    }

    [Token(Token = "0x60116CF")]
    [Address(RVA = "0x10451F0", Offset = "0x1043BF0", VA = "0x1810451F0")]
    public void Unregister()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116CF token=0x60116CF RVA=0x10451F0");
    }

    [Token(Token = "0x60116D0")]
    [Address(RVA = "0x1045240", Offset = "0x1043C40", VA = "0x181045240")]
    public void Invoke(NetworkConnection connection, NetworkChannel channel, short messageType, byte[] buffer, int bufferCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116D0 token=0x60116D0 RVA=0x1045240");
    }

    [Token(Token = "0x60116D1")]
    [Address(RVA = "0x1045270", Offset = "0x1043C70", VA = "0x181045270")]
    public void Invoke(
        NetworkConnection connection,
        NetworkChannel channel,
        short messageType,
        byte[] buffer,
        int bufferOffset,
        int bufferCount
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116D1 token=0x60116D1 RVA=0x1045270");
    }

    [Token(Token = "0x60116D2")]
    [Address(RVA = "0x10454B0", Offset = "0x1043EB0", VA = "0x1810454B0")]
    public NetworkMessageHandlers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116D2 token=0x60116D2 RVA=0x10454B0");
    }
}

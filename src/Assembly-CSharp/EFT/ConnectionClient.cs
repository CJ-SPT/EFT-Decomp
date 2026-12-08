// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;

namespace EFT;

[Token(Token = "0x2002072")]
internal sealed class ConnectionClient
{
    [Token(Token = "0x2002073")]
    internal interface ISession
    {
        [Token(Token = "0x600D10E")]
        void OnConnect(NetworkConnection connection);

        [Token(Token = "0x600D10F")]
        void OnDisconnect(NetworkConnection connection);
    }

    [Token(Token = "0x400BC1B")]
    [FieldOffset(Offset = "0x10")]
    private ISession _session;

    [Token(Token = "0x600D107")]
    [Address(RVA = "0xB20FC0", Offset = "0xB1F9C0", VA = "0x180B20FC0")]
    internal static ConnectionClient Create(ISession session)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D107 token=0x600D107 RVA=0xB20FC0");
    }

    [Token(Token = "0x600D108")]
    [Address(RVA = "0xB21070", Offset = "0xB1FA70", VA = "0x180B21070")]
    private void RegisterHandlers()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D108 token=0x600D108 RVA=0xB21070");
    }

    [Token(Token = "0x600D109")]
    [Address(RVA = "0xB21200", Offset = "0xB1FC00", VA = "0x180B21200")]
    internal void Run(NetworkConnectConfiguration configuration, string address, int port)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D109 token=0x600D109 RVA=0xB21200");
    }

    [Token(Token = "0x600D10A")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    internal void Stop()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D10A token=0x600D10A RVA=0x6C2000");
    }

    [Token(Token = "0x600D10B")]
    [Address(RVA = "0xB21500", Offset = "0xB1FF00", VA = "0x180B21500")]
    private void OnConnect(NetworkMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D10B token=0x600D10B RVA=0xB21500");
    }

    [Token(Token = "0x600D10C")]
    [Address(RVA = "0xB216A0", Offset = "0xB200A0", VA = "0x180B216A0")]
    private void OnDisconnect(NetworkMessage message)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D10C token=0x600D10C RVA=0xB216A0");
    }

    [Token(Token = "0x600D10D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ConnectionClient()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600D10D token=0x600D10D RVA=0x6C2000");
    }
}

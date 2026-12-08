// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.Network;

[Token(Token = "0x2002D0E")]
public class NetworkServer : AbstractNetwork
{
    [Token(Token = "0x400F368")]
    [FieldOffset(Offset = "0x0")]
    private static NetworkServer _defaultInstance;

    [Token(Token = "0x400F369")]
    [FieldOffset(Offset = "0x30")]
    private Dictionary<int, NetworkConnection> _connections;

    [Token(Token = "0x17002ADB")]
    public static NetworkServer Default
    {
        [Token(Token = "0x60116D3")]
        [Address(RVA = "0x1045570", Offset = "0x1043F70", VA = "0x181045570")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116D3 token=0x60116D3 RVA=0x1045570"); }
    }

    [Token(Token = "0x60116D4")]
    [Address(RVA = "0x1045700", Offset = "0x1044100", VA = "0x181045700")]
    public bool Listen(int port)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116D4 token=0x60116D4 RVA=0x1045700");
    }

    [Token(Token = "0x60116D5")]
    [Address(RVA = "0x1043630", Offset = "0x1042030", VA = "0x181043630")]
    public void Shutdown()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116D5 token=0x60116D5 RVA=0x1043630");
    }

    [Token(Token = "0x60116D6")]
    [Address(RVA = "0x1045750", Offset = "0x1044150", VA = "0x181045750", Slot = "4")]
    protected override void OnConnect(int connectionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116D6 token=0x60116D6 RVA=0x1045750");
    }

    [Token(Token = "0x60116D7")]
    [Address(RVA = "0x10458A0", Offset = "0x10442A0", VA = "0x1810458A0", Slot = "5")]
    protected override void OnData(int connectionIndex, NetworkChannel channel, byte[] buffer, int bufferOffset, int bufferCount)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116D7 token=0x60116D7 RVA=0x10458A0");
    }

    [Token(Token = "0x60116D8")]
    [Address(RVA = "0x10459F0", Offset = "0x10443F0", VA = "0x1810459F0", Slot = "6")]
    protected override void OnDisconnect(int connectionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116D8 token=0x60116D8 RVA=0x10459F0");
    }

    [Token(Token = "0x60116D9")]
    [Address(RVA = "0x1045B60", Offset = "0x1044560", VA = "0x181045B60", Slot = "7")]
    protected override void OnPacketProcessingError(int connectionIndex)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116D9 token=0x60116D9 RVA=0x1045B60");
    }

    [Token(Token = "0x60116DA")]
    [Address(RVA = "0x1045BF0", Offset = "0x10445F0", VA = "0x181045BF0")]
    public NetworkServer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116DA token=0x60116DA RVA=0x1045BF0");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Network;

[Token(Token = "0x2002D09")]
public class NetworkConnectConfiguration
{
    [Token(Token = "0x400F33F")]
    public const int CONNECTION_LIMIT = 32;

    [Token(Token = "0x400F340")]
    [FieldOffset(Offset = "0x10")]
    public int ConnectionLimit;

    [Token(Token = "0x400F341")]
    public const int PACKET_SIZE = 1200;

    [Token(Token = "0x400F342")]
    [FieldOffset(Offset = "0x14")]
    public int PacketSize;

    [Token(Token = "0x400F343")]
    public const int CONNECTING_TIMEOUT = 4000;

    [Token(Token = "0x400F344")]
    [FieldOffset(Offset = "0x18")]
    public uint ConnectingTimeout;

    [Token(Token = "0x400F345")]
    public const int RESEND_CONNECT_INTERVAL = 250;

    [Token(Token = "0x400F346")]
    [FieldOffset(Offset = "0x1C")]
    public uint ResendConnectInterval;

    [Token(Token = "0x400F347")]
    public const int WAIT_TIMEOUT = 2000;

    [Token(Token = "0x400F348")]
    [FieldOffset(Offset = "0x20")]
    public uint WaitTimeout;

    [Token(Token = "0x400F349")]
    public const int DISCONNECT_TIMEOUT = 12000;

    [Token(Token = "0x400F34A")]
    [FieldOffset(Offset = "0x24")]
    public uint DisconnectTimeout;

    [Token(Token = "0x400F34B")]
    public const int PING_INTERVAL = 1000;

    [Token(Token = "0x400F34C")]
    [FieldOffset(Offset = "0x28")]
    public uint PingInterval;

    [Token(Token = "0x400F34D")]
    public const int SEND_WINDOW_SIZE = 256;

    [Token(Token = "0x400F34E")]
    [FieldOffset(Offset = "0x2C")]
    public uint SendWindowSize;

    [Token(Token = "0x400F34F")]
    public const int RECEIVE_WINDOW_SIZE = 256;

    [Token(Token = "0x400F350")]
    [FieldOffset(Offset = "0x30")]
    public uint ReceiveWindowSize;

    [Token(Token = "0x400F351")]
    public const int SEND_POOL_LIMIT = 8192;

    [Token(Token = "0x400F352")]
    [FieldOffset(Offset = "0x34")]
    public int SendPoolLimit;

    [Token(Token = "0x400F353")]
    public const int RECEIVE_POOL_LIMIT = 8192;

    [Token(Token = "0x400F354")]
    [FieldOffset(Offset = "0x38")]
    public int ReceivePoolLimit;

    [Token(Token = "0x60116A2")]
    [Address(RVA = "0x1043740", Offset = "0x1042140", VA = "0x181043740")]
    public NetworkConnectConfiguration()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060116A2 token=0x60116A2 RVA=0x1043740");
    }
}

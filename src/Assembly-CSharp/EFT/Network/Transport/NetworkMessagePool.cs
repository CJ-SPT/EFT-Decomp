// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Buffers;
using Il2CppDummyDll;
using Mirror;

namespace EFT.Network.Transport;

[Token(Token = "0x2002D28")]
public static class NetworkMessagePool
{
    [Token(Token = "0x400F3E0")]
    [FieldOffset(Offset = "0x0")]
    private static readonly ConcurrentPool<NetworkMessagePooled> _pool;

    [Token(Token = "0x400F3E1")]
    [FieldOffset(Offset = "0x8")]
    private static readonly ArrayPool<byte> _bytePool;

    [Token(Token = "0x601178E")]
    [Address(RVA = "0x1055710", Offset = "0x1054110", VA = "0x181055710")]
    public static NetworkMessagePooled Create()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601178E token=0x601178E RVA=0x1055710");
    }

    [Token(Token = "0x601178F")]
    [Address(RVA = "0x1055750", Offset = "0x1054150", VA = "0x181055750")]
    public static NetworkMessagePooled Get(NetworkChannel channel, NetworkSystemMessageType type, ArraySegment<byte> buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601178F token=0x601178F RVA=0x1055750");
    }

    [Token(Token = "0x6011790")]
    [Address(RVA = "0x1055840", Offset = "0x1054240", VA = "0x181055840")]
    public static NetworkMessagePooled Get(NetworkChannel channel, NetworkSystemMessageType type, byte[] buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011790 token=0x6011790 RVA=0x1055840");
    }

    [Token(Token = "0x6011791")]
    [Address(RVA = "0x10558E0", Offset = "0x10542E0", VA = "0x1810558E0")]
    public static NetworkMessagePooled Get(NetworkChannel channel, NetworkSystemMessageType type, byte[] buffer, int offset, int count)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011791 token=0x6011791 RVA=0x10558E0");
    }

    [Token(Token = "0x6011792")]
    [Address(RVA = "0x1055C00", Offset = "0x1054600", VA = "0x181055C00")]
    public static NetworkMessagePooled GetPooledNoCopy(NetworkChannel channel, NetworkSystemMessageType type, ArraySegment<byte> buffer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011792 token=0x6011792 RVA=0x1055C00");
    }

    [Token(Token = "0x6011793")]
    [Address(RVA = "0x1055E00", Offset = "0x1054800", VA = "0x181055E00")]
    public static void Return(NetworkMessagePooled messageSegment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011793 token=0x6011793 RVA=0x1055E00");
    }

    [Token(Token = "0x6011794")]
    [Address(RVA = "0x1055F70", Offset = "0x1054970", VA = "0x181055F70")]
    static NetworkMessagePool()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011794 token=0x6011794 RVA=0x1055F70");
    }
}

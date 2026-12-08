// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Net;
using Il2CppDummyDll;

namespace WhereAllocation;

[Token(Token = "0x2000005")]
public class IPEndPointNonAlloc : IPEndPoint
{
    [Token(Token = "0x4000002")]
    [FieldOffset(Offset = "0x20")]
    public SocketAddress temp;

    [Token(Token = "0x6000006")]
    [Address(RVA = "0x5A19FE0", Offset = "0x5A189E0", VA = "0x185A19FE0")]
    public IPEndPointNonAlloc(long address, int port)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000006 token=0x6000006 RVA=0x5A19FE0");
    }

    [Token(Token = "0x6000007")]
    [Address(RVA = "0x5A1A0B0", Offset = "0x5A18AB0", VA = "0x185A1A0B0")]
    public IPEndPointNonAlloc(IPAddress address, int port)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=0x5A1A0B0");
    }

    [Token(Token = "0x6000008")]
    [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "5")]
    public override SocketAddress Serialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000008 token=0x6000008 RVA=0x710A10");
    }

    [Token(Token = "0x6000009")]
    [Address(RVA = "0x5A1A180", Offset = "0x5A18B80", VA = "0x185A1A180", Slot = "6")]
    public override EndPoint Create(SocketAddress socketAddress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=0x5A1A180");
    }

    [Token(Token = "0x600000A")]
    [Address(RVA = "0x1049D50", Offset = "0x1048750", VA = "0x181049D50", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=0x1049D50");
    }

    [Token(Token = "0x600000B")]
    [Address(RVA = "0x5A1A4C0", Offset = "0x5A18EC0", VA = "0x185A1A4C0")]
    public IPEndPoint DeepCopyIPEndPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=0x5A1A4C0");
    }
}

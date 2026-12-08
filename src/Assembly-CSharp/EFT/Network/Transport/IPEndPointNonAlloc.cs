// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Net;
using Il2CppDummyDll;

namespace EFT.Network.Transport;

[Token(Token = "0x2002D1C")]
public class IPEndPointNonAlloc : IPEndPoint
{
    [Token(Token = "0x400F39A")]
    [FieldOffset(Offset = "0x20")]
    public SocketAddress temp;

    [Token(Token = "0x601171E")]
    [Address(RVA = "0x1049870", Offset = "0x1048270", VA = "0x181049870")]
    public IPEndPointNonAlloc(long address, int port)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601171E token=0x601171E RVA=0x1049870");
    }

    [Token(Token = "0x601171F")]
    [Address(RVA = "0x1049940", Offset = "0x1048340", VA = "0x181049940")]
    public IPEndPointNonAlloc(IPAddress address, int port)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601171F token=0x601171F RVA=0x1049940");
    }

    [Token(Token = "0x6011720")]
    [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "5")]
    public override SocketAddress Serialize()
    {
        // Reimplemented token=0x06011720 nativeRVA=0x710A10.
        // Evidence: evidence/leaf-accessors-recovery.json.
        return this.temp;
    }

    [Token(Token = "0x6011721")]
    [Address(RVA = "0x1049A10", Offset = "0x1048410", VA = "0x181049A10", Slot = "6")]
    public override EndPoint Create(SocketAddress socketAddress)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011721 token=0x6011721 RVA=0x1049A10");
    }

    [Token(Token = "0x6011722")]
    [Address(RVA = "0x1049D50", Offset = "0x1048750", VA = "0x181049D50", Slot = "2")]
    public override int GetHashCode()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011722 token=0x6011722 RVA=0x1049D50");
    }

    [Token(Token = "0x6011723")]
    [Address(RVA = "0x1049D80", Offset = "0x1048780", VA = "0x181049D80")]
    public IPEndPoint DeepCopyIPEndPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06011723 token=0x6011723 RVA=0x1049D80");
    }
}

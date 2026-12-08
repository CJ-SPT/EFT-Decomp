// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.IO;
using Il2CppDummyDll;

namespace Comfort.Net.Dispatching;

[Token(Token = "0x2000040")]
public struct ConnectResponse
{
    [Token(Token = "0x4000099")]
    [FieldOffset(Offset = "0x0")]
    public readonly long ConnectionId;

    [Token(Token = "0x400009A")]
    [FieldOffset(Offset = "0x8")]
    public readonly SessionResponse SessionResponse;

    [Token(Token = "0x6000133")]
    [Address(RVA = "0x2780990", Offset = "0x277F390", VA = "0x182780990")]
    public ConnectResponse(long connectionId, SessionResponse sessionResponse)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000133 token=0x6000133 RVA=0x2780990");
    }

    [Token(Token = "0x6000134")]
    [Address(RVA = "0x27809F0", Offset = "0x277F3F0", VA = "0x1827809F0")]
    public void Save(BinaryWriter writer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000134 token=0x6000134 RVA=0x27809F0");
    }

    [Token(Token = "0x6000135")]
    [Address(RVA = "0x2780AB0", Offset = "0x277F4B0", VA = "0x182780AB0")]
    public static ConnectResponse Load(BinaryReader reader)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000135 token=0x6000135 RVA=0x2780AB0");
    }
}

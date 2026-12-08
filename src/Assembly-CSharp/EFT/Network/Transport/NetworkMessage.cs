// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Network.Transport;

[Token(Token = "0x2002D27")]
public class NetworkMessage
{
    [Token(Token = "0x400F3DD")]
    [FieldOffset(Offset = "0x10")]
    public NetworkChannel Channel;

    [Token(Token = "0x400F3DE")]
    [FieldOffset(Offset = "0x14")]
    public NetworkSystemMessageType Type;

    [Token(Token = "0x400F3DF")]
    [FieldOffset(Offset = "0x18")]
    public ArraySegment<byte> Buffer;

    [Token(Token = "0x601178D")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public NetworkMessage()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601178D token=0x601178D RVA=0x6C2000");
    }
}

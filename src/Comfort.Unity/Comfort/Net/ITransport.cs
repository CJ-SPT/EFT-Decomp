// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Comfort.Net;

[Token(Token = "0x200001A")]
public interface ITransport
{
    [Token(Token = "0x17000018")]
    TransportInfo Info
    {
        [Token(Token = "0x6000066")]
        get;
    }

    [Token(Token = "0x6000067")]
    bool CheckConnect();

    [Token(Token = "0x6000068")]
    bool Send(ref ArraySegment<byte> segment, Action<int> callback);

    [Token(Token = "0x6000069")]
    bool Receive(ref ArraySegment<byte> segment, Action<int> callback);

    [Token(Token = "0x600006A")]
    void Close();

    [Token(Token = "0x600006B")]
    void Destroy();
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Comfort.Transceivers;
using Il2CppDummyDll;

namespace Comfort.Net;

[Token(Token = "0x2000008")]
public interface IConnection
{
    [Token(Token = "0x1700000E")]
    long Id
    {
        [Token(Token = "0x600002B")]
        get;
    }

    [Token(Token = "0x1700000F")]
    string ClientId
    {
        [Token(Token = "0x600002C")]
        get;
    }

    [Token(Token = "0x17000010")]
    IFrameIndexer FrameIndexer
    {
        [Token(Token = "0x600002D")]
        get;
    }

    [Token(Token = "0x17000011")]
    TimeSpan Ping
    {
        [Token(Token = "0x600002E")]
        get;
    }

    [Token(Token = "0x17000012")]
    ConnectionState State
    {
        [Token(Token = "0x600002F")]
        get;
    }

    [Token(Token = "0x17000013")]
    Transceiver Receiver
    {
        [Token(Token = "0x600003A")]
        get;
        [Token(Token = "0x600003B")]
        set;
    }

    [Token(Token = "0x14000002")]
    event EventHandler<ConnectionLostedEventArgs> LostedEvent;

    [Token(Token = "0x14000003")]
    event EventHandler<ConnectionRestoredEventArgs> RestoredEvent;

    [Token(Token = "0x14000004")]
    event EventHandler<ConnectionClosingEventArgs> ClosingEvent;

    [Token(Token = "0x14000005")]
    event EventHandler<ConnectionClosedEventArgs> ClosedEvent;

    [Token(Token = "0x6000038")]
    int Send(ref ArraySegment<byte> segment);

    [Token(Token = "0x6000039")]
    int SendUnreliable(ref ArraySegment<byte> segment);

    [Token(Token = "0x600003C")]
    void Close(ErrorCode errorCode);
}

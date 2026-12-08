// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;

namespace EFT.Communications;

[Token(Token = "0x2002383")]
public interface ILongPollingRequest
{
    [Token(Token = "0x1700201D")]
    ENotificationTransportType TransportType
    {
        [Token(Token = "0x600E200")]
        get;
    }

    [Token(Token = "0x1700201E")]
    IReadOnlyDictionary<string, string> UriParams
    {
        [Token(Token = "0x600E201")]
        get;
    }

    [Token(Token = "0x1700201F")]
    IReadOnlyDictionary<string, string> RequestHeaders
    {
        [Token(Token = "0x600E202")]
        get;
    }

    [Token(Token = "0x17002020")]
    bool Closed
    {
        [Token(Token = "0x600E208")]
        get;
    }

    [Token(Token = "0x600E203")]
    void SetUri(string uri);

    [Token(Token = "0x600E204")]
    void SetUriParam(string key, string value);

    [Token(Token = "0x600E205")]
    void SetRequestHeader(string key, string value);

    [Token(Token = "0x600E206")]
    void Open(Action<long, byte[]> onMessage, Action<long, string> onError);

    [Token(Token = "0x600E207")]
    void Close();
}

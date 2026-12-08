// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Comfort.Net;

[Token(Token = "0x2000015")]
public interface IPeer
{
    [Token(Token = "0x17000015")]
    Status Status
    {
        [Token(Token = "0x6000054")]
        get;
    }

    [Token(Token = "0x17000016")]
    ErrorCode ErrorCode
    {
        [Token(Token = "0x6000057")]
        get;
    }

    [Token(Token = "0x17000017")]
    bool ConnectionCached
    {
        [Token(Token = "0x6000058")]
        get;
    }

    [Token(Token = "0x14000006")]
    event Action<StatusChangedEventArgs> StatusChangedEvent;

    [Token(Token = "0x6000059")]
    void Destroy();
}

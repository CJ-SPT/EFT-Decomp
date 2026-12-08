// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace Comfort.Common;

[Token(Token = "0x2000009")]
public interface IDestroyable
{
    [Token(Token = "0x17000007")]
    bool Destroyed
    {
        [Token(Token = "0x6000041")]
        get;
    }

    [Token(Token = "0x14000001")]
    event Action DestroyedEvent;
}

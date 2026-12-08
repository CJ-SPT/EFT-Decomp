// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Network;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A2F")]
public interface ICommandMessage : ISerializableMessage, IDisposable
{
    [Token(Token = "0x170027EA")]
    CommandMessageType Type
    {
        [Token(Token = "0x601074D")]
        get;
    }

    [Token(Token = "0x601074E")]
    ICommandMessage CloneCommand();
}

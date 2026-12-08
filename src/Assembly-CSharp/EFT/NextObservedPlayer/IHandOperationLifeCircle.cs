// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.NextObservedPlayer;

[Token(Token = "0x2002A58")]
public interface IHandOperationLifeCircle
{
    [Token(Token = "0x6010879")]
    void Entry(IHandOperation from);

    [Token(Token = "0x601087A")]
    void Exit(IHandOperation to);

    [Token(Token = "0x601087B")]
    void FastForward();

    [Token(Token = "0x601087C")]
    void Transition(Type toOperation, IHandOperation operation);

    [Token(Token = "0x601087D")]
    void CheckAbort(CommandMessageType messageType);
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Console.Core;

[Token(Token = "0x2000042")]
public interface IConsoleCommand
{
    [Token(Token = "0x17000027")]
    object[] ArgumentsValue
    {
        [Token(Token = "0x6000117")]
        get;
    }

    [Token(Token = "0x6000116")]
    void Execute(ConsoleProcessor processor, Action<Exception> onComplete);
}

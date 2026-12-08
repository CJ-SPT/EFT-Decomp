// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Console.Core;

[Token(Token = "0x2000047")]
public abstract class SyncCommand : IConsoleCommand
{
    [Token(Token = "0x40000BB")]
    [FieldOffset(Offset = "0x10")]
    protected ConsoleProcessor _processor;

    [Token(Token = "0x1700002B")]
    public abstract object[] ArgumentsValue
    {
        [Token(Token = "0x6000128")]
        get;
    }

    [Token(Token = "0x6000129")]
    [Address(RVA = "0x2633E10", Offset = "0x2632810", VA = "0x182633E10", Slot = "4")]
    public void Execute(ConsoleProcessor processor, Action<Exception> onComplete)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000129 token=0x6000129 RVA=0x2633E10");
    }

    [Token(Token = "0x600012A")]
    public abstract void Execute();

    [Token(Token = "0x600012B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected SyncCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600012B token=0x600012B RVA=0x6C2000");
    }
}

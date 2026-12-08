// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Console.Core;

[Token(Token = "0x2000014")]
public struct CommandRegisterData
{
    [Token(Token = "0x400002D")]
    [FieldOffset(Offset = "0x0")]
    public IConsoleCommand Command;

    [Token(Token = "0x400002E")]
    [FieldOffset(Offset = "0x8")]
    public ExecutionContext.CompleteCallback Callback;

    [Token(Token = "0x6000045")]
    [Address(RVA = "0x232D090", Offset = "0x232BA90", VA = "0x18232D090")]
    public CommandRegisterData(IConsoleCommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000045 token=0x6000045 RVA=0x232D090");
    }

    [Token(Token = "0x6000046")]
    [Address(RVA = "0x6F8190", Offset = "0x6F6B90", VA = "0x1806F8190")]
    public CommandRegisterData(IConsoleCommand command, ExecutionContext.CompleteCallback callback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000046 token=0x6000046 RVA=0x6F8190");
    }
}

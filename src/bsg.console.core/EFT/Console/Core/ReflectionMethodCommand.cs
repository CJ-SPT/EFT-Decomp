// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Console.Core;

[Token(Token = "0x2000046")]
public class ReflectionMethodCommand : SyncCommand, ICustomPrintCommand
{
    [Token(Token = "0x40000B7")]
    [FieldOffset(Offset = "0x18")]
    private Action<object[]> _method;

    [Token(Token = "0x40000B8")]
    [FieldOffset(Offset = "0x20")]
    protected new ConsoleProcessor _processor;

    [Token(Token = "0x40000B9")]
    [FieldOffset(Offset = "0x28")]
    protected Func<string> _originalInput;

    [Token(Token = "0x40000BA")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly object[] ArgumentsValue__BackingField;

    [Token(Token = "0x1700002A")]
    public override object[] ArgumentsValue
    {
        [Token(Token = "0x6000124")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440", Slot = "6")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000124 token=0x6000124 RVA=0x78C440"); }
    }

    [Token(Token = "0x6000125")]
    [Address(RVA = "0x2633CC0", Offset = "0x26326C0", VA = "0x182633CC0")]
    public ReflectionMethodCommand(Func<string> originalInput, Action<object[]> method, object[] pars)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000125 token=0x6000125 RVA=0x2633CC0");
    }

    [Token(Token = "0x6000126")]
    [Address(RVA = "0x2633DD0", Offset = "0x26327D0", VA = "0x182633DD0", Slot = "7")]
    public override void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000126 token=0x6000126 RVA=0x2633DD0");
    }

    [Token(Token = "0x6000127")]
    [Address(RVA = "0xC5E010", Offset = "0xC5CA10", VA = "0x180C5E010", Slot = "8")]
    public string PrintCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000127 token=0x6000127 RVA=0xC5E010");
    }
}

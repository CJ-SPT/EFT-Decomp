// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.Console.Core;

[Token(Token = "0x2000004")]
public abstract class AsyncCommand : IConsoleCommand
{
    [Token(Token = "0x2000005")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass3_0
    {
        [Token(Token = "0x4000003")]
        [FieldOffset(Offset = "0x10")]
        public Action<Exception> onComplete;

        [Token(Token = "0x6000007")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass3_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000007 token=0x6000007 RVA=0x6C2000");
        }

        [Token(Token = "0x6000008")]
        [Address(RVA = "0x2622E30", Offset = "0x2621830", VA = "0x182622E30")]
        internal void _003CExecute_003Eb__0(Task t)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000008 token=0x6000008 RVA=0x2622E30");
        }
    }

    [Token(Token = "0x4000002")]
    [FieldOffset(Offset = "0x10")]
    protected ConsoleProcessor _processor;

    [Token(Token = "0x17000001")]
    public abstract object[] ArgumentsValue
    {
        [Token(Token = "0x6000003")]
        get;
    }

    [Token(Token = "0x6000004")]
    [Address(RVA = "0x2622C30", Offset = "0x2621630", VA = "0x182622C30", Slot = "4")]
    public void Execute(ConsoleProcessor processor, Action<Exception> onComplete)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000004 token=0x6000004 RVA=0x2622C30");
    }

    [Token(Token = "0x6000005")]
    public abstract Task Execute();

    [Token(Token = "0x6000006")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected AsyncCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000006 token=0x6000006 RVA=0x6C2000");
    }
}

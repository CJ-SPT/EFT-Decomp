// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.Console.Core;

[Token(Token = "0x2000006")]
public class AsyncReflectionMethodCommand : AsyncCommand, ICustomPrintCommand
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000007")]
    [CompilerGenerated]
    private struct _003CExecute_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x4000007")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000008")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4000009")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public AsyncReflectionMethodCommand _003C_003E4__this;

        [Token(Token = "0x400000A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600000D")]
        [Address(RVA = "0x2623150", Offset = "0x2621B50", VA = "0x182623150", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000D token=0x600000D RVA=0x2623150");
        }

        [Token(Token = "0x600000E")]
        [Address(RVA = "0x2623460", Offset = "0x2621E60", VA = "0x182623460", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000E token=0x600000E RVA=0x2623460");
        }
    }

    [Token(Token = "0x4000004")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private readonly Func<object[], Task> _method;

    [Token(Token = "0x4000005")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly object[] ArgumentsValue__BackingField;

    [Token(Token = "0x4000006")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    protected Func<string> _originalInput;

    [Token(Token = "0x17000002")]
    public override object[] ArgumentsValue
    {
        [Token(Token = "0x6000009")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10", Slot = "6")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000009 token=0x6000009 RVA=0x710A10"); }
    }

    [Token(Token = "0x600000A")]
    [Address(RVA = "0x2622E90", Offset = "0x2621890", VA = "0x182622E90")]
    public AsyncReflectionMethodCommand(Func<string> originalInput, Func<object[], Task> method, object[] pars)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000A token=0x600000A RVA=0x2622E90");
    }

    [Token(Token = "0x600000B")]
    [Address(RVA = "0x2622FA0", Offset = "0x26219A0", VA = "0x182622FA0", Slot = "7")]
    [AsyncStateMachine(typeof(_003CExecute_003Ed__6))]
    public override Task Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000B token=0x600000B RVA=0x2622FA0");
    }

    [Token(Token = "0x600000C")]
    [Address(RVA = "0xC5E010", Offset = "0xC5CA10", VA = "0x180C5E010", Slot = "8")]
    public string PrintCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600000C token=0x600000C RVA=0xC5E010");
    }
}

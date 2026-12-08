// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using EFT.Console.Core;
using Il2CppDummyDll;

namespace EFT.Console.Commands;

[Token(Token = "0x200237C")]
[ConsoleCommand("wait", "", null, "", new string[] { "w" })]
public class WaitCommand : AsyncCommand
{
    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200237D")]
    [CompilerGenerated]
    private struct _003CExecute_003Ed__4 : IAsyncStateMachine
    {
        [Token(Token = "0x400CB2C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CB2D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CB2E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public WaitCommand _003C_003E4__this;

        [Token(Token = "0x400CB2F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private TaskAwaiter _003C_003Eu__1;

        [Token(Token = "0x600E1F8")]
        [Address(RVA = "0xC867E0", Offset = "0xC851E0", VA = "0x180C867E0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1F8 token=0x600E1F8 RVA=0xC867E0");
        }

        [Token(Token = "0x600E1F9")]
        [Address(RVA = "0xC86B30", Offset = "0xC85530", VA = "0x180C86B30", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1F9 token=0x600E1F9 RVA=0xC86B30");
        }
    }

    [Token(Token = "0x400CB2B")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private float _seconds;

    [Token(Token = "0x1700201B")]
    public override object[] ArgumentsValue
    {
        [Token(Token = "0x600E1F5")]
        [Address(RVA = "0xC86580", Offset = "0xC84F80", VA = "0x180C86580", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1F5 token=0x600E1F5 RVA=0xC86580"); }
    }

    [Token(Token = "0x600E1F6")]
    [Address(RVA = "0x8B9AA0", Offset = "0x8B84A0", VA = "0x1808B9AA0")]
    public WaitCommand(float seconds)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1F6 token=0x600E1F6 RVA=0x8B9AA0");
    }

    [Token(Token = "0x600E1F7")]
    [Address(RVA = "0xC86630", Offset = "0xC85030", VA = "0x180C86630", Slot = "7")]
    [AsyncStateMachine(typeof(_003CExecute_003Ed__4))]
    public override Task Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1F7 token=0x600E1F7 RVA=0xC86630");
    }
}

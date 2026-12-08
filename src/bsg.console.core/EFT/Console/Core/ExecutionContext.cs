// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.Console.Core;

[Token(Token = "0x200003E")]
public class ExecutionContext
{
    [Token(Token = "0x200003F")]
    public delegate void CompleteCallback(Exception exception);

    [Token(Token = "0x2000040")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass30_0
    {
        [Token(Token = "0x40000AD")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ExecutionContext _003C_003E4__this;

        [Token(Token = "0x40000AE")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public IConsoleCommand command;

        [Token(Token = "0x40000AF")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CompleteCallback onComplete;

        [Token(Token = "0x6000112")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass30_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000112 token=0x6000112 RVA=0x6C2000");
        }

        [Token(Token = "0x6000113")]
        [Address(RVA = "0x26337D0", Offset = "0x26321D0", VA = "0x1826337D0")]
        internal void _003CExecuteCommand_003Eb__0(Exception e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000113 token=0x6000113 RVA=0x26337D0");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000041")]
    [CompilerGenerated]
    private struct _003CStartProcessNextCommand_003Ed__29 : IAsyncStateMachine
    {
        [Token(Token = "0x40000B0")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x40000B1")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x40000B2")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ExecutionContext _003C_003E4__this;

        [Token(Token = "0x40000B3")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CommandRegisterData _003Cel_003E5__2;

        [Token(Token = "0x40000B4")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private YieldAwaitable.YieldAwaiter _003C_003Eu__1;

        [Token(Token = "0x6000114")]
        [Address(RVA = "0x2633810", Offset = "0x2632210", VA = "0x182633810", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000114 token=0x6000114 RVA=0x2633810");
        }

        [Token(Token = "0x6000115")]
        [Address(RVA = "0x2633BB0", Offset = "0x26325B0", VA = "0x182633BB0", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000115 token=0x6000115 RVA=0x2633BB0");
        }
    }

    [Token(Token = "0x40000A2")]
    private const int MAX_COMMAND_PER_FRAME = 20;

    [Token(Token = "0x40000A3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<IConsoleCommand> m_OnSchedule;

    [Token(Token = "0x40000A4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<IConsoleCommand> m_OnExecuteStart;

    [Token(Token = "0x40000A5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<IConsoleCommand> m_OnExecuteSuccess;

    [Token(Token = "0x40000A6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<IConsoleCommand, Exception> m_OnExecuteFailed;

    [Token(Token = "0x40000A7")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly string Name__BackingField;

    [Token(Token = "0x40000A8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private float LastBusyTime__BackingField;

    [Token(Token = "0x40000A9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private ConsoleProcessor _processor;

    [Token(Token = "0x40000AA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly LinkedList<CommandRegisterData> _queue;

    [Token(Token = "0x40000AB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
    private bool _isBusy;

    [Token(Token = "0x40000AC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x54")]
    private (int currentFrame, int commandCount) _frameStatus;

    [Token(Token = "0x17000024")]
    public string Name
    {
        [Token(Token = "0x6000104")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000104 token=0x6000104 RVA=0x78C440"); }
    }

    [Token(Token = "0x17000025")]
    public bool IsBusy
    {
        [Token(Token = "0x6000105")]
        [Address(RVA = "0x2632890", Offset = "0x2631290", VA = "0x182632890")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000105 token=0x6000105 RVA=0x2632890"); }
    }

    [Token(Token = "0x17000026")]
    public float LastBusyTime
    {
        [Token(Token = "0x6000106")]
        [Address(RVA = "0x715F00", Offset = "0x714900", VA = "0x180715F00")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000106 token=0x6000106 RVA=0x715F00"); }
        [Token(Token = "0x6000107")]
        [Address(RVA = "0x715F10", Offset = "0x714910", VA = "0x180715F10")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000107 token=0x6000107 RVA=0x715F10"); }
    }

    [Token(Token = "0x14000005")]
    public event Action<IConsoleCommand> OnSchedule
    {
        [Token(Token = "0x60000FC")]
        [Address(RVA = "0x2632010", Offset = "0x2630A10", VA = "0x182632010")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FC token=0x60000FC RVA=0x2632010"); }
        [Token(Token = "0x60000FD")]
        [Address(RVA = "0x2632120", Offset = "0x2630B20", VA = "0x182632120")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FD token=0x60000FD RVA=0x2632120"); }
    }

    [Token(Token = "0x14000006")]
    public event Action<IConsoleCommand> OnExecuteStart
    {
        [Token(Token = "0x60000FE")]
        [Address(RVA = "0x2632230", Offset = "0x2630C30", VA = "0x182632230")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FE token=0x60000FE RVA=0x2632230"); }
        [Token(Token = "0x60000FF")]
        [Address(RVA = "0x2632340", Offset = "0x2630D40", VA = "0x182632340")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000FF token=0x60000FF RVA=0x2632340"); }
    }

    [Token(Token = "0x14000007")]
    public event Action<IConsoleCommand> OnExecuteSuccess
    {
        [Token(Token = "0x6000100")]
        [Address(RVA = "0x2632450", Offset = "0x2630E50", VA = "0x182632450")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000100 token=0x6000100 RVA=0x2632450"); }
        [Token(Token = "0x6000101")]
        [Address(RVA = "0x2632560", Offset = "0x2630F60", VA = "0x182632560")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000101 token=0x6000101 RVA=0x2632560"); }
    }

    [Token(Token = "0x14000008")]
    public event Action<IConsoleCommand, Exception> OnExecuteFailed
    {
        [Token(Token = "0x6000102")]
        [Address(RVA = "0x2632670", Offset = "0x2631070", VA = "0x182632670")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000102 token=0x6000102 RVA=0x2632670"); }
        [Token(Token = "0x6000103")]
        [Address(RVA = "0x2632780", Offset = "0x2631180", VA = "0x182632780")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000103 token=0x6000103 RVA=0x2632780"); }
    }

    [Token(Token = "0x6000108")]
    [Address(RVA = "0x26328F0", Offset = "0x26312F0", VA = "0x1826328F0")]
    public ExecutionContext(ConsoleProcessor owner, string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000108 token=0x6000108 RVA=0x26328F0");
    }

    [Token(Token = "0x6000109")]
    [Address(RVA = "0x2632A70", Offset = "0x2631470", VA = "0x182632A70")]
    public void RegisterForExecute(ERegisterMode mode, IEnumerable<CommandRegisterData> toRegister)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000109 token=0x6000109 RVA=0x2632A70");
    }

    [Token(Token = "0x600010A")]
    [Address(RVA = "0x2632F80", Offset = "0x2631980", VA = "0x182632F80")]
    [AsyncStateMachine(typeof(_003CStartProcessNextCommand_003Ed__29))]
    private Task StartProcessNextCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010A token=0x600010A RVA=0x2632F80");
    }

    [Token(Token = "0x600010B")]
    [Address(RVA = "0x2633130", Offset = "0x2631B30", VA = "0x182633130")]
    private void ExecuteCommand(IConsoleCommand command, CompleteCallback onComplete)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010B token=0x600010B RVA=0x2633130");
    }

    [Token(Token = "0x600010C")]
    [Address(RVA = "0x2633480", Offset = "0x2631E80", VA = "0x182633480")]
    private void ExecuteCommandCallback(IConsoleCommand command, Exception error, CompleteCallback onComplete)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010C token=0x600010C RVA=0x2633480");
    }

    [Token(Token = "0x600010D")]
    [Address(RVA = "0x26335D0", Offset = "0x2631FD0", VA = "0x1826335D0")]
    [CompilerGenerated]
    private LinkedListNode<CommandRegisterData> _003CRegisterForExecute_003Eb__28_0(
        LinkedListNode<CommandRegisterData> accum,
        CommandRegisterData el
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600010D token=0x600010D RVA=0x26335D0");
    }
}

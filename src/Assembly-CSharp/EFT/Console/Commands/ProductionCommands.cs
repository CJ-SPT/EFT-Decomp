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

[Token(Token = "0x2002371")]
public class ProductionCommands
{
    [Token(Token = "0x2002372")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass6_0
    {
        [Token(Token = "0x400CB11")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<bool> executeComplete;

        [Token(Token = "0x600E1D9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass6_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1D9 token=0x600E1D9 RVA=0x6C2000");
        }

        [Token(Token = "0x600E1DA")]
        [Address(RVA = "0xC84050", Offset = "0xC82A50", VA = "0x180C84050")]
        internal void _003CPerfTest_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1DA token=0x600E1DA RVA=0xC84050");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2002373")]
    [CompilerGenerated]
    private struct _003CPerfTest_003Ed__6 : IAsyncStateMachine
    {
        [Token(Token = "0x400CB12")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x400CB13")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x400CB14")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public int overall;

        [Token(Token = "0x400CB15")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x24")]
        public int every;

        [Token(Token = "0x400CB16")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public string label;

        [Token(Token = "0x400CB17")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<bool> _003C_003Eu__1;

        [Token(Token = "0x600E1DB")]
        [Address(RVA = "0xC840C0", Offset = "0xC82AC0", VA = "0x180C840C0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1DB token=0x600E1DB RVA=0xC840C0");
        }

        [Token(Token = "0x600E1DC")]
        [Address(RVA = "0xC84850", Offset = "0xC83250", VA = "0x180C84850", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1DC token=0x600E1DC RVA=0xC84850");
        }
    }

    [Token(Token = "0x600E1D1")]
    [Address(RVA = "0xC83A40", Offset = "0xC82440", VA = "0x180C83A40")]
    [ConsoleCommand("quit", "", null, "", new string[] { "q" })]
    public static void Quit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1D1 token=0x600E1D1 RVA=0xC83A40");
    }

    [Token(Token = "0x600E1D2")]
    [Address(RVA = "0xC83A90", Offset = "0xC82490", VA = "0x180C83A90")]
    [ConsoleCommand("quit_with_code", "", null, "", new string[] { })]
    public static void QuitWithCode(int code)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1D2 token=0x600E1D2 RVA=0xC83A90");
    }

    [Token(Token = "0x600E1D3")]
    [Address(RVA = "0xC83B20", Offset = "0xC82520", VA = "0x180C83B20")]
    [ConsoleCommand("fps", "", null, "", new string[] { })]
    public static void Fps([ConsoleArgument("0", "0:Off, 1:FPS, 2:RTT, 3:Extended")] int mode)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1D3 token=0x600E1D3 RVA=0xC83B20");
    }

    [Token(Token = "0x600E1D4")]
    [Address(RVA = "0xC83C40", Offset = "0xC82640", VA = "0x180C83C40")]
    [ConsoleCommand("spec_next", "", null, "", new string[] { })]
    public static void SpecNext()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1D4 token=0x600E1D4 RVA=0xC83C40");
    }

    [Token(Token = "0x600E1D5")]
    [Address(RVA = "0xC83D00", Offset = "0xC82700", VA = "0x180C83D00")]
    [ConsoleCommand("spec_prev", "", null, "", new string[] { })]
    public static void SpecPrev()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1D5 token=0x600E1D5 RVA=0xC83D00");
    }

    [Token(Token = "0x600E1D6")]
    [Address(RVA = "0xC83DC0", Offset = "0xC827C0", VA = "0x180C83DC0")]
    [ConsoleCommand("spec_exit", "", null, "", new string[] { })]
    public static void SpecExit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1D6 token=0x600E1D6 RVA=0xC83DC0");
    }

    [Token(Token = "0x600E1D7")]
    [Address(RVA = "0xC83E70", Offset = "0xC82870", VA = "0x180C83E70")]
    [AsyncStateMachine(typeof(_003CPerfTest_003Ed__6))]
    [ConsoleCommand("perftest", "perftest", "", "", new string[] { })]
    public static Task PerfTest(int overall, int every, string label)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1D7 token=0x600E1D7 RVA=0xC83E70");
    }

    [Token(Token = "0x600E1D8")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ProductionCommands()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E1D8 token=0x600E1D8 RVA=0x6C2000");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Il2CppDummyDll;

namespace EFT.Console.Core;

[Token(Token = "0x2000018")]
public class ConsoleProcessor
{
    [Token(Token = "0x2000019")]
    public delegate IConsoleCommand AsyncCommandFactory(object[] arguments);

    [Token(Token = "0x200001A")]
    public delegate object ArgumentDeserializer(string argument);

    [Token(Token = "0x200001B")]
    public delegate string ArgumentSerializer(object argument);

    [Token(Token = "0x200001C")]
    [CompilerGenerated]
    private sealed class _003C_003CCalculateAutoCompleteVariants_003Eg__EnumerateChildren_007C0_5_003Ed
        : IEnumerable<CommandItemBase>,
            IEnumerable,
            IEnumerator<CommandItemBase>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x400003B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400003C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private CommandItemBase _003C_003E2__current;

        [Token(Token = "0x400003D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400003E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        private CommandItemGroup group;

        [Token(Token = "0x400003F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public CommandItemGroup _003C_003E3__group;

        [Token(Token = "0x4000040")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private List<CommandItemBase>.Enumerator _003C_003E7__wrap1;

        [Token(Token = "0x4000041")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private CommandItemBase _003Cchild_003E5__3;

        [Token(Token = "0x4000042")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private IEnumerator<CommandItemBase> _003C_003E7__wrap3;

        [Token(Token = "0x17000020")]
        private CommandItemBase System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EConsole_002ECore_002ECommandItemBase_003E_002ECurrent
        {
            [Token(Token = "0x600008E")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008E token=0x600008E RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000021")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6000090")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000090 token=0x6000090 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6000089")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003C_003CCalculateAutoCompleteVariants_003Eg__EnumerateChildren_007C0_5_003Ed(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000089 token=0x6000089 RVA=0x76B320");
        }

        [Token(Token = "0x600008A")]
        [Address(RVA = "0x262C5A0", Offset = "0x262AFA0", VA = "0x18262C5A0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008A token=0x600008A RVA=0x262C5A0");
        }

        [Token(Token = "0x600008B")]
        [Address(RVA = "0x262C760", Offset = "0x262B160", VA = "0x18262C760", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008B token=0x600008B RVA=0x262C760");
        }

        [Token(Token = "0x600008C")]
        [Address(RVA = "0x262CD70", Offset = "0x262B770", VA = "0x18262CD70")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008C token=0x600008C RVA=0x262CD70");
        }

        [Token(Token = "0x600008D")]
        [Address(RVA = "0x262CDC0", Offset = "0x262B7C0", VA = "0x18262CDC0")]
        private void _003C_003Em__Finally2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008D token=0x600008D RVA=0x262CDC0");
        }

        [Token(Token = "0x600008F")]
        [Address(RVA = "0x262CE20", Offset = "0x262B820", VA = "0x18262CE20", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600008F token=0x600008F RVA=0x262CE20");
        }

        [Token(Token = "0x6000091")]
        [Address(RVA = "0x262CE60", Offset = "0x262B860", VA = "0x18262CE60", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<CommandItemBase> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EConsole_002ECore_002ECommandItemBase_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000091 token=0x6000091 RVA=0x262CE60");
        }

        [Token(Token = "0x6000092")]
        [Address(RVA = "0x262CE60", Offset = "0x262B860", VA = "0x18262CE60", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000092 token=0x6000092 RVA=0x262CE60");
        }
    }

    [Serializable]
    [Token(Token = "0x200001D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec
    {
        [Token(Token = "0x4000043")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec _003C_003E9;

        [Token(Token = "0x4000044")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public static Func<CommandArgument, string> _003C_003E9__0_7;

        [Token(Token = "0x4000045")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public static Func<CommandArgument, string> _003C_003E9__0_8;

        [Token(Token = "0x4000046")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public static Func<CommandItemBase, string> _003C_003E9__0_13;

        [Token(Token = "0x4000047")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public static Func<(string context, CommandRegisterData reg), string> _003C_003E9__30_1;

        [Token(Token = "0x4000048")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public static Func<(string context, CommandRegisterData reg), CommandRegisterData> _003C_003E9__30_2;

        [Token(Token = "0x4000049")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        public static Func<Type, int, CommandArgument> _003C_003E9__44_0;

        [Token(Token = "0x400004A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        public static Comparison<CommandItemBase> _003C_003E9__46_1;

        [Token(Token = "0x6000093")]
        [Address(RVA = "0x262CF40", Offset = "0x262B940", VA = "0x18262CF40")]
        static _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000093 token=0x6000093 RVA=0x262CF40");
        }

        [Token(Token = "0x6000094")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000094 token=0x6000094 RVA=0x6C2000");
        }

        [Token(Token = "0x6000095")]
        [Address(RVA = "0xD16030", Offset = "0xD14A30", VA = "0x180D16030")]
        internal string _003CCalculateAutoCompleteVariants_003Eb__0_7(CommandArgument a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000095 token=0x6000095 RVA=0xD16030");
        }

        [Token(Token = "0x6000096")]
        [Address(RVA = "0x262CFE0", Offset = "0x262B9E0", VA = "0x18262CFE0")]
        internal string _003CCalculateAutoCompleteVariants_003Eb__0_8(CommandArgument a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000096 token=0x6000096 RVA=0x262CFE0");
        }

        [Token(Token = "0x6000097")]
        [Address(RVA = "0x262D080", Offset = "0x262BA80", VA = "0x18262D080")]
        internal string _003CCalculateAutoCompleteVariants_003Eb__0_13(CommandItemBase el)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000097 token=0x6000097 RVA=0x262D080");
        }

        [Token(Token = "0x6000098")]
        [Address(RVA = "0x12044A0", Offset = "0x1202EA0", VA = "0x1812044A0")]
        internal string _003CSchedule_003Eb__30_1((string context, CommandRegisterData reg) el)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000098 token=0x6000098 RVA=0x12044A0");
        }

        [Token(Token = "0x6000099")]
        [Address(RVA = "0x262D0A0", Offset = "0x262BAA0", VA = "0x18262D0A0")]
        internal CommandRegisterData _003CSchedule_003Eb__30_2((string context, CommandRegisterData reg) el)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000099 token=0x6000099 RVA=0x262D0A0");
        }

        [Token(Token = "0x600009A")]
        [Address(RVA = "0x262D0B0", Offset = "0x262BAB0", VA = "0x18262D0B0")]
        internal CommandArgument _003CRegisterAnonymousCommand_003Eb__44_0(Type a, int i)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600009A token=0x600009A RVA=0x262D0B0");
        }

        [Token(Token = "0x600009B")]
        [Address(RVA = "0x262D170", Offset = "0x262BB70", VA = "0x18262D170")]
        internal int _003CFindCommandGroup_003Eb__46_1(CommandItemBase a, CommandItemBase b)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600009B token=0x600009B RVA=0x262D170");
        }
    }

    [Serializable]
    [Token(Token = "0x200001E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__37<T>
        where T : IConsoleCommand
    {
        [Token(Token = "0x400004B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static readonly _003C_003Ec__37<T> _003C_003E9;

        [Token(Token = "0x400004C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public static Func<CommandFactory, int> _003C_003E9__37_1;

        [Token(Token = "0x600009C")]
        static _003C_003Ec__37()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600009C token=0x600009C RVA=unavailable");
        }

        [Token(Token = "0x600009D")]
        public _003C_003Ec__37()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600009D token=0x600009D RVA=unavailable");
        }

        [Token(Token = "0x600009E")]
        internal int _003CRegisterCommand_003Eb__37_1(CommandFactory a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600009E token=0x600009E RVA=unavailable");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x200001F")]
    [CompilerGenerated]
    private struct _003C_003Ec__DisplayClass0_0
    {
        [Token(Token = "0x400004D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ConsoleProcessor _003C_003E4__this;

        [Token(Token = "0x400004E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public HashSet<AutoCompleteItem> result;
    }

    [Token(Token = "0x2000020")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass0_1
    {
        [Token(Token = "0x400004F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SearchQuery query;

        [Token(Token = "0x600009F")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass0_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600009F token=0x600009F RVA=0x6C2000");
        }

        [Token(Token = "0x60000A0")]
        [Address(RVA = "0x262D2A0", Offset = "0x262BCA0", VA = "0x18262D2A0")]
        internal bool _003CCalculateAutoCompleteVariants_003Eb__9(CommandItemBase el)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A0 token=0x60000A0 RVA=0x262D2A0");
        }

        [Token(Token = "0x60000A1")]
        [Address(RVA = "0x262D3C0", Offset = "0x262BDC0", VA = "0x18262D3C0")]
        internal int _003CCalculateAutoCompleteVariants_003Eb__10(CommandItemBase el)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A1 token=0x60000A1 RVA=0x262D3C0");
        }
    }

    [Token(Token = "0x2000021")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass0_2
    {
        [Token(Token = "0x4000050")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public SearchQuery query;

        [Token(Token = "0x60000A2")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass0_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A2 token=0x60000A2 RVA=0x6C2000");
        }

        [Token(Token = "0x60000A3")]
        [Address(RVA = "0x262D4E0", Offset = "0x262BEE0", VA = "0x18262D4E0")]
        internal bool _003CCalculateAutoCompleteVariants_003Eb__11(CommandItemBase el)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A3 token=0x60000A3 RVA=0x262D4E0");
        }

        [Token(Token = "0x60000A4")]
        [Address(RVA = "0x262D5D0", Offset = "0x262BFD0", VA = "0x18262D5D0")]
        internal int _003CCalculateAutoCompleteVariants_003Eb__12(CommandItemBase el)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A4 token=0x60000A4 RVA=0x262D5D0");
        }
    }

    [Token(Token = "0x2000022")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass27_0
    {
        [Token(Token = "0x4000051")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public TaskCompletionSource<Exception> complete;

        [Token(Token = "0x60000A5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass27_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A5 token=0x60000A5 RVA=0x6C2000");
        }

        [Token(Token = "0x60000A6")]
        [Address(RVA = "0x262D660", Offset = "0x262C060", VA = "0x18262D660")]
        internal void _003CExecuteAsync_003Eg__OnComplete_007C0(Exception e)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A6 token=0x60000A6 RVA=0x262D660");
        }
    }

    [Token(Token = "0x2000023")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass28_0
    {
        [Token(Token = "0x4000052")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string uniqueKey;

        [Token(Token = "0x60000A7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass28_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A7 token=0x60000A7 RVA=0x6C2000");
        }

        [Token(Token = "0x60000A8")]
        [Address(RVA = "0x262D700", Offset = "0x262C100", VA = "0x18262D700")]
        internal string _003CTempContextSwitcher_003Eb__0(string ctx)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A8 token=0x60000A8 RVA=0x262D700");
        }
    }

    [Token(Token = "0x2000024")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass30_0
    {
        [Token(Token = "0x4000053")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ExecutionContext.CompleteCallback onCompleteEachCommand;

        [Token(Token = "0x60000A9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass30_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000A9 token=0x60000A9 RVA=0x6C2000");
        }

        [Token(Token = "0x60000AA")]
        [Address(RVA = "0x262D770", Offset = "0x262C170", VA = "0x18262D770")]
        internal CommandRegisterData _003CSchedule_003Eb__0(IConsoleCommand cmd)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AA token=0x60000AA RVA=0x262D770");
        }
    }

    [Token(Token = "0x2000025")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass34_0
    {
        [Token(Token = "0x4000054")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public CommandRegisterData reg;

        [Token(Token = "0x4000055")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ConsoleProcessor _003C_003E4__this;

        [Token(Token = "0x60000AB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass34_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AB token=0x60000AB RVA=0x6C2000");
        }

        [Token(Token = "0x60000AC")]
        [Address(RVA = "0x262D7A0", Offset = "0x262C1A0", VA = "0x18262D7A0")]
        internal string _003CMapSourceCommand_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AC token=0x60000AC RVA=0x262D7A0");
        }
    }

    [Token(Token = "0x2000026")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass34_1
    {
        [Token(Token = "0x4000056")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string context;

        [Token(Token = "0x4000057")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass34_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x60000AD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass34_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AD token=0x60000AD RVA=0x6C2000");
        }

        [Token(Token = "0x60000AE")]
        [Address(RVA = "0x262D7D0", Offset = "0x262C1D0", VA = "0x18262D7D0")]
        internal void _003CMapSourceCommand_003Eb__1(object[] args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AE token=0x60000AE RVA=0x262D7D0");
        }
    }

    [Token(Token = "0x2000027")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass37_0<T>
        where T : IConsoleCommand
    {
        [Token(Token = "0x4000058")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ConstructorInfo ci;

        [Token(Token = "0x60000AF")]
        public _003C_003Ec__DisplayClass37_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000AF token=0x60000AF RVA=unavailable");
        }

        [Token(Token = "0x60000B0")]
        internal IConsoleCommand _003CRegisterCommand_003Eb__2(object[] args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B0 token=0x60000B0 RVA=unavailable");
        }
    }

    [Token(Token = "0x2000028")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass38_0<T>
    {
        [Token(Token = "0x4000059")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public MethodInfo method;

        [Token(Token = "0x400005A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public ConsoleProcessor _003C_003E4__this;

        [Token(Token = "0x400005B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Func<object[], Task> _003C_003E9__3;

        [Token(Token = "0x400005C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action<object[]> _003C_003E9__5;

        [Token(Token = "0x60000B1")]
        public _003C_003Ec__DisplayClass38_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B1 token=0x60000B1 RVA=unavailable");
        }

        [Token(Token = "0x60000B2")]
        internal Task _003CRegisterCommandGroup_003Eb__3(object[] a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B2 token=0x60000B2 RVA=unavailable");
        }

        [Token(Token = "0x60000B3")]
        internal void _003CRegisterCommandGroup_003Eb__5(object[] a)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B3 token=0x60000B3 RVA=unavailable");
        }
    }

    [Token(Token = "0x2000029")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass38_1<T>
    {
        [Token(Token = "0x400005D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public string commandFullName;

        [Token(Token = "0x400005E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public _003C_003Ec__DisplayClass38_0<T> CS_0024_003C_003E8__locals1;

        [Token(Token = "0x60000B4")]
        public _003C_003Ec__DisplayClass38_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B4 token=0x60000B4 RVA=unavailable");
        }

        [Token(Token = "0x60000B5")]
        internal IConsoleCommand _003CRegisterCommandGroup_003Eb__0(object[] args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B5 token=0x60000B5 RVA=unavailable");
        }

        [Token(Token = "0x60000B6")]
        internal IConsoleCommand _003CRegisterCommandGroup_003Eb__1(object[] args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B6 token=0x60000B6 RVA=unavailable");
        }
    }

    [Token(Token = "0x200002A")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass38_2<T>
    {
        [Token(Token = "0x400005F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public object[] args;

        [Token(Token = "0x4000060")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public _003C_003Ec__DisplayClass38_1<T> CS_0024_003C_003E8__locals2;

        [Token(Token = "0x60000B7")]
        public _003C_003Ec__DisplayClass38_2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B7 token=0x60000B7 RVA=unavailable");
        }

        [Token(Token = "0x60000B8")]
        internal string _003CRegisterCommandGroup_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B8 token=0x60000B8 RVA=unavailable");
        }
    }

    [Token(Token = "0x200002B")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass38_3<T>
    {
        [Token(Token = "0x4000061")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public object[] args;

        [Token(Token = "0x4000062")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public _003C_003Ec__DisplayClass38_1<T> CS_0024_003C_003E8__locals3;

        [Token(Token = "0x60000B9")]
        public _003C_003Ec__DisplayClass38_3()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000B9 token=0x60000B9 RVA=unavailable");
        }

        [Token(Token = "0x60000BA")]
        internal string _003CRegisterCommandGroup_003Eb__4()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BA token=0x60000BA RVA=unavailable");
        }
    }

    [Token(Token = "0x200002C")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass39_0
    {
        [Token(Token = "0x4000063")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Action method;

        [Token(Token = "0x60000BB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass39_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BB token=0x60000BB RVA=0x6C2000");
        }

        [Token(Token = "0x60000BC")]
        [Address(RVA = "0x8F63A0", Offset = "0x8F4DA0", VA = "0x1808F63A0")]
        internal void _003CRegisterCommand_003Eb__0(object[] args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BC token=0x60000BC RVA=0x8F63A0");
        }
    }

    [Token(Token = "0x200002D")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass40_0<T1>
    {
        [Token(Token = "0x4000064")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action<T1> method;

        [Token(Token = "0x60000BD")]
        public _003C_003Ec__DisplayClass40_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BD token=0x60000BD RVA=unavailable");
        }

        [Token(Token = "0x60000BE")]
        internal void _003CRegisterCommand_003Eb__0(object[] args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BE token=0x60000BE RVA=unavailable");
        }
    }

    [Token(Token = "0x200002E")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass41_0<T1, T2>
    {
        [Token(Token = "0x4000065")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action<T1, T2> method;

        [Token(Token = "0x60000BF")]
        public _003C_003Ec__DisplayClass41_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000BF token=0x60000BF RVA=unavailable");
        }

        [Token(Token = "0x60000C0")]
        internal void _003CRegisterCommand_003Eb__0(object[] args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C0 token=0x60000C0 RVA=unavailable");
        }
    }

    [Token(Token = "0x200002F")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass42_0<T1, T2, T3>
    {
        [Token(Token = "0x4000066")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action<T1, T2, T3> method;

        [Token(Token = "0x60000C1")]
        public _003C_003Ec__DisplayClass42_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C1 token=0x60000C1 RVA=unavailable");
        }

        [Token(Token = "0x60000C2")]
        internal void _003CRegisterCommand_003Eb__0(object[] args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C2 token=0x60000C2 RVA=unavailable");
        }
    }

    [Token(Token = "0x2000030")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass43_0<T1, T2, T3, T4>
    {
        [Token(Token = "0x4000067")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public Action<T1, T2, T3, T4> method;

        [Token(Token = "0x60000C3")]
        public _003C_003Ec__DisplayClass43_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C3 token=0x60000C3 RVA=unavailable");
        }

        [Token(Token = "0x60000C4")]
        internal void _003CRegisterCommand_003Eb__0(object[] args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C4 token=0x60000C4 RVA=unavailable");
        }
    }

    [Token(Token = "0x2000031")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass44_0
    {
        [Token(Token = "0x4000068")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ConsoleProcessor _003C_003E4__this;

        [Token(Token = "0x4000069")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public string commandFullName;

        [Token(Token = "0x400006A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public Action<object[]> call;

        [Token(Token = "0x60000C5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass44_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C5 token=0x60000C5 RVA=0x6C2000");
        }

        [Token(Token = "0x60000C6")]
        [Address(RVA = "0x262D8F0", Offset = "0x262C2F0", VA = "0x18262D8F0")]
        internal IConsoleCommand _003CRegisterAnonymousCommand_003Eb__1(object[] args)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C6 token=0x60000C6 RVA=0x262D8F0");
        }
    }

    [Token(Token = "0x2000032")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass44_1
    {
        [Token(Token = "0x400006B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public object[] args;

        [Token(Token = "0x400006C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public _003C_003Ec__DisplayClass44_0 CS_0024_003C_003E8__locals1;

        [Token(Token = "0x60000C7")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass44_1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C7 token=0x60000C7 RVA=0x6C2000");
        }

        [Token(Token = "0x60000C8")]
        [Address(RVA = "0x262DA90", Offset = "0x262C490", VA = "0x18262DA90")]
        internal string _003CRegisterAnonymousCommand_003Eb__2()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C8 token=0x60000C8 RVA=0x262DA90");
        }
    }

    [Token(Token = "0x2000033")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass46_0
    {
        [Token(Token = "0x400006D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public string s;

        [Token(Token = "0x60000C9")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass46_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000C9 token=0x60000C9 RVA=0x6C2000");
        }

        [Token(Token = "0x60000CA")]
        [Address(RVA = "0x2624BE0", Offset = "0x26235E0", VA = "0x182624BE0")]
        internal bool _003CFindCommandGroup_003Eb__0(CommandItemGroup el)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CA token=0x60000CA RVA=0x2624BE0");
        }
    }

    [Token(Token = "0x2000034")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass47_0
    {
        [Token(Token = "0x400006E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public Type commandType;

        [Token(Token = "0x400006F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ConsoleProcessor _003C_003E4__this;

        [Token(Token = "0x4000070")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public CommandItemGroup group;

        [Token(Token = "0x4000071")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public CommandItemInfo command;

        [Token(Token = "0x60000CB")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass47_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CB token=0x60000CB RVA=0x6C2000");
        }

        [Token(Token = "0x60000CC")]
        [Address(RVA = "0x262DAD0", Offset = "0x262C4D0", VA = "0x18262DAD0")]
        internal void _003CAddCommand_003Eb__0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CC token=0x60000CC RVA=0x262DAD0");
        }
    }

    [Token(Token = "0x2000035")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass48_0
    {
        [Token(Token = "0x4000072")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        public ConsoleProcessor _003C_003E4__this;

        [Token(Token = "0x4000073")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        public ExecutionContext ec;

        [Token(Token = "0x60000CD")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass48_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CD token=0x60000CD RVA=0x6C2000");
        }

        [Token(Token = "0x60000CE")]
        [Address(RVA = "0x262DB90", Offset = "0x262C590", VA = "0x18262DB90")]
        internal void _003CCreateExecutionContext_003Eb__0(IConsoleCommand command)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CE token=0x60000CE RVA=0x262DB90");
        }

        [Token(Token = "0x60000CF")]
        [Address(RVA = "0x262DBD0", Offset = "0x262C5D0", VA = "0x18262DBD0")]
        internal void _003CCreateExecutionContext_003Eb__1(IConsoleCommand command)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000CF token=0x60000CF RVA=0x262DBD0");
        }

        [Token(Token = "0x60000D0")]
        [Address(RVA = "0x262DC10", Offset = "0x262C610", VA = "0x18262DC10")]
        internal void _003CCreateExecutionContext_003Eb__2(IConsoleCommand command)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D0 token=0x60000D0 RVA=0x262DC10");
        }

        [Token(Token = "0x60000D1")]
        [Address(RVA = "0x262DC50", Offset = "0x262C650", VA = "0x18262DC50")]
        internal void _003CCreateExecutionContext_003Eb__3(IConsoleCommand command, Exception err)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D1 token=0x60000D1 RVA=0x262DC50");
        }
    }

    [StructLayout(LayoutKind.Auto)]
    [Token(Token = "0x2000036")]
    [CompilerGenerated]
    private struct _003CExecuteAsync_003Ed__27 : IAsyncStateMachine
    {
        [Token(Token = "0x4000074")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public int _003C_003E1__state;

        [Token(Token = "0x4000075")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x8")]
        public AsyncTaskMethodBuilder _003C_003Et__builder;

        [Token(Token = "0x4000076")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
        public ConsoleProcessor _003C_003E4__this;

        [Token(Token = "0x4000077")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
        public IConsoleCommand command;

        [Token(Token = "0x4000078")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private TaskAwaiter<Exception> _003C_003Eu__1;

        [Token(Token = "0x60000D2")]
        [Address(RVA = "0x262DCA0", Offset = "0x262C6A0", VA = "0x18262DCA0", Slot = "4")]
        private void MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D2 token=0x60000D2 RVA=0x262DCA0");
        }

        [Token(Token = "0x60000D3")]
        [Address(RVA = "0x262E230", Offset = "0x262CC30", VA = "0x18262E230", Slot = "5")]
        [DebuggerHidden]
        private void SetStateMachine(IAsyncStateMachine stateMachine)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D3 token=0x60000D3 RVA=0x262E230");
        }
    }

    [Token(Token = "0x2000037")]
    [CompilerGenerated]
    private sealed class _003CMapSourceCommand_003Ed__34
        : IEnumerable<(string, CommandRegisterData)>,
            IEnumerable,
            IEnumerator<(string, CommandRegisterData)>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4000079")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x400007A")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
        private (string context, CommandRegisterData reg) _003C_003E2__current;

        [Token(Token = "0x400007B")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x400007C")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
        private CommandRegisterData[] data;

        [Token(Token = "0x400007D")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
        public CommandRegisterData[] _003C_003E3__data;

        [Token(Token = "0x400007E")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
        public ConsoleProcessor _003C_003E4__this;

        [Token(Token = "0x400007F")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x50")]
        private CommandRegisterData[] _003C_003E7__wrap1;

        [Token(Token = "0x4000080")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x58")]
        private int _003C_003E7__wrap2;

        [Token(Token = "0x17000022")]
        private (
            string,
            CommandRegisterData
        ) System_002ECollections_002EGeneric_002EIEnumerator_003CSystem_002EValueTuple_003CSystem_002EString_002CEFT_002EConsole_002ECore_002ECommandRegisterData_003E_003E_002ECurrent
        {
            [Token(Token = "0x60000D7")]
            [Address(RVA = "0x760320", Offset = "0x75ED20", VA = "0x180760320", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D7 token=0x60000D7 RVA=0x760320"); }
        }

        [Token(Token = "0x17000023")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x60000D9")]
            [Address(RVA = "0x262EA10", Offset = "0x262D410", VA = "0x18262EA10", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D9 token=0x60000D9 RVA=0x262EA10"); }
        }

        [Token(Token = "0x60000D4")]
        [Address(RVA = "0x803A60", Offset = "0x802460", VA = "0x180803A60")]
        [DebuggerHidden]
        public _003CMapSourceCommand_003Ed__34(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D4 token=0x60000D4 RVA=0x803A60");
        }

        [Token(Token = "0x60000D5")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D5 token=0x60000D5 RVA=0x6C2000");
        }

        [Token(Token = "0x60000D6")]
        [Address(RVA = "0x262E290", Offset = "0x262CC90", VA = "0x18262E290", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D6 token=0x60000D6 RVA=0x262E290");
        }

        [Token(Token = "0x60000D8")]
        [Address(RVA = "0x262E9D0", Offset = "0x262D3D0", VA = "0x18262E9D0", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000D8 token=0x60000D8 RVA=0x262E9D0");
        }

        [Token(Token = "0x60000DA")]
        [Address(RVA = "0x262EA70", Offset = "0x262D470", VA = "0x18262EA70", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<(
            string,
            CommandRegisterData
        )> System_002ECollections_002EGeneric_002EIEnumerable_003CSystem_002EValueTuple_003CSystem_002EString_002CEFT_002EConsole_002ECore_002ECommandRegisterData_003E_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000DA token=0x60000DA RVA=0x262EA70");
        }

        [Token(Token = "0x60000DB")]
        [Address(RVA = "0x262EA70", Offset = "0x262D470", VA = "0x18262EA70", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060000DB token=0x60000DB RVA=0x262EA70");
        }
    }

    [Token(Token = "0x4000032")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private Action<ExecutionContext, IConsoleCommand> m_OnSchedule;

    [Token(Token = "0x4000033")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private Action<ExecutionContext, IConsoleCommand> m_OnExecuteStart;

    [Token(Token = "0x4000034")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private Action<ExecutionContext, IConsoleCommand> m_OnExecuteSuccess;

    [Token(Token = "0x4000035")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private Action<ExecutionContext, IConsoleCommand, Exception> m_OnExecuteFailed;

    [Token(Token = "0x4000036")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly ConsoleSerializer Serializer__BackingField;

    [Token(Token = "0x4000037")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    private readonly CommandItemGroup _root;

    [Token(Token = "0x4000038")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    private readonly Dictionary<string, ExecutionContext> _executionContexts;

    [Token(Token = "0x4000039")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    private readonly Dictionary<Type, CommandItemInfo> _commands;

    [Token(Token = "0x400003A")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private static readonly Type TASK_TYPE;

    [Token(Token = "0x1700001E")]
    public ConsoleSerializer Serializer
    {
        [Token(Token = "0x6000057")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000057 token=0x6000057 RVA=0x78C440"); }
    }

    [Token(Token = "0x1700001F")]
    public IEnumerable<ExecutionContext> ExecutionContexts
    {
        [Token(Token = "0x6000058")]
        [Address(RVA = "0x2626D70", Offset = "0x2625770", VA = "0x182626D70")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000058 token=0x6000058 RVA=0x2626D70"); }
    }

    [Token(Token = "0x14000001")]
    public event Action<ExecutionContext, IConsoleCommand> OnSchedule
    {
        [Token(Token = "0x600004F")]
        [Address(RVA = "0x26264F0", Offset = "0x2624EF0", VA = "0x1826264F0")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004F token=0x600004F RVA=0x26264F0"); }
        [Token(Token = "0x6000050")]
        [Address(RVA = "0x2626600", Offset = "0x2625000", VA = "0x182626600")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000050 token=0x6000050 RVA=0x2626600"); }
    }

    [Token(Token = "0x14000002")]
    public event Action<ExecutionContext, IConsoleCommand> OnExecuteStart
    {
        [Token(Token = "0x6000051")]
        [Address(RVA = "0x2626710", Offset = "0x2625110", VA = "0x182626710")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000051 token=0x6000051 RVA=0x2626710"); }
        [Token(Token = "0x6000052")]
        [Address(RVA = "0x2626820", Offset = "0x2625220", VA = "0x182626820")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000052 token=0x6000052 RVA=0x2626820"); }
    }

    [Token(Token = "0x14000003")]
    public event Action<ExecutionContext, IConsoleCommand> OnExecuteSuccess
    {
        [Token(Token = "0x6000053")]
        [Address(RVA = "0x2626930", Offset = "0x2625330", VA = "0x182626930")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000053 token=0x6000053 RVA=0x2626930"); }
        [Token(Token = "0x6000054")]
        [Address(RVA = "0x2626A40", Offset = "0x2625440", VA = "0x182626A40")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000054 token=0x6000054 RVA=0x2626A40"); }
    }

    [Token(Token = "0x14000004")]
    public event Action<ExecutionContext, IConsoleCommand, Exception> OnExecuteFailed
    {
        [Token(Token = "0x6000055")]
        [Address(RVA = "0x2626B50", Offset = "0x2625550", VA = "0x182626B50")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000055 token=0x6000055 RVA=0x2626B50"); }
        [Token(Token = "0x6000056")]
        [Address(RVA = "0x2626C60", Offset = "0x2625660", VA = "0x182626C60")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000056 token=0x6000056 RVA=0x2626C60"); }
    }

    [Token(Token = "0x600004D")]
    [Address(RVA = "0x2625590", Offset = "0x2623F90", VA = "0x182625590")]
    public AutoCompleteItem[] CalculateAutoCompleteVariants(string input, int countLimit = 15)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004D token=0x600004D RVA=0x2625590");
    }

    [Token(Token = "0x600004E")]
    [Address(RVA = "0x2625B80", Offset = "0x2624580", VA = "0x182625B80")]
    private string GenerateFullCommandDoc(CommandItemBase command, CommandArgument[] factoryArgumentList)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600004E token=0x600004E RVA=0x2625B80");
    }

    [Token(Token = "0x6000059")]
    [Address(RVA = "0x2626E50", Offset = "0x2625850", VA = "0x182626E50")]
    public (IConsoleCommand, ConstructorFindResult)[] Parse(string command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000059 token=0x6000059 RVA=0x2626E50");
    }

    [Token(Token = "0x600005A")]
    [Address(RVA = "0x2627390", Offset = "0x2625D90", VA = "0x182627390")]
    public void Execute(IConsoleCommand command, [Optional] ExecutionContext.CompleteCallback onComplete)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005A token=0x600005A RVA=0x2627390");
    }

    [Token(Token = "0x600005B")]
    [Address(RVA = "0x26277C0", Offset = "0x26261C0", VA = "0x1826277C0")]
    [AsyncStateMachine(typeof(_003CExecuteAsync_003Ed__27))]
    public Task ExecuteAsync(IConsoleCommand command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005B token=0x600005B RVA=0x26277C0");
    }

    [Token(Token = "0x600005C")]
    [Address(RVA = "0x26279C0", Offset = "0x26263C0", VA = "0x1826279C0")]
    public Func<string, string> TempContextSwitcher()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005C token=0x600005C RVA=0x26279C0");
    }

    [Token(Token = "0x600005D")]
    [Address(RVA = "0x2627B30", Offset = "0x2626530", VA = "0x182627B30")]
    public void ExecuteImmediately(IEnumerable<IConsoleCommand> commands)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005D token=0x600005D RVA=0x2627B30");
    }

    [Token(Token = "0x600005E")]
    [Address(RVA = "0x2627CD0", Offset = "0x26266D0", VA = "0x182627CD0")]
    public void Schedule(
        ERegisterMode registerMode,
        IEnumerable<IConsoleCommand> commands,
        [Optional] ExecutionContext.CompleteCallback onCompleteEachCommand,
        [Optional] Func<string, string> contextSwitcher
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005E token=0x600005E RVA=0x2627CD0");
    }

    [Token(Token = "0x600005F")]
    [Address(RVA = "0x2628520", Offset = "0x2626F20", VA = "0x182628520")]
    public string PrintCommand(IConsoleCommand cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600005F token=0x600005F RVA=0x2628520");
    }

    [Token(Token = "0x6000060")]
    [Address(RVA = "0x2628750", Offset = "0x2627150", VA = "0x182628750")]
    public void RemoveExecutionContext(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000060 token=0x6000060 RVA=0x2628750");
    }

    [Token(Token = "0x6000061")]
    [Address(RVA = "0x2628840", Offset = "0x2627240", VA = "0x182628840")]
    private ConstructorFindResult[] ParseRaw(string command)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000061 token=0x6000061 RVA=0x2628840");
    }

    [Token(Token = "0x6000062")]
    [Address(RVA = "0x2628AC0", Offset = "0x26274C0", VA = "0x182628AC0")]
    [IteratorStateMachine(typeof(_003CMapSourceCommand_003Ed__34))]
    private IEnumerable<(string, CommandRegisterData)> MapSourceCommand(params CommandRegisterData[] data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000062 token=0x6000062 RVA=0x2628AC0");
    }

    [Token(Token = "0x6000063")]
    [Address(RVA = "0x2628BD0", Offset = "0x26275D0", VA = "0x182628BD0")]
    private CommandItemInfo FindCommandInfo(IConsoleCommand cmd)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000063 token=0x6000063 RVA=0x2628BD0");
    }

    [Token(Token = "0x6000064")]
    public Action RegisterCommand<T>()
        where T : IConsoleCommand
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000064 token=0x6000064 RVA=unavailable");
    }

    [Token(Token = "0x6000065")]
    public Action RegisterCommandGroup<T>()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000065 token=0x6000065 RVA=unavailable");
    }

    [Token(Token = "0x6000066")]
    [Address(RVA = "0x2628C60", Offset = "0x2627660", VA = "0x182628C60")]
    public Action RegisterCommand(string commandFullName, Action method, [Optional] string description)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000066 token=0x6000066 RVA=0x2628C60");
    }

    [Token(Token = "0x6000067")]
    public Action RegisterCommand<T1>(string commandFullName, Action<T1> method, [Optional] string description)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000067 token=0x6000067 RVA=unavailable");
    }

    [Token(Token = "0x6000068")]
    public Action RegisterCommand<T1, T2>(string commandFullName, Action<T1, T2> method)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000068 token=0x6000068 RVA=unavailable");
    }

    [Token(Token = "0x6000069")]
    public Action RegisterCommand<T1, T2, T3>(string commandFullName, Action<T1, T2, T3> method)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000069 token=0x6000069 RVA=unavailable");
    }

    [Token(Token = "0x600006A")]
    public Action RegisterCommand<T1, T2, T3, T4>(string commandFullName, Action<T1, T2, T3, T4> method)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006A token=0x600006A RVA=unavailable");
    }

    [Token(Token = "0x600006B")]
    [Address(RVA = "0x2628DF0", Offset = "0x26277F0", VA = "0x182628DF0")]
    private Action RegisterAnonymousCommand(
        string commandFullName,
        Type[] inputArguments,
        Action<object[]> call,
        [Optional] string description
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006B token=0x600006B RVA=0x2628DF0");
    }

    [Token(Token = "0x600006C")]
    [Address(RVA = "0x2629610", Offset = "0x2628010", VA = "0x182629610")]
    private CommandArgument[] ParseMethodArguments(ParameterInfo[] parameters)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006C token=0x600006C RVA=0x2629610");
    }

    [Token(Token = "0x600006D")]
    [Address(RVA = "0x2629740", Offset = "0x2628140", VA = "0x182629740")]
    private (CommandItemGroup, string) FindCommandGroup(string fullName)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006D token=0x600006D RVA=0x2629740");
    }

    [Token(Token = "0x600006E")]
    [Address(RVA = "0x2629C40", Offset = "0x2628640", VA = "0x182629C40")]
    private Action AddCommand(CommandItemGroup group, CommandItemInfo command, [Optional] Type commandType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006E token=0x600006E RVA=0x2629C40");
    }

    [Token(Token = "0x600006F")]
    [Address(RVA = "0x2629FC0", Offset = "0x26289C0", VA = "0x182629FC0")]
    private void CreateExecutionContext(string name)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006F token=0x600006F RVA=0x2629FC0");
    }

    [Token(Token = "0x6000070")]
    [Address(RVA = "0x262A790", Offset = "0x2629190", VA = "0x18262A790")]
    private string GenerateOriginalInput(string commandFullName, IEnumerable<object> args)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000070 token=0x6000070 RVA=0x262A790");
    }

    [Token(Token = "0x6000071")]
    [Address(RVA = "0x262A880", Offset = "0x2629280", VA = "0x18262A880")]
    public ConsoleProcessor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000071 token=0x6000071 RVA=0x262A880");
    }

    [Token(Token = "0x6000072")]
    [Address(RVA = "0x262AAF0", Offset = "0x26294F0", VA = "0x18262AAF0")]
    static ConsoleProcessor()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000072 token=0x6000072 RVA=0x262AAF0");
    }

    [Token(Token = "0x6000073")]
    [Address(RVA = "0x262ABF0", Offset = "0x26295F0", VA = "0x18262ABF0")]
    [CompilerGenerated]
    private void _003CCalculateAutoCompleteVariants_003Eg__AddResult_007C0_0(
        CommandItemBase anyItem,
        CommandFactory foundFactory,
        ref _003C_003Ec__DisplayClass0_0 P_2
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000073 token=0x6000073 RVA=0x262ABF0");
    }

    [Token(Token = "0x6000074")]
    [Address(RVA = "0x262B320", Offset = "0x2629D20", VA = "0x18262B320")]
    [CompilerGenerated]
    private int _003CCalculateAutoCompleteVariants_003Eg__ProcessGroup_007C0_1(
        CommandItemGroup cg,
        SearchQuery query,
        int limit,
        ref _003C_003Ec__DisplayClass0_0 P_3
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000074 token=0x6000074 RVA=0x262B320");
    }

    [Token(Token = "0x6000075")]
    [Address(RVA = "0x262B6D0", Offset = "0x262A0D0", VA = "0x18262B6D0")]
    [CompilerGenerated]
    private void _003CCalculateAutoCompleteVariants_003Eg__ProcessGlobalSearch_007C0_2(
        SearchQuery query,
        int limit,
        ref _003C_003Ec__DisplayClass0_0 P_2
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000075 token=0x6000075 RVA=0x262B6D0");
    }

    [Token(Token = "0x6000076")]
    [Address(RVA = "0x262BC90", Offset = "0x262A690", VA = "0x18262BC90")]
    [CompilerGenerated]
    internal static int _003CCalculateAutoCompleteVariants_003Eg__GetBestCommandScore_007C0_3(CommandItemBase item, SearchQuery query)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000076 token=0x6000076 RVA=0x262BC90");
    }

    [Token(Token = "0x6000077")]
    [Address(RVA = "0x262BDF0", Offset = "0x262A7F0", VA = "0x18262BDF0")]
    [CompilerGenerated]
    internal static int _003CCalculateAutoCompleteVariants_003Eg__GetBestNameScore_007C0_4(CommandItemBase item, SearchQuery query)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000077 token=0x6000077 RVA=0x262BDF0");
    }

    [Token(Token = "0x6000078")]
    [Address(RVA = "0x262BEB0", Offset = "0x262A8B0", VA = "0x18262BEB0")]
    [IteratorStateMachine(typeof(_003C_003CCalculateAutoCompleteVariants_003Eg__EnumerateChildren_007C0_5_003Ed))]
    [CompilerGenerated]
    internal static IEnumerable<CommandItemBase> _003CCalculateAutoCompleteVariants_003Eg__EnumerateChildren_007C0_5(CommandItemGroup group)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000078 token=0x6000078 RVA=0x262BEB0");
    }

    [Token(Token = "0x6000079")]
    [Address(RVA = "0x262BF60", Offset = "0x262A960", VA = "0x18262BF60")]
    [CompilerGenerated]
    internal static string _003CCalculateAutoCompleteVariants_003Eg__GetLastCommandInput_007C0_6(string rawInput)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000079 token=0x6000079 RVA=0x262BF60");
    }

    [Token(Token = "0x600007A")]
    [CompilerGenerated]
    private CommandFactory _003CRegisterCommand_003Eb__37_0<T>(ConstructorInfo ci)
        where T : IConsoleCommand
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007A token=0x600007A RVA=unavailable");
    }

    [Token(Token = "0x600007B")]
    [Address(RVA = "0x262C020", Offset = "0x262AA20", VA = "0x18262C020")]
    [CompilerGenerated]
    private CommandArgument _003CParseMethodArguments_003Eb__45_0(ParameterInfo pi)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007B token=0x600007B RVA=0x262C020");
    }

    [Token(Token = "0x600007C")]
    [Address(RVA = "0x262C2E0", Offset = "0x262ACE0", VA = "0x18262C2E0")]
    [CompilerGenerated]
    private string _003CGenerateOriginalInput_003Eb__49_0(object arg)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600007C token=0x600007C RVA=0x262C2E0");
    }
}

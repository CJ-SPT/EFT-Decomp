// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Console.Core;

[Token(Token = "0x200000E")]
public abstract class CommandItemBase
{
    [Token(Token = "0x200000F")]
    [CompilerGenerated]
    private sealed class _003CGetParents_003Ed__13
        : IEnumerable<CommandItemBase>,
            IEnumerable,
            IEnumerator<CommandItemBase>,
            IEnumerator,
            IDisposable
    {
        [Token(Token = "0x4000020")]
        [FieldOffset(Offset = "0x10")]
        private int _003C_003E1__state;

        [Token(Token = "0x4000021")]
        [FieldOffset(Offset = "0x18")]
        private CommandItemBase _003C_003E2__current;

        [Token(Token = "0x4000022")]
        [FieldOffset(Offset = "0x20")]
        private int _003C_003El__initialThreadId;

        [Token(Token = "0x4000023")]
        [FieldOffset(Offset = "0x24")]
        private bool includeSelf;

        [Token(Token = "0x4000024")]
        [FieldOffset(Offset = "0x25")]
        public bool _003C_003E3__includeSelf;

        [Token(Token = "0x4000025")]
        [FieldOffset(Offset = "0x28")]
        public CommandItemBase _003C_003E4__this;

        [Token(Token = "0x4000026")]
        [FieldOffset(Offset = "0x30")]
        private IEnumerator<CommandItemBase> _003C_003E7__wrap1;

        [Token(Token = "0x17000016")]
        private CommandItemBase System_002ECollections_002EGeneric_002EIEnumerator_003CEFT_002EConsole_002ECore_002ECommandItemBase_003E_002ECurrent
        {
            [Token(Token = "0x6000035")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "6")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000035 token=0x6000035 RVA=0x765DD0"); }
        }

        [Token(Token = "0x17000017")]
        private object System_002ECollections_002EIEnumerator_002ECurrent
        {
            [Token(Token = "0x6000037")]
            [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0", Slot = "9")]
            [DebuggerHidden]
            get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000037 token=0x6000037 RVA=0x765DD0"); }
        }

        [Token(Token = "0x6000031")]
        [Address(RVA = "0x76B320", Offset = "0x769D20", VA = "0x18076B320")]
        [DebuggerHidden]
        public _003CGetParents_003Ed__13(int _003C_003E1__state)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000031 token=0x6000031 RVA=0x76B320");
        }

        [Token(Token = "0x6000032")]
        [Address(RVA = "0x2623FC0", Offset = "0x26229C0", VA = "0x182623FC0", Slot = "7")]
        [DebuggerHidden]
        private void System_002EIDisposable_002EDispose()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000032 token=0x6000032 RVA=0x2623FC0");
        }

        [Token(Token = "0x6000033")]
        [Address(RVA = "0x2624090", Offset = "0x2622A90", VA = "0x182624090", Slot = "8")]
        private bool MoveNext()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000033 token=0x6000033 RVA=0x2624090");
        }

        [Token(Token = "0x6000034")]
        [Address(RVA = "0x26243B0", Offset = "0x2622DB0", VA = "0x1826243B0")]
        private void _003C_003Em__Finally1()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000034 token=0x6000034 RVA=0x26243B0");
        }

        [Token(Token = "0x6000036")]
        [Address(RVA = "0x2624410", Offset = "0x2622E10", VA = "0x182624410", Slot = "10")]
        [DebuggerHidden]
        private void System_002ECollections_002EIEnumerator_002EReset()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000036 token=0x6000036 RVA=0x2624410");
        }

        [Token(Token = "0x6000038")]
        [Address(RVA = "0x2624450", Offset = "0x2622E50", VA = "0x182624450", Slot = "4")]
        [DebuggerHidden]
        private IEnumerator<CommandItemBase> System_002ECollections_002EGeneric_002EIEnumerable_003CEFT_002EConsole_002ECore_002ECommandItemBase_003E_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000038 token=0x6000038 RVA=0x2624450");
        }

        [Token(Token = "0x6000039")]
        [Address(RVA = "0x2624450", Offset = "0x2622E50", VA = "0x182624450", Slot = "5")]
        [DebuggerHidden]
        private IEnumerator System_002ECollections_002EIEnumerable_002EGetEnumerator()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000039 token=0x6000039 RVA=0x2624450");
        }
    }

    [Token(Token = "0x400001D")]
    [FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly string[] Names__BackingField;

    [Token(Token = "0x400001E")]
    [FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x400001F")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly CommandItemBase Parent__BackingField;

    [Token(Token = "0x17000012")]
    public string[] Names
    {
        [Token(Token = "0x6000027")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000027 token=0x6000027 RVA=0x747140"); }
    }

    [Token(Token = "0x17000013")]
    public string Description
    {
        [Token(Token = "0x6000028")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000028 token=0x6000028 RVA=0x765DD0"); }
    }

    [Token(Token = "0x17000014")]
    public CommandItemBase Parent
    {
        [Token(Token = "0x6000029")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000029 token=0x6000029 RVA=0x710A10"); }
    }

    [Token(Token = "0x17000015")]
    public string BaseName
    {
        [Token(Token = "0x600002A")]
        [Address(RVA = "0x26238A0", Offset = "0x26222A0", VA = "0x1826238A0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002A token=0x600002A RVA=0x26238A0"); }
    }

    [Token(Token = "0x600002B")]
    [Address(RVA = "0x26238D0", Offset = "0x26222D0", VA = "0x1826238D0")]
    protected CommandItemBase(CommandItemBase parent, string[] names, string description)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002B token=0x600002B RVA=0x26238D0");
    }

    [Token(Token = "0x600002C")]
    public abstract ConstructorFindResult FindConstructor(IEnumerable<string> arguments);

    [Token(Token = "0x600002D")]
    [Address(RVA = "0x26239D0", Offset = "0x26223D0", VA = "0x1826239D0")]
    [IteratorStateMachine(typeof(_003CGetParents_003Ed__13))]
    public IEnumerable<CommandItemBase> GetParents(bool includeSelf)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002D token=0x600002D RVA=0x26239D0");
    }

    [Token(Token = "0x600002E")]
    [Address(RVA = "0x2623A90", Offset = "0x2622490", VA = "0x182623A90")]
    public string GetFullName()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002E token=0x600002E RVA=0x2623A90");
    }

    [Token(Token = "0x600002F")]
    [Address(RVA = "0x2623E00", Offset = "0x2622800", VA = "0x182623E00")]
    public string GetAliasesNames()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600002F token=0x600002F RVA=0x2623E00");
    }

    [Token(Token = "0x6000030")]
    [Address(RVA = "0x2623EA0", Offset = "0x26228A0", VA = "0x182623EA0")]
    public bool ContainsNameVariant(string variant)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000030 token=0x6000030 RVA=0x2623EA0");
    }
}

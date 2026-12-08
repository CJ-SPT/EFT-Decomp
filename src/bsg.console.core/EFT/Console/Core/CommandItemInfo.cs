// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;

namespace EFT.Console.Core;

[Token(Token = "0x2000012")]
public class CommandItemInfo : CommandItemBase
{
    [Token(Token = "0x2000013")]
    [CompilerGenerated]
    private sealed class _003C_003Ec__DisplayClass10_0
    {
        [Token(Token = "0x400002C")]
        [FieldOffset(Offset = "0x10")]
        public string[] argumentList;

        [Token(Token = "0x6000043")]
        [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
        public _003C_003Ec__DisplayClass10_0()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000043 token=0x6000043 RVA=0x6C2000");
        }

        [Token(Token = "0x6000044")]
        [Address(RVA = "0x2625240", Offset = "0x2623C40", VA = "0x182625240")]
        internal bool _003CFindConstructor_003Eb__0(CommandFactory el)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000044 token=0x6000044 RVA=0x2625240");
        }
    }

    [Token(Token = "0x4000029")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly CommandFactory[] Constructors__BackingField;

    [Token(Token = "0x400002A")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly string ExecutionContext__BackingField;

    [Token(Token = "0x400002B")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private readonly string AwaitExecutionContext__BackingField;

    [Token(Token = "0x17000018")]
    public CommandFactory[] Constructors
    {
        [Token(Token = "0x600003E")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003E token=0x600003E RVA=0x7246A0"); }
    }

    [Token(Token = "0x17000019")]
    public string ExecutionContext
    {
        [Token(Token = "0x600003F")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600003F token=0x600003F RVA=0x78C440"); }
    }

    [Token(Token = "0x1700001A")]
    public string AwaitExecutionContext
    {
        [Token(Token = "0x6000040")]
        [Address(RVA = "0x72C150", Offset = "0x72AB50", VA = "0x18072C150")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000040 token=0x6000040 RVA=0x72C150"); }
    }

    [Token(Token = "0x6000041")]
    [Address(RVA = "0x2624C10", Offset = "0x2623610", VA = "0x182624C10")]
    public CommandItemInfo(
        CommandItemBase parent,
        string[] names,
        string description,
        string executionContext,
        string awaitExecutionContext,
        CommandFactory[] constructors
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000041 token=0x6000041 RVA=0x2624C10");
    }

    [Token(Token = "0x6000042")]
    [Address(RVA = "0x2624D40", Offset = "0x2623740", VA = "0x182624D40", Slot = "4")]
    public override ConstructorFindResult FindConstructor(IEnumerable<string> arguments)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000042 token=0x6000042 RVA=0x2624D40");
    }
}

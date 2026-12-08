// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace EFT.Console.Core;

[Token(Token = "0x2000009")]
[MeansImplicitUse]
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method)]
public sealed class ConsoleCommandAttribute : Attribute
{
    [Token(Token = "0x400000D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    [CompilerGenerated]
    private readonly string Name__BackingField;

    [Token(Token = "0x400000E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    [CompilerGenerated]
    private readonly string Description__BackingField;

    [Token(Token = "0x400000F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private readonly string AwaitExecutionContext__BackingField;

    [Token(Token = "0x4000010")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private readonly string ExecutionContext__BackingField;

    [Token(Token = "0x4000011")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private readonly string[] Aliases__BackingField;

    [Token(Token = "0x17000005")]
    public string Name
    {
        [Token(Token = "0x6000012")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000012 token=0x6000012 RVA=0x747140"); }
    }

    [Token(Token = "0x17000006")]
    public string Description
    {
        [Token(Token = "0x6000013")]
        [Address(RVA = "0x765DD0", Offset = "0x7647D0", VA = "0x180765DD0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000013 token=0x6000013 RVA=0x765DD0"); }
    }

    [Token(Token = "0x17000007")]
    public string AwaitExecutionContext
    {
        [Token(Token = "0x6000014")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000014 token=0x6000014 RVA=0x710A10"); }
    }

    [Token(Token = "0x17000008")]
    public string ExecutionContext
    {
        [Token(Token = "0x6000015")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000015 token=0x6000015 RVA=0x7246A0"); }
    }

    [Token(Token = "0x17000009")]
    public string[] Aliases
    {
        [Token(Token = "0x6000016")]
        [Address(RVA = "0x78C440", Offset = "0x78AE40", VA = "0x18078C440")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000016 token=0x6000016 RVA=0x78C440"); }
    }

    [Token(Token = "0x6000017")]
    [Address(RVA = "0x26234C0", Offset = "0x2621EC0", VA = "0x1826234C0")]
    public ConsoleCommandAttribute(
        string name,
        [Optional] [DefaultParameterValue("")] string executionContext,
        [Optional] string awaitExecutionContext,
        string description = "",
        params string[] aliases
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=0x26234C0");
    }
}

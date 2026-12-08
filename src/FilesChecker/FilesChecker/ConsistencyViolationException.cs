// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

namespace FilesChecker;

[Token(Token = "0x200000D")]
public sealed class ConsistencyViolationException : Exception
{
    [Token(Token = "0x400002D")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x90")]
    [CompilerGenerated]
    private readonly EViolation Violation__BackingField;

    [Token(Token = "0x400002E")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x98")]
    [CompilerGenerated]
    private readonly string Cause__BackingField;

    [Token(Token = "0x400002F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA0")]
    [CompilerGenerated]
    private readonly FileConsistencyMetadata FileConsistencyMetadata__BackingField;

    [Token(Token = "0x4000030")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xA8")]
    [CompilerGenerated]
    private readonly long? CurrentSize__BackingField;

    [Token(Token = "0x4000031")]
    [Il2CppDummyDll.FieldOffset(Offset = "0xB8")]
    [CompilerGenerated]
    private readonly int? CurrentChecksum__BackingField;

    [Token(Token = "0x17000003")]
    public EViolation Violation
    {
        [Token(Token = "0x6000023")]
        [Address(RVA = "0x85C030", Offset = "0x85AA30", VA = "0x18085C030")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000023 token=0x6000023 RVA=0x85C030"); }
    }

    [Token(Token = "0x17000004")]
    public string Cause
    {
        [Token(Token = "0x6000024")]
        [Address(RVA = "0x702D40", Offset = "0x701740", VA = "0x180702D40")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000024 token=0x6000024 RVA=0x702D40"); }
    }

    [Token(Token = "0x17000005")]
    public FileConsistencyMetadata FileConsistencyMetadata
    {
        [Token(Token = "0x6000025")]
        [Address(RVA = "0x702D50", Offset = "0x701750", VA = "0x180702D50")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000025 token=0x6000025 RVA=0x702D50"); }
    }

    [Token(Token = "0x17000006")]
    public long? CurrentSize
    {
        [Token(Token = "0x6000026")]
        [Address(RVA = "0x2879620", Offset = "0x2878020", VA = "0x182879620")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000026 token=0x6000026 RVA=0x2879620"); }
    }

    [Token(Token = "0x17000007")]
    public int? CurrentChecksum
    {
        [Token(Token = "0x6000027")]
        [Address(RVA = "0x722C30", Offset = "0x721630", VA = "0x180722C30")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000027 token=0x6000027 RVA=0x722C30"); }
    }

    [Token(Token = "0x6000028")]
    [Address(RVA = "0x2879630", Offset = "0x2878030", VA = "0x182879630")]
    public ConsistencyViolationException(
        EViolation violation,
        string message,
        FileConsistencyMetadata fileConsistencyMetadata,
        [Optional] long? currentSize,
        [Optional] int? currentChecksum
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000028 token=0x6000028 RVA=0x2879630");
    }
}

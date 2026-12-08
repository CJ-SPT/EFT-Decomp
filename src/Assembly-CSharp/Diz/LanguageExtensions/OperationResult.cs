// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace Diz.LanguageExtensions;

[Token(Token = "0x20013D3")]
public readonly struct OperationResult : IOption
{
    [Token(Token = "0x40078E8")]
    [FieldOffset(Offset = "0x0")]
    public readonly IOperationResult Value;

    [Token(Token = "0x40078E9")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private readonly Error Error__BackingField;

    [Token(Token = "0x170012E1")]
    [CanBeNull]
    public Error Error
    {
        [Token(Token = "0x600807E")]
        [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600807E token=0x600807E RVA=0x911A20"); }
    }

    [Token(Token = "0x170012E2")]
    public bool Succeeded
    {
        [Token(Token = "0x600807F")]
        [Address(RVA = "0x232D070", Offset = "0x232BA70", VA = "0x18232D070", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600807F token=0x600807F RVA=0x232D070"); }
    }

    [Token(Token = "0x170012E3")]
    public bool Failed
    {
        [Token(Token = "0x6008080")]
        [Address(RVA = "0x232D080", Offset = "0x232BA80", VA = "0x18232D080", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008080 token=0x6008080 RVA=0x232D080"); }
    }

    [Token(Token = "0x6008081")]
    [Address(RVA = "0x232D090", Offset = "0x232BA90", VA = "0x18232D090")]
    public OperationResult(IOperationResult value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008081 token=0x6008081 RVA=0x232D090");
    }

    [Token(Token = "0x6008082")]
    [Address(RVA = "0x232D140", Offset = "0x232BB40", VA = "0x18232D140")]
    public OperationResult(Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008082 token=0x6008082 RVA=0x232D140");
    }

    [Token(Token = "0x6008083")]
    [Address(RVA = "0x232D1F0", Offset = "0x232BBF0", VA = "0x18232D1F0")]
    public static implicit operator OperationResult(Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008083 token=0x6008083 RVA=0x232D1F0");
    }
}

[Token(Token = "0x20013D4")]
public readonly struct OperationResult<TValue> : IOption
    where TValue : IOperationResult
{
    [Token(Token = "0x40078EA")]
    [FieldOffset(Offset = "0x0")]
    public readonly TValue Value;

    [Token(Token = "0x40078EB")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly Error Error__BackingField;

    [Token(Token = "0x170012E4")]
    [CanBeNull]
    public Error Error
    {
        [Token(Token = "0x6008084")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008084 token=0x6008084 RVA=unavailable"); }
    }

    [Token(Token = "0x170012E5")]
    public bool Succeeded
    {
        [Token(Token = "0x6008085")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008085 token=0x6008085 RVA=unavailable"); }
    }

    [Token(Token = "0x170012E6")]
    public bool Failed
    {
        [Token(Token = "0x6008086")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008086 token=0x6008086 RVA=unavailable"); }
    }

    [Token(Token = "0x6008087")]
    public OperationResult(TValue value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008087 token=0x6008087 RVA=unavailable");
    }

    [Token(Token = "0x6008088")]
    public OperationResult(Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008088 token=0x6008088 RVA=unavailable");
    }

    [Token(Token = "0x6008089")]
    public static implicit operator OperationResult<TValue>(Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008089 token=0x6008089 RVA=unavailable");
    }

    [Token(Token = "0x600808A")]
    public static implicit operator OperationResult<TValue>(TValue value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600808A token=0x600808A RVA=unavailable");
    }

    [Token(Token = "0x600808B")]
    public static implicit operator OperationResult(OperationResult<TValue> value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600808B token=0x600808B RVA=unavailable");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic.Operations;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace Diz.LanguageExtensions;

[Token(Token = "0x20013D1")]
public readonly struct OperationCreationResult : IOption
{
    [Token(Token = "0x40078E4")]
    [FieldOffset(Offset = "0x0")]
    public readonly AbstractOperation Value;

    [Token(Token = "0x40078E5")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private readonly Error Error__BackingField;

    [Token(Token = "0x170012DB")]
    [CanBeNull]
    public Error Error
    {
        [Token(Token = "0x600806F")]
        [Address(RVA = "0x911A20", Offset = "0x910420", VA = "0x180911A20", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600806F token=0x600806F RVA=0x911A20"); }
    }

    [Token(Token = "0x170012DC")]
    public bool Succeeded
    {
        [Token(Token = "0x6008070")]
        [Address(RVA = "0x232D070", Offset = "0x232BA70", VA = "0x18232D070", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008070 token=0x6008070 RVA=0x232D070"); }
    }

    [Token(Token = "0x170012DD")]
    public bool Failed
    {
        [Token(Token = "0x6008071")]
        [Address(RVA = "0x232D080", Offset = "0x232BA80", VA = "0x18232D080", Slot = "6")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008071 token=0x6008071 RVA=0x232D080"); }
    }

    [Token(Token = "0x6008072")]
    [Address(RVA = "0x232D090", Offset = "0x232BA90", VA = "0x18232D090")]
    public OperationCreationResult(AbstractOperation value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008072 token=0x6008072 RVA=0x232D090");
    }

    [Token(Token = "0x6008073")]
    [Address(RVA = "0x232D140", Offset = "0x232BB40", VA = "0x18232D140")]
    public OperationCreationResult(Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008073 token=0x6008073 RVA=0x232D140");
    }

    [Token(Token = "0x6008074")]
    [Address(RVA = "0x116A310", Offset = "0x1168D10", VA = "0x18116A310")]
    public static implicit operator OperationCreationResult(AbstractOperation value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008074 token=0x6008074 RVA=0x116A310");
    }

    [Token(Token = "0x6008075")]
    [Address(RVA = "0x232D1F0", Offset = "0x232BBF0", VA = "0x18232D1F0")]
    public static implicit operator OperationCreationResult(Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008075 token=0x6008075 RVA=0x232D1F0");
    }
}

[Token(Token = "0x20013D2")]
public readonly struct OperationCreationResult<TValue> : IOption
    where TValue : AbstractOperation
{
    [Token(Token = "0x40078E6")]
    [FieldOffset(Offset = "0x0")]
    public readonly AbstractOperation Value;

    [Token(Token = "0x40078E7")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly Error Error__BackingField;

    [Token(Token = "0x170012DE")]
    [CanBeNull]
    public Error Error
    {
        [Token(Token = "0x6008076")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008076 token=0x6008076 RVA=unavailable"); }
    }

    [Token(Token = "0x170012DF")]
    public bool Succeeded
    {
        [Token(Token = "0x6008077")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008077 token=0x6008077 RVA=unavailable"); }
    }

    [Token(Token = "0x170012E0")]
    public bool Failed
    {
        [Token(Token = "0x6008078")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008078 token=0x6008078 RVA=unavailable"); }
    }

    [Token(Token = "0x6008079")]
    private OperationCreationResult(AbstractOperation value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008079 token=0x6008079 RVA=unavailable");
    }

    [Token(Token = "0x600807A")]
    private OperationCreationResult(Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600807A token=0x600807A RVA=unavailable");
    }

    [Token(Token = "0x600807B")]
    public static implicit operator OperationCreationResult<TValue>(AbstractOperation value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600807B token=0x600807B RVA=unavailable");
    }

    [Token(Token = "0x600807C")]
    public static implicit operator OperationCreationResult(OperationCreationResult<TValue> value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600807C token=0x600807C RVA=unavailable");
    }

    [Token(Token = "0x600807D")]
    public static implicit operator OperationCreationResult<TValue>(Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600807D token=0x600807D RVA=unavailable");
    }
}

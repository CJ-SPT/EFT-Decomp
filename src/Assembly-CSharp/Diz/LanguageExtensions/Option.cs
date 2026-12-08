// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using JetBrains.Annotations;

namespace Diz.LanguageExtensions;

[Token(Token = "0x20013D5")]
public readonly struct Option : IOption
{
    [Token(Token = "0x40078EC")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly Error Error__BackingField;

    [Token(Token = "0x40078ED")]
    [FieldOffset(Offset = "0x8")]
    [CompilerGenerated]
    private readonly bool Failed__BackingField;

    [Token(Token = "0x170012E7")]
    [CanBeNull]
    public Error Error
    {
        [Token(Token = "0x600808C")]
        [Address(RVA = "0x9B4CF0", Offset = "0x9B36F0", VA = "0x1809B4CF0", Slot = "4")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600808C token=0x600808C RVA=0x9B4CF0"); }
    }

    [Token(Token = "0x170012E8")]
    public bool Succeeded
    {
        [Token(Token = "0x600808D")]
        [Address(RVA = "0x232D210", Offset = "0x232BC10", VA = "0x18232D210", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600808D token=0x600808D RVA=0x232D210"); }
    }

    [Token(Token = "0x170012E9")]
    public bool Failed
    {
        [Token(Token = "0x600808E")]
        [Address(RVA = "0x1044D00", Offset = "0x1043700", VA = "0x181044D00", Slot = "6")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600808E token=0x600808E RVA=0x1044D00"); }
    }

    [Token(Token = "0x600808F")]
    [Address(RVA = "0x232D220", Offset = "0x232BC20", VA = "0x18232D220")]
    public Option(Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600808F token=0x600808F RVA=0x232D220");
    }

    [Token(Token = "0x6008090")]
    [Address(RVA = "0x232D280", Offset = "0x232BC80", VA = "0x18232D280")]
    public static implicit operator Option(Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008090 token=0x6008090 RVA=0x232D280");
    }
}

[Token(Token = "0x20013D6")]
public readonly struct Option<TOk> : IOption
{
    [Token(Token = "0x40078EE")]
    [FieldOffset(Offset = "0x0")]
    public readonly TOk Value;

    [Token(Token = "0x40078EF")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private readonly Error Error__BackingField;

    [Token(Token = "0x170012EA")]
    [CanBeNull]
    public Error Error
    {
        [Token(Token = "0x6008091")]
        [CompilerGenerated]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008091 token=0x6008091 RVA=unavailable"); }
    }

    [Token(Token = "0x170012EB")]
    public bool Succeeded
    {
        [Token(Token = "0x6008092")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008092 token=0x6008092 RVA=unavailable"); }
    }

    [Token(Token = "0x170012EC")]
    public bool Failed
    {
        [Token(Token = "0x6008093")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008093 token=0x6008093 RVA=unavailable"); }
    }

    [Token(Token = "0x6008094")]
    public Option(TOk value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008094 token=0x6008094 RVA=unavailable");
    }

    [Token(Token = "0x6008095")]
    public Option(Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008095 token=0x6008095 RVA=unavailable");
    }

    [Token(Token = "0x6008096")]
    public static implicit operator Option<TOk>(Error error)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008096 token=0x6008096 RVA=unavailable");
    }

    [Token(Token = "0x6008097")]
    public static implicit operator Option<TOk>(TOk value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008097 token=0x6008097 RVA=unavailable");
    }

    [Token(Token = "0x6008098")]
    public Option<TOut> Cast<TOut>(Func<TOk, TOut> selector)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008098 token=0x6008098 RVA=unavailable");
    }
}

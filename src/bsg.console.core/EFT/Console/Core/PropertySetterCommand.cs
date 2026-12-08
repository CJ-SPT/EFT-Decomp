// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

namespace EFT.Console.Core;

[Token(Token = "0x2000045")]
public abstract class PropertySetterCommand<T> : SyncCommand
{
    [Token(Token = "0x40000B5")]
    [FieldOffset(Offset = "0x0")]
    private readonly T _data;

    [Token(Token = "0x40000B6")]
    [FieldOffset(Offset = "0x0")]
    private readonly bool _hasData;

    [Token(Token = "0x17000029")]
    public override object[] ArgumentsValue
    {
        [Token(Token = "0x6000121")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000121 token=0x6000121 RVA=unavailable"); }
    }

    [Token(Token = "0x600011D")]
    protected abstract void Set(T v);

    [Token(Token = "0x600011E")]
    protected abstract T Get();

    [Token(Token = "0x600011F")]
    public PropertySetterCommand()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600011F token=0x600011F RVA=unavailable");
    }

    [Token(Token = "0x6000120")]
    public PropertySetterCommand(T data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000120 token=0x6000120 RVA=unavailable");
    }

    [Token(Token = "0x6000122")]
    public override void Execute()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000122 token=0x6000122 RVA=unavailable");
    }

    [Token(Token = "0x6000123")]
    protected virtual string DisplayValue(T data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000123 token=0x6000123 RVA=unavailable");
    }
}

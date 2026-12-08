// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Diz.Binding;
using Il2CppDummyDll;

namespace Bsg.GameSettings;

[Token(Token = "0x2000013")]
public sealed class Accessor<T> : IAccessor<T>, IBindable<T>
{
    [Token(Token = "0x4000024")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly GameSetting<T> _gameSetting;

    [Token(Token = "0x4000025")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    private readonly Func<T, Task<T>> _setter;

    [Token(Token = "0x1700000C")]
    private T Diz_002EBinding_002EIBindable_003CT_003E_002EValue
    {
        [Token(Token = "0x600006D")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006D token=0x600006D RVA=unavailable"); }
    }

    [Token(Token = "0x6000069")]
    public Accessor(GameSetting<T> gameSetting, [Optional] Func<T, Task<T>> setter)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000069 token=0x6000069 RVA=unavailable");
    }

    [Token(Token = "0x600006A")]
    private Action Diz_002EBinding_002EIBindable_003CT_003E_002EBind(Action<T> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006A token=0x600006A RVA=unavailable");
    }

    [Token(Token = "0x600006B")]
    private Action Diz_002EBinding_002EIBindable_003CT_003E_002ESubscribe(Action<T> handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006B token=0x600006B RVA=unavailable");
    }

    [Token(Token = "0x600006C")]
    private Action Diz_002EBinding_002EIBindable_003CT_003E_002EBindWithoutValue(ICheckChanges handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006C token=0x600006C RVA=unavailable");
    }

    [Token(Token = "0x600006E")]
    private Task<T> Bsg_002EGameSettings_002EIAccessor_003CT_003E_002ESet(T t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006E token=0x600006E RVA=unavailable");
    }

    [Token(Token = "0x600006F")]
    private Task<T> Set(T t)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600006F token=0x600006F RVA=unavailable");
    }
}

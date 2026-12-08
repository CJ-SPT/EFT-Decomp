// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Comfort.Communication.Core;
using Il2CppDummyDll;

namespace Comfort.Communication;

[Token(Token = "0x2000074")]
public sealed class CommunicatorFactory
{
    [Token(Token = "0x2000075")]
    [CompilerGenerated]
    private sealed class _E042<_E000>
        where _E000 : class
    {
        [Token(Token = "0x4000116")]
        [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
        public InterfaceFactory<_E000> _E000;

        [Token(Token = "0x6000250")]
        public _E042()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000250 token=0x6000250 RVA=unavailable");
        }

        [Token(Token = "0x6000251")]
        internal object _E000(Delegate[] _E000)
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000251 token=0x6000251 RVA=unavailable");
        }
    }

    [Token(Token = "0x4000115")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private readonly _E072 _E000;

    [Token(Token = "0x17000040")]
    public ITypesRegistry TypesRegistry
    {
        [Token(Token = "0x6000243")]
        [Address(RVA = "0x278C710", Offset = "0x278B110", VA = "0x18278C710")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000243 token=0x6000243 RVA=0x278C710"); }
    }

    [Token(Token = "0x1400000B")]
    public event Action<string> OnError
    {
        [Token(Token = "0x600024E")]
        [Address(RVA = "0x278C970", Offset = "0x278B370", VA = "0x18278C970")]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600024E token=0x600024E RVA=0x278C970"); }
        [Token(Token = "0x600024F")]
        [Address(RVA = "0x278C9D0", Offset = "0x278B3D0", VA = "0x18278C9D0")]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600024F token=0x600024F RVA=0x278C9D0"); }
    }

    [Token(Token = "0x6000244")]
    public static CommunicatorFactory Create<T>([Optional] Action<string> errorCallback)
        where T : RemoteProcedureAttribute
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000244 token=0x6000244 RVA=unavailable");
    }

    [Token(Token = "0x6000245")]
    public static CommunicatorFactory Create<T0, T1>([Optional] Action<string> errorCallback)
        where T0 : RemoteProcedureAttribute
        where T1 : RemoteProcedureAttribute
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000245 token=0x6000245 RVA=unavailable");
    }

    [Token(Token = "0x6000246")]
    public static CommunicatorFactory Create<T0, T1, T2>([Optional] Action<string> errorCallback)
        where T0 : RemoteProcedureAttribute
        where T1 : RemoteProcedureAttribute
        where T2 : RemoteProcedureAttribute
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000246 token=0x6000246 RVA=unavailable");
    }

    [Token(Token = "0x6000247")]
    [Address(RVA = "0x278C760", Offset = "0x278B160", VA = "0x18278C760")]
    public static CommunicatorFactory Create(params Type[] types)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000247 token=0x6000247 RVA=0x278C760");
    }

    [Token(Token = "0x6000248")]
    [Address(RVA = "0x278C780", Offset = "0x278B180", VA = "0x18278C780")]
    public static CommunicatorFactory Create(ITypesRegistry registry, [Optional] Action<string> errorCallback)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000248 token=0x6000248 RVA=0x278C780");
    }

    [Token(Token = "0x6000249")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    private CommunicatorFactory(_E072 _E000)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000249 token=0x6000249 RVA=0x700780");
    }

    [Token(Token = "0x600024A")]
    [Address(RVA = "0x278C890", Offset = "0x278B290", VA = "0x18278C890")]
    public ICommunicator CreateCommunicator([Optional] Action<string> errorHandler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600024A token=0x600024A RVA=0x278C890");
    }

    [Token(Token = "0x600024B")]
    [Address(RVA = "0x278C900", Offset = "0x278B300", VA = "0x18278C900")]
    public void RegisterProxyFactory(Type type, ProxyFactory factory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600024B token=0x600024B RVA=0x278C900");
    }

    [Token(Token = "0x600024C")]
    public void RegisterProxyFactory<T>(ProxyFactory factory)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600024C token=0x600024C RVA=unavailable");
    }

    [Token(Token = "0x600024D")]
    public void RegisterProxyFactory<T>(InterfaceFactory<T> interfaceFactory)
        where T : class
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600024D token=0x600024D RVA=unavailable");
    }
}

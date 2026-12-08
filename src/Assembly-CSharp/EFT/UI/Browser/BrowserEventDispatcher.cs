// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using Newtonsoft.Json.Linq;

namespace EFT.UI.Browser;

[Token(Token = "0x2003F62")]
public sealed class BrowserEventDispatcher<TEnum>
    where TEnum : struct, Enum
{
    [Token(Token = "0x40148AE")]
    [FieldOffset(Offset = "0x0")]
    [CompilerGenerated]
    private Action<TEnum, JObject> m_EventReceived;

    [Token(Token = "0x140004E5")]
    public event Action<TEnum, JObject> EventReceived
    {
        [Token(Token = "0x60182C3")]
        [CompilerGenerated]
        add { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182C3 token=0x60182C3 RVA=unavailable"); }
        [Token(Token = "0x60182C4")]
        [CompilerGenerated]
        remove { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182C4 token=0x60182C4 RVA=unavailable"); }
    }

    [Token(Token = "0x60182C5")]
    public bool Dispatch(string json)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182C5 token=0x60182C5 RVA=unavailable");
    }

    [Token(Token = "0x60182C6")]
    public BrowserEventDispatcher()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060182C6 token=0x60182C6 RVA=unavailable");
    }
}

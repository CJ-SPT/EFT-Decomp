// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;

[Token(Token = "0x2000100")]
public struct AICoreActionResult<T, W>
    where W : CoreActionResultParams
{
    [Token(Token = "0x400065F")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public T Action;

    [Token(Token = "0x4000660")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public string Reason;

    [Token(Token = "0x4000661")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x0")]
    public W Data;

    [Token(Token = "0x600066A")]
    public AICoreActionResult(T action, string reason, [Optional] W paramsData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600066A token=0x600066A RVA=unavailable");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;

[Token(Token = "0x2000009")]
public abstract class SelfInitializedSingleton<T>
    where T : class, new()
{
    [Token(Token = "0x400001F")]
    [FieldOffset(Offset = "0x0")]
    private static T _instance;

    [Token(Token = "0x17000003")]
    public static T Instance
    {
        [Token(Token = "0x6000017")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000017 token=0x6000017 RVA=unavailable"); }
    }

    [Token(Token = "0x6000018")]
    protected SelfInitializedSingleton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000018 token=0x6000018 RVA=unavailable");
    }
}

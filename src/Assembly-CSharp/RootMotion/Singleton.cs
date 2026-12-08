// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion;

[Token(Token = "0x20014B8")]
public abstract class Singleton<T> : MonoBehaviour
    where T : Singleton<T>
{
    [Token(Token = "0x4007DD2")]
    [FieldOffset(Offset = "0x0")]
    private static T sInstance;

    [Token(Token = "0x170013AB")]
    public static T instance
    {
        [Token(Token = "0x600857F")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600857F token=0x600857F RVA=unavailable"); }
    }

    [Token(Token = "0x6008580")]
    protected virtual void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008580 token=0x6008580 RVA=unavailable");
    }

    [Token(Token = "0x6008581")]
    protected Singleton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008581 token=0x6008581 RVA=unavailable");
    }
}

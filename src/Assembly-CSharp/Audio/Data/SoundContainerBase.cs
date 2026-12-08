// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.Data;

[Token(Token = "0x20011F8")]
public abstract class SoundContainerBase<T, TN> : ScriptableObject
    where T : struct, Enum
    where TN : class
{
    [Token(Token = "0x6007602")]
    public abstract bool TryGetContent(T soundType, out TN content);

    [Token(Token = "0x6007603")]
    protected SoundContainerBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007603 token=0x6007603 RVA=unavailable");
    }
}

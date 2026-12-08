// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.Data;

[Token(Token = "0x20011F7")]
public abstract class SoundBankContainerBase<T> : ScriptableObject
    where T : struct, Enum
{
    [Token(Token = "0x6007600")]
    public abstract bool TryGetBank(T soundType, out SoundBankWithSettings bank);

    [Token(Token = "0x6007601")]
    protected SoundBankContainerBase()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06007601 token=0x6007601 RVA=unavailable");
    }
}

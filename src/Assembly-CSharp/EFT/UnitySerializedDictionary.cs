// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001D5E")]
public abstract class UnitySerializedDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
{
    [Token(Token = "0x400AC07")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    [HideInInspector]
    private List<TKey> _keyData;

    [Token(Token = "0x400AC08")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    [HideInInspector]
    private List<TValue> _valueData;

    [Token(Token = "0x600C135")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C135 token=0x600C135 RVA=unavailable");
    }

    [Token(Token = "0x600C136")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnBeforeSerialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C136 token=0x600C136 RVA=unavailable");
    }

    [Token(Token = "0x600C137")]
    protected UnitySerializedDictionary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600C137 token=0x600C137 RVA=unavailable");
    }
}

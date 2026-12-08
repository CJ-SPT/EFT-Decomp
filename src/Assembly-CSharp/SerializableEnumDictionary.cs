// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000A1B")]
public abstract class SerializableEnumDictionary<TEnum, T> : Dictionary<TEnum, T>, ISerializationCallbackReceiver
    where TEnum : struct, Enum
{
    [Token(Token = "0x4003C6F")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    [HideInInspector]
    private List<string> _keys;

    [Token(Token = "0x4003C70")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    [HideInInspector]
    private List<T> _values;

    [Token(Token = "0x6004823")]
    protected SerializableEnumDictionary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004823 token=0x6004823 RVA=unavailable");
    }

    [Token(Token = "0x6004824")]
    [CanBeNull]
    public T GetValueOrDefault(TEnum key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004824 token=0x6004824 RVA=unavailable");
    }

    [Token(Token = "0x6004825")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004825 token=0x6004825 RVA=unavailable");
    }

    [Token(Token = "0x6004826")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnBeforeSerialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06004826 token=0x6004826 RVA=unavailable");
    }
}

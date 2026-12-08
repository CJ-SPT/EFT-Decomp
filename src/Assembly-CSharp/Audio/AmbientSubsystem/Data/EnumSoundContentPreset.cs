// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem.Data;

[Token(Token = "0x200129F")]
public abstract class EnumSoundContentPreset<TEnum, TObj> : ScriptableObject
    where TEnum : struct, Enum
{
    [Serializable]
    [Token(Token = "0x20012A0")]
    private class Content : SerializableEnumDictionary<TEnum, TObj>
    {
        [Token(Token = "0x60079B3")]
        public Content()
        {
            throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079B3 token=0x60079B3 RVA=unavailable");
        }
    }

    [Token(Token = "0x4007137")]
    [FieldOffset(Offset = "0x0")]
    [SerializeField]
    private Content _content;

    [Token(Token = "0x60079B1")]
    public bool TryGetContent(TEnum key, out TObj content)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079B1 token=0x60079B1 RVA=unavailable");
    }

    [Token(Token = "0x60079B2")]
    protected EnumSoundContentPreset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079B2 token=0x60079B2 RVA=unavailable");
    }
}

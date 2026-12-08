// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Serializable]
[Token(Token = "0x2002659")]
public sealed class RelatedSounds : ISerializationCallbackReceiver
{
    [Token(Token = "0x400D6FE")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    [HideInInspector]
    private List<EAreaActivityType> _dataKeys;

    [Token(Token = "0x400D6FF")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    [HideInInspector]
    private List<AudioClip> _data;

    [NonSerialized]
    [Token(Token = "0x400D700")]
    [FieldOffset(Offset = "0x20")]
    public Dictionary<EAreaActivityType, AudioClip> Data;

    [Token(Token = "0x400D701")]
    [FieldOffset(Offset = "0x28")]
    public AudioSequence WorkingSequence;

    [NonSerialized]
    [Token(Token = "0x400D702")]
    [FieldOffset(Offset = "0x30")]
    public Dictionary<EAreaActivityType, AudioClip> FallbackSounds;

    [Token(Token = "0x600F06E")]
    [Address(RVA = "0xDBAAD0", Offset = "0xDB94D0", VA = "0x180DBAAD0")]
    public List<AudioClip> GetSounds(params EAreaActivityType[] soundTypes)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F06E token=0x600F06E RVA=0xDBAAD0");
    }

    [Token(Token = "0x600F06F")]
    [Address(RVA = "0xDBABF0", Offset = "0xDB95F0", VA = "0x180DBABF0")]
    public AudioClip GetSound(EAreaActivityType soundType)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F06F token=0x600F06F RVA=0xDBABF0");
    }

    [Token(Token = "0x600F070")]
    [Address(RVA = "0xDBACB0", Offset = "0xDB96B0", VA = "0x180DBACB0", Slot = "5")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F070 token=0x600F070 RVA=0xDBACB0");
    }

    [Token(Token = "0x600F071")]
    [Address(RVA = "0xDBAF00", Offset = "0xDB9900", VA = "0x180DBAF00", Slot = "4")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnBeforeSerialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F071 token=0x600F071 RVA=0xDBAF00");
    }

    [Token(Token = "0x600F072")]
    [Address(RVA = "0xDBB220", Offset = "0xDB9C20", VA = "0x180DBB220")]
    public RelatedSounds()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F072 token=0x600F072 RVA=0xDBB220");
    }
}

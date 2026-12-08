// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout;

[Token(Token = "0x2002647")]
public sealed class AreaPanelSettings : ScriptableObject, ISerializationCallbackReceiver
{
    [Token(Token = "0x400D6DD")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    [HideInInspector]
    private List<EAreaStatus> _statuses;

    [Token(Token = "0x400D6DE")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    [HideInInspector]
    private List<Sprite> _sprites;

    [NonSerialized]
    [Token(Token = "0x400D6DF")]
    [FieldOffset(Offset = "0x28")]
    public readonly Dictionary<EAreaStatus, Sprite> StatusAreaMap;

    [Token(Token = "0x170022B0")]
    public Sprite this[EAreaStatus status]
    {
        [Token(Token = "0x600F028")]
        [Address(RVA = "0xDB8DB0", Offset = "0xDB77B0", VA = "0x180DB8DB0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F028 token=0x600F028 RVA=0xDB8DB0"); }
    }

    [Token(Token = "0x600F029")]
    [Address(RVA = "0xDB8E10", Offset = "0xDB7810", VA = "0x180DB8E10", Slot = "5")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F029 token=0x600F029 RVA=0xDB8E10");
    }

    [Token(Token = "0x600F02A")]
    [Address(RVA = "0xDB8FD0", Offset = "0xDB79D0", VA = "0x180DB8FD0", Slot = "4")]
    private void UnityEngine_002EISerializationCallbackReceiver_002EOnBeforeSerialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F02A token=0x600F02A RVA=0xDB8FD0");
    }

    [Token(Token = "0x600F02B")]
    [Address(RVA = "0xDB9290", Offset = "0xDB7C90", VA = "0x180DB9290")]
    public AreaPanelSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F02B token=0x600F02B RVA=0xDB9290");
    }
}

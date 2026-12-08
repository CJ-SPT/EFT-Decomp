// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

namespace Diz.Skinning;

[Token(Token = "0x20013CA")]
public class Skeleton : MonoBehaviour, ISerializationCallbackReceiver
{
    [Token(Token = "0x40078DA")]
    [FieldOffset(Offset = "0x20")]
    public Dictionary<string, Transform> Bones;

    [Token(Token = "0x40078DB")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private List<string> _keys;

    [Token(Token = "0x40078DC")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private List<Transform> _values;

    [Token(Token = "0x600805B")]
    [Address(RVA = "0x232C3C0", Offset = "0x232ADC0", VA = "0x18232C3C0", Slot = "4")]
    public void OnBeforeSerialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600805B token=0x600805B RVA=0x232C3C0");
    }

    [Token(Token = "0x600805C")]
    [Address(RVA = "0x232C6E0", Offset = "0x232B0E0", VA = "0x18232C6E0", Slot = "5")]
    public void OnAfterDeserialize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600805C token=0x600805C RVA=0x232C6E0");
    }

    [Token(Token = "0x600805D")]
    [Address(RVA = "0x232C860", Offset = "0x232B260", VA = "0x18232C860")]
    public Skeleton()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600805D token=0x600805D RVA=0x232C860");
    }
}

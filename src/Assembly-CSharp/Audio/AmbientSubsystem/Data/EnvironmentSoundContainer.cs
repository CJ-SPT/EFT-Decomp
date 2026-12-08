// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace Audio.AmbientSubsystem.Data;

[Serializable]
[Token(Token = "0x20012A6")]
public class EnvironmentSoundContainer
{
    [Token(Token = "0x400714A")]
    [FieldOffset(Offset = "0x10")]
    [SerializeField]
    private AudioClip _indoorClip;

    [Token(Token = "0x400714B")]
    [FieldOffset(Offset = "0x18")]
    [SerializeField]
    private AudioClip _outdoorClip;

    [Token(Token = "0x60079B9")]
    [Address(RVA = "0x225DB30", Offset = "0x225C530", VA = "0x18225DB30")]
    public AudioClip GetClip(EnvironmentType environment)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079B9 token=0x60079B9 RVA=0x225DB30");
    }

    [Token(Token = "0x60079BA")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public EnvironmentSoundContainer()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060079BA token=0x60079BA RVA=0x6C2000");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Reflection;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000B96")]
[Obfuscation(Exclude = true)]
public class AutoDoorSound : MonoBehaviour
{
    [Token(Token = "0x4004599")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private AudioClip _openClip;

    [Token(Token = "0x400459A")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private AudioClip _closeClip;

    [Token(Token = "0x400459B")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    [Range(0f, 1f)]
    private float _volume;

    [Token(Token = "0x400459C")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private int _rolloff;

    [Token(Token = "0x600524E")]
    [Address(RVA = "0x1EA5720", Offset = "0x1EA4120", VA = "0x181EA5720")]
    [Obfuscation(Exclude = true)]
    private void OnStartOpen()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600524E token=0x600524E RVA=0x1EA5720");
    }

    [Token(Token = "0x600524F")]
    [Address(RVA = "0x1EA5800", Offset = "0x1EA4200", VA = "0x181EA5800")]
    [Obfuscation(Exclude = true)]
    private void OnStartClose()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600524F token=0x600524F RVA=0x1EA5800");
    }

    [Token(Token = "0x6005250")]
    [Address(RVA = "0x1EA58E0", Offset = "0x1EA42E0", VA = "0x181EA58E0")]
    private void PlaySound(AudioClip clip)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005250 token=0x6005250 RVA=0x1EA58E0");
    }

    [Token(Token = "0x6005251")]
    [Address(RVA = "0x1EA5B00", Offset = "0x1EA4500", VA = "0x181EA5B00")]
    public AutoDoorSound()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06005251 token=0x6005251 RVA=0x1EA5B00");
    }
}

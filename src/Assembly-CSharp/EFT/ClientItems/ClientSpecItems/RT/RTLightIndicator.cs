// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.ClientItems.ClientSpecItems.RT;

[Token(Token = "0x200230A")]
public class RTLightIndicator
{
    [Token(Token = "0x400C8D0")]
    [FieldOffset(Offset = "0x10")]
    private Light _greenLight;

    [Token(Token = "0x400C8D1")]
    [FieldOffset(Offset = "0x18")]
    private Light _yellowLight;

    [Token(Token = "0x400C8D2")]
    [FieldOffset(Offset = "0x20")]
    private Light _redLight;

    [Token(Token = "0x400C8D3")]
    [FieldOffset(Offset = "0x28")]
    private RadioTransmitterStatus _cachedStatus;

    [Token(Token = "0x600E02F")]
    [Address(RVA = "0x8E6B80", Offset = "0x8E5580", VA = "0x1808E6B80")]
    public RTLightIndicator(Light greenLight, Light yellowLight, Light redLight)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E02F token=0x600E02F RVA=0x8E6B80");
    }

    [Token(Token = "0x600E030")]
    [Address(RVA = "0xC685E0", Offset = "0xC66FE0", VA = "0x180C685E0")]
    public void SetLightSignal(RadioTransmitterStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E030 token=0x600E030 RVA=0xC685E0");
    }

    [Token(Token = "0x600E031")]
    [Address(RVA = "0xC68670", Offset = "0xC67070", VA = "0x180C68670")]
    public void StopProcessingLightSignal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E031 token=0x600E031 RVA=0xC68670");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.ClientItems.ClientSpecItems.RT;

[Token(Token = "0x200230B")]
public class RTProcessor
{
    [Token(Token = "0x400C8D4")]
    [FieldOffset(Offset = "0x10")]
    private RadioTransmitterStatus _status;

    [Token(Token = "0x400C8D5")]
    [FieldOffset(Offset = "0x18")]
    private Transform _itemTransform;

    [Token(Token = "0x400C8D6")]
    [FieldOffset(Offset = "0x20")]
    private RadioTransmitterHandler _radioTransmitterHandler;

    [Token(Token = "0x400C8D7")]
    [FieldOffset(Offset = "0x28")]
    private readonly RTLightIndicator _lightIndicator;

    [Token(Token = "0x400C8D8")]
    [FieldOffset(Offset = "0x30")]
    private readonly RTSoundIndicator _soundIndicator;

    [Token(Token = "0x600E032")]
    [Address(RVA = "0xC686C0", Offset = "0xC670C0", VA = "0x180C686C0")]
    public RTProcessor(
        RadioTransmitterView rtView,
        Transform itemTransform,
        RadioTransmitterHandler radioTransmitterHandler,
        Light greenLight,
        Light yellowLight,
        Light redLight,
        AudioClip greenSoundSignal,
        AudioClip yellowSoundSignal,
        AudioClip redSoundSignal
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E032 token=0x600E032 RVA=0xC686C0");
    }

    [Token(Token = "0x600E033")]
    [Address(RVA = "0xC68A90", Offset = "0xC67490", VA = "0x180C68A90")]
    public void SetHandler(RadioTransmitterHandler handler)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E033 token=0x600E033 RVA=0xC68A90");
    }

    [Token(Token = "0x600E034")]
    [Address(RVA = "0xC68C00", Offset = "0xC67600", VA = "0x180C68C00")]
    public void ForceSetStatus(RadioTransmitterStatus status)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E034 token=0x600E034 RVA=0xC68C00");
    }

    [Token(Token = "0x600E035")]
    [Address(RVA = "0xC68C10", Offset = "0xC67610", VA = "0x180C68C10")]
    private void SetCurrentState()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E035 token=0x600E035 RVA=0xC68C10");
    }

    [Token(Token = "0x600E036")]
    [Address(RVA = "0xC68C00", Offset = "0xC67600", VA = "0x180C68C00")]
    private void UpdateStatus(RadioTransmitterStatus newStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E036 token=0x600E036 RVA=0xC68C00");
    }

    [Token(Token = "0x600E037")]
    [Address(RVA = "0xC68CC0", Offset = "0xC676C0", VA = "0x180C68CC0")]
    public void ClearData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E037 token=0x600E037 RVA=0xC68CC0");
    }

    [Token(Token = "0x600E038")]
    [Address(RVA = "0xC68E60", Offset = "0xC67860", VA = "0x180C68E60")]
    public void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E038 token=0x600E038 RVA=0xC68E60");
    }

    [Token(Token = "0x600E039")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E039 token=0x600E039 RVA=0x6C2000");
    }

    [Token(Token = "0x600E03A")]
    [Address(RVA = "0xC68E70", Offset = "0xC67870", VA = "0x180C68E70")]
    public void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E03A token=0x600E03A RVA=0xC68E70");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.ClientItems.ClientSpecItems.RT;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.ClientItems.ClientSpecItems;

[Token(Token = "0x2002309")]
public class RadioTransmitterView : MonoBehaviour
{
    [Token(Token = "0x400C8C8")]
    [FieldOffset(Offset = "0x20")]
    [Header("Light signals")]
    [SerializeField]
    private Light _greenLight;

    [Token(Token = "0x400C8C9")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Light _yellowLight;

    [Token(Token = "0x400C8CA")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private Light _redLight;

    [Token(Token = "0x400C8CB")]
    [FieldOffset(Offset = "0x38")]
    [Header("Sound signals")]
    [SerializeField]
    private AudioClip _greenSoundSignal;

    [Token(Token = "0x400C8CC")]
    [FieldOffset(Offset = "0x40")]
    [SerializeField]
    private AudioClip _yellowSoundSignal;

    [Token(Token = "0x400C8CD")]
    [FieldOffset(Offset = "0x48")]
    [SerializeField]
    private AudioClip _redSoundSignal;

    [Token(Token = "0x400C8CE")]
    [FieldOffset(Offset = "0x50")]
    private Player _player;

    [Token(Token = "0x400C8CF")]
    [FieldOffset(Offset = "0x58")]
    private RTProcessor _processor;

    [Token(Token = "0x600E025")]
    [Address(RVA = "0xC67AD0", Offset = "0xC664D0", VA = "0x180C67AD0")]
    public void Initialiaze(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E025 token=0x600E025 RVA=0xC67AD0");
    }

    [Token(Token = "0x600E026")]
    [Address(RVA = "0xC680C0", Offset = "0xC66AC0", VA = "0x180C680C0")]
    public void InitializeOnlyView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E026 token=0x600E026 RVA=0xC680C0");
    }

    [Token(Token = "0x600E027")]
    [Address(RVA = "0xC68200", Offset = "0xC66C00", VA = "0x180C68200")]
    public void UpdateStatus(RadioTransmitterStatus transmitterStatus)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E027 token=0x600E027 RVA=0xC68200");
    }

    [Token(Token = "0x600E028")]
    [Address(RVA = "0xC68220", Offset = "0xC66C20", VA = "0x180C68220")]
    public void Disable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E028 token=0x600E028 RVA=0xC68220");
    }

    [Token(Token = "0x600E029")]
    [Address(RVA = "0xC68420", Offset = "0xC66E20", VA = "0x180C68420")]
    private void OnPlayerDeadOrUnspawn(Player player)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E029 token=0x600E029 RVA=0xC68420");
    }

    [Token(Token = "0x600E02A")]
    [Address(RVA = "0xC68430", Offset = "0xC66E30", VA = "0x180C68430")]
    private void SetActiveLightComponents(bool value)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E02A token=0x600E02A RVA=0xC68430");
    }

    [Token(Token = "0x600E02B")]
    [Address(RVA = "0xC68490", Offset = "0xC66E90", VA = "0x180C68490")]
    private void OnEnable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E02B token=0x600E02B RVA=0xC68490");
    }

    [Token(Token = "0x600E02C")]
    [Address(RVA = "0xC68500", Offset = "0xC66F00", VA = "0x180C68500")]
    private void OnDisable()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E02C token=0x600E02C RVA=0xC68500");
    }

    [Token(Token = "0x600E02D")]
    [Address(RVA = "0xC68510", Offset = "0xC66F10", VA = "0x180C68510")]
    private void OnDestroy()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E02D token=0x600E02D RVA=0xC68510");
    }

    [Token(Token = "0x600E02E")]
    [Address(RVA = "0x6C3700", Offset = "0x6C2100", VA = "0x1806C3700")]
    public RadioTransmitterView()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600E02E token=0x600E02E RVA=0x6C3700");
    }
}

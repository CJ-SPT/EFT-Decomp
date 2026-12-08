// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using DG.Tweening;
using EFT.UI;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Hideout.ShootingRange;

[Token(Token = "0x2002733")]
public class Turnstile : InteractiveShootingRange
{
    [Token(Token = "0x400DB38")]
    [FieldOffset(Offset = "0x60")]
    [Range(0f, 1f)]
    [SerializeField]
    private float _duration;

    [Token(Token = "0x400DB39")]
    [FieldOffset(Offset = "0x64")]
    [SerializeField]
    private bool _opened;

    [Token(Token = "0x400DB3A")]
    [FieldOffset(Offset = "0x68")]
    private Quaternion _openRotation;

    [Token(Token = "0x400DB3B")]
    [FieldOffset(Offset = "0x78")]
    private Quaternion _closeRotation;

    [Token(Token = "0x400DB3C")]
    [FieldOffset(Offset = "0x88")]
    private float _defaultAngle;

    [Token(Token = "0x400DB3D")]
    [FieldOffset(Offset = "0x90")]
    private Tween _currentTween;

    [Token(Token = "0x600F4B8")]
    [Address(RVA = "0xE0A760", Offset = "0xE09160", VA = "0x180E0A760", Slot = "22")]
    public override AvailableInteractionState InteractionStates(HideoutPlayerOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4B8 token=0x600F4B8 RVA=0xE0A760");
    }

    [Token(Token = "0x600F4B9")]
    [Address(RVA = "0xE0AAE0", Offset = "0xE094E0", VA = "0x180E0AAE0")]
    private void Awake()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4B9 token=0x600F4B9 RVA=0xE0AAE0");
    }

    [Token(Token = "0x600F4BA")]
    [Address(RVA = "0xE0AB80", Offset = "0xE09580", VA = "0x180E0AB80")]
    public void Open()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4BA token=0x600F4BA RVA=0xE0AB80");
    }

    [Token(Token = "0x600F4BB")]
    [Address(RVA = "0xE0AE70", Offset = "0xE09870", VA = "0x180E0AE70")]
    public void Close()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4BB token=0x600F4BB RVA=0xE0AE70");
    }

    [Token(Token = "0x600F4BC")]
    [Address(RVA = "0xE0B160", Offset = "0xE09B60", VA = "0x180E0B160")]
    private float GetDuration(Quaternion leftRotation, Quaternion rightRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4BC token=0x600F4BC RVA=0xE0B160");
    }

    [Token(Token = "0x600F4BD")]
    [Address(RVA = "0xE0B210", Offset = "0xE09C10", VA = "0x180E0B210")]
    public Turnstile()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600F4BD token=0x600F4BD RVA=0xE0B210");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using EFT.Vehicle;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001BAD")]
public sealed class BtrSideRotator : ICustomRotator
{
    [Token(Token = "0x400A0E1")]
    private const float SPEED = 6f;

    [Token(Token = "0x400A0E2")]
    private const float TIME_TO_APPLY = 1f;

    [Token(Token = "0x400A0E3")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private BTRSide _btrSide;

    [Token(Token = "0x400A0E4")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private bool _useGoOutPoints;

    [Token(Token = "0x400A0E5")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x1C")]
    private Quaternion _lastRotation;

    [Token(Token = "0x400A0E6")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x2C")]
    private float _timeToApply;

    [Token(Token = "0x17001B21")]
    public bool IsValid
    {
        [Token(Token = "0x600B545")]
        [Address(RVA = "0x871270", Offset = "0x86FC70", VA = "0x180871270", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B545 token=0x600B545 RVA=0x871270"); }
    }

    [Token(Token = "0x600B544")]
    [Address(RVA = "0x871090", Offset = "0x86FA90", VA = "0x180871090")]
    public void Init(BTRSide btrSide, EPlayerBtrState btrState, [Optional] Quaternion? intermediateRotation, [Optional] float? timeToApply)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B544 token=0x600B544 RVA=0x871090");
    }

    [Token(Token = "0x600B546")]
    [Address(RVA = "0x871340", Offset = "0x86FD40", VA = "0x180871340")]
    private Quaternion RotationInternal()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B546 token=0x600B546 RVA=0x871340");
    }

    [Token(Token = "0x600B547")]
    [Address(RVA = "0x871470", Offset = "0x86FE70", VA = "0x180871470", Slot = "5")]
    public Quaternion GetRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B547 token=0x600B547 RVA=0x871470");
    }

    [Token(Token = "0x600B548")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public BtrSideRotator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B548 token=0x600B548 RVA=0x6C2000");
    }
}

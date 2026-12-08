// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT;

[Token(Token = "0x2001BAC")]
public sealed class CameraContainerRotator : ICustomRotator
{
    [Token(Token = "0x400A0DE")]
    private const float SPEED = 36f;

    [Token(Token = "0x400A0DF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    private Transform _cameraContainer;

    [Token(Token = "0x400A0E0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    private Quaternion _lastRotation;

    [Token(Token = "0x17001B20")]
    public bool IsValid
    {
        [Token(Token = "0x600B541")]
        [Address(RVA = "0x870D50", Offset = "0x86F750", VA = "0x180870D50", Slot = "4")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B541 token=0x600B541 RVA=0x870D50"); }
    }

    [Token(Token = "0x600B53F")]
    [Address(RVA = "0x8709F0", Offset = "0x86F3F0", VA = "0x1808709F0")]
    public void Init(Player player, [Optional] Quaternion? intermediateRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B53F token=0x600B53F RVA=0x8709F0");
    }

    [Token(Token = "0x600B540")]
    [Address(RVA = "0x870B30", Offset = "0x86F530", VA = "0x180870B30")]
    public void Init(Transform cameraContainer, [Optional] Quaternion? intermediateRotation)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B540 token=0x600B540 RVA=0x870B30");
    }

    [Token(Token = "0x600B542")]
    [Address(RVA = "0x870E20", Offset = "0x86F820", VA = "0x180870E20", Slot = "5")]
    public Quaternion GetRotation()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B542 token=0x600B542 RVA=0x870E20");
    }

    [Token(Token = "0x600B543")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public CameraContainerRotator()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600B543 token=0x600B543 RVA=0x6C2000");
    }
}

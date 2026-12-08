// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.Animations;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.CameraControl;

[Token(Token = "0x20034C4")]
public abstract class ThirdPersonCameraState : CameraState
{
    [Token(Token = "0x4010E09")]
    [FieldOffset(Offset = "0x28")]
    protected readonly PlayerSpring Spring;

    [Token(Token = "0x4010E0A")]
    [FieldOffset(Offset = "0x30")]
    protected Vector3 _followPosition;

    [Token(Token = "0x4010E0B")]
    [FieldOffset(Offset = "0x3C")]
    protected Vector3 followOffset;

    [Token(Token = "0x4010E0C")]
    [FieldOffset(Offset = "0x48")]
    protected float _followCameraSpeedCoeff;

    [Token(Token = "0x4010E0D")]
    [FieldOffset(Offset = "0x4C")]
    protected float _framesSinceButtonHeld;

    [Token(Token = "0x601410D")]
    [Address(RVA = "0x12E91D0", Offset = "0x12E7BD0", VA = "0x1812E91D0")]
    protected ThirdPersonCameraState(PlayerCameraController playerCameraController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601410D token=0x601410D RVA=0x12E91D0");
    }

    [Token(Token = "0x601410E")]
    [Address(RVA = "0x12E9270", Offset = "0x12E7C70", VA = "0x1812E9270", Slot = "6")]
    public override void SetPointOfView(EPointOfView pointOfView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601410E token=0x601410E RVA=0x12E9270");
    }
}

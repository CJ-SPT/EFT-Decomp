// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.CameraControl;

[Token(Token = "0x20034C6")]
public class FirstPersonCameraState : CameraState
{
    [Token(Token = "0x4010E0E")]
    [FieldOffset(Offset = "0x28")]
    private readonly Transform _playerCameraTransform;

    [Token(Token = "0x4010E0F")]
    [FieldOffset(Offset = "0x30")]
    private readonly ColliderExtrusion _playerCameraCollider;

    [Token(Token = "0x4010E10")]
    [FieldOffset(Offset = "0x38")]
    private readonly Transform _cameraTransform;

    [Token(Token = "0x4010E11")]
    [FieldOffset(Offset = "0x40")]
    private PlayerCameraController _playerCameraController;

    [Token(Token = "0x6014113")]
    [Address(RVA = "0x12E9330", Offset = "0x12E7D30", VA = "0x1812E9330")]
    public FirstPersonCameraState(PlayerCameraController playerCameraController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014113 token=0x6014113 RVA=0x12E9330");
    }

    [Token(Token = "0x6014114")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public override void ManualFixedUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014114 token=0x6014114 RVA=0x6C2000");
    }

    [Token(Token = "0x6014115")]
    [Address(RVA = "0x12E9500", Offset = "0x12E7F00", VA = "0x1812E9500", Slot = "5")]
    public override void ManualLateUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014115 token=0x6014115 RVA=0x12E9500");
    }

    [Token(Token = "0x6014116")]
    [Address(RVA = "0x12E9A10", Offset = "0x12E8410", VA = "0x1812E9A10", Slot = "6")]
    public override void SetPointOfView(EPointOfView pointOfView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014116 token=0x6014116 RVA=0x12E9A10");
    }
}

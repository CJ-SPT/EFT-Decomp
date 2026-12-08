// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.CameraControl;

[Token(Token = "0x20034C3")]
public abstract class CameraState
{
    [Token(Token = "0x4010E04")]
    private const float MOVE_STEP = 0.01f;

    [Token(Token = "0x4010E05")]
    private const float MAX_MOVE_DELTA = 1f;

    [Token(Token = "0x4010E06")]
    [FieldOffset(Offset = "0x10")]
    protected readonly PlayerCameraController PlayerCameraController;

    [Token(Token = "0x4010E07")]
    [FieldOffset(Offset = "0x18")]
    protected readonly Player _player;

    [Token(Token = "0x4010E08")]
    [FieldOffset(Offset = "0x20")]
    protected readonly Camera _camera;

    [Token(Token = "0x6014105")]
    [Address(RVA = "0x12E8B50", Offset = "0x12E7550", VA = "0x1812E8B50")]
    protected CameraState(PlayerCameraController playerCameraController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014105 token=0x6014105 RVA=0x12E8B50");
    }

    [Token(Token = "0x6014106")]
    public abstract void ManualFixedUpdate(float deltaTime);

    [Token(Token = "0x6014107")]
    public abstract void ManualLateUpdate(float deltaTime);

    [Token(Token = "0x6014108")]
    public abstract void SetPointOfView(EPointOfView pointOfView);

    [Token(Token = "0x6014109")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    protected void ChangeCameraStateQuickButtons()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014109 token=0x6014109 RVA=0x6C2000");
    }

    [Token(Token = "0x601410A")]
    [Address(RVA = "0x12E8CC0", Offset = "0x12E76C0", VA = "0x1812E8CC0")]
    protected Vector3 CalculateSafePosition(
        ColliderExtrusion сameraCollider,
        Vector3 startPosition,
        Quaternion startRotation,
        Vector3 targetPosition
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601410A token=0x601410A RVA=0x12E8CC0");
    }

    [Token(Token = "0x601410B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "7")]
    public virtual void OnEnter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601410B token=0x601410B RVA=0x6C2000");
    }

    [Token(Token = "0x601410C")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "8")]
    public virtual void OnExit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601410C token=0x601410C RVA=0x6C2000");
    }
}

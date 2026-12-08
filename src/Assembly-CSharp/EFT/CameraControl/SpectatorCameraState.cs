// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using EFT.NextObservedPlayer;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.CameraControl;

[Token(Token = "0x20034C7")]
public class SpectatorCameraState : CameraState
{
    [Token(Token = "0x4010E12")]
    [FieldOffset(Offset = "0x28")]
    private readonly Transform _cameraTransform;

    [Token(Token = "0x4010E13")]
    [FieldOffset(Offset = "0x30")]
    private Transform _playerCameraTransform;

    [Token(Token = "0x4010E14")]
    [FieldOffset(Offset = "0x38")]
    private ColliderExtrusion _playerCameraCollider;

    [Token(Token = "0x4010E15")]
    [FieldOffset(Offset = "0x40")]
    private ObservedPlayerView _target;

    [Token(Token = "0x170034B8")]
    public ObservedPlayerView Target
    {
        [Token(Token = "0x6014117")]
        [Address(RVA = "0x7397A0", Offset = "0x7381A0", VA = "0x1807397A0")]
        get
        {
            // Reimplemented token=0x06014117 nativeRVA=0x7397A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._target;
        }
    }

    [Token(Token = "0x6014118")]
    [Address(RVA = "0x12E9A70", Offset = "0x12E8470", VA = "0x1812E9A70")]
    public SpectatorCameraState(PlayerCameraController playerCameraController)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014118 token=0x6014118 RVA=0x12E9A70");
    }

    [Token(Token = "0x6014119")]
    [Address(RVA = "0x12E9AF0", Offset = "0x12E84F0", VA = "0x1812E9AF0", Slot = "7")]
    public override void OnEnter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014119 token=0x6014119 RVA=0x12E9AF0");
    }

    [Token(Token = "0x601411A")]
    [Address(RVA = "0x12E9B10", Offset = "0x12E8510", VA = "0x1812E9B10")]
    public void SetTarget(ObservedPlayerView target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601411A token=0x601411A RVA=0x12E9B10");
    }

    [Token(Token = "0x601411B")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000", Slot = "4")]
    public override void ManualFixedUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601411B token=0x601411B RVA=0x6C2000");
    }

    [Token(Token = "0x601411C")]
    [Address(RVA = "0x12EA0B0", Offset = "0x12E8AB0", VA = "0x1812EA0B0", Slot = "5")]
    public override void ManualLateUpdate(float deltaTime)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601411C token=0x601411C RVA=0x12EA0B0");
    }

    [Token(Token = "0x601411D")]
    [Address(RVA = "0x12EA650", Offset = "0x12E9050", VA = "0x1812EA650", Slot = "6")]
    public override void SetPointOfView(EPointOfView pointOfView)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601411D token=0x601411D RVA=0x12EA650");
    }

    [Token(Token = "0x601411E")]
    [Address(RVA = "0x12EA6B0", Offset = "0x12E90B0", VA = "0x1812EA6B0", Slot = "8")]
    public override void OnExit()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601411E token=0x601411E RVA=0x12EA6B0");
    }

    [Token(Token = "0x601411F")]
    [Address(RVA = "0x12EA8B0", Offset = "0x12E92B0", VA = "0x1812EA8B0")]
    private void SyncCameraFovFromTarget(ObservedPlayerView target)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0601411F token=0x601411F RVA=0x12EA8B0");
    }

    [Token(Token = "0x6014120")]
    [Address(RVA = "0x12EA9F0", Offset = "0x12E93F0", VA = "0x1812EA9F0")]
    private void ResetCameraFovToSettings()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014120 token=0x6014120 RVA=0x12EA9F0");
    }
}

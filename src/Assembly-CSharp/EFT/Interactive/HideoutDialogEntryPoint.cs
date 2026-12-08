// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Cinemachine;
using EFT.UI;
using Il2CppDummyDll;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.Interactive;

[Token(Token = "0x20035E6")]
public sealed class HideoutDialogEntryPoint : DialogEntryPointBase
{
    [Token(Token = "0x4011423")]
    [FieldOffset(Offset = "0xA0")]
    [SerializeField]
    private CinemachineVirtualCamera _camera;

    [Token(Token = "0x4011424")]
    [FieldOffset(Offset = "0xA8")]
    [SerializeField]
    private Vector3 _playerTeleportPosition;

    [Token(Token = "0x4011425")]
    [FieldOffset(Offset = "0xB4")]
    [SerializeField]
    private Vector3 _playerTeleportRotation;

    [Token(Token = "0x4011426")]
    [FieldOffset(Offset = "0xC0")]
    private HideoutPlayerOwner _hideoutPlayerOwner;

    [Token(Token = "0x6014B04")]
    [Address(RVA = "0x13C6900", Offset = "0x13C5300", VA = "0x1813C6900")]
    public AvailableInteractionState InteractionStates(HideoutPlayerOwner owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B04 token=0x6014B04 RVA=0x13C6900");
    }

    [Token(Token = "0x6014B05")]
    [Address(RVA = "0x13C6C30", Offset = "0x13C5630", VA = "0x1813C6C30")]
    private void StartDialogue()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B05 token=0x6014B05 RVA=0x13C6C30");
    }

    [Token(Token = "0x6014B06")]
    [Address(RVA = "0x13C6C50", Offset = "0x13C5650", VA = "0x1813C6C50")]
    public void StartDialogue(HideoutPlayerOwner hideoutPlayerOwner, bool teleportPlayer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B06 token=0x6014B06 RVA=0x13C6C50");
    }

    [Token(Token = "0x6014B07")]
    [Address(RVA = "0x13C7430", Offset = "0x13C5E30", VA = "0x1813C7430")]
    public bool HasInvitation([CanBeNull] out string invitationOwner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B07 token=0x6014B07 RVA=0x13C7430");
    }

    [Token(Token = "0x6014B08")]
    [Address(RVA = "0x13C7590", Offset = "0x13C5F90", VA = "0x1813C7590", Slot = "21")]
    protected override void UpdateAvailability()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B08 token=0x6014B08 RVA=0x13C7590");
    }

    [Token(Token = "0x6014B09")]
    [Address(RVA = "0x13C7770", Offset = "0x13C6170", VA = "0x1813C7770")]
    public HideoutDialogEntryPoint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06014B09 token=0x6014B09 RVA=0x13C7770");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using DG.Tweening;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.UI;

[Token(Token = "0x2003821")]
public sealed class HorizontalEnvironmentCameraMotion : EnvironmentCameraMotion
{
    [Token(Token = "0x40120C1")]
    [FieldOffset(Offset = "0x20")]
    [SerializeField]
    private Transform _mainPoint;

    [Token(Token = "0x40120C2")]
    [FieldOffset(Offset = "0x28")]
    [SerializeField]
    private Transform[] _secondaryPoints;

    [Token(Token = "0x40120C3")]
    [FieldOffset(Offset = "0x30")]
    [SerializeField]
    private float _moveDuration;

    [Token(Token = "0x40120C4")]
    [FieldOffset(Offset = "0x34")]
    [SerializeField]
    private Ease _moveEase;

    [Token(Token = "0x40120C5")]
    [FieldOffset(Offset = "0x38")]
    private bool _loggedMissingSecondaryPoints;

    [Token(Token = "0x60157BF")]
    [Address(RVA = "0x14E8920", Offset = "0x14E7320", VA = "0x1814E8920", Slot = "8")]
    public override void SetMain(bool isMain)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157BF token=0x60157BF RVA=0x14E8920");
    }

    [Token(Token = "0x60157C0")]
    [Address(RVA = "0x14E8A60", Offset = "0x14E7460", VA = "0x1814E8A60", Slot = "9")]
    public override void MoveSecondary()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157C0 token=0x60157C0 RVA=0x14E8A60");
    }

    [Token(Token = "0x60157C1")]
    [Address(RVA = "0x14E8B90", Offset = "0x14E7590", VA = "0x1814E8B90", Slot = "10")]
    public override void ResetMotion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157C1 token=0x60157C1 RVA=0x14E8B90");
    }

    [Token(Token = "0x60157C2")]
    [Address(RVA = "0x14E8DD0", Offset = "0x14E77D0", VA = "0x1814E8DD0")]
    private void MoveToMain()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157C2 token=0x60157C2 RVA=0x14E8DD0");
    }

    [Token(Token = "0x60157C3")]
    [Address(RVA = "0x14E8F00", Offset = "0x14E7900", VA = "0x1814E8F00")]
    private Vector3 GetMainLocalPosition(Transform cameraContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157C3 token=0x60157C3 RVA=0x14E8F00");
    }

    [Token(Token = "0x60157C4")]
    [Address(RVA = "0x14E9120", Offset = "0x14E7B20", VA = "0x1814E9120")]
    private Vector3 GetSecondaryLocalPosition(Transform cameraContainer)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157C4 token=0x60157C4 RVA=0x14E9120");
    }

    [Token(Token = "0x60157C5")]
    [Address(RVA = "0x14E9470", Offset = "0x14E7E70", VA = "0x1814E9470")]
    private void LogMissingSecondaryPoints()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157C5 token=0x60157C5 RVA=0x14E9470");
    }

    [Token(Token = "0x60157C6")]
    [Address(RVA = "0x14E9520", Offset = "0x14E7F20", VA = "0x1814E9520")]
    private void MoveTo(Vector3 targetPosition)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157C6 token=0x60157C6 RVA=0x14E9520");
    }

    [Token(Token = "0x60157C7")]
    [Address(RVA = "0x14E9730", Offset = "0x14E8130", VA = "0x1814E9730")]
    public HorizontalEnvironmentCameraMotion()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060157C7 token=0x60157C7 RVA=0x14E9730");
    }
}

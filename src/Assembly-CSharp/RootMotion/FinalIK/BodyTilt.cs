// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Token(Token = "0x2001537")]
public class BodyTilt : OffsetModifier
{
    [Token(Token = "0x4008147")]
    [FieldOffset(Offset = "0x38")]
    [Tooltip("Speed of tilting")]
    public float tiltSpeed;

    [Token(Token = "0x4008148")]
    [FieldOffset(Offset = "0x3C")]
    [Tooltip("Sensitivity of tilting")]
    public float tiltSensitivity;

    [Token(Token = "0x4008149")]
    [FieldOffset(Offset = "0x40")]
    [Tooltip("The OffsetPose components")]
    public OffsetPose poseLeft;

    [Token(Token = "0x400814A")]
    [FieldOffset(Offset = "0x48")]
    [Tooltip("The OffsetPose components")]
    public OffsetPose poseRight;

    [Token(Token = "0x400814B")]
    [FieldOffset(Offset = "0x50")]
    private float tiltAngle;

    [Token(Token = "0x400814C")]
    [FieldOffset(Offset = "0x54")]
    private Vector3 lastForward;

    [Token(Token = "0x60089AB")]
    [Address(RVA = "0x240A8D0", Offset = "0x24092D0", VA = "0x18240A8D0", Slot = "5")]
    protected override void Start()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089AB token=0x60089AB RVA=0x240A8D0");
    }

    [Token(Token = "0x60089AC")]
    [Address(RVA = "0x240A920", Offset = "0x2409320", VA = "0x18240A920", Slot = "4")]
    protected override void OnModifyOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089AC token=0x60089AC RVA=0x240A920");
    }

    [Token(Token = "0x60089AD")]
    [Address(RVA = "0x240AC40", Offset = "0x2409640", VA = "0x18240AC40")]
    public BodyTilt()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060089AD token=0x60089AD RVA=0x240AC40");
    }
}

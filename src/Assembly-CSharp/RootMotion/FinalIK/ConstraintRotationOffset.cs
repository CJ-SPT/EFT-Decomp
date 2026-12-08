// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x20014D1")]
public class ConstraintRotationOffset : Constraint
{
    [Token(Token = "0x4007E68")]
    [FieldOffset(Offset = "0x20")]
    public Quaternion offset;

    [Token(Token = "0x4007E69")]
    [FieldOffset(Offset = "0x30")]
    private Quaternion defaultRotation;

    [Token(Token = "0x4007E6A")]
    [FieldOffset(Offset = "0x40")]
    private Quaternion defaultLocalRotation;

    [Token(Token = "0x4007E6B")]
    [FieldOffset(Offset = "0x50")]
    private Quaternion lastLocalRotation;

    [Token(Token = "0x4007E6C")]
    [FieldOffset(Offset = "0x60")]
    private Quaternion defaultTargetLocalRotation;

    [Token(Token = "0x4007E6D")]
    [FieldOffset(Offset = "0x70")]
    private bool initiated;

    [Token(Token = "0x170013B6")]
    private bool rotationChanged
    {
        [Token(Token = "0x600860A")]
        [Address(RVA = "0x2394740", Offset = "0x2393140", VA = "0x182394740")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600860A token=0x600860A RVA=0x2394740"); }
    }

    [Token(Token = "0x6008607")]
    [Address(RVA = "0x2394120", Offset = "0x2392B20", VA = "0x182394120", Slot = "4")]
    public override void UpdateConstraint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008607 token=0x6008607 RVA=0x2394120");
    }

    [Token(Token = "0x6008608")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ConstraintRotationOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008608 token=0x6008608 RVA=0x6C2000");
    }

    [Token(Token = "0x6008609")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public ConstraintRotationOffset(Transform transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008609 token=0x6008609 RVA=0x700780");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

namespace RootMotion.FinalIK;

[Serializable]
[Token(Token = "0x20014CF")]
public class ConstraintPositionOffset : Constraint
{
    [Token(Token = "0x4007E63")]
    [FieldOffset(Offset = "0x20")]
    public Vector3 offset;

    [Token(Token = "0x4007E64")]
    [FieldOffset(Offset = "0x2C")]
    private Vector3 defaultLocalPosition;

    [Token(Token = "0x4007E65")]
    [FieldOffset(Offset = "0x38")]
    private Vector3 lastLocalPosition;

    [Token(Token = "0x4007E66")]
    [FieldOffset(Offset = "0x44")]
    private bool initiated;

    [Token(Token = "0x170013B5")]
    private bool positionChanged
    {
        [Token(Token = "0x6008603")]
        [Address(RVA = "0x2393E10", Offset = "0x2392810", VA = "0x182393E10")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008603 token=0x6008603 RVA=0x2393E10"); }
    }

    [Token(Token = "0x6008600")]
    [Address(RVA = "0x2393810", Offset = "0x2392210", VA = "0x182393810", Slot = "4")]
    public override void UpdateConstraint()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008600 token=0x6008600 RVA=0x2393810");
    }

    [Token(Token = "0x6008601")]
    [Address(RVA = "0x6C2000", Offset = "0x6C0A00", VA = "0x1806C2000")]
    public ConstraintPositionOffset()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008601 token=0x6008601 RVA=0x6C2000");
    }

    [Token(Token = "0x6008602")]
    [Address(RVA = "0x700780", Offset = "0x6FF180", VA = "0x180700780")]
    public ConstraintPositionOffset(Transform transform)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06008602 token=0x6008602 RVA=0x700780");
    }
}

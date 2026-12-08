// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x20002A7")]
public class NavGraphEditorPath
{
    [Token(Token = "0x4000D8A")]
    [FieldOffset(Offset = "0x10")]
    public int FromId;

    [Token(Token = "0x4000D8B")]
    [FieldOffset(Offset = "0x14")]
    public int ToId;

    [Token(Token = "0x4000D8C")]
    [FieldOffset(Offset = "0x18")]
    public float Dist;

    [Token(Token = "0x4000D8D")]
    [FieldOffset(Offset = "0x1C")]
    public int Id;

    [NonSerialized]
    [Token(Token = "0x4000D8E")]
    [FieldOffset(Offset = "0x20")]
    public NavGraphEditorPoint From;

    [NonSerialized]
    [Token(Token = "0x4000D8F")]
    [FieldOffset(Offset = "0x28")]
    public NavGraphEditorPoint To;

    [NonSerialized]
    [Token(Token = "0x4000D90")]
    [FieldOffset(Offset = "0x30")]
    public HashSet<NavGraphEditorPoint> WaysTo;

    [Token(Token = "0x4000D91")]
    [FieldOffset(Offset = "0x38")]
    public int DoorLinkId;

    [NonSerialized]
    [Token(Token = "0x4000D92")]
    [FieldOffset(Offset = "0x3C")]
    private float _coef;

    [Token(Token = "0x170003F6")]
    public float Value
    {
        [Token(Token = "0x6000F8E")]
        [Address(RVA = "0x22D5B90", Offset = "0x22D4590", VA = "0x1822D5B90")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F8E token=0x6000F8E RVA=0x22D5B90"); }
    }

    [Token(Token = "0x6000F8D")]
    [Address(RVA = "0x22D5A20", Offset = "0x22D4420", VA = "0x1822D5A20")]
    public static NavGraphEditorPath Create(NavGraphEditorPoint from, NavGraphEditorPoint to, float dist, NavGraphContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F8D token=0x6000F8D RVA=0x22D5A20");
    }

    [Token(Token = "0x6000F8F")]
    [Address(RVA = "0x22D5BA0", Offset = "0x22D45A0", VA = "0x1822D5BA0")]
    private NavGraphEditorPath(NavGraphEditorPoint newPoint, NavGraphEditorPoint prevPoint, float dist, NavGraphContainer container)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F8F token=0x6000F8F RVA=0x22D5BA0");
    }

    [Token(Token = "0x6000F90")]
    [Address(RVA = "0x22D65B0", Offset = "0x22D4FB0", VA = "0x1822D65B0")]
    public Vector3 MidPos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F90 token=0x6000F90 RVA=0x22D65B0");
    }

    [Token(Token = "0x6000F91")]
    [Address(RVA = "0x22D6620", Offset = "0x22D5020", VA = "0x1822D6620")]
    public void SetBaseCoef()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F91 token=0x6000F91 RVA=0x22D6620");
    }

    [Token(Token = "0x6000F92")]
    [Address(RVA = "0x22D6630", Offset = "0x22D5030", VA = "0x1822D6630")]
    public void DropCoef(float coef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F92 token=0x6000F92 RVA=0x22D6630");
    }

    [Token(Token = "0x6000F93")]
    [Address(RVA = "0x22D6640", Offset = "0x22D5040", VA = "0x1822D6640")]
    public void SetCoef(float coef)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F93 token=0x6000F93 RVA=0x22D6640");
    }

    [Token(Token = "0x6000F94")]
    [Address(RVA = "0x22D6650", Offset = "0x22D5050", VA = "0x1822D6650")]
    public void SetDoorLinkForOpenState(NavMeshDoorLink link)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F94 token=0x6000F94 RVA=0x22D6650");
    }

    [Token(Token = "0x6000F95")]
    [Address(RVA = "0x22D6680", Offset = "0x22D5080", VA = "0x1822D6680")]
    public void SetDoorLinkForCloseState(NavMeshDoorLink link)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F95 token=0x6000F95 RVA=0x22D6680");
    }

    [Token(Token = "0x6000F96")]
    [Address(RVA = "0x22D66B0", Offset = "0x22D50B0", VA = "0x1822D66B0")]
    public void DrawGizmosSelected(Vector3 up)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000F96 token=0x6000F96 RVA=0x22D66B0");
    }
}

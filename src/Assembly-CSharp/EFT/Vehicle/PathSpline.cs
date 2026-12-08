// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using BezierSplineTools;
using Il2CppDummyDll;
using UnityEngine;

namespace EFT.Vehicle;

[Serializable]
[Token(Token = "0x200321B")]
public class PathSpline : PathPartBase
{
    [Token(Token = "0x200321C")]
    public delegate void SelectedSplineEvent(PathSpline pathSpline);

    [Token(Token = "0x40103BC")]
    [FieldOffset(Offset = "0x28")]
    public SelectedSplineEvent SplineSelectedEvent;

    [Token(Token = "0x40103BD")]
    [FieldOffset(Offset = "0x30")]
    public BezierSpline spline;

    [Token(Token = "0x40103BE")]
    [FieldOffset(Offset = "0x38")]
    private Vector3 _disconnectFirstCachedPoint;

    [Token(Token = "0x40103BF")]
    [FieldOffset(Offset = "0x44")]
    private Vector3 _disconnectLastCachedPoint;

    [Token(Token = "0x6013026")]
    [Address(RVA = "0x11E54E0", Offset = "0x11E3EE0", VA = "0x1811E54E0")]
    public void Connect(Vector3 destinationPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013026 token=0x6013026 RVA=0x11E54E0");
    }

    [Token(Token = "0x6013027")]
    [Address(RVA = "0x11E5900", Offset = "0x11E4300", VA = "0x1811E5900")]
    public void Connect2(Vector3 destinationPos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013027 token=0x6013027 RVA=0x11E5900");
    }

    [Token(Token = "0x6013028")]
    [Address(RVA = "0x11E5C50", Offset = "0x11E4650", VA = "0x1811E5C50")]
    public void Disconnect()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013028 token=0x6013028 RVA=0x11E5C50");
    }

    [Token(Token = "0x6013029")]
    [Address(RVA = "0x11E5E10", Offset = "0x11E4810", VA = "0x1811E5E10")]
    public PathSpline()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06013029 token=0x6013029 RVA=0x11E5E10");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000129")]
public class NavTriangle
{
    [NonSerialized]
    [Token(Token = "0x40006F8")]
    [FieldOffset(Offset = "0x10")]
    public List<NavEdge> NavEgdes;

    [NonSerialized]
    [Token(Token = "0x40006F9")]
    [FieldOffset(Offset = "0x18")]
    public List<NavPoint> Points;

    [Token(Token = "0x40006FA")]
    [FieldOffset(Offset = "0x20")]
    public Vector3 Position;

    [Token(Token = "0x40006FB")]
    [FieldOffset(Offset = "0x30")]
    public List<int> PosIndexes;

    [Token(Token = "0x40006FC")]
    [FieldOffset(Offset = "0x38")]
    public int Id;

    [Token(Token = "0x40006FD")]
    [FieldOffset(Offset = "0x40")]
    public List<int> EdgesIds;

    [Token(Token = "0x40006FE")]
    [FieldOffset(Offset = "0x48")]
    public float Size;

    [Token(Token = "0x600079E")]
    [Address(RVA = "0x1B56DE0", Offset = "0x1B557E0", VA = "0x181B56DE0")]
    public NavTriangle(Func<int> getId, NavPoint p1, NavPoint p2, NavPoint p3)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600079E token=0x600079E RVA=0x1B56DE0");
    }

    [Token(Token = "0x600079F")]
    [Address(RVA = "0x1B575A0", Offset = "0x1B55FA0", VA = "0x181B575A0")]
    public void Restore(Dictionary<int, NavPoint> dc, Dictionary<int, NavEdge> dcEdge)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600079F token=0x600079F RVA=0x1B575A0");
    }

    [Token(Token = "0x60007A0")]
    [Address(RVA = "0x1B57BE0", Offset = "0x1B565E0", VA = "0x181B57BE0")]
    public void AddPoint(NavPoint navPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007A0 token=0x60007A0 RVA=0x1B57BE0");
    }

    [Token(Token = "0x60007A1")]
    [Address(RVA = "0x1B57CB0", Offset = "0x1B566B0", VA = "0x181B57CB0")]
    public void AddEdge(NavEdge edge)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007A1 token=0x60007A1 RVA=0x1B57CB0");
    }

    [Token(Token = "0x60007A2")]
    [Address(RVA = "0x1B57DE0", Offset = "0x1B567E0", VA = "0x181B57DE0")]
    public void DebugDraw(float up, Color color, float duration = 10f)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007A2 token=0x60007A2 RVA=0x1B57DE0");
    }

    [Token(Token = "0x60007A3")]
    [Address(RVA = "0x1B581C0", Offset = "0x1B56BC0", VA = "0x181B581C0")]
    private void CalcSize()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007A3 token=0x60007A3 RVA=0x1B581C0");
    }

    [Token(Token = "0x60007A4")]
    [Address(RVA = "0x1B58370", Offset = "0x1B56D70", VA = "0x181B58370")]
    private void CalcCenter()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x060007A4 token=0x60007A4 RVA=0x1B58370");
    }
}

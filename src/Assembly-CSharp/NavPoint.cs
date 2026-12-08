// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000128")]
public class NavPoint
{
    [Token(Token = "0x40006F3")]
    [FieldOffset(Offset = "0x10")]
    public int Id;

    [Token(Token = "0x40006F4")]
    [FieldOffset(Offset = "0x14")]
    public int AreaId;

    [Token(Token = "0x40006F5")]
    [FieldOffset(Offset = "0x18")]
    public bool IsValid;

    [Token(Token = "0x40006F6")]
    [FieldOffset(Offset = "0x1C")]
    public Vector3 Pos;

    [NonSerialized]
    [Token(Token = "0x40006F7")]
    [FieldOffset(Offset = "0x28")]
    public HashSet<NavEdge> Edges;

    [Token(Token = "0x600079C")]
    [Address(RVA = "0x1B56C80", Offset = "0x1B55680", VA = "0x181B56C80")]
    public NavPoint(int id, Vector3 pos)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600079C token=0x600079C RVA=0x1B56C80");
    }

    [Token(Token = "0x600079D")]
    [Address(RVA = "0x1B56D70", Offset = "0x1B55770", VA = "0x181B56D70")]
    public void AddEdge(NavEdge navEdge)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600079D token=0x600079D RVA=0x1B56D70");
    }
}

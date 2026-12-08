// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x20002B2")]
public class FloatNavGraphPoint : IComparable<FloatNavGraphPoint>
{
    [Token(Token = "0x4000DDF")]
    [FieldOffset(Offset = "0x10")]
    public FloatNavGraphPoint PrevPoint;

    [Token(Token = "0x4000DE0")]
    [FieldOffset(Offset = "0x18")]
    public NavGraphEditorPoint Owner;

    [Token(Token = "0x4000DE1")]
    [FieldOffset(Offset = "0x20")]
    public float Val;

    [Token(Token = "0x4000DE2")]
    [FieldOffset(Offset = "0x24")]
    public float Dist;

    [Token(Token = "0x1700040A")]
    public Vector3 Position
    {
        [Token(Token = "0x6001005")]
        [Address(RVA = "0x22DDC50", Offset = "0x22DC650", VA = "0x1822DDC50")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001005 token=0x6001005 RVA=0x22DDC50"); }
    }

    [Token(Token = "0x6001006")]
    [Address(RVA = "0x22DDC80", Offset = "0x22DC680", VA = "0x1822DDC80")]
    public FloatNavGraphPoint(float val, FloatNavGraphPoint prevPoint, NavGraphEditorPoint owner)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001006 token=0x6001006 RVA=0x22DDC80");
    }

    [Token(Token = "0x6001007")]
    [Address(RVA = "0x22DDD30", Offset = "0x22DC730", VA = "0x1822DDD30", Slot = "4")]
    public int CompareTo(FloatNavGraphPoint other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06001007 token=0x6001007 RVA=0x22DDD30");
    }
}

// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Il2CppDummyDll;
using UnityEngine;

[Serializable]
[Token(Token = "0x2000127")]
public class NavEdge
{
    [NonSerialized]
    [Token(Token = "0x40006E8")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x10")]
    public NavPoint Point1;

    [NonSerialized]
    [Token(Token = "0x40006E9")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x18")]
    public NavPoint Point2;

    [NonSerialized]
    [Token(Token = "0x40006EA")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x20")]
    public NavTriangle Triangle;

    [NonSerialized]
    [Token(Token = "0x40006EB")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x28")]
    public NavEdge Pair;

    [NonSerialized]
    [Token(Token = "0x40006EC")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x30")]
    public int IdToCompare;

    [NonSerialized]
    [Token(Token = "0x40006ED")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x34")]
    public float Magnitude;

    [Token(Token = "0x40006EE")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x38")]
    public int Idpoint1;

    [Token(Token = "0x40006EF")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x3C")]
    public int Idpoint2;

    [Token(Token = "0x40006F0")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x40")]
    public int IdTriangle;

    [Token(Token = "0x40006F1")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x44")]
    public int Id;

    [Token(Token = "0x40006F2")]
    [Il2CppDummyDll.FieldOffset(Offset = "0x48")]
    [CompilerGenerated]
    private bool Deleted__BackingField;

    [Token(Token = "0x17000202")]
    public bool Deleted
    {
        [Token(Token = "0x600078D")]
        [Address(RVA = "0x751BB0", Offset = "0x7505B0", VA = "0x180751BB0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600078D nativeRVA=0x751BB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Deleted__BackingField;
        }
        [Token(Token = "0x600078E")]
        [Address(RVA = "0x751BC0", Offset = "0x7505C0", VA = "0x180751BC0")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600078E nativeRVA=0x751BC0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Deleted__BackingField = value;
        }
    }

    [Token(Token = "0x17000203")]
    public bool HavePair
    {
        [Token(Token = "0x600078F")]
        [Address(RVA = "0x8BC6D0", Offset = "0x8BB0D0", VA = "0x1808BC6D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600078F token=0x600078F RVA=0x8BC6D0"); }
    }

    [Token(Token = "0x6000790")]
    [Address(RVA = "0x1B55DB0", Offset = "0x1B547B0", VA = "0x181B55DB0")]
    public NavEdge(int id, NavPoint p1, NavPoint p2, NavTriangle triangle)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000790 token=0x6000790 RVA=0x1B55DB0");
    }

    [Token(Token = "0x6000791")]
    [Address(RVA = "0x1B55E40", Offset = "0x1B54840", VA = "0x181B55E40")]
    public void CalcCompareString(int halfSize)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000791 token=0x6000791 RVA=0x1B55E40");
    }

    [Token(Token = "0x6000792")]
    [Address(RVA = "0x1B56080", Offset = "0x1B54A80", VA = "0x181B56080")]
    public void Restore(Dictionary<int, NavPoint> dc, Dictionary<int, NavTriangle> dcTriang)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000792 token=0x6000792 RVA=0x1B56080");
    }

    [Token(Token = "0x6000793")]
    [Address(RVA = "0x1B56250", Offset = "0x1B54C50", VA = "0x181B56250")]
    public float GetMagnitude()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000793 token=0x6000793 RVA=0x1B56250");
    }

    [Token(Token = "0x6000794")]
    [Address(RVA = "0x1B56340", Offset = "0x1B54D40", VA = "0x181B56340")]
    public NavPoint GetOther(NavPoint key)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000794 token=0x6000794 RVA=0x1B56340");
    }

    [Token(Token = "0x6000795")]
    [Address(RVA = "0x1B56380", Offset = "0x1B54D80", VA = "0x181B56380")]
    public void MarkDeleted()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000795 token=0x6000795 RVA=0x1B56380");
    }

    [Token(Token = "0x6000796")]
    [Address(RVA = "0x1B56390", Offset = "0x1B54D90", VA = "0x181B56390")]
    public void DebugDraw(float up, [Optional] Color? color)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000796 token=0x6000796 RVA=0x1B56390");
    }

    [Token(Token = "0x6000797")]
    [Address(RVA = "0x1B566E0", Offset = "0x1B550E0", VA = "0x181B566E0", Slot = "3")]
    public override string ToString()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000797 token=0x6000797 RVA=0x1B566E0");
    }

    [Token(Token = "0x6000798")]
    [Address(RVA = "0x1710580", Offset = "0x170EF80", VA = "0x181710580")]
    public Vector3 GetPos()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000798 token=0x6000798 RVA=0x1710580");
    }

    [Token(Token = "0x6000799")]
    [Address(RVA = "0x1B56990", Offset = "0x1B55390", VA = "0x181B56990")]
    public float CalcDist()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000799 token=0x6000799 RVA=0x1B56990");
    }

    [Token(Token = "0x600079A")]
    [Address(RVA = "0x1B56A80", Offset = "0x1B55480", VA = "0x181B56A80")]
    public void ChangePoints(NavPoint toRemove, NavPoint connectTo)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600079A token=0x600079A RVA=0x1B56A80");
    }

    [Token(Token = "0x600079B")]
    [Address(RVA = "0x1B56AD0", Offset = "0x1B554D0", VA = "0x181B56AD0")]
    private void SettingPointToIds(NavPoint p1, NavPoint p2)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600079B token=0x600079B RVA=0x1B56AD0");
    }
}

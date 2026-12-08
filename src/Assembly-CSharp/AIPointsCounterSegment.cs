// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000115")]
public class AIPointsCounterSegment
{
    [Token(Token = "0x400069F")]
    [FieldOffset(Offset = "0x10")]
    public NavPoint P1;

    [Token(Token = "0x40006A0")]
    [FieldOffset(Offset = "0x18")]
    public NavPoint P2;

    [Token(Token = "0x40006A1")]
    [FieldOffset(Offset = "0x20")]
    [CompilerGenerated]
    private AIPointsCounterSegment Left__BackingField;

    [Token(Token = "0x40006A2")]
    [FieldOffset(Offset = "0x28")]
    [CompilerGenerated]
    private AIPointsCounterSegment Right__BackingField;

    [Token(Token = "0x40006A3")]
    [FieldOffset(Offset = "0x30")]
    [CompilerGenerated]
    private float LeftAng__BackingField;

    [Token(Token = "0x40006A4")]
    [FieldOffset(Offset = "0x34")]
    [CompilerGenerated]
    private float RightAng__BackingField;

    [Token(Token = "0x40006A5")]
    [FieldOffset(Offset = "0x38")]
    [CompilerGenerated]
    private int GroupId__BackingField;

    [Token(Token = "0x40006A6")]
    [FieldOffset(Offset = "0x3C")]
    [CompilerGenerated]
    private float Magnitude__BackingField;

    [Token(Token = "0x40006A7")]
    [FieldOffset(Offset = "0x40")]
    private NavEdge _edge;

    [Token(Token = "0x40006A8")]
    [FieldOffset(Offset = "0x48")]
    private Func<PointAtCounter, NavEdge, bool> _cutEdge;

    [Token(Token = "0x40006A9")]
    [FieldOffset(Offset = "0x50")]
    public int CorePointId;

    [Token(Token = "0x170001EF")]
    public AIPointsCounterSegment Left
    {
        [Token(Token = "0x6000721")]
        [Address(RVA = "0x710A10", Offset = "0x70F410", VA = "0x180710A10")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000721 nativeRVA=0x710A10.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Left__BackingField;
        }
        [Token(Token = "0x6000722")]
        [Address(RVA = "0x710A20", Offset = "0x70F420", VA = "0x180710A20")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000722 token=0x6000722 RVA=0x710A20"); }
    }

    [Token(Token = "0x170001F0")]
    public AIPointsCounterSegment Right
    {
        [Token(Token = "0x6000723")]
        [Address(RVA = "0x7246A0", Offset = "0x7230A0", VA = "0x1807246A0")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000723 nativeRVA=0x7246A0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Right__BackingField;
        }
        [Token(Token = "0x6000724")]
        [Address(RVA = "0x7246B0", Offset = "0x7230B0", VA = "0x1807246B0")]
        [CompilerGenerated]
        private set { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000724 token=0x6000724 RVA=0x7246B0"); }
    }

    [Token(Token = "0x170001F1")]
    public float LeftAng
    {
        [Token(Token = "0x6000725")]
        [Address(RVA = "0x8AF510", Offset = "0x8ADF10", VA = "0x1808AF510")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000725 nativeRVA=0x8AF510.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.LeftAng__BackingField;
        }
        [Token(Token = "0x6000726")]
        [Address(RVA = "0x8AF520", Offset = "0x8ADF20", VA = "0x1808AF520")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000726 nativeRVA=0x8AF520.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.LeftAng__BackingField = value;
        }
    }

    [Token(Token = "0x170001F2")]
    public float RightAng
    {
        [Token(Token = "0x6000727")]
        [Address(RVA = "0xCE5970", Offset = "0xCE4370", VA = "0x180CE5970")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000727 nativeRVA=0xCE5970.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.RightAng__BackingField;
        }
        [Token(Token = "0x6000728")]
        [Address(RVA = "0xE7E640", Offset = "0xE7D040", VA = "0x180E7E640")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x06000728 nativeRVA=0xE7E640.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.RightAng__BackingField = value;
        }
    }

    [Token(Token = "0x170001F3")]
    public int GroupId
    {
        [Token(Token = "0x6000729")]
        [Address(RVA = "0x871A70", Offset = "0x870470", VA = "0x180871A70")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000729 nativeRVA=0x871A70.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.GroupId__BackingField;
        }
        [Token(Token = "0x600072A")]
        [Address(RVA = "0x7C4DB0", Offset = "0x7C37B0", VA = "0x1807C4DB0")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x0600072A nativeRVA=0x7C4DB0.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.GroupId__BackingField = value;
        }
    }

    [Token(Token = "0x170001F4")]
    public float Magnitude
    {
        [Token(Token = "0x600072B")]
        [Address(RVA = "0x715F20", Offset = "0x714920", VA = "0x180715F20")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x0600072B nativeRVA=0x715F20.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.Magnitude__BackingField;
        }
        [Token(Token = "0x600072C")]
        [Address(RVA = "0x715F30", Offset = "0x714930", VA = "0x180715F30")]
        [CompilerGenerated]
        private set
        {
            // Reimplemented token=0x0600072C nativeRVA=0x715F30.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.Magnitude__BackingField = value;
        }
    }

    [Token(Token = "0x170001F5")]
    public Vector3 GetCenter
    {
        [Token(Token = "0x600072D")]
        [Address(RVA = "0x1710580", Offset = "0x170EF80", VA = "0x181710580")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600072D token=0x600072D RVA=0x1710580"); }
    }

    [Token(Token = "0x600072E")]
    [Address(RVA = "0x17105F0", Offset = "0x170EFF0", VA = "0x1817105F0")]
    public AIPointsCounterSegment(NavEdge edge, Func<PointAtCounter, NavEdge, bool> cutEdge, int corePointId)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600072E token=0x600072E RVA=0x17105F0");
    }

    [Token(Token = "0x600072F")]
    [Address(RVA = "0x1710840", Offset = "0x170F240", VA = "0x181710840")]
    public void SetLeft(AIPointsCounterSegment segment, float ang)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600072F token=0x600072F RVA=0x1710840");
    }

    [Token(Token = "0x6000730")]
    [Address(RVA = "0x17108A0", Offset = "0x170F2A0", VA = "0x1817108A0")]
    public void SetRight(AIPointsCounterSegment segment, float ang)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000730 token=0x6000730 RVA=0x17108A0");
    }

    [Token(Token = "0x6000731")]
    [Address(RVA = "0x1710900", Offset = "0x170F300", VA = "0x181710900")]
    public NavPoint GetOther(NavPoint prevPoint)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000731 token=0x6000731 RVA=0x1710900");
    }

    [Token(Token = "0x6000732")]
    [Address(RVA = "0x1710910", Offset = "0x170F310", VA = "0x181710910")]
    public Vector3 OrtNoraml()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000732 token=0x6000732 RVA=0x1710910");
    }

    [Token(Token = "0x6000733")]
    [Address(RVA = "0x1710A30", Offset = "0x170F430", VA = "0x181710A30")]
    public void DebugDraw(Vector3 offset)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000733 token=0x6000733 RVA=0x1710A30");
    }

    [Token(Token = "0x6000734")]
    [Address(RVA = "0x1710C90", Offset = "0x170F690", VA = "0x181710C90")]
    public bool CreatedPoint(PointAtCounter np1)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000734 token=0x6000734 RVA=0x1710C90");
    }
}

// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Runtime.CompilerServices;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000122")]
public class GroupPointSearchData : IComparable<GroupPointSearchData>
{
    [Token(Token = "0x40006D9")]
    [FieldOffset(Offset = "0x10")]
    public GroupPoint Point;

    [Token(Token = "0x40006DA")]
    [FieldOffset(Offset = "0x18")]
    public float Power;

    [Token(Token = "0x40006DB")]
    [FieldOffset(Offset = "0x1C")]
    [CompilerGenerated]
    private bool CanIShootToEnemy__BackingField;

    [Token(Token = "0x40006DC")]
    [FieldOffset(Offset = "0x20")]
    public ECoverCheckCause Cause;

    [Token(Token = "0x170001F8")]
    public bool CanIShootToEnemy
    {
        [Token(Token = "0x6000771")]
        [Address(RVA = "0x804E80", Offset = "0x803880", VA = "0x180804E80")]
        [CompilerGenerated]
        get
        {
            // Reimplemented token=0x06000771 nativeRVA=0x804E80.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this.CanIShootToEnemy__BackingField;
        }
        [Token(Token = "0x6000772")]
        [Address(RVA = "0x804E90", Offset = "0x803890", VA = "0x180804E90")]
        [CompilerGenerated]
        set
        {
            // Reimplemented token=0x06000772 nativeRVA=0x804E90.
            // Evidence: evidence/leaf-accessors-recovery.json.
            this.CanIShootToEnemy__BackingField = value;
        }
    }

    [Token(Token = "0x170001F9")]
    public bool IsSpotted
    {
        [Token(Token = "0x6000773")]
        [Address(RVA = "0x1B523D0", Offset = "0x1B50DD0", VA = "0x181B523D0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000773 token=0x6000773 RVA=0x1B523D0"); }
    }

    [Token(Token = "0x170001FA")]
    public Vector3 FirePosition
    {
        [Token(Token = "0x6000774")]
        [Address(RVA = "0x1B523F0", Offset = "0x1B50DF0", VA = "0x181B523F0")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000774 token=0x6000774 RVA=0x1B523F0"); }
    }

    [Token(Token = "0x170001FB")]
    public bool AlwaysGood
    {
        [Token(Token = "0x6000775")]
        [Address(RVA = "0x1B52420", Offset = "0x1B50E20", VA = "0x181B52420")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000775 token=0x6000775 RVA=0x1B52420"); }
    }

    [Token(Token = "0x6000776")]
    [Address(RVA = "0xB073A0", Offset = "0xB05DA0", VA = "0x180B073A0")]
    public GroupPointSearchData(GroupPoint p, float power)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000776 token=0x6000776 RVA=0xB073A0");
    }

    [Token(Token = "0x6000777")]
    [Address(RVA = "0x1B52440", Offset = "0x1B50E40", VA = "0x181B52440")]
    public void Reset(GroupPoint p, float power)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000777 token=0x6000777 RVA=0x1B52440");
    }

    [Token(Token = "0x6000778")]
    [Address(RVA = "0x1B524B0", Offset = "0x1B50EB0", VA = "0x181B524B0", Slot = "4")]
    public int CompareTo(GroupPointSearchData other)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000778 token=0x6000778 RVA=0x1B524B0");
    }
}

// UNRECOVERED SOURCE DECLARATION. Generated from IL2CPP DummyDll metadata.
// Concrete managed bodies throw UNRECOVERED exceptions; gameplay logic is not recovered.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using JetBrains.Annotations;

[Token(Token = "0x2000121")]
public class CoverFindGraphSearchData : CoverFindLibrary
{
    [Token(Token = "0x40006D5")]
    [FieldOffset(Offset = "0x18")]
    private readonly HashSet<int> _atCheckList;

    [Token(Token = "0x40006D6")]
    [FieldOffset(Offset = "0x20")]
    private readonly HashSet<int> _checked;

    [Token(Token = "0x40006D7")]
    [FieldOffset(Offset = "0x28")]
    private readonly NetCalcSortedList<GroupPointSearchData> _list;

    [Token(Token = "0x40006D8")]
    [FieldOffset(Offset = "0x30")]
    private readonly Stack<GroupPointSearchData> _pointDataPool;

    [Token(Token = "0x6000769")]
    [Address(RVA = "0x1B50CA0", Offset = "0x1B4F6A0", VA = "0x181B50CA0")]
    [CanBeNull]
    public CustomNavigationPoint GetCover(CoverSearchData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000769 token=0x6000769 RVA=0x1B50CA0");
    }

    [Token(Token = "0x600076A")]
    [Address(RVA = "0x1B50F20", Offset = "0x1B4F920", VA = "0x181B50F20")]
    private GroupPointSearchData TryAdd(GroupPoint e, CoverSearchData data)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600076A token=0x600076A RVA=0x1B50F20");
    }

    [Token(Token = "0x600076B")]
    [Address(RVA = "0x1B512E0", Offset = "0x1B4FCE0", VA = "0x181B512E0")]
    private GroupPointSearchData RentPointData(GroupPoint point, float power)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600076B token=0x600076B RVA=0x1B512E0");
    }

    [Token(Token = "0x600076C")]
    [Address(RVA = "0x1B51480", Offset = "0x1B4FE80", VA = "0x181B51480")]
    private void ReleasePointData(GroupPointSearchData pointData)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600076C token=0x600076C RVA=0x1B51480");
    }

    [Token(Token = "0x600076D")]
    [Address(RVA = "0x1B51540", Offset = "0x1B4FF40", VA = "0x181B51540")]
    private void ReleasePendingPointData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600076D token=0x600076D RVA=0x1B51540");
    }

    [Token(Token = "0x600076E")]
    [Address(RVA = "0x1B51710", Offset = "0x1B50110", VA = "0x181B51710")]
    private bool CheckPointAndAddMore(
        CoverSearchData data,
        GroupPointSearchData pointToCheck,
        DebugCoverFindGraphSearchData debug,
        out CustomNavigationPoint customNavigationPoint
    )
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600076E token=0x600076E RVA=0x1B51710");
    }

    [Token(Token = "0x600076F")]
    [Address(RVA = "0x1B51D60", Offset = "0x1B50760", VA = "0x181B51D60")]
    private bool IsPointGood(CoverSearchData data, GroupPointSearchData check)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x0600076F token=0x600076F RVA=0x1B51D60");
    }

    [Token(Token = "0x6000770")]
    [Address(RVA = "0x1B52110", Offset = "0x1B50B10", VA = "0x181B52110")]
    public CoverFindGraphSearchData()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000770 token=0x6000770 RVA=0x1B52110");
    }
}

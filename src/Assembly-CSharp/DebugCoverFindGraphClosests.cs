// MIXED GAME SOURCE. Reviewed native leaf bodies and explicit unresolved members.
// Evidence: evidence/leaf-accessors-recovery.json.
// Original Token/Address/FieldOffset attributes are retained for navigation.

using System;
using System.Collections.Generic;
using Il2CppDummyDll;
using UnityEngine;

[Token(Token = "0x2000124")]
public class DebugCoverFindGraphClosests : IDebugCoverSearchGraph
{
    [Token(Token = "0x40006DE")]
    [FieldOffset(Offset = "0x10")]
    private List<GroupPointSearchData> _searchedPoints;

    [Token(Token = "0x40006DF")]
    [FieldOffset(Offset = "0x18")]
    private Vector3 _startPos;

    [Token(Token = "0x40006E0")]
    [FieldOffset(Offset = "0x24")]
    public float TimeSetted;

    [Token(Token = "0x170001FC")]
    public List<GroupPointSearchData> Checked
    {
        [Token(Token = "0x600077F")]
        [Address(RVA = "0x747140", Offset = "0x745B40", VA = "0x180747140", Slot = "4")]
        get
        {
            // Reimplemented token=0x0600077F nativeRVA=0x747140.
            // Evidence: evidence/leaf-accessors-recovery.json.
            return this._searchedPoints;
        }
    }

    [Token(Token = "0x170001FD")]
    public Vector3 PositionStart
    {
        [Token(Token = "0x6000780")]
        [Address(RVA = "0xE833D0", Offset = "0xE81DD0", VA = "0x180E833D0", Slot = "5")]
        get { throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000780 token=0x6000780 RVA=0xE833D0"); }
    }

    [Token(Token = "0x6000781")]
    [Address(RVA = "0x1B532F0", Offset = "0x1B51CF0", VA = "0x181B532F0")]
    public void UpdateList(NetCalcSortedList<GroupPointSearchData> list, Vector3 startPos, CustomNavigationPoint taken)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000781 token=0x6000781 RVA=0x1B532F0");
    }

    [Token(Token = "0x6000782")]
    [Address(RVA = "0x1B536A0", Offset = "0x1B520A0", VA = "0x181B536A0")]
    public void GizmosDrawBySteps(int debugLastCoverDrawSteps)
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000782 token=0x6000782 RVA=0x1B536A0");
    }

    [Token(Token = "0x6000783")]
    [Address(RVA = "0x1B53D20", Offset = "0x1B52720", VA = "0x181B53D20")]
    public DebugCoverFindGraphClosests()
    {
        throw new NotImplementedException("UNRECOVERED IL2CPP BODY dummyToken=0x06000783 token=0x6000783 RVA=0x1B53D20");
    }
}
